using System;
using hb_buffer_t = System.IntPtr;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-shape_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual void hb_shape (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features) =>
		throw NativeBackend.NotSupported (nameof (hb_shape));

	internal virtual bool hb_shape_full (hb_font_t font, hb_buffer_t buffer, Feature* features, UInt32 num_features, void** shaper_list) =>
		throw NativeBackend.NotSupported (nameof (hb_shape_full));

	internal virtual void** hb_shape_list_shapers () =>
		throw NativeBackend.NotSupported (nameof (hb_shape_list_shapers));
}
