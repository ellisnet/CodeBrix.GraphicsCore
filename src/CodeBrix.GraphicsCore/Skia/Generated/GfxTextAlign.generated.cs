using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_text_align_t
/// <summary>Possible text alignment values.</summary>
/// <remarks />
public enum GfxTextAlign {
	// LEFT_SK_TEXT_ALIGN = 0
	/// <summary>Left align the text.</summary>
	Left = 0,
	// CENTER_SK_TEXT_ALIGN = 1
	/// <summary>Center the text.</summary>
	Center = 1,
	// RIGHT_SK_TEXT_ALIGN = 2
	/// <summary>Right align the text.</summary>
	Right = 2,
}
