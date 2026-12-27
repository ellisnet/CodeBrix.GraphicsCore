using System;
using hb_unicode_funcs_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-unicode_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual UnicodeCombiningClass hb_unicode_combining_class (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_combining_class));

	internal virtual bool hb_unicode_compose (hb_unicode_funcs_t ufuncs, UInt32 a, UInt32 b, UInt32* ab) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_compose));

	internal virtual bool hb_unicode_decompose (hb_unicode_funcs_t ufuncs, UInt32 ab, UInt32* a, UInt32* b) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_decompose));

	internal virtual hb_unicode_funcs_t hb_unicode_funcs_create (hb_unicode_funcs_t parent) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_create));

	internal virtual void hb_unicode_funcs_destroy (hb_unicode_funcs_t ufuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_destroy));

	internal virtual hb_unicode_funcs_t hb_unicode_funcs_get_default () =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_get_default));

	internal virtual hb_unicode_funcs_t hb_unicode_funcs_get_empty () =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_get_empty));

	internal virtual hb_unicode_funcs_t hb_unicode_funcs_get_parent (hb_unicode_funcs_t ufuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_get_parent));

	internal virtual bool hb_unicode_funcs_is_immutable (hb_unicode_funcs_t ufuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_is_immutable));

	internal virtual void hb_unicode_funcs_make_immutable (hb_unicode_funcs_t ufuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_make_immutable));

	internal virtual hb_unicode_funcs_t hb_unicode_funcs_reference (hb_unicode_funcs_t ufuncs) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_reference));

	internal virtual void hb_unicode_funcs_set_combining_class_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_set_combining_class_func));

	internal virtual void hb_unicode_funcs_set_compose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_set_compose_func));

	internal virtual void hb_unicode_funcs_set_decompose_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_set_decompose_func));

	internal virtual void hb_unicode_funcs_set_general_category_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_set_general_category_func));

	internal virtual void hb_unicode_funcs_set_mirroring_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_set_mirroring_func));

	internal virtual void hb_unicode_funcs_set_script_func (hb_unicode_funcs_t ufuncs, void* func, void* user_data, void* destroy) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_funcs_set_script_func));

	internal virtual UnicodeGeneralCategory hb_unicode_general_category (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_general_category));

	internal virtual UInt32 hb_unicode_mirroring (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_mirroring));

	internal virtual UInt32 hb_unicode_script (hb_unicode_funcs_t ufuncs, UInt32 unicode) =>
		throw NativeBackend.NotSupported (nameof (hb_unicode_script));
}
