using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	// The handles of the two objects that exist once in the process.
	internal static readonly Lazy<IntPtr> DefaultUnicodeFunctions = new Lazy<IntPtr> (static () => HandleTable.OwnShared (static () => HB.UnicodeFunctions.Default));

	private static readonly Lazy<IntPtr> EmptyUnicodeFunctions = new Lazy<IntPtr> (static () => HandleTable.OwnShared (static () => HB.UnicodeFunctions.Empty));

	internal override IntPtr hb_unicode_funcs_create (IntPtr parent) =>
		HandleTable.Own (new HB.UnicodeFunctions (UnicodeFunctions (parent) ?? HB.UnicodeFunctions.Empty));

	internal override IntPtr hb_unicode_funcs_get_default () =>
		DefaultUnicodeFunctions.Value;

	internal override IntPtr hb_unicode_funcs_get_empty () =>
		EmptyUnicodeFunctions.Value;

	internal override void hb_unicode_funcs_destroy (IntPtr ufuncs) =>
		HandleTable.Release (ufuncs);

	internal override bool hb_unicode_funcs_is_immutable (IntPtr ufuncs) =>
		UnicodeFunctions (ufuncs).IsImmutable;

	internal override void hb_unicode_funcs_make_immutable (IntPtr ufuncs) =>
		UnicodeFunctions (ufuncs).MakeImmutable ();

	internal override UnicodeCombiningClass hb_unicode_combining_class (IntPtr ufuncs, uint unicode) =>
		(UnicodeCombiningClass)UnicodeFunctions (ufuncs).GetCombiningClass (unicode);

	internal override UnicodeGeneralCategory hb_unicode_general_category (IntPtr ufuncs, uint unicode) =>
		(UnicodeGeneralCategory)UnicodeFunctions (ufuncs).GetGeneralCategory (unicode);

	internal override uint hb_unicode_mirroring (IntPtr ufuncs, uint unicode) =>
		UnicodeFunctions (ufuncs).GetMirroring (unicode);

	internal override uint hb_unicode_script (IntPtr ufuncs, uint unicode) =>
		UnicodeFunctions (ufuncs).GetScript (unicode);

	internal override bool hb_unicode_compose (IntPtr ufuncs, uint a, uint b, uint* ab) =>
		UnicodeFunctions (ufuncs).TryCompose (a, b, out *ab);

	internal override bool hb_unicode_decompose (IntPtr ufuncs, uint ab, uint* a, uint* b) =>
		UnicodeFunctions (ufuncs).TryDecompose (ab, out *a, out *b);

	// Callbacks. A child object inherits the functions of its parent; HarfBuzzSharp does not tell which of the two was
	// asked, so the function gets the handle of the object it was set on.

	internal override void hb_unicode_funcs_set_combining_class_func (IntPtr ufuncs, void* func, void* user_data, void* destroy) =>
		UnicodeFunctions (ufuncs).SetCombiningClassDelegate (
			(_, unicode) => (HB.UnicodeCombiningClass)((delegate* unmanaged[Cdecl]<IntPtr, uint, void*, int>)func) (ufuncs, unicode, user_data),
			WhenReleased (destroy, user_data));

	internal override void hb_unicode_funcs_set_general_category_func (IntPtr ufuncs, void* func, void* user_data, void* destroy) =>
		UnicodeFunctions (ufuncs).SetGeneralCategoryDelegate (
			(_, unicode) => (HB.UnicodeGeneralCategory)((delegate* unmanaged[Cdecl]<IntPtr, uint, void*, int>)func) (ufuncs, unicode, user_data),
			WhenReleased (destroy, user_data));

	internal override void hb_unicode_funcs_set_mirroring_func (IntPtr ufuncs, void* func, void* user_data, void* destroy) =>
		UnicodeFunctions (ufuncs).SetMirroringDelegate (
			(_, unicode) => ((delegate* unmanaged[Cdecl]<IntPtr, uint, void*, uint>)func) (ufuncs, unicode, user_data),
			WhenReleased (destroy, user_data));

	internal override void hb_unicode_funcs_set_script_func (IntPtr ufuncs, void* func, void* user_data, void* destroy) =>
		UnicodeFunctions (ufuncs).SetScriptDelegate (
			(_, unicode) => ((delegate* unmanaged[Cdecl]<IntPtr, uint, void*, uint>)func) (ufuncs, unicode, user_data),
			WhenReleased (destroy, user_data));

	internal override void hb_unicode_funcs_set_compose_func (IntPtr ufuncs, void* func, void* user_data, void* destroy) =>
		UnicodeFunctions (ufuncs).SetComposeDelegate (
			(HB.UnicodeFunctions _, uint a, uint b, out uint ab) => {
				uint composed = 0;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, uint, uint, uint*, void*, int>)func) (ufuncs, a, b, &composed, user_data);
				ab = composed;
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	internal override void hb_unicode_funcs_set_decompose_func (IntPtr ufuncs, void* func, void* user_data, void* destroy) =>
		UnicodeFunctions (ufuncs).SetDecomposeDelegate (
			(HB.UnicodeFunctions _, uint ab, out uint a, out uint b) => {
				uint first = 0, second = 0;
				int result = ((delegate* unmanaged[Cdecl]<IntPtr, uint, uint*, uint*, void*, int>)func) (ufuncs, ab, &first, &second, user_data);
				a = first;
				b = second;
				return result != 0;
			},
			WhenReleased (destroy, user_data));

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_unicode_funcs_get_parent (IntPtr ufuncs) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_unicode_funcs_reference (IntPtr ufuncs) =>
		throw NotOnAndroid.Operation ();
}
