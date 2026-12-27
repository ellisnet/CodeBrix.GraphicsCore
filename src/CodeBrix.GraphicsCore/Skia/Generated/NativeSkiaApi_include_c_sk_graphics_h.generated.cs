using System;
using sk_tracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphics_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_graphics_dump_memory_statistics (sk_tracememorydump_t dump) =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_dump_memory_statistics));

	internal virtual Int32 sk_graphics_get_font_cache_count_limit () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_get_font_cache_count_limit));

	internal virtual Int32 sk_graphics_get_font_cache_count_used () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_get_font_cache_count_used));

	internal virtual IntPtr sk_graphics_get_font_cache_limit () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_get_font_cache_limit));

	internal virtual IntPtr sk_graphics_get_font_cache_used () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_get_font_cache_used));

	internal virtual IntPtr sk_graphics_get_resource_cache_single_allocation_byte_limit () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_get_resource_cache_single_allocation_byte_limit));

	internal virtual IntPtr sk_graphics_get_resource_cache_total_byte_limit () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_get_resource_cache_total_byte_limit));

	internal virtual IntPtr sk_graphics_get_resource_cache_total_bytes_used () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_get_resource_cache_total_bytes_used));

	internal virtual void sk_graphics_init () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_init));

	internal virtual void sk_graphics_purge_all_caches () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_purge_all_caches));

	internal virtual void sk_graphics_purge_font_cache () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_purge_font_cache));

	internal virtual void sk_graphics_purge_resource_cache () =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_purge_resource_cache));

	internal virtual Int32 sk_graphics_set_font_cache_count_limit (Int32 count) =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_set_font_cache_count_limit));

	internal virtual IntPtr sk_graphics_set_font_cache_limit (IntPtr bytes) =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_set_font_cache_limit));

	internal virtual IntPtr sk_graphics_set_resource_cache_single_allocation_byte_limit (IntPtr newLimit) =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_set_resource_cache_single_allocation_byte_limit));

	internal virtual IntPtr sk_graphics_set_resource_cache_total_byte_limit (IntPtr newLimit) =>
		throw NativeBackend.NotSupported (nameof (sk_graphics_set_resource_cache_total_byte_limit));
}
