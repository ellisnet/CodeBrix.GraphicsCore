using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_font_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_textblob_builder_t = System.IntPtr;
using sk_textblob_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_textblob_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_textblob_builder_alloc_run (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Native.sk_textblob_builder_alloc_run (builder, font, count, x, y, bounds, runbuffer);

	internal override void sk_textblob_builder_alloc_run_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Native.sk_textblob_builder_alloc_run_pos (builder, font, count, bounds, runbuffer);

	internal override void sk_textblob_builder_alloc_run_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Native.sk_textblob_builder_alloc_run_pos_h (builder, font, count, y, bounds, runbuffer);

	internal override void sk_textblob_builder_alloc_run_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Native.sk_textblob_builder_alloc_run_rsxform (builder, font, count, bounds, runbuffer);

	internal override void sk_textblob_builder_alloc_run_text (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Native.sk_textblob_builder_alloc_run_text (builder, font, count, x, y, textByteCount, bounds, runbuffer);

	internal override void sk_textblob_builder_alloc_run_text_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Native.sk_textblob_builder_alloc_run_text_pos (builder, font, count, textByteCount, bounds, runbuffer);

	internal override void sk_textblob_builder_alloc_run_text_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Native.sk_textblob_builder_alloc_run_text_pos_h (builder, font, count, y, textByteCount, bounds, runbuffer);

	internal override void sk_textblob_builder_alloc_run_text_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Native.sk_textblob_builder_alloc_run_text_rsxform (builder, font, count, textByteCount, bounds, runbuffer);

	internal override void sk_textblob_builder_delete (sk_textblob_builder_t builder) =>
		Native.sk_textblob_builder_delete (builder);

	internal override sk_textblob_t sk_textblob_builder_make (sk_textblob_builder_t builder) =>
		Native.sk_textblob_builder_make (builder);

	internal override sk_textblob_builder_t sk_textblob_builder_new () =>
		Native.sk_textblob_builder_new ();

	internal override void sk_textblob_get_bounds (sk_textblob_t blob, GfxRect* bounds) =>
		Native.sk_textblob_get_bounds (blob, bounds);

	internal override Int32 sk_textblob_get_intercepts (sk_textblob_t blob, Single* bounds, Single* intervals, sk_paint_t paint) =>
		Native.sk_textblob_get_intercepts (blob, bounds, intervals, paint);

	internal override UInt32 sk_textblob_get_unique_id (sk_textblob_t blob) =>
		Native.sk_textblob_get_unique_id (blob);

	internal override void sk_textblob_ref (sk_textblob_t blob) =>
		Native.sk_textblob_ref (blob);

	internal override void sk_textblob_unref (sk_textblob_t blob) =>
		Native.sk_textblob_unref (blob);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_alloc_run (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, GfxRect* bounds, GfxRunBufferInternal* runbuffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_pos")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_alloc_run_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, GfxRect* bounds, GfxRunBufferInternal* runbuffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_pos_h")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_alloc_run_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, GfxRect* bounds, GfxRunBufferInternal* runbuffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_rsxform")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_alloc_run_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, GfxRect* bounds, GfxRunBufferInternal* runbuffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_alloc_run_text (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_text_pos")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_alloc_run_text_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_text_pos_h")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_alloc_run_text_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_text_rsxform")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_alloc_run_text_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_builder_delete (sk_textblob_builder_t builder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_make")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_textblob_t sk_textblob_builder_make (sk_textblob_builder_t builder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_textblob_builder_t sk_textblob_builder_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_get_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_get_bounds (sk_textblob_t blob, GfxRect* bounds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_get_intercepts")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_textblob_get_intercepts (sk_textblob_t blob, Single* bounds, Single* intervals, sk_paint_t paint);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_get_unique_id")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_textblob_get_unique_id (sk_textblob_t blob);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_ref (sk_textblob_t blob);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_textblob_unref (sk_textblob_t blob);
	}
}
