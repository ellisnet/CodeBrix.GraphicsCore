using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal partial class ResourcesApi
{
	// CodeBrix.GraphicsCore: these functions live in the same native library as SkiaApi's, so run SkiaApi's native
	// library check (version check, missing-library message) before the first call.
	static ResourcesApi ()
	{
		SkiaApi.EnsureInitialized ();
	}

	private const string SKIA = GraphicsCoreNativeLibraries.SkiaLibraryName;
}
