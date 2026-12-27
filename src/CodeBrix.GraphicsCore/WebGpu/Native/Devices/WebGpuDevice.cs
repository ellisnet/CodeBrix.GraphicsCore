using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// A ready WebGPU instance, adapter, device and queue in one call, on the adapter a <see cref="WebGpuRenderPath" />
/// calls for - for applications that use Skia Graphite or the WebGPU API directly (CodeBrix.GraphicsCore.Graphics3D's
/// <c>GraphicsContext</c> does the same for its own users, and can share this device through <c>GraphicsContext.Wrap</c>).
/// </summary>
/// <remarks>
/// <para>
/// The object owns all four handles and releases them on <see cref="Dispose" />. Reading a handle takes no reference
/// (the <see cref="IWebGpuDeviceSource" /> contract): a consumer that keeps one longer takes its own reference.
/// </para>
/// <para>
/// <see cref="ActiveRenderPath" /> says whether the device runs on a hardware GPU or on the software adapter; it is
/// decided once, at creation.
/// </para>
/// </remarks>
public sealed unsafe class WebGpuDevice : IWebGpuDeviceSource, IDisposable
{
    private const int PumpAttempts = 5000;
    private static readonly ConcurrentDictionary<long, WebGpuDevice> Registry = new ConcurrentDictionary<long, WebGpuDevice>();
    private static long nextRegistryId;

    private readonly long registryId;
    private readonly Action<ErrorType, string> uncapturedError;
    private readonly Action<DeviceLostReason, string> deviceLost;
    private volatile string lostMessage;

    private WebGpuDevice(WebGpuDeviceOptions options)
    {
        RenderPath = options.RenderPath;
        uncapturedError = options.UncapturedError;
        deviceLost = options.DeviceLost;
        registryId = Interlocked.Increment(ref nextRegistryId);
        Registry[registryId] = this;
    }

    /// <summary>The WebGPU instance (null once disposed).</summary>
    public Instance Instance { get; private set; }

    /// <summary>The adapter the device was created on (null once disposed).</summary>
    public Adapter Adapter { get; private set; }

    /// <summary>The device (null once disposed).</summary>
    public Device Device { get; private set; }

    /// <summary>The device's queue (null once disposed).</summary>
    public Queue Queue { get; private set; }

    /// <summary>The native GPU API the device runs on; <see cref="BackendType.Undefined" /> once disposed.</summary>
    public BackendType Backend { get; private set; }

    /// <summary>True when <see cref="WebGpuDeviceOptions.UncapturedError" /> was given (and so a callback is installed).</summary>
    public bool HasUncapturedErrorHandler => uncapturedError != null;

    /// <summary>The render path that was asked for.</summary>
    public WebGpuRenderPath RenderPath { get; }

    /// <summary>What actually runs: a hardware GPU, or the software (CPU) adapter. Decided once, at creation.</summary>
    public WebGpuActiveRenderPath ActiveRenderPath { get; private set; }

    /// <summary>The adapter's name, vendor, backend and type.</summary>
    public WebGpuAdapterDescription AdapterInfo { get; private set; }

    /// <summary>True once the device has been lost (also after <see cref="Dispose" />, when nothing else holds the device); <see cref="LostReason" /> says why.</summary>
    public bool IsLost => lostMessage != null;

    /// <summary>Why the device was lost, or null.</summary>
    public string LostReason => lostMessage;

    /// <summary>True once <see cref="Dispose" /> has run.</summary>
    public bool IsDisposed { get; private set; }

    /// <summary>Creates a device on the default render path, <see cref="WebGpuRenderPath.GpuAuto" />.</summary>
    /// <returns>The device.</returns>
    /// <exception cref="WgpuException">The native library cannot be loaded, no adapter fits, or the adapter refused a device (the message says why).</exception>
    public static WebGpuDevice Create() => Create(new WebGpuDeviceOptions());

    /// <summary>Creates a device on a render path, with the default options otherwise.</summary>
    /// <param name="renderPath">Where the work should run.</param>
    /// <returns>The device.</returns>
    /// <exception cref="WgpuException">The native library cannot be loaded, no adapter fits, or the adapter refused a device (the message says why).</exception>
    public static WebGpuDevice Create(WebGpuRenderPath renderPath) => Create(new WebGpuDeviceOptions { RenderPath = renderPath });

