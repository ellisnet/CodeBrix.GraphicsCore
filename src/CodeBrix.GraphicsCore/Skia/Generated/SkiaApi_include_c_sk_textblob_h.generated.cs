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
	internal static void sk_textblob_builder_alloc_run (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Backend.sk_textblob_builder_alloc_run (NativeHandle.Live (builder, "GfxTextBlobBuilder"), NativeHandle.Live (font, "GfxFont"), count, x, y, bounds, runbuffer);

	// void sk_textblob_builder_alloc_run_pos(sk_textblob_builder_t* builder, const sk_font_t* font, int count, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	internal static void sk_textblob_builder_alloc_run_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Backend.sk_textblob_builder_alloc_run_pos (NativeHandle.Live (builder, "GfxTextBlobBuilder"), NativeHandle.Live (font, "GfxFont"), count, bounds, runbuffer);

	// void sk_textblob_builder_alloc_run_pos_h(sk_textblob_builder_t* builder, const sk_font_t* font, int count, float y, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	internal static void sk_textblob_builder_alloc_run_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Backend.sk_textblob_builder_alloc_run_pos_h (NativeHandle.Live (builder, "GfxTextBlobBuilder"), NativeHandle.Live (font, "GfxFont"), count, y, bounds, runbuffer);

	// void sk_textblob_builder_alloc_run_rsxform(sk_textblob_builder_t* builder, const sk_font_t* font, int count, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	internal static void sk_textblob_builder_alloc_run_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Backend.sk_textblob_builder_alloc_run_rsxform (NativeHandle.Live (builder, "GfxTextBlobBuilder"), NativeHandle.Live (font, "GfxFont"), count, bounds, runbuffer);

	// void sk_textblob_builder_alloc_run_text(sk_textblob_builder_t* builder, const sk_font_t* font, int count, float x, float y, int textByteCount, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	internal static void sk_textblob_builder_alloc_run_text (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Backend.sk_textblob_builder_alloc_run_text (NativeHandle.Live (builder, "GfxTextBlobBuilder"), NativeHandle.Live (font, "GfxFont"), count, x, y, textByteCount, bounds, runbuffer);

	// void sk_textblob_builder_alloc_run_text_pos(sk_textblob_builder_t* builder, const sk_font_t* font, int count, int textByteCount, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	internal static void sk_textblob_builder_alloc_run_text_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Backend.sk_textblob_builder_alloc_run_text_pos (NativeHandle.Live (builder, "GfxTextBlobBuilder"), NativeHandle.Live (font, "GfxFont"), count, textByteCount, bounds, runbuffer);

	// void sk_textblob_builder_alloc_run_text_pos_h(sk_textblob_builder_t* builder, const sk_font_t* font, int count, float y, int textByteCount, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	internal static void sk_textblob_builder_alloc_run_text_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Backend.sk_textblob_builder_alloc_run_text_pos_h (NativeHandle.Live (builder, "GfxTextBlobBuilder"), NativeHandle.Live (font, "GfxFont"), count, y, textByteCount, bounds, runbuffer);

	// void sk_textblob_builder_alloc_run_text_rsxform(sk_textblob_builder_t* builder, const sk_font_t* font, int count, int textByteCount, const sk_rect_t* bounds, sk_textblob_builder_runbuffer_t* runbuffer)
	internal static void sk_textblob_builder_alloc_run_text_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Backend.sk_textblob_builder_alloc_run_text_rsxform (NativeHandle.Live (builder, "GfxTextBlobBuilder"), NativeHandle.Live (font, "GfxFont"), count, textByteCount, bounds, runbuffer);

	// void sk_textblob_builder_delete(sk_textblob_builder_t* builder)
	internal static void sk_textblob_builder_delete (sk_textblob_builder_t builder) =>
		Backend.sk_textblob_builder_delete (builder);

	// sk_textblob_t* sk_textblob_builder_make(sk_textblob_builder_t* builder)
	internal static sk_textblob_t sk_textblob_builder_make (sk_textblob_builder_t builder) =>
		Backend.sk_textblob_builder_make (NativeHandle.Live (builder, "GfxTextBlobBuilder"));

	// sk_textblob_builder_t* sk_textblob_builder_new()
	internal static sk_textblob_builder_t sk_textblob_builder_new () =>
		Backend.sk_textblob_builder_new ();

	// void sk_textblob_get_bounds(const sk_textblob_t* blob, sk_rect_t* bounds)
	internal static void sk_textblob_get_bounds (sk_textblob_t blob, GfxRect* bounds) =>
		Backend.sk_textblob_get_bounds (NativeHandle.Live (blob, "GfxTextBlob"), bounds);

	// int sk_textblob_get_intercepts(const sk_textblob_t* blob, const float[2] bounds = 2, float[-1] intervals, const sk_paint_t* paint)
	internal static Int32 sk_textblob_get_intercepts (sk_textblob_t blob, Single* bounds, Single* intervals, sk_paint_t paint) =>
		Backend.sk_textblob_get_intercepts (NativeHandle.Live (blob, "GfxTextBlob"), bounds, intervals, paint);

	// uint32_t sk_textblob_get_unique_id(const sk_textblob_t* blob)
	internal static UInt32 sk_textblob_get_unique_id (sk_textblob_t blob) =>
		Backend.sk_textblob_get_unique_id (NativeHandle.Live (blob, "GfxTextBlob"));

	// void sk_textblob_ref(const sk_textblob_t* blob)
	internal static void sk_textblob_ref (sk_textblob_t blob) =>
		Backend.sk_textblob_ref (blob);

	// void sk_textblob_unref(const sk_textblob_t* blob)
	internal static void sk_textblob_unref (sk_textblob_t blob) =>
		Backend.sk_textblob_unref (blob);

	#endregion

}
