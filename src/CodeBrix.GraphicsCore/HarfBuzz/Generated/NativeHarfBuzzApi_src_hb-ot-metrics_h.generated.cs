using System;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-metrics_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual bool hb_ot_metrics_get_position (hb_font_t font, OpenTypeMetricsTag metrics_tag, Int32* position) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_metrics_get_position));

	internal virtual void hb_ot_metrics_get_position_with_fallback (hb_font_t font, OpenTypeMetricsTag metrics_tag, Int32* position) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_metrics_get_position_with_fallback));

	internal virtual Single hb_ot_metrics_get_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_metrics_get_variation));

	internal virtual Int32 hb_ot_metrics_get_x_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_metrics_get_x_variation));

	internal virtual Int32 hb_ot_metrics_get_y_variation (hb_font_t font, OpenTypeMetricsTag metrics_tag) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_metrics_get_y_variation));
}
