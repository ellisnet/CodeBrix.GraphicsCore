using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Chooses a WebGPU adapter for a <see cref="WebGpuRenderPath" />: a hardware GPU, the platform's software (CPU)
/// adapter, or a clear error. <see cref="WebGpuDevice" /> uses it, and so does CodeBrix.GraphicsCore.Graphics3D's
/// <c>GraphicsContext</c>; call it directly when you create the instance and device yourself.
/// </summary>
/// <remarks>
/// <para>
/// The adapter's TYPE decides, not merely whether a request returned one: a software adapter is an adapter whose
/// <see cref="AdapterInfo.AdapterType" /> is <see cref="AdapterType.CPU" /> - WARP on Windows, Mesa's lavapipe on
/// Linux. An ordinary request returns the software adapter when it is the only one, so
/// <see cref="WebGpuRenderPath.GpuNoFallback" /> checks the type and refuses it; and the engine's
/// <c>forceFallbackAdapter</c> request does not find lavapipe (on Vulkan it means SwiftShader only), so
/// <see cref="WebGpuRenderPath.Cpu" /> falls back to enumerating the adapters and taking the first software one.
/// The engine's Null backend (it renders nothing) is never chosen.
/// </para>
/// <para>
/// When <see cref="WebGpuRenderPath.GpuAuto" /> ends up on the software adapter, one notice per process is written
/// to <see cref="Trace" /> at information level.
/// </para>
/// </remarks>
public static unsafe class WebGpuAdapters
{
    private const int PumpAttempts = 5000;
    private static int softwareNoticeWritten;

    /// <summary>Requests the adapter a render path calls for.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="renderPath">Where the work should run.</param>
    /// <param name="options">
    /// The rest of the request: <see cref="RequestAdapterOptions.BackendType" />,
    /// <see cref="RequestAdapterOptions.PowerPreference" />, <see cref="RequestAdapterOptions.FeatureLevel" /> and
    /// <see cref="RequestAdapterOptions.CompatibleSurface" />. <see cref="RequestAdapterOptions.ForceFallbackAdapter" />
    /// is ignored: <paramref name="renderPath" /> decides it.
    /// </param>
    /// <param name="activeRenderPath">Whether the adapter is a hardware GPU or the software adapter.</param>
    /// <returns>The adapter (release it with <see cref="WebGpu.AdapterRelease" />).</returns>
    /// <exception cref="ArgumentException"><paramref name="instance" /> is null, or <paramref name="renderPath" /> is not a defined value.</exception>
    /// <exception cref="WgpuException">No adapter fits the render path; the message says what is missing and what to install or choose instead.</exception>
    public static Adapter RequestAdapter(Instance instance, WebGpuRenderPath renderPath, RequestAdapterOptions options, out WebGpuActiveRenderPath activeRenderPath)
    {
        if (instance.IsNull) throw new ArgumentException("The instance handle is null.", nameof(instance));
        if (!Enum.IsDefined(renderPath)) throw new ArgumentException("Unknown render path " + (int)renderPath + ".", nameof(renderPath));
        if (!TryRequestAdapter(instance, renderPath, options, out Adapter adapter, out activeRenderPath, out string reason)) throw new WgpuException(reason);
        return adapter;
    }

    /// <summary>Requests the adapter a render path calls for, reporting failure instead of throwing.</summary>
    /// <param name="instance">The instance.</param>
    /// <param name="renderPath">Where the work should run.</param>
    /// <param name="options">The rest of the request (see <see cref="RequestAdapter" />; ForceFallbackAdapter is ignored).</param>
    /// <param name="adapter">The adapter (release it with <see cref="WebGpu.AdapterRelease" />), or null.</param>
    /// <param name="activeRenderPath">Whether the adapter is a hardware GPU or the software adapter.</param>
    /// <param name="reason">Why there is no adapter (what is missing and what to install or choose instead), or null.</param>
    /// <returns>True when an adapter was found.</returns>
    public static bool TryRequestAdapter(Instance instance, WebGpuRenderPath renderPath, RequestAdapterOptions options, out Adapter adapter, out WebGpuActiveRenderPath activeRenderPath, out string reason)
    {
        adapter = Adapter.Null;
        activeRenderPath = WebGpuActiveRenderPath.Gpu;
        if (instance.IsNull)
        {
            reason = "The instance handle is null.";
            return false;
        }

        if (!Enum.IsDefined(renderPath))
        {
            reason = "Unknown render path " + (int)renderPath + ".";
            return false;
        }

        BackendType backend = options.BackendType;
        if (renderPath == WebGpuRenderPath.Cpu)
        {
            Adapter software = FindAdapter(instance, options, true, out string softwareMessage);
            if (software.IsNull)
            {
                reason = NoSoftwareAdapterMessage(backend, softwareMessage);
                return false;
            }

            adapter = software;
            activeRenderPath = WebGpuActiveRenderPath.Cpu;
            reason = null;
            return true;
        }

        Adapter hardware = FindAdapter(instance, options, false, out string hardwareMessage);
        if (!hardware.IsNull)
        {
            adapter = hardware;
            reason = null;
            return true;
        }

        Adapter fallback = FindAdapter(instance, options, true, out _);
        if (renderPath == WebGpuRenderPath.GpuNoFallback)
        {
            WebGpuAdapterDescription refused = WebGpuAdapterDescription.FromAdapter(fallback);
            if (!fallback.IsNull) WebGpu.AdapterRelease(fallback);
            reason = NoHardwareAdapterMessage(backend, refused, hardwareMessage);
            return false;
        }

        if (fallback.IsNull)
        {
            reason = NoAdapterMessage(backend, hardwareMessage);
            return false;
        }

        WriteSoftwareNoticeOnce(WebGpuAdapterDescription.FromAdapter(fallback));
        adapter = fallback;
        activeRenderPath = WebGpuActiveRenderPath.Cpu;
        reason = null;
        return true;
    }

