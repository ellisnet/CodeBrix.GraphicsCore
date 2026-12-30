using System;
using System.Diagnostics.CodeAnalysis;

namespace CodeBrix.GraphicsCore;

/// <summary>The check that the forwarders to the native operations make of every handle of an object.</summary>
internal static class NativeHandle
{
    /// <summary>
    /// Lets a handle through, but not the null one that a disposed object has: native code would read through it, which
    /// ends the process.
    /// </summary>
    /// <param name="handle">The handle.</param>
    /// <param name="type">The class of the object.</param>
    /// <returns>The handle.</returns>
    /// <exception cref="ObjectDisposedException">The handle is null.</exception>
    internal static IntPtr Live(IntPtr handle, string type)
    {
        if (handle == IntPtr.Zero) ThrowDisposed(type);
        return handle;
    }

    [DoesNotReturn]
    private static void ThrowDisposed(string type) => throw new ObjectDisposedException(type);
}
