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
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_add (hb_buffer_t buffer, UInt32 codepoint, UInt32 cluster);

	// extern void hb_buffer_add_codepoints(hb_buffer_t* buffer, const hb_codepoint_t* text, int text_length, unsigned int item_offset, int item_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_codepoints")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_add_codepoints (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

	// extern void hb_buffer_add_latin1(hb_buffer_t* buffer, const uint8_t* text, int text_length, unsigned int item_offset, int item_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_latin1")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_add_latin1 (hb_buffer_t buffer, Byte* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

	// extern void hb_buffer_add_utf16(hb_buffer_t* buffer, const uint16_t* text, int text_length, unsigned int item_offset, int item_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_utf16")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_add_utf16 (hb_buffer_t buffer, UInt16* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

	// extern void hb_buffer_add_utf32(hb_buffer_t* buffer, const uint32_t* text, int text_length, unsigned int item_offset, int item_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_utf32")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_add_utf32 (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

	// extern void hb_buffer_add_utf8(hb_buffer_t* buffer, const char* text, int text_length, unsigned int item_offset, int item_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_utf8")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_add_utf8 (hb_buffer_t buffer, /* char */ void* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

	// extern hb_bool_t hb_buffer_allocation_successful(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_allocation_successful")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_buffer_allocation_successful (hb_buffer_t buffer);

	// extern void hb_buffer_append(hb_buffer_t* buffer, const hb_buffer_t* source, unsigned int start, unsigned int end)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_append")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_append (hb_buffer_t buffer, hb_buffer_t source, UInt32 start, UInt32 end);

	// extern void hb_buffer_changed(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_changed")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_changed (hb_buffer_t buffer);

	// extern void hb_buffer_clear_contents(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_clear_contents")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_clear_contents (hb_buffer_t buffer);

	// extern hb_buffer_t* hb_buffer_create()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_buffer_t hb_buffer_create ();

	// extern hb_buffer_t* hb_buffer_create_similar(const hb_buffer_t* src)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_create_similar")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_buffer_t hb_buffer_create_similar (hb_buffer_t src);

	// extern hb_bool_t hb_buffer_deserialize_glyphs(hb_buffer_t* buffer, const char* buf, int buf_len, const char** end_ptr, hb_font_t* font, hb_buffer_serialize_format_t format)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_deserialize_glyphs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_buffer_deserialize_glyphs (hb_buffer_t buffer, [MarshalAs (UnmanagedType.LPStr)] String buf, Int32 buf_len, /* char */ void** end_ptr, hb_font_t font, SerializeFormat format);

	// extern hb_bool_t hb_buffer_deserialize_unicode(hb_buffer_t* buffer, const char* buf, int buf_len, const char** end_ptr, hb_buffer_serialize_format_t format)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_deserialize_unicode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_buffer_deserialize_unicode (hb_buffer_t buffer, /* char */ void* buf, Int32 buf_len, /* char */ void** end_ptr, SerializeFormat format);

	// extern void hb_buffer_destroy(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_destroy (hb_buffer_t buffer);

	// extern hb_buffer_diff_flags_t hb_buffer_diff(hb_buffer_t* buffer, hb_buffer_t* reference, hb_codepoint_t dottedcircle_glyph, unsigned int position_fuzz)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_diff")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial BufferDiffFlags hb_buffer_diff (hb_buffer_t buffer, hb_buffer_t reference, UInt32 dottedcircle_glyph, UInt32 position_fuzz);

	// extern hb_buffer_cluster_level_t hb_buffer_get_cluster_level(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_cluster_level")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial ClusterLevel hb_buffer_get_cluster_level (hb_buffer_t buffer);

	// extern hb_buffer_content_type_t hb_buffer_get_content_type(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_content_type")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial ContentType hb_buffer_get_content_type (hb_buffer_t buffer);

	// extern hb_direction_t hb_buffer_get_direction(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Direction hb_buffer_get_direction (hb_buffer_t buffer);

	// extern hb_buffer_t* hb_buffer_get_empty()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_buffer_t hb_buffer_get_empty ();

	// extern hb_buffer_flags_t hb_buffer_get_flags(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_flags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial BufferFlags hb_buffer_get_flags (hb_buffer_t buffer);

	// extern hb_glyph_info_t* hb_buffer_get_glyph_infos(hb_buffer_t* buffer, unsigned int* length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_glyph_infos")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial GlyphInfo* hb_buffer_get_glyph_infos (hb_buffer_t buffer, UInt32* length);

	// extern hb_glyph_position_t* hb_buffer_get_glyph_positions(hb_buffer_t* buffer, unsigned int* length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_glyph_positions")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial GlyphPosition* hb_buffer_get_glyph_positions (hb_buffer_t buffer, UInt32* length);

	// extern hb_codepoint_t hb_buffer_get_invisible_glyph(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_invisible_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_get_invisible_glyph (hb_buffer_t buffer);

	// extern hb_language_t hb_buffer_get_language(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_language")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial IntPtr hb_buffer_get_language (hb_buffer_t buffer);

	// extern unsigned int hb_buffer_get_length(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_length")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_get_length (hb_buffer_t buffer);

	// extern hb_codepoint_t hb_buffer_get_not_found_glyph(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_not_found_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_get_not_found_glyph (hb_buffer_t buffer);

	// extern hb_codepoint_t hb_buffer_get_not_found_variation_selector_glyph(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_not_found_variation_selector_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_get_not_found_variation_selector_glyph (hb_buffer_t buffer);

	// extern unsigned int hb_buffer_get_random_state(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_random_state")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_get_random_state (hb_buffer_t buffer);

	// extern hb_codepoint_t hb_buffer_get_replacement_codepoint(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_replacement_codepoint")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_get_replacement_codepoint (hb_buffer_t buffer);

	// extern hb_script_t hb_buffer_get_script(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_script")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_get_script (hb_buffer_t buffer);

	// extern hb_unicode_funcs_t* hb_buffer_get_unicode_funcs(const hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_unicode_funcs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_unicode_funcs_t hb_buffer_get_unicode_funcs (hb_buffer_t buffer);

	// extern void hb_buffer_guess_segment_properties(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_guess_segment_properties")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_guess_segment_properties (hb_buffer_t buffer);

	// extern hb_bool_t hb_buffer_has_positions(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_has_positions")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_buffer_has_positions (hb_buffer_t buffer);

	// extern void hb_buffer_normalize_glyphs(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_normalize_glyphs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_normalize_glyphs (hb_buffer_t buffer);

	// extern hb_bool_t hb_buffer_pre_allocate(hb_buffer_t* buffer, unsigned int size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_pre_allocate")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_buffer_pre_allocate (hb_buffer_t buffer, UInt32 size);

	// extern hb_buffer_t* hb_buffer_reference(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_buffer_t hb_buffer_reference (hb_buffer_t buffer);

	// extern void hb_buffer_reset(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_reset (hb_buffer_t buffer);

	// extern void hb_buffer_reverse(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reverse")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_reverse (hb_buffer_t buffer);

	// extern void hb_buffer_reverse_clusters(hb_buffer_t* buffer)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reverse_clusters")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_reverse_clusters (hb_buffer_t buffer);

	// extern void hb_buffer_reverse_range(hb_buffer_t* buffer, unsigned int start, unsigned int end)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reverse_range")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_reverse_range (hb_buffer_t buffer, UInt32 start, UInt32 end);

	// extern unsigned int hb_buffer_serialize(hb_buffer_t* buffer, unsigned int start, unsigned int end, char* buf, unsigned int buf_size, unsigned int* buf_consumed, hb_font_t* font, hb_buffer_serialize_format_t format, hb_buffer_serialize_flags_t flags)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_serialize (hb_buffer_t buffer, UInt32 start, UInt32 end, /* char */ void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags);

	// extern hb_buffer_serialize_format_t hb_buffer_serialize_format_from_string(const char* str, int len)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_format_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SerializeFormat hb_buffer_serialize_format_from_string (/* char */ void* str, Int32 len);

	// extern const char* hb_buffer_serialize_format_to_string(hb_buffer_serialize_format_t format)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_format_to_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void* hb_buffer_serialize_format_to_string (SerializeFormat format);

	// extern unsigned int hb_buffer_serialize_glyphs(hb_buffer_t* buffer, unsigned int start, unsigned int end, char* buf, unsigned int buf_size, unsigned int* buf_consumed, hb_font_t* font, hb_buffer_serialize_format_t format, hb_buffer_serialize_flags_t flags)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_glyphs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_serialize_glyphs (hb_buffer_t buffer, UInt32 start, UInt32 end, /* char */ void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags);

	// extern const char** hb_buffer_serialize_list_formats()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_list_formats")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void** hb_buffer_serialize_list_formats ();

	// extern unsigned int hb_buffer_serialize_unicode(hb_buffer_t* buffer, unsigned int start, unsigned int end, char* buf, unsigned int buf_size, unsigned int* buf_consumed, hb_buffer_serialize_format_t format, hb_buffer_serialize_flags_t flags)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_unicode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_buffer_serialize_unicode (hb_buffer_t buffer, UInt32 start, UInt32 end, /* char */ void* buf, UInt32 buf_size, UInt32* buf_consumed, SerializeFormat format, SerializeFlag flags);

	// extern void hb_buffer_set_cluster_level(hb_buffer_t* buffer, hb_buffer_cluster_level_t cluster_level)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_cluster_level")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_cluster_level (hb_buffer_t buffer, ClusterLevel cluster_level);

	// extern void hb_buffer_set_content_type(hb_buffer_t* buffer, hb_buffer_content_type_t content_type)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_content_type")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_content_type (hb_buffer_t buffer, ContentType content_type);

	// extern void hb_buffer_set_direction(hb_buffer_t* buffer, hb_direction_t direction)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_direction (hb_buffer_t buffer, Direction direction);

	// extern void hb_buffer_set_flags(hb_buffer_t* buffer, hb_buffer_flags_t flags)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_flags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_flags (hb_buffer_t buffer, BufferFlags flags);

	// extern void hb_buffer_set_invisible_glyph(hb_buffer_t* buffer, hb_codepoint_t invisible)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_invisible_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_invisible_glyph (hb_buffer_t buffer, UInt32 invisible);

	// extern void hb_buffer_set_language(hb_buffer_t* buffer, hb_language_t language)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_language")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_language (hb_buffer_t buffer, IntPtr language);

	// extern hb_bool_t hb_buffer_set_length(hb_buffer_t* buffer, unsigned int length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_length")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_buffer_set_length (hb_buffer_t buffer, UInt32 length);

	// extern void hb_buffer_set_message_func(hb_buffer_t* buffer, hb_buffer_message_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_message_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_message_func (hb_buffer_t buffer, void* func, void* user_data, void* destroy);

	// extern void hb_buffer_set_not_found_glyph(hb_buffer_t* buffer, hb_codepoint_t not_found)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_not_found_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_not_found_glyph (hb_buffer_t buffer, UInt32 not_found);

	// extern void hb_buffer_set_not_found_variation_selector_glyph(hb_buffer_t* buffer, hb_codepoint_t not_found_variation_selector)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_not_found_variation_selector_glyph")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_not_found_variation_selector_glyph (hb_buffer_t buffer, UInt32 not_found_variation_selector);

	// extern void hb_buffer_set_random_state(hb_buffer_t* buffer, unsigned int state)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_random_state")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_random_state (hb_buffer_t buffer, UInt32 state);

	// extern void hb_buffer_set_replacement_codepoint(hb_buffer_t* buffer, hb_codepoint_t replacement)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_replacement_codepoint")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_replacement_codepoint (hb_buffer_t buffer, UInt32 replacement);

	// extern void hb_buffer_set_script(hb_buffer_t* buffer, hb_script_t script)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_script")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_script (hb_buffer_t buffer, UInt32 script);

	// extern void hb_buffer_set_unicode_funcs(hb_buffer_t* buffer, hb_unicode_funcs_t* unicode_funcs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_unicode_funcs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_buffer_set_unicode_funcs (hb_buffer_t buffer, hb_unicode_funcs_t unicode_funcs);

	// extern hb_glyph_flags_t hb_glyph_info_get_glyph_flags(const hb_glyph_info_t* info)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_glyph_info_get_glyph_flags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial GlyphFlags hb_glyph_info_get_glyph_flags (GlyphInfo* info);

	#endregion

}
