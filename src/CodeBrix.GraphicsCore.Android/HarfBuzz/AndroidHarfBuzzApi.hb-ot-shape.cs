using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_shape_get_buffer_format_serial () =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_shape_glyphs_closure (IntPtr font, IntPtr buffer, Feature* features, uint num_features, IntPtr glyphs) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_shape_plan_collect_lookups (IntPtr shape_plan, uint table_tag, IntPtr lookup_indexes) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_shape_plan_get_feature_tags (IntPtr shape_plan, uint start_offset, uint* tag_count, uint* tags) =>
		throw NotOnAndroid.Operation ();
}
