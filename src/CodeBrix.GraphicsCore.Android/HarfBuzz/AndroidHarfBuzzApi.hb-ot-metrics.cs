using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override bool hb_ot_metrics_get_position (IntPtr font, OpenTypeMetricsTag metrics_tag, int* position) =>
		Font (font).OpenTypeMetrics.TryGetPosition ((HB.OpenTypeMetricsTag)metrics_tag, out *position);

	internal override float hb_ot_metrics_get_variation (IntPtr font, OpenTypeMetricsTag metrics_tag) =>
		Font (font).OpenTypeMetrics.GetVariation ((HB.OpenTypeMetricsTag)metrics_tag);

	internal override int hb_ot_metrics_get_x_variation (IntPtr font, OpenTypeMetricsTag metrics_tag) =>
		Font (font).OpenTypeMetrics.GetXVariation ((HB.OpenTypeMetricsTag)metrics_tag);

	internal override int hb_ot_metrics_get_y_variation (IntPtr font, OpenTypeMetricsTag metrics_tag) =>
		Font (font).OpenTypeMetrics.GetYVariation ((HB.OpenTypeMetricsTag)metrics_tag);

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void hb_ot_metrics_get_position_with_fallback (IntPtr font, OpenTypeMetricsTag metrics_tag, int* position) =>
		throw NotOnAndroid.Operation ();
}
