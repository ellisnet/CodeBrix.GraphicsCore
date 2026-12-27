using System;
using sk_colorfilter_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_colorfilter_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_colorfilter_t sk_colorfilter_new_color_matrix (Single* array) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_color_matrix));

	internal virtual sk_colorfilter_t sk_colorfilter_new_compose (sk_colorfilter_t outer, sk_colorfilter_t inner) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_compose));

	internal virtual sk_colorfilter_t sk_colorfilter_new_high_contrast (GfxHighContrastConfig* config) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_high_contrast));

	internal virtual sk_colorfilter_t sk_colorfilter_new_hsla_matrix (Single* array) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_hsla_matrix));

	internal virtual sk_colorfilter_t sk_colorfilter_new_lerp (Single weight, sk_colorfilter_t filter0, sk_colorfilter_t filter1) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_lerp));

	internal virtual sk_colorfilter_t sk_colorfilter_new_lighting (UInt32 mul, UInt32 add) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_lighting));

	internal virtual sk_colorfilter_t sk_colorfilter_new_linear_to_srgb_gamma () =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_linear_to_srgb_gamma));

	internal virtual sk_colorfilter_t sk_colorfilter_new_luma_color () =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_luma_color));

	internal virtual sk_colorfilter_t sk_colorfilter_new_mode (UInt32 c, GfxBlendMode mode) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_mode));

	internal virtual sk_colorfilter_t sk_colorfilter_new_overdraw (UInt32* colors) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_overdraw));

	internal virtual sk_colorfilter_t sk_colorfilter_new_srgb_to_linear_gamma () =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_srgb_to_linear_gamma));

	internal virtual sk_colorfilter_t sk_colorfilter_new_table (Byte* table) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_table));

	internal virtual sk_colorfilter_t sk_colorfilter_new_table_argb (Byte* tableA, Byte* tableR, Byte* tableG, Byte* tableB) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_new_table_argb));

	internal virtual void sk_colorfilter_unref (sk_colorfilter_t filter) =>
		throw NativeBackend.NotSupported (nameof (sk_colorfilter_unref));
}
