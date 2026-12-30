using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>The exception of a stream that native code was using goes to the trace.</summary>
[Collection(nameof(RunAloneCollection))]
public sealed class GfxManagedStreamTraceTests : GfxTest
{
	[Fact]
	public void first_exception_of_each_stream_goes_to_the_trace()
	{
		//Arrange
		using var trace = new TraceRecorder();
		using var stream = new GfxManagedStream(new FailingStream(new byte[10]) { ReadableBytes = 0 });
		using var output = new GfxManagedWStream(new FailingStream { WritableBytes = 0 });

		//Act
		for (var i = 0; i < 3; i++)
		{
			stream.Read(new byte[4], 4).Should().Be(0);
			output.Write8(1).Should().BeFalse();
		}

		//Assert
		trace.Lines.Should().HaveCount(2);
		trace.Lines[0].Should().StartWith("CodeBrix.GraphicsCore: an exception in GfxManagedStream.OnRead,").And.Contain("System.IO.IOException: The stream of the test fails.").And.Contain(nameof(FailingStream) + ".Read(");
		trace.Lines[1].Should().StartWith("CodeBrix.GraphicsCore: an exception in GfxManagedWStream.OnWrite,").And.Contain("System.IO.IOException");
	}

	[Fact]
	public void trace_listener_that_throws_does_no_harm()
	{
		//Arrange
		using var trace = new TraceRecorder { Throws = true };

		//Act
		var codec = GfxCodec.Create(new FailingStream(new byte[100]) { ReadableBytes = 0, ThrowsOnDispose = true });

		//Assert
		codec.Should().BeNull();
		trace.Lines.Should().NotBeEmpty();
	}
}
