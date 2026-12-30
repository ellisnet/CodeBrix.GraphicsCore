using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-set.h

	// extern void hb_set_add(hb_set_t* set, hb_codepoint_t codepoint)
	internal static void hb_set_add (hb_set_t set, UInt32 codepoint) =>
		Backend.hb_set_add (NativeHandle.Live (set, "Set"), codepoint);

	// extern void hb_set_add_range(hb_set_t* set, hb_codepoint_t first, hb_codepoint_t last)
	internal static void hb_set_add_range (hb_set_t set, UInt32 first, UInt32 last) =>
		Backend.hb_set_add_range (NativeHandle.Live (set, "Set"), first, last);

	// extern void hb_set_add_sorted_array(hb_set_t* set, const hb_codepoint_t* sorted_codepoints, unsigned int num_codepoints)
	internal static void hb_set_add_sorted_array (hb_set_t set, UInt32* sorted_codepoints, UInt32 num_codepoints) =>
		Backend.hb_set_add_sorted_array (NativeHandle.Live (set, "Set"), sorted_codepoints, num_codepoints);

	// extern hb_bool_t hb_set_allocation_successful(const hb_set_t* set)
	internal static bool hb_set_allocation_successful (hb_set_t set) =>
		Backend.hb_set_allocation_successful (NativeHandle.Live (set, "Set"));

	// extern void hb_set_clear(hb_set_t* set)
	internal static void hb_set_clear (hb_set_t set) =>
		Backend.hb_set_clear (NativeHandle.Live (set, "Set"));

	// extern hb_set_t* hb_set_copy(const hb_set_t* set)
	internal static hb_set_t hb_set_copy (hb_set_t set) =>
		Backend.hb_set_copy (NativeHandle.Live (set, "Set"));

	// extern hb_set_t* hb_set_create()
	internal static hb_set_t hb_set_create () =>
		Backend.hb_set_create ();

	// extern void hb_set_del(hb_set_t* set, hb_codepoint_t codepoint)
	internal static void hb_set_del (hb_set_t set, UInt32 codepoint) =>
		Backend.hb_set_del (NativeHandle.Live (set, "Set"), codepoint);

	// extern void hb_set_del_range(hb_set_t* set, hb_codepoint_t first, hb_codepoint_t last)
	internal static void hb_set_del_range (hb_set_t set, UInt32 first, UInt32 last) =>
		Backend.hb_set_del_range (NativeHandle.Live (set, "Set"), first, last);

	// extern void hb_set_destroy(hb_set_t* set)
	internal static void hb_set_destroy (hb_set_t set) =>
		Backend.hb_set_destroy (set);

	// extern hb_set_t* hb_set_get_empty()
	internal static hb_set_t hb_set_get_empty () =>
		Backend.hb_set_get_empty ();

	// extern hb_codepoint_t hb_set_get_max(const hb_set_t* set)
	internal static UInt32 hb_set_get_max (hb_set_t set) =>
		Backend.hb_set_get_max (NativeHandle.Live (set, "Set"));

	// extern hb_codepoint_t hb_set_get_min(const hb_set_t* set)
	internal static UInt32 hb_set_get_min (hb_set_t set) =>
		Backend.hb_set_get_min (NativeHandle.Live (set, "Set"));

	// extern unsigned int hb_set_get_population(const hb_set_t* set)
	internal static UInt32 hb_set_get_population (hb_set_t set) =>
		Backend.hb_set_get_population (NativeHandle.Live (set, "Set"));

	// extern hb_bool_t hb_set_has(const hb_set_t* set, hb_codepoint_t codepoint)
	internal static bool hb_set_has (hb_set_t set, UInt32 codepoint) =>
		Backend.hb_set_has (NativeHandle.Live (set, "Set"), codepoint);

	// extern unsigned int hb_set_hash(const hb_set_t* set)
	internal static UInt32 hb_set_hash (hb_set_t set) =>
		Backend.hb_set_hash (NativeHandle.Live (set, "Set"));

	// extern void hb_set_intersect(hb_set_t* set, const hb_set_t* other)
	internal static void hb_set_intersect (hb_set_t set, hb_set_t other) =>
		Backend.hb_set_intersect (NativeHandle.Live (set, "Set"), NativeHandle.Live (other, "Set"));

	// extern hb_bool_t hb_set_intersects(const hb_set_t* set, const hb_set_t* other)
	internal static bool hb_set_intersects (hb_set_t set, hb_set_t other) =>
		Backend.hb_set_intersects (NativeHandle.Live (set, "Set"), NativeHandle.Live (other, "Set"));

	// extern void hb_set_invert(hb_set_t* set)
	internal static void hb_set_invert (hb_set_t set) =>
		Backend.hb_set_invert (NativeHandle.Live (set, "Set"));

	// extern hb_bool_t hb_set_is_empty(const hb_set_t* set)
	internal static bool hb_set_is_empty (hb_set_t set) =>
		Backend.hb_set_is_empty (NativeHandle.Live (set, "Set"));

	// extern hb_bool_t hb_set_is_equal(const hb_set_t* set, const hb_set_t* other)
	internal static bool hb_set_is_equal (hb_set_t set, hb_set_t other) =>
		Backend.hb_set_is_equal (NativeHandle.Live (set, "Set"), NativeHandle.Live (other, "Set"));

	// extern hb_bool_t hb_set_is_inverted(const hb_set_t* set)
	internal static bool hb_set_is_inverted (hb_set_t set) =>
		Backend.hb_set_is_inverted (NativeHandle.Live (set, "Set"));

	// extern hb_bool_t hb_set_is_subset(const hb_set_t* set, const hb_set_t* larger_set)
	internal static bool hb_set_is_subset (hb_set_t set, hb_set_t larger_set) =>
		Backend.hb_set_is_subset (NativeHandle.Live (set, "Set"), NativeHandle.Live (larger_set, "Set"));

	// extern hb_bool_t hb_set_next(const hb_set_t* set, hb_codepoint_t* codepoint)
	internal static bool hb_set_next (hb_set_t set, UInt32* codepoint) =>
		Backend.hb_set_next (NativeHandle.Live (set, "Set"), codepoint);

	// extern unsigned int hb_set_next_many(const hb_set_t* set, hb_codepoint_t codepoint, hb_codepoint_t* out, unsigned int size)
	internal static UInt32 hb_set_next_many (hb_set_t set, UInt32 codepoint, UInt32* @out, UInt32 size) =>
		Backend.hb_set_next_many (NativeHandle.Live (set, "Set"), codepoint, @out, size);

	// extern hb_bool_t hb_set_next_range(const hb_set_t* set, hb_codepoint_t* first, hb_codepoint_t* last)
	internal static bool hb_set_next_range (hb_set_t set, UInt32* first, UInt32* last) =>
		Backend.hb_set_next_range (NativeHandle.Live (set, "Set"), first, last);

	// extern hb_bool_t hb_set_previous(const hb_set_t* set, hb_codepoint_t* codepoint)
	internal static bool hb_set_previous (hb_set_t set, UInt32* codepoint) =>
		Backend.hb_set_previous (NativeHandle.Live (set, "Set"), codepoint);

	// extern hb_bool_t hb_set_previous_range(const hb_set_t* set, hb_codepoint_t* first, hb_codepoint_t* last)
	internal static bool hb_set_previous_range (hb_set_t set, UInt32* first, UInt32* last) =>
		Backend.hb_set_previous_range (NativeHandle.Live (set, "Set"), first, last);

	// extern hb_set_t* hb_set_reference(hb_set_t* set)
	internal static hb_set_t hb_set_reference (hb_set_t set) =>
		Backend.hb_set_reference (set);

	// extern void hb_set_set(hb_set_t* set, const hb_set_t* other)
	internal static void hb_set_set (hb_set_t set, hb_set_t other) =>
		Backend.hb_set_set (NativeHandle.Live (set, "Set"), NativeHandle.Live (other, "Set"));

	// extern void hb_set_subtract(hb_set_t* set, const hb_set_t* other)
	internal static void hb_set_subtract (hb_set_t set, hb_set_t other) =>
		Backend.hb_set_subtract (NativeHandle.Live (set, "Set"), NativeHandle.Live (other, "Set"));

	// extern void hb_set_symmetric_difference(hb_set_t* set, const hb_set_t* other)
	internal static void hb_set_symmetric_difference (hb_set_t set, hb_set_t other) =>
		Backend.hb_set_symmetric_difference (NativeHandle.Live (set, "Set"), NativeHandle.Live (other, "Set"));

	// extern void hb_set_union(hb_set_t* set, const hb_set_t* other)
	internal static void hb_set_union (hb_set_t set, hb_set_t other) =>
		Backend.hb_set_union (NativeHandle.Live (set, "Set"), NativeHandle.Live (other, "Set"));

	#endregion

}
