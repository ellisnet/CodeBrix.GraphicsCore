using System;
using System.Diagnostics;
using System.Threading;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// A buffer that knows the handle of its Unicode functions. HarfBuzzSharp makes a new object for them each time it is
/// asked; the main library has to get the handle it set.
/// </summary>
internal sealed class TextBuffer : HB.Buffer
{
    // Holds a reference, like the native buffer. Zero: the functions a new buffer has.
    private IntPtr unicodeFunctions;

    /// <summary>The handle of the Unicode functions, without a reference for the caller.</summary>
    public IntPtr UnicodeFunctionsHandle
    {
        get
        {
            if (unicodeFunctions != IntPtr.Zero) return unicodeFunctions;
            Debug.Assert(UnicodeFunctions.Handle == HB.UnicodeFunctions.Default.Handle);
            return AndroidHarfBuzzApi.DefaultUnicodeFunctions.Value;
        }
    }

    /// <summary>Sets the Unicode functions.</summary>
    /// <param name="handle">Their handle.</param>
    public void SetUnicodeFunctions(IntPtr handle)
    {
        UnicodeFunctions = HandleTable.Get<HB.UnicodeFunctions>(handle);
        HandleTable.AddReference(handle);
        HandleTable.Release(Interlocked.Exchange(ref unicodeFunctions, handle));
    }

    /// <summary>Resets the buffer, which also gives it the Unicode functions of a new one.</summary>
    public void ResetAll()
    {
        Reset();
        HandleTable.Release(Interlocked.Exchange(ref unicodeFunctions, IntPtr.Zero));
    }

    /// <inheritdoc />
    protected override void DisposeHandler()
    {
        base.DisposeHandler();
        HandleTable.Release(Interlocked.Exchange(ref unicodeFunctions, IntPtr.Zero));
    }
}
