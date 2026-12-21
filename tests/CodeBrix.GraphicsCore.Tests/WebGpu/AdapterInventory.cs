using System;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// Which kinds of adapter this machine has on <see cref="GpuSession.PlatformBackend" />, enumerated once through the raw
/// binding: the render-path tests skip when the kind they need is missing.
/// </summary>
internal static unsafe class AdapterInventory
{
    private static readonly Lazy<(bool Hardware, bool Software)> Kinds = new Lazy<(bool, bool)>(Enumerate);

    /// <summary>Skips the calling test unless the machine has a hardware GPU adapter.</summary>
    public static void RequireHardware()
    {
        NativeLibraryPresence.RequireNative();
        Assert.SkipUnless(Kinds.Value.Hardware, "This machine has no hardware GPU adapter.");
    }

    /// <summary>Skips the calling test unless the machine has a software (CPU-type) adapter.</summary>
    public static void RequireSoftware()
    {
        NativeLibraryPresence.RequireNative();
        Assert.SkipUnless(Kinds.Value.Software, "This machine has no software adapter (on Debian, the package mesa-vulkan-drivers provides lavapipe).");
    }

    private static (bool, bool) Enumerate()
    {
        CodeBrixWebGpuNative.EnsureLoaded();
        InstanceExtras extras = new InstanceExtras { Backends = GpuSession.PlatformBackend };
        extras.Chain.SType = InstanceExtras.StructType;
        InstanceDescriptor descriptor = new InstanceDescriptor { NextInChain = &extras.Chain };
        Instance instance = WebGpu.CreateInstance(&descriptor);
        if (instance.IsNull) return (false, false);
        bool hardware = false;
        bool software = false;
        int count = (int)WebGpu.InstanceEnumerateAdapters(instance, null, null);
        Adapter[] adapters = new Adapter[Math.Max(count, 0)];
        fixed (Adapter* list = adapters)
        {
            if (count > 0) count = Math.Min(count, (int)WebGpu.InstanceEnumerateAdapters(instance, null, list));
        }

        for (int index = 0; index < adapters.Length; index++)
        {
            if (adapters[index].IsNull) continue;
            WebGpuAdapterDescription description = index < count ? WebGpuAdapterDescription.FromAdapter(adapters[index]) : null;
            if (description != null && description.Backend != BackendType.Null)
            {
                if (description.IsSoftware) software = true;
                else hardware = true;
            }

            WebGpu.AdapterRelease(adapters[index]);
        }

        WebGpu.InstanceRelease(instance);
        return (hardware, software);
    }
}