    /// <summary>Creates a device as the options say.</summary>
    /// <param name="options">The options (null for the defaults).</param>
    /// <returns>The device.</returns>
    /// <exception cref="ArgumentException"><see cref="WebGpuDeviceOptions.RenderPath" /> is not a defined value.</exception>
    /// <exception cref="WgpuException">The native library cannot be loaded, no adapter fits, or the adapter refused a device (the message says why).</exception>
    public static WebGpuDevice Create(WebGpuDeviceOptions options)
    {
        options ??= new WebGpuDeviceOptions();
        if (!Enum.IsDefined(options.RenderPath)) throw new ArgumentException("Unknown render path " + (int)options.RenderPath + ".", nameof(options));
        CodeBrixWebGpuNative.EnsureLoaded();
        if (!TryCreateLoaded(options, out WebGpuDevice device, out string reason)) throw new WgpuException(reason);
        return device;
    }

    /// <summary>Creates a device as the options say, reporting failure instead of throwing.</summary>
    /// <param name="options">The options (null for the defaults).</param>
    /// <param name="device">The device, or null.</param>
    /// <param name="reason">Why there is no device, or null.</param>
    /// <returns>True when the device was created.</returns>
    public static bool TryCreate(WebGpuDeviceOptions options, out WebGpuDevice device, out string reason)
    {
        options ??= new WebGpuDeviceOptions();
        device = null;
        if (!Enum.IsDefined(options.RenderPath))
        {
            reason = "Unknown render path " + (int)options.RenderPath + ".";
            return false;
        }

        try
        {
            CodeBrixWebGpuNative.EnsureLoaded();
        }
        catch (Exception exception) when (exception is WgpuException || exception is DllNotFoundException || exception is EntryPointNotFoundException || exception is BadImageFormatException)
        {
            reason = "The native WebGPU library cannot be used on this platform: " + exception.Message;
            return false;
        }

        return TryCreateLoaded(options, out device, out reason);
    }

    /// <summary>
    /// Releases the queue, device, adapter and instance (each drops this object's reference; the native objects live
    /// on while a consumer holds its own). Safe to call twice.
    /// </summary>
    public void Dispose()
    {
        if (IsDisposed) return;
        IsDisposed = true;
        if (!Queue.IsNull) WebGpu.QueueRelease(Queue);
        if (!Device.IsNull) WebGpu.DeviceRelease(Device);
        if (!Adapter.IsNull) WebGpu.AdapterRelease(Adapter);
        if (!Instance.IsNull) WebGpu.InstanceRelease(Instance);
        Queue = Queue.Null;
        Device = Device.Null;
        Adapter = Adapter.Null;
        Instance = Instance.Null;
        Backend = BackendType.Undefined;
        Registry.TryRemove(registryId, out _);
    }

    /// <summary>Describes the device.</summary>
    /// <returns>For example <c>WebGpuDevice Gpu Intel(R) UHD Graphics (Vulkan, IntegratedGPU)</c>.</returns>
    public override string ToString() => "WebGpuDevice " + ActiveRenderPath + " " + (AdapterInfo != null ? AdapterInfo.ToString() : "unknown adapter") + (IsDisposed ? " (disposed)" : string.Empty);

    private static bool TryCreateLoaded(WebGpuDeviceOptions options, out WebGpuDevice device, out string reason)
    {
        device = null;
        InstanceExtras extras = new InstanceExtras { Backends = options.Backends };
        extras.Chain.SType = InstanceExtras.StructType;
        InstanceDescriptor descriptor = new InstanceDescriptor { NextInChain = &extras.Chain };
        Instance instance = WebGpu.CreateInstance(&descriptor);
        if (instance.IsNull)
        {
            reason = "wgpuCreateInstance returned null for the backends " + options.Backends + ".";
            return false;
        }

        WebGpuDevice candidate = new WebGpuDevice(options) { Instance = instance };
        RequestAdapterOptions request = new RequestAdapterOptions { PowerPreference = options.PowerPreference };
        if (!WebGpuAdapters.TryRequestAdapter(instance, options.RenderPath, request, out Adapter adapter, out WebGpuActiveRenderPath active, out reason))
        {
            candidate.Dispose();
            return false;
        }

        candidate.Adapter = adapter;
        candidate.ActiveRenderPath = active;
        candidate.AdapterInfo = WebGpuAdapterDescription.FromAdapter(adapter);
        Device created = candidate.RequestDevice(options, out string message);
        if (created.IsNull)
        {
            candidate.Dispose();
            reason = "The adapter " + (candidate.AdapterInfo != null ? candidate.AdapterInfo.ToString() : "(unnamed)") + " refused a device ("
                + (string.IsNullOrEmpty(message) ? "no message" : message) + ").";
            return false;
        }

        candidate.Device = created;
        candidate.Queue = WebGpu.DeviceGetQueue(created);
        candidate.Backend = WebGpu.CodebrixDeviceGetBackend(created);
        device = candidate;
        reason = null;
        return true;
    }

