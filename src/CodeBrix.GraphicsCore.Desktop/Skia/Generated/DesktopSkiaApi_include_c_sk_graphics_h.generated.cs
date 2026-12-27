using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_tracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphics_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_graphics_dump_memory_statistics (sk_tracememorydump_t dump) =>
		Native.sk_graphics_dump_memory_statistics (dump);

	internal override Int32 sk_graphics_get_font_cache_count_limit () =>
		Native.sk_graphics_get_font_cache_count_limit ();

	internal override Int32 sk_graphics_get_font_cache_count_used () =>
		Native.sk_graphics_get_font_cache_count_used ();

	internal override IntPtr sk_graphics_get_font_cache_limit () =>
		Native.sk_graphics_get_font_cache_limit ();

	internal override IntPtr sk_graphics_get_font_cache_used () =>
		Native.sk_graphics_get_font_cache_used ();

	internal override IntPtr sk_graphics_get_resource_cache_single_allocation_byte_limit () =>
		Native.sk_graphics_get_resource_cache_single_allocation_byte_limit ();

	internal override IntPtr sk_graphics_get_resource_cache_total_byte_limit () =>
		Native.sk_graphics_get_resource_cache_total_byte_limit ();

	internal override IntPtr sk_graphics_get_resource_cache_total_bytes_used () =>
		Native.sk_graphics_get_resource_cache_total_bytes_used ();

	internal override void sk_graphics_init () =>
		Native.sk_graphics_init ();

	internal override void sk_graphics_purge_all_caches () =>
		Native.sk_graphics_purge_all_caches ();

	internal override void sk_graphics_purge_font_cache () =>
		Native.sk_graphics_purge_font_cache ();

	internal override void sk_graphics_purge_resource_cache () =>
		Native.sk_graphics_purge_resource_cache ();

	internal override Int32 sk_graphics_set_font_cache_count_limit (Int32 count) =>
		Native.sk_graphics_set_font_cache_count_limit (count);

	internal override IntPtr sk_graphics_set_font_cache_limit (IntPtr bytes) =>
		Native.sk_graphics_set_font_cache_limit (bytes);

	internal override IntPtr sk_graphics_set_resource_cache_single_allocation_byte_limit (IntPtr newLimit) =>
		Native.sk_graphics_set_resource_cache_single_allocation_byte_limit (newLimit);

	internal override IntPtr sk_graphics_set_resource_cache_total_byte_limit (IntPtr newLimit) =>
		Native.sk_graphics_set_resource_cache_total_byte_limit (newLimit);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_dump_memory_statistics")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphics_dump_memory_statistics (sk_tracememorydump_t dump);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_font_cache_count_limit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_graphics_get_font_cache_count_limit ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_font_cache_count_used")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_graphics_get_font_cache_count_used ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_font_cache_limit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_graphics_get_font_cache_limit ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_font_cache_used")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_graphics_get_font_cache_used ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_resource_cache_single_allocation_byte_limit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_graphics_get_resource_cache_single_allocation_byte_limit ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_resource_cache_total_byte_limit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_graphics_get_resource_cache_total_byte_limit ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_resource_cache_total_bytes_used")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_graphics_get_resource_cache_total_bytes_used ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_init")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphics_init ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_purge_all_caches")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphics_purge_all_caches ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_purge_font_cache")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphics_purge_font_cache ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_purge_resource_cache")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphics_purge_resource_cache ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_set_font_cache_count_limit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_graphics_set_font_cache_count_limit (Int32 count);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_set_font_cache_limit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_graphics_set_font_cache_limit (/* size_t */ IntPtr bytes);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_set_resource_cache_single_allocation_byte_limit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_graphics_set_resource_cache_single_allocation_byte_limit (/* size_t */ IntPtr newLimit);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_set_resource_cache_total_byte_limit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_graphics_set_resource_cache_total_byte_limit (/* size_t */ IntPtr newLimit);
	}
}
