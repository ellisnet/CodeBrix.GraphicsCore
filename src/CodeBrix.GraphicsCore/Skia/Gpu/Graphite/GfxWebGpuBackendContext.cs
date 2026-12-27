using System;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Supplies the Dawn (WebGPU) instance, device, and queue used to create a Dawn-backed <see cref="T:CodeBrix.GraphicsCore.Skia.GfxGpuContext" />.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// Populate the <xref:CodeBrix.GraphicsCore.Skia.GfxWebGpuBackendContext.Instance>, <xref:CodeBrix.GraphicsCore.Skia.GfxWebGpuBackendContext.Device>, and <xref:CodeBrix.GraphicsCore.Skia.GfxWebGpuBackendContext.Queue> handles, then pass this object to <xref:CodeBrix.GraphicsCore.Skia.GfxGpuContext.CreateWebGpu(CodeBrix.GraphicsCore.Skia.GfxWebGpuBackendContext)>. You can dispose it as soon as the context has been created.
///
/// On non-yielding environments such as the browser (WASM), the Dawn event loop cannot be pumped from inside a managed call frame, so synchronous submits are rejected; drive readbacks with <xref:CodeBrix.GraphicsCore.Skia.GfxGpuContext.CheckAsyncWorkCompletion> instead.
/// ]]></format></remarks>
public unsafe class GfxWebGpuBackendContext : IDisposable
{
	private static readonly OSPlatform Browser = OSPlatform.Create ("BROWSER");

	/// <summary>Initializes a new instance of the <see cref="GfxWebGpuBackendContext" /> class.</summary>
	/// <remarks />
	public GfxWebGpuBackendContext ()
	{
	}

	/// <summary>Gets or sets the handle to the WebGPU instance.</summary>
	/// <value>A handle to the WebGPU instance.</value>
	/// <remarks />
	public IntPtr Instance { get; set; }

	/// <summary>Gets or sets the handle to the WebGPU device.</summary>
	/// <value>A handle to the WebGPU device.</value>
	/// <remarks />
	public IntPtr Device   { get; set; }

	/// <summary>Gets or sets the handle to the WebGPU queue.</summary>
	/// <value>A handle to the WebGPU queue.</value>
	/// <remarks />
	public IntPtr Queue    { get; set; }

	// True only on browser/WASM where the Dawn event loop cannot be
	// pumped from inside a managed call stack. Not user-settable —
	// see the class-level remarks for the constraint this imposes
	// on Submit(Sync=true).
	internal bool IsNonYielding => RuntimeInformation.IsOSPlatform (Browser);

	internal GfxWebGpuBackendContextInit ToNative ()
	{
		if (Instance == IntPtr.Zero)
			throw new InvalidOperationException ($"{nameof (Instance)} must be set before materializing the backend context.");
		if (Device == IntPtr.Zero)
			throw new InvalidOperationException ($"{nameof (Device)} must be set before materializing the backend context.");
		if (Queue == IntPtr.Zero)
			throw new InvalidOperationException ($"{nameof (Queue)} must be set before materializing the backend context.");
		return new GfxWebGpuBackendContextInit {
			Instance    = (void*)Instance,
			Device      = (void*)Device,
			Queue       = (void*)Queue,
			NonYielding = IsNonYielding,
		};
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxWebGpuBackendContext" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks />
	protected virtual void Dispose (bool disposing)
	{
	}

	/// <summary>Releases the resources used by the current instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxWebGpuBackendContext" /> class.</summary>
	/// <remarks />
	public void Dispose ()
	{
		Dispose (disposing: true);
		GC.SuppressFinalize (this);
	}
}
