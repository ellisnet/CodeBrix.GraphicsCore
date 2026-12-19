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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_approximate_bytes_used")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_drawable_approximate_bytes_used (sk_drawable_t param0);

	// void sk_drawable_draw(sk_drawable_t*, sk_canvas_t*, const sk_matrix_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_draw")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_drawable_draw (sk_drawable_t param0, sk_canvas_t param1, SKMatrix* param2);

	// void sk_drawable_get_bounds(sk_drawable_t*, sk_rect_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_get_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_drawable_get_bounds (sk_drawable_t param0, SKRect* param1);

	// uint32_t sk_drawable_get_generation_id(sk_drawable_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_get_generation_id")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_drawable_get_generation_id (sk_drawable_t param0);

	// sk_picture_t* sk_drawable_new_picture_snapshot(sk_drawable_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_new_picture_snapshot")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_picture_t sk_drawable_new_picture_snapshot (sk_drawable_t param0);

	// void sk_drawable_notify_drawing_changed(sk_drawable_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_notify_drawing_changed")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_drawable_notify_drawing_changed (sk_drawable_t param0);

	// void sk_drawable_unref(sk_drawable_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_drawable_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_drawable_unref (sk_drawable_t param0);

	#endregion

}
