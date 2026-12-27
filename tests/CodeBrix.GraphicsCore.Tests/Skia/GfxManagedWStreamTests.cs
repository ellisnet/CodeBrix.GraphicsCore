using System;
using System.IO;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxManagedWStreamTests : GfxTest
{
	[Fact]
	public void dot_net_stream_is_collected()
	{
		//Arrange
		var dotnet = new MemoryStream();
		//Act
		var stream = new GfxManagedWStream(dotnet, true);

		//Act + Assert
		dotnet.Position.Should().Be(0);

		stream.Dispose();

		FluentActions.Invoking(() => dotnet.Position).Should().ThrowExactly<ObjectDisposedException>();
	}

	[Fact]
	public void dot_net_stream_is_not_collected()
	{
		//Arrange
		var dotnet = new MemoryStream();
		//Act
		var stream = new GfxManagedWStream(dotnet, false);

		//Act + Assert
		dotnet.Position.Should().Be(0);

		stream.Dispose();

		dotnet.Position.Should().Be(0);
	}

	[Fact]
	public unsafe void stream_is_not_disposed_when_referenced_is_disposed()
	{
		//Arrange
		var stream = new GfxManagedWStream(new MemoryStream(), true);
		var handle = stream.Handle;

		var document = GfxDocument.CreatePdf(stream);
		//Act
		document.Dispose();

		//Assert
		GfxObject.GetInstance<GfxManagedWStream>(handle, out _).Should().BeTrue();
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
		static void DoWork(out IntPtr streamHandle, out WeakReference streamRef)
		{
			var dotnet = new MemoryStream();
			var stream = new GfxManagedWStream(dotnet, true);
			GfxHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);
		}
	}

	[Fact]
	public void managed_stream_writes_byte_correctly()
	{
		//Arrange
		var dotnet = new MemoryStream();
		//Act
		var stream = new GfxManagedWStream(dotnet);

		//Act + Assert
		dotnet.Position.Should().Be(0);
		stream.BytesWritten.Should().Be(0);

		stream.Write8(123);

		dotnet.Position.Should().Be(1);
		stream.BytesWritten.Should().Be(1);
		dotnet.ToArray().Should().Equal(new byte[] { 123 });

		stream.Write8(246);

		dotnet.Position.Should().Be(2);
		stream.BytesWritten.Should().Be(2);
		dotnet.ToArray().Should().Equal(new byte[] { 123, 246 });
	}

	[Fact]
	public void managed_stream_writes_chunk_correctly()
	{
		//Arrange
		var data = new byte[1024];
		for (var i = 0; i < data.Length; i++)
		{
			data[i] = (byte)(i % byte.MaxValue);
		}

		var dotnet = new MemoryStream();
		//Act
		var stream = new GfxManagedWStream(dotnet);

		//Act + Assert
		dotnet.Position.Should().Be(0);
		stream.BytesWritten.Should().Be(0);

		stream.Write(data, data.Length);

		dotnet.Position.Should().Be(data.Length);
		stream.BytesWritten.Should().Be(data.Length);
		dotnet.ToArray().Should().Equal(data);
	}

	[Fact]
	public unsafe void stream_is_referenced_and_not_disposed_prematurely()
	{
		//Arrange
		SkipOnMono();

		DoWork(out var docH, out var weakDoc, out var streamH, out var weakStream);

		CollectGarbage();

		GfxHandleDictionaryTestHelpers.AssertCollected(streamH, weakStream);
		//Act
		GfxHandleDictionaryTestHelpers.AssertCollected(docH, weakDoc);

		//Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DoWork(out IntPtr documentHandle, out WeakReference documentRef, out IntPtr streamHandle, out WeakReference streamRef)
		{
			var document = CreateDocument(out streamHandle, out streamRef);
			GfxHandleDictionaryTestHelpers.Track(document, out documentHandle, out documentRef);

			CollectGarbage();

			document.BeginPage(100, 100).Should().NotBeNull();
			document.EndPage();
			document.Close();

			GfxObject.GetInstance<GfxManagedWStream>(streamHandle, out var stream).Should().BeTrue();
			stream.OwnsHandle.Should().BeTrue();
			stream.IgnorePublicDispose.Should().BeFalse();

			GC.KeepAlive(document);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static GfxDocument CreateDocument(out IntPtr streamHandle, out WeakReference streamRef)
		{
			var stream = new GfxManagedWStream(new MemoryStream(), true);
			GfxHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);

			stream.OwnsHandle.Should().BeTrue();
			stream.IgnorePublicDispose.Should().BeFalse();
			GfxObject.GetInstance<GfxManagedWStream>(streamHandle, out _).Should().BeTrue();

			return GfxDocument.CreatePdf(stream);
		}
	}
}
