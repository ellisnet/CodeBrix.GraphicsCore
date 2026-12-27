using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxManagedStreamTests : GfxTest
{
	[Fact]
	public void dot_net_stream_is_collected()
	{
		//Arrange
		var dotnet = CreateTestStream();
		//Act
		var stream = new GfxManagedStream(dotnet, true);

		//Act + Assert
		dotnet.Position.Should().Be(0);

		stream.Dispose();

		FluentActions.Invoking(() => dotnet.Position).Should().ThrowExactly<ObjectDisposedException>();
	}

	[Fact]
	public void dot_net_stream_is_not_collected()
	{
		//Arrange
		var dotnet = CreateTestStream();
		//Act
		var stream = new GfxManagedStream(dotnet, false);

		//Act + Assert
		dotnet.Position.Should().Be(0);

		stream.Dispose();

		dotnet.Position.Should().Be(0);
	}

	[Fact]
	public void stream_is_collected_even_when_not_properly_disposed()
	{
		//Act + Assert
		SkipOnMono();

		DoWork(out var handle, out var weakStream);

		CollectGarbage();

		GfxHandleDictionaryTestHelpers.AssertCollected(handle, weakStream);

		[MethodImpl(MethodImplOptions.NoInlining)]
		void DoWork(out IntPtr streamHandle, out WeakReference streamRef)
		{
			var dotnet = CreateTestStream();
			var stream = new GfxManagedStream(dotnet, true);
			GfxHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);
		}
	}

	[Fact]
	public void managed_stream_reads_byte_correctly()
	{
		//Arrange
		var data = new byte[1024];
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = (byte)(i % byte.MaxValue);
		}

		var stream = new MemoryStream(data);
		var skManagedStream = new GfxManagedStream(stream);

		//Act
		skManagedStream.Rewind();
		//Assert
		stream.Position.Should().Be(0);
		skManagedStream.Position.Should().Be(0);

		for (int i = 0; i < data.Length; i++)
		{
			skManagedStream.Position = i;

			stream.Position.Should().Be(i);
			skManagedStream.Position.Should().Be(i);

			data[i].Should().Be((byte)(i % byte.MaxValue));
			skManagedStream.ReadByte().Should().Be((byte)(i % byte.MaxValue));

			stream.Position.Should().Be(i + 1);
			skManagedStream.Position.Should().Be(i + 1);
		}
	}

	[Theory]
	[InlineData(1024, 0, 0, 0)]
	[InlineData(1024, 1, 1, 1)]
	[InlineData(1024, 10, 10, 10)]
	[InlineData(1024, 100, 100, 100)]
	[InlineData(1024, 1000, 1000, 1000)]
	[InlineData(1024, 10000, 1024, 1024)]
	public void read_is_correct(int dataSize, int readSize, int finalPos, int expectedReadSize)
	{
		//Arrange
		var data = new byte[dataSize];
		for (var i = 0; i < data.Length; i++)
		{
			data[i] = (byte)(i % byte.MaxValue);
		}

		var stream = new MemoryStream(data);
		var managedStream = new GfxManagedStream(stream);

		var buffer = new byte[dataSize * 2];

		//Act
		var actualReadSize = managedStream.Read(buffer, readSize);

		//Assert
		actualReadSize.Should().Be(expectedReadSize);
		stream.Position.Should().Be(finalPos);
		managedStream.Position.Should().Be(finalPos);
		buffer.Take(actualReadSize).Should().Equal(data.Take(readSize));
		buffer.Skip(actualReadSize).Should().AllSatisfy(i => ((int)i).Should().Be(0));
	}

	[Theory]
	[InlineData(1024, 0, 0, 0)]
	[InlineData(1024, 1, 1, 1)]
	[InlineData(1024, 10, 10, 10)]
	[InlineData(1024, 100, 100, 100)]
	[InlineData(1024, 1000, 1000, 1000)]
	[InlineData(1024, 10000, 1024, 1024)]
	public void skip_is_correct(int dataSize, int readSize, int finalPos, int expectedReadSize)
	{
		//Arrange
		var data = new byte[dataSize];
		for (var i = 0; i < data.Length; i++)
		{
			data[i] = (byte)(i % byte.MaxValue);
		}

		var stream = new MemoryStream(data);
		var managedStream = new GfxManagedStream(stream);

		//Act
		var actualReadSize = managedStream.Skip(readSize);

		//Assert
		actualReadSize.Should().Be(expectedReadSize);
		stream.Position.Should().Be(finalPos);
		managedStream.Position.Should().Be(finalPos);
	}

	[Theory]
	[InlineData(1024, 0, 0, 0)]
	[InlineData(1024, 1, 1, 1)]
	[InlineData(1024, 10, 10, 10)]
	[InlineData(1024, 100, 100, 100)]
	[InlineData(1024, 1000, 1000, 1000)]
	[InlineData(1024, 10000, 1024, 1024)]
	public void skip_non_seekable_is_correct(int dataSize, int readSize, int finalPos, int expectedReadSize)
	{
		//Arrange
		var data = new byte[dataSize];
		for (var i = 0; i < data.Length; i++)
		{
			data[i] = (byte)(i % byte.MaxValue);
		}

		var stream = new MemoryStream(data);
		var nonSeekable = new NonSeekableReadOnlyStream(stream);
		var managedStream = new GfxManagedStream(nonSeekable);

		//Act
		var actualReadSize = managedStream.Skip(readSize);

		//Assert
		actualReadSize.Should().Be(expectedReadSize);
		stream.Position.Should().Be(finalPos);
	}

	[Fact]
	public void skip_offset_chunk_correctly()
	{
		//Arrange
		var data = new byte[1024];
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = (byte)(i % byte.MaxValue);
		}

		var stream = new MemoryStream(data);
		var skManagedStream = new GfxManagedStream(stream);

		var offset = 768;

		skManagedStream.Position = offset;

		//Act
		var taken = skManagedStream.Skip(data.Length);

		//Assert
		taken.Should().Be(data.Length - offset);
	}

	[Fact]
	public void managed_stream_reads_chunk_correctly()
	{
		//Arrange
		var data = new byte[1024];
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = (byte)(i % byte.MaxValue);
		}

		var stream = new MemoryStream(data);
		var skManagedStream = new GfxManagedStream(stream);

		//Act
		skManagedStream.Rewind();
		//Act + Assert
		stream.Position.Should().Be(0);
		skManagedStream.Position.Should().Be(0);

		var buffer = new byte[data.Length / 2];
		skManagedStream.Read(buffer, buffer.Length);

		buffer.Should().Equal(data.Take(buffer.Length));
	}

	[Fact]
	public void managed_stream_reads_offset_chunk_correctly()
	{
		//Arrange
		var data = new byte[1024];
		for (int i = 0; i < data.Length; i++)
		{
			data[i] = (byte)(i % byte.MaxValue);
		}

		var stream = new MemoryStream(data);
		var skManagedStream = new GfxManagedStream(stream);

		var offset = 768;

		skManagedStream.Position = offset;

		var buffer = new byte[data.Length];
		//Act
		var taken = skManagedStream.Read(buffer, buffer.Length);

		//Act + Assert
		taken.Should().Be(data.Length - offset);

		var resultData = data.Skip(offset).Take(buffer.Length).ToArray();
		resultData = resultData.Concat(Enumerable.Repeat<byte>(0, offset)).ToArray();
		buffer.Should().Equal(resultData);
	}

	[Fact]
	public void managed_stream_is_not_collected_prematurely()
	{
		//Act + Assert
		using (var document = CreateDocument(out var handle))
		{
			var paintList = new List<(GfxFont Font, GfxPaint Paint)>();

			for (var index = 0; index < 10; index++)
			{
				var fontStream = File.OpenRead(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));
				var typeface = GfxTypeface.FromStream(fontStream);

				var font = new GfxFont
				{
					Typeface = typeface
				};
				var paint = new GfxPaint
				{
				};
				paintList.Add((font, paint));
			}

			using (var pageCanvas = document.BeginPage(792, 842))
			{
				foreach (var pair in paintList)
				{
					for (var i = 0; i < 100; i++)
						pageCanvas.DrawText("Text", 0, 5 * i, GfxTextAlign.Left, pair.Font, pair.Paint);
				}

				document.EndPage();
			}

			CollectGarbage();

			GfxObject.GetInstance<GfxDynamicMemoryWStream>(handle, out _).Should().BeTrue();

			document.Close();
		}

		GfxDocument CreateDocument(out IntPtr streamHandle)
		{
			var stream = new GfxDynamicMemoryWStream();
			streamHandle = stream.Handle;

			return GfxDocument.CreatePdf(stream, new GfxDocumentPdfMetadata());
		}
	}

	[Fact]
	public unsafe void invalid_stream_is_disposed_immediately()
	{
		//Arrange
		var stream = CreateTestGfxStream();
		//Act
		var handle = stream.Handle;

		//Act + Assert
		stream.OwnsHandle.Should().BeTrue();
		stream.IgnorePublicDispose.Should().BeFalse();
		GfxObject.GetInstance<GfxStream>(handle, out _).Should().BeTrue();

		GfxCodec.Create(stream).Should().BeNull();

		// Failed Create has no new native owner, so RevokeOwnership(null) runs
		// DisposeInternal(): the wrapper is genuinely disposed and deregistered,
		// not merely public-dispose-guarded. Hence IsDisposed (not IgnorePublicDispose).
		stream.OwnsHandle.Should().BeFalse();
		stream.IsDisposed.Should().BeTrue();
		GfxHandleDictionaryTestHelpers.AssertDeregistered(handle, stream);
	}

	[Fact]
	public void stream_can_be_duplicated_and_both_remain_readable()
	{
		//Arrange
		var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act
		var stream = new GfxManagedStream(dotnet, true);
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);
		((int)stream.ReadByte()).Should().Be(3);

		var dupe = stream.Duplicate();
		dupe.Should().NotBeSameAs(stream);
		// duplicate starts at position 0
		((int)dupe.ReadByte()).Should().Be(1);
		((int)dupe.ReadByte()).Should().Be(2);
		((int)dupe.ReadByte()).Should().Be(3);
		// original remains readable at its previous position
		((int)stream.ReadByte()).Should().Be(4);
		((int)stream.ReadByte()).Should().Be(5);

		dupe.Dispose();
		stream.Dispose();
	}

	[Fact]
	public void stream_can_be_forked_and_both_remain_readable()
	{
		//Arrange
		var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act
		var stream = new GfxManagedStream(dotnet, true);
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);

		var dupe = stream.Fork();
		dupe.Should().NotBeSameAs(stream);
		// fork starts at the same position as the original
		((int)dupe.ReadByte()).Should().Be(3);
		((int)dupe.ReadByte()).Should().Be(4);
		// original remains readable at its previous position
		((int)stream.ReadByte()).Should().Be(3);
		((int)stream.ReadByte()).Should().Be(4);

		dupe.Dispose();
		stream.Dispose();
	}

	[Fact]
	public void stream_can_be_duplicated_multiple_times()
	{
		//Arrange
		var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act
		var stream = new GfxManagedStream(dotnet, true);
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);

		var dupe1 = stream.Duplicate();
		var dupe2 = stream.Duplicate();

		((int)dupe1.ReadByte()).Should().Be(1);
		((int)dupe2.ReadByte()).Should().Be(1);
		// original still works
		((int)stream.ReadByte()).Should().Be(3);

		dupe1.Dispose();
		dupe2.Dispose();
		stream.Dispose();
	}

	[Fact]
	public void stream_can_be_duplicated_multiple_times_with_child_disposed()
	{
		//Arrange
		var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act
		var stream = new GfxManagedStream(dotnet, true);
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);

		var dupe1 = stream.Duplicate();
		((int)dupe1.ReadByte()).Should().Be(1);
		((int)dupe1.ReadByte()).Should().Be(2);

		dupe1.Dispose();

		// can still duplicate after child is disposed
		var dupe2 = stream.Duplicate();
		((int)dupe2.ReadByte()).Should().Be(1);
		((int)dupe2.ReadByte()).Should().Be(2);

		// can duplicate again — no limit
		var dupe3 = stream.Duplicate();
		((int)dupe3.ReadByte()).Should().Be(1);

		dupe2.Dispose();
		dupe3.Dispose();
		stream.Dispose();
	}

	[Fact]
	public void duplicates_are_independent_after_parent_disposed()
	{
		//Arrange
		var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act
		var stream = new GfxManagedStream(dotnet, true);
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);

		var dupe1 = stream.Duplicate();
		((int)dupe1.ReadByte()).Should().Be(1);
		((int)dupe1.ReadByte()).Should().Be(2);

		// disposing parent does not affect the independent duplicate
		stream.Dispose();

		((int)dupe1.ReadByte()).Should().Be(3);

		var dupe2 = dupe1.Duplicate();
		((int)dupe2.ReadByte()).Should().Be(1);
		((int)dupe2.ReadByte()).Should().Be(2);

		dupe1.Dispose();
		dupe2.Dispose();

		// the original .NET stream should be disposed since disposeManagedStream was true
		FluentActions.Invoking(() => dotnet.Position).Should().ThrowExactly<ObjectDisposedException>();
	}

	[Fact]
	public void duplicate_stream_is_disposed()
	{
		//Arrange
		var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act
		var stream = new GfxManagedStream(dotnet, true);
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);

		var dupe1 = stream.Duplicate();
		((int)dupe1.ReadByte()).Should().Be(1);
		((int)dupe1.ReadByte()).Should().Be(2);

		stream.Dispose();

		var dupe2 = dupe1.Duplicate();
		var handle = dupe2.Handle;
		((int)dupe2.ReadByte()).Should().Be(1);
		((int)dupe2.ReadByte()).Should().Be(2);

		GfxObject.GetInstance<GfxStream>(handle, out _).Should().BeTrue();

		dupe2.Dispose();
		GfxHandleDictionaryTestHelpers.AssertDeregistered(handle, dupe2);

		dupe1.Dispose();
	}

	[Fact]
	public void duplicate_stream_is_collected()
	{
		//Arrange
		SkipOnMono();

		DoWork(out var handle, out var weakDupe);

		CollectGarbage();

		//Act
		GfxHandleDictionaryTestHelpers.AssertCollected(handle, weakDupe);

		//Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		void DoWork(out IntPtr dupeHandle, out WeakReference dupeRef)
		{
			var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
			var stream = new GfxManagedStream(dotnet, true);
			((int)stream.ReadByte()).Should().Be(1);
			((int)stream.ReadByte()).Should().Be(2);

			var dupe1 = stream.Duplicate();
			((int)dupe1.ReadByte()).Should().Be(1);
			((int)dupe1.ReadByte()).Should().Be(2);

			stream.Dispose();

			var dupe2 = dupe1.Duplicate();
			((int)dupe2.ReadByte()).Should().Be(1);
			((int)dupe2.ReadByte()).Should().Be(2);

			GfxHandleDictionaryTestHelpers.Track(dupe2, out dupeHandle, out dupeRef);
		}
	}

	[Fact]
	public void multiple_duplicates_are_independent()
	{
		//Arrange
		var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		//Act
		var stream = new GfxManagedStream(dotnet, true);
		//Act + Assert
		((int)stream.ReadByte()).Should().Be(1);
		((int)stream.ReadByte()).Should().Be(2);

		var dupe1 = stream.Duplicate();
		((int)dupe1.ReadByte()).Should().Be(1);
		((int)dupe1.ReadByte()).Should().Be(2);

		// can still duplicate the original
		var dupe2 = stream.Duplicate();
		((int)dupe2.ReadByte()).Should().Be(1);
		((int)dupe2.ReadByte()).Should().Be(2);

		// can also duplicate the duplicate
		var dupe3 = dupe1.Duplicate();
		((int)dupe3.ReadByte()).Should().Be(1);
		((int)dupe3.ReadByte()).Should().Be(2);

		// disposing any one does not affect the others
		dupe1.Dispose();
		((int)stream.ReadByte()).Should().Be(3);
		((int)dupe2.ReadByte()).Should().Be(3);
		((int)dupe3.ReadByte()).Should().Be(3);

		dupe2.Dispose();
		dupe3.Dispose();
		stream.Dispose();
	}

	[Fact]
	public void non_seekable_stream_duplicate_and_fork_return_null()
	{
		//Arrange
		var dotnet = new MemoryStream(new byte[] { 1, 2, 3, 4, 5 });
		var nonSeekable = new NonSeekableReadOnlyStream(dotnet);
		//Act
		var stream = new GfxManagedStream(nonSeekable);

		//Act + Assert
		stream.Duplicate().Should().BeNull();
		stream.Fork().Should().BeNull();

		stream.Dispose();
	}

	[Fact]
	public void dot_net_stream_is_closed_when_sk_managed_stream_is_disposed()
	{
		//Arrange
		var dotnet = CreateTestStream();
		//Act
		var stream = new GfxManagedStream(dotnet, true);
		//Act + Assert
		stream.Position.Should().Be(0);

		var dupe = stream.Duplicate();
		dupe.Position.Should().Be(0);

		// the snapshot has been taken, so the .NET stream is closed when
		// the GfxManagedStream is disposed (the duplicate is independent)
		stream.Dispose();
		FluentActions.Invoking(() => dotnet.Position).Should().ThrowExactly<ObjectDisposedException>();

		// the duplicate is still usable after the parent is disposed
		dupe.Position.Should().Be(0);

		dupe.Dispose();
	}

	// The GfxObject.Owned write-stream path (used by GfxSvgCanvas.Create(Stream) and
	// GfxDocument.Create*(Stream)) is the mirror image of the codec/typeface read path.
	// There the internally-created GfxManagedWStream is registered as an OwnsHandle child,
	// so it is torn down in DisposeManaged() — AFTER DisposeNative(). That ordering is
	// load-bearing for write streams: the native object (e.g. the SVG canvas footer
	// writer, or the PDF document serializer) flushes its final bytes into the managed
	// stream as it is destroyed, so the .NET stream MUST still be open at DisposeNative
	// time. These tests lock in that guarantee and prove writes triggered AFTER Create
	// (lazy writes) reach the underlying .NET stream without crossing a closed boundary.

	[Fact]
	public void svg_canvas_writes_lazily_and_keeps_managed_stream_open_until_owner_disposed()
	{
		//Arrange
		var tracking = new LifecycleTrackingStream();

		//Act
		var svg = GfxSvgCanvas.Create(GfxRect.Create(100, 100), tracking);

		//Act + Assert
		// Create must NOT dispose or close the caller's stream.
		tracking.IsDisposed.Should().BeFalse();
		tracking.CanWrite.Should().BeTrue();

		// Drawing happens AFTER Create returns: this is a lazy write through the
		// still-alive owned wstream. It must not crash or hit a closed stream.
		using (var paint = new GfxPaint { Color = GfxColors.Red, Style = GfxPaintStyle.Fill })
		{
			svg.DrawRect(GfxRect.Create(10, 10, 80, 80), paint);
		}
		tracking.IsDisposed.Should().BeFalse();
		tracking.CanWrite.Should().BeTrue();

		// Disposing the owner runs DisposeNative() (native canvas flushes the SVG
		// footer into the managed stream) BEFORE the owned wstream's DisposeManaged().
		// The final native flush must therefore land in a still-open .NET stream.
		svg.Dispose();

		// disposeManagedStream defaults to false for the Stream overload, so the
		// caller's stream stays open after the canvas is gone.
		tracking.IsDisposed.Should().BeFalse();
		(tracking.BytesWritten > 0).Should().BeTrue();
		tracking.WroteAfterClose.Should().BeFalse();

		tracking.Position = 0;
		using var reader = new StreamReader(tracking);
		var xml = reader.ReadToEnd();
		xml.Should().Contain("<svg");
		xml.Should().Contain("rect");
	}

	[Fact]
	public void pdf_document_writes_lazily_and_keeps_managed_stream_open_until_owner_disposed()
	{
		//Arrange
		var tracking = new LifecycleTrackingStream();

		//Act
		var document = GfxDocument.CreatePdf(tracking);
		//Act + Assert
		document.Should().NotBeNull();

		// Create must NOT dispose or close the caller's stream.
		tracking.IsDisposed.Should().BeFalse();
		tracking.CanWrite.Should().BeTrue();

		// Page content is produced AFTER Create — a lazy write into the owned wstream.
		var canvas = document.BeginPage(100, 100);
		using (var paint = new GfxPaint { Color = GfxColors.Blue, Style = GfxPaintStyle.Fill })
		{
			canvas.DrawRect(GfxRect.Create(10, 10, 80, 80), paint);
		}
		document.EndPage();

		// Close() serializes the PDF body into the managed stream. The stream must
		// still be open here — Close runs before any disposal of the owned wstream.
		document.Close();
		tracking.IsDisposed.Should().BeFalse();
		tracking.CanWrite.Should().BeTrue();
		(tracking.BytesWritten > 0).Should().BeTrue();

		// Disposing the owner tears down the owned wstream in DisposeManaged(), after
		// DisposeNative(). With disposeManagedStream: false the .NET stream survives.
		document.Dispose();
		tracking.IsDisposed.Should().BeFalse();
		tracking.WroteAfterClose.Should().BeFalse();

		var header = new byte[5];
		tracking.Position = 0;
		tracking.Read(header, 0, 5).Should().Be(5);
		System.Text.Encoding.ASCII.GetString(header).Should().Be("%PDF-");
	}

	// ---- fromNative destroy-callback re-entrancy (mirrors the GfxDrawable invariant) ----
	// GfxManagedStream / GfxManagedWStream own a native object whose destruction triggers a
	// managed destroy proxy (DelegateProxies.*stream*) that flips `fromNative` to 1 and calls
	// Dispose() re-entrantly. Under the lock-paired GfxObject.Dispose, DisposeNative() runs
	// OUTSIDE the lock, so the synchronous native destroy can re-enter Dispose() on the
	// same thread; the re-entrant call re-acquires the lock fresh and no-ops on isDisposed==1.
	// These tests pin the single-free + deregistration + fromNative-flip invariants.

	[Fact]
	public void disposing_managed_stream_fires_native_destroy_callback()
	{
		//Arrange
		var dotnet = CreateTestStream();
		var stream = new GfxManagedStream(dotnet, true);
		//Act
		var handle = stream.Handle;

		//Act + Assert
		try
		{
			handle.Should().NotBe(IntPtr.Zero);
			stream.fromNative.Should().Be(0);
			HandleDictionary.GetInstance<GfxManagedStream>(handle, out var live).Should().BeTrue();
			live.Should().BeSameAs(stream);
		}
		finally
		{
			stream.Dispose();
		}

		stream.fromNative.Should().Be(1);
		stream.IsDisposed.Should().BeTrue();
		GfxHandleDictionaryTestHelpers.AssertDeregistered<GfxManagedStream>(handle, stream);
	}

	[Fact]
	public void disposing_managed_w_stream_fires_native_destroy_callback()
	{
		//Arrange
		var dotnet = new MemoryStream();
		var stream = new GfxManagedWStream(dotnet, true);
		//Act
		var handle = stream.Handle;

		//Act + Assert
		try
		{
			handle.Should().NotBe(IntPtr.Zero);
			stream.fromNative.Should().Be(0);
			HandleDictionary.GetInstance<GfxManagedWStream>(handle, out var live).Should().BeTrue();
			live.Should().BeSameAs(stream);
		}
		finally
		{
			stream.Dispose();
		}

		stream.fromNative.Should().Be(1);
		stream.IsDisposed.Should().BeTrue();
		GfxHandleDictionaryTestHelpers.AssertDeregistered<GfxManagedWStream>(handle, stream);
	}

	[Fact]
	public void disposing_managed_stream_twice_is_no_op()
	{
		//Arrange
		var stream = new GfxManagedStream(CreateTestStream(), true);
		var handle = stream.Handle;

		//Act
		stream.Dispose();
		//Act + Assert
		stream.fromNative.Should().Be(1);
		stream.IsDisposed.Should().BeTrue();

		stream.Dispose();
		stream.fromNative.Should().Be(1);
		stream.IsDisposed.Should().BeTrue();
		GfxHandleDictionaryTestHelpers.AssertDeregistered<GfxManagedStream>(handle, stream);
	}

	// A MemoryStream that records disposal and rejects (rather than silently swallowing)
	// any write that arrives after the stream has been closed — so a premature close in
	// the owned-wstream teardown ordering would surface as WroteAfterClose / an exception.
	private sealed class LifecycleTrackingStream : Stream
	{
		private readonly MemoryStream inner = new MemoryStream();
		private bool closed;

		public bool IsDisposed => closed;
		public long BytesWritten { get; private set; }
		public bool WroteAfterClose { get; private set; }

		public override bool CanRead => !closed && inner.CanRead;
		public override bool CanSeek => !closed && inner.CanSeek;
		public override bool CanWrite => !closed && inner.CanWrite;
		public override long Length => inner.Length;

		public override long Position
		{
			get => inner.Position;
			set => inner.Position = value;
		}

		public override void Flush() => inner.Flush();

		public override int Read(byte[] buffer, int offset, int count) =>
			inner.Read(buffer, offset, count);

		public override long Seek(long offset, SeekOrigin origin) =>
			inner.Seek(offset, origin);

		public override void SetLength(long value) => inner.SetLength(value);

		public override void Write(byte[] buffer, int offset, int count)
		{
			if (closed)
			{
				WroteAfterClose = true;
				throw new ObjectDisposedException(nameof(LifecycleTrackingStream));
			}

			BytesWritten += count;
			inner.Write(buffer, offset, count);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
				closed = true;

			// keep the underlying buffer readable for post-dispose assertions
			base.Dispose(disposing);
		}
	}
}
