using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_nvrefcnt_t = System.IntPtr;
using sk_refcnt_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_general.h

	// sk_colortype_t sk_colortype_get_default_8888()
	internal static GfxColorTypeNative sk_colortype_get_default_8888 () =>
		Backend.sk_colortype_get_default_8888 ();

	// int sk_nvrefcnt_get_ref_count(const sk_nvrefcnt_t* refcnt)
	internal static Int32 sk_nvrefcnt_get_ref_count (sk_nvrefcnt_t refcnt) =>
		Backend.sk_nvrefcnt_get_ref_count (refcnt);

	// void sk_nvrefcnt_safe_ref(sk_nvrefcnt_t* refcnt)
	internal static void sk_nvrefcnt_safe_ref (sk_nvrefcnt_t refcnt) =>
		Backend.sk_nvrefcnt_safe_ref (refcnt);

	// void sk_nvrefcnt_safe_unref(sk_nvrefcnt_t* refcnt)
	internal static void sk_nvrefcnt_safe_unref (sk_nvrefcnt_t refcnt) =>
		Backend.sk_nvrefcnt_safe_unref (refcnt);

	// bool sk_nvrefcnt_unique(const sk_nvrefcnt_t* refcnt)
	internal static bool sk_nvrefcnt_unique (sk_nvrefcnt_t refcnt) =>
		Backend.sk_nvrefcnt_unique (refcnt);

	// int sk_refcnt_get_ref_count(const sk_refcnt_t* refcnt)
	internal static Int32 sk_refcnt_get_ref_count (sk_refcnt_t refcnt) =>
		Backend.sk_refcnt_get_ref_count (refcnt);

	// void sk_refcnt_safe_ref(sk_refcnt_t* refcnt)
	internal static void sk_refcnt_safe_ref (sk_refcnt_t refcnt) =>
		Backend.sk_refcnt_safe_ref (refcnt);

	// void sk_refcnt_safe_unref(sk_refcnt_t* refcnt)
	internal static void sk_refcnt_safe_unref (sk_refcnt_t refcnt) =>
		Backend.sk_refcnt_safe_unref (refcnt);

	// bool sk_refcnt_unique(const sk_refcnt_t* refcnt)
	internal static bool sk_refcnt_unique (sk_refcnt_t refcnt) =>
		Backend.sk_refcnt_unique (refcnt);

	// int sk_version_get_increment()
	internal static Int32 sk_version_get_increment () =>
		Backend.sk_version_get_increment ();

	// int sk_version_get_milestone()
	internal static Int32 sk_version_get_milestone () =>
		Backend.sk_version_get_milestone ();

	// const char* sk_version_get_string()
	internal static void* sk_version_get_string () =>
		Backend.sk_version_get_string ();

	#endregion

}
