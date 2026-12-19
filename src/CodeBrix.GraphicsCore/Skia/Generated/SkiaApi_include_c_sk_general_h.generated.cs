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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_colortype_get_default_8888")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKColorTypeNative sk_colortype_get_default_8888 ();

	// int sk_nvrefcnt_get_ref_count(const sk_nvrefcnt_t* refcnt)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nvrefcnt_get_ref_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_nvrefcnt_get_ref_count (sk_nvrefcnt_t refcnt);

	// void sk_nvrefcnt_safe_ref(sk_nvrefcnt_t* refcnt)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nvrefcnt_safe_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_nvrefcnt_safe_ref (sk_nvrefcnt_t refcnt);

	// void sk_nvrefcnt_safe_unref(sk_nvrefcnt_t* refcnt)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nvrefcnt_safe_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_nvrefcnt_safe_unref (sk_nvrefcnt_t refcnt);

	// bool sk_nvrefcnt_unique(const sk_nvrefcnt_t* refcnt)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_nvrefcnt_unique")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_nvrefcnt_unique (sk_nvrefcnt_t refcnt);

	// int sk_refcnt_get_ref_count(const sk_refcnt_t* refcnt)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_refcnt_get_ref_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_refcnt_get_ref_count (sk_refcnt_t refcnt);

	// void sk_refcnt_safe_ref(sk_refcnt_t* refcnt)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_refcnt_safe_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_refcnt_safe_ref (sk_refcnt_t refcnt);

	// void sk_refcnt_safe_unref(sk_refcnt_t* refcnt)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_refcnt_safe_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_refcnt_safe_unref (sk_refcnt_t refcnt);

	// bool sk_refcnt_unique(const sk_refcnt_t* refcnt)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_refcnt_unique")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_refcnt_unique (sk_refcnt_t refcnt);

	// int sk_version_get_increment()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_version_get_increment")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_version_get_increment ();

	// int sk_version_get_milestone()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_version_get_milestone")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_version_get_milestone ();

	// const char* sk_version_get_string()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_version_get_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void* sk_version_get_string ();

	#endregion

}
