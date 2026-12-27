using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Desktop;

/// <summary>The scene-graph operations, as calls into CodeBrixSkia.</summary>
internal sealed unsafe partial class DesktopSceneGraphApi : NativeSceneGraphApi
{
	internal static unsafe partial class Native
	{
		private const string SKIA = GraphicsCoreNativeLibraries.SkiaLibraryName;
	}
}
