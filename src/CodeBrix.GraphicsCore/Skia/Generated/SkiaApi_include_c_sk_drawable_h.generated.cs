using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_canvas_t = System.IntPtr;
using sk_drawable_t = System.IntPtr;
using sk_picture_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_drawable.h

	// size_t sk_drawable_approximate_bytes_used(sk_drawable_t*)
	internal static IntPtr sk_drawable_approximate_bytes_used (sk_drawable_t param0) =>
		Backend.sk_drawable_approximate_bytes_used (param0);

	// void sk_drawable_draw(sk_drawable_t*, sk_canvas_t*, const sk_matrix_t*)
	internal static void sk_drawable_draw (sk_drawable_t param0, sk_canvas_t param1, GfxMatrix* param2) =>
		Backend.sk_drawable_draw (param0, param1, param2);

	// void sk_drawable_get_bounds(sk_drawable_t*, sk_rect_t*)
	internal static void sk_drawable_get_bounds (sk_drawable_t param0, GfxRect* param1) =>
		Backend.sk_drawable_get_bounds (param0, param1);

	// uint32_t sk_drawable_get_generation_id(sk_drawable_t*)
	internal static UInt32 sk_drawable_get_generation_id (sk_drawable_t param0) =>
		Backend.sk_drawable_get_generation_id (param0);

	// sk_picture_t* sk_drawable_new_picture_snapshot(sk_drawable_t*)
	internal static sk_picture_t sk_drawable_new_picture_snapshot (sk_drawable_t param0) =>
		Backend.sk_drawable_new_picture_snapshot (param0);

	// void sk_drawable_notify_drawing_changed(sk_drawable_t*)
	internal static void sk_drawable_notify_drawing_changed (sk_drawable_t param0) =>
		Backend.sk_drawable_notify_drawing_changed (param0);

	// void sk_drawable_unref(sk_drawable_t*)
	internal static void sk_drawable_unref (sk_drawable_t param0) =>
		Backend.sk_drawable_unref (param0);

	#endregion

}
