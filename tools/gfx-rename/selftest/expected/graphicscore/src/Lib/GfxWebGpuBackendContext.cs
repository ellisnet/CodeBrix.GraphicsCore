/// <summary>The Dawn device. See <xref:CodeBrix.GraphicsCore.Skia.GfxWebGpuBackendContext.Instance>.</summary>
public class GfxWebGpuBackendContext
{
	public IntPtr Instance { get; set; }
	void Check () { if (Instance == IntPtr.Zero) throw new Exception ($"{nameof (Instance)} must be set"); }
	GfxGpuContext Make () => GfxGpuContext.CreateWebGpu (this);
}
