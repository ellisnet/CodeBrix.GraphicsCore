using System;
using hb_font_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-ot-font_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual void hb_ot_font_set_funcs (hb_font_t font) =>
		throw NativeBackend.NotSupported (nameof (hb_ot_font_set_funcs));
}
