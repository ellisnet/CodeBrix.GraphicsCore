using System;
using System.Runtime.InteropServices;
using System.Text;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// The object behind a handle of Skia's string type, <c>sk_string_t</c>. The main library reads text from it that an
/// operation returns. SkiaSharp has no public type for it: its methods return a <see cref="string" />.
/// </summary>
internal sealed unsafe class NativeText : IDisposable
{
    private byte* bytes;

    /// <summary>Creates the object from UTF-8 bytes.</summary>
    /// <param name="text">The bytes, without a closing zero.</param>
    public NativeText(ReadOnlySpan<byte> text) => Set(text);

    /// <summary>Creates the object from a string.</summary>
    /// <param name="text">The text; null counts as empty.</param>
    public NativeText(string text) => Set(text);

    /// <summary>The UTF-8 bytes, closed with a zero. Valid until the text changes or the object is disposed.</summary>
    public byte* Pointer => bytes;

    /// <summary>How many bytes there are, without the closing zero.</summary>
    public int Length { get; private set; }

    /// <summary>Replaces the text.</summary>
    /// <param name="text">The new text; null counts as empty.</param>
    public void Set(string text) => Set(Encoding.UTF8.GetBytes(text ?? ""));

    /// <inheritdoc />
    public override string ToString() => Encoding.UTF8.GetString(bytes, Length);

    /// <inheritdoc />
    public void Dispose()
    {
        NativeMemory.Free(bytes);
        bytes = null;
        Length = 0;
    }

    private void Set(ReadOnlySpan<byte> text)
    {
        bytes = (byte*)NativeMemory.Realloc(bytes, (nuint)text.Length + 1);
        text.CopyTo(new Span<byte>(bytes, text.Length));
        bytes[text.Length] = 0;
        Length = text.Length;
    }
}
