using System;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_name_get_utf16 (IntPtr face, OpenTypeNameId name_id, IntPtr language, uint* text_size, ushort* text) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_name_get_utf32 (IntPtr face, OpenTypeNameId name_id, IntPtr language, uint* text_size, uint* text) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_ot_name_get_utf8 (IntPtr face, OpenTypeNameId name_id, IntPtr language, uint* text_size, void* text) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override OpenTypeNameEntry* hb_ot_name_list_names (IntPtr face, uint* num_entries) =>
		throw NotOnAndroid.Operation ();
}
