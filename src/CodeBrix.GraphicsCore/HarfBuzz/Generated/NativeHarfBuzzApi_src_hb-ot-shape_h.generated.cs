using System;
using hb_buffer_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_set_t = System.IntPtr;
using hb_shape_plan_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-shape_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual UInt32 hb_ot_shape_get_buffer_format_serial () =>
		throw NativeBackend.NotSupported (nameof (hb_ot_shape_get_buffer_format_serial));

	internal virtual void hb_ot_shape_glyphs_closure (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features, hb_set_t glyphs) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_shape_glyphs_closure));

	internal virtual void hb_ot_shape_plan_collect_lookups (hb_shape_plan_t shape_plan, UInt32 table_tag, hb_set_t lookup_indexes) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_shape_plan_collect_lookups));

	internal virtual UInt32 hb_ot_shape_plan_get_feature_tags (hb_shape_plan_t shape_plan, UInt32 start_offset, UInt32* tag_count, UInt32* tags) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_shape_plan_get_feature_tags));
}
