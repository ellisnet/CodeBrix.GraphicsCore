using System;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Desktop;

/// <summary>The drawing operations, as calls into CodeBrixSkia.</summary>
internal sealed unsafe partial class DesktopSkiaApi : NativeSkiaApi
{
	/// <summary>Loads CodeBrixSkia and refuses it when its version does not fit the main library.</summary>
	/// <exception cref="GraphicsCoreNativeLibraryException">The library cannot be loaded.</exception>
	/// <exception cref="InvalidOperationException">The library is incompatible.</exception>
	public DesktopSkiaApi ()
	{
		WgpuLibrary.EnsureResolverInstalled ();

		try {
			GfxSkiaVersion.CheckNativeLibraryCompatible (GfxSkiaVersion.NativeMinimum, ReadVersion (), true);
		} catch (DllNotFoundException ex) {
			throw NativeLibraryLoadFailure.Create (GraphicsCoreNativeLibraries.SkiaLibraryName, ex);
		}
	}

	private static Version ReadVersion ()
	{
		try {
			return new Version (Native.sk_version_get_milestone (), Native.sk_version_get_increment ());
		} catch (EntryPointNotFoundException) {
			return new Version (0, 0);
		}
	}

	internal static unsafe partial class Native
	{
		private const string SKIA = GraphicsCoreNativeLibraries.SkiaLibraryName;
	}
}
