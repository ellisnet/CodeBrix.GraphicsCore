using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal partial class ResourcesApi
{
	private static readonly NativeResourcesApi Backend;

	// CodeBrix.GraphicsCore: these functions live in the same native library as SkiaApi's, so run SkiaApi's native
	// library check (version check, missing-library message) before the first call.
	static ResourcesApi ()
	{
		SkiaApi.EnsureInitialized ();
		Backend = NativeBackend.Require (GraphicsCoreNativeLibraries.SkiaLibraryName).CreateResourcesApi ();
	}
}
