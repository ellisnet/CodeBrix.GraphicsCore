using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_font_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_textblob_builder_t = System.IntPtr;
using sk_textblob_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_textblob.h

	// void sk_textblob_builder_alloc_run(sk_textblob_builder_t* builder, const sk_font_t* font, int count, float x, float y, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_alloc_run (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, SKRect* bounds, SKRunBufferInternal* runbuffer);

	// void sk_textblob_builder_alloc_run_pos(sk_textblob_builder_t* builder, const sk_font_t* font, int count, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_pos")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_alloc_run_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, SKRect* bounds, SKRunBufferInternal* runbuffer);

	// void sk_textblob_builder_alloc_run_pos_h(sk_textblob_builder_t* builder, const sk_font_t* font, int count, float y, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_pos_h")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_alloc_run_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, SKRect* bounds, SKRunBufferInternal* runbuffer);

	// void sk_textblob_builder_alloc_run_rsxform(sk_textblob_builder_t* builder, const sk_font_t* font, int count, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_rsxform")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_alloc_run_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, SKRect* bounds, SKRunBufferInternal* runbuffer);

	// void sk_textblob_builder_alloc_run_text(sk_textblob_builder_t* builder, const sk_font_t* font, int count, float x, float y, int textByteCount, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_alloc_run_text (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, Int32 textByteCount, SKRect* bounds, SKRunBufferInternal* runbuffer);

	// void sk_textblob_builder_alloc_run_text_pos(sk_textblob_builder_t* builder, const sk_font_t* font, int count, int textByteCount, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_text_pos")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_alloc_run_text_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, SKRect* bounds, SKRunBufferInternal* runbuffer);

	// void sk_textblob_builder_alloc_run_text_pos_h(sk_textblob_builder_t* builder, const sk_font_t* font, int count, float y, int textByteCount, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_text_pos_h")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_alloc_run_text_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, Int32 textByteCount, SKRect* bounds, SKRunBufferInternal* runbuffer);

	// void sk_textblob_builder_alloc_run_text_rsxform(sk_textblob_builder_t* builder, const sk_font_t* font, int count, int textByteCount, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_alloc_run_text_rsxform")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_alloc_run_text_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, SKRect* bounds, SKRunBufferInternal* runbuffer);

	// void sk_textblob_builder_delete(sk_textblob_builder_t* builder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_builder_delete (sk_textblob_builder_t builder);

	// sk_textblob_t* sk_textblob_builder_make(sk_textblob_builder_t* builder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_make")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_textblob_t sk_textblob_builder_make (sk_textblob_builder_t builder);

	// sk_textblob_builder_t* sk_textblob_builder_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_builder_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_textblob_builder_t sk_textblob_builder_new ();

	// void sk_textblob_get_bounds(const sk_textblob_t* blob, sk_rect_t* bounds)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_get_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_get_bounds (sk_textblob_t blob, SKRect* bounds);

	// int sk_textblob_get_intercepts(const sk_textblob_t* blob, const float[2] bounds = 2, float[-1] intervals, const sk_paint_t* paint)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_get_intercepts")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_textblob_get_intercepts (sk_textblob_t blob, Single* bounds, Single* intervals, sk_paint_t paint);

	// uint32_t sk_textblob_get_unique_id(const sk_textblob_t* blob)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_get_unique_id")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 sk_textblob_get_unique_id (sk_textblob_t blob);

	// void sk_textblob_ref(const sk_textblob_t* blob)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_ref (sk_textblob_t blob);

	// void sk_textblob_unref(const sk_textblob_t* blob)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_textblob_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_textblob_unref (sk_textblob_t blob);

	#endregion

}
