using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_string.h

	// void sk_string_destructor(const sk_string_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_destructor")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_string_destructor (sk_string_t param0);

	// const char* sk_string_get_c_str(const sk_string_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_get_c_str")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void* sk_string_get_c_str (sk_string_t param0);

	// size_t sk_string_get_size(const sk_string_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_get_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_string_get_size (sk_string_t param0);

	// sk_string_t* sk_string_new_empty()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_new_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_string_t sk_string_new_empty ();

	// sk_string_t* sk_string_new_with_copy(const char* src, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_string_new_with_copy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_string_t sk_string_new_with_copy (/* char */ void* src, /* size_t */ IntPtr length);

	#endregion

}
