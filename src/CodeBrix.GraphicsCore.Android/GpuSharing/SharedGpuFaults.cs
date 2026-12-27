using System;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>The safeguards of <see cref="SharedGpuDevice" /> that a test can switch off.</summary>
[Flags]
internal enum SharedGpuFaults
{
    /// <summary>Everything is on.</summary>
    None = 0,

    /// <summary>Textures are not moved to the layout Skia expects before Skia submits.</summary>
    NoHandOver = 2,

    /// <summary>Submits do not lock.</summary>
    NoSubmitLock = 4,

    /// <summary>Skia does not put a texture back into the agreed layout after a copy.</summary>
    NoSettle = 8,

    /// <summary>The engine is not made to wait for what Skia did with a texture.</summary>
    NoHandBack = 16,

    /// <summary>WebGPU submits do not wait outside the engine while a thread waits for the display.</summary>
    NoAcquireGate = 32,
}
