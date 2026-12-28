using System;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

public sealed unsafe class GfxGpuContextTests : GfxTest
{
	[Fact]
	public void IsDeviceLost_is_true_after_the_device_was_destroyed ()
	{
		//Arrange
		using var gpu = CreateDevice ();
		using var graphite = CreateContext (gpu);

		//Act
		var before = graphite.IsDeviceLost;
		WebGpu.Native.WebGpu.DeviceDestroy (gpu.Device);

		//Assert
		before.Should ().BeFalse ();
		graphite.IsDeviceLost.Should ().BeTrue ();
	}

	[Fact]
	public void IsDeviceLost_is_true_after_a_loss_the_engine_found_itself ()
	{
		//Arrange
		using var gpu = CreateDevice ();
		using var graphite = CreateContext (gpu);
		delegate* unmanaged[Cdecl]<Device, DeviceLostReason, StringView, void> forceLoss;
		fixed (byte* name = "wgpuDeviceForceLoss"u8)
			forceLoss = (delegate* unmanaged[Cdecl]<Device, DeviceLostReason, StringView, void>)WebGpu.Native.WebGpu.GetProcAddress (WgpuString.FromPinned (name, 19));
		Assert.SkipWhen (forceLoss == null, "This engine cannot be made to lose a device.");

		//Act
		var before = graphite.IsDeviceLost;
		fixed (byte* message = "lost by the test"u8)
			forceLoss (gpu.Device, DeviceLostReason.Unknown, WgpuString.FromPinned (message, 16));

		//Assert
		before.Should ().BeFalse ();
		graphite.IsDeviceLost.Should ().BeTrue ();
		graphite.Submit ();
		graphite.IsDeviceLost.Should ().BeTrue ();
	}

	private static WebGpuDevice CreateDevice ()
	{
		NativeLibraryPresence.RequireNative ();
		var created = WebGpuDevice.TryCreate (new WebGpuDeviceOptions { Label = nameof (GfxGpuContextTests), UncapturedError = (_, _) => { } }, out var gpu, out var reason);
		Assert.SkipUnless (created, "This machine has no usable adapter: " + reason);
		return gpu;
	}

	private static GfxGpuContext CreateContext (WebGpuDevice gpu)
	{
		using var backend = new GfxWebGpuBackendContext {
			Instance = gpu.Instance.Handle,
			Device = gpu.Device.Handle,
			Queue = gpu.Queue.Handle,
		};
		var graphite = GfxGpuContext.CreateWebGpu (backend);
		graphite.Should ().NotBeNull ();
		return graphite;
	}
}
