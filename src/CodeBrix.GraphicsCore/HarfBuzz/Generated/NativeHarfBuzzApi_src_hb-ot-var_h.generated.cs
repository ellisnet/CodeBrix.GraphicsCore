using System;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-var_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual bool hb_ot_var_find_axis_info (hb_face_t face, UInt32 axis_tag, OpenTypeVarAxisInfo* axis_info) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_find_axis_info));

	internal virtual UInt32 hb_ot_var_get_axis_count (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_get_axis_count));

	internal virtual UInt32 hb_ot_var_get_axis_infos (hb_face_t face, UInt32 start_offset, UInt32* axes_count, OpenTypeVarAxisInfo* axes_array) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_get_axis_infos));

	internal virtual UInt32 hb_ot_var_get_named_instance_count (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_get_named_instance_count));

	internal virtual bool hb_ot_var_has_data (hb_face_t face) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_has_data));

	internal virtual UInt32 hb_ot_var_named_instance_get_design_coords (hb_face_t face, UInt32 instance_index, UInt32* coords_length, Single* coords) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_named_instance_get_design_coords));

	internal virtual OpenTypeNameId hb_ot_var_named_instance_get_postscript_name_id (hb_face_t face, UInt32 instance_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_named_instance_get_postscript_name_id));

	internal virtual OpenTypeNameId hb_ot_var_named_instance_get_subfamily_name_id (hb_face_t face, UInt32 instance_index) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_named_instance_get_subfamily_name_id));

	internal virtual void hb_ot_var_normalize_coords (hb_face_t face, UInt32 coords_length, Single* design_coords, Int32* normalized_coords) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_normalize_coords));

	internal virtual void hb_ot_var_normalize_variations (hb_face_t face, Variation* variations, UInt32 variations_length, Int32* coords, UInt32 coords_length) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_var_normalize_variations));
}
