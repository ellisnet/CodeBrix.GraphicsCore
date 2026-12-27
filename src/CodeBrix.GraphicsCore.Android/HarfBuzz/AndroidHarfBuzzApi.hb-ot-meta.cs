using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_meta_get_entry_tags (IntPtr face, uint start_offset, uint* entries_count, OpenTypeMetaTag* entries) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_ot_meta_reference_entry (IntPtr face, OpenTypeMetaTag meta_tag) =>
		throw NotOnAndroid.Operation ();
}
