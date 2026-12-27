/// <summary>The Dawn device. See <xref:CodeBrix.GraphicsCore.Skia.SKGraphiteDawnBackendContext.WgpuInstance>.</summary>
public class SKGraphiteDawnBackendContext
{
	public IntPtr WgpuInstance { get; set; }
	void Check () { if (WgpuInstance == IntPtr.Zero) throw new Exception ($"{nameof (WgpuInstance)} must be set"); }
	SKGraphiteContext Make () => SKGraphiteContext.CreateDawn (this);
}
