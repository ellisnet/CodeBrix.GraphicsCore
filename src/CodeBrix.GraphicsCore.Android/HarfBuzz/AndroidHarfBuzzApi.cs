using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>The text-shaping operations, carried out by HarfBuzzSharp. One file for each header of HarfBuzz.</summary>
internal sealed unsafe partial class AndroidHarfBuzzApi : NativeHarfBuzzApi
{
	/// <summary>Loads HarfBuzzSharp's native library with a harmless call, so that a missing library is reported before anything else.</summary>
	/// <exception cref="GraphicsCoreNativeLibraryException">The library cannot be loaded.</exception>
	public AndroidHarfBuzzApi ()
	{
		try {
			CheckLibrary ();
		} catch (Exception ex) when (ex is DllNotFoundException || ex is TypeInitializationException { InnerException: DllNotFoundException }) {
			throw LibraryLoadFailure.Create (GraphicsCoreNativeLibraries.HarfBuzzLibraryName, ex.InnerException ?? ex);
		}
	}

	internal static void CheckLibrary () => new HarfBuzzSharp.Buffer ().Dispose ();
}
