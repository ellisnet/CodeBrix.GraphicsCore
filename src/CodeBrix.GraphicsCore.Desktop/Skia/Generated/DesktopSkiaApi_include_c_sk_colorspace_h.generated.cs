using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_colorspace_icc_profile_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_colorspace_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_color4f_from_color (UInt32 color, GfxColorF* color4f) =>
		Native.sk_color4f_from_color (color, color4f);

	internal override UInt32 sk_color4f_to_color (GfxColorF* color4f) =>
		Native.sk_color4f_to_color (color4f);

	internal override bool sk_colorspace_equals (sk_colorspace_t src, sk_colorspace_t dst) =>
		Native.sk_colorspace_equals (src, dst);

	internal override bool sk_colorspace_gamma_close_to_srgb (sk_colorspace_t colorspace) =>
		Native.sk_colorspace_gamma_close_to_srgb (colorspace);

	internal override bool sk_colorspace_gamma_is_linear (sk_colorspace_t colorspace) =>
		Native.sk_colorspace_gamma_is_linear (colorspace);

	internal override void sk_colorspace_icc_profile_delete (sk_colorspace_icc_profile_t profile) =>
		Native.sk_colorspace_icc_profile_delete (profile);

	internal override Byte* sk_colorspace_icc_profile_get_buffer (sk_colorspace_icc_profile_t profile, UInt32* size) =>
		Native.sk_colorspace_icc_profile_get_buffer (profile, size);

	internal override bool sk_colorspace_icc_profile_get_to_xyzd50 (sk_colorspace_icc_profile_t profile, GfxColorSpaceXyz* toXYZD50) =>
		Native.sk_colorspace_icc_profile_get_to_xyzd50 (profile, toXYZD50);

	internal override sk_colorspace_icc_profile_t sk_colorspace_icc_profile_new () =>
		Native.sk_colorspace_icc_profile_new ();

	internal override bool sk_colorspace_icc_profile_parse (void* buffer, IntPtr length, sk_colorspace_icc_profile_t profile) =>
		Native.sk_colorspace_icc_profile_parse (buffer, length, profile);

	internal override bool sk_colorspace_is_numerical_transfer_fn (sk_colorspace_t colorspace, GfxColorSpaceTransferFn* transferFn) =>
		Native.sk_colorspace_is_numerical_transfer_fn (colorspace, transferFn);

	internal override bool sk_colorspace_is_srgb (sk_colorspace_t colorspace) =>
		Native.sk_colorspace_is_srgb (colorspace);

	internal override sk_colorspace_t sk_colorspace_make_linear_gamma (sk_colorspace_t colorspace) =>
		Native.sk_colorspace_make_linear_gamma (colorspace);

	internal override sk_colorspace_t sk_colorspace_make_srgb_gamma (sk_colorspace_t colorspace) =>
		Native.sk_colorspace_make_srgb_gamma (colorspace);

	internal override sk_colorspace_t sk_colorspace_new_cicp (GfxColorspacePrimariesCicp colorPrimaries, GfxColorspaceTransferFnCicp transferCharacteristics) =>
		Native.sk_colorspace_new_cicp (colorPrimaries, transferCharacteristics);

	internal override sk_colorspace_t sk_colorspace_new_icc (sk_colorspace_icc_profile_t profile) =>
		Native.sk_colorspace_new_icc (profile);

	internal override sk_colorspace_t sk_colorspace_new_rgb (GfxColorSpaceTransferFn* transferFn, GfxColorSpaceXyz* toXYZD50) =>
		Native.sk_colorspace_new_rgb (transferFn, toXYZD50);

	internal override sk_colorspace_t sk_colorspace_new_srgb () =>
		Native.sk_colorspace_new_srgb ();

	internal override sk_colorspace_t sk_colorspace_new_srgb_linear () =>
		Native.sk_colorspace_new_srgb_linear ();

	internal override bool sk_colorspace_primaries_to_xyzd50 (GfxColorSpacePrimaries* primaries, GfxColorSpaceXyz* toXYZD50) =>
		Native.sk_colorspace_primaries_to_xyzd50 (primaries, toXYZD50);

	internal override void sk_colorspace_ref (sk_colorspace_t colorspace) =>
		Native.sk_colorspace_ref (colorspace);

	internal override void sk_colorspace_to_profile (sk_colorspace_t colorspace, sk_colorspace_icc_profile_t profile) =>
		Native.sk_colorspace_to_profile (colorspace, profile);

	internal override bool sk_colorspace_to_xyzd50 (sk_colorspace_t colorspace, GfxColorSpaceXyz* toXYZD50) =>
		Native.sk_colorspace_to_xyzd50 (colorspace, toXYZD50);

	internal override Single sk_colorspace_transfer_fn_eval (GfxColorSpaceTransferFn* transferFn, Single x) =>
		Native.sk_colorspace_transfer_fn_eval (transferFn, x);

	internal override bool sk_colorspace_transfer_fn_invert (GfxColorSpaceTransferFn* src, GfxColorSpaceTransferFn* dst) =>
		Native.sk_colorspace_transfer_fn_invert (src, dst);

	internal override void sk_colorspace_transfer_fn_named_2dot2 (GfxColorSpaceTransferFn* transferFn) =>
		Native.sk_colorspace_transfer_fn_named_2dot2 (transferFn);

	internal override void sk_colorspace_transfer_fn_named_hlg (GfxColorSpaceTransferFn* transferFn) =>
		Native.sk_colorspace_transfer_fn_named_hlg (transferFn);

	internal override void sk_colorspace_transfer_fn_named_linear (GfxColorSpaceTransferFn* transferFn) =>
		Native.sk_colorspace_transfer_fn_named_linear (transferFn);

	internal override void sk_colorspace_transfer_fn_named_pq (GfxColorSpaceTransferFn* transferFn) =>
		Native.sk_colorspace_transfer_fn_named_pq (transferFn);

	internal override void sk_colorspace_transfer_fn_named_rec2020 (GfxColorSpaceTransferFn* transferFn) =>
		Native.sk_colorspace_transfer_fn_named_rec2020 (transferFn);

	internal override void sk_colorspace_transfer_fn_named_srgb (GfxColorSpaceTransferFn* transferFn) =>
		Native.sk_colorspace_transfer_fn_named_srgb (transferFn);

	internal override void sk_colorspace_unref (sk_colorspace_t colorspace) =>
		Native.sk_colorspace_unref (colorspace);

	internal override void sk_colorspace_xyz_concat (GfxColorSpaceXyz* a, GfxColorSpaceXyz* b, GfxColorSpaceXyz* result) =>
		Native.sk_colorspace_xyz_concat (a, b, result);

	internal override bool sk_colorspace_xyz_invert (GfxColorSpaceXyz* src, GfxColorSpaceXyz* dst) =>
		Native.sk_colorspace_xyz_invert (src, dst);

	internal override void sk_colorspace_xyz_named_adobe_rgb (GfxColorSpaceXyz* xyz) =>
		Native.sk_colorspace_xyz_named_adobe_rgb (xyz);

	internal override void sk_colorspace_xyz_named_display_p3 (GfxColorSpaceXyz* xyz) =>
		Native.sk_colorspace_xyz_named_display_p3 (xyz);

	internal override void sk_colorspace_xyz_named_rec2020 (GfxColorSpaceXyz* xyz) =>
		Native.sk_colorspace_xyz_named_rec2020 (xyz);

	internal override void sk_colorspace_xyz_named_srgb (GfxColorSpaceXyz* xyz) =>
		Native.sk_colorspace_xyz_named_srgb (xyz);

	internal override void sk_colorspace_xyz_named_xyz (GfxColorSpaceXyz* xyz) =>
		Native.sk_colorspace_xyz_named_xyz (xyz);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color4f_from_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_color4f_from_color (UInt32 color, GfxColorF* color4f);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_color4f_to_color")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 sk_color4f_to_color (GfxColorF* color4f);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_equals")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_equals (sk_colorspace_t src, sk_colorspace_t dst);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_gamma_close_to_srgb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_gamma_close_to_srgb (sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_gamma_is_linear")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_gamma_is_linear (sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_icc_profile_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_icc_profile_delete (sk_colorspace_icc_profile_t profile);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_icc_profile_get_buffer")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Byte* sk_colorspace_icc_profile_get_buffer (sk_colorspace_icc_profile_t profile, UInt32* size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_icc_profile_get_to_xyzd50")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_icc_profile_get_to_xyzd50 (sk_colorspace_icc_profile_t profile, GfxColorSpaceXyz* toXYZD50);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_icc_profile_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_icc_profile_t sk_colorspace_icc_profile_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_icc_profile_parse")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_icc_profile_parse (void* buffer, /* size_t */ IntPtr length, sk_colorspace_icc_profile_t profile);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_is_numerical_transfer_fn")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_is_numerical_transfer_fn (sk_colorspace_t colorspace, GfxColorSpaceTransferFn* transferFn);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_is_srgb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_is_srgb (sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_make_linear_gamma")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_colorspace_make_linear_gamma (sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_make_srgb_gamma")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_colorspace_make_srgb_gamma (sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_new_cicp")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_colorspace_new_cicp (GfxColorspacePrimariesCicp colorPrimaries, GfxColorspaceTransferFnCicp transferCharacteristics);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_new_icc")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_colorspace_new_icc (sk_colorspace_icc_profile_t profile);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_new_rgb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_colorspace_new_rgb (GfxColorSpaceTransferFn* transferFn, GfxColorSpaceXyz* toXYZD50);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_new_srgb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_colorspace_new_srgb ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_new_srgb_linear")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_colorspace_t sk_colorspace_new_srgb_linear ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_primaries_to_xyzd50")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_primaries_to_xyzd50 (GfxColorSpacePrimaries* primaries, GfxColorSpaceXyz* toXYZD50);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_ref (sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_to_profile")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_to_profile (sk_colorspace_t colorspace, sk_colorspace_icc_profile_t profile);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_to_xyzd50")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_to_xyzd50 (sk_colorspace_t colorspace, GfxColorSpaceXyz* toXYZD50);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_transfer_fn_eval")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single sk_colorspace_transfer_fn_eval (GfxColorSpaceTransferFn* transferFn, Single x);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_transfer_fn_invert")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_transfer_fn_invert (GfxColorSpaceTransferFn* src, GfxColorSpaceTransferFn* dst);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_transfer_fn_named_2dot2")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_transfer_fn_named_2dot2 (GfxColorSpaceTransferFn* transferFn);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_transfer_fn_named_hlg")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_transfer_fn_named_hlg (GfxColorSpaceTransferFn* transferFn);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_transfer_fn_named_linear")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_transfer_fn_named_linear (GfxColorSpaceTransferFn* transferFn);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_transfer_fn_named_pq")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_transfer_fn_named_pq (GfxColorSpaceTransferFn* transferFn);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_transfer_fn_named_rec2020")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_transfer_fn_named_rec2020 (GfxColorSpaceTransferFn* transferFn);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_transfer_fn_named_srgb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_transfer_fn_named_srgb (GfxColorSpaceTransferFn* transferFn);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_unref (sk_colorspace_t colorspace);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_xyz_concat")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_xyz_concat (GfxColorSpaceXyz* a, GfxColorSpaceXyz* b, GfxColorSpaceXyz* result);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_xyz_invert")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_colorspace_xyz_invert (GfxColorSpaceXyz* src, GfxColorSpaceXyz* dst);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_xyz_named_adobe_rgb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_xyz_named_adobe_rgb (GfxColorSpaceXyz* xyz);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_xyz_named_display_p3")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_xyz_named_display_p3 (GfxColorSpaceXyz* xyz);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_xyz_named_rec2020")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_xyz_named_rec2020 (GfxColorSpaceXyz* xyz);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_xyz_named_srgb")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_xyz_named_srgb (GfxColorSpaceXyz* xyz);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colorspace_xyz_named_xyz")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_colorspace_xyz_named_xyz (GfxColorSpaceXyz* xyz);
	}
}
