using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_nvrefcnt_t = System.IntPtr;
using sk_refcnt_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_general_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override GfxColorTypeNative sk_colortype_get_default_8888 () =>
		Native.sk_colortype_get_default_8888 ();

	internal override Int32 sk_nvrefcnt_get_ref_count (sk_nvrefcnt_t refcnt) =>
		Native.sk_nvrefcnt_get_ref_count (refcnt);

	internal override void sk_nvrefcnt_safe_ref (sk_nvrefcnt_t refcnt) =>
		Native.sk_nvrefcnt_safe_ref (refcnt);

	internal override void sk_nvrefcnt_safe_unref (sk_nvrefcnt_t refcnt) =>
		Native.sk_nvrefcnt_safe_unref (refcnt);

	internal override bool sk_nvrefcnt_unique (sk_nvrefcnt_t refcnt) =>
		Native.sk_nvrefcnt_unique (refcnt);

	internal override Int32 sk_refcnt_get_ref_count (sk_refcnt_t refcnt) =>
		Native.sk_refcnt_get_ref_count (refcnt);

	internal override void sk_refcnt_safe_ref (sk_refcnt_t refcnt) =>
		Native.sk_refcnt_safe_ref (refcnt);

	internal override void sk_refcnt_safe_unref (sk_refcnt_t refcnt) =>
		Native.sk_refcnt_safe_unref (refcnt);

	internal override bool sk_refcnt_unique (sk_refcnt_t refcnt) =>
		Native.sk_refcnt_unique (refcnt);

	internal override Int32 sk_version_get_increment () =>
		Native.sk_version_get_increment ();

	internal override Int32 sk_version_get_milestone () =>
		Native.sk_version_get_milestone ();

	internal override void* sk_version_get_string () =>
		Native.sk_version_get_string ();

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colortype_get_default_8888")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxColorTypeNative sk_colortype_get_default_8888 ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nvrefcnt_get_ref_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_nvrefcnt_get_ref_count (sk_nvrefcnt_t refcnt);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nvrefcnt_safe_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_nvrefcnt_safe_ref (sk_nvrefcnt_t refcnt);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nvrefcnt_safe_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_nvrefcnt_safe_unref (sk_nvrefcnt_t refcnt);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nvrefcnt_unique")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_nvrefcnt_unique (sk_nvrefcnt_t refcnt);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_refcnt_get_ref_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_refcnt_get_ref_count (sk_refcnt_t refcnt);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_refcnt_safe_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_refcnt_safe_ref (sk_refcnt_t refcnt);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_refcnt_safe_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_refcnt_safe_unref (sk_refcnt_t refcnt);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_refcnt_unique")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_refcnt_unique (sk_refcnt_t refcnt);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_version_get_increment")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_version_get_increment ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_version_get_milestone")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_version_get_milestone ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_version_get_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void* sk_version_get_string ();
	}
}
