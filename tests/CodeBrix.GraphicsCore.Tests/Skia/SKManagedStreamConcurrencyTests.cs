using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

[Collection (HandleDictionaryThreadingCollection.Name)]
public class SKManagedStreamConcurrencyTests : SKTest
{
	[Fact]
	public void concurrent_dispose_of_same_managed_stream_is_idempotent()
	{
		//Arrange
		SkipOnPlatform(IsBrowser, "WASM is single-threaded; this test requires real OS threads");

		// Many threads racing Dispose() on the SAME wrapper must funnel through the single
		// isDisposed CAS: one cleanup, native freed once, destroy callback flips fromNative once.
		var stream = new SKManagedStream(CreateTestStream(), true);
		var handle = stream.Handle;

		//Act
		SKHandleDictionaryTestHelpers.RunWithTimeout(
			() => Parallel.For(0, 64, _ => stream.Dispose()),
			deadlockMessage: "Concurrent Dispose() of the same managed stream deadlocked.");

		//Act + Assert
		stream.fromNative.Should().Be(1);
		stream.IsDisposed.Should().BeTrue();
		SKHandleDictionaryTestHelpers.AssertDeregistered<SKManagedStream>(handle, stream);
	}

	[Fact]
	public void concurrent_dispose_of_many_managed_streams_is_safe()
	{
		//Arrange
		SkipOnPlatform(IsBrowser, "WASM is single-threaded; this test requires real OS threads");

		// Mobile interpreter runtimes (iOS / Mac Catalyst / Android) schedule the thread pool too
		// sparsely to push 128 work items through the native dispose path before the timeout, so the
		// stress is sized down there. The work is driven through dedicated threads (RunConcurrent),
		// not Parallel.For: all N threads rendezvous at a barrier and then Dispose() simultaneously,
		// which is both deterministic (no pool dependency) and a stronger test of the registry's
		// concurrent-deregister path than pool-scheduled work items.
		var count = (IsAndroid || IsIOS || IsMacCatalyst) ? 16 : 128;
		var streams = new List<SKManagedStream>(count);
		for (var i = 0; i < count; i++)
			streams.Add(new SKManagedStream(CreateTestStream(), true));

		//Act
		SKHandleDictionaryTestHelpers.RunConcurrent(
			count,
			i => streams[i].Dispose(),
			deadlockMessage: "Concurrent Dispose() of many managed streams deadlocked.");

		//Assert
		foreach (var stream in streams)
		{
			stream.fromNative.Should().Be(1);
			stream.IsDisposed.Should().BeTrue();
		}
	}

	[Fact]
	public unsafe void invalid_non_seekable_stream_failed_codec_create_closes_nested_stream_exactly_once()
	{
		//Arrange
		// FAILURE path for the nested non-seekable graph: when the codec cannot be created, Create
		// still transfers ownership to a null native object, which disposes the front-buffered
		// wrapper immediately. That teardown must walk fb -> inner -> .NET stream and close it
		// exactly once, and both wrappers must deregister — no leak, no double-free.
		var bytes = new byte[256];
		for (var i = 0; i < bytes.Length; i++)
			bytes[i] = (byte)(i + 1);

		var dotnet = new NonSeekableGatedCountingStream(bytes);
		var inner = new SKManagedStream(dotnet, true);
		var innerHandle = inner.Handle;
		var fb = new SKFrontBufferedManagedStream(inner, SKCodec.MinBufferedBytesNeeded, true);
		var fbHandle = fb.Handle;

		//Act
		var codec = SKCodec.Create(fb, out var result);

		//Act + Assert
		codec.Should().BeNull();
		result.Should().NotBe(SKCodecResult.Success);

		// The failed Create disposed fb immediately, which tore down the whole nested chain once.
		fb.IsDisposed.Should().BeTrue();
		inner.IsDisposed.Should().BeTrue();
		dotnet.DisposeCount.Should().Be(1);
		SKHandleDictionaryTestHelpers.AssertDeregistered<SKFrontBufferedManagedStream>(fbHandle, fb);
		SKHandleDictionaryTestHelpers.AssertDeregistered<SKManagedStream>(innerHandle, inner);
	}

