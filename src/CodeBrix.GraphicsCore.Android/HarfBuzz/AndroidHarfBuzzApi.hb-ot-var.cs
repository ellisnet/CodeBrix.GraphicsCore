using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override bool hb_ot_var_has_data (IntPtr face) =>
		Face (face).HasVariationData;

	internal override uint hb_ot_var_get_axis_count (IntPtr face) =>
		(uint)Face (face).VariationAxisCount;

	internal override uint hb_ot_var_get_axis_infos (IntPtr face, uint start_offset, uint* axes_count, OpenTypeVarAxisInfo* axes_array) =>
		CopyPart<HB.OpenTypeVarAxisInfo> (Face (face).VariationAxisInfos, start_offset, axes_count, axes_array);

	internal override bool hb_ot_var_find_axis_info (IntPtr face, uint axis_tag, OpenTypeVarAxisInfo* axis_info) =>
		Face (face).TryFindVariationAxis (axis_tag, out *(HB.OpenTypeVarAxisInfo*)axis_info);

	internal override uint hb_ot_var_get_named_instance_count (IntPtr face) =>
		(uint)Face (face).NamedInstanceCount;

	internal override OpenTypeNameId hb_ot_var_named_instance_get_subfamily_name_id (IntPtr face, uint instance_index) =>
		(OpenTypeNameId)Face (face).GetNamedInstanceSubfamilyNameId (checked ((int)instance_index));

	internal override OpenTypeNameId hb_ot_var_named_instance_get_postscript_name_id (IntPtr face, uint instance_index) =>
		(OpenTypeNameId)Face (face).GetNamedInstancePostScriptNameId (checked ((int)instance_index));

	internal override uint hb_ot_var_named_instance_get_design_coords (IntPtr face, uint instance_index, uint* coords_length, float* coords) =>
		CopyPart<float> (Face (face).GetNamedInstanceDesignCoords (checked ((int)instance_index)), 0, coords_length, coords);

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_var_normalize_coords (IntPtr face, uint coords_length, float* design_coords, int* normalized_coords) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_var_normalize_variations (IntPtr face, Variation* variations, uint variations_length, int* coords, uint coords_length) =>
		throw NotOnAndroid.Operation ();
}
