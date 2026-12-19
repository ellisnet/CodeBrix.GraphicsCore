using System;
using CodeBrix.GraphicsCore.Skia.Resources;
using CodeBrix.GraphicsCore.Skia.SceneGraph;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal partial class SkottieApi
{
	// CodeBrix.GraphicsCore: these functions live in the same native library as SkiaApi's, so run SkiaApi's native
	// library check (version check, missing-library message) before the first call.
	static SkottieApi ()
	{
		SkiaApi.EnsureInitialized ();
	}

	private const string SKIA = GraphicsCoreNativeLibraries.SkiaLibraryName;
}
