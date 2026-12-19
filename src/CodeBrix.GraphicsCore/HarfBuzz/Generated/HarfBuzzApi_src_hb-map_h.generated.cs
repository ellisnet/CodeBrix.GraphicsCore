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
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_allocation_successful")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_map_allocation_successful (hb_map_t map);

	// extern void hb_map_clear(hb_map_t* map)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_clear")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_map_clear (hb_map_t map);

	// extern hb_map_t* hb_map_copy(const hb_map_t* map)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_copy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_map_t hb_map_copy (hb_map_t map);

	// extern hb_map_t* hb_map_create()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_map_t hb_map_create ();

	// extern void hb_map_del(hb_map_t* map, hb_codepoint_t key)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_del")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_map_del (hb_map_t map, UInt32 key);

	// extern void hb_map_destroy(hb_map_t* map)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_map_destroy (hb_map_t map);

	// extern hb_codepoint_t hb_map_get(const hb_map_t* map, hb_codepoint_t key)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_get")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_map_get (hb_map_t map, UInt32 key);

	// extern hb_map_t* hb_map_get_empty()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_get_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_map_t hb_map_get_empty ();

	// extern unsigned int hb_map_get_population(const hb_map_t* map)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_get_population")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_map_get_population (hb_map_t map);

	// extern hb_bool_t hb_map_has(const hb_map_t* map, hb_codepoint_t key)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_has")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_map_has (hb_map_t map, UInt32 key);

	// extern unsigned int hb_map_hash(const hb_map_t* map)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_hash")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_map_hash (hb_map_t map);

	// extern hb_bool_t hb_map_is_empty(const hb_map_t* map)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_is_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_map_is_empty (hb_map_t map);

	// extern hb_bool_t hb_map_is_equal(const hb_map_t* map, const hb_map_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_is_equal")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_map_is_equal (hb_map_t map, hb_map_t other);

	// extern void hb_map_keys(const hb_map_t* map, hb_set_t* keys)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_keys")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_map_keys (hb_map_t map, hb_set_t keys);

	// extern hb_bool_t hb_map_next(const hb_map_t* map, int* idx, hb_codepoint_t* key, hb_codepoint_t* value)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_next")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_map_next (hb_map_t map, Int32* idx, UInt32* key, UInt32* value);

	// extern hb_map_t* hb_map_reference(hb_map_t* map)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_reference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_map_t hb_map_reference (hb_map_t map);

	// extern void hb_map_set(hb_map_t* map, hb_codepoint_t key, hb_codepoint_t value)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_set")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_map_set (hb_map_t map, UInt32 key, UInt32 value);

	// extern void hb_map_update(hb_map_t* map, const hb_map_t* other)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_update")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_map_update (hb_map_t map, hb_map_t other);

	// extern void hb_map_values(const hb_map_t* map, hb_set_t* values)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_values")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_map_values (hb_map_t map, hb_set_t values);

	#endregion

}
