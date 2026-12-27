using System;
using sk_colorspace_icc_profile_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_colorspace_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_color4f_from_color (UInt32 color, GfxColorF* color4f) =>
		throw NativeBackend.NotSupported (nameof (sk_color4f_from_color));

	internal virtual UInt32 sk_color4f_to_color (GfxColorF* color4f) =>
		throw NativeBackend.NotSupported (nameof (sk_color4f_to_color));

	internal virtual bool sk_colorspace_equals (sk_colorspace_t src, sk_colorspace_t dst) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_equals));

	internal virtual bool sk_colorspace_gamma_close_to_srgb (sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_gamma_close_to_srgb));

	internal virtual bool sk_colorspace_gamma_is_linear (sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_gamma_is_linear));

	internal virtual void sk_colorspace_icc_profile_delete (sk_colorspace_icc_profile_t profile) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_icc_profile_delete));

	internal virtual Byte* sk_colorspace_icc_profile_get_buffer (sk_colorspace_icc_profile_t profile, UInt32* size) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_icc_profile_get_buffer));

	internal virtual bool sk_colorspace_icc_profile_get_to_xyzd50 (sk_colorspace_icc_profile_t profile, GfxColorSpaceXyz* toXYZD50) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_icc_profile_get_to_xyzd50));

	internal virtual sk_colorspace_icc_profile_t sk_colorspace_icc_profile_new () =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_icc_profile_new));

	internal virtual bool sk_colorspace_icc_profile_parse (void* buffer, IntPtr length, sk_colorspace_icc_profile_t profile) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_icc_profile_parse));

	internal virtual bool sk_colorspace_is_numerical_transfer_fn (sk_colorspace_t colorspace, GfxColorSpaceTransferFn* transferFn) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_is_numerical_transfer_fn));

	internal virtual bool sk_colorspace_is_srgb (sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_is_srgb));

	internal virtual sk_colorspace_t sk_colorspace_make_linear_gamma (sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_make_linear_gamma));

	internal virtual sk_colorspace_t sk_colorspace_make_srgb_gamma (sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_make_srgb_gamma));

	internal virtual sk_colorspace_t sk_colorspace_new_cicp (GfxColorspacePrimariesCicp colorPrimaries, GfxColorspaceTransferFnCicp transferCharacteristics) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_new_cicp));

	internal virtual sk_colorspace_t sk_colorspace_new_icc (sk_colorspace_icc_profile_t profile) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_new_icc));

	internal virtual sk_colorspace_t sk_colorspace_new_rgb (GfxColorSpaceTransferFn* transferFn, GfxColorSpaceXyz* toXYZD50) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_new_rgb));

	internal virtual sk_colorspace_t sk_colorspace_new_srgb () =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_new_srgb));

	internal virtual sk_colorspace_t sk_colorspace_new_srgb_linear () =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_new_srgb_linear));

	internal virtual bool sk_colorspace_primaries_to_xyzd50 (GfxColorSpacePrimaries* primaries, GfxColorSpaceXyz* toXYZD50) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_primaries_to_xyzd50));

	internal virtual void sk_colorspace_ref (sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_ref));

	internal virtual void sk_colorspace_to_profile (sk_colorspace_t colorspace, sk_colorspace_icc_profile_t profile) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_to_profile));

	internal virtual bool sk_colorspace_to_xyzd50 (sk_colorspace_t colorspace, GfxColorSpaceXyz* toXYZD50) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_to_xyzd50));

	internal virtual Single sk_colorspace_transfer_fn_eval (GfxColorSpaceTransferFn* transferFn, Single x) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_transfer_fn_eval));

	internal virtual bool sk_colorspace_transfer_fn_invert (GfxColorSpaceTransferFn* src, GfxColorSpaceTransferFn* dst) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_transfer_fn_invert));

	internal virtual void sk_colorspace_transfer_fn_named_2dot2 (GfxColorSpaceTransferFn* transferFn) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_transfer_fn_named_2dot2));

	internal virtual void sk_colorspace_transfer_fn_named_hlg (GfxColorSpaceTransferFn* transferFn) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_transfer_fn_named_hlg));

	internal virtual void sk_colorspace_transfer_fn_named_linear (GfxColorSpaceTransferFn* transferFn) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_transfer_fn_named_linear));

	internal virtual void sk_colorspace_transfer_fn_named_pq (GfxColorSpaceTransferFn* transferFn) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_transfer_fn_named_pq));

	internal virtual void sk_colorspace_transfer_fn_named_rec2020 (GfxColorSpaceTransferFn* transferFn) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_transfer_fn_named_rec2020));

	internal virtual void sk_colorspace_transfer_fn_named_srgb (GfxColorSpaceTransferFn* transferFn) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_transfer_fn_named_srgb));

	internal virtual void sk_colorspace_unref (sk_colorspace_t colorspace) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_unref));

	internal virtual void sk_colorspace_xyz_concat (GfxColorSpaceXyz* a, GfxColorSpaceXyz* b, GfxColorSpaceXyz* result) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_xyz_concat));

	internal virtual bool sk_colorspace_xyz_invert (GfxColorSpaceXyz* src, GfxColorSpaceXyz* dst) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_xyz_invert));

	internal virtual void sk_colorspace_xyz_named_adobe_rgb (GfxColorSpaceXyz* xyz) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_xyz_named_adobe_rgb));

	internal virtual void sk_colorspace_xyz_named_display_p3 (GfxColorSpaceXyz* xyz) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_xyz_named_display_p3));

	internal virtual void sk_colorspace_xyz_named_rec2020 (GfxColorSpaceXyz* xyz) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_xyz_named_rec2020));

	internal virtual void sk_colorspace_xyz_named_srgb (GfxColorSpaceXyz* xyz) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_xyz_named_srgb));

	internal virtual void sk_colorspace_xyz_named_xyz (GfxColorSpaceXyz* xyz) =>
		throw NativeBackend.NotSupported (nameof (sk_colorspace_xyz_named_xyz));
}
