using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_add (IntPtr set, uint codepoint) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_add_range (IntPtr set, uint first, uint last) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_add_sorted_array (IntPtr set, uint* sorted_codepoints, uint num_codepoints) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_allocation_successful (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_clear (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_set_copy (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_set_create () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_del (IntPtr set, uint codepoint) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_del_range (IntPtr set, uint first, uint last) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_destroy (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_set_get_empty () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_set_get_max (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_set_get_min (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_set_get_population (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_has (IntPtr set, uint codepoint) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_set_hash (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_intersect (IntPtr set, IntPtr other) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_intersects (IntPtr set, IntPtr other) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_invert (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_is_empty (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_is_equal (IntPtr set, IntPtr other) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_is_inverted (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_is_subset (IntPtr set, IntPtr larger_set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_next (IntPtr set, uint* codepoint) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_set_next_many (IntPtr set, uint codepoint, uint* @out, uint size) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_next_range (IntPtr set, uint* first, uint* last) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_previous (IntPtr set, uint* codepoint) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_set_previous_range (IntPtr set, uint* first, uint* last) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_set_reference (IntPtr set) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_set (IntPtr set, IntPtr other) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_subtract (IntPtr set, IntPtr other) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_symmetric_difference (IntPtr set, IntPtr other) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_set_union (IntPtr set, IntPtr other) =>
		throw NotOnAndroid.Operation ();
}
