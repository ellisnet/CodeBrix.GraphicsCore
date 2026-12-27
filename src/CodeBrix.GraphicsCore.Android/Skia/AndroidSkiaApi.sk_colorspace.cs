using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override uint sk_color4f_to_color (GfxColorF* color4f) =>
		(uint)(S.SKColor)(*(S.SKColorF*)color4f);

	internal override bool sk_colorspace_equals (IntPtr src, IntPtr dst) =>
		S.SKColorSpace.Equal (ColorSpace (src), ColorSpace (dst));

	internal override bool sk_colorspace_gamma_close_to_srgb (IntPtr colorspace) =>
		ColorSpace (colorspace).GammaIsCloseToSrgb;

	internal override bool sk_colorspace_gamma_is_linear (IntPtr colorspace) =>
		ColorSpace (colorspace).GammaIsLinear;

	internal override bool sk_colorspace_is_srgb (IntPtr colorspace) =>
		ColorSpace (colorspace).IsSrgb;

	internal override bool sk_colorspace_is_numerical_transfer_fn (IntPtr colorspace, GfxColorSpaceTransferFn* transferFn) =>
		ColorSpace (colorspace).GetNumericalTransferFunction (out *(S.SKColorSpaceTransferFn*)transferFn);

	internal override bool sk_colorspace_to_xyzd50 (IntPtr colorspace, GfxColorSpaceXyz* toXYZD50) =>
		ColorSpace (colorspace).ToColorSpaceXyz (out *(S.SKColorSpaceXyz*)toXYZD50);

	internal override IntPtr sk_colorspace_make_linear_gamma (IntPtr colorspace) =>
		HandleTable.Own (ColorSpace (colorspace), static of => of.ToLinearGamma ());

	internal override IntPtr sk_colorspace_make_srgb_gamma (IntPtr colorspace) =>
		HandleTable.Own (ColorSpace (colorspace), static of => of.ToSrgbGamma ());

	internal override IntPtr sk_colorspace_new_rgb (GfxColorSpaceTransferFn* transferFn, GfxColorSpaceXyz* toXYZD50) =>
		HandleTable.Own ((*(S.SKColorSpaceTransferFn*)transferFn, *(S.SKColorSpaceXyz*)toXYZD50), static of => S.SKColorSpace.CreateRgb (of.Item1, of.Item2));

	internal override IntPtr sk_colorspace_new_cicp (GfxColorspacePrimariesCicp colorPrimaries, GfxColorspaceTransferFnCicp transferCharacteristics) =>
		HandleTable.Own ((colorPrimaries, transferCharacteristics), static of =>
			S.SKColorSpace.CreateCicp ((S.SKColorspacePrimariesCicp)of.colorPrimaries, (S.SKColorspaceTransferFnCicp)of.transferCharacteristics));

	internal override IntPtr sk_colorspace_new_icc (IntPtr profile) =>
		HandleTable.Own (ColorSpaceIccProfile (profile), static of => S.SKColorSpace.CreateIcc (of));

	internal override IntPtr sk_colorspace_icc_profile_new () =>
		HandleTable.Own (new S.SKColorSpaceIccProfile ());

	internal override void sk_colorspace_icc_profile_delete (IntPtr profile) =>
		HandleTable.Release (profile);

	internal override void sk_colorspace_to_profile (IntPtr colorspace, IntPtr profile) =>
		HandleTable.Replace (profile, ColorSpace (colorspace).ToProfile ());

	internal override bool sk_colorspace_icc_profile_parse (void* buffer, IntPtr length, IntPtr profile)
	{
		// SkiaSharp's profile cannot be filled after it was made, so the handle gets a new one. It copies the data.
		S.SKColorSpaceIccProfile parsed = S.SKColorSpaceIccProfile.Create ((IntPtr)buffer, (long)length);
		if (parsed == null) return false;
		HandleTable.Replace (profile, parsed);
		return true;
	}

	internal override byte* sk_colorspace_icc_profile_get_buffer (IntPtr profile, uint* size)
	{
		S.SKColorSpaceIccProfile icc = ColorSpaceIccProfile (profile);
		if (size != null) *size = (uint)icc.Size;
		return (byte*)icc.Buffer;
	}

	internal override bool sk_colorspace_icc_profile_get_to_xyzd50 (IntPtr profile, GfxColorSpaceXyz* toXYZD50) =>
		ColorSpaceIccProfile (profile).ToColorSpaceXyz (out *(S.SKColorSpaceXyz*)toXYZD50);

	internal override bool sk_colorspace_primaries_to_xyzd50 (GfxColorSpacePrimaries* primaries, GfxColorSpaceXyz* toXYZD50) =>
		((S.SKColorSpacePrimaries*)primaries)->ToColorSpaceXyz (out *(S.SKColorSpaceXyz*)toXYZD50);

	internal override float sk_colorspace_transfer_fn_eval (GfxColorSpaceTransferFn* transferFn, float x) =>
		((S.SKColorSpaceTransferFn*)transferFn)->Transform (x);

	internal override void sk_colorspace_transfer_fn_named_2dot2 (GfxColorSpaceTransferFn* transferFn) =>
		*(S.SKColorSpaceTransferFn*)transferFn = S.SKColorSpaceTransferFn.TwoDotTwo;

	internal override void sk_colorspace_transfer_fn_named_hlg (GfxColorSpaceTransferFn* transferFn) =>
		*(S.SKColorSpaceTransferFn*)transferFn = S.SKColorSpaceTransferFn.Hlg;

	internal override void sk_colorspace_transfer_fn_named_linear (GfxColorSpaceTransferFn* transferFn) =>
		*(S.SKColorSpaceTransferFn*)transferFn = S.SKColorSpaceTransferFn.Linear;

	internal override void sk_colorspace_transfer_fn_named_pq (GfxColorSpaceTransferFn* transferFn) =>
		*(S.SKColorSpaceTransferFn*)transferFn = S.SKColorSpaceTransferFn.Pq;

	internal override void sk_colorspace_transfer_fn_named_rec2020 (GfxColorSpaceTransferFn* transferFn) =>
		*(S.SKColorSpaceTransferFn*)transferFn = S.SKColorSpaceTransferFn.Rec2020;

	internal override void sk_colorspace_transfer_fn_named_srgb (GfxColorSpaceTransferFn* transferFn) =>
		*(S.SKColorSpaceTransferFn*)transferFn = S.SKColorSpaceTransferFn.Srgb;

	internal override void sk_colorspace_xyz_named_adobe_rgb (GfxColorSpaceXyz* xyz) =>
		*(S.SKColorSpaceXyz*)xyz = S.SKColorSpaceXyz.AdobeRgb;

	internal override void sk_colorspace_xyz_named_display_p3 (GfxColorSpaceXyz* xyz) =>
		*(S.SKColorSpaceXyz*)xyz = S.SKColorSpaceXyz.DisplayP3;

	internal override void sk_colorspace_xyz_named_rec2020 (GfxColorSpaceXyz* xyz) =>
		*(S.SKColorSpaceXyz*)xyz = S.SKColorSpaceXyz.Rec2020;

	internal override void sk_colorspace_xyz_named_srgb (GfxColorSpaceXyz* xyz) =>
		*(S.SKColorSpaceXyz*)xyz = S.SKColorSpaceXyz.Srgb;

	internal override void sk_colorspace_xyz_named_xyz (GfxColorSpaceXyz* xyz) =>
		*(S.SKColorSpaceXyz*)xyz = S.SKColorSpaceXyz.Xyz;

	internal override void sk_colorspace_xyz_concat (GfxColorSpaceXyz* a, GfxColorSpaceXyz* b, GfxColorSpaceXyz* result) =>
		*(S.SKColorSpaceXyz*)result = S.SKColorSpaceXyz.Concat (*(S.SKColorSpaceXyz*)a, *(S.SKColorSpaceXyz*)b);

	// SkiaSharp returns no sign of failure from these two; the main library does not look at the result either.
	internal override bool sk_colorspace_transfer_fn_invert (GfxColorSpaceTransferFn* src, GfxColorSpaceTransferFn* dst)
	{
		*(S.SKColorSpaceTransferFn*)dst = ((S.SKColorSpaceTransferFn*)src)->Invert ();
		return true;
	}

	internal override bool sk_colorspace_xyz_invert (GfxColorSpaceXyz* src, GfxColorSpaceXyz* dst)
	{
		*(S.SKColorSpaceXyz*)dst = ((S.SKColorSpaceXyz*)src)->Invert ();
		return true;
	}

	private static S.SKColorSpaceIccProfile ColorSpaceIccProfile (IntPtr handle) => HandleTable.Get<S.SKColorSpaceIccProfile> (handle);

	internal override void sk_colorspace_ref (IntPtr colorspace) =>
		HandleTable.AddReference (colorspace);

	internal override void sk_colorspace_unref (IntPtr colorspace) =>
		HandleTable.Release (colorspace);

	internal override IntPtr sk_colorspace_new_srgb () =>
		HandleTable.OwnShared (static () => S.SKColorSpace.CreateSrgb ());

	internal override IntPtr sk_colorspace_new_srgb_linear () =>
		HandleTable.OwnShared (static () => S.SKColorSpace.CreateSrgbLinear ());

	internal override void sk_color4f_from_color (uint color, GfxColorF* color4f) =>
		*(S.SKColorF*)color4f = new S.SKColor (color);
}
