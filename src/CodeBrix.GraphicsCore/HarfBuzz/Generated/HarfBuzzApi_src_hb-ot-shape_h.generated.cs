using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_buffer_t = System.IntPtr;
using hb_font_t = System.IntPtr;
using hb_set_t = System.IntPtr;
using hb_shape_plan_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-shape.h

	// extern unsigned int hb_ot_shape_get_buffer_format_serial()
	internal static UInt32 hb_ot_shape_get_buffer_format_serial () =>
		Backend.hb_ot_shape_get_buffer_format_serial ();

	// extern void hb_ot_shape_glyphs_closure(hb_font_t* font, hb_buffer_t* buffer, const hb_feature_t* features, unsigned int num_features, hb_set_t* glyphs)
	internal static void hb_ot_shape_glyphs_closure (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features, hb_set_t glyphs) =>
		Backend.hb_ot_shape_glyphs_closure (NativeHandle.Live (font, "Font"), NativeHandle.Live (buffer, "Buffer"), features, num_features, NativeHandle.Live (glyphs, "Set"));

	// extern void hb_ot_shape_plan_collect_lookups(hb_shape_plan_t* shape_plan, hb_tag_t table_tag, hb_set_t* lookup_indexes)
	internal static void hb_ot_shape_plan_collect_lookups (hb_shape_plan_t shape_plan, UInt32 table_tag, hb_set_t lookup_indexes) =>
		Backend.hb_ot_shape_plan_collect_lookups (NativeHandle.Live (shape_plan, "ShapePlan"), table_tag, NativeHandle.Live (lookup_indexes, "Set"));

	// extern unsigned int hb_ot_shape_plan_get_feature_tags(hb_shape_plan_t* shape_plan, unsigned int start_offset, unsigned int* tag_count, hb_tag_t* tags)
	internal static UInt32 hb_ot_shape_plan_get_feature_tags (hb_shape_plan_t shape_plan, UInt32 start_offset, UInt32* tag_count, UInt32* tags) =>
		Backend.hb_ot_shape_plan_get_feature_tags (NativeHandle.Live (shape_plan, "ShapePlan"), start_offset, tag_count, tags);

	#endregion

}
