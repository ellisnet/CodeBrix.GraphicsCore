using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

/// <summary>The test of <see cref="GfxImage" /> that measures the memory of the whole process, and so must run alone.</summary>
[Collection(nameof(RunAloneCollection))]
public class ImageMemoryTests : GfxTest
{
	[Fact]
	public void failed_raster_create_does_not_leak_pixel_buffer()
	{
		//Arrange
		// The leak is measured via System.Diagnostics.Process.PrivateMemorySize64, which is
		// not supported on WASM (no System.Diagnostics.Process), iOS or Mac Catalyst. The fix
		// itself is platform-agnostic and still exercised by the desktop and Android legs.
		SkipOnPlatform(IsBrowser || IsIOS || IsMacCatalyst,
			"System.Diagnostics.Process.PrivateMemorySize64 is not supported on WASM, iOS or Mac Catalyst");

		//Act
		// An Rgba8888 info with an Unknown alpha type has a positive BytesSize but is
		// rejected by Skia, so sk_image_new_raster returns null. GfxImage.Create must free
		// the CoTaskMem pixel buffer it allocated, otherwise every failed call leaks it.
		var info = new GfxImageInfo(1024, 1024, GfxColorType.Rgba8888, GfxAlphaType.Unknown);
		//Act + Assert
		(info.BytesSize > 0).Should().BeTrue();

		// sanity: creation really does fail for this info
		GfxImage.Create(info).Should().BeNull();

		CollectGarbage();

		using var process = System.Diagnostics.Process.GetCurrentProcess();
		process.Refresh();
		var before = process.PrivateMemorySize64;

		const int count = 200;
		for (var i = 0; i < count; i++)
		{
			var image = GfxImage.Create(info);
			image.Should().BeNull();
		}

		CollectGarbage();

		process.Refresh();
		var grownBytes = process.PrivateMemorySize64 - before;
		var allocatedBytes = (long)count * info.BytesSize; // ~400 MB if leaked

		// If the buffer leaks, growth is a large fraction of allocatedBytes. When freed
		// correctly, growth stays near zero. Use a generous threshold to avoid flakiness.
		(grownBytes < allocatedBytes / 4).Should().BeTrue($"Private memory grew {grownBytes / (1024 * 1024)} MB over {count} failed GfxImage.Create calls (~{allocatedBytes / (1024 * 1024)} MB allocated) - the pixel buffer is leaking.");
	}
}
