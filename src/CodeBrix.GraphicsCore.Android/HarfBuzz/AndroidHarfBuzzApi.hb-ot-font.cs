using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override void hb_ot_font_set_funcs (IntPtr font) =>
		Font (font).SetFunctionsOpenType ();
}
