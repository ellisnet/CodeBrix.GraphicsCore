using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia.Internals;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Convenience class used to automatically initialize and uninitialize COM on supported platforms.</summary>
/// <remarks><para>This is only supported on Windows, and is usually not needed. However, when creating a .NET Core app, COM may not be initialized.</para><para>Currently, only <see cref="T:CodeBrix.GraphicsCore.Skia.GfxDocument" /> and more specifically, XPS documents require COM.</para></remarks>
public partial class GfxAutoCoInitialize : IDisposable
{
	private long hResult;

	/// <summary>Initializes COM.</summary>
	/// <remarks />
	public GfxAutoCoInitialize()
	{
		if (PlatformConfiguration.IsWindows)
			hResult = CoInitializeEx(IntPtr.Zero, COINIT_APARTMENTTHREADED | COINIT_DISABLE_OLE1DDE);
		else
			hResult = S_OK;
	}

	/// <summary>Gets a value indicating whether COM is initialized or not.</summary>
	/// <value><see langword="true" /> if COM is initialized; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool Initialized => hResult >= 0 || hResult == RPC_E_CHANGED_MODE;

	/// <summary>Uninitializes COM.</summary>
	/// <remarks />
	public void Uninitialize()
	{
		if (hResult >= 0)
		{
			if (PlatformConfiguration.IsWindows)
				CoUninitialize();

			hResult = -1;
		}
	}

	/// <summary>Uninitializes COM.</summary>
	/// <remarks />
	public void Dispose() => Uninitialize();

	private const long S_OK = 0x00000000L;
	private const long RPC_E_CHANGED_MODE = 0x80010106L;

	private const uint COINIT_MULTITHREADED = 0x0;
	private const uint COINIT_APARTMENTTHREADED = 0x2;
	private const uint COINIT_DISABLE_OLE1DDE = 0x4;
	private const uint COINIT_SPEED_OVER_MEMORY = 0x8;

	[LibraryImport("ole32.dll", SetLastError = true)]
	private static partial long CoInitializeEx(IntPtr pvReserved, uint dwCoInit);
	[LibraryImport("ole32.dll", SetLastError = true)]
	private static partial void CoUninitialize();
}
