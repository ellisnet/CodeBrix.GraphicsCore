using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-common.h

	// extern void* hb_calloc(size_t nmemb, size_t size)
	internal static void* hb_calloc (IntPtr nmemb, IntPtr size) =>
		Backend.hb_calloc (nmemb, size);

	// extern uint8_t hb_color_get_alpha(hb_color_t color)
	internal static Byte hb_color_get_alpha (HBColor color) =>
		Backend.hb_color_get_alpha (color);

	// extern uint8_t hb_color_get_blue(hb_color_t color)
	internal static Byte hb_color_get_blue (HBColor color) =>
		Backend.hb_color_get_blue (color);

	// extern uint8_t hb_color_get_green(hb_color_t color)
	internal static Byte hb_color_get_green (HBColor color) =>
		Backend.hb_color_get_green (color);

	// extern uint8_t hb_color_get_red(hb_color_t color)
	internal static Byte hb_color_get_red (HBColor color) =>
		Backend.hb_color_get_red (color);

	// extern hb_direction_t hb_direction_from_string(const char* str, int len)
	internal static Direction hb_direction_from_string (void* str, Int32 len) =>
		Backend.hb_direction_from_string (str, len);

	// extern const char* hb_direction_to_string(hb_direction_t direction)
	internal static void* hb_direction_to_string (Direction direction) =>
		Backend.hb_direction_to_string (direction);

	// extern hb_bool_t hb_feature_from_string(const char* str, int len, hb_feature_t* feature)
	internal static bool hb_feature_from_string (String str, Int32 len, Feature* feature) =>
		Backend.hb_feature_from_string (str, len, feature);

	// extern void hb_feature_to_string(hb_feature_t* feature, char* buf, unsigned int size)
	internal static void hb_feature_to_string (Feature* feature, void* buf, UInt32 size) =>
		Backend.hb_feature_to_string (feature, buf, size);

	// extern void hb_free(void* ptr)
	internal static void hb_free (void* ptr) =>
		Backend.hb_free (ptr);

	// extern hb_language_t hb_language_from_string(const char* str, int len)
	internal static IntPtr hb_language_from_string (String str, Int32 len) =>
		Backend.hb_language_from_string (str, len);

	// extern hb_language_t hb_language_get_default()
	internal static IntPtr hb_language_get_default () =>
		Backend.hb_language_get_default ();

	// extern hb_bool_t hb_language_matches(hb_language_t language, hb_language_t specific)
	internal static bool hb_language_matches (IntPtr language, IntPtr specific) =>
		Backend.hb_language_matches (language, specific);

	// extern const char* hb_language_to_string(hb_language_t language)
	internal static void* hb_language_to_string (IntPtr language) =>
		Backend.hb_language_to_string (language);

	// extern void* hb_malloc(size_t size)
	internal static void* hb_malloc (IntPtr size) =>
		Backend.hb_malloc (size);

	// extern void* hb_realloc(void* ptr, size_t size)
	internal static void* hb_realloc (void* ptr, IntPtr size) =>
		Backend.hb_realloc (ptr, size);

	// extern hb_script_t hb_script_from_iso15924_tag(hb_tag_t tag)
	internal static UInt32 hb_script_from_iso15924_tag (UInt32 tag) =>
		Backend.hb_script_from_iso15924_tag (tag);

	// extern hb_script_t hb_script_from_string(const char* str, int len)
	internal static UInt32 hb_script_from_string (String str, Int32 len) =>
		Backend.hb_script_from_string (str, len);

	// extern hb_direction_t hb_script_get_horizontal_direction(hb_script_t script)
	internal static Direction hb_script_get_horizontal_direction (UInt32 script) =>
		Backend.hb_script_get_horizontal_direction (script);

	// extern hb_tag_t hb_script_to_iso15924_tag(hb_script_t script)
	internal static UInt32 hb_script_to_iso15924_tag (UInt32 script) =>
		Backend.hb_script_to_iso15924_tag (script);

	// extern hb_tag_t hb_tag_from_string(const char* str, int len)
	internal static UInt32 hb_tag_from_string (void* str, Int32 len) =>
		Backend.hb_tag_from_string (str, len);

	// extern void hb_tag_to_string(hb_tag_t tag, char* buf)
	internal static void hb_tag_to_string (UInt32 tag, void* buf) =>
		Backend.hb_tag_to_string (tag, buf);

	// extern hb_bool_t hb_variation_from_string(const char* str, int len, hb_variation_t* variation)
	internal static bool hb_variation_from_string (void* str, Int32 len, Variation* variation) =>
		Backend.hb_variation_from_string (str, len, variation);

	// extern void hb_variation_to_string(hb_variation_t* variation, char* buf, unsigned int size)
	internal static void hb_variation_to_string (Variation* variation, void* buf, UInt32 size) =>
		Backend.hb_variation_to_string (variation, buf, size);

	#endregion

}
