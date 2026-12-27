using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-unicode_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override UnicodeCombiningClass hb_unicode_combining_class (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		Native.hb_unicode_combining_class (ufuncs, unicode);

	internal override bool hb_unicode_compose (hb_unicode_funcs_t ufuncs, UInt32 a, UInt32 b, UInt32* ab) =>
		Native.hb_unicode_compose (ufuncs, a, b, ab);

	internal override bool hb_unicode_decompose (hb_unicode_funcs_t ufuncs, UInt32 ab, UInt32* a, UInt32* b) =>
		Native.hb_unicode_decompose (ufuncs, ab, a, b);

	internal override hb_unicode_funcs_t hb_unicode_funcs_create (hb_unicode_funcs_t parent) =>
		Native.hb_unicode_funcs_create (parent);

	internal override void hb_unicode_funcs_destroy (hb_unicode_funcs_t ufuncs) =>
		Native.hb_unicode_funcs_destroy (ufuncs);

	internal override hb_unicode_funcs_t hb_unicode_funcs_get_default () =>
		Native.hb_unicode_funcs_get_default ();

	internal override hb_unicode_funcs_t hb_unicode_funcs_get_empty () =>
		Native.hb_unicode_funcs_get_empty ();

	internal override hb_unicode_funcs_t hb_unicode_funcs_get_parent (hb_unicode_funcs_t ufuncs) =>
		Native.hb_unicode_funcs_get_parent (ufuncs);

	internal override bool hb_unicode_funcs_is_immutable (hb_unicode_funcs_t ufuncs) =>
		Native.hb_unicode_funcs_is_immutable (ufuncs);

	internal override void hb_unicode_funcs_make_immutable (hb_unicode_funcs_t ufuncs) =>
		Native.hb_unicode_funcs_make_immutable (ufuncs);

	internal override hb_unicode_funcs_t hb_unicode_funcs_reference (hb_unicode_funcs_t ufuncs) =>
		Native.hb_unicode_funcs_reference (ufuncs);

	internal override void hb_unicode_funcs_set_combining_class_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_unicode_funcs_set_combining_class_func (ufuncs, func, user_data, destroy);

	internal override void hb_unicode_funcs_set_compose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_unicode_funcs_set_compose_func (ufuncs, func, user_data, destroy);

	internal override void hb_unicode_funcs_set_decompose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_unicode_funcs_set_decompose_func (ufuncs, func, user_data, destroy);

	internal override void hb_unicode_funcs_set_general_category_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_unicode_funcs_set_general_category_func (ufuncs, func, user_data, destroy);

	internal override void hb_unicode_funcs_set_mirroring_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_unicode_funcs_set_mirroring_func (ufuncs, func, user_data, destroy);

	internal override void hb_unicode_funcs_set_script_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		Native.hb_unicode_funcs_set_script_func (ufuncs, func, user_data, destroy);

	internal override UnicodeGeneralCategory hb_unicode_general_category (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		Native.hb_unicode_general_category (ufuncs, unicode);

	internal override UInt32 hb_unicode_mirroring (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		Native.hb_unicode_mirroring (ufuncs, unicode);

	internal override UInt32 hb_unicode_script (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		Native.hb_unicode_script (ufuncs, unicode);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_combining_class")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UnicodeCombiningClass hb_unicode_combining_class (hb_unicode_funcs_t ufuncs, UInt32 unicode);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_compose")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_unicode_compose (hb_unicode_funcs_t ufuncs, UInt32 a, UInt32 b, UInt32* ab);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_decompose")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_unicode_decompose (hb_unicode_funcs_t ufuncs, UInt32 ab, UInt32* a, UInt32* b);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_create")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_unicode_funcs_t hb_unicode_funcs_create (hb_unicode_funcs_t parent);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_unicode_funcs_destroy (hb_unicode_funcs_t ufuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_get_default")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_unicode_funcs_t hb_unicode_funcs_get_default ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_get_empty")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_unicode_funcs_t hb_unicode_funcs_get_empty ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_get_parent")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_unicode_funcs_t hb_unicode_funcs_get_parent (hb_unicode_funcs_t ufuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_is_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_unicode_funcs_is_immutable (hb_unicode_funcs_t ufuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_make_immutable")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_unicode_funcs_make_immutable (hb_unicode_funcs_t ufuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_reference")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial hb_unicode_funcs_t hb_unicode_funcs_reference (hb_unicode_funcs_t ufuncs);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_combining_class_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_unicode_funcs_set_combining_class_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_compose_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_unicode_funcs_set_compose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_decompose_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_unicode_funcs_set_decompose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_general_category_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_unicode_funcs_set_general_category_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_mirroring_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_unicode_funcs_set_mirroring_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_script_func")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_unicode_funcs_set_script_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_general_category")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UnicodeGeneralCategory hb_unicode_general_category (hb_unicode_funcs_t ufuncs, UInt32 unicode);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_mirroring")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_unicode_mirroring (hb_unicode_funcs_t ufuncs, UInt32 unicode);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_script")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_unicode_script (hb_unicode_funcs_t ufuncs, UInt32 unicode);
	}
}
