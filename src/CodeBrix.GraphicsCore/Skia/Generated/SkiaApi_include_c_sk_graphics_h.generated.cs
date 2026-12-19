using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_tracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_graphics.h

	// void sk_graphics_dump_memory_statistics(sk_tracememorydump_t* dump)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_dump_memory_statistics")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphics_dump_memory_statistics (sk_tracememorydump_t dump);

	// int sk_graphics_get_font_cache_count_limit()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_font_cache_count_limit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_graphics_get_font_cache_count_limit ();

	// int sk_graphics_get_font_cache_count_used()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_font_cache_count_used")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_graphics_get_font_cache_count_used ();

	// size_t sk_graphics_get_font_cache_limit()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_font_cache_limit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_graphics_get_font_cache_limit ();

	// size_t sk_graphics_get_font_cache_used()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_font_cache_used")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_graphics_get_font_cache_used ();

	// size_t sk_graphics_get_resource_cache_single_allocation_byte_limit()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_resource_cache_single_allocation_byte_limit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_graphics_get_resource_cache_single_allocation_byte_limit ();

	// size_t sk_graphics_get_resource_cache_total_byte_limit()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_resource_cache_total_byte_limit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_graphics_get_resource_cache_total_byte_limit ();

	// size_t sk_graphics_get_resource_cache_total_bytes_used()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_get_resource_cache_total_bytes_used")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_graphics_get_resource_cache_total_bytes_used ();

	// void sk_graphics_init()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_init")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphics_init ();

	// void sk_graphics_purge_all_caches()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_purge_all_caches")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphics_purge_all_caches ();

	// void sk_graphics_purge_font_cache()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_purge_font_cache")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphics_purge_font_cache ();

	// void sk_graphics_purge_resource_cache()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_purge_resource_cache")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphics_purge_resource_cache ();

	// int sk_graphics_set_font_cache_count_limit(int count)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_set_font_cache_count_limit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_graphics_set_font_cache_count_limit (Int32 count);

	// size_t sk_graphics_set_font_cache_limit(size_t bytes)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_set_font_cache_limit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_graphics_set_font_cache_limit (/* size_t */ IntPtr bytes);

	// size_t sk_graphics_set_resource_cache_single_allocation_byte_limit(size_t newLimit)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_set_resource_cache_single_allocation_byte_limit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_graphics_set_resource_cache_single_allocation_byte_limit (/* size_t */ IntPtr newLimit);

	// size_t sk_graphics_set_resource_cache_total_byte_limit(size_t newLimit)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphics_set_resource_cache_total_byte_limit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_graphics_set_resource_cache_total_byte_limit (/* size_t */ IntPtr newLimit);

	#endregion

}
