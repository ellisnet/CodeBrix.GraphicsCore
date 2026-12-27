using System;
using sk_maskfilter_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_maskfilter_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_maskfilter_t sk_maskfilter_new_blur (GfxBlurStyle param0, Single sigma) =>
		throw NativeBackend.NotSupported (nameof (sk_maskfilter_new_blur));

	internal virtual sk_maskfilter_t sk_maskfilter_new_blur_with_flags (GfxBlurStyle param0, Single sigma, bool respectCTM) =>
		throw NativeBackend.NotSupported (nameof (sk_maskfilter_new_blur_with_flags));

	internal virtual sk_maskfilter_t sk_maskfilter_new_clip (Byte min, Byte max) =>
		throw NativeBackend.NotSupported (nameof (sk_maskfilter_new_clip));

	internal virtual sk_maskfilter_t sk_maskfilter_new_gamma (Single gamma) =>
		throw NativeBackend.NotSupported (nameof (sk_maskfilter_new_gamma));

	internal virtual sk_maskfilter_t sk_maskfilter_new_shader (sk_shader_t cshader) =>
		throw NativeBackend.NotSupported (nameof (sk_maskfilter_new_shader));

	internal virtual sk_maskfilter_t sk_maskfilter_new_table (Byte* table) =>
		throw NativeBackend.NotSupported (nameof (sk_maskfilter_new_table));

	internal virtual void sk_maskfilter_ref (sk_maskfilter_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_maskfilter_ref));

	internal virtual void sk_maskfilter_unref (sk_maskfilter_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_maskfilter_unref));
}
