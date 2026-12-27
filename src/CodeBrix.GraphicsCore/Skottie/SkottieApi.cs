using System;
using CodeBrix.GraphicsCore.Skia.Resources;
using CodeBrix.GraphicsCore.Skia.SceneGraph;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal partial class SkottieApi
{
	private static readonly NativeSkottieApi Backend;

	// CodeBrix.GraphicsCore: these functions live in the same native library as SkiaApi's, so run SkiaApi's native
	// library check (version check, missing-library message) before the first call.
	static SkottieApi ()
	{
		SkiaApi.EnsureInitialized ();
		Backend = NativeBackend.Require (GraphicsCoreNativeLibraries.SkiaLibraryName).CreateSkottieApi ();
	}
}
