using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_canvas_t = System.IntPtr;
using sk_drawable_t = System.IntPtr;
using sk_picture_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_drawable_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override IntPtr sk_drawable_approximate_bytes_used (sk_drawable_t param0) =>
		Native.sk_drawable_approximate_bytes_used (param0);

	internal override void sk_drawable_draw (sk_drawable_t param0, sk_canvas_t param1, GfxMatrix* param2) =>
		Native.sk_drawable_draw (param0, param1, param2);

	internal override void sk_drawable_get_bounds (sk_drawable_t param0, GfxRect* param1) =>
		Native.sk_drawable_get_bounds (param0, param1);

	internal override UInt32 sk_drawable_get_generation_id (sk_drawable_t param0) =>
		Native.sk_drawable_get_generation_id (param0);

	internal override sk_picture_t sk_drawable_new_picture_snapshot (sk_drawable_t param0) =>
		Native.sk_drawable_new_picture_snapshot (param0);

	internal override void sk_drawable_notify_drawing_changed (sk_drawable_t param0) =>
		Native.sk_drawable_notify_drawing_changed (param0);

	internal override void sk_drawable_unref (sk_drawable_t param0) =>
		Native.sk_drawable_unref (param0);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_approximate_bytes_used")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_drawable_approximate_bytes_used (sk_drawable_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_draw")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_drawable_draw (sk_drawable_t param0, sk_canvas_t param1, GfxMatrix* param2);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_get_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_drawable_get_bounds (sk_drawable_t param0, GfxRect* param1);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_get_generation_id")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_drawable_get_generation_id (sk_drawable_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_new_picture_snapshot")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_picture_t sk_drawable_new_picture_snapshot (sk_drawable_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_notify_drawing_changed")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_drawable_notify_drawing_changed (sk_drawable_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_drawable_unref (sk_drawable_t param0);
	}
}
