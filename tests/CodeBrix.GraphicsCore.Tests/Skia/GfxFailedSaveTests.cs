using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// A document or a picture that is written to a stream of the application that fails. The native code says nothing about
/// it, so <see cref="GfxDocument.Close" /> and <see cref="GfxPicture.Serialize(Stream)" /> throw the exception of the
/// stream. Dispose and an SVG canvas do not throw; there it goes to the trace.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public sealed class GfxFailedSaveTests : GfxTest, IDisposable
{
	private readonly TraceRecorder trace = new TraceRecorder();

	public void Dispose() =>
		trace.Dispose();

	public static TheoryData<int> Positions => [0, 10, 300, 600];

	[Theory]
	[MemberData(nameof(Positions))]
	public void close_throws_the_exception_of_the_stream(int writable)
	{
		//Arrange
		var output = new FailingStream { WritableBytes = writable };
		var document = GfxDocument.CreatePdf(output);
		DrawPage(document);

		//Act
		Action close = () => document.Close();

		//Assert
		close.Should().ThrowExactly<IOException>().Which.StackTrace.Should().Contain(nameof(FailingStream) + ".Write(");
		output.Failures.Should().BePositive();
		close.Should().NotThrow("it is closed");
		document.Dispose();
		trace.Lines.Should().BeEmpty("the caller has the exception");
	}

	[Fact]
	public void close_throws_the_exception_of_the_first_write_that_failed()
	{
		//Arrange
		var output = new NumberingStream();
		using var stream = new GfxManagedWStream(output);
		using var document = GfxDocument.CreatePdf(stream);

		//Act
		DrawPage(document);
		DrawPage(document);
		var writesBefore = output.Writes;
		Action close = () => document.Close();

		//Assert
		writesBefore.Should().BePositive("the pages are written before the end");
		close.Should().ThrowExactly<IOException>().WithMessage("1");
		output.Writes.Should().BeGreaterThan(writesBefore);
	}

	[Fact]
	public void close_throws_when_the_stream_was_disposed_before()
	{
		//Arrange
		var output = new MemoryStream();
		using var document = GfxDocument.CreatePdf(output);
		DrawPage(document);
		output.Dispose();

		//Act
		Action close = () => document.Close();

		//Assert
		close.Should().ThrowExactly<ObjectDisposedException>();
	}

	[Fact]
	public void close_throws_the_exception_of_a_stream_class_of_the_application()
	{
		//Arrange
		using var output = new WStream(() => throw new NotImplementedException());
		using var document = GfxDocument.CreatePdf(output, new GfxDocumentPdfMetadata { Title = "title" });
		DrawPage(document);

		//Act
		Action close = () => document.Close();

		//Assert
		close.Should().ThrowExactly<NotImplementedException>();
	}

	// It has no exception to throw, so the call makes one.
	[Fact]
	public void stream_class_that_answers_false_makes_the_call_throw()
	{
		//Arrange
		using var output = new WStream(() => false);
		using var document = GfxDocument.CreatePdf(output);
		using var picture = CreateTestPicture();
		DrawPage(document);

		//Act
		Action[] calls = [() => document.Close(), () => picture.Serialize(output)];

		//Assert
		foreach (var call in calls)
			call.Should().ThrowExactly<IOException>().WithMessage("The stream did not take the data: WStream.OnWrite returned false.");
		output.Writes.Should().BePositive();
		trace.Lines.Should().BeEmpty();
		output.watches.Should().BeEmpty();
	}

	[Fact]
	public void answer_of_false_in_a_document_that_is_only_disposed_goes_to_the_trace()
	{
		//Arrange
		using var output = new WStream(() => false);
		var document = GfxDocument.CreatePdf(output);
		DrawPage(document);

		//Act
		Action dispose = () => document.Dispose();

		//Assert
		dispose.Should().NotThrow();
		trace.Lines.Should().Equal("CodeBrix.GraphicsCore: The stream did not take the data: WStream.OnWrite returned false.");
	}

	[Fact]
	public void stream_without_a_position_does_not_fail()
	{
		//Arrange
		using var document = GfxDocument.CreatePdf(new FailingStream { ThrowsOnPosition = true, ThrowsOnFlush = true });
		DrawPage(document);

		//Act
		Action close = () => document.Close();

		//Assert
		close.Should().NotThrow();
	}

	[Fact]
	public void dispose_without_close_writes_the_exception_to_the_trace()
	{
		//Arrange
		var document = GfxDocument.CreatePdf(new FailingStream { WritableBytes = 0 });
		DrawPage(document);
		trace.Lines.Should().BeEmpty("Close may still throw it");

		//Act
		Action dispose = () => document.Dispose();

		//Assert
		dispose.Should().NotThrow();
		trace.Lines.Should().ContainSingle();
		trace.Lines[0].Should().StartWith("CodeBrix.GraphicsCore: an exception in GfxManagedWStream.OnWrite,").And.Contain(nameof(IOException));
	}

	[Fact]
	public void using_block_shows_the_exception_of_its_body()
	{
		//Arrange
		Action save = () =>
		{
			using var document = GfxDocument.CreatePdf(new FailingStream { WritableBytes = 0 });
			DrawPage(document);
			throw new NotImplementedException();
		};

		//Act + Assert
		save.Should().ThrowExactly<NotImplementedException>();
		trace.Lines.Should().ContainSingle();
	}

	[Fact]
	public void aborted_document_does_not_throw()
	{
		//Arrange
		var document = GfxDocument.CreatePdf(new FailingStream { WritableBytes = 0 });
		DrawPage(document);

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

	[Fact]
	public void pages_after_a_failed_write_do_not_throw()
	{
		//Arrange
		using var document = GfxDocument.CreatePdf(new FailingStream { WritableBytes = 0 });

		//Act
		var draw = () =>
		{
			for (var i = 0; i < 3; i++)
				DrawPage(document);
		};

		//Assert
		draw.Should().NotThrow();
		FluentActions.Invoking(() => document.Close()).Should().ThrowExactly<IOException>();
	}

	[Fact]
	public void serialize_throws_the_exception_of_the_stream()
	{
		//Arrange
		using var picture = CreateTestPicture();
		using var expected = picture.Serialize();
		using var disposed = new GfxManagedWStream(DisposedStream());
		using var own = new WStream(() => throw new NotImplementedException());

		//Act + Assert
		foreach (var writable in new[] { 0, 1, expected.Size / 2, expected.Size - 1 })
		{
			using var stream = new GfxManagedWStream(new FailingStream { WritableBytes = writable });
			FluentActions.Invoking(() => picture.Serialize(new FailingStream { WritableBytes = writable })).Should().ThrowExactly<IOException>().Which.StackTrace.Should().Contain(nameof(FailingStream) + ".Write(");
			FluentActions.Invoking(() => picture.Serialize(stream)).Should().ThrowExactly<IOException>();
		}
		FluentActions.Invoking(() => picture.Serialize(DisposedStream())).Should().ThrowExactly<ObjectDisposedException>();
		FluentActions.Invoking(() => picture.Serialize(disposed)).Should().ThrowExactly<ObjectDisposedException>();
		FluentActions.Invoking(() => picture.Serialize(own)).Should().ThrowExactly<NotImplementedException>();
		trace.Lines.Should().BeEmpty("the caller has the exceptions");

		var good = new FailingStream { ThrowsOnPosition = true, ThrowsOnFlush = true };
		picture.Serialize(good);
		good.Written.AsSpan().SequenceEqual(expected.AsSpan()).Should().BeTrue();

		static Stream DisposedStream()
		{
			var stream = new MemoryStream();
			stream.Dispose();
			return stream;
		}
	}

	[Fact]
	public void stream_that_works_again_does_not_throw_the_old_exception()
	{
		//Arrange
		var output = new FailingStream { WritableBytes = 0 };
		using var stream = new GfxManagedWStream(output);
		using var picture = CreateTestPicture();
		using var failed = GfxDocument.CreatePdf(stream);
		DrawPage(failed);
		stream.Write8(1).Should().BeFalse();

		//Act + Assert
		FluentActions.Invoking(() => picture.Serialize(stream)).Should().ThrowExactly<IOException>();
		output.IsRepaired = true;
		FluentActions.Invoking(() => picture.Serialize(stream)).Should().NotThrow();
		using (var second = GfxDocument.CreatePdf(stream))
		{
			DrawPage(second);
			FluentActions.Invoking(() => second.Close()).Should().NotThrow();
		}
		FluentActions.Invoking(() => failed.Close()).Should().ThrowExactly<IOException>("its own pages were lost");
		stream.watches.Should().BeEmpty();
	}

	[Fact]
	public void svg_canvas_writes_the_exception_to_the_trace()
	{
		//Arrange
		var output = new FailingStream { WritableBytes = 0 };

		//Act
		var save = () =>
		{
			using var canvas = GfxSvgCanvas.Create(GfxRect.Create(100, 100), output);
			DrawTestBitmap(canvas, 100, 100);
		};

		//Assert
		save.Should().NotThrow();
		output.Failures.Should().BeGreaterThan(1);
		trace.Lines.Should().ContainSingle();
	}

	[Fact]
	public void encoding_still_returns_false()
	{
		//Arrange
		using var bitmap = CreateTestBitmap();

		//Act + Assert
		bitmap.Encode(new FailingStream { WritableBytes = 0 }, GfxEncodedImageFormat.Png, 100).Should().BeFalse();
		trace.Lines.Should().ContainSingle();
	}

	// XPS needs Windows.
	[Fact]
	public void xps_document_throws_like_a_pdf_document()
	{
		//Arrange
		SkipOnPlatform(!SupportsXps, "This platform has no XPS documents.");
		using var document = GfxDocument.CreateXps(new FailingStream { WritableBytes = 0 });
		DrawPage(document);

		//Act
		Action close = () => document.Close();

		//Assert
		close.Should().ThrowExactly<IOException>();
	}

	[Fact]
	public void document_that_cannot_be_made_leaves_the_stream_alone()
	{
		//Arrange
		SkipOnPlatform(SupportsXps, "This platform has XPS documents.");
		using var stream = new GfxManagedWStream(new MemoryStream());

		//Act
		var document = GfxDocument.CreateXps(stream);

		//Assert
		document.Should().BeNull();
		stream.watches.Should().BeEmpty();
	}

	private static void DrawPage(GfxDocument document)
	{
		DrawTestBitmap(document.BeginPage(100, 100), 100, 100);
		document.EndPage();
	}

	/// <summary>Every write throws, with its number.</summary>
	private sealed class NumberingStream : MemoryStream
	{
		public int Writes { get; private set; }

		public override void Write(byte[] buffer, int offset, int count) =>
			throw new IOException((++Writes).ToString());
	}

	/// <summary>A stream class of an application.</summary>
	private sealed class WStream(Func<bool> write) : GfxAbstractManagedWStream
	{
		public int Writes { get; private set; }

		protected internal override bool OnWrite(IntPtr buffer, IntPtr size)
		{
			Writes++;
			return write();
		}

		protected internal override void OnFlush()
		{
		}

		protected internal override IntPtr OnBytesWritten() => 0;
	}
}
