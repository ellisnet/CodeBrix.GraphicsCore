using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_tracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_graphics.h

	// void sk_graphics_dump_memory_statistics(sk_tracememorydump_t* dump)
	internal static void sk_graphics_dump_memory_statistics (sk_tracememorydump_t dump) =>
		Backend.sk_graphics_dump_memory_statistics (NativeHandle.Live (dump, "GfxTraceMemoryDump"));

	// int sk_graphics_get_font_cache_count_limit()
	internal static Int32 sk_graphics_get_font_cache_count_limit () =>
		Backend.sk_graphics_get_font_cache_count_limit ();

	// int sk_graphics_get_font_cache_count_used()
	internal static Int32 sk_graphics_get_font_cache_count_used () =>
		Backend.sk_graphics_get_font_cache_count_used ();

	// size_t sk_graphics_get_font_cache_limit()
	internal static IntPtr sk_graphics_get_font_cache_limit () =>
		Backend.sk_graphics_get_font_cache_limit ();

	// size_t sk_graphics_get_font_cache_used()
	internal static IntPtr sk_graphics_get_font_cache_used () =>
		Backend.sk_graphics_get_font_cache_used ();

	// size_t sk_graphics_get_resource_cache_single_allocation_byte_limit()
	internal static IntPtr sk_graphics_get_resource_cache_single_allocation_byte_limit () =>
		Backend.sk_graphics_get_resource_cache_single_allocation_byte_limit ();

	// size_t sk_graphics_get_resource_cache_total_byte_limit()
	internal static IntPtr sk_graphics_get_resource_cache_total_byte_limit () =>
		Backend.sk_graphics_get_resource_cache_total_byte_limit ();

	// size_t sk_graphics_get_resource_cache_total_bytes_used()
	internal static IntPtr sk_graphics_get_resource_cache_total_bytes_used () =>
		Backend.sk_graphics_get_resource_cache_total_bytes_used ();

	// void sk_graphics_init()
	internal static void sk_graphics_init () =>
		Backend.sk_graphics_init ();

	// void sk_graphics_purge_all_caches()
	internal static void sk_graphics_purge_all_caches () =>
		Backend.sk_graphics_purge_all_caches ();

	// void sk_graphics_purge_font_cache()
	internal static void sk_graphics_purge_font_cache () =>
		Backend.sk_graphics_purge_font_cache ();

	// void sk_graphics_purge_resource_cache()
	internal static void sk_graphics_purge_resource_cache () =>
		Backend.sk_graphics_purge_resource_cache ();

	// int sk_graphics_set_font_cache_count_limit(int count)
	internal static Int32 sk_graphics_set_font_cache_count_limit (Int32 count) =>
		Backend.sk_graphics_set_font_cache_count_limit (count);

	// size_t sk_graphics_set_font_cache_limit(size_t bytes)
	internal static IntPtr sk_graphics_set_font_cache_limit (IntPtr bytes) =>
		Backend.sk_graphics_set_font_cache_limit (bytes);

	// size_t sk_graphics_set_resource_cache_single_allocation_byte_limit(size_t newLimit)
	internal static IntPtr sk_graphics_set_resource_cache_single_allocation_byte_limit (IntPtr newLimit) =>
		Backend.sk_graphics_set_resource_cache_single_allocation_byte_limit (newLimit);

	// size_t sk_graphics_set_resource_cache_total_byte_limit(size_t newLimit)
	internal static IntPtr sk_graphics_set_resource_cache_total_byte_limit (IntPtr newLimit) =>
		Backend.sk_graphics_set_resource_cache_total_byte_limit (newLimit);

	#endregion

}
