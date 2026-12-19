using System.IO;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public partial class DefaultTestConfig : TestConfig
{
	public DefaultTestConfig()
	{
		// the the base paths
		PathRoot = Directory.GetCurrentDirectory();

		// set the test fields
		DefaultFontFamily = IsLinux ? "DejaVu Sans" : "Arial";
		UnicodeFontFamilies =
			IsLinux ? (CodeBrix.GraphicsCore.Skia.Internals.PlatformConfiguration.IsGlibc
				// glibc images resolve emoji via "Symbola" (ttf-ancient-fonts, on the desktop
				// Ubuntu agent), "Noto Emoji" (downloaded into the Azure Linux container image),
				// or "Noto Color Emoji" when the color font package is installed;
				// Alpine/musl images install font-noto-emoji, matching "Noto Color Emoji".
				? new[] { "Symbola", "Noto Emoji", "Noto Color Emoji" }
				: new[] { "Noto Color Emoji" }) :
			IsMac ? new[] { "Apple Color Emoji" } :
			new[] { "Segoe UI Emoji", "Segoe UI Symbol" };
	}
}
