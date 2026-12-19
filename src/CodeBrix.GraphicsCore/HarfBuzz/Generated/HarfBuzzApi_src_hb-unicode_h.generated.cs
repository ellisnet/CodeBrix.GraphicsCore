using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-unicode.h

	// extern hb_unicode_combining_class_t hb_unicode_combining_class(hb_unicode_funcs_t* ufuncs, hb_codepoint_t unicode)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_combining_class")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UnicodeCombiningClass hb_unicode_combining_class (hb_unicode_funcs_t ufuncs, UInt32 unicode);

	// extern hb_bool_t hb_unicode_compose(hb_unicode_funcs_t* ufuncs, hb_codepoint_t a, hb_codepoint_t b, hb_codepoint_t* ab)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_compose")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_unicode_compose (hb_unicode_funcs_t ufuncs, UInt32 a, UInt32 b, UInt32* ab);

	// extern hb_bool_t hb_unicode_decompose(hb_unicode_funcs_t* ufuncs, hb_codepoint_t ab, hb_codepoint_t* a, hb_codepoint_t* b)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_decompose")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_unicode_decompose (hb_unicode_funcs_t ufuncs, UInt32 ab, UInt32* a, UInt32* b);

	// extern hb_unicode_funcs_t* hb_unicode_funcs_create(hb_unicode_funcs_t* parent)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_create")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_unicode_funcs_t hb_unicode_funcs_create (hb_unicode_funcs_t parent);

	// extern void hb_unicode_funcs_destroy(hb_unicode_funcs_t* ufuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_unicode_funcs_destroy (hb_unicode_funcs_t ufuncs);

	// extern hb_unicode_funcs_t* hb_unicode_funcs_get_default()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_get_default")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_unicode_funcs_t hb_unicode_funcs_get_default ();

	// extern hb_unicode_funcs_t* hb_unicode_funcs_get_empty()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_get_empty")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_unicode_funcs_t hb_unicode_funcs_get_empty ();

	// extern hb_unicode_funcs_t* hb_unicode_funcs_get_parent(hb_unicode_funcs_t* ufuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_get_parent")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_unicode_funcs_t hb_unicode_funcs_get_parent (hb_unicode_funcs_t ufuncs);

	// extern hb_bool_t hb_unicode_funcs_is_immutable(hb_unicode_funcs_t* ufuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_is_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_unicode_funcs_is_immutable (hb_unicode_funcs_t ufuncs);

	// extern void hb_unicode_funcs_make_immutable(hb_unicode_funcs_t* ufuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_make_immutable")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_unicode_funcs_make_immutable (hb_unicode_funcs_t ufuncs);

	// extern hb_unicode_funcs_t* hb_unicode_funcs_reference(hb_unicode_funcs_t* ufuncs)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_reference")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial hb_unicode_funcs_t hb_unicode_funcs_reference (hb_unicode_funcs_t ufuncs);

	// extern void hb_unicode_funcs_set_combining_class_func(hb_unicode_funcs_t* ufuncs, hb_unicode_combining_class_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_combining_class_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_unicode_funcs_set_combining_class_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

	// extern void hb_unicode_funcs_set_compose_func(hb_unicode_funcs_t* ufuncs, hb_unicode_compose_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_compose_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_unicode_funcs_set_compose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

	// extern void hb_unicode_funcs_set_decompose_func(hb_unicode_funcs_t* ufuncs, hb_unicode_decompose_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_decompose_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_unicode_funcs_set_decompose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

	// extern void hb_unicode_funcs_set_general_category_func(hb_unicode_funcs_t* ufuncs, hb_unicode_general_category_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_general_category_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_unicode_funcs_set_general_category_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

	// extern void hb_unicode_funcs_set_mirroring_func(hb_unicode_funcs_t* ufuncs, hb_unicode_mirroring_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_mirroring_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_unicode_funcs_set_mirroring_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

	// extern void hb_unicode_funcs_set_script_func(hb_unicode_funcs_t* ufuncs, hb_unicode_script_func_t func, void* user_data, hb_destroy_func_t destroy)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_funcs_set_script_func")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_unicode_funcs_set_script_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy);

	// extern hb_unicode_general_category_t hb_unicode_general_category(hb_unicode_funcs_t* ufuncs, hb_codepoint_t unicode)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_general_category")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UnicodeGeneralCategory hb_unicode_general_category (hb_unicode_funcs_t ufuncs, UInt32 unicode);

	// extern hb_codepoint_t hb_unicode_mirroring(hb_unicode_funcs_t* ufuncs, hb_codepoint_t unicode)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_mirroring")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_unicode_mirroring (hb_unicode_funcs_t ufuncs, UInt32 unicode);

	// extern hb_script_t hb_unicode_script(hb_unicode_funcs_t* ufuncs, hb_codepoint_t unicode)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_unicode_script")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_unicode_script (hb_unicode_funcs_t ufuncs, UInt32 unicode);

	#endregion

}
