using System;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>Font functions of the main library, given as native function pointers.</summary>
/// <remarks>
/// <para>
/// HarfBuzz has two forms of three functions: one for a single glyph and one for many. The form for many gets the distance
/// between two elements in memory, which is not the size of an element when a buffer is shaped. HarfBuzzSharp does not pass
/// this distance on, so its delegates for many glyphs read and write the wrong places then.
/// </para>
/// <para>
/// Therefore a function for many glyphs is set as the delegate for one glyph here and called with a count of one. HarfBuzz
/// itself calls the form for one glyph for each of many when there is no other. When both forms are set, the one for a
/// single glyph is used, in either order.
/// </para>
/// </remarks>
internal sealed unsafe class SettableFontFunctions : HB.FontFunctions
{
    private bool hasNominalGlyph;
    private bool hasHorizontalAdvance;
    private bool hasVerticalAdvance;

    /// <summary>The object behind a handle, to set a function.</summary>
    /// <param name="handle">The handle.</param>
    /// <returns>The object.</returns>
    /// <exception cref="InvalidOperationException">It is the empty object, which cannot be changed.</exception>
    public static SettableFontFunctions From(IntPtr handle) =>
        HandleTable.Get<HB.FontFunctions>(handle) as SettableFontFunctions ?? throw new InvalidOperationException("The empty font functions are immutable and can't be changed.");

    /// <summary>Sets the function that finds the glyph of a character.</summary>
    /// <param name="function">The function.</param>
    /// <param name="context">What it gets as its last argument.</param>
    /// <param name="destroy">Releases the context, or null.</param>
    public void SetNominalGlyph(void* function, void* context, void* destroy)
    {
        SetNominalGlyphDelegate(
            (HB.Font _, object data, uint unicode, out uint glyph) =>
            {
                uint read = 0;
                int result = ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint*, void*, int>)function)(FontData.FontOf(data), FontData.Of(data), unicode, &read, context);
                glyph = read;
                return result != 0;
            },
            WhenReleased(destroy, context));
        hasNominalGlyph = true;
    }

    /// <summary>Sets the function that finds the glyphs of many characters.</summary>
    /// <param name="function">The function.</param>
    /// <param name="context">What it gets as its last argument.</param>
    /// <param name="destroy">Releases the context, or null.</param>
    public void SetNominalGlyphs(void* function, void* context, void* destroy)
    {
        if (NotNeeded(hasNominalGlyph, context, destroy)) return;
        SetNominalGlyphDelegate(
            (HB.Font _, object data, uint unicode, out uint glyph) =>
            {
                uint read = 0;
                uint found = ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint*, uint, uint*, uint, void*, uint>)function)(
                    FontData.FontOf(data), FontData.Of(data), 1, &unicode, sizeof(uint), &read, sizeof(uint), context);
                glyph = read;
                return found != 0;
            },
            WhenReleased(destroy, context));
    }

    /// <summary>Sets the function that measures a glyph.</summary>
    /// <param name="horizontal">Whether it is the one for horizontal text.</param>
    /// <param name="function">The function.</param>
    /// <param name="context">What it gets as its last argument.</param>
    /// <param name="destroy">Releases the context, or null.</param>
    public void SetAdvance(bool horizontal, void* function, void* context, void* destroy)
    {
        SetAdvanceDelegate(
            horizontal,
            (_, data, glyph) => ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, void*, int>)function)(FontData.FontOf(data), FontData.Of(data), glyph, context),
            WhenReleased(destroy, context));
        if (horizontal) hasHorizontalAdvance = true;
        else hasVerticalAdvance = true;
    }

    /// <summary>Sets the function that measures many glyphs.</summary>
    /// <param name="horizontal">Whether it is the one for horizontal text.</param>
    /// <param name="function">The function.</param>
    /// <param name="context">What it gets as its last argument.</param>
    /// <param name="destroy">Releases the context, or null.</param>
    public void SetAdvances(bool horizontal, void* function, void* context, void* destroy)
    {
        if (NotNeeded(horizontal ? hasHorizontalAdvance : hasVerticalAdvance, context, destroy)) return;
        SetAdvanceDelegate(
            horizontal,
            (_, data, glyph) =>
            {
                int advance = 0;
                ((delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint*, uint, int*, uint, void*, void>)function)(
                    FontData.FontOf(data), FontData.Of(data), 1, &glyph, sizeof(uint), &advance, sizeof(int), context);
                return advance;
            },
            WhenReleased(destroy, context));
    }

    private void SetAdvanceDelegate(bool horizontal, HB.GlyphAdvanceDelegate advance, HB.ReleaseDelegate whenReleased)
    {
        if (horizontal) SetHorizontalGlyphAdvanceDelegate(advance, whenReleased);
        else SetVerticalGlyphAdvanceDelegate(advance, whenReleased);
    }

    private static bool NotNeeded(bool hasFunctionForOne, void* context, void* destroy)
    {
        if (hasFunctionForOne) WhenReleased(destroy, context)?.Invoke();
        return hasFunctionForOne;
    }

    private static HB.ReleaseDelegate WhenReleased(void* destroy, void* context) =>
        destroy == null ? null : new HB.ReleaseDelegate(new NativeRelease(destroy, context).Invoke);
}

/// <summary>What HarfBuzzSharp passes to each font function: the data that was set together with them.</summary>
/// <param name="font">The handle of the font they were set on.</param>
/// <param name="data">The data.</param>
internal sealed unsafe class FontData(IntPtr font, void* data)
{
    private readonly IntPtr font = font;
    private readonly void* data = data;

    /// <summary>The handle of the font.</summary>
    /// <param name="data">What the font function got.</param>
    /// <returns>The handle.</returns>
    public static IntPtr FontOf(object data) => ((FontData)data).font;

    /// <summary>The data of the main library.</summary>
    /// <param name="data">What the font function got.</param>
    /// <returns>The data.</returns>
    public static void* Of(object data) => ((FontData)data).data;
}
