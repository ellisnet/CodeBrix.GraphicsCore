using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-map.h

	// extern hb_bool_t hb_map_allocation_successful(const hb_map_t* map)
	internal static bool hb_map_allocation_successful (hb_map_t map) =>
		Backend.hb_map_allocation_successful (NativeHandle.Live (map, "Map"));

	// extern void hb_map_clear(hb_map_t* map)
	internal static void hb_map_clear (hb_map_t map) =>
		Backend.hb_map_clear (NativeHandle.Live (map, "Map"));

	// extern hb_map_t* hb_map_copy(const hb_map_t* map)
	internal static hb_map_t hb_map_copy (hb_map_t map) =>
		Backend.hb_map_copy (NativeHandle.Live (map, "Map"));

	// extern hb_map_t* hb_map_create()
	internal static hb_map_t hb_map_create () =>
		Backend.hb_map_create ();

	// extern void hb_map_del(hb_map_t* map, hb_codepoint_t key)
	internal static void hb_map_del (hb_map_t map, UInt32 key) =>
		Backend.hb_map_del (NativeHandle.Live (map, "Map"), key);

	// extern void hb_map_destroy(hb_map_t* map)
	internal static void hb_map_destroy (hb_map_t map) =>
		Backend.hb_map_destroy (map);

	// extern hb_codepoint_t hb_map_get(const hb_map_t* map, hb_codepoint_t key)
	internal static UInt32 hb_map_get (hb_map_t map, UInt32 key) =>
		Backend.hb_map_get (NativeHandle.Live (map, "Map"), key);

	// extern hb_map_t* hb_map_get_empty()
	internal static hb_map_t hb_map_get_empty () =>
		Backend.hb_map_get_empty ();

	// extern unsigned int hb_map_get_population(const hb_map_t* map)
	internal static UInt32 hb_map_get_population (hb_map_t map) =>
		Backend.hb_map_get_population (NativeHandle.Live (map, "Map"));

	// extern hb_bool_t hb_map_has(const hb_map_t* map, hb_codepoint_t key)
	internal static bool hb_map_has (hb_map_t map, UInt32 key) =>
		Backend.hb_map_has (NativeHandle.Live (map, "Map"), key);

	// extern unsigned int hb_map_hash(const hb_map_t* map)
	internal static UInt32 hb_map_hash (hb_map_t map) =>
		Backend.hb_map_hash (NativeHandle.Live (map, "Map"));

	// extern hb_bool_t hb_map_is_empty(const hb_map_t* map)
	internal static bool hb_map_is_empty (hb_map_t map) =>
		Backend.hb_map_is_empty (NativeHandle.Live (map, "Map"));

	// extern hb_bool_t hb_map_is_equal(const hb_map_t* map, const hb_map_t* other)
	internal static bool hb_map_is_equal (hb_map_t map, hb_map_t other) =>
		Backend.hb_map_is_equal (NativeHandle.Live (map, "Map"), NativeHandle.Live (other, "Map"));

	// extern void hb_map_keys(const hb_map_t* map, hb_set_t* keys)
	internal static void hb_map_keys (hb_map_t map, hb_set_t keys) =>
		Backend.hb_map_keys (NativeHandle.Live (map, "Map"), NativeHandle.Live (keys, "Set"));

	// extern hb_bool_t hb_map_next(const hb_map_t* map, int* idx, hb_codepoint_t* key, hb_codepoint_t* value)
	internal static bool hb_map_next (hb_map_t map, Int32* idx, UInt32* key, UInt32* value) =>
		Backend.hb_map_next (NativeHandle.Live (map, "Map"), idx, key, value);

	// extern hb_map_t* hb_map_reference(hb_map_t* map)
	internal static hb_map_t hb_map_reference (hb_map_t map) =>
		Backend.hb_map_reference (map);

	// extern void hb_map_set(hb_map_t* map, hb_codepoint_t key, hb_codepoint_t value)
	internal static void hb_map_set (hb_map_t map, UInt32 key, UInt32 value) =>
		Backend.hb_map_set (NativeHandle.Live (map, "Map"), key, value);

	// extern void hb_map_update(hb_map_t* map, const hb_map_t* other)
	internal static void hb_map_update (hb_map_t map, hb_map_t other) =>
		Backend.hb_map_update (NativeHandle.Live (map, "Map"), NativeHandle.Live (other, "Map"));

	// extern void hb_map_values(const hb_map_t* map, hb_set_t* values)
	internal static void hb_map_values (hb_map_t map, hb_set_t values) =>
		Backend.hb_map_values (NativeHandle.Live (map, "Map"), NativeHandle.Live (values, "Set"));

	#endregion

}
