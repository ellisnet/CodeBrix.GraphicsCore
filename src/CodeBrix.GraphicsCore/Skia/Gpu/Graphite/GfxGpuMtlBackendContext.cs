using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Supplies the Metal device and command queue used to create a Metal-backed <see cref="T:CodeBrix.GraphicsCore.Skia.GfxGpuContext" />.</summary>
/// <remarks><format type="text/markdown"><![CDATA[
/// ## Remarks
///
/// Populate the <xref:CodeBrix.GraphicsCore.Skia.GfxGpuMtlBackendContext.MtlDevice> and <xref:CodeBrix.GraphicsCore.Skia.GfxGpuMtlBackendContext.MtlQueue> handles, then pass this object to <xref:CodeBrix.GraphicsCore.Skia.GfxGpuContext.CreateMetal(CodeBrix.GraphicsCore.Skia.GfxGpuMtlBackendContext)>. You can dispose it as soon as the context has been created.
///
/// On Apple platforms you can also assign the strongly typed `Device` and `Queue` properties instead of raw handles.
/// ]]></format></remarks>
public unsafe class GfxGpuMtlBackendContext : IDisposable
{
	private IntPtr mtlDevice;
	private IntPtr mtlQueue;

	/// <summary>Initializes a new instance of the <see cref="GfxGpuMtlBackendContext" /> class.</summary>
	/// <remarks />
	public GfxGpuMtlBackendContext ()
	{
	}

	/// <summary>Gets or sets the handle to the Metal device.</summary>
	/// <value>A handle to the Metal device.</value>
	/// <remarks />
	public IntPtr MtlDevice {
		get => mtlDevice;
		set {
			mtlDevice = value;
		}
	}

	/// <summary>Gets or sets the handle to the Metal command queue.</summary>
	/// <value>A handle to the Metal command queue.</value>
	/// <remarks />
	public IntPtr MtlQueue {
		get => mtlQueue;
		set {
			mtlQueue = value;
		}
	}


	internal GfxGpuMtlBackendContextInit ToNative ()
	{
		if (MtlDevice == IntPtr.Zero)
			throw new InvalidOperationException ($"{nameof (MtlDevice)} must be set before materializing the backend context.");
		if (MtlQueue == IntPtr.Zero)
			throw new InvalidOperationException ($"{nameof (MtlQueue)} must be set before materializing the backend context.");
		return new GfxGpuMtlBackendContextInit {
			Device = (void*)MtlDevice,
			Queue  = (void*)MtlQueue,
		};
	}

	/// <summary>Releases the unmanaged resources used by the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxGpuMtlBackendContext" /> and optionally releases the managed resources.</summary>
	/// <param name="disposing"><see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
	/// <remarks />
	protected virtual void Dispose (bool disposing)
	{
	}

	/// <summary>Releases the resources used by the current instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxGpuMtlBackendContext" /> class.</summary>
	/// <remarks />
	public void Dispose ()
	{
		Dispose (disposing: true);
		GC.SuppressFinalize (this);
	}
}
