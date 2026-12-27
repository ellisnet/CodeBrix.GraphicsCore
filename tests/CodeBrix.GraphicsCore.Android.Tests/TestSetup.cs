using System;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Android.GpuSharing;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>Makes this process use the Android library, before anything asks for a platform library.</summary>
internal static class TestSetup
{
    [ModuleInitializer]
    internal static void UseTheAndroidLibrary()
    {
        NativeBackend.UseForTests(static () => new AndroidBackend());

        // By hand only, to see that the Vulkan validation layer reports a missing safeguard: most mistakes with layouts leave
        // the pixels right. Never NoSubmitLock on a machine somebody works on: it can hang the GPU.
        if (Enum.TryParse(Environment.GetEnvironmentVariable("SHARED_GPU_FAULTS"), out SharedGpuFaults faults)) SharedGpuDevice.Faults = faults;
    }
}
