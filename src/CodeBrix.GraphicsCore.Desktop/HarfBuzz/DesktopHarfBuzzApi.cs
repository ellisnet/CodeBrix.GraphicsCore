using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Desktop;

/// <summary>The text-shaping operations, as calls into codebrix_harfbuzz.</summary>
internal sealed unsafe partial class DesktopHarfBuzzApi : NativeHarfBuzzApi
{
	/// <summary>Loads codebrix_harfbuzz with a harmless call, so that a missing library is reported before anything else.</summary>
	/// <exception cref="GraphicsCoreNativeLibraryException">The library cannot be loaded.</exception>
	public DesktopHarfBuzzApi ()
	{
		WgpuLibrary.EnsureResolverInstalled ();

		try {
			Native.hb_version_string ();
		} catch (DllNotFoundException ex) {
			throw NativeLibraryLoadFailure.Create (GraphicsCoreNativeLibraries.HarfBuzzLibraryName, ex);
		}
	}

	internal static unsafe partial class Native
	{
		private const string HARFBUZZ = GraphicsCoreNativeLibraries.HarfBuzzLibraryName;
	}
}
