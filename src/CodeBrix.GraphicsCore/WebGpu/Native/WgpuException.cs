using System;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// The native CodeBrixSkia library could not be loaded, reports a contract version this binding was not
/// generated for, or disagrees with the binding about a struct layout - or the hand-written helpers
/// (<see cref="WebGpuDevice" />, <see cref="WebGpuAdapters" />) found no adapter or device for the requested
/// <see cref="WebGpuRenderPath" />.
/// </summary>
/// <remarks>
/// WebGPU errors themselves (validation errors, device loss, failed requests made through the binding) are not
/// exceptions: they arrive through the callbacks and status values of the API, exactly as in C.
/// </remarks>
public sealed class WgpuException : Exception
{
    /// <summary>Creates the exception.</summary>
    /// <param name="message">What went wrong.</param>
    public WgpuException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with an inner cause.</summary>
    /// <param name="message">What went wrong.</param>
    /// <param name="innerException">The cause.</param>
    public WgpuException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
