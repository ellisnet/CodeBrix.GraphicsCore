using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	/// <summary>Hands out the memory of a run that SkiaSharp allocated in its builder. It stays there until the builder makes the blob.</summary>
	private static void Write<T> (GfxRunBufferInternal* to, S.SKRawRunBuffer<T> run)
		where T : unmanaged
	{
		to->glyphs = Unsafe.AsPointer (ref MemoryMarshal.GetReference (run.Glyphs));
		to->pos = Unsafe.AsPointer (ref MemoryMarshal.GetReference (run.Positions));
		to->utf8text = Unsafe.AsPointer (ref MemoryMarshal.GetReference (run.Text));
		to->clusters = Unsafe.AsPointer (ref MemoryMarshal.GetReference (run.Clusters));
	}

	internal override void sk_textblob_builder_alloc_run (IntPtr builder, IntPtr font, int count, float x, float y, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Write (runbuffer, TextBlobBuilder (builder).AllocateRawRun (Font (font), count, x, y, bounds == null ? null : *(S.SKRect*)bounds));

	internal override void sk_textblob_builder_alloc_run_pos_h (IntPtr builder, IntPtr font, int count, float y, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Write (runbuffer, TextBlobBuilder (builder).AllocateRawHorizontalRun (Font (font), count, y, bounds == null ? null : *(S.SKRect*)bounds));

	internal override void sk_textblob_builder_alloc_run_pos (IntPtr builder, IntPtr font, int count, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Write (runbuffer, TextBlobBuilder (builder).AllocateRawPositionedRun (Font (font), count, bounds == null ? null : *(S.SKRect*)bounds));

	internal override void sk_textblob_builder_alloc_run_rsxform (IntPtr builder, IntPtr font, int count, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Write (runbuffer, TextBlobBuilder (builder).AllocateRawRotationScaleRun (Font (font), count, bounds == null ? null : *(S.SKRect*)bounds));

	internal override void sk_textblob_builder_alloc_run_text (IntPtr builder, IntPtr font, int count, float x, float y, int textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Write (runbuffer, TextBlobBuilder (builder).AllocateRawTextRun (Font (font), count, x, y, textByteCount, bounds == null ? null : *(S.SKRect*)bounds));

	internal override void sk_textblob_builder_alloc_run_text_pos_h (IntPtr builder, IntPtr font, int count, float y, int textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Write (runbuffer, TextBlobBuilder (builder).AllocateRawHorizontalTextRun (Font (font), count, y, textByteCount, bounds == null ? null : *(S.SKRect*)bounds));

	internal override void sk_textblob_builder_alloc_run_text_pos (IntPtr builder, IntPtr font, int count, int textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Write (runbuffer, TextBlobBuilder (builder).AllocateRawPositionedTextRun (Font (font), count, textByteCount, bounds == null ? null : *(S.SKRect*)bounds));

	internal override void sk_textblob_builder_alloc_run_text_rsxform (IntPtr builder, IntPtr font, int count, int textByteCount, GfxRect* bounds, GfxRunBufferInternal* runbuffer) =>
		Write (runbuffer, TextBlobBuilder (builder).AllocateRawRotationScaleTextRun (Font (font), count, textByteCount, bounds == null ? null : *(S.SKRect*)bounds));

	internal override IntPtr sk_textblob_builder_new () =>
		HandleTable.Own (new S.SKTextBlobBuilder ());

	internal override void sk_textblob_builder_delete (IntPtr builder) =>
		HandleTable.Release (builder);

	internal override IntPtr sk_textblob_builder_make (IntPtr builder) =>
		HandleTable.Own (TextBlobBuilder (builder).Build ());

	internal override void sk_textblob_ref (IntPtr blob) =>
		HandleTable.AddReference (blob);

	internal override void sk_textblob_unref (IntPtr blob) =>
		HandleTable.Release (blob);

	internal override void sk_textblob_get_bounds (IntPtr blob, GfxRect* bounds) =>
		*(S.SKRect*)bounds = TextBlob (blob).Bounds;

	internal override uint sk_textblob_get_unique_id (IntPtr blob) =>
		TextBlob (blob).UniqueId;

	internal override int sk_textblob_get_intercepts (IntPtr blob, float* bounds, float* intervals, IntPtr paint)
	{
		int count = TextBlob (blob).CountIntercepts (bounds[0], bounds[1], Paint (paint));
		if (intervals != null) TextBlob (blob).GetIntercepts (bounds[0], bounds[1], new Span<float> (intervals, count), Paint (paint));
		return count;
	}
}
