using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// A document or a picture that is written to a native file stream, or to a path, when the file cannot take it. The file is
/// /dev/full, a Linux device that can be opened and is always full, like a disk without room.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public sealed class GfxFailedFileTests : GfxTest, IDisposable
{
	private const string Full = "/dev/full";

	private readonly TraceRecorder trace = new TraceRecorder();

	public GfxFailedFileTests() =>
		SkipOnPlatform(!File.Exists(Full), "This platform has no file that is always full.");

	public void Dispose() =>
		trace.Dispose();

	// A small file fails when the end of it is written, a large one in between. After that the native stream has no file.
	[Theory]
	[InlineData(1)]
	[InlineData(60)]
	public void close_of_a_document_throws(int pages)
	{
		//Arrange
		using var stream = new GfxFileWStream(Full);
		using var ofStream = GfxDocument.CreatePdf(stream);
		using var ofPath = GfxDocument.CreatePdf(Full);

		foreach (var document in new[] { ofStream, ofPath })
		{
			DrawPages(document, pages);

			//Act
			Action close = () => document.Close();

			//Assert
			close.Should().ThrowExactly<IOException>().WithMessage($"*'{Full}'*");
			close.Should().NotThrow("it is closed");
		}
		ofPath.Dispose();
		ofStream.Dispose();
		stream.Dispose();
		trace.Lines.Should().BeEmpty("the caller has the exceptions");
	}

	[Theory]
	[InlineData(1)]
	[InlineData(60)]
	public void document_that_is_only_disposed_writes_it_to_the_trace(int pages)
	{
		//Arrange
		var document = GfxDocument.CreatePdf(Full);
		DrawPages(document, pages);

		//Act
		Action dispose = () => document.Dispose();

		//Assert
		dispose.Should().NotThrow();
		trace.Lines.Should().ContainSingle().Which.Should().StartWith($"CodeBrix.GraphicsCore: The file '{Full}' could not be written completely.");
	}

	[Fact]
	public void aborted_document_does_not_throw()
	{
		//Arrange
		var document = GfxDocument.CreatePdf(Full);
		DrawPages(document, 60);

		//Act
		var abort = () =>
		{
			document.Abort();
			document.Close();
			document.Dispose();
		};

		//Assert
		abort.Should().NotThrow();
		trace.Lines.Should().BeEmpty("the application wanted no document");
	}

	[Theory]
	[InlineData(1)]
	[InlineData(500)]
	public void serialize_of_a_picture_throws_each_time(int bitmaps)
	{
		//Arrange
		using var picture = CreatePicture(bitmaps);
		using var stream = new GfxFileWStream(Full);

		//Act
		Action serialize = () => picture.Serialize(stream);

		//Assert
		serialize.Should().ThrowExactly<IOException>();
		serialize.Should().ThrowExactly<IOException>("that one was lost as well");
		stream.Dispose();
		trace.Lines.Should().BeEmpty();
	}

	[Fact]
	public void stream_that_nobody_asks_writes_it_to_the_trace()
	{
		//Arrange
		var stream = new GfxFileWStream(Full);
		stream.Write8(1).Should().BeTrue("it is in a buffer");

		//Act
		stream.Dispose();

		//Assert
		trace.Lines.Should().ContainSingle();
	}

	// What the application wrote itself before is not the document's failure.
	[Fact]
	public void document_does_not_throw_for_what_failed_before_it()
	{
		//Arrange
		var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
		using var picture = CreatePicture(1);

		try
		{
			//Act
			using (var stream = new GfxFileWStream(path))
			using (var document = GfxDocument.CreatePdf(stream))
			{
				DrawPages(document, 1);
				document.Close();
				picture.Serialize(stream);
			}
			using (var document = GfxDocument.CreatePdf(path + ".2"))
			{
				DrawPages(document, 60);
				document.Close();
				new FileInfo(path + ".2").Length.Should().BeGreaterThan(10000, "the file is complete and closed");
			}

			//Assert
			trace.Lines.Should().BeEmpty();
			File.ReadAllText(path + ".2").TrimEnd().Should().EndWith("%%EOF");
		}
		finally
		{
			File.Delete(path);
			File.Delete(path + ".2");
		}
	}

	[Fact]
	public void file_that_was_never_opened_is_not_a_failed_write()
	{
		//Act
		var stream = GfxFileWStream.OpenStream(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName(), "file"));

		//Assert
		stream.Should().BeNull();
		trace.Lines.Should().BeEmpty();
	}

	private static void DrawPages(GfxDocument document, int count)
	{
		for (var i = 0; i < count; i++)
		{
			var canvas = document.BeginPage(100, 100);
			DrawTestBitmap(canvas, 100, 100);
			using var noise = CreateNoise(i);
			canvas.DrawBitmap(noise, 0, 0, GfxSamplingOptions.Default);
			document.EndPage();
		}
	}

	private static GfxPicture CreatePicture(int bitmaps)
	{
		using var recorder = new GfxPictureRecorder();
		var canvas = recorder.BeginRecording(GfxRect.Create(100, 100));
		for (var i = 0; i < bitmaps; i++)
		{
			using var noise = CreateNoise(i);
			canvas.DrawBitmap(noise, 0, 0, GfxSamplingOptions.Default);
		}
		return recorder.EndRecording();
	}

	// It does not get smaller when it is compressed.
	private static GfxBitmap CreateNoise(int seed)
	{
		var bitmap = new GfxBitmap(new GfxImageInfo(16, 16, GfxColorType.Rgba8888, GfxAlphaType.Opaque));
		new Random(seed).NextBytes(bitmap.GetPixelSpan());
		return bitmap;
	}
}
