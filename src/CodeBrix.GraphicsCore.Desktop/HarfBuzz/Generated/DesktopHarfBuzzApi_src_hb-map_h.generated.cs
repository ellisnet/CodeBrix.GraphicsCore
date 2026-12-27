using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_map_t = System.IntPtr;
using hb_set_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-map_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override bool hb_map_allocation_successful (hb_map_t map) =>
		Native.hb_map_allocation_successful (map);

	internal override void hb_map_clear (hb_map_t map) =>
		Native.hb_map_clear (map);

	internal override hb_map_t hb_map_copy (hb_map_t map) =>
		Native.hb_map_copy (map);

	internal override hb_map_t hb_map_create () =>
		Native.hb_map_create ();

	internal override void hb_map_del (hb_map_t map, UInt32 key) =>
		Native.hb_map_del (map, key);

	internal override void hb_map_destroy (hb_map_t map) =>
		Native.hb_map_destroy (map);

	internal override UInt32 hb_map_get (hb_map_t map, UInt32 key) =>
		Native.hb_map_get (map, key);

	internal override hb_map_t hb_map_get_empty () =>
		Native.hb_map_get_empty ();

	internal override UInt32 hb_map_get_population (hb_map_t map) =>
		Native.hb_map_get_population (map);

	internal override bool hb_map_has (hb_map_t map, UInt32 key) =>
		Native.hb_map_has (map, key);

	internal override UInt32 hb_map_hash (hb_map_t map) =>
		Native.hb_map_hash (map);

	internal override bool hb_map_is_empty (hb_map_t map) =>
		Native.hb_map_is_empty (map);

	internal override bool hb_map_is_equal (hb_map_t map, hb_map_t other) =>
		Native.hb_map_is_equal (map, other);

	internal override void hb_map_keys (hb_map_t map, hb_set_t keys) =>
		Native.hb_map_keys (map, keys);

	internal override bool hb_map_next (hb_map_t map, Int32* idx, UInt32* key, UInt32* value) =>
		Native.hb_map_next (map, idx, key, value);

	internal override hb_map_t hb_map_reference (hb_map_t map) =>
		Native.hb_map_reference (map);

	internal override void hb_map_set (hb_map_t map, UInt32 key, UInt32 value) =>
		Native.hb_map_set (map, key, value);

	internal override void hb_map_update (hb_map_t map, hb_map_t other) =>
		Native.hb_map_update (map, other);

	internal override void hb_map_values (hb_map_t map, hb_set_t values) =>
		Native.hb_map_values (map, values);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_allocation_successful")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_map_allocation_successful (hb_map_t map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_clear")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_map_clear (hb_map_t map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_copy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_map_t hb_map_copy (hb_map_t map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_map_t hb_map_create ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_del")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_map_del (hb_map_t map, UInt32 key);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_map_destroy (hb_map_t map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_get")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_map_get (hb_map_t map, UInt32 key);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_get_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_map_t hb_map_get_empty ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_get_population")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_map_get_population (hb_map_t map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_has")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_map_has (hb_map_t map, UInt32 key);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_hash")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_map_hash (hb_map_t map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_is_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_map_is_empty (hb_map_t map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_is_equal")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_map_is_equal (hb_map_t map, hb_map_t other);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_keys")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_map_keys (hb_map_t map, hb_set_t keys);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_next")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_map_next (hb_map_t map, Int32* idx, UInt32* key, UInt32* value);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_reference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_map_t hb_map_reference (hb_map_t map);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_set")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_map_set (hb_map_t map, UInt32 key, UInt32 value);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_update")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_map_update (hb_map_t map, hb_map_t other);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_map_values")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_map_values (hb_map_t map, hb_set_t values);
	}
}
