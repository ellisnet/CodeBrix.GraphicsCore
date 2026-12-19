using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-set.h

	// extern void hb_set_add(hb_set_t* set, hb_codepoint_t codepoint)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_add")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_add (hb_set_t set, UInt32 codepoint);

	// extern void hb_set_add_range(hb_set_t* set, hb_codepoint_t first, hb_codepoint_t last)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_add_range")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_add_range (hb_set_t set, UInt32 first, UInt32 last);

	// extern void hb_set_add_sorted_array(hb_set_t* set, const hb_codepoint_t* sorted_codepoints, unsigned int num_codepoints)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_add_sorted_array")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_add_sorted_array (hb_set_t set, UInt32* sorted_codepoints, UInt32 num_codepoints);

	// extern hb_bool_t hb_set_allocation_successful(const hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_allocation_successful")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_allocation_successful (hb_set_t set);

	// extern void hb_set_clear(hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_clear")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_clear (hb_set_t set);

	// extern hb_set_t* hb_set_copy(const hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_copy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_set_t hb_set_copy (hb_set_t set);

	// extern hb_set_t* hb_set_create()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_set_t hb_set_create ();

	// extern void hb_set_del(hb_set_t* set, hb_codepoint_t codepoint)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_del")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_del (hb_set_t set, UInt32 codepoint);

	// extern void hb_set_del_range(hb_set_t* set, hb_codepoint_t first, hb_codepoint_t last)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_del_range")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_del_range (hb_set_t set, UInt32 first, UInt32 last);

	// extern void hb_set_destroy(hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_destroy (hb_set_t set);

	// extern hb_set_t* hb_set_get_empty()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_get_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_set_t hb_set_get_empty ();

	// extern hb_codepoint_t hb_set_get_max(const hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_get_max")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_set_get_max (hb_set_t set);

	// extern hb_codepoint_t hb_set_get_min(const hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_get_min")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_set_get_min (hb_set_t set);

	// extern unsigned int hb_set_get_population(const hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_get_population")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_set_get_population (hb_set_t set);

	// extern hb_bool_t hb_set_has(const hb_set_t* set, hb_codepoint_t codepoint)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_has")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_has (hb_set_t set, UInt32 codepoint);

	// extern unsigned int hb_set_hash(const hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_hash")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_set_hash (hb_set_t set);

	// extern void hb_set_intersect(hb_set_t* set, const hb_set_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_intersect")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_intersect (hb_set_t set, hb_set_t other);

	// extern hb_bool_t hb_set_intersects(const hb_set_t* set, const hb_set_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_intersects")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_intersects (hb_set_t set, hb_set_t other);

	// extern void hb_set_invert(hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_invert")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_invert (hb_set_t set);

	// extern hb_bool_t hb_set_is_empty(const hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_is_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_is_empty (hb_set_t set);

	// extern hb_bool_t hb_set_is_equal(const hb_set_t* set, const hb_set_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_is_equal")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_is_equal (hb_set_t set, hb_set_t other);

	// extern hb_bool_t hb_set_is_inverted(const hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_is_inverted")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_is_inverted (hb_set_t set);

	// extern hb_bool_t hb_set_is_subset(const hb_set_t* set, const hb_set_t* larger_set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_is_subset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_is_subset (hb_set_t set, hb_set_t larger_set);

	// extern hb_bool_t hb_set_next(const hb_set_t* set, hb_codepoint_t* codepoint)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_next")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_next (hb_set_t set, UInt32* codepoint);

	// extern unsigned int hb_set_next_many(const hb_set_t* set, hb_codepoint_t codepoint, hb_codepoint_t* out, unsigned int size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_next_many")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_set_next_many (hb_set_t set, UInt32 codepoint, UInt32* @out, UInt32 size);

	// extern hb_bool_t hb_set_next_range(const hb_set_t* set, hb_codepoint_t* first, hb_codepoint_t* last)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_next_range")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_next_range (hb_set_t set, UInt32* first, UInt32* last);

	// extern hb_bool_t hb_set_previous(const hb_set_t* set, hb_codepoint_t* codepoint)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_previous")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_previous (hb_set_t set, UInt32* codepoint);

	// extern hb_bool_t hb_set_previous_range(const hb_set_t* set, hb_codepoint_t* first, hb_codepoint_t* last)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_previous_range")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_set_previous_range (hb_set_t set, UInt32* first, UInt32* last);

	// extern hb_set_t* hb_set_reference(hb_set_t* set)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_reference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_set_t hb_set_reference (hb_set_t set);

	// extern void hb_set_set(hb_set_t* set, const hb_set_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_set")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_set (hb_set_t set, hb_set_t other);

	// extern void hb_set_subtract(hb_set_t* set, const hb_set_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_subtract")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_subtract (hb_set_t set, hb_set_t other);

	// extern void hb_set_symmetric_difference(hb_set_t* set, const hb_set_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_symmetric_difference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_symmetric_difference (hb_set_t set, hb_set_t other);

	// extern void hb_set_union(hb_set_t* set, const hb_set_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_union")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_set_union (hb_set_t set, hb_set_t other);

	#endregion

}
