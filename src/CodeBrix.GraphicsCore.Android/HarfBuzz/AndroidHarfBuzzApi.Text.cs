using System;
using System.Text;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>What the operations share: text, arrays and release functions in the form of the C API.</summary>
internal sealed unsafe partial class AndroidHarfBuzzApi
{
	/// <summary>The text that a pair of a pointer and a length stands for.</summary>
	/// <param name="text">The text.</param>
	/// <param name="length">How much of it counts, or a negative number for all.</param>
	/// <returns>The part that counts.</returns>
	private static string FirstPart (string text, int length) =>
		text == null || length < 0 || length >= text.Length ? text : text[..length];

	/// <summary>Writes text into the caller's memory as UTF-8, cut off where the memory ends, and closes it with a zero.</summary>
	/// <param name="text">The text.</param>
	/// <param name="target">The memory.</param>
	/// <param name="size">Its size in bytes.</param>
	private static void CopyText (string text, void* target, uint size)
	{
		if (size == 0) return;
		ReadOnlySpan<byte> bytes = Encoding.UTF8.GetBytes (text);
		if (bytes.Length >= size) bytes = bytes[..(int)(size - 1)];
		bytes.CopyTo (new Span<byte> (target, bytes.Length));
		((byte*)target)[bytes.Length] = 0;
	}

	/// <summary>Copies the part of an array that the caller asks for.</summary>
	/// <typeparam name="T">The type of the elements, with the same layout as the caller's.</typeparam>
	/// <param name="all">The array.</param>
	/// <param name="start">The first element.</param>
	/// <param name="count">How many the caller has room for, and then how many there are; or null, when only the return value is wanted.</param>
	/// <param name="target">The caller's array.</param>
	/// <returns>The length of the whole array.</returns>
	private static uint CopyPart<T> (T[] all, uint start, uint* count, void* target)
		where T : unmanaged
	{
		if (count != null) {
			ReadOnlySpan<T> part = all.AsSpan ((int)Math.Min (start, (uint)all.Length));
			part = part[..(int)Math.Min (*count, (uint)part.Length)];
			part.CopyTo (new Span<T> (target, part.Length));
			*count = (uint)part.Length;
		}

		return (uint)all.Length;
	}

	private static HB.ReleaseDelegate WhenReleased (void* destroy, void* user_data) =>
		destroy == null ? null : new HB.ReleaseDelegate (new NativeRelease (destroy, user_data).Invoke);
}
