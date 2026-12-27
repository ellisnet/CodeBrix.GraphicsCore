using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_fetch_bits (IntPtr face, OpenTypeBitsTag tag) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override int hb_ot_fetch_number (IntPtr face, OpenTypeNumberTag tag) =>
		throw NotOnAndroid.Operation ();
}
