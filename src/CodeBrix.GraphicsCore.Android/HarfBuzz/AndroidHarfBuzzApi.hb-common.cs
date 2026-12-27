using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override bool hb_feature_from_string (string str, int len, Feature* feature) =>
		HB.Feature.TryParse (FirstPart (str, len), out *(HB.Feature*)feature);

	internal override void hb_feature_to_string (Feature* feature, void* buf, uint size) =>
		CopyText (((HB.Feature*)feature)->ToString (), buf, size);

	internal override IntPtr hb_language_from_string (string str, int len) =>
		Languages.HandleOf (new HB.Language (FirstPart (str, len)));

	internal override IntPtr hb_language_get_default () =>
		Languages.HandleOf (HB.Language.Default);

	internal override void* hb_language_to_string (IntPtr language)
	{
		if (language == IntPtr.Zero) return null;
		void* name = Languages.NameOf (HandleTable.Get<HB.Language> (language));
		return name != null ? name : throw NotOnAndroid.With ("a language that was not made from its name");
	}

	internal override uint hb_script_from_string (string str, int len) =>
		HB.Script.Parse (FirstPart (str, len));

	internal override Direction hb_script_get_horizontal_direction (uint script) =>
		(Direction)((HB.Script)script).HorizontalDirection;

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void* hb_calloc (IntPtr nmemb, IntPtr size) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override byte hb_color_get_alpha (HBColor color) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override byte hb_color_get_blue (HBColor color) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override byte hb_color_get_green (HBColor color) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override byte hb_color_get_red (HBColor color) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override Direction hb_direction_from_string (void* str, int len) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void* hb_direction_to_string (Direction direction) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_free (void* ptr) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_language_matches (IntPtr language, IntPtr specific) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void* hb_malloc (IntPtr size) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void* hb_realloc (void* ptr, IntPtr size) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_script_from_iso15924_tag (uint tag) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_script_to_iso15924_tag (uint script) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override uint hb_tag_from_string (void* str, int len) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_tag_to_string (uint tag, void* buf) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override bool hb_variation_from_string (void* str, int len, Variation* variation) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_variation_to_string (Variation* variation, void* buf, uint size) =>
		throw NotOnAndroid.Operation ();
}
