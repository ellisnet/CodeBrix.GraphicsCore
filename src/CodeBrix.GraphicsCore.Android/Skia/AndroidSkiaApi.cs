using System;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>The drawing operations, carried out by SkiaSharp. One file for each header of Skia's C API.</summary>
internal sealed unsafe partial class AndroidSkiaApi : NativeSkiaApi
{
	// The oldest SkiaSharp this library works with: 4.159.0.
	private static readonly Version OldestNative = new Version (159, 0);

	/// <summary>Loads SkiaSharp's native library and refuses a SkiaSharp that is too old.</summary>
	/// <exception cref="GraphicsCoreNativeLibraryException">The library cannot be loaded.</exception>
	/// <exception cref="InvalidOperationException">SkiaSharp is too old.</exception>
	public AndroidSkiaApi ()
	{
		try {
			CheckVersion ();
		} catch (Exception ex) when (ex is DllNotFoundException || ex is TypeInitializationException { InnerException: DllNotFoundException }) {
			throw LibraryLoadFailure.Create (GraphicsCoreNativeLibraries.SkiaLibraryName, ex.InnerException ?? ex);
		}
	}

	internal static void CheckVersion () =>
		CheckVersion (SkiaSharp.SkiaSharpVersion.Native, true);

	internal static bool CheckVersion (Version version, bool throwIfTooOld)
	{
		if (version < OldestNative && throwIfTooOld)
			throw new InvalidOperationException (
				$"CodeBrix.GraphicsCore.Android needs SkiaSharp 4.{OldestNative.Major}.0 or later. The application has a SkiaSharp whose native library is version {version}.");
		return version >= OldestNative;
	}
}
