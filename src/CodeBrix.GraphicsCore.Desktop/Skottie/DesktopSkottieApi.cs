using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Desktop;

/// <summary>The animation operations, as calls into CodeBrixSkia.</summary>
internal sealed unsafe partial class DesktopSkottieApi : NativeSkottieApi
{
	internal static unsafe partial class Native
	{
		private const string SKIA = GraphicsCoreNativeLibraries.SkiaLibraryName;
	}
}