    /// <summary>Whether an adapter is a hardware GPU or the software adapter.</summary>
    /// <param name="adapter">The adapter.</param>
    /// <returns><see cref="WebGpuActiveRenderPath.Cpu" /> for a CPU-type adapter; <see cref="WebGpuActiveRenderPath.Gpu" /> otherwise (also for a null adapter).</returns>
    public static WebGpuActiveRenderPath GetActiveRenderPath(Adapter adapter)
    {
        WebGpuAdapterDescription description = WebGpuAdapterDescription.FromAdapter(adapter);
        return description != null && description.IsSoftware ? WebGpuActiveRenderPath.Cpu : WebGpuActiveRenderPath.Gpu;
    }

    // A software adapter: first the engine's fallback request (WARP and SwiftShader answer it), then the first CPU-type
    // adapter enumerated (lavapipe answers only that). A hardware adapter: the ordinary request (the engine ranks GPUs
    // before software adapters), then the first non-CPU adapter enumerated (in case the backend keeps the OS's order).
    private static Adapter FindAdapter(Instance instance, RequestAdapterOptions options, bool software, out string message)
    {
        options.ForceFallbackAdapter = software ? 1u : 0u;
        Adapter requested = Request(instance, options, out message);
        if (Fits(requested, options.BackendType, software)) return requested;
        if (!requested.IsNull) WebGpu.AdapterRelease(requested);

        InstanceEnumerateAdapterOptions enumerate = new InstanceEnumerateAdapterOptions { Backends = InstanceBackendFor(options.BackendType) };
        InstanceEnumerateAdapterOptions* enumerateOptions = enumerate.Backends == InstanceBackend.All ? null : &enumerate;
        int count = (int)WebGpu.InstanceEnumerateAdapters(instance, enumerateOptions, null);
        if (count <= 0) return Adapter.Null;
        Adapter[] adapters = new Adapter[count];
        fixed (Adapter* list = adapters)
        {
            count = Math.Min(count, (int)WebGpu.InstanceEnumerateAdapters(instance, enumerateOptions, list));
        }

        Adapter chosen = Adapter.Null;
        for (int index = 0; index < adapters.Length; index++)
        {
            if (adapters[index].IsNull) continue;
            if (chosen.IsNull && index < count && Fits(adapters[index], options.BackendType, software)) chosen = adapters[index];
            else WebGpu.AdapterRelease(adapters[index]);
        }

        return chosen;
    }

    private static bool Fits(Adapter adapter, BackendType backend, bool software)
    {
        WebGpuAdapterDescription description = WebGpuAdapterDescription.FromAdapter(adapter);
        if (description == null) return false;
        if (description.Backend == BackendType.Null || description.Backend == BackendType.Undefined) return false;
        if (backend != BackendType.Undefined && description.Backend != backend) return false;
        return description.IsSoftware == software;
    }

    private static InstanceBackend InstanceBackendFor(BackendType backend) => backend switch
    {
        BackendType.Vulkan => InstanceBackend.Vulkan,
        BackendType.D3D12 => InstanceBackend.DX12,
        BackendType.Metal => InstanceBackend.Metal,
        BackendType.OpenGL => InstanceBackend.GL,
        BackendType.OpenGLES => InstanceBackend.GL,
        _ => InstanceBackend.All,
    };

    private static Adapter Request(Instance instance, RequestAdapterOptions options, out string message)
    {
        RequestState state = default;
        RequestAdapterCallbackInfo info = new RequestAdapterCallbackInfo
        {
            Mode = CallbackMode.AllowProcessEvents,
            Callback = &OnAdapter,
            Userdata1 = &state,
        };

        WebGpu.InstanceRequestAdapter(instance, &options, info);
        for (int attempt = 0; attempt < PumpAttempts && Volatile.Read(ref state.Called) == 0; attempt++)
        {
            WebGpu.InstanceProcessEvents(instance);
            if (Volatile.Read(ref state.Called) == 0) Thread.Sleep(1);
        }

        message = TakeMessage(state.Message);
        if (state.Called == 0)
        {
            message = "the adapter request did not complete";
            return Adapter.Null;
        }

        return state.Status == (uint)RequestAdapterStatus.Success ? new Adapter(state.Handle) : Adapter.Null;
    }

