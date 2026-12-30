using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_buffer_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-buffer_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override void hb_buffer_add (hb_buffer_t buffer, UInt32 codepoint, UInt32 cluster) =>
		Native.hb_buffer_add (buffer, codepoint, cluster);

	internal override void hb_buffer_add_codepoints (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Native.hb_buffer_add_codepoints (buffer, text, text_length, item_offset, item_length);

	internal override void hb_buffer_add_latin1 (hb_buffer_t buffer, Byte* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Native.hb_buffer_add_latin1 (buffer, text, text_length, item_offset, item_length);

	internal override void hb_buffer_add_utf16 (hb_buffer_t buffer, UInt16* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Native.hb_buffer_add_utf16 (buffer, text, text_length, item_offset, item_length);

	internal override void hb_buffer_add_utf32 (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Native.hb_buffer_add_utf32 (buffer, text, text_length, item_offset, item_length);

	internal override void hb_buffer_add_utf8 (hb_buffer_t buffer, void* text, Int32 text_length, UInt32 item_offset, Int32 item_length) =>
		Native.hb_buffer_add_utf8 (buffer, text, text_length, item_offset, item_length);

	internal override bool hb_buffer_allocation_successful (hb_buffer_t buffer) =>
		Native.hb_buffer_allocation_successful (buffer);

	internal override void hb_buffer_append (hb_buffer_t buffer, hb_buffer_t source, UInt32 start, UInt32 end) =>
		Native.hb_buffer_append (buffer, source, start, end);

	internal override void hb_buffer_changed (hb_buffer_t buffer) =>
		Native.hb_buffer_changed (buffer);

	internal override void hb_buffer_clear_contents (hb_buffer_t buffer) =>
		Native.hb_buffer_clear_contents (buffer);

	internal override hb_buffer_t hb_buffer_create () =>
		Native.hb_buffer_create ();

	internal override hb_buffer_t hb_buffer_create_similar (hb_buffer_t src) =>
		Native.hb_buffer_create_similar (src);

	internal override bool hb_buffer_deserialize_glyphs (hb_buffer_t buffer, String buf, Int32 buf_len, void** end_ptr, hb_font_t font, SerializeFormat format) =>
		Native.hb_buffer_deserialize_glyphs (buffer, buf, buf_len, end_ptr, font, format);

	internal override bool hb_buffer_deserialize_unicode (hb_buffer_t buffer, void* buf, Int32 buf_len, void** end_ptr, SerializeFormat format) =>
		Native.hb_buffer_deserialize_unicode (buffer, buf, buf_len, end_ptr, format);

	internal override void hb_buffer_destroy (hb_buffer_t buffer) =>
		Native.hb_buffer_destroy (buffer);

	internal override BufferDiffFlags hb_buffer_diff (hb_buffer_t buffer, hb_buffer_t reference, UInt32 dottedcircle_glyph, UInt32 position_fuzz) =>
		Native.hb_buffer_diff (buffer, reference, dottedcircle_glyph, position_fuzz);

	internal override ClusterLevel hb_buffer_get_cluster_level (hb_buffer_t buffer) =>
		Native.hb_buffer_get_cluster_level (buffer);

	internal override ContentType hb_buffer_get_content_type (hb_buffer_t buffer) =>
		Native.hb_buffer_get_content_type (buffer);

	internal override Direction hb_buffer_get_direction (hb_buffer_t buffer) =>
		Native.hb_buffer_get_direction (buffer);

	internal override hb_buffer_t hb_buffer_get_empty () =>
		Native.hb_buffer_get_empty ();

	internal override BufferFlags hb_buffer_get_flags (hb_buffer_t buffer) =>
		Native.hb_buffer_get_flags (buffer);

	internal override GlyphInfo* hb_buffer_get_glyph_infos (hb_buffer_t buffer, UInt32* length) =>
		Native.hb_buffer_get_glyph_infos (buffer, length);

	internal override GlyphPosition* hb_buffer_get_glyph_positions (hb_buffer_t buffer, UInt32* length) =>
		Native.hb_buffer_get_glyph_positions (buffer, length);

	internal override UInt32 hb_buffer_get_invisible_glyph (hb_buffer_t buffer) =>
		Native.hb_buffer_get_invisible_glyph (buffer);

	internal override IntPtr hb_buffer_get_language (hb_buffer_t buffer) =>
		Native.hb_buffer_get_language (buffer);

	internal override UInt32 hb_buffer_get_length (hb_buffer_t buffer) =>
		Native.hb_buffer_get_length (buffer);

	internal override UInt32 hb_buffer_get_not_found_glyph (hb_buffer_t buffer) =>
		Native.hb_buffer_get_not_found_glyph (buffer);

	internal override UInt32 hb_buffer_get_not_found_variation_selector_glyph (hb_buffer_t buffer) =>
		Native.hb_buffer_get_not_found_variation_selector_glyph (buffer);

	internal override UInt32 hb_buffer_get_random_state (hb_buffer_t buffer) =>
		Native.hb_buffer_get_random_state (buffer);

	internal override UInt32 hb_buffer_get_replacement_codepoint (hb_buffer_t buffer) =>
		Native.hb_buffer_get_replacement_codepoint (buffer);

	internal override UInt32 hb_buffer_get_script (hb_buffer_t buffer) =>
		Native.hb_buffer_get_script (buffer);

	internal override hb_unicode_funcs_t hb_buffer_get_unicode_funcs (hb_buffer_t buffer) =>
		Native.hb_buffer_get_unicode_funcs (buffer);

	internal override void hb_buffer_guess_segment_properties (hb_buffer_t buffer) =>
		Native.hb_buffer_guess_segment_properties (buffer);

	internal override bool hb_buffer_has_positions (hb_buffer_t buffer) =>
		Native.hb_buffer_has_positions (buffer);

	internal override void hb_buffer_normalize_glyphs (hb_buffer_t buffer) =>
		Native.hb_buffer_normalize_glyphs (buffer);

	internal override bool hb_buffer_pre_allocate (hb_buffer_t buffer, UInt32 size) =>
		Native.hb_buffer_pre_allocate (buffer, size);

	internal override hb_buffer_t hb_buffer_reference (hb_buffer_t buffer) =>
		Native.hb_buffer_reference (buffer);

	internal override void hb_buffer_reset (hb_buffer_t buffer) =>
		Native.hb_buffer_reset (buffer);

	internal override void hb_buffer_reverse (hb_buffer_t buffer) =>
		Native.hb_buffer_reverse (buffer);

	internal override void hb_buffer_reverse_clusters (hb_buffer_t buffer) =>
		Native.hb_buffer_reverse_clusters (buffer);

	internal override void hb_buffer_reverse_range (hb_buffer_t buffer, UInt32 start, UInt32 end) =>
		Native.hb_buffer_reverse_range (buffer, start, end);

	internal override UInt32 hb_buffer_serialize (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags) =>
		Native.hb_buffer_serialize (buffer, start, end, buf, buf_size, buf_consumed, font, format, flags);

	internal override SerializeFormat hb_buffer_serialize_format_from_string (void* str, Int32 len) =>
		Native.hb_buffer_serialize_format_from_string (str, len);

	internal override void* hb_buffer_serialize_format_to_string (SerializeFormat format) =>
		Native.hb_buffer_serialize_format_to_string (format);

	internal override UInt32 hb_buffer_serialize_glyphs (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags) =>
		Native.hb_buffer_serialize_glyphs (buffer, start, end, buf, buf_size, buf_consumed, font, format, flags);

	internal override void** hb_buffer_serialize_list_formats () =>
		Native.hb_buffer_serialize_list_formats ();

	internal override UInt32 hb_buffer_serialize_unicode (hb_buffer_t buffer, UInt32 start, UInt32 end, void* buf, UInt32 buf_size, UInt32* buf_consumed, SerializeFormat format, SerializeFlag flags) =>
		Native.hb_buffer_serialize_unicode (buffer, start, end, buf, buf_size, buf_consumed, format, flags);

	internal override void hb_buffer_set_cluster_level (hb_buffer_t buffer, ClusterLevel cluster_level) =>
		Native.hb_buffer_set_cluster_level (buffer, cluster_level);

	internal override void hb_buffer_set_content_type (hb_buffer_t buffer, ContentType content_type) =>
		Native.hb_buffer_set_content_type (buffer, content_type);

	internal override void hb_buffer_set_direction (hb_buffer_t buffer, Direction direction) =>
		Native.hb_buffer_set_direction (buffer, direction);

	internal override void hb_buffer_set_flags (hb_buffer_t buffer, BufferFlags flags) =>
		Native.hb_buffer_set_flags (buffer, flags);

	internal override void hb_buffer_set_invisible_glyph (hb_buffer_t buffer, UInt32 invisible) =>
		Native.hb_buffer_set_invisible_glyph (buffer, invisible);

	internal override void hb_buffer_set_language (hb_buffer_t buffer, IntPtr language) =>
		Native.hb_buffer_set_language (buffer, language);

	internal override bool hb_buffer_set_length (hb_buffer_t buffer, UInt32 length) =>
		Native.hb_buffer_set_length (buffer, length);

	internal override void hb_buffer_set_message_func (hb_buffer_t buffer, void* func, void* user_data, void* destroy) =>
		Native.hb_buffer_set_message_func (buffer, func, user_data, destroy);

	internal override void hb_buffer_set_not_found_glyph (hb_buffer_t buffer, UInt32 not_found) =>
		Native.hb_buffer_set_not_found_glyph (buffer, not_found);

	internal override void hb_buffer_set_not_found_variation_selector_glyph (hb_buffer_t buffer, UInt32 not_found_variation_selector) =>
		Native.hb_buffer_set_not_found_variation_selector_glyph (buffer, not_found_variation_selector);

	internal override void hb_buffer_set_random_state (hb_buffer_t buffer, UInt32 state) =>
		Native.hb_buffer_set_random_state (buffer, state);

	internal override void hb_buffer_set_replacement_codepoint (hb_buffer_t buffer, UInt32 replacement) =>
		Native.hb_buffer_set_replacement_codepoint (buffer, replacement);

	internal override void hb_buffer_set_script (hb_buffer_t buffer, UInt32 script) =>
		Native.hb_buffer_set_script (buffer, script);

	internal override void hb_buffer_set_unicode_funcs (hb_buffer_t buffer, hb_unicode_funcs_t unicode_funcs) =>
		Native.hb_buffer_set_unicode_funcs (buffer, unicode_funcs);

	internal override GlyphFlags hb_glyph_info_get_glyph_flags (GlyphInfo* info) =>
		Native.hb_glyph_info_get_glyph_flags (info);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_add (hb_buffer_t buffer, UInt32 codepoint, UInt32 cluster);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_codepoints")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_add_codepoints (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_latin1")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_add_latin1 (hb_buffer_t buffer, Byte* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_utf16")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_add_utf16 (hb_buffer_t buffer, UInt16* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_utf32")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_add_utf32 (hb_buffer_t buffer, UInt32* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_add_utf8")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_add_utf8 (hb_buffer_t buffer, /* char */ void* text, Int32 text_length, UInt32 item_offset, Int32 item_length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_allocation_successful")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_buffer_allocation_successful (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_append")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_append (hb_buffer_t buffer, hb_buffer_t source, UInt32 start, UInt32 end);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_changed")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_changed (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_clear_contents")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_clear_contents (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_buffer_t hb_buffer_create ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_create_similar")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_buffer_t hb_buffer_create_similar (hb_buffer_t src);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_deserialize_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_buffer_deserialize_glyphs (hb_buffer_t buffer, [MarshalAs (UnmanagedType.LPUTF8Str)] String buf, Int32 buf_len, /* char */ void** end_ptr, hb_font_t font, SerializeFormat format);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_deserialize_unicode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_buffer_deserialize_unicode (hb_buffer_t buffer, /* char */ void* buf, Int32 buf_len, /* char */ void** end_ptr, SerializeFormat format);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_destroy (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_diff")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial BufferDiffFlags hb_buffer_diff (hb_buffer_t buffer, hb_buffer_t reference, UInt32 dottedcircle_glyph, UInt32 position_fuzz);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_cluster_level")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial ClusterLevel hb_buffer_get_cluster_level (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_content_type")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial ContentType hb_buffer_get_content_type (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Direction hb_buffer_get_direction (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_buffer_t hb_buffer_get_empty ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_flags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial BufferFlags hb_buffer_get_flags (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_glyph_infos")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GlyphInfo* hb_buffer_get_glyph_infos (hb_buffer_t buffer, UInt32* length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_glyph_positions")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GlyphPosition* hb_buffer_get_glyph_positions (hb_buffer_t buffer, UInt32* length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_invisible_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_get_invisible_glyph (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_language")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial IntPtr hb_buffer_get_language (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_length")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_get_length (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_not_found_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_get_not_found_glyph (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_not_found_variation_selector_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_get_not_found_variation_selector_glyph (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_random_state")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_get_random_state (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_replacement_codepoint")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_get_replacement_codepoint (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_script")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_get_script (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_get_unicode_funcs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_unicode_funcs_t hb_buffer_get_unicode_funcs (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_guess_segment_properties")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_guess_segment_properties (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_has_positions")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_buffer_has_positions (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_normalize_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_normalize_glyphs (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_pre_allocate")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_buffer_pre_allocate (hb_buffer_t buffer, UInt32 size);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_buffer_t hb_buffer_reference (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_reset (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reverse")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_reverse (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reverse_clusters")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_reverse_clusters (hb_buffer_t buffer);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_reverse_range")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_reverse_range (hb_buffer_t buffer, UInt32 start, UInt32 end);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_serialize (hb_buffer_t buffer, UInt32 start, UInt32 end, /* char */ void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_format_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial SerializeFormat hb_buffer_serialize_format_from_string (/* char */ void* str, Int32 len);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_format_to_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void* hb_buffer_serialize_format_to_string (SerializeFormat format);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_glyphs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_serialize_glyphs (hb_buffer_t buffer, UInt32 start, UInt32 end, /* char */ void* buf, UInt32 buf_size, UInt32* buf_consumed, hb_font_t font, SerializeFormat format, SerializeFlag flags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_list_formats")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void** hb_buffer_serialize_list_formats ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_serialize_unicode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_buffer_serialize_unicode (hb_buffer_t buffer, UInt32 start, UInt32 end, /* char */ void* buf, UInt32 buf_size, UInt32* buf_consumed, SerializeFormat format, SerializeFlag flags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_cluster_level")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_cluster_level (hb_buffer_t buffer, ClusterLevel cluster_level);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_content_type")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_content_type (hb_buffer_t buffer, ContentType content_type);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_direction (hb_buffer_t buffer, Direction direction);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_flags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_flags (hb_buffer_t buffer, BufferFlags flags);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_invisible_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_invisible_glyph (hb_buffer_t buffer, UInt32 invisible);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_language")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_language (hb_buffer_t buffer, IntPtr language);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_length")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_buffer_set_length (hb_buffer_t buffer, UInt32 length);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_message_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_message_func (hb_buffer_t buffer, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_not_found_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_not_found_glyph (hb_buffer_t buffer, UInt32 not_found);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_not_found_variation_selector_glyph")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_not_found_variation_selector_glyph (hb_buffer_t buffer, UInt32 not_found_variation_selector);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_random_state")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_random_state (hb_buffer_t buffer, UInt32 state);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_replacement_codepoint")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_replacement_codepoint (hb_buffer_t buffer, UInt32 replacement);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_script")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_script (hb_buffer_t buffer, UInt32 script);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_buffer_set_unicode_funcs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_buffer_set_unicode_funcs (hb_buffer_t buffer, hb_unicode_funcs_t unicode_funcs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_glyph_info_get_glyph_flags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GlyphFlags hb_glyph_info_get_glyph_flags (GlyphInfo* info);
	}
}
