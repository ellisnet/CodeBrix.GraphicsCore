using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_face_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-var_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override bool hb_ot_var_find_axis_info (hb_face_t face, UInt32 axis_tag, OpenTypeVarAxisInfo* axis_info) =>
		Native.hb_ot_var_find_axis_info (face, axis_tag, axis_info);

	internal override UInt32 hb_ot_var_get_axis_count (hb_face_t face) =>
		Native.hb_ot_var_get_axis_count (face);

	internal override UInt32 hb_ot_var_get_axis_infos (hb_face_t face, UInt32 start_offset, UInt32* axes_count, OpenTypeVarAxisInfo* axes_array) =>
		Native.hb_ot_var_get_axis_infos (face, start_offset, axes_count, axes_array);

	internal override UInt32 hb_ot_var_get_named_instance_count (hb_face_t face) =>
		Native.hb_ot_var_get_named_instance_count (face);

	internal override bool hb_ot_var_has_data (hb_face_t face) =>
		Native.hb_ot_var_has_data (face);

	internal override UInt32 hb_ot_var_named_instance_get_design_coords (hb_face_t face, UInt32 instance_index, UInt32* coords_length, Single* coords) =>
		Native.hb_ot_var_named_instance_get_design_coords (face, instance_index, coords_length, coords);

	internal override OpenTypeNameId hb_ot_var_named_instance_get_postscript_name_id (hb_face_t face, UInt32 instance_index) =>
		Native.hb_ot_var_named_instance_get_postscript_name_id (face, instance_index);

	internal override OpenTypeNameId hb_ot_var_named_instance_get_subfamily_name_id (hb_face_t face, UInt32 instance_index) =>
		Native.hb_ot_var_named_instance_get_subfamily_name_id (face, instance_index);

	internal override void hb_ot_var_normalize_coords (hb_face_t face, UInt32 coords_length, Single* design_coords, Int32* normalized_coords) =>
		Native.hb_ot_var_normalize_coords (face, coords_length, design_coords, normalized_coords);

	internal override void hb_ot_var_normalize_variations (hb_face_t face, Variation* variations, UInt32 variations_length, Int32* coords, UInt32 coords_length) =>
		Native.hb_ot_var_normalize_variations (face, variations, variations_length, coords, coords_length);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_find_axis_info")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_var_find_axis_info (hb_face_t face, UInt32 axis_tag, OpenTypeVarAxisInfo* axis_info);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_get_axis_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_var_get_axis_count (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_get_axis_infos")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_var_get_axis_infos (hb_face_t face, UInt32 start_offset, UInt32* axes_count, OpenTypeVarAxisInfo* axes_array);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_get_named_instance_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_var_get_named_instance_count (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_has_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_var_has_data (hb_face_t face);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_named_instance_get_design_coords")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_ot_var_named_instance_get_design_coords (hb_face_t face, UInt32 instance_index, UInt32* coords_length, Single* coords);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_named_instance_get_postscript_name_id")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial OpenTypeNameId hb_ot_var_named_instance_get_postscript_name_id (hb_face_t face, UInt32 instance_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_named_instance_get_subfamily_name_id")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial OpenTypeNameId hb_ot_var_named_instance_get_subfamily_name_id (hb_face_t face, UInt32 instance_index);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_normalize_coords")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_var_normalize_coords (hb_face_t face, UInt32 coords_length, Single* design_coords, Int32* normalized_coords);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_var_normalize_variations")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_var_normalize_variations (hb_face_t face, Variation* variations, UInt32 variations_length, Int32* coords, UInt32 coords_length);
	}
}
