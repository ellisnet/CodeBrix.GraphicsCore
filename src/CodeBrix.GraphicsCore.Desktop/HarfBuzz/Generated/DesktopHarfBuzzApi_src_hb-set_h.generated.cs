using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-set_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override void hb_set_add (hb_set_t set, UInt32 codepoint) =>
		Native.hb_set_add (set, codepoint);

	internal override void hb_set_add_range (hb_set_t set, UInt32 first, UInt32 last) =>
		Native.hb_set_add_range (set, first, last);

	internal override void hb_set_add_sorted_array (hb_set_t set, UInt32* sorted_codepoints, UInt32 num_codepoints) =>
		Native.hb_set_add_sorted_array (set, sorted_codepoints, num_codepoints);

	internal override bool hb_set_allocation_successful (hb_set_t set) =>
		Native.hb_set_allocation_successful (set);

	internal override void hb_set_clear (hb_set_t set) =>
		Native.hb_set_clear (set);

	internal override hb_set_t hb_set_copy (hb_set_t set) =>
		Native.hb_set_copy (set);

	internal override hb_set_t hb_set_create () =>
		Native.hb_set_create ();

	internal override void hb_set_del (hb_set_t set, UInt32 codepoint) =>
		Native.hb_set_del (set, codepoint);

	internal override void hb_set_del_range (hb_set_t set, UInt32 first, UInt32 last) =>
		Native.hb_set_del_range (set, first, last);

	internal override void hb_set_destroy (hb_set_t set) =>
		Native.hb_set_destroy (set);

	internal override hb_set_t hb_set_get_empty () =>
		Native.hb_set_get_empty ();

	internal override UInt32 hb_set_get_max (hb_set_t set) =>
		Native.hb_set_get_max (set);

	internal override UInt32 hb_set_get_min (hb_set_t set) =>
		Native.hb_set_get_min (set);

	internal override UInt32 hb_set_get_population (hb_set_t set) =>
		Native.hb_set_get_population (set);

	internal override bool hb_set_has (hb_set_t set, UInt32 codepoint) =>
		Native.hb_set_has (set, codepoint);

	internal override UInt32 hb_set_hash (hb_set_t set) =>
		Native.hb_set_hash (set);

	internal override void hb_set_intersect (hb_set_t set, hb_set_t other) =>
		Native.hb_set_intersect (set, other);

	internal override bool hb_set_intersects (hb_set_t set, hb_set_t other) =>
		Native.hb_set_intersects (set, other);

	internal override void hb_set_invert (hb_set_t set) =>
		Native.hb_set_invert (set);

	internal override bool hb_set_is_empty (hb_set_t set) =>
		Native.hb_set_is_empty (set);

	internal override bool hb_set_is_equal (hb_set_t set, hb_set_t other) =>
		Native.hb_set_is_equal (set, other);

	internal override bool hb_set_is_inverted (hb_set_t set) =>
		Native.hb_set_is_inverted (set);

	internal override bool hb_set_is_subset (hb_set_t set, hb_set_t larger_set) =>
		Native.hb_set_is_subset (set, larger_set);

	internal override bool hb_set_next (hb_set_t set, UInt32* codepoint) =>
		Native.hb_set_next (set, codepoint);

	internal override UInt32 hb_set_next_many (hb_set_t set, UInt32 codepoint, UInt32* @out, UInt32 size) =>
		Native.hb_set_next_many (set, codepoint, @out, size);

	internal override bool hb_set_next_range (hb_set_t set, UInt32* first, UInt32* last) =>
		Native.hb_set_next_range (set, first, last);

	internal override bool hb_set_previous (hb_set_t set, UInt32* codepoint) =>
		Native.hb_set_previous (set, codepoint);

	internal override bool hb_set_previous_range (hb_set_t set, UInt32* first, UInt32* last) =>
		Native.hb_set_previous_range (set, first, last);

	internal override hb_set_t hb_set_reference (hb_set_t set) =>
		Native.hb_set_reference (set);

	internal override void hb_set_set (hb_set_t set, hb_set_t other) =>
		Native.hb_set_set (set, other);

	internal override void hb_set_subtract (hb_set_t set, hb_set_t other) =>
		Native.hb_set_subtract (set, other);

	internal override void hb_set_symmetric_difference (hb_set_t set, hb_set_t other) =>
		Native.hb_set_symmetric_difference (set, other);

	internal override void hb_set_union (hb_set_t set, hb_set_t other) =>
		Native.hb_set_union (set, other);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_add")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_add (hb_set_t set, UInt32 codepoint);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_add_range")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_add_range (hb_set_t set, UInt32 first, UInt32 last);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_add_sorted_array")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_add_sorted_array (hb_set_t set, UInt32* sorted_codepoints, UInt32 num_codepoints);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_allocation_successful")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_allocation_successful (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_clear")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_clear (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_set_t hb_set_copy (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_set_t hb_set_create ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_del")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_del (hb_set_t set, UInt32 codepoint);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_del_range")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_del_range (hb_set_t set, UInt32 first, UInt32 last);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_destroy (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_get_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_set_t hb_set_get_empty ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_get_max")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_set_get_max (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_get_min")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_set_get_min (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_get_population")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_set_get_population (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_has")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_has (hb_set_t set, UInt32 codepoint);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_hash")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_set_hash (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_intersect")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_intersect (hb_set_t set, hb_set_t other);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_intersects")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_intersects (hb_set_t set, hb_set_t other);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_invert")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_invert (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_is_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_is_empty (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_is_equal")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_is_equal (hb_set_t set, hb_set_t other);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_is_inverted")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_is_inverted (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_is_subset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_is_subset (hb_set_t set, hb_set_t larger_set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_next")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_next (hb_set_t set, UInt32* codepoint);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_next_many")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_set_next_many (hb_set_t set, UInt32 codepoint, UInt32* @out, UInt32 size);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_next_range")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_next_range (hb_set_t set, UInt32* first, UInt32* last);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_previous")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_previous (hb_set_t set, UInt32* codepoint);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_previous_range")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_set_previous_range (hb_set_t set, UInt32* first, UInt32* last);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_reference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_set_t hb_set_reference (hb_set_t set);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_set")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_set (hb_set_t set, hb_set_t other);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_subtract")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_subtract (hb_set_t set, hb_set_t other);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_symmetric_difference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_symmetric_difference (hb_set_t set, hb_set_t other);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_set_union")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_set_union (hb_set_t set, hb_set_t other);
	}
}
