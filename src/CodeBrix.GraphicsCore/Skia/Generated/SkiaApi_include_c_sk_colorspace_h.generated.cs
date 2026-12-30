using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_colorspace_icc_profile_t = System.IntPtr;
using sk_colorspace_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_colorspace.h

	// void sk_color4f_from_color(sk_color_t color, sk_color4f_t* color4f)
	internal static void sk_color4f_from_color (UInt32 color, GfxColorF* color4f) =>
		Backend.sk_color4f_from_color (color, color4f);

	// sk_color_t sk_color4f_to_color(const sk_color4f_t* color4f)
	internal static UInt32 sk_color4f_to_color (GfxColorF* color4f) =>
		Backend.sk_color4f_to_color (color4f);

	// bool sk_colorspace_equals(const sk_colorspace_t* src, const sk_colorspace_t* dst)
	internal static bool sk_colorspace_equals (sk_colorspace_t src, sk_colorspace_t dst) =>
		Backend.sk_colorspace_equals (src, dst);

	// bool sk_colorspace_gamma_close_to_srgb(const sk_colorspace_t* colorspace)
	internal static bool sk_colorspace_gamma_close_to_srgb (sk_colorspace_t colorspace) =>
		Backend.sk_colorspace_gamma_close_to_srgb (NativeHandle.Live (colorspace, "GfxColorSpace"));

	// bool sk_colorspace_gamma_is_linear(const sk_colorspace_t* colorspace)
	internal static bool sk_colorspace_gamma_is_linear (sk_colorspace_t colorspace) =>
		Backend.sk_colorspace_gamma_is_linear (NativeHandle.Live (colorspace, "GfxColorSpace"));

	// void sk_colorspace_icc_profile_delete(sk_colorspace_icc_profile_t* profile)
	internal static void sk_colorspace_icc_profile_delete (sk_colorspace_icc_profile_t profile) =>
		Backend.sk_colorspace_icc_profile_delete (profile);

	// const uint8_t* sk_colorspace_icc_profile_get_buffer(const sk_colorspace_icc_profile_t* profile, uint32_t* size)
	internal static Byte* sk_colorspace_icc_profile_get_buffer (sk_colorspace_icc_profile_t profile, UInt32* size) =>
		Backend.sk_colorspace_icc_profile_get_buffer (NativeHandle.Live (profile, "GfxColorSpaceIccProfile"), size);

	// bool sk_colorspace_icc_profile_get_to_xyzd50(const sk_colorspace_icc_profile_t* profile, sk_colorspace_xyz_t* toXYZD50)
	internal static bool sk_colorspace_icc_profile_get_to_xyzd50 (sk_colorspace_icc_profile_t profile, GfxColorSpaceXyz* toXYZD50) =>
		Backend.sk_colorspace_icc_profile_get_to_xyzd50 (NativeHandle.Live (profile, "GfxColorSpaceIccProfile"), toXYZD50);

	// sk_colorspace_icc_profile_t* sk_colorspace_icc_profile_new()
	internal static sk_colorspace_icc_profile_t sk_colorspace_icc_profile_new () =>
		Backend.sk_colorspace_icc_profile_new ();

	// bool sk_colorspace_icc_profile_parse(const void* buffer, size_t length, sk_colorspace_icc_profile_t* profile)
	internal static bool sk_colorspace_icc_profile_parse (void* buffer, IntPtr length, sk_colorspace_icc_profile_t profile) =>
		Backend.sk_colorspace_icc_profile_parse (buffer, length, NativeHandle.Live (profile, "GfxColorSpaceIccProfile"));

	// bool sk_colorspace_is_numerical_transfer_fn(const sk_colorspace_t* colorspace, sk_colorspace_transfer_fn_t* transferFn)
	internal static bool sk_colorspace_is_numerical_transfer_fn (sk_colorspace_t colorspace, GfxColorSpaceTransferFn* transferFn) =>
		Backend.sk_colorspace_is_numerical_transfer_fn (NativeHandle.Live (colorspace, "GfxColorSpace"), transferFn);

	// bool sk_colorspace_is_srgb(const sk_colorspace_t* colorspace)
	internal static bool sk_colorspace_is_srgb (sk_colorspace_t colorspace) =>
		Backend.sk_colorspace_is_srgb (colorspace);

	// sk_colorspace_t* sk_colorspace_make_linear_gamma(const sk_colorspace_t* colorspace)
	internal static sk_colorspace_t sk_colorspace_make_linear_gamma (sk_colorspace_t colorspace) =>
		Backend.sk_colorspace_make_linear_gamma (NativeHandle.Live (colorspace, "GfxColorSpace"));

	// sk_colorspace_t* sk_colorspace_make_srgb_gamma(const sk_colorspace_t* colorspace)
	internal static sk_colorspace_t sk_colorspace_make_srgb_gamma (sk_colorspace_t colorspace) =>
		Backend.sk_colorspace_make_srgb_gamma (NativeHandle.Live (colorspace, "GfxColorSpace"));

	// sk_colorspace_t* sk_colorspace_new_cicp(sk_colorspace_primaries_cicp_t colorPrimaries, sk_colorspace_transfer_fn_cicp_t transferCharacteristics)
	internal static sk_colorspace_t sk_colorspace_new_cicp (GfxColorspacePrimariesCicp colorPrimaries, GfxColorspaceTransferFnCicp transferCharacteristics) =>
		Backend.sk_colorspace_new_cicp (colorPrimaries, transferCharacteristics);

	// sk_colorspace_t* sk_colorspace_new_icc(const sk_colorspace_icc_profile_t* profile)
	internal static sk_colorspace_t sk_colorspace_new_icc (sk_colorspace_icc_profile_t profile) =>
		Backend.sk_colorspace_new_icc (NativeHandle.Live (profile, "GfxColorSpaceIccProfile"));

	// sk_colorspace_t* sk_colorspace_new_rgb(const sk_colorspace_transfer_fn_t* transferFn, const sk_colorspace_xyz_t* toXYZD50)
	internal static sk_colorspace_t sk_colorspace_new_rgb (GfxColorSpaceTransferFn* transferFn, GfxColorSpaceXyz* toXYZD50) =>
		Backend.sk_colorspace_new_rgb (transferFn, toXYZD50);

	// sk_colorspace_t* sk_colorspace_new_srgb()
	internal static sk_colorspace_t sk_colorspace_new_srgb () =>
		Backend.sk_colorspace_new_srgb ();

	// sk_colorspace_t* sk_colorspace_new_srgb_linear()
	internal static sk_colorspace_t sk_colorspace_new_srgb_linear () =>
		Backend.sk_colorspace_new_srgb_linear ();

	// bool sk_colorspace_primaries_to_xyzd50(const sk_colorspace_primaries_t* primaries, sk_colorspace_xyz_t* toXYZD50)
	internal static bool sk_colorspace_primaries_to_xyzd50 (GfxColorSpacePrimaries* primaries, GfxColorSpaceXyz* toXYZD50) =>
		Backend.sk_colorspace_primaries_to_xyzd50 (primaries, toXYZD50);

	// void sk_colorspace_ref(sk_colorspace_t* colorspace)
	internal static void sk_colorspace_ref (sk_colorspace_t colorspace) =>
		Backend.sk_colorspace_ref (colorspace);

	// void sk_colorspace_to_profile(const sk_colorspace_t* colorspace, sk_colorspace_icc_profile_t* profile)
	internal static void sk_colorspace_to_profile (sk_colorspace_t colorspace, sk_colorspace_icc_profile_t profile) =>
		Backend.sk_colorspace_to_profile (NativeHandle.Live (colorspace, "GfxColorSpace"), NativeHandle.Live (profile, "GfxColorSpaceIccProfile"));

	// bool sk_colorspace_to_xyzd50(const sk_colorspace_t* colorspace, sk_colorspace_xyz_t* toXYZD50)
	internal static bool sk_colorspace_to_xyzd50 (sk_colorspace_t colorspace, GfxColorSpaceXyz* toXYZD50) =>
		Backend.sk_colorspace_to_xyzd50 (NativeHandle.Live (colorspace, "GfxColorSpace"), toXYZD50);

	// float sk_colorspace_transfer_fn_eval(const sk_colorspace_transfer_fn_t* transferFn, float x)
	internal static Single sk_colorspace_transfer_fn_eval (GfxColorSpaceTransferFn* transferFn, Single x) =>
		Backend.sk_colorspace_transfer_fn_eval (transferFn, x);

	// bool sk_colorspace_transfer_fn_invert(const sk_colorspace_transfer_fn_t* src, sk_colorspace_transfer_fn_t* dst)
	internal static bool sk_colorspace_transfer_fn_invert (GfxColorSpaceTransferFn* src, GfxColorSpaceTransferFn* dst) =>
		Backend.sk_colorspace_transfer_fn_invert (src, dst);

	// void sk_colorspace_transfer_fn_named_2dot2(sk_colorspace_transfer_fn_t* transferFn)
	internal static void sk_colorspace_transfer_fn_named_2dot2 (GfxColorSpaceTransferFn* transferFn) =>
		Backend.sk_colorspace_transfer_fn_named_2dot2 (transferFn);

	// void sk_colorspace_transfer_fn_named_hlg(sk_colorspace_transfer_fn_t* transferFn)
	internal static void sk_colorspace_transfer_fn_named_hlg (GfxColorSpaceTransferFn* transferFn) =>
		Backend.sk_colorspace_transfer_fn_named_hlg (transferFn);

	// void sk_colorspace_transfer_fn_named_linear(sk_colorspace_transfer_fn_t* transferFn)
	internal static void sk_colorspace_transfer_fn_named_linear (GfxColorSpaceTransferFn* transferFn) =>
		Backend.sk_colorspace_transfer_fn_named_linear (transferFn);

	// void sk_colorspace_transfer_fn_named_pq(sk_colorspace_transfer_fn_t* transferFn)
	internal static void sk_colorspace_transfer_fn_named_pq (GfxColorSpaceTransferFn* transferFn) =>
		Backend.sk_colorspace_transfer_fn_named_pq (transferFn);

	// void sk_colorspace_transfer_fn_named_rec2020(sk_colorspace_transfer_fn_t* transferFn)
	internal static void sk_colorspace_transfer_fn_named_rec2020 (GfxColorSpaceTransferFn* transferFn) =>
		Backend.sk_colorspace_transfer_fn_named_rec2020 (transferFn);

	// void sk_colorspace_transfer_fn_named_srgb(sk_colorspace_transfer_fn_t* transferFn)
	internal static void sk_colorspace_transfer_fn_named_srgb (GfxColorSpaceTransferFn* transferFn) =>
		Backend.sk_colorspace_transfer_fn_named_srgb (transferFn);

	// void sk_colorspace_unref(sk_colorspace_t* colorspace)
	internal static void sk_colorspace_unref (sk_colorspace_t colorspace) =>
		Backend.sk_colorspace_unref (colorspace);

	// void sk_colorspace_xyz_concat(const sk_colorspace_xyz_t* a, const sk_colorspace_xyz_t* b, sk_colorspace_xyz_t* result)
	internal static void sk_colorspace_xyz_concat (GfxColorSpaceXyz* a, GfxColorSpaceXyz* b, GfxColorSpaceXyz* result) =>
		Backend.sk_colorspace_xyz_concat (a, b, result);

	// bool sk_colorspace_xyz_invert(const sk_colorspace_xyz_t* src, sk_colorspace_xyz_t* dst)
	internal static bool sk_colorspace_xyz_invert (GfxColorSpaceXyz* src, GfxColorSpaceXyz* dst) =>
		Backend.sk_colorspace_xyz_invert (src, dst);

	// void sk_colorspace_xyz_named_adobe_rgb(sk_colorspace_xyz_t* xyz)
	internal static void sk_colorspace_xyz_named_adobe_rgb (GfxColorSpaceXyz* xyz) =>
		Backend.sk_colorspace_xyz_named_adobe_rgb (xyz);

	// void sk_colorspace_xyz_named_display_p3(sk_colorspace_xyz_t* xyz)
	internal static void sk_colorspace_xyz_named_display_p3 (GfxColorSpaceXyz* xyz) =>
		Backend.sk_colorspace_xyz_named_display_p3 (xyz);

	// void sk_colorspace_xyz_named_rec2020(sk_colorspace_xyz_t* xyz)
	internal static void sk_colorspace_xyz_named_rec2020 (GfxColorSpaceXyz* xyz) =>
		Backend.sk_colorspace_xyz_named_rec2020 (xyz);

	// void sk_colorspace_xyz_named_srgb(sk_colorspace_xyz_t* xyz)
	internal static void sk_colorspace_xyz_named_srgb (GfxColorSpaceXyz* xyz) =>
		Backend.sk_colorspace_xyz_named_srgb (xyz);

	// void sk_colorspace_xyz_named_xyz(sk_colorspace_xyz_t* xyz)
	internal static void sk_colorspace_xyz_named_xyz (GfxColorSpaceXyz* xyz) =>
		Backend.sk_colorspace_xyz_named_xyz (xyz);

	#endregion

}
