using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_buffer_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_set_t = System.IntPtr;
using hb_shape_plan_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-shape_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override UInt32 hb_ot_shape_get_buffer_format_serial () =>
		Native.hb_ot_shape_get_buffer_format_serial ();

	internal override void hb_ot_shape_glyphs_closure (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features, hb_set_t glyphs) =>
		Native.hb_ot_shape_glyphs_closure (font, buffer, features, num_features, glyphs);

	internal override void hb_ot_shape_plan_collect_lookups (hb_shape_plan_t shape_plan, UInt32 table_tag, hb_set_t lookup_indexes) =>
		Native.hb_ot_shape_plan_collect_lookups (shape_plan, table_tag, lookup_indexes);

	internal override UInt32 hb_ot_shape_plan_get_feature_tags (hb_shape_plan_t shape_plan, UInt32 start_offset, UInt32* tag_count, UInt32* tags) =>
		Native.hb_ot_shape_plan_get_feature_tags (shape_plan, start_offset, tag_count, tags);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_shape_get_buffer_format_serial")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_shape_get_buffer_format_serial ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_shape_glyphs_closure")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_shape_glyphs_closure (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features, hb_set_t glyphs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_shape_plan_collect_lookups")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_shape_plan_collect_lookups (hb_shape_plan_t shape_plan, UInt32 table_tag, hb_set_t lookup_indexes);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_shape_plan_get_feature_tags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_shape_plan_get_feature_tags (hb_shape_plan_t shape_plan, UInt32 start_offset, UInt32* tag_count, UInt32* tags);
	}
}
