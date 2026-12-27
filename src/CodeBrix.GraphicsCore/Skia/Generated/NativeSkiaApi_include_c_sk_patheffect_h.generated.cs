using System;
using sk_path_effect_t = System.IntPtr;
using sk_path_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_patheffect_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_path_effect_t sk_path_effect_create_1d_path (sk_path_t path, Single advance, Single phase, GfxPath1DPathEffectStyle style) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_1d_path));

	internal virtual sk_path_effect_t sk_path_effect_create_2d_line (Single width, GfxMatrix* matrix) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_2d_line));

	internal virtual sk_path_effect_t sk_path_effect_create_2d_path (GfxMatrix* matrix, sk_path_t path) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_2d_path));

	internal virtual sk_path_effect_t sk_path_effect_create_compose (sk_path_effect_t outer, sk_path_effect_t inner) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_compose));

	internal virtual sk_path_effect_t sk_path_effect_create_corner (Single radius) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_corner));

	internal virtual sk_path_effect_t sk_path_effect_create_dash (Single* intervals, Int32 count, Single phase) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_dash));

	internal virtual sk_path_effect_t sk_path_effect_create_discrete (Single segLength, Single deviation, UInt32 seedAssist) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_discrete));

	internal virtual sk_path_effect_t sk_path_effect_create_sum (sk_path_effect_t first, sk_path_effect_t second) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_sum));

	internal virtual sk_path_effect_t sk_path_effect_create_trim (Single start, Single stop, GfxTrimPathEffectMode mode) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_create_trim));

	internal virtual void sk_path_effect_unref (sk_path_effect_t t) =>
		throw NativeBackend.NotSupported (nameof (sk_path_effect_unref));
}
