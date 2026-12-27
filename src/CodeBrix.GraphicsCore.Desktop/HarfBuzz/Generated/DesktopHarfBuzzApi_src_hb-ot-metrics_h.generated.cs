using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-metrics_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopHarfBuzzApi
{
	internal override bool hb_ot_metrics_get_position (hb_font_t font, OpenTypeMetricsTag metrics_tag, Int32* position) =>
		Native.hb_ot_metrics_get_position (font, metrics_tag, position);

	internal override void hb_ot_metrics_get_position_with_fallback (hb_font_t font, OpenTypeMetricsTag metrics_tag, Int32* position) =>
		Native.hb_ot_metrics_get_position_with_fallback (font, metrics_tag, position);

	internal override Single hb_ot_metrics_get_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag) =>
		Native.hb_ot_metrics_get_variation (font, metrics_tag);

	internal override Int32 hb_ot_metrics_get_x_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag) =>
		Native.hb_ot_metrics_get_x_variation (font, metrics_tag);

	internal override Int32 hb_ot_metrics_get_y_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag) =>
		Native.hb_ot_metrics_get_y_variation (font, metrics_tag);

	internal static unsafe partial class Native
	{
		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_metrics_get_position")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool hb_ot_metrics_get_position (hb_font_t font, OpenTypeMetricsTag metrics_tag, Int32* position);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_metrics_get_position_with_fallback")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void hb_ot_metrics_get_position_with_fallback (hb_font_t font, OpenTypeMetricsTag metrics_tag, Int32* position);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_metrics_get_variation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Single hb_ot_metrics_get_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_metrics_get_x_variation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_metrics_get_x_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag);

		[LibraryImport (HARFBUZZ, EntryPoint = "codebrix_hb_ot_metrics_get_y_variation")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 hb_ot_metrics_get_y_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag);
	}
}
