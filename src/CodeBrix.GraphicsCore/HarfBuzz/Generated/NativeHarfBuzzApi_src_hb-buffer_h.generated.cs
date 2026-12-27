using System;
using hb_buffer_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-buffer_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual void hb_buffer_add (hb_buffer_t buffer, UInt32 codepoint, UInt32 cluster) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_add));

	internal virtual void hb_buffer_add_codepoints (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_add_codepoints));

	internal virtual void hb_buffer_add_latin1 (hb_buffer_t buffer, Byte* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_add_latin1));

	internal virtual void hb_buffer_add_utf16 (hb_buffer_t buffer, UInt16* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_add_utf16));

	internal virtual void hb_buffer_add_utf32 (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_add_utf32));

	internal virtual void hb_buffer_add_utf8 (hb_buffer_t buffer, void* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_add_utf8));

	internal virtual bool hb_buffer_allocation_successful (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_allocation_successful));

	internal virtual void hb_buffer_append (hb_buffer_t buffer, hb_buffer_t source, UInt32 start, UInt32 end) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_append));

	internal virtual void hb_buffer_changed (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_changed));

	internal virtual void hb_buffer_clear_contents (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_clear_contents));

	internal virtual hb_buffer_t hb_buffer_create () =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_create));

	internal virtual hb_buffer_t hb_buffer_create_similar (hb_buffer_t src) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_create_similar));

	internal virtual bool hb_buffer_deserialize_glyphs (hb_buffer_t buffer, String buf, Int32 buf_len, void** end_ptr, hb_font_t font, SerializeFormat format) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_deserialize_glyphs));

	internal virtual bool hb_buffer_deserialize_unicode (hb_buffer_t buffer, void* buf, Int32 buf_len, void** end_ptr, SerializeFormat format) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_deserialize_unicode));

	internal virtual void hb_buffer_destroy (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_destroy));

	internal virtual BufferDiffFlags hb_buffer_diff (hb_buffer_t buffer, hb_buffer_t reference, UInt32 dottedcircle_glyph, UInt32 position_fuzz) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_diff));

	internal virtual ClusterLevel hb_buffer_get_cluster_level (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_cluster_level));

	internal virtual ContentType hb_buffer_get_content_type (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_content_type));

	internal virtual Direction hb_buffer_get_direction (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_direction));

	internal virtual hb_buffer_t hb_buffer_get_empty () =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_empty));

	internal virtual BufferFlags hb_buffer_get_flags (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_flags));

	internal virtual GlyphInfo* hb_buffer_get_glyph_infos (hb_buffer_t buffer, UInt32* length) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_glyph_infos));

	internal virtual GlyphPosition* hb_buffer_get_glyph_positions (hb_buffer_t buffer, UInt32* length) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_glyph_positions));

	internal virtual UInt32 hb_buffer_get_invisible_glyph (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_invisible_glyph));

	internal virtual IntPtr hb_buffer_get_language (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_language));

	internal virtual UInt32 hb_buffer_get_length (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_length));

	internal virtual UInt32 hb_buffer_get_not_found_glyph (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_not_found_glyph));

	internal virtual UInt32 hb_buffer_get_not_found_variation_selector_glyph (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_not_found_variation_selector_glyph));

	internal virtual UInt32 hb_buffer_get_random_state (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_random_state));

	internal virtual UInt32 hb_buffer_get_replacement_codepoint (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_replacement_codepoint));

	internal virtual UInt32 hb_buffer_get_script (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_script));

	internal virtual hb_unicode_funcs_t hb_buffer_get_unicode_funcs (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_get_unicode_funcs));

	internal virtual void hb_buffer_guess_segment_properties (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_guess_segment_properties));

	internal virtual bool hb_buffer_has_positions (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_has_positions));

	internal virtual void hb_buffer_normalize_glyphs (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_normalize_glyphs));

	internal virtual bool hb_buffer_pre_allocate (hb_buffer_t buffer, UInt32 size) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_pre_allocate));

	internal virtual hb_buffer_t hb_buffer_reference (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_reference));

	internal virtual void hb_buffer_reset (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_reset));

	internal virtual void hb_buffer_reverse (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_reverse));

	internal virtual void hb_buffer_reverse_clusters (hb_buffer_t buffer) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_reverse_clusters));

	internal virtual void hb_buffer_reverse_range (hb_buffer_t buffer, UInt32 start, UInt32 end) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_reverse_range));

	internal virtual UInt32 hb_buffer_serialize (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_serialize));

	internal virtual SerializeFormat hb_buffer_serialize_format_from_string (void* str, Int32 len) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_serialize_format_from_string));

	internal virtual void* hb_buffer_serialize_format_to_string (SerializeFormat format) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_serialize_format_to_string));

	internal virtual UInt32 hb_buffer_serialize_glyphs (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_serialize_glyphs));

	internal virtual void** hb_buffer_serialize_list_formats () =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_serialize_list_formats));

	internal virtual UInt32 hb_buffer_serialize_unicode (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, SerializeFormat format, SerializeFlag flags) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_serialize_unicode));

	internal virtual void hb_buffer_set_cluster_level (hb_buffer_t buffer, ClusterLevel cluster_level) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_cluster_level));

	internal virtual void hb_buffer_set_content_type (hb_buffer_t buffer, ContentType content_type) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_content_type));

	internal virtual void hb_buffer_set_direction (hb_buffer_t buffer, Direction direction) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_direction));

	internal virtual void hb_buffer_set_flags (hb_buffer_t buffer, BufferFlags flags) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_flags));

	internal virtual void hb_buffer_set_invisible_glyph (hb_buffer_t buffer, UInt32 invisible) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_invisible_glyph));

	internal virtual void hb_buffer_set_language (hb_buffer_t buffer, IntPtr language) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_language));

	internal virtual bool hb_buffer_set_length (hb_buffer_t buffer, UInt32 length) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_length));

	internal virtual void hb_buffer_set_message_func (hb_buffer_t buffer, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_message_func));

	internal virtual void hb_buffer_set_not_found_glyph (hb_buffer_t buffer, UInt32 not_found) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_not_found_glyph));

	internal virtual void hb_buffer_set_not_found_variation_selector_glyph (hb_buffer_t buffer, UInt32 not_found_variation_selector) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_not_found_variation_selector_glyph));

	internal virtual void hb_buffer_set_random_state (hb_buffer_t buffer, UInt32 state) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_random_state));

	internal virtual void hb_buffer_set_replacement_codepoint (hb_buffer_t buffer, UInt32 replacement) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_replacement_codepoint));

	internal virtual void hb_buffer_set_script (hb_buffer_t buffer, UInt32 script) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_script));

	internal virtual void hb_buffer_set_unicode_funcs (hb_buffer_t buffer, hb_unicode_funcs_t unicode_funcs) =>
		throw NativeBackend.NotSupported (nameof (hb_buffer_set_unicode_funcs));

	internal virtual GlyphFlags hb_glyph_info_get_glyph_flags (GlyphInfo* info) =>
		throw NativeBackend.NotSupported (nameof (hb_glyph_info_get_glyph_flags));
}
