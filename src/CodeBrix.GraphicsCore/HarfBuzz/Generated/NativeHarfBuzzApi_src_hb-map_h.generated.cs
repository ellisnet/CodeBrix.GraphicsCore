using System;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-map_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual bool hb_map_allocation_successful (hb_map_t map) =>
		throw NativeBackend.NotSupported (nameof (hb_map_allocation_successful));

	internal virtual void hb_map_clear (hb_map_t map) =>
		throw NativeBackend.NotSupported (nameof (hb_map_clear));

	internal virtual hb_map_t hb_map_copy (hb_map_t map) =>
		throw NativeBackend.NotSupported (nameof (hb_map_copy));

	internal virtual hb_map_t hb_map_create () =>
		throw NativeBackend.NotSupported (nameof (hb_map_create));

	internal virtual void hb_map_del (hb_map_t map, UInt32 key) =>
		throw NativeBackend.NotSupported (nameof (hb_map_del));

	internal virtual void hb_map_destroy (hb_map_t map) =>
		throw NativeBackend.NotSupported (nameof (hb_map_destroy));

	internal virtual UInt32 hb_map_get (hb_map_t map, UInt32 key) =>
		throw NativeBackend.NotSupported (nameof (hb_map_get));

	internal virtual hb_map_t hb_map_get_empty () =>
		throw NativeBackend.NotSupported (nameof (hb_map_get_empty));

	internal virtual UInt32 hb_map_get_population (hb_map_t map) =>
		throw NativeBackend.NotSupported (nameof (hb_map_get_population));

	internal virtual bool hb_map_has (hb_map_t map, UInt32 key) =>
		throw NativeBackend.NotSupported (nameof (hb_map_has));

	internal virtual UInt32 hb_map_hash (hb_map_t map) =>
		throw NativeBackend.NotSupported (nameof (hb_map_hash));

	internal virtual bool hb_map_is_empty (hb_map_t map) =>
		throw NativeBackend.NotSupported (nameof (hb_map_is_empty));

	internal virtual bool hb_map_is_equal (hb_map_t map, hb_map_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_map_is_equal));

	internal virtual void hb_map_keys (hb_map_t map, hb_set_t keys) =>
		throw NativeBackend.NotSupported (nameof (hb_map_keys));

	internal virtual bool hb_map_next (hb_map_t map, Int32* idx, UInt32* key, UInt32* value) =>
		throw NativeBackend.NotSupported (nameof (hb_map_next));

	internal virtual hb_map_t hb_map_reference (hb_map_t map) =>
		throw NativeBackend.NotSupported (nameof (hb_map_reference));

	internal virtual void hb_map_set (hb_map_t map, UInt32 key, UInt32 value) =>
		throw NativeBackend.NotSupported (nameof (hb_map_set));

	internal virtual void hb_map_update (hb_map_t map, hb_map_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_map_update));

	internal virtual void hb_map_values (hb_map_t map, hb_set_t values) =>
		throw NativeBackend.NotSupported (nameof (hb_map_values));
}
