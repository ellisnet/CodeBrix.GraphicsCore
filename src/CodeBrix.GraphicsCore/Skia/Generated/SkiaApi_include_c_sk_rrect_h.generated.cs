using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_rrect_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_rrect.h

	// bool sk_rrect_contains(const sk_rrect_t* rrect, const sk_rect_t* rect)
	internal static bool sk_rrect_contains (sk_rrect_t rrect, GfxRect* rect) =>
		Backend.sk_rrect_contains (NativeHandle.Live (rrect, "GfxRoundRect"), rect);

	// void sk_rrect_delete(const sk_rrect_t* rrect)
	internal static void sk_rrect_delete (sk_rrect_t rrect) =>
		Backend.sk_rrect_delete (rrect);

	// float sk_rrect_get_height(const sk_rrect_t* rrect)
	internal static Single sk_rrect_get_height (sk_rrect_t rrect) =>
		Backend.sk_rrect_get_height (NativeHandle.Live (rrect, "GfxRoundRect"));

	// void sk_rrect_get_radii(const sk_rrect_t* rrect, sk_rrect_corner_t corner, sk_vector_t* radii)
	internal static void sk_rrect_get_radii (sk_rrect_t rrect, GfxRoundRectCorner corner, GfxPoint* radii) =>
		Backend.sk_rrect_get_radii (NativeHandle.Live (rrect, "GfxRoundRect"), corner, radii);

	// void sk_rrect_get_rect(const sk_rrect_t* rrect, sk_rect_t* rect)
	internal static void sk_rrect_get_rect (sk_rrect_t rrect, GfxRect* rect) =>
		Backend.sk_rrect_get_rect (NativeHandle.Live (rrect, "GfxRoundRect"), rect);

	// sk_rrect_type_t sk_rrect_get_type(const sk_rrect_t* rrect)
	internal static GfxRoundRectType sk_rrect_get_type (sk_rrect_t rrect) =>
		Backend.sk_rrect_get_type (NativeHandle.Live (rrect, "GfxRoundRect"));

	// float sk_rrect_get_width(const sk_rrect_t* rrect)
	internal static Single sk_rrect_get_width (sk_rrect_t rrect) =>
		Backend.sk_rrect_get_width (NativeHandle.Live (rrect, "GfxRoundRect"));

	// void sk_rrect_inset(sk_rrect_t* rrect, float dx, float dy)
	internal static void sk_rrect_inset (sk_rrect_t rrect, Single dx, Single dy) =>
		Backend.sk_rrect_inset (NativeHandle.Live (rrect, "GfxRoundRect"), dx, dy);

	// bool sk_rrect_is_valid(const sk_rrect_t* rrect)
	internal static bool sk_rrect_is_valid (sk_rrect_t rrect) =>
		Backend.sk_rrect_is_valid (NativeHandle.Live (rrect, "GfxRoundRect"));

	// sk_rrect_t* sk_rrect_new()
	internal static sk_rrect_t sk_rrect_new () =>
		Backend.sk_rrect_new ();

	// sk_rrect_t* sk_rrect_new_copy(const sk_rrect_t* rrect)
	internal static sk_rrect_t sk_rrect_new_copy (sk_rrect_t rrect) =>
		Backend.sk_rrect_new_copy (NativeHandle.Live (rrect, "GfxRoundRect"));

	// void sk_rrect_offset(sk_rrect_t* rrect, float dx, float dy)
	internal static void sk_rrect_offset (sk_rrect_t rrect, Single dx, Single dy) =>
		Backend.sk_rrect_offset (NativeHandle.Live (rrect, "GfxRoundRect"), dx, dy);

	// void sk_rrect_outset(sk_rrect_t* rrect, float dx, float dy)
	internal static void sk_rrect_outset (sk_rrect_t rrect, Single dx, Single dy) =>
		Backend.sk_rrect_outset (NativeHandle.Live (rrect, "GfxRoundRect"), dx, dy);

	// void sk_rrect_set_empty(sk_rrect_t* rrect)
	internal static void sk_rrect_set_empty (sk_rrect_t rrect) =>
		Backend.sk_rrect_set_empty (NativeHandle.Live (rrect, "GfxRoundRect"));

	// void sk_rrect_set_nine_patch(sk_rrect_t* rrect, const sk_rect_t* rect, float leftRad, float topRad, float rightRad, float bottomRad)
	internal static void sk_rrect_set_nine_patch (sk_rrect_t rrect, GfxRect* rect, Single leftRad, Single topRad, Single rightRad, Single bottomRad) =>
		Backend.sk_rrect_set_nine_patch (NativeHandle.Live (rrect, "GfxRoundRect"), rect, leftRad, topRad, rightRad, bottomRad);

	// void sk_rrect_set_oval(sk_rrect_t* rrect, const sk_rect_t* rect)
	internal static void sk_rrect_set_oval (sk_rrect_t rrect, GfxRect* rect) =>
		Backend.sk_rrect_set_oval (NativeHandle.Live (rrect, "GfxRoundRect"), rect);

	// void sk_rrect_set_rect(sk_rrect_t* rrect, const sk_rect_t* rect)
	internal static void sk_rrect_set_rect (sk_rrect_t rrect, GfxRect* rect) =>
		Backend.sk_rrect_set_rect (NativeHandle.Live (rrect, "GfxRoundRect"), rect);

	// void sk_rrect_set_rect_radii(sk_rrect_t* rrect, const sk_rect_t* rect, const sk_vector_t* radii)
	internal static void sk_rrect_set_rect_radii (sk_rrect_t rrect, GfxRect* rect, GfxPoint* radii) =>
		Backend.sk_rrect_set_rect_radii (NativeHandle.Live (rrect, "GfxRoundRect"), rect, radii);

	// void sk_rrect_set_rect_xy(sk_rrect_t* rrect, const sk_rect_t* rect, float xRad, float yRad)
	internal static void sk_rrect_set_rect_xy (sk_rrect_t rrect, GfxRect* rect, Single xRad, Single yRad) =>
		Backend.sk_rrect_set_rect_xy (NativeHandle.Live (rrect, "GfxRoundRect"), rect, xRad, yRad);

	// bool sk_rrect_transform(sk_rrect_t* rrect, const sk_matrix_t* matrix, sk_rrect_t* dest)
	internal static bool sk_rrect_transform (sk_rrect_t rrect, GfxMatrix* matrix, sk_rrect_t dest) =>
		Backend.sk_rrect_transform (NativeHandle.Live (rrect, "GfxRoundRect"), matrix, NativeHandle.Live (dest, "GfxRoundRect"));

	#endregion

}
