using System;
using System.IO;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKManagedWStreamTests : SKTest
{
	[Fact]
	public void dot_net_stream_is_collected()
	{
		//Arrange
		var dotnet = new MemoryStream();
		//Act
		var stream = new SKManagedWStream(dotnet, true);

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
		var stream = new SKManagedWStream(dotnet, false);

		//Act + Assert
		dotnet.Position.Should().Be(0);

		stream.Dispose();

		dotnet.Position.Should().Be(0);
	}

	[Fact]
	public unsafe void stream_is_not_disposed_when_referenced_is_disposed()
	{
		//Arrange
		var stream = new SKManagedWStream(new MemoryStream(), true);
		var handle = stream.Handle;

		var document = SKDocument.CreatePdf(stream);
		//Act
		document.Dispose();

		//Assert
		SKObject.GetInstance<SKManagedWStream>(handle, out _).Should().BeTrue();
	}

	[Fact]
	public void stream_is_collected_even_when_not_properly_disposed()
	{
		//Act + Assert
		SkipOnMono();

		DoWork(out var handle, out var weakStream);

		CollectGarbage();

		SKHandleDictionaryTestHelpers.AssertCollected(handle, weakStream);

		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DoWork(out IntPtr streamHandle, out WeakReference streamRef)
		{
			var dotnet = new MemoryStream();
			var stream = new SKManagedWStream(dotnet, true);
			SKHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);
		}
	}

	[Fact]
	public void managed_stream_writes_byte_correctly()
	{
		//Arrange
		var dotnet = new MemoryStream();
		//Act
		var stream = new SKManagedWStream(dotnet);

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
		var stream = new SKManagedWStream(dotnet);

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

		SKHandleDictionaryTestHelpers.AssertCollected(streamH, weakStream);
		//Act
		SKHandleDictionaryTestHelpers.AssertCollected(docH, weakDoc);

		//Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DoWork(out IntPtr documentHandle, out WeakReference documentRef, out IntPtr streamHandle, out WeakReference streamRef)
		{
			var document = CreateDocument(out streamHandle, out streamRef);
			SKHandleDictionaryTestHelpers.Track(document, out documentHandle, out documentRef);

			CollectGarbage();

			document.BeginPage(100, 100).Should().NotBeNull();
			document.EndPage();
			document.Close();

			SKObject.GetInstance<SKManagedWStream>(streamHandle, out var stream).Should().BeTrue();
			stream.OwnsHandle.Should().BeTrue();
			stream.IgnorePublicDispose.Should().BeFalse();

			GC.KeepAlive(document);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static SKDocument CreateDocument(out IntPtr streamHandle, out WeakReference streamRef)
		{
			var stream = new SKManagedWStream(new MemoryStream(), true);
			SKHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);

			stream.OwnsHandle.Should().BeTrue();
			stream.IgnorePublicDispose.Should().BeFalse();
			SKObject.GetInstance<SKManagedWStream>(streamHandle, out _).Should().BeTrue();

			return SKDocument.CreatePdf(stream);
		}
	}
}
