using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Engine = CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>Device requests, and the application's log.</summary>
internal sealed unsafe partial class AndroidWebGpu
{
    /// <remarks>
    /// Features are asked for by what the engine needs to give them. A device without an uncaptured-error
    /// callback gets one that logs, see <see cref="UncapturedErrorLog" />.
    /// </remarks>
    internal override Future AdapterRequestDevice(Adapter adapter, DeviceDescriptor* descriptor, RequestDeviceCallbackInfo callbackInfo)
    {
        DeviceDescriptor request = descriptor != null ? *descriptor : default;
        if (shared is DeviceSharing)
        {
            callbackInfo = NoteDevice(callbackInfo);
            request.DeviceLostCallbackInfo = NoteLoss(request.DeviceLostCallbackInfo);
        }

        UncapturedErrorLog.Install(&request);

        List<FeatureName> features = new List<FeatureName>();
        for (nuint index = 0; index < request.RequiredFeatureCount; index++) features.AddRange(Needs(request.RequiredFeatures[index]));

        // The engine calls back before it returns, and keeps nothing of the descriptor.
        fixed (FeatureName* required = CollectionsMarshal.AsSpan(features))
        {
            request.RequiredFeatureCount = (nuint)features.Count;
            request.RequiredFeatures = required;
            return new Future
            {
                Id = Engine.WebGpu.AdapterRequestDevice(
                    new Engine.Adapter(adapter.Handle), (Engine.DeviceDescriptor*)&request, Unsafe.BitCast<RequestDeviceCallbackInfo, Engine.RequestDeviceCallbackInfo>(callbackInfo)).Id,
            };
        }
    }

    // Tells the sharing code of the new device before the application's callback can use it.
    private static RequestDeviceCallbackInfo NoteDevice(RequestDeviceCallbackInfo callbackInfo)
    {
        if (callbackInfo.Callback == null) return callbackInfo;
        RequestDeviceCallbackInfo* application = (RequestDeviceCallbackInfo*)NativeMemory.Alloc((nuint)sizeof(RequestDeviceCallbackInfo));
        *application = callbackInfo;
        return new RequestDeviceCallbackInfo { NextInChain = callbackInfo.NextInChain, Mode = callbackInfo.Mode, Callback = &OnDevice, Userdata1 = application };
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnDevice(RequestDeviceStatus status, Device device, StringView message, void* userdata1, void* userdata2)
    {
        RequestDeviceCallbackInfo application = *(RequestDeviceCallbackInfo*)userdata1;
        NativeMemory.Free(userdata1);
        try
        {
            if (status == RequestDeviceStatus.Success && !device.IsNull) SharedGpuDevice.DeviceCreated(new Engine.Device(device.Handle));
        }
        catch (Exception exception)
        {
            // An exception must never cross into native code. The device works, but Skia cannot draw into its textures.
            Trace.TraceError("CodeBrix.GraphicsCore: the textures of a WebGPU device cannot be shared with Skia: " + exception.Message);
        }

        application.Callback(status, device, message, application.Userdata1, application.Userdata2);
    }

    // Tells the sharing code of a loss before the application hears of it, or when it does not want to. The engine calls a device's callback once.
    private static DeviceLostCallbackInfo NoteLoss(DeviceLostCallbackInfo callbackInfo)
    {
        if (callbackInfo.Callback == null) callbackInfo.Mode = CallbackMode.AllowSpontaneous;
        DeviceLostCallbackInfo* application = (DeviceLostCallbackInfo*)NativeMemory.Alloc((nuint)sizeof(DeviceLostCallbackInfo));
        *application = callbackInfo;
        return new DeviceLostCallbackInfo { NextInChain = callbackInfo.NextInChain, Mode = callbackInfo.Mode, Callback = &OnDeviceLost, Userdata1 = application };
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnDeviceLost(Device* device, DeviceLostReason reason, StringView message, void* userdata1, void* userdata2)
    {
        DeviceLostCallbackInfo application = *(DeviceLostCallbackInfo*)userdata1;
        NativeMemory.Free(userdata1);

        // Without a device it was released, and with this reason it lives on: only the instance is gone.
        if (device != null && reason != DeviceLostReason.CallbackCancelled) SharedGpuDevice.Find(new Engine.Device(device->Handle))?.MarkLost(byItself: reason != DeviceLostReason.Destroyed);
        if (application.Callback != null) application.Callback(device, reason, message, application.Userdata1, application.Userdata2);
    }

    internal override void SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback, void* userdata)
    {
        UncapturedErrorLog.SetLogCallback(callback, userdata);
        Engine.WebGpu.SetLogCallback((delegate* unmanaged[Cdecl]<Engine.LogLevel, Engine.StringView, void*, void>)callback, userdata);
    }

    internal override void SetLogLevel(LogLevel level)
    {
        UncapturedErrorLog.SetLogLevel(level);
        Engine.WebGpu.SetLogLevel((Engine.LogLevel)level);
    }
}
