using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_data_t = System.IntPtr;
using sk_stream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_data_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override Byte* sk_data_get_bytes (sk_data_t param0) =>
		Native.sk_data_get_bytes (param0);

	internal override void* sk_data_get_data (sk_data_t param0) =>
		Native.sk_data_get_data (param0);

	internal override IntPtr sk_data_get_size (sk_data_t param0) =>
		Native.sk_data_get_size (param0);

	internal override sk_data_t sk_data_new_empty () =>
		Native.sk_data_new_empty ();

	internal override sk_data_t sk_data_new_from_file (void* path) =>
		Native.sk_data_new_from_file (path);

	internal override sk_data_t sk_data_new_from_stream (sk_stream_t stream, IntPtr length) =>
		Native.sk_data_new_from_stream (stream, length);

	internal override sk_data_t sk_data_new_subset (sk_data_t src, IntPtr offset, IntPtr length) =>
		Native.sk_data_new_subset (src, offset, length);

	internal override sk_data_t sk_data_new_uninitialized (IntPtr size) =>
		Native.sk_data_new_uninitialized (size);

	internal override sk_data_t sk_data_new_with_copy (void* src, IntPtr length) =>
		Native.sk_data_new_with_copy (src, length);

	internal override sk_data_t sk_data_new_with_proc (void* ptr, IntPtr length, void* proc, void* ctx) =>
		Native.sk_data_new_with_proc (ptr, length, proc, ctx);

	internal override void sk_data_ref (sk_data_t param0) =>
		Native.sk_data_ref (param0);

	internal override void sk_data_unref (sk_data_t param0) =>
		Native.sk_data_unref (param0);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_get_bytes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Byte* sk_data_get_bytes (sk_data_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_get_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* sk_data_get_data (sk_data_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_get_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_data_get_size (sk_data_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_data_new_empty ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_from_file")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_data_new_from_file (/* char */ void* path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_from_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_data_new_from_stream (sk_stream_t stream, /* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_subset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_data_new_subset (sk_data_t src, /* size_t */ IntPtr offset, /* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_uninitialized")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_data_new_uninitialized (/* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_with_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_data_new_with_copy (void* src, /* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_new_with_proc")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_data_new_with_proc (void* ptr, /* size_t */ IntPtr length, void* proc, void* ctx);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_data_ref (sk_data_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_data_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_data_unref (sk_data_t param0);
	}
}
