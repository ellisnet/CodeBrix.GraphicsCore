using System;
using sk_rrect_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_rrect_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual bool sk_rrect_contains (sk_rrect_t rrect, GfxRect* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_contains));

	internal virtual void sk_rrect_delete (sk_rrect_t rrect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_delete));

	internal virtual Single sk_rrect_get_height (sk_rrect_t rrect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_get_height));

	internal virtual void sk_rrect_get_radii (sk_rrect_t rrect, GfxRoundRectCorner corner, GfxPoint* radii) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_get_radii));

	internal virtual void sk_rrect_get_rect (sk_rrect_t rrect, GfxRect* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_get_rect));

	internal virtual GfxRoundRectType sk_rrect_get_type (sk_rrect_t rrect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_get_type));

	internal virtual Single sk_rrect_get_width (sk_rrect_t rrect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_get_width));

	internal virtual void sk_rrect_inset (sk_rrect_t rrect, Single dx, Single dy) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_inset));

	internal virtual bool sk_rrect_is_valid (sk_rrect_t rrect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_is_valid));

	internal virtual sk_rrect_t sk_rrect_new () =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_new));

	internal virtual sk_rrect_t sk_rrect_new_copy (sk_rrect_t rrect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_new_copy));

	internal virtual void sk_rrect_offset (sk_rrect_t rrect, Single dx, Single dy) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_offset));

	internal virtual void sk_rrect_outset (sk_rrect_t rrect, Single dx, Single dy) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_outset));

	internal virtual void sk_rrect_set_empty (sk_rrect_t rrect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_set_empty));

	internal virtual void sk_rrect_set_nine_patch (sk_rrect_t rrect, GfxRect* rect, Single leftRad, Single topRad, Single rightRad, Single bottomRad) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_set_nine_patch));

	internal virtual void sk_rrect_set_oval (sk_rrect_t rrect, GfxRect* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_set_oval));

	internal virtual void sk_rrect_set_rect (sk_rrect_t rrect, GfxRect* rect) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_set_rect));

	internal virtual void sk_rrect_set_rect_radii (sk_rrect_t rrect, GfxRect* rect, GfxPoint* radii) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_set_rect_radii));

	internal virtual void sk_rrect_set_rect_xy (sk_rrect_t rrect, GfxRect* rect, Single xRad, Single yRad) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_set_rect_xy));

	internal virtual bool sk_rrect_transform (sk_rrect_t rrect, GfxMatrix* matrix, sk_rrect_t dest) =>
		throw NativeBackend.NotSupported (nameof (sk_rrect_transform));
}
