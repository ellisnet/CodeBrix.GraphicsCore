using System;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-common_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual void* hb_calloc (IntPtr nmemb, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (hb_calloc));

	internal virtual Byte hb_color_get_alpha (HBColor color) =>
		throw NativeBackend.NotSupported (nameof (hb_color_get_alpha));

	internal virtual Byte hb_color_get_blue (HBColor color) =>
		throw NativeBackend.NotSupported (nameof (hb_color_get_blue));

	internal virtual Byte hb_color_get_green (HBColor color) =>
		throw NativeBackend.NotSupported (nameof (hb_color_get_green));

	internal virtual Byte hb_color_get_red (HBColor color) =>
		throw NativeBackend.NotSupported (nameof (hb_color_get_red));

	internal virtual Direction hb_direction_from_string (void* str, Int32 len) =>
		throw NativeBackend.NotSupported (nameof (hb_direction_from_string));

	internal virtual void* hb_direction_to_string (Direction direction) =>
		throw NativeBackend.NotSupported (nameof (hb_direction_to_string));

	internal virtual bool hb_feature_from_string (String str, Int32 len, Feature* feature) =>
		throw NativeBackend.NotSupported (nameof (hb_feature_from_string));

	internal virtual void hb_feature_to_string (Feature* feature, void* buf, UInt32 size) =>
		throw NativeBackend.NotSupported (nameof (hb_feature_to_string));

	internal virtual void hb_free (void* ptr) =>
		throw NativeBackend.NotSupported (nameof (hb_free));

	internal virtual IntPtr hb_language_from_string (String str, Int32 len) =>
		throw NativeBackend.NotSupported (nameof (hb_language_from_string));

	internal virtual IntPtr hb_language_get_default () =>
		throw NativeBackend.NotSupported (nameof (hb_language_get_default));

	internal virtual bool hb_language_matches (IntPtr language, IntPtr specific) =>
		throw NativeBackend.NotSupported (nameof (hb_language_matches));

	internal virtual void* hb_language_to_string (IntPtr language) =>
		throw NativeBackend.NotSupported (nameof (hb_language_to_string));

	internal virtual void* hb_malloc (IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (hb_malloc));

	internal virtual void* hb_realloc (void* ptr, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (hb_realloc));

	internal virtual UInt32 hb_script_from_iso15924_tag (UInt32 tag) =>
		throw NativeBackend.NotSupported (nameof (hb_script_from_iso15924_tag));

	internal virtual UInt32 hb_script_from_string (String str, Int32 len) =>
		throw NativeBackend.NotSupported (nameof (hb_script_from_string));

	internal virtual Direction hb_script_get_horizontal_direction (UInt32 script) =>
		throw NativeBackend.NotSupported (nameof (hb_script_get_horizontal_direction));

	internal virtual UInt32 hb_script_to_iso15924_tag (UInt32 script) =>
		throw NativeBackend.NotSupported (nameof (hb_script_to_iso15924_tag));

	internal virtual UInt32 hb_tag_from_string (void* str, Int32 len) =>
		throw NativeBackend.NotSupported (nameof (hb_tag_from_string));

	internal virtual void hb_tag_to_string (UInt32 tag, void* buf) =>
		throw NativeBackend.NotSupported (nameof (hb_tag_to_string));

	internal virtual bool hb_variation_from_string (void* str, Int32 len, Variation* variation) =>
		throw NativeBackend.NotSupported (nameof (hb_variation_from_string));

	internal virtual void hb_variation_to_string (Variation* variation, void* buf, UInt32 size) =>
		throw NativeBackend.NotSupported (nameof (hb_variation_to_string));
}
