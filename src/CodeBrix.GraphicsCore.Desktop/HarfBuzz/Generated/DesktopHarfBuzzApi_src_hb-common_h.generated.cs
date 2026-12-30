using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-common_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override void* hb_calloc (IntPtr nmemb, IntPtr size) =>
		Native.hb_calloc (nmemb, size);

	internal override Byte hb_color_get_alpha (HBColor color) =>
		Native.hb_color_get_alpha (color);

	internal override Byte hb_color_get_blue (HBColor color) =>
		Native.hb_color_get_blue (color);

	internal override Byte hb_color_get_green (HBColor color) =>
		Native.hb_color_get_green (color);

	internal override Byte hb_color_get_red (HBColor color) =>
		Native.hb_color_get_red (color);

	internal override Direction hb_direction_from_string (void* str, Int32 len) =>
		Native.hb_direction_from_string (str, len);

	internal override void* hb_direction_to_string (Direction direction) =>
		Native.hb_direction_to_string (direction);

	internal override bool hb_feature_from_string (String str, Int32 len, Feature* feature) =>
		Native.hb_feature_from_string (str, len, feature);

	internal override void hb_feature_to_string (Feature* feature, void* buf, UInt32 size) =>
		Native.hb_feature_to_string (feature, buf, size);

	internal override void hb_free (void* ptr) =>
		Native.hb_free (ptr);

	internal override IntPtr hb_language_from_string (String str, Int32 len) =>
		Native.hb_language_from_string (str, len);

	internal override IntPtr hb_language_get_default () =>
		Native.hb_language_get_default ();

	internal override bool hb_language_matches (IntPtr language, IntPtr specific) =>
		Native.hb_language_matches (language, specific);

	internal override void* hb_language_to_string (IntPtr language) =>
		Native.hb_language_to_string (language);

	internal override void* hb_malloc (IntPtr size) =>
		Native.hb_malloc (size);

	internal override void* hb_realloc (void* ptr, IntPtr size) =>
		Native.hb_realloc (ptr, size);

	internal override UInt32 hb_script_from_iso15924_tag (UInt32 tag) =>
		Native.hb_script_from_iso15924_tag (tag);

	internal override UInt32 hb_script_from_string (String str, Int32 len) =>
		Native.hb_script_from_string (str, len);

	internal override Direction hb_script_get_horizontal_direction (UInt32 script) =>
		Native.hb_script_get_horizontal_direction (script);

	internal override UInt32 hb_script_to_iso15924_tag (UInt32 script) =>
		Native.hb_script_to_iso15924_tag (script);

	internal override UInt32 hb_tag_from_string (void* str, Int32 len) =>
		Native.hb_tag_from_string (str, len);

	internal override void hb_tag_to_string (UInt32 tag, void* buf) =>
		Native.hb_tag_to_string (tag, buf);

	internal override bool hb_variation_from_string (void* str, Int32 len, Variation* variation) =>
		Native.hb_variation_from_string (str, len, variation);

	internal override void hb_variation_to_string (Variation* variation, void* buf, UInt32 size) =>
		Native.hb_variation_to_string (variation, buf, size);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_calloc")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* hb_calloc (/* size_t */ IntPtr nmemb, /* size_t */ IntPtr size);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_color_get_alpha")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Byte hb_color_get_alpha (HBColor color);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_color_get_blue")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Byte hb_color_get_blue (HBColor color);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_color_get_green")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Byte hb_color_get_green (HBColor color);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_color_get_red")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Byte hb_color_get_red (HBColor color);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_direction_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Direction hb_direction_from_string (/* char */ void* str, Int32 len);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_direction_to_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void* hb_direction_to_string (Direction direction);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_feature_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_feature_from_string ([MarshalAs (UnmanagedType.LPUTF8Str)] String str, Int32 len, Feature* feature);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_feature_to_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_feature_to_string (Feature* feature, /* char */ void* buf, UInt32 size);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_free")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_free (void* ptr);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_language_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial IntPtr hb_language_from_string ([MarshalAs (UnmanagedType.LPUTF8Str)] String str, Int32 len);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_language_get_default")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial IntPtr hb_language_get_default ();

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_language_matches")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_language_matches (IntPtr language, IntPtr specific);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_language_to_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* char */ void* hb_language_to_string (IntPtr language);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_malloc")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* hb_malloc (/* size_t */ IntPtr size);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_realloc")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* hb_realloc (void* ptr, /* size_t */ IntPtr size);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_script_from_iso15924_tag")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_script_from_iso15924_tag (UInt32 tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_script_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_script_from_string ([MarshalAs (UnmanagedType.LPUTF8Str)] String str, Int32 len);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_script_get_horizontal_direction")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Direction hb_script_get_horizontal_direction (UInt32 script);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_script_to_iso15924_tag")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_script_to_iso15924_tag (UInt32 script);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_tag_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial UInt32 hb_tag_from_string (/* char */ void* str, Int32 len);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_tag_to_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_tag_to_string (UInt32 tag, /* char */ void* buf);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_variation_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_variation_from_string (/* char */ void* str, Int32 len, Variation* variation);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_variation_to_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_variation_to_string (Variation* variation, /* char */ void* buf, UInt32 size);
	}
}
