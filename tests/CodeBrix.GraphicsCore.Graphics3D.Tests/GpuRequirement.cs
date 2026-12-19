using System;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>
/// What a GPU test does when it got no <see cref="GraphicsContext" />. The native libraries are committed in this
/// repository (CodeBrix.GraphicsCore.LinuxX64), so a native library that cannot be loaded FAILS the test; a native
/// library that loads on a machine without a usable GPU adapter skips it with the reason.
/// </summary>
internal static class GpuRequirement
{
    /// <summary>Fails or skips the calling test when <paramref name="context" /> is null.</summary>
    /// <param name="context">The context the test got, or null.</param>
    /// <param name="reason">Why there is no context.</param>
    public static void RequireContext(GraphicsContext context, string reason)
    {
        if (context != null) return;
        Assert.True(NativeLoads(out string loadError), "The native CodeBrixSkia library could not be loaded: " + loadError);
        Assert.Skip("No WebGPU device: " + reason);
    }

    /// <summary>True when the native WebGPU library loads in this process.</summary>
    /// <param name="error">Why it does not, or null.</param>
    /// <returns>True when it loads.</returns>
    public static bool NativeLoads(out string error)
    {
        try
        {
            CodeBrixWebGpuNative.EnsureLoaded();
            error = null;
            return true;
        }
        catch (Exception exception)
        {
            error = exception.GetType().Name + ": " + exception.Message;
            return false;
        }
    }
}
