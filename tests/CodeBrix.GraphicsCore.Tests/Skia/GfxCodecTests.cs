using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxCodecTests : GfxTest
{
	[Fact]
	public void min_buffered_bytes_needed_has_a_value()
		=> (GfxCodec.MinBufferedBytesNeeded > 0).Should().BeTrue();

	// Each header makes the decoder fail through libjpeg's/libpng's
	// setjmp/longjmp error recovery, which used to kill the process on win-x64.
	[Theory]
	// JPEG SOF0 with a zero height.
	[InlineData(GfxCodecResult.InvalidInput, new byte[] {
		0xFF, 0xD8, 0xFF, 0xC0, 0x00, 0x0B, 0x08, 0x00, 0x00, 0x00, 0x10, 0x01, 0x01, 0x11, 0x00, 0xFF, 0xD9 })]
	// PNG IHDR with a zero width (valid CRC).
	[InlineData(GfxCodecResult.IncompleteInput, new byte[] {
		0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
		0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x01, 0x08, 0x02, 0x00, 0x00, 0x00, 0x7F, 0xB5, 0x38, 0xE0 })]
	public void issue_5645_malformed_header_returns_null(GfxCodecResult expectedResult, byte[] bytes)
	{
		//Arrange
		using var stream = new GfxMemoryStream(bytes);
		//Act
		using var codec = GfxCodec.Create(stream, out var result);

		//Assert
		codec.Should().BeNull();
		result.Should().Be(expectedResult);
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
}
