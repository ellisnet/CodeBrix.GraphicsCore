using System;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native.Interop;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	// CodeBrix.GraphicsCore: make the first P/Invoke into the native library a harmless one, so that a missing
	// native library is reported as a GraphicsCoreNativeLibraryException naming the platform package to add.
	static HarfBuzzApi ()
	{
		// One DllImportResolver serves the whole assembly (it lives with the WebGPU loader); install it first.
		WgpuLibrary.EnsureResolverInstalled ();

		try {
			hb_version_string ();
		} catch (DllNotFoundException ex) {
			throw NativeLibraryLoadFailure.Create (HARFBUZZ, ex);
		}
	}

	private const string HARFBUZZ = GraphicsCoreNativeLibraries.HarfBuzzLibraryName;
}