    private Device RequestDevice(WebGpuDeviceOptions options, out string message)
    {
        List<FeatureName> features = new List<FeatureName>();
        if (options.RequiredFeatures != null)
        {
            foreach (FeatureName feature in options.RequiredFeatures)
            {
                if (!features.Contains(feature)) features.Add(feature);
            }
        }

        Limits limits = options.RequiredLimits.GetValueOrDefault();
        limits.NextInChain = null;
        byte[] label = options.Label == null ? null : Encoding.UTF8.GetBytes(options.Label);
        FeatureName[] featureArray = features.ToArray();
        RequestState state = default;
        fixed (FeatureName* featureList = featureArray)
        fixed (byte* labelBytes = label)
        {
            DeviceDescriptor descriptor = default;
            descriptor.Label = label == null ? WgpuString.Null : WgpuString.FromPinned(labelBytes, label.Length);
            descriptor.RequiredFeatureCount = (nuint)featureArray.Length;
            descriptor.RequiredFeatures = featureArray.Length == 0 ? null : featureList;
            descriptor.RequiredLimits = options.RequiredLimits.HasValue ? &limits : null;
            descriptor.DeviceLostCallbackInfo.Mode = CallbackMode.AllowSpontaneous;
            descriptor.DeviceLostCallbackInfo.Callback = &OnDeviceLost;
            descriptor.DeviceLostCallbackInfo.Userdata1 = (void*)(IntPtr)registryId;
            if (uncapturedError != null)
            {
                descriptor.UncapturedErrorCallbackInfo.Callback = &OnUncapturedError;
                descriptor.UncapturedErrorCallbackInfo.Userdata1 = (void*)(IntPtr)registryId;
            }

            RequestDeviceCallbackInfo info = new RequestDeviceCallbackInfo
            {
                Mode = CallbackMode.AllowProcessEvents,
                Callback = &OnDevice,
                Userdata1 = &state,
            };

            WebGpu.AdapterRequestDevice(Adapter, &descriptor, info);
            for (int attempt = 0; attempt < PumpAttempts && Volatile.Read(ref state.Called) == 0; attempt++)
            {
                WebGpu.InstanceProcessEvents(Instance);
                if (Volatile.Read(ref state.Called) == 0) Thread.Sleep(1);
            }
        }

        message = TakeMessage(state.Message);
        if (state.Called == 0)
        {
            message = "the device request did not complete";
            return Device.Null;
        }

        return state.Status == (uint)RequestDeviceStatus.Success ? new Device(state.Handle) : Device.Null;
    }

    private static string TakeMessage(IntPtr handle)
    {
        if (handle == IntPtr.Zero) return string.Empty;
        GCHandle message = GCHandle.FromIntPtr(handle);
        string text = (string)message.Target;
        message.Free();
        return text ?? string.Empty;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnDevice(RequestDeviceStatus status, Device device, StringView message, void* userdata1, void* userdata2)
    {
        RequestState* state = (RequestState*)userdata1;
        state->Status = (uint)status;
        state->Handle = device.Handle;
        state->Message = GCHandle.ToIntPtr(GCHandle.Alloc(WgpuString.ToManaged(message) ?? string.Empty));
        Volatile.Write(ref state->Called, 1);
    }

    // The engine calls these while it holds the device's error lock, on any thread: no WebGPU calls, no exceptions out.
    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnUncapturedError(Device* device, ErrorType type, StringView message, void* userdata1, void* userdata2)
    {
        try
        {
            if (Registry.TryGetValue((long)(IntPtr)userdata1, out WebGpuDevice owner)) owner.uncapturedError?.Invoke(type, WgpuString.ToManaged(message) ?? string.Empty);
        }
        catch (Exception)
        {
            // An application handler's exception must never cross into native code.
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnDeviceLost(Device* device, DeviceLostReason reason, StringView message, void* userdata1, void* userdata2)
    {
        try
        {
            // Not a loss: the last reference to the instance is gone, and the device lives on with somebody else.
            if (reason == DeviceLostReason.CallbackCancelled) return;
            if (!Registry.TryGetValue((long)(IntPtr)userdata1, out WebGpuDevice owner)) return;
            string text = WgpuString.ToManaged(message) ?? string.Empty;
            owner.lostMessage = reason + ": " + text;
            owner.deviceLost?.Invoke(reason, text);
        }
        catch (Exception)
        {
            // An application handler's exception must never cross into native code.
        }
    }

    private struct RequestState
    {
        public int Called;
        public uint Status;
        public IntPtr Handle;
        public IntPtr Message;
    }
}
