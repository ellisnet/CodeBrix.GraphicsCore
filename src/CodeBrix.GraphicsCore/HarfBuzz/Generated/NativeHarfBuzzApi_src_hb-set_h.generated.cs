using System;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-set_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual void hb_set_add (hb_set_t set, UInt32 codepoint) =>
		throw NativeBackend.NotSupported (nameof (hb_set_add));

	internal virtual void hb_set_add_range (hb_set_t set, UInt32 first, UInt32 last) =>
		throw NativeBackend.NotSupported (nameof (hb_set_add_range));

	internal virtual void hb_set_add_sorted_array (hb_set_t set, UInt32* sorted_codepoints, UInt32 num_codepoints) =>
		throw NativeBackend.NotSupported (nameof (hb_set_add_sorted_array));

	internal virtual bool hb_set_allocation_successful (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_allocation_successful));

	internal virtual void hb_set_clear (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_clear));

	internal virtual hb_set_t hb_set_copy (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_copy));

	internal virtual hb_set_t hb_set_create () =>
		throw NativeBackend.NotSupported (nameof (hb_set_create));

	internal virtual void hb_set_del (hb_set_t set, UInt32 codepoint) =>
		throw NativeBackend.NotSupported (nameof (hb_set_del));

	internal virtual void hb_set_del_range (hb_set_t set, UInt32 first, UInt32 last) =>
		throw NativeBackend.NotSupported (nameof (hb_set_del_range));

	internal virtual void hb_set_destroy (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_destroy));

	internal virtual hb_set_t hb_set_get_empty () =>
		throw NativeBackend.NotSupported (nameof (hb_set_get_empty));

	internal virtual UInt32 hb_set_get_max (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_get_max));

	internal virtual UInt32 hb_set_get_min (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_get_min));

	internal virtual UInt32 hb_set_get_population (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_get_population));

	internal virtual bool hb_set_has (hb_set_t set, UInt32 codepoint) =>
		throw NativeBackend.NotSupported (nameof (hb_set_has));

	internal virtual UInt32 hb_set_hash (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_hash));

	internal virtual void hb_set_intersect (hb_set_t set, hb_set_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_set_intersect));

	internal virtual bool hb_set_intersects (hb_set_t set, hb_set_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_set_intersects));

	internal virtual void hb_set_invert (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_invert));

	internal virtual bool hb_set_is_empty (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_is_empty));

	internal virtual bool hb_set_is_equal (hb_set_t set, hb_set_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_set_is_equal));

	internal virtual bool hb_set_is_inverted (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_is_inverted));

	internal virtual bool hb_set_is_subset (hb_set_t set, hb_set_t larger_set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_is_subset));

	internal virtual bool hb_set_next (hb_set_t set, UInt32* codepoint) =>
		throw NativeBackend.NotSupported (nameof (hb_set_next));

	internal virtual UInt32 hb_set_next_many (hb_set_t set, UInt32 codepoint, UInt32* @out, UInt32 size) =>
		throw NativeBackend.NotSupported (nameof (hb_set_next_many));

	internal virtual bool hb_set_next_range (hb_set_t set, UInt32* first, UInt32* last) =>
		throw NativeBackend.NotSupported (nameof (hb_set_next_range));

	internal virtual bool hb_set_previous (hb_set_t set, UInt32* codepoint) =>
		throw NativeBackend.NotSupported (nameof (hb_set_previous));

	internal virtual bool hb_set_previous_range (hb_set_t set, UInt32* first, UInt32* last) =>
		throw NativeBackend.NotSupported (nameof (hb_set_previous_range));

	internal virtual hb_set_t hb_set_reference (hb_set_t set) =>
		throw NativeBackend.NotSupported (nameof (hb_set_reference));

	internal virtual void hb_set_set (hb_set_t set, hb_set_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_set_set));

	internal virtual void hb_set_subtract (hb_set_t set, hb_set_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_set_subtract));

	internal virtual void hb_set_symmetric_difference (hb_set_t set, hb_set_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_set_symmetric_difference));

	internal virtual void hb_set_union (hb_set_t set, hb_set_t other) =>
		throw NativeBackend.NotSupported (nameof (hb_set_union));
}
