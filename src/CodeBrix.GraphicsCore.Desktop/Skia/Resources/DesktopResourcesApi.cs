using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Desktop;

/// <summary>The resource-provider operations, as calls into CodeBrixSkia.</summary>
internal sealed unsafe partial class DesktopResourcesApi : NativeResourcesApi
{
	internal static unsafe partial class Native
	{
		private const string SKIA = GraphicsCoreNativeLibraries.SkiaLibraryName;
	}
}
