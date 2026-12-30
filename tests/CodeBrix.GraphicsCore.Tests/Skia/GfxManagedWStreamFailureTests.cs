using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// A stream of the application that throws while native code writes to it. As with reading, no exception may reach the
/// native code: that ends the process, the test process as well. <see cref="GfxFailedSaveTests" /> has the documents and
/// pictures, whose callers get the exception.
/// </summary>
public sealed class GfxManagedWStreamFailureTests : GfxTest
{
	[Fact]
	public void every_callback_that_throws_answers_with_a_failure()
	{
		//Arrange
		using var stream = new ThrowingManagedWStream();

		//Act + Assert
		stream.Write([1, 2, 3], 3).Should().BeFalse();
		stream.Write8(1).Should().BeFalse();
		stream.Write32(1).Should().BeFalse();
		stream.WriteText("text").Should().BeFalse();
		stream.BytesWritten.Should().Be(0);
		stream.Flush();
	}

	[Theory]
	[InlineData(GfxEncodedImageFormat.Png, 100)]
	[InlineData(GfxEncodedImageFormat.Jpeg, 90)]
	[InlineData(GfxEncodedImageFormat.Webp, 80)]
	[InlineData(GfxEncodedImageFormat.Webp, 100)]
	public void encoding_into_a_stream_that_throws_is_false(GfxEncodedImageFormat format, int quality)
	{
		//Arrange
		using var bitmap = CreateNoise();
		using var encoded = bitmap.Encode(format, quality);
		var size = encoded.Size;

		foreach (var writable in new[] { 0, 1, 100, size / 2, size - 1 })
		{
			var output = new FailingStream { WritableBytes = writable };

			//Act
			var result = bitmap.Encode(output, format, quality);

			//Assert
			result.Should().BeFalse($"{writable} of {size} bytes can be written");
			output.Failures.Should().BePositive();
		}

		var good = new FailingStream { WritableBytes = size };
		bitmap.Encode(good, format, quality).Should().BeTrue();
		good.Written.AsSpan().SequenceEqual(encoded.AsSpan()).Should().BeTrue();
	}

	[Fact]
	public void encoding_into_a_disposed_stream_is_false()
	{
		//Arrange
		using var bitmap = CreateNoise();
		var output = new MemoryStream();
		output.Dispose();

		//Act + Assert
		bitmap.Encode(output, GfxEncodedImageFormat.Png, 100).Should().BeFalse();
	}

	[Fact]
	public void encoding_an_animation_into_a_stream_that_throws_is_false()
	{
		//Arrange
		using var bitmap = CreateNoise();
		var frame = new GfxWebpEncoderFrame(bitmap, TimeSpan.FromMilliseconds(100));

		//Act + Assert
		GfxWebpEncoder.EncodeAnimated(new FailingStream { WritableBytes = 0 }, [frame, frame], GfxWebpEncoderOptions.Default).Should().BeFalse();
	}

	// Only the JPEG encoder flushes. It is not told that the flush failed, so the managed call has to notice.
	[Fact]
	public void encoding_jpeg_into_a_stream_whose_flush_throws_is_false()
	{
		//Arrange
		using var bitmap = CreateNoise();
		var output = new FailingStream { ThrowsOnFlush = true };
		using var stream = new GfxManagedWStream(output);

		//Act + Assert
		bitmap.Encode(output, GfxEncodedImageFormat.Jpeg, 90).Should().BeFalse();
		bitmap.Encode(stream, GfxEncodedImageFormat.Jpeg, 90).Should().BeFalse();
		output.Failures.Should().Be(2);

		output.IsRepaired = true;
		bitmap.Encode(stream, GfxEncodedImageFormat.Jpeg, 90).Should().BeTrue();
	}

	[Fact]
	public void flush_that_throws_does_not_disturb_the_stream()
	{
		//Arrange
		var output = new FailingStream { ThrowsOnFlush = true };
		using var stream = new GfxManagedWStream(output);

		//Act
		stream.Write8(1);
		stream.Flush();
		stream.Write8(2);

		//Assert
		output.Failures.Should().Be(1);
		output.Written.Should().Equal(1, 2);
	}

	[Fact]
	public void copying_into_a_stream_that_throws_is_false()
	{
		//Arrange
		using var memory = new GfxDynamicMemoryWStream();
		memory.Write(CreateTestData(5000), 5000);
		using var input = new GfxMemoryStream(CreateTestData(5000));
		using var stream = new GfxManagedWStream(new FailingStream { WritableBytes = 100 });

		//Act + Assert
		memory.CopyTo(new FailingStream { WritableBytes = 100 }).Should().BeFalse();
		stream.WriteStream(input, 5000).Should().BeFalse();
	}

	// A PDF document is told how many bytes were written, and its cross-reference table is made of that.
	[Fact]
	public void document_in_a_stream_without_a_position_is_the_same_as_in_one_with_it()
	{
		//Arrange
		var ordinary = new FailingStream();
		var withoutPosition = new FailingStream { ThrowsOnPosition = true, NotSeekable = true };

		//Act
		WritePdf(ordinary);
		WritePdf(withoutPosition);

		//Assert
		withoutPosition.Failures.Should().BePositive();
		withoutPosition.Written.Should().Equal(ordinary.Written);
	}

	// Here managed code disposes the stream, so the exception reaches the caller, as before.
	[Fact]
	public void stream_whose_dispose_throws_is_still_released()
	{
		//Arrange
		var stream = new GfxManagedWStream(new FailingStream { ThrowsOnDispose = true }, true);
		var handle = stream.Handle;

		//Act
		Action dispose = () => stream.Dispose();

		//Assert
		dispose.Should().ThrowExactly<IOException>();
		GfxHandleDictionaryTestHelpers.AssertDeregistered(handle, stream);
	}

	private static void WritePdf(Stream output)
	{
		using var document = GfxDocument.CreatePdf(output);
		DrawTestBitmap(document.BeginPage(100, 100), 100, 100);
		document.EndPage();
		document.Close();
	}

	private static GfxBitmap CreateNoise()
	{
		var bitmap = new GfxBitmap(new GfxImageInfo(100, 100, GfxColorType.Rgba8888, GfxAlphaType.Opaque));
		var random = new Random(1);
		bitmap.Pixels = Enumerable.Range(0, bitmap.Width * bitmap.Height)
			.Select(_ => new GfxColor((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256)))
			.ToArray();
		return bitmap;
	}

	/// <summary>A stream class of an application, all of whose methods throw.</summary>
	private sealed class ThrowingManagedWStream : GfxAbstractManagedWStream
	{
		protected internal override bool OnWrite(IntPtr buffer, IntPtr size) => throw new InvalidOperationException();

		protected internal override void OnFlush() => throw new InvalidOperationException();

		protected internal override IntPtr OnBytesWritten() => throw new InvalidOperationException();
	}
}
