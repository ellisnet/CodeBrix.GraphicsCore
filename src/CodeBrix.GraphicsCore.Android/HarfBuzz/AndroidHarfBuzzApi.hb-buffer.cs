using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override IntPtr hb_buffer_create () =>
		HandleTable.Own (new TextBuffer ());

	internal override void hb_buffer_destroy (IntPtr buffer) =>
		HandleTable.Release (buffer);

	internal override void hb_buffer_add_utf8 (IntPtr buffer, void* text, int text_length, uint item_offset, int item_length) =>
		Buffer (buffer).AddUtf8 ((IntPtr)text, text_length, checked ((int)item_offset), item_length);

	internal override ContentType hb_buffer_get_content_type (IntPtr buffer) =>
		(ContentType)Buffer (buffer).ContentType;

	internal override Direction hb_buffer_get_direction (IntPtr buffer) =>
		(Direction)Buffer (buffer).Direction;

	internal override GlyphInfo* hb_buffer_get_glyph_infos (IntPtr buffer, uint* length)
	{
		ReadOnlySpan<HB.GlyphInfo> infos = Buffer (buffer).GetGlyphInfoSpan ();
		if (length != null) *length = (uint)infos.Length;
		return (GlyphInfo*)Unsafe.AsPointer (ref MemoryMarshal.GetReference (infos));
	}

	internal override GlyphPosition* hb_buffer_get_glyph_positions (IntPtr buffer, uint* length)
	{
		ReadOnlySpan<HB.GlyphPosition> positions = Buffer (buffer).GetGlyphPositionSpan ();
		if (length != null) *length = (uint)positions.Length;
		return (GlyphPosition*)Unsafe.AsPointer (ref MemoryMarshal.GetReference (positions));
	}

	internal override GlyphFlags hb_glyph_info_get_glyph_flags (GlyphInfo* info) =>
		(GlyphFlags)((HB.GlyphInfo*)info)->GlyphFlags;

	internal override uint hb_buffer_get_length (IntPtr buffer) =>
		(uint)Buffer (buffer).Length;

	internal override void hb_buffer_guess_segment_properties (IntPtr buffer) =>
		Buffer (buffer).GuessSegmentProperties ();

	internal override void hb_buffer_add (IntPtr buffer, uint codepoint, uint cluster) =>
		Buffer (buffer).Add (codepoint, cluster);

	internal override void hb_buffer_add_codepoints (IntPtr buffer, uint* text, int text_length, uint item_offset, int item_length) =>
		Buffer (buffer).AddCodepoints ((IntPtr)text, text_length, checked ((int)item_offset), item_length);

	internal override void hb_buffer_add_utf16 (IntPtr buffer, ushort* text, int text_length, uint item_offset, int item_length) =>
		Buffer (buffer).AddUtf16 ((IntPtr)text, text_length, checked ((int)item_offset), item_length);

	internal override void hb_buffer_add_utf32 (IntPtr buffer, uint* text, int text_length, uint item_offset, int item_length) =>
		Buffer (buffer).AddUtf32 ((IntPtr)text, text_length, checked ((int)item_offset), item_length);

	internal override void hb_buffer_append (IntPtr buffer, IntPtr source, uint start, uint end) =>
		Buffer (buffer).Append (Buffer (source), checked ((int)start), checked ((int)end));

	internal override void hb_buffer_clear_contents (IntPtr buffer) =>
		Buffer (buffer).ClearContents ();

	internal override void hb_buffer_reset (IntPtr buffer) =>
		((TextBuffer)Buffer (buffer)).ResetAll ();

	internal override void hb_buffer_normalize_glyphs (IntPtr buffer) =>
		Buffer (buffer).NormalizeGlyphs ();

	internal override void hb_buffer_reverse (IntPtr buffer) =>
		Buffer (buffer).Reverse ();

	internal override void hb_buffer_reverse_clusters (IntPtr buffer) =>
		Buffer (buffer).ReverseClusters ();

	internal override void hb_buffer_reverse_range (IntPtr buffer, uint start, uint end) =>
		Buffer (buffer).ReverseRange (checked ((int)start), checked ((int)end));

	internal override bool hb_buffer_set_length (IntPtr buffer, uint length)
	{
		Buffer (buffer).Length = checked ((int)length);
		return Buffer (buffer).Length == length;
	}

	internal override void hb_buffer_set_content_type (IntPtr buffer, ContentType content_type) =>
		Buffer (buffer).ContentType = (HB.ContentType)content_type;

	internal override void hb_buffer_set_direction (IntPtr buffer, Direction direction) =>
		Buffer (buffer).Direction = (HB.Direction)direction;

	internal override uint hb_buffer_get_script (IntPtr buffer) =>
		Buffer (buffer).Script;

	internal override void hb_buffer_set_script (IntPtr buffer, uint script) =>
		Buffer (buffer).Script = script;

	internal override IntPtr hb_buffer_get_language (IntPtr buffer) =>
		Languages.HandleOf (Buffer (buffer).Language);

	internal override void hb_buffer_set_language (IntPtr buffer, IntPtr language) =>
		Buffer (buffer).Language = HandleTable.Get<HB.Language> (language) ?? Languages.None;

	internal override BufferFlags hb_buffer_get_flags (IntPtr buffer) =>
		(BufferFlags)Buffer (buffer).Flags;

	internal override void hb_buffer_set_flags (IntPtr buffer, BufferFlags flags) =>
		Buffer (buffer).Flags = (HB.BufferFlags)flags;

	internal override ClusterLevel hb_buffer_get_cluster_level (IntPtr buffer) =>
		(ClusterLevel)Buffer (buffer).ClusterLevel;

	internal override void hb_buffer_set_cluster_level (IntPtr buffer, ClusterLevel cluster_level) =>
		Buffer (buffer).ClusterLevel = (HB.ClusterLevel)cluster_level;

	internal override uint hb_buffer_get_replacement_codepoint (IntPtr buffer) =>
		Buffer (buffer).ReplacementCodepoint;

	internal override void hb_buffer_set_replacement_codepoint (IntPtr buffer, uint replacement) =>
		Buffer (buffer).ReplacementCodepoint = replacement;

	internal override uint hb_buffer_get_invisible_glyph (IntPtr buffer) =>
		Buffer (buffer).InvisibleGlyph;

	internal override void hb_buffer_set_invisible_glyph (IntPtr buffer, uint invisible) =>
		Buffer (buffer).InvisibleGlyph = invisible;

	internal override IntPtr hb_buffer_get_unicode_funcs (IntPtr buffer) =>
		((TextBuffer)Buffer (buffer)).UnicodeFunctionsHandle;

	internal override void hb_buffer_set_unicode_funcs (IntPtr buffer, IntPtr unicode_funcs) =>
		((TextBuffer)Buffer (buffer)).SetUnicodeFunctions (unicode_funcs);

	/// <summary>
	/// Reads glyphs from text. HarfBuzzSharp does not return whether all of the text was understood, and the main library
	/// does not ask; the result says only that the operation was carried out.
	/// </summary>
	internal override bool hb_buffer_deserialize_glyphs (IntPtr buffer, string buf, int buf_len, void** end_ptr, IntPtr font, SerializeFormat format)
	{
		if (end_ptr != null) throw NotOnAndroid.With ("a pointer that receives where the text ends");
		Buffer (buffer).DeserializeGlyphs (FirstPart (buf, buf_len), Font (font), (HB.SerializeFormat)format);
		return true;
	}

	/// <summary>
	/// Writes as many whole glyphs as the caller's memory can hold and returns how many; the caller asks for the others
	/// afterwards. HarfBuzzSharp returns the text of all of them at once.
	/// </summary>
	internal override uint hb_buffer_serialize_glyphs (IntPtr buffer, uint start, uint end, void* buf, uint buf_size, uint* buf_consumed, IntPtr font, SerializeFormat format, SerializeFlag flags)
	{
		end = Math.Clamp (end, start, Math.Max (start, (uint)Buffer (buffer).Length));
		if (buf_consumed != null) *buf_consumed = 0;
		if (buf_size > 0) *(byte*)buf = 0;
		if (start == end || (format != SerializeFormat.Text && format != SerializeFormat.Json)) return 0;

		uint count = end - start;
		byte[] text = Serialize (count);
		if (text.Length >= buf_size) {
			// The most glyphs that fit. Only the text of the very last glyph ends with a bracket.
			uint tooMany = count;
			count = 0;
			while (tooMany - count > 1) {
				uint middle = count + ((tooMany - count) / 2);
				byte[] part = Serialize (middle)[..^1];
				if (part.Length >= buf_size) {
					tooMany = middle;
				} else {
					count = middle;
					text = part;
				}
			}

			if (count == 0) return 0;
		}

		text.CopyTo (new Span<byte> (buf, text.Length));
		((byte*)buf)[text.Length] = 0;
		if (buf_consumed != null) *buf_consumed = (uint)text.Length;
		return count;

		byte[] Serialize (uint glyphs) => Encoding.UTF8.GetBytes (
			Buffer (buffer).SerializeGlyphs ((int)start, (int)(start + glyphs), Font (font), (HB.SerializeFormat)format, (HB.SerializeFlag)flags));
	}

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_buffer_add_latin1 (IntPtr buffer, byte* text, int text_length, uint item_offset, int item_length) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_buffer_allocation_successful (IntPtr buffer) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_buffer_changed (IntPtr buffer) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_buffer_create_similar (IntPtr src) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_buffer_deserialize_unicode (IntPtr buffer, void* buf, int buf_len, void** end_ptr, SerializeFormat format) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override BufferDiffFlags hb_buffer_diff (IntPtr buffer, IntPtr reference, uint dottedcircle_glyph, uint position_fuzz) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_buffer_get_empty () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_buffer_get_not_found_glyph (IntPtr buffer) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_buffer_get_not_found_variation_selector_glyph (IntPtr buffer) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_buffer_get_random_state (IntPtr buffer) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_buffer_has_positions (IntPtr buffer) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_buffer_pre_allocate (IntPtr buffer, uint size) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_buffer_reference (IntPtr buffer) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_buffer_serialize (IntPtr buffer, uint start, uint end, void* buf, uint buf_size, uint* buf_consumed, IntPtr font, SerializeFormat format, SerializeFlag flags) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override SerializeFormat hb_buffer_serialize_format_from_string (void* str, int len) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void* hb_buffer_serialize_format_to_string (SerializeFormat format) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void** hb_buffer_serialize_list_formats () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_buffer_serialize_unicode (IntPtr buffer, uint start, uint end, void* buf, uint buf_size, uint* buf_consumed, SerializeFormat format, SerializeFlag flags) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_buffer_set_message_func (IntPtr buffer, void* func, void* user_data, void* destroy) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_buffer_set_not_found_glyph (IntPtr buffer, uint not_found) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_buffer_set_not_found_variation_selector_glyph (IntPtr buffer, uint not_found_variation_selector) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_buffer_set_random_state (IntPtr buffer, uint state) =>
		throw NotOnAndroid.Operation ();
}
