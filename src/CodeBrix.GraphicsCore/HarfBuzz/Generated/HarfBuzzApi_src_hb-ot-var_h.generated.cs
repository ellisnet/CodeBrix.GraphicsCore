using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-ot-var.h

	// extern hb_bool_t hb_ot_var_find_axis_info(hb_face_t* face, hb_tag_t axis_tag, hb_ot_var_axis_info_t* axis_info)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_find_axis_info")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_var_find_axis_info (hb_face_t face, UInt32 axis_tag, OpenTypeVarAxisInfo* axis_info);

	// extern unsigned int hb_ot_var_get_axis_count(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_get_axis_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_var_get_axis_count (hb_face_t face);

	// extern unsigned int hb_ot_var_get_axis_infos(hb_face_t* face, unsigned int start_offset, unsigned int* axes_count, hb_ot_var_axis_info_t* axes_array)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_get_axis_infos")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_var_get_axis_infos (hb_face_t face, UInt32 start_offset, UInt32* axes_count, OpenTypeVarAxisInfo* axes_array);

	// extern unsigned int hb_ot_var_get_named_instance_count(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_get_named_instance_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_var_get_named_instance_count (hb_face_t face);

	// extern hb_bool_t hb_ot_var_has_data(hb_face_t* face)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_has_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_ot_var_has_data (hb_face_t face);

	// extern unsigned int hb_ot_var_named_instance_get_design_coords(hb_face_t* face, unsigned int instance_index, unsigned int* coords_length, float* coords)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_named_instance_get_design_coords")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_ot_var_named_instance_get_design_coords (hb_face_t face, UInt32 instance_index, UInt32* coords_length, Single* coords);

	// extern hb_ot_name_id_t hb_ot_var_named_instance_get_postscript_name_id(hb_face_t* face, unsigned int instance_index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_named_instance_get_postscript_name_id")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial OpenTypeNameId hb_ot_var_named_instance_get_postscript_name_id (hb_face_t face, UInt32 instance_index);

	// extern hb_ot_name_id_t hb_ot_var_named_instance_get_subfamily_name_id(hb_face_t* face, unsigned int instance_index)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_named_instance_get_subfamily_name_id")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial OpenTypeNameId hb_ot_var_named_instance_get_subfamily_name_id (hb_face_t face, UInt32 instance_index);

	// extern void hb_ot_var_normalize_coords(hb_face_t* face, unsigned int coords_length, const float* design_coords, int* normalized_coords)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_normalize_coords")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_ot_var_normalize_coords (hb_face_t face, UInt32 coords_length, Single* design_coords, Int32* normalized_coords);

	// extern void hb_ot_var_normalize_variations(hb_face_t* face, const hb_variation_t* variations, unsigned int variations_length, int* coords, unsigned int coords_length)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_normalize_variations")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_ot_var_normalize_variations (hb_face_t face, Variation* variations, UInt32 variations_length, Int32* coords, UInt32 coords_length);

	#endregion

}
