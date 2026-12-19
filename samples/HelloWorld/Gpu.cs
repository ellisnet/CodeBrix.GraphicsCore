using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace HelloWorld;

/// <summary>
/// The two asynchronous WebGPU requests - an adapter and a device - made synchronous by pumping the instance's events
/// until their callbacks have answered.
/// </summary>
internal static unsafe class Gpu
{
    /// <summary>Requests the default adapter.</summary>
    /// <param name="instance">The WebGPU instance.</param>
    /// <returns>The adapter.</returns>
    /// <exception cref="InvalidOperationException">No adapter was found (for example, no Vulkan driver).</exception>
    public static Adapter RequestAdapter(Instance instance)
    {
        nint result = 0;
        RequestAdapterOptions options = default;
        RequestAdapterCallbackInfo info = new RequestAdapterCallbackInfo
            { Mode = CallbackMode.AllowProcessEvents, Callback = &OnAdapter, Userdata1 = &result };
        WebGpu.InstanceRequestAdapter(instance, &options, info);
        while (result == 0) WebGpu.InstanceProcessEvents(instance);
        if (result == -1) throw new InvalidOperationException("No WebGPU adapter.");
        return new Adapter(result);
    }

    /// <summary>Requests a device on the adapter; WebGPU errors nobody captured are printed to standard error.</summary>
    /// <param name="instance">The WebGPU instance.</param>
    /// <param name="adapter">The adapter.</param>
    /// <returns>The device.</returns>
    /// <exception cref="InvalidOperationException">The adapter gave no device.</exception>
    public static Device RequestDevice(Instance instance, Adapter adapter)
    {
        nint result = 0;
        DeviceDescriptor descriptor = default;
        descriptor.UncapturedErrorCallbackInfo.Callback = &OnError;
        RequestDeviceCallbackInfo info = new RequestDeviceCallbackInfo
            { Mode = CallbackMode.AllowProcessEvents, Callback = &OnDevice, Userdata1 = &result };
        WebGpu.AdapterRequestDevice(adapter, &descriptor, info);
        while (result == 0) WebGpu.InstanceProcessEvents(instance);
        if (result == -1) throw new InvalidOperationException("No WebGPU device.");
        return new Device(result);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnAdapter(RequestAdapterStatus status, Adapter adapter, StringView message, void* userdata1, void* userdata2)
        => *(nint*)userdata1 = status == RequestAdapterStatus.Success ? adapter.Handle : -1;

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnDevice(RequestDeviceStatus status, Device device, StringView message, void* userdata1, void* userdata2)
        => *(nint*)userdata1 = status == RequestDeviceStatus.Success ? device.Handle : -1;

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnError(Device* device, ErrorType type, StringView message, void* userdata1, void* userdata2)
        => Console.Error.WriteLine(type + ": " + WgpuString.ToManaged(message));
}
