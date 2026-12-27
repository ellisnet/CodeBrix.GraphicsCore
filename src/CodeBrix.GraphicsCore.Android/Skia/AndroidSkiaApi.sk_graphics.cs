using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override void sk_graphics_init () =>
		S.SKGraphics.Init ();

	internal override void sk_graphics_purge_font_cache () =>
		S.SKGraphics.PurgeFontCache ();

	internal override void sk_graphics_purge_resource_cache () =>
		S.SKGraphics.PurgeResourceCache ();

	internal override void sk_graphics_purge_all_caches () =>
		S.SKGraphics.PurgeAllCaches ();

	internal override IntPtr sk_graphics_get_font_cache_used () =>
		(IntPtr)S.SKGraphics.GetFontCacheUsed ();

	internal override IntPtr sk_graphics_get_font_cache_limit () =>
		(IntPtr)S.SKGraphics.GetFontCacheLimit ();

	internal override IntPtr sk_graphics_set_font_cache_limit (IntPtr bytes) =>
		(IntPtr)S.SKGraphics.SetFontCacheLimit (bytes);

	internal override int sk_graphics_get_font_cache_count_used () =>
		S.SKGraphics.GetFontCacheCountUsed ();

	internal override int sk_graphics_get_font_cache_count_limit () =>
		S.SKGraphics.GetFontCacheCountLimit ();

	internal override int sk_graphics_set_font_cache_count_limit (int count) =>
		S.SKGraphics.SetFontCacheCountLimit (count);

	internal override IntPtr sk_graphics_get_resource_cache_total_bytes_used () =>
		(IntPtr)S.SKGraphics.GetResourceCacheTotalBytesUsed ();

	internal override IntPtr sk_graphics_get_resource_cache_total_byte_limit () =>
		(IntPtr)S.SKGraphics.GetResourceCacheTotalByteLimit ();

	internal override IntPtr sk_graphics_set_resource_cache_total_byte_limit (IntPtr newLimit) =>
		(IntPtr)S.SKGraphics.SetResourceCacheTotalByteLimit (newLimit);

	internal override IntPtr sk_graphics_get_resource_cache_single_allocation_byte_limit () =>
		(IntPtr)S.SKGraphics.GetResourceCacheSingleAllocationByteLimit ();

	internal override IntPtr sk_graphics_set_resource_cache_single_allocation_byte_limit (IntPtr newLimit) =>
		(IntPtr)S.SKGraphics.SetResourceCacheSingleAllocationByteLimit (newLimit);

	internal override void sk_graphics_dump_memory_statistics (IntPtr dump) =>
		S.SKGraphics.DumpMemoryStatistics (HandleTable.Get<S.SKTraceMemoryDump> (dump));
}
