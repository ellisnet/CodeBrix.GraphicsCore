using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

internal unsafe partial class HarfBuzzApi
{
	#region hb-common.h

	// extern void* hb_calloc(size_t nmemb, size_t size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_calloc")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* hb_calloc (/* size_t */ IntPtr nmemb, /* size_t */ IntPtr size);

	// extern uint8_t hb_color_get_alpha(hb_color_t color)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_color_get_alpha")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Byte hb_color_get_alpha (HBColor color);

	// extern uint8_t hb_color_get_blue(hb_color_t color)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_color_get_blue")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Byte hb_color_get_blue (HBColor color);

	// extern uint8_t hb_color_get_green(hb_color_t color)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_color_get_green")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Byte hb_color_get_green (HBColor color);

	// extern uint8_t hb_color_get_red(hb_color_t color)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_color_get_red")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Byte hb_color_get_red (HBColor color);

	// extern hb_direction_t hb_direction_from_string(const char* str, int len)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_direction_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Direction hb_direction_from_string (/* char */ void* str, Int32 len);

	// extern const char* hb_direction_to_string(hb_direction_t direction)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_direction_to_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void* hb_direction_to_string (Direction direction);

	// extern hb_bool_t hb_feature_from_string(const char* str, int len, hb_feature_t* feature)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_feature_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_feature_from_string ([MarshalAs (UnmanagedType.LPStr)] String str, Int32 len, Feature* feature);

	// extern void hb_feature_to_string(hb_feature_t* feature, char* buf, unsigned int size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_feature_to_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_feature_to_string (Feature* feature, /* char */ void* buf, UInt32 size);

	// extern void hb_free(void* ptr)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_free")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_free (void* ptr);

	// extern hb_language_t hb_language_from_string(const char* str, int len)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_language_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial IntPtr hb_language_from_string ([MarshalAs (UnmanagedType.LPStr)] String str, Int32 len);

	// extern hb_language_t hb_language_get_default()
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_language_get_default")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial IntPtr hb_language_get_default ();

	// extern hb_bool_t hb_language_matches(hb_language_t language, hb_language_t specific)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_language_matches")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_language_matches (IntPtr language, IntPtr specific);

	// extern const char* hb_language_to_string(hb_language_t language)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_language_to_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* char */ void* hb_language_to_string (IntPtr language);

	// extern void* hb_malloc(size_t size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_malloc")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* hb_malloc (/* size_t */ IntPtr size);

	// extern void* hb_realloc(void* ptr, size_t size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_realloc")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* hb_realloc (void* ptr, /* size_t */ IntPtr size);

	// extern hb_script_t hb_script_from_iso15924_tag(hb_tag_t tag)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_script_from_iso15924_tag")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_script_from_iso15924_tag (UInt32 tag);

	// extern hb_script_t hb_script_from_string(const char* str, int len)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_script_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_script_from_string ([MarshalAs (UnmanagedType.LPStr)] String str, Int32 len);

	// extern hb_direction_t hb_script_get_horizontal_direction(hb_script_t script)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_script_get_horizontal_direction")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Direction hb_script_get_horizontal_direction (UInt32 script);

	// extern hb_tag_t hb_script_to_iso15924_tag(hb_script_t script)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_script_to_iso15924_tag")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_script_to_iso15924_tag (UInt32 script);

	// extern hb_tag_t hb_tag_from_string(const char* str, int len)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_tag_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial UInt32 hb_tag_from_string (/* char */ void* str, Int32 len);

	// extern void hb_tag_to_string(hb_tag_t tag, char* buf)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_tag_to_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_tag_to_string (UInt32 tag, /* char */ void* buf);

	// extern hb_bool_t hb_variation_from_string(const char* str, int len, hb_variation_t* variation)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_variation_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool hb_variation_from_string (/* char */ void* str, Int32 len, Variation* variation);

	// extern void hb_variation_to_string(hb_variation_t* variation, char* buf, unsigned int size)
	[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_variation_to_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void hb_variation_to_string (Variation* variation, /* char */ void* buf, UInt32 size);

	#endregion

}
