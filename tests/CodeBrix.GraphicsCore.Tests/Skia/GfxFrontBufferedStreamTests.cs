using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxFrontBufferedStreamTests : GfxTest
{
	private Stream CreateNonSeekableReadOnlyStream(Stream stream, int bufferSize)
	{
		var nonSeekable = new NonSeekableReadOnlyStream(stream);
		var buffered = new GfxFrontBufferedStream(nonSeekable, bufferSize);
		return buffered;
	}

	private readonly byte[] TwentyBytes = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };

	[Fact]
	public void only_read_works()
	{
		//Arrange
		var ms = new MemoryStream(TwentyBytes);
		var buffered = CreateNonSeekableReadOnlyStream(ms, 10);

		//Act
		var buffer = new byte[7];
		//Act + Assert
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7 });

		buffer = new byte[7];
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 8, 9, 10, 11, 12, 13, 14 });

		buffer = new byte[7];
		buffered.Read(buffer, 0, 7).Should().Be(6);
		buffer.Should().Equal(new byte[] { 15, 16, 17, 18, 19, 20, 0 });
	}

	[Fact]
	public void rewind_in_buffer_works()
	{
		//Arrange
		var ms = new MemoryStream(TwentyBytes);
		var buffered = CreateNonSeekableReadOnlyStream(ms, 10);

		//Act
		// read
		var buffer = new byte[7];
		//Act + Assert
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7 });

		// rewind
		buffered.Position = 0;

		// re-read (from the internal buffer)
		buffer = new byte[7];
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7 });

		// continue reading
		buffer = new byte[7];
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 8, 9, 10, 11, 12, 13, 14 });
	}

	[Fact]
	public void seek_in_buffer_works()
	{
		//Arrange
		var ms = new MemoryStream(TwentyBytes);
		var buffered = CreateNonSeekableReadOnlyStream(ms, 10);

		//Act
		// read
		var buffer = new byte[7];
		//Act + Assert
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7 });

		// rewind
		buffered.Position = 2;

		// re-read (from the internal buffer and the stream)
		buffer = new byte[7];
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 3, 4, 5, 6, 7, 8, 9 });
	}

	[Fact]
	public void read_past_buffer_after_seek_in_buffer_works()
	{
		//Arrange
		var ms = new MemoryStream(TwentyBytes);
		var buffered = CreateNonSeekableReadOnlyStream(ms, 10);

		//Act
		// read
		var buffer = new byte[7];
		//Act + Assert
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7 });

		// rewind
		buffered.Position = 5;

		// re-read (from the internal buffer and the stream)
		buffer = new byte[7];
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 6, 7, 8, 9, 10, 11, 12 });
	}

	[Fact]
	public void rewind_outside_buffer_throws()
	{
		//Arrange
		var ms = new MemoryStream(TwentyBytes);
		var buffered = CreateNonSeekableReadOnlyStream(ms, 10);

		//Act
		// read
		var buffer = new byte[7];
		//Act + Assert
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7 });

		// read past the buffer
		buffer = new byte[7];
		buffered.Read(buffer, 0, 7).Should().Be(7);
		buffer.Should().Equal(new byte[] { 8, 9, 10, 11, 12, 13, 14 });

		// we can't seek after we have passed the buffer
		FluentActions.Invoking(() => buffered.Position = 0).Should().ThrowExactly<InvalidOperationException>();
	}
}