    private static string BackendPhrase(BackendType backend) => backend == BackendType.Undefined ? string.Empty : " for the " + backend + " backend";

    private static string EngineMessage(string message) => string.IsNullOrEmpty(message) ? string.Empty : " (The engine said: " + message + ")";

    private static string SoftwareAdapterHint()
    {
        if (OperatingSystem.IsWindows())
        {
            return " The software adapter on Windows is WARP, which is part of Windows and is reached through the Direct3D 12 backend.";
        }

        if (OperatingSystem.IsMacOS()) return " macOS has no WebGPU software adapter, so a GPU (Metal) is required there.";
        if (OperatingSystem.IsLinux())
        {
            return " The software adapter on Linux is Mesa's lavapipe, through Vulkan: on Debian, install the package "
                + "mesa-vulkan-drivers (it also carries the Vulkan drivers for Intel and AMD GPUs).";
        }

        return string.Empty;
    }

    private static string NoAdapterMessage(BackendType backend, string engineMessage) =>
        "No WebGPU adapter" + BackendPhrase(backend) + ": this machine has neither a GPU (hardware adapter) nor a software "
        + "adapter." + SoftwareAdapterHint() + EngineMessage(engineMessage);

    private static string NoHardwareAdapterMessage(BackendType backend, WebGpuAdapterDescription refused, string engineMessage)
    {
        string driver = OperatingSystem.IsLinux() ? " (on Linux, the GPU's Vulkan driver)" : string.Empty;
        if (refused != null)
        {
            return "No hardware GPU adapter" + BackendPhrase(backend) + ": the only adapter is the software adapter "
                + refused + ", and the render path is GpuNoFallback, which never uses a software adapter. Choose "
                + "WebGpuRenderPath.GpuAuto (a GPU when there is one, otherwise the software adapter) or WebGpuRenderPath.Cpu "
                + "to run on it, or install the GPU's driver" + driver + ".";
        }

        return "No hardware GPU adapter" + BackendPhrase(backend) + ", and no software adapter either; the render path is "
            + "GpuNoFallback, which needs a GPU. Check that the machine has a GPU and that its driver" + driver
            + " is installed." + EngineMessage(engineMessage);
    }

    private static string NoSoftwareAdapterMessage(BackendType backend, string engineMessage)
    {
        if (OperatingSystem.IsMacOS())
        {
            return "The render path is Cpu, which needs a software (CPU) adapter, and macOS has none: WebGPU on macOS runs "
                + "only on the GPU (Metal). Choose WebGpuRenderPath.GpuAuto or WebGpuRenderPath.GpuNoFallback on macOS.";
        }

        return "No software (CPU) adapter" + BackendPhrase(backend) + ", which the render path Cpu needs."
            + SoftwareAdapterHint() + EngineMessage(engineMessage);
    }

    private static void WriteSoftwareNoticeOnce(WebGpuAdapterDescription adapter)
    {
        if (Interlocked.Exchange(ref softwareNoticeWritten, 1) != 0) return;
        Trace.TraceInformation(
            "CodeBrix.GraphicsCore: no hardware GPU adapter was found, so WebGPU runs on the software adapter "
            + (adapter != null ? adapter.ToString() : "(unnamed)") + " (render path GpuAuto). Expect it to be much slower "
            + "than a GPU. Choose the render path GpuNoFallback if that should be an error instead. This notice is "
            + "written once per process.");
    }

    // Callback messages are only valid during the callback; copy them out into a GCHandle'd string.
    private static IntPtr KeepMessage(StringView view) => GCHandle.ToIntPtr(GCHandle.Alloc(WgpuString.ToManaged(view) ?? string.Empty));

    private static string TakeMessage(IntPtr handle)
    {
        if (handle == IntPtr.Zero) return string.Empty;
        GCHandle message = GCHandle.FromIntPtr(handle);
        string text = (string)message.Target;
        message.Free();
        return text ?? string.Empty;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnAdapter(RequestAdapterStatus status, Adapter adapter, StringView message, void* userdata1, void* userdata2)
    {
        RequestState* state = (RequestState*)userdata1;
        state->Status = (uint)status;
        state->Handle = adapter.Handle;
        state->Message = KeepMessage(message);
        Volatile.Write(ref state->Called, 1);
    }

    private struct RequestState
    {
        public int Called;
        public uint Status;
        public IntPtr Handle;
        public IntPtr Message;
    }
}
