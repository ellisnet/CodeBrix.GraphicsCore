using System;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// A release function that the main library passes as a native function pointer with its context, in the form SkiaSharp
/// and HarfBuzzSharp take: a delegate. They call it once.
/// </summary>
/// <param name="proc">The function pointer.</param>
/// <param name="context">What the function gets as its last argument.</param>
internal sealed unsafe class NativeRelease(void* proc, void* context)
{
    private readonly void* proc = proc;
    private readonly void* context = context;

    /// <summary>For functions of the form <c>void (*)(void* address, void* context)</c>.</summary>
    /// <param name="address">The memory that is released.</param>
    /// <param name="unused">SkiaSharp's own context.</param>
    public void Invoke(IntPtr address, object unused) =>
        ((delegate* unmanaged[Cdecl]<void*, void*, void>)proc)((void*)address, context);

    /// <summary>For functions of the form <c>void (*)(void* context)</c>.</summary>
    public void Invoke() => ((delegate* unmanaged[Cdecl]<void*, void>)proc)(context);
}
