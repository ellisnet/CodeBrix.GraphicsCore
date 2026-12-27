using System;
using sk_font_t = System.IntPtr;
using sk_paint_t = System.IntPtr;
using sk_textblob_builder_t = System.IntPtr;
using sk_textblob_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_textblob_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_textblob_builder_alloc_run (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_alloc_run));

	internal virtual void sk_textblob_builder_alloc_run_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_alloc_run_pos));

	internal virtual void sk_textblob_builder_alloc_run_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_alloc_run_pos_h));

	internal virtual void sk_textblob_builder_alloc_run_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_alloc_run_rsxform));

	internal virtual void sk_textblob_builder_alloc_run_text (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single x, Single y, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_alloc_run_text));

	internal virtual void sk_textblob_builder_alloc_run_text_pos (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_alloc_run_text_pos));

	internal virtual void sk_textblob_builder_alloc_run_text_pos_h (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Single y, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_alloc_run_text_pos_h));

	internal virtual void sk_textblob_builder_alloc_run_text_rsxform (sk_textblob_builder_t builder, sk_font_t font, Int32 count, Int32 textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_alloc_run_text_rsxform));

	internal virtual void sk_textblob_builder_delete (sk_textblob_builder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_delete));

	internal virtual sk_textblob_t sk_textblob_builder_make (sk_textblob_builder_t builder) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_make));

	internal virtual sk_textblob_builder_t sk_textblob_builder_new () =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_builder_new));

	internal virtual void sk_textblob_get_bounds (sk_textblob_t blob, GfxRect* bounds) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_get_bounds));

	internal virtual Int32 sk_textblob_get_intercepts (sk_textblob_t blob, Single* bounds, Single* intervals, sk_paint_t paint) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_get_intercepts));

	internal virtual UInt32 sk_textblob_get_unique_id (sk_textblob_t blob) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_get_unique_id));

	internal virtual void sk_textblob_ref (sk_textblob_t blob) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_ref));

	internal virtual void sk_textblob_unref (sk_textblob_t blob) =>
		throw NativeBackend.NotSupported (nameof (sk_textblob_unref));
}