	[Fact]
	public unsafe void invalid_seekable_managed_stream_failed_codec_create_closes_stream_exactly_once()
	{
		//Arrange
		// FAILURE path for the FLAT seekable graph (no front-buffering): a seekable managed Stream
		// of invalid bytes is wrapped in a single SKManagedStream. When the codec cannot be created,
		// Create transfers ownership to a null native object, so RevokeOwnership(null) disposes the
		// wrapper immediately. That teardown must close the .NET stream EXACTLY once and deregister
		// the wrapper — no leak, no double-free. Complements the non-seekable/front-buffered failure
		// test above, which exercises a different (nested) teardown graph.
		var bytes = new byte[256];
		for (var i = 0; i < bytes.Length; i++)
			bytes[i] = (byte)(i + 1);

		var dotnet = new GatedCountingStream(bytes);
		var stream = new SKManagedStream(dotnet, true);
		//Act
		var handle = stream.Handle;

		//Act + Assert
		stream.OwnsHandle.Should().BeTrue();
		SKObject.GetInstance<SKManagedStream>(handle, out _).Should().BeTrue();

		var codec = SKCodec.Create(stream, out var result);

		codec.Should().BeNull();
		result.Should().NotBe(SKCodecResult.Success);

		// Failed Create disposed the flat wrapper, closing the .NET stream exactly once.
		stream.IsDisposed.Should().BeTrue();
		dotnet.DisposeCount.Should().Be(1);
		SKHandleDictionaryTestHelpers.AssertDeregistered<SKManagedStream>(handle, stream);
	}

	// A seekable .NET Stream over a byte buffer that (a) counts how many times it is disposed and
	// (b) can park the FIRST read after Arm() until released — used to drive a deterministic
	// "public Dispose while the native lazy read is in-flight" race and to count exact teardown.
	private sealed class GatedCountingStream : Stream
	{
		private readonly MemoryStream inner;
		private ManualResetEventSlim readEntered;
		private ManualResetEventSlim releaseRead;
		private int gateArmed;
		private int disposeCount;
		private int firstDisposeThreadId;

		public GatedCountingStream(byte[] bytes) => inner = new MemoryStream(bytes, writable: false);

		public int DisposeCount => Volatile.Read(ref disposeCount);

		// Managed thread id of whoever closed the .NET stream first. Lets a test prove the codec
		// owner-teardown — not the ignored public Dispose — was the actual disposer.
		public int FirstDisposeThreadId => Volatile.Read(ref firstDisposeThreadId);

		public void Arm(ManualResetEventSlim entered, ManualResetEventSlim release)
		{
			readEntered = entered;
			releaseRead = release;
			Volatile.Write(ref gateArmed, 1);
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			if (Interlocked.CompareExchange(ref gateArmed, 0, 1) == 1)
			{
				readEntered.Set();
				releaseRead.Wait();
			}
			return inner.Read(buffer, offset, count);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (Interlocked.Increment(ref disposeCount) == 1)
					Volatile.Write(ref firstDisposeThreadId, Environment.CurrentManagedThreadId);
				// Actually close the backing buffer: a premature close during an in-flight read
				// then surfaces as an ObjectDisposedException from the parked inner.Read.
				inner.Dispose();
			}
			base.Dispose(disposing);
		}

		public override bool CanRead => true;
		public override bool CanSeek => true;
		public override bool CanWrite => false;
		public override long Length => inner.Length;
		public override long Position { get => inner.Position; set => inner.Position = value; }
		public override long Seek(long offset, SeekOrigin origin) => inner.Seek(offset, origin);
		public override void Flush() => inner.Flush();
		public override void SetLength(long value) => throw new NotSupportedException();
		public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
	}

	// A NON-SEEKABLE .NET Stream over a byte buffer that (a) counts how many times it is disposed,
	// (b) records the disposing thread id, and (c) can park the first read after Arm() until
	// released. Non-seekable so SKCodec.Create routes it through the SKFrontBufferedManagedStream
	// (nested SKManagedStream) path — a different teardown graph from the flat seekable wrapper.
	private sealed class NonSeekableGatedCountingStream : Stream
	{
		private readonly MemoryStream inner;
		private ManualResetEventSlim readEntered;
		private ManualResetEventSlim releaseRead;
		private int gateArmed;
		private int disposeCount;
		private int firstDisposeThreadId;

		public NonSeekableGatedCountingStream(byte[] bytes) => inner = new MemoryStream(bytes, writable: false);

		public int DisposeCount => Volatile.Read(ref disposeCount);

		public int FirstDisposeThreadId => Volatile.Read(ref firstDisposeThreadId);

		public void Arm(ManualResetEventSlim entered, ManualResetEventSlim release)
		{
			readEntered = entered;
			releaseRead = release;
			Volatile.Write(ref gateArmed, 1);
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			if (Interlocked.CompareExchange(ref gateArmed, 0, 1) == 1)
			{
				readEntered.Set();
				releaseRead.Wait();
			}
			return inner.Read(buffer, offset, count);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (Interlocked.Increment(ref disposeCount) == 1)
					Volatile.Write(ref firstDisposeThreadId, Environment.CurrentManagedThreadId);
				inner.Dispose();
			}
			base.Dispose(disposing);
		}

		public override bool CanRead => true;
		public override bool CanSeek => false;
		public override bool CanWrite => false;
		public override long Length => throw new NotSupportedException();
		public override long Position { get => inner.Position; set => throw new NotSupportedException(); }
		public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
		public override void Flush() => throw new NotSupportedException();
		public override void SetLength(long value) => throw new NotSupportedException();
		public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
	}
}
