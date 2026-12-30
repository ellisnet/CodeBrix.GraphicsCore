using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_buffer_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-buffer.h

	// extern void hb_buffer_add(hb_buffer_t* buffer, hb_codepoint_t codepoint, unsigned int cluster)
	internal static void hb_buffer_add (hb_buffer_t buffer, UInt32 codepoint, UInt32 cluster) =>
		Backend.hb_buffer_add (NativeHandle.Live (buffer, "Buffer"), codepoint, cluster);

	// extern void hb_buffer_add_codepoints(hb_buffer_t* buffer, const hb_codepoint_t* text, int text_length, unsigned int item_offset, int item_length)
	internal static void hb_buffer_add_codepoints (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Backend.hb_buffer_add_codepoints (NativeHandle.Live (buffer, "Buffer"), text, text_length, item_offset, item_length);

	// extern void hb_buffer_add_latin1(hb_buffer_t* buffer, const uint8_t* text, int text_length, unsigned int item_offset, int item_length)
	internal static void hb_buffer_add_latin1 (hb_buffer_t buffer, Byte* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Backend.hb_buffer_add_latin1 (NativeHandle.Live (buffer, "Buffer"), text, text_length, item_offset, item_length);

	// extern void hb_buffer_add_utf16(hb_buffer_t* buffer, const uint16_t* text, int text_length, unsigned int item_offset, int item_length)
	internal static void hb_buffer_add_utf16 (hb_buffer_t buffer, UInt16* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Backend.hb_buffer_add_utf16 (NativeHandle.Live (buffer, "Buffer"), text, text_length, item_offset, item_length);

	// extern void hb_buffer_add_utf32(hb_buffer_t* buffer, const uint32_t* text, int text_length, unsigned int item_offset, int item_length)
	internal static void hb_buffer_add_utf32 (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Backend.hb_buffer_add_utf32 (NativeHandle.Live (buffer, "Buffer"), text, text_length, item_offset, item_length);

	// extern void hb_buffer_add_utf8(hb_buffer_t* buffer, const char* text, int text_length, unsigned int item_offset, int item_length)
	internal static void hb_buffer_add_utf8 (hb_buffer_t buffer, void* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Backend.hb_buffer_add_utf8 (NativeHandle.Live (buffer, "Buffer"), text, text_length, item_offset, item_length);

	// extern hb_bool_t hb_buffer_allocation_successful(hb_buffer_t* buffer)
	internal static bool hb_buffer_allocation_successful (hb_buffer_t buffer) =>
		Backend.hb_buffer_allocation_successful (NativeHandle.Live (buffer, "Buffer"));

	// extern void hb_buffer_append(hb_buffer_t* buffer, const hb_buffer_t* source, unsigned int start, unsigned int end)
	internal static void hb_buffer_append (hb_buffer_t buffer, hb_buffer_t source, UInt32 start, UInt32 end) =>
		Backend.hb_buffer_append (NativeHandle.Live (buffer, "Buffer"), NativeHandle.Live (source, "Buffer"), start, end);

	// extern void hb_buffer_changed(hb_buffer_t* buffer)
	internal static void hb_buffer_changed (hb_buffer_t buffer) =>
		Backend.hb_buffer_changed (NativeHandle.Live (buffer, "Buffer"));

	// extern void hb_buffer_clear_contents(hb_buffer_t* buffer)
	internal static void hb_buffer_clear_contents (hb_buffer_t buffer) =>
		Backend.hb_buffer_clear_contents (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_buffer_t* hb_buffer_create()
	internal static hb_buffer_t hb_buffer_create () =>
		Backend.hb_buffer_create ();

	// extern hb_buffer_t* hb_buffer_create_similar(const hb_buffer_t* src)
	internal static hb_buffer_t hb_buffer_create_similar (hb_buffer_t src) =>
		Backend.hb_buffer_create_similar (NativeHandle.Live (src, "Buffer"));

	// extern hb_bool_t hb_buffer_deserialize_glyphs(hb_buffer_t* buffer, const char* buf, int buf_len, const char** end_ptr, hb_font_t* font, hb_buffer_serialize_format_t format)
	internal static bool hb_buffer_deserialize_glyphs (hb_buffer_t buffer, String buf, Int32 buf_len, void** end_ptr, hb_font_t font, SerializeFormat format) =>
		Backend.hb_buffer_deserialize_glyphs (NativeHandle.Live (buffer, "Buffer"), buf, buf_len, end_ptr, font, format);

	// extern hb_bool_t hb_buffer_deserialize_unicode(hb_buffer_t* buffer, const char* buf, int buf_len, const char** end_ptr, hb_buffer_serialize_format_t format)
	internal static bool hb_buffer_deserialize_unicode (hb_buffer_t buffer, void* buf, Int32 buf_len, void** end_ptr, SerializeFormat format) =>
		Backend.hb_buffer_deserialize_unicode (NativeHandle.Live (buffer, "Buffer"), buf, buf_len, end_ptr, format);

	// extern void hb_buffer_destroy(hb_buffer_t* buffer)
	internal static void hb_buffer_destroy (hb_buffer_t buffer) =>
		Backend.hb_buffer_destroy (buffer);

	// extern hb_buffer_diff_flags_t hb_buffer_diff(hb_buffer_t* buffer, hb_buffer_t* reference, hb_codepoint_t dottedcircle_glyph, unsigned int position_fuzz)
	internal static BufferDiffFlags hb_buffer_diff (hb_buffer_t buffer, hb_buffer_t reference, UInt32 dottedcircle_glyph, UInt32 position_fuzz) =>
		Backend.hb_buffer_diff (NativeHandle.Live (buffer, "Buffer"), NativeHandle.Live (reference, "Buffer"), dottedcircle_glyph, position_fuzz);

	// extern hb_buffer_cluster_level_t hb_buffer_get_cluster_level(const hb_buffer_t* buffer)
	internal static ClusterLevel hb_buffer_get_cluster_level (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_cluster_level (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_buffer_content_type_t hb_buffer_get_content_type(const hb_buffer_t* buffer)
	internal static ContentType hb_buffer_get_content_type (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_content_type (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_direction_t hb_buffer_get_direction(const hb_buffer_t* buffer)
	internal static Direction hb_buffer_get_direction (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_direction (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_buffer_t* hb_buffer_get_empty()
	internal static hb_buffer_t hb_buffer_get_empty () =>
		Backend.hb_buffer_get_empty ();

	// extern hb_buffer_flags_t hb_buffer_get_flags(const hb_buffer_t* buffer)
	internal static BufferFlags hb_buffer_get_flags (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_flags (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_glyph_info_t* hb_buffer_get_glyph_infos(hb_buffer_t* buffer, unsigned int* length)
	internal static GlyphInfo* hb_buffer_get_glyph_infos (hb_buffer_t buffer, UInt32* length) =>
		Backend.hb_buffer_get_glyph_infos (NativeHandle.Live (buffer, "Buffer"), length);

	// extern hb_glyph_position_t* hb_buffer_get_glyph_positions(hb_buffer_t* buffer, unsigned int* length)
	internal static GlyphPosition* hb_buffer_get_glyph_positions (hb_buffer_t buffer, UInt32* length) =>
		Backend.hb_buffer_get_glyph_positions (NativeHandle.Live (buffer, "Buffer"), length);

	// extern hb_codepoint_t hb_buffer_get_invisible_glyph(const hb_buffer_t* buffer)
	internal static UInt32 hb_buffer_get_invisible_glyph (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_invisible_glyph (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_language_t hb_buffer_get_language(const hb_buffer_t* buffer)
	internal static IntPtr hb_buffer_get_language (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_language (NativeHandle.Live (buffer, "Buffer"));

	// extern unsigned int hb_buffer_get_length(const hb_buffer_t* buffer)
	internal static UInt32 hb_buffer_get_length (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_length (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_codepoint_t hb_buffer_get_not_found_glyph(const hb_buffer_t* buffer)
	internal static UInt32 hb_buffer_get_not_found_glyph (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_not_found_glyph (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_codepoint_t hb_buffer_get_not_found_variation_selector_glyph(const hb_buffer_t* buffer)
	internal static UInt32 hb_buffer_get_not_found_variation_selector_glyph (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_not_found_variation_selector_glyph (NativeHandle.Live (buffer, "Buffer"));

	// extern unsigned int hb_buffer_get_random_state(const hb_buffer_t* buffer)
	internal static UInt32 hb_buffer_get_random_state (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_random_state (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_codepoint_t hb_buffer_get_replacement_codepoint(const hb_buffer_t* buffer)
	internal static UInt32 hb_buffer_get_replacement_codepoint (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_replacement_codepoint (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_script_t hb_buffer_get_script(const hb_buffer_t* buffer)
	internal static UInt32 hb_buffer_get_script (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_script (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_unicode_funcs_t* hb_buffer_get_unicode_funcs(const hb_buffer_t* buffer)
	internal static hb_unicode_funcs_t hb_buffer_get_unicode_funcs (hb_buffer_t buffer) =>
		Backend.hb_buffer_get_unicode_funcs (NativeHandle.Live (buffer, "Buffer"));

	// extern void hb_buffer_guess_segment_properties(hb_buffer_t* buffer)
	internal static void hb_buffer_guess_segment_properties (hb_buffer_t buffer) =>
		Backend.hb_buffer_guess_segment_properties (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_bool_t hb_buffer_has_positions(hb_buffer_t* buffer)
	internal static bool hb_buffer_has_positions (hb_buffer_t buffer) =>
		Backend.hb_buffer_has_positions (NativeHandle.Live (buffer, "Buffer"));

	// extern void hb_buffer_normalize_glyphs(hb_buffer_t* buffer)
	internal static void hb_buffer_normalize_glyphs (hb_buffer_t buffer) =>
		Backend.hb_buffer_normalize_glyphs (NativeHandle.Live (buffer, "Buffer"));

	// extern hb_bool_t hb_buffer_pre_allocate(hb_buffer_t* buffer, unsigned int size)
	internal static bool hb_buffer_pre_allocate (hb_buffer_t buffer, UInt32 size) =>
		Backend.hb_buffer_pre_allocate (NativeHandle.Live (buffer, "Buffer"), size);

	// extern hb_buffer_t* hb_buffer_reference(hb_buffer_t* buffer)
	internal static hb_buffer_t hb_buffer_reference (hb_buffer_t buffer) =>
		Backend.hb_buffer_reference (buffer);

	// extern void hb_buffer_reset(hb_buffer_t* buffer)
	internal static void hb_buffer_reset (hb_buffer_t buffer) =>
		Backend.hb_buffer_reset (NativeHandle.Live (buffer, "Buffer"));

	// extern void hb_buffer_reverse(hb_buffer_t* buffer)
	internal static void hb_buffer_reverse (hb_buffer_t buffer) =>
		Backend.hb_buffer_reverse (NativeHandle.Live (buffer, "Buffer"));

	// extern void hb_buffer_reverse_clusters(hb_buffer_t* buffer)
	internal static void hb_buffer_reverse_clusters (hb_buffer_t buffer) =>
		Backend.hb_buffer_reverse_clusters (NativeHandle.Live (buffer, "Buffer"));

	// extern void hb_buffer_reverse_range(hb_buffer_t* buffer, unsigned int start, unsigned int end)
	internal static void hb_buffer_reverse_range (hb_buffer_t buffer, UInt32 start, UInt32 end) =>
		Backend.hb_buffer_reverse_range (NativeHandle.Live (buffer, "Buffer"), start, end);

	// extern unsigned int hb_buffer_serialize(hb_buffer_t* buffer, unsigned int start, unsigned int end, char* buf, unsigned int buf_size, unsigned int* buf_consumed, hb_font_t* font, hb_buffer_serialize_format_t format, hb_buffer_serialize_flags_t flags)
	internal static UInt32 hb_buffer_serialize (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags) =>
		Backend.hb_buffer_serialize (NativeHandle.Live (buffer, "Buffer"), start, end, buf, buf_size, buf_consumed, NativeHandle.Live (font, "Font"), format, flags);

	// extern hb_buffer_serialize_format_t hb_buffer_serialize_format_from_string(const char* str, int len)
	internal static SerializeFormat hb_buffer_serialize_format_from_string (void* str, Int32 len) =>
		Backend.hb_buffer_serialize_format_from_string (str, len);

	// extern const char* hb_buffer_serialize_format_to_string(hb_buffer_serialize_format_t format)
	internal static void* hb_buffer_serialize_format_to_string (SerializeFormat format) =>
		Backend.hb_buffer_serialize_format_to_string (format);

	// extern unsigned int hb_buffer_serialize_glyphs(hb_buffer_t* buffer, unsigned int start, unsigned int end, char* buf, unsigned int buf_size, unsigned int* buf_consumed, hb_font_t* font, hb_buffer_serialize_format_t format, hb_buffer_serialize_flags_t flags)
	internal static UInt32 hb_buffer_serialize_glyphs (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags) =>
		Backend.hb_buffer_serialize_glyphs (NativeHandle.Live (buffer, "Buffer"), start, end, buf, buf_size, buf_consumed, font, format, flags);

	// extern const char** hb_buffer_serialize_list_formats()
	internal static void** hb_buffer_serialize_list_formats () =>
		Backend.hb_buffer_serialize_list_formats ();

	// extern unsigned int hb_buffer_serialize_unicode(hb_buffer_t* buffer, unsigned int start, unsigned int end, char* buf, unsigned int buf_size, unsigned int* buf_consumed, hb_buffer_serialize_format_t format, hb_buffer_serialize_flags_t flags)
	internal static UInt32 hb_buffer_serialize_unicode (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, SerializeFormat format, SerializeFlag flags) =>
		Backend.hb_buffer_serialize_unicode (NativeHandle.Live (buffer, "Buffer"), start, end, buf, buf_size, buf_consumed, format, flags);

	// extern void hb_buffer_set_cluster_level(hb_buffer_t* buffer, hb_buffer_cluster_level_t cluster_level)
	internal static void hb_buffer_set_cluster_level (hb_buffer_t buffer, ClusterLevel cluster_level) =>
		Backend.hb_buffer_set_cluster_level (NativeHandle.Live (buffer, "Buffer"), cluster_level);

	// extern void hb_buffer_set_content_type(hb_buffer_t* buffer, hb_buffer_content_type_t content_type)
	internal static void hb_buffer_set_content_type (hb_buffer_t buffer, ContentType content_type) =>
		Backend.hb_buffer_set_content_type (NativeHandle.Live (buffer, "Buffer"), content_type);

	// extern void hb_buffer_set_direction(hb_buffer_t* buffer, hb_direction_t direction)
	internal static void hb_buffer_set_direction (hb_buffer_t buffer, Direction direction) =>
		Backend.hb_buffer_set_direction (NativeHandle.Live (buffer, "Buffer"), direction);

	// extern void hb_buffer_set_flags(hb_buffer_t* buffer, hb_buffer_flags_t flags)
	internal static void hb_buffer_set_flags (hb_buffer_t buffer, BufferFlags flags) =>
		Backend.hb_buffer_set_flags (NativeHandle.Live (buffer, "Buffer"), flags);

	// extern void hb_buffer_set_invisible_glyph(hb_buffer_t* buffer, hb_codepoint_t invisible)
	internal static void hb_buffer_set_invisible_glyph (hb_buffer_t buffer, UInt32 invisible) =>
		Backend.hb_buffer_set_invisible_glyph (NativeHandle.Live (buffer, "Buffer"), invisible);

	// extern void hb_buffer_set_language(hb_buffer_t* buffer, hb_language_t language)
	internal static void hb_buffer_set_language (hb_buffer_t buffer, IntPtr language) =>
		Backend.hb_buffer_set_language (NativeHandle.Live (buffer, "Buffer"), language);

	// extern hb_bool_t hb_buffer_set_length(hb_buffer_t* buffer, unsigned int length)
	internal static bool hb_buffer_set_length (hb_buffer_t buffer, UInt32 length) =>
		Backend.hb_buffer_set_length (NativeHandle.Live (buffer, "Buffer"), length);

	// extern void hb_buffer_set_message_func(hb_buffer_t* buffer, hb_buffer_message_func_t func, void* user_data, hb_destroy_func_t destroy)
	internal static void hb_buffer_set_message_func (hb_buffer_t buffer, void* func, void* user_data, void* destroy) =>
		Backend.hb_buffer_set_message_func (NativeHandle.Live (buffer, "Buffer"), func, user_data, destroy);

	// extern void hb_buffer_set_not_found_glyph(hb_buffer_t* buffer, hb_codepoint_t not_found)
	internal static void hb_buffer_set_not_found_glyph (hb_buffer_t buffer, UInt32 not_found) =>
		Backend.hb_buffer_set_not_found_glyph (NativeHandle.Live (buffer, "Buffer"), not_found);

	// extern void hb_buffer_set_not_found_variation_selector_glyph(hb_buffer_t* buffer, hb_codepoint_t not_found_variation_selector)
	internal static void hb_buffer_set_not_found_variation_selector_glyph (hb_buffer_t buffer, UInt32 not_found_variation_selector) =>
		Backend.hb_buffer_set_not_found_variation_selector_glyph (NativeHandle.Live (buffer, "Buffer"), not_found_variation_selector);

	// extern void hb_buffer_set_random_state(hb_buffer_t* buffer, unsigned int state)
	internal static void hb_buffer_set_random_state (hb_buffer_t buffer, UInt32 state) =>
		Backend.hb_buffer_set_random_state (NativeHandle.Live (buffer, "Buffer"), state);

	// extern void hb_buffer_set_replacement_codepoint(hb_buffer_t* buffer, hb_codepoint_t replacement)
	internal static void hb_buffer_set_replacement_codepoint (hb_buffer_t buffer, UInt32 replacement) =>
		Backend.hb_buffer_set_replacement_codepoint (NativeHandle.Live (buffer, "Buffer"), replacement);

	// extern void hb_buffer_set_script(hb_buffer_t* buffer, hb_script_t script)
	internal static void hb_buffer_set_script (hb_buffer_t buffer, UInt32 script) =>
		Backend.hb_buffer_set_script (NativeHandle.Live (buffer, "Buffer"), script);

	// extern void hb_buffer_set_unicode_funcs(hb_buffer_t* buffer, hb_unicode_funcs_t* unicode_funcs)
	internal static void hb_buffer_set_unicode_funcs (hb_buffer_t buffer, hb_unicode_funcs_t unicode_funcs) =>
		Backend.hb_buffer_set_unicode_funcs (NativeHandle.Live (buffer, "Buffer"), unicode_funcs);

	// extern hb_glyph_flags_t hb_glyph_info_get_glyph_flags(const hb_glyph_info_t* info)
	internal static GlyphFlags hb_glyph_info_get_glyph_flags (GlyphInfo* info) =>
		Backend.hb_glyph_info_get_glyph_flags (info);

	#endregion

}
