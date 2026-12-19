using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_data_t = System.IntPtr;
using sk_stream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_data.h

	// const uint8_t* sk_data_get_bytes(const sk_data_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_get_bytes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Byte* sk_data_get_bytes (sk_data_t param0);

	// const void* sk_data_get_data(const sk_data_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_get_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* sk_data_get_data (sk_data_t param0);

	// size_t sk_data_get_size(const sk_data_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_get_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_data_get_size (sk_data_t param0);

	// sk_data_t* sk_data_new_empty()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_data_new_empty ();

	// sk_data_t* sk_data_new_from_file(const char* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_from_file")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_data_new_from_file (/* char */ void* path);

	// sk_data_t* sk_data_new_from_stream(sk_stream_t* stream, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_from_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_data_new_from_stream (sk_stream_t stream, /* size_t */ IntPtr length);

	// sk_data_t* sk_data_new_subset(const sk_data_t* src, size_t offset, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_subset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_data_new_subset (sk_data_t src, /* size_t */ IntPtr offset, /* size_t */ IntPtr length);

	// sk_data_t* sk_data_new_uninitialized(size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_uninitialized")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_data_new_uninitialized (/* size_t */ IntPtr size);

	// sk_data_t* sk_data_new_with_copy(const void* src, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_with_copy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_data_new_with_copy (void* src, /* size_t */ IntPtr length);

	// sk_data_t* sk_data_new_with_proc(const void* ptr, size_t length, sk_data_release_proc proc, void* ctx)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_with_proc")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_data_new_with_proc (void* ptr, /* size_t */ IntPtr length, void* proc, void* ctx);

	// void sk_data_ref(const sk_data_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_data_ref (sk_data_t param0);

	// void sk_data_unref(const sk_data_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_data_unref (sk_data_t param0);

	#endregion

}
