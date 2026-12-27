using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	private static readonly void* VersionString = (void*)Marshal.StringToCoTaskMemUTF8 (S.SkiaSharpVersion.Native.ToString (2));

	internal override GfxColorTypeNative sk_colortype_get_default_8888 () =>
		ColorType (S.SKImageInfo.PlatformColorType);

	// The counts are the references the main library holds. SkiaSharp does not say how many others the native object has.
	internal override int sk_nvrefcnt_get_ref_count (IntPtr refcnt) =>
		HandleTable.ReferenceCount (refcnt);

	internal override bool sk_nvrefcnt_unique (IntPtr refcnt) =>
		HandleTable.ReferenceCount (refcnt) == 1;

	internal override int sk_refcnt_get_ref_count (IntPtr refcnt) =>
		HandleTable.ReferenceCount (refcnt);

	internal override bool sk_refcnt_unique (IntPtr refcnt) =>
		HandleTable.ReferenceCount (refcnt) == 1;

	internal override void sk_refcnt_safe_ref (IntPtr refcnt) =>
		HandleTable.AddReference (refcnt);

	internal override void sk_refcnt_safe_unref (IntPtr refcnt) =>
		HandleTable.Release (refcnt);

	internal override int sk_version_get_milestone () =>
		S.SkiaSharpVersion.Native.Major;

	internal override int sk_version_get_increment () =>
		S.SkiaSharpVersion.Native.Minor;

	internal override void* sk_version_get_string () =>
		VersionString;

	internal override void sk_nvrefcnt_safe_ref (IntPtr refcnt) =>
		HandleTable.AddReference (refcnt);

	internal override void sk_nvrefcnt_safe_unref (IntPtr refcnt) =>
		HandleTable.Release (refcnt);
}
