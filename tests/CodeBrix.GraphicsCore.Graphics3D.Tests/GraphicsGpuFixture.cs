using System;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>
/// One <see cref="GraphicsContext" /> on the platform's default backend (Vulkan on Linux), shared by the GPU tests of
/// a class. When no device can be created the tests fail if the native library cannot be loaded and skip with the
/// reason otherwise (<see cref="GpuRequirement" />).
/// </summary>
public sealed class GraphicsGpuFixture : IDisposable
{
    /// <summary>Creates the context.</summary>
    public GraphicsGpuFixture()
    {
        GraphicsContext.TryCreate(null, out GraphicsContext context, out string reason);
        Context = context;
        Reason = reason;
    }

    /// <summary>The context, or null.</summary>
    public GraphicsContext Context { get; }

    /// <summary>Why there is no context, or null.</summary>
    public string Reason { get; }

    /// <summary>Fails the test when the native library cannot be loaded; skips it when there is no device.</summary>
    public void RequireDevice() => GpuRequirement.RequireContext(Context, Reason);

    /// <summary>Releases the context.</summary>
    public void Dispose() => Context?.Dispose();
}
