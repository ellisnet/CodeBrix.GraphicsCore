using System;
using sk_canvas_t = System.IntPtr;
using sk_drawable_t = System.IntPtr;
using sk_picture_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_drawable_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual IntPtr sk_drawable_approximate_bytes_used (sk_drawable_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_drawable_approximate_bytes_used));

	internal virtual void sk_drawable_draw (sk_drawable_t param0, sk_canvas_t param1, GfxMatrix* param2) =>
		throw NativeBackend.NotSupported (nameof (sk_drawable_draw));

	internal virtual void sk_drawable_get_bounds (sk_drawable_t param0, GfxRect* param1) =>
		throw NativeBackend.NotSupported (nameof (sk_drawable_get_bounds));

	internal virtual UInt32 sk_drawable_get_generation_id (sk_drawable_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_drawable_get_generation_id));

	internal virtual sk_picture_t sk_drawable_new_picture_snapshot (sk_drawable_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_drawable_new_picture_snapshot));

	internal virtual void sk_drawable_notify_drawing_changed (sk_drawable_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_drawable_notify_drawing_changed));

	internal virtual void sk_drawable_unref (sk_drawable_t param0) =>
		throw NativeBackend.NotSupported (nameof (sk_drawable_unref));
}
