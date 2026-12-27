using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_string_new_empty () =>
		HandleTable.Own (new NativeText (""));

	internal override IntPtr sk_string_new_with_copy (void* src, IntPtr length) =>
		HandleTable.Own (new NativeText (new ReadOnlySpan<byte> (src, Size (length))));

	internal override void sk_string_destructor (IntPtr param0) =>
		HandleTable.Release (param0);

	internal override void* sk_string_get_c_str (IntPtr param0) =>
		HandleTable.Get<NativeText> (param0).Pointer;

	internal override IntPtr sk_string_get_size (IntPtr param0) =>
		HandleTable.Get<NativeText> (param0).Length;
}
