using System;
using System.Runtime.InteropServices;
using System.Text;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>Names of glyphs on their way through HarfBuzzSharp's font functions.</summary>
/// <remarks>
/// HarfBuzz passes a name as bytes. HarfBuzzSharp's delegates take the same memory for UTF-16: of a name that a delegate
/// returns, only the first letter arrives, and a delegate gets two letters as one character. So the bytes of a name are
/// packed into the characters of a string here, and unpacked from them. A version of HarfBuzzSharp that passes names as
/// they are is noticed by trying it once.
/// </remarks>
internal static unsafe class GlyphNames
{
    /// <summary>The room for a name with its closing zero. HarfBuzzSharp and HarfBuzz themselves have no more.</summary>
    public const int Size = 128;

    private static readonly Lazy<bool> ReturnsUtf16 = new Lazy<bool>(static () =>
    {
        using HB.FontFunctions functions = new HB.FontFunctions();
        functions.SetGlyphNameDelegate((HB.Font _, object _, uint _, out string name) =>
        {
            name = "AB";
            return true;
        });
        using HB.Font font = new HB.Font(HB.Face.Empty);
        font.SetFontFunctions(functions);
        return !font.TryGetGlyphName(0, out string read) || read != "AB";
    });

    private static readonly Lazy<bool> ReceivesUtf16 = new Lazy<bool>(static () =>
    {
        string received = null;
        using HB.FontFunctions functions = new HB.FontFunctions();
        functions.SetGlyphFromNameDelegate((HB.Font _, object _, string name, out uint glyph) =>
        {
            received = name;
            glyph = 0;
            return true;
        });
        using HB.Font font = new HB.Font(HB.Face.Empty);
        font.SetFontFunctions(functions);
        font.TryGetGlyphFromName("AB", out _);
        return received != "AB";
    });

    /// <summary>The string a delegate has to return, so that HarfBuzz gets a name.</summary>
    /// <param name="name">The name, closed with a zero.</param>
    /// <returns>The string.</returns>
    public static string ToHarfBuzzSharp(byte* name)
    {
        ReadOnlySpan<byte> bytes = MemoryMarshal.CreateReadOnlySpanFromNullTerminated(name);
        if (bytes.Length >= Size) bytes = bytes[..(Size - 1)];
        if (!ReturnsUtf16.Value) return Encoding.UTF8.GetString(bytes);
        Span<char> characters = stackalloc char[(bytes.Length / 2) + 1];
        characters.Clear();
        bytes.CopyTo(MemoryMarshal.AsBytes(characters));
        return new string(characters);
    }

    /// <summary>The bytes of the name in a string that a delegate got.</summary>
    /// <param name="name">The string.</param>
    /// <param name="length">How many bytes the name has.</param>
    /// <returns>The bytes; there can be more of them than the name has.</returns>
    public static ReadOnlySpan<byte> FromHarfBuzzSharp(string name, out int length)
    {
        ReadOnlySpan<byte> bytes = ReceivesUtf16.Value ? MemoryMarshal.AsBytes(name.AsSpan()) : Encoding.UTF8.GetBytes(name);
        length = ReceivesUtf16.Value ? name.Length : bytes.Length;
        return bytes;
    }
}
