using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_string_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_string_destructor (sk_string_t param0) =>
		Native.sk_string_destructor (param0);

	internal override void* sk_string_get_c_str (sk_string_t param0) =>
		Native.sk_string_get_c_str (param0);

	internal override IntPtr sk_string_get_size (sk_string_t param0) =>
		Native.sk_string_get_size (param0);

	internal override sk_string_t sk_string_new_empty () =>
		Native.sk_string_new_empty ();

	internal override sk_string_t sk_string_new_with_copy (void* src, IntPtr length) =>
		Native.sk_string_new_with_copy (src, length);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_destructor")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_string_destructor (sk_string_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_get_c_str")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void* sk_string_get_c_str (sk_string_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_get_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_string_get_size (sk_string_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_new_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_string_t sk_string_new_empty ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_new_with_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_string_t sk_string_new_with_copy (/* char */ void* src, /* size_t */ IntPtr length);
	}
}
