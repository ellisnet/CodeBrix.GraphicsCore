using System;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Definitions for some common color names.</summary>
/// <remarks />
public struct GfxColors
{
	/// <summary>Gets the predefined empty color (black transparent), or #00000000.</summary>
	/// <value>The empty color value.</value>
	/// <remarks />
	public static GfxColor Empty => new GfxColor (0x00000000);
	/// <summary>Gets the predefined color of alice blue, or #FFF0F8FF.</summary>
	/// <remarks />
	public static GfxColor AliceBlue = new GfxColor (0xFFF0F8FF);
	/// <summary>Gets the predefined color of antique white, or #FFFAEBD7.</summary>
	/// <remarks />
	public static GfxColor AntiqueWhite = new GfxColor (0xFFFAEBD7);
	/// <summary>Gets the predefined color of aqua, or #FF00FFFF.</summary>
	/// <remarks />
	public static GfxColor Aqua = new GfxColor (0xFF00FFFF);
	/// <summary>Gets the predefined color of aquamarine, or #FF7FFFD4.</summary>
	/// <remarks />
	public static GfxColor Aquamarine = new GfxColor (0xFF7FFFD4);
	/// <summary>Gets the predefined color of azure, or #FFF0FFFF.</summary>
	/// <remarks />
	public static GfxColor Azure = new GfxColor (0xFFF0FFFF);
	/// <summary>Gets the predefined color of beige, or #FFF5F5DC.</summary>
	/// <remarks />
	public static GfxColor Beige = new GfxColor (0xFFF5F5DC);
	/// <summary>Gets the predefined color of bisque, or #FFFFE4C4.</summary>
	/// <remarks />
	public static GfxColor Bisque = new GfxColor (0xFFFFE4C4);
	/// <summary>Gets the predefined color of black, or #FF000000.</summary>
	/// <remarks />
	public static GfxColor Black = new GfxColor (0xFF000000);
	/// <summary>Gets the predefined color of blanched almond, or #FFFFEBCD.</summary>
	/// <remarks />
	public static GfxColor BlanchedAlmond = new GfxColor (0xFFFFEBCD);
	/// <summary>Gets the predefined color of blue, or #FF0000FF.</summary>
	/// <remarks />
	public static GfxColor Blue = new GfxColor (0xFF0000FF);
	/// <summary>Gets the predefined color of blue violet, or #FF8A2BE2.</summary>
	/// <remarks />
	public static GfxColor BlueViolet = new GfxColor (0xFF8A2BE2);
	/// <summary>Gets the predefined color of brown, or #FFA52A2A.</summary>
	/// <remarks />
	public static GfxColor Brown = new GfxColor (0xFFA52A2A);
	/// <summary>Gets the predefined color of burly wood, or #FFDEB887.</summary>
	/// <remarks />
	public static GfxColor BurlyWood = new GfxColor (0xFFDEB887);
	/// <summary>Gets the predefined color of cadet blue, or #FF5F9EA0.</summary>
	/// <remarks />
	public static GfxColor CadetBlue = new GfxColor (0xFF5F9EA0);
	/// <summary>Gets the predefined color of chartreuse, or #FF7FFF00.</summary>
	/// <remarks />
	public static GfxColor Chartreuse = new GfxColor (0xFF7FFF00);
	/// <summary>Gets the predefined color of chocolate, or #FFD2691E.</summary>
	/// <remarks />
	public static GfxColor Chocolate = new GfxColor (0xFFD2691E);
	/// <summary>Gets the predefined color of coral, or #FFFF7F50.</summary>
	/// <remarks />
	public static GfxColor Coral = new GfxColor (0xFFFF7F50);
	/// <summary>Gets the predefined color of cornflower blue, or #FF6495ED.</summary>
	/// <remarks />
	public static GfxColor CornflowerBlue = new GfxColor (0xFF6495ED);
	/// <summary>Gets the predefined color of cornsilk, or #FFFFF8DC.</summary>
	/// <remarks />
	public static GfxColor Cornsilk = new GfxColor (0xFFFFF8DC);
	/// <summary>Gets the predefined color of crimson, or #FFDC143C.</summary>
	/// <remarks />
	public static GfxColor Crimson = new GfxColor (0xFFDC143C);
	/// <summary>Gets the predefined color of cyan, or #FF00FFFF.</summary>
	/// <remarks />
	public static GfxColor Cyan = new GfxColor (0xFF00FFFF);
	/// <summary>Gets the predefined color of dark blue, or #FF00008B.</summary>
	/// <remarks />
	public static GfxColor DarkBlue = new GfxColor (0xFF00008B);
	/// <summary>Gets the predefined color of dark cyan, or #FF008B8B.</summary>
	/// <remarks />
	public static GfxColor DarkCyan = new GfxColor (0xFF008B8B);
	/// <summary>Gets the predefined color of dark goldenrod, or #FFB8860B.</summary>
	/// <remarks />
	public static GfxColor DarkGoldenrod = new GfxColor (0xFFB8860B);
	/// <summary>Gets the predefined color of dark gray, or #FFA9A9A9.</summary>
	/// <remarks />
	public static GfxColor DarkGray = new GfxColor (0xFFA9A9A9);
	/// <summary>Gets the predefined color of dark green, or #FF006400.</summary>
	/// <remarks />
	public static GfxColor DarkGreen = new GfxColor (0xFF006400);
	/// <summary>Gets the predefined color of dark khaki, or #FFBDB76B.</summary>
	/// <remarks />
	public static GfxColor DarkKhaki = new GfxColor (0xFFBDB76B);
	/// <summary>Gets the predefined color of dark magenta, or #FF8B008B.</summary>
	/// <remarks />
	public static GfxColor DarkMagenta = new GfxColor (0xFF8B008B);
	/// <summary>Gets the predefined color of dark olive green, or #FF556B2F.</summary>
	/// <remarks />
	public static GfxColor DarkOliveGreen = new GfxColor (0xFF556B2F);
	/// <summary>Gets the predefined color of dark orange, or #FFFF8C00.</summary>
	/// <remarks />
	public static GfxColor DarkOrange = new GfxColor (0xFFFF8C00);
	/// <summary>Gets the predefined color of dark orchid, or #FF9932CC.</summary>
	/// <remarks />
	public static GfxColor DarkOrchid = new GfxColor (0xFF9932CC);
	/// <summary>Gets the predefined color of dark red, or #FF8B0000.</summary>
	/// <remarks />
	public static GfxColor DarkRed = new GfxColor (0xFF8B0000);
	/// <summary>Gets the predefined color of dark salmon, or #FFE9967A.</summary>
	/// <remarks />
	public static GfxColor DarkSalmon = new GfxColor (0xFFE9967A);
	/// <summary>Gets the predefined color of dark sea green, or #FF8FBC8B.</summary>
	/// <remarks />
	public static GfxColor DarkSeaGreen = new GfxColor (0xFF8FBC8B);
	/// <summary>Gets the predefined color of dark slate blue, or #FF483D8B.</summary>
	/// <remarks />
	public static GfxColor DarkSlateBlue = new GfxColor (0xFF483D8B);
	/// <summary>Gets the predefined color of dark slate gray, or #FF2F4F4F.</summary>
	/// <remarks />
	public static GfxColor DarkSlateGray = new GfxColor (0xFF2F4F4F);
	/// <summary>Gets the predefined color of dark turquoise, or #FF00CED1.</summary>
	/// <remarks />
	public static GfxColor DarkTurquoise = new GfxColor (0xFF00CED1);
	/// <summary>Gets the predefined color of dark violet, or #FF9400D3.</summary>
	/// <remarks />
	public static GfxColor DarkViolet = new GfxColor (0xFF9400D3);
	/// <summary>Gets the predefined color of deep pink, or #FFFF1493.</summary>
	/// <remarks />
	public static GfxColor DeepPink = new GfxColor (0xFFFF1493);
	/// <summary>Gets the predefined color of deep sky blue, or #FF00BFFF.</summary>
	/// <remarks />
	public static GfxColor DeepSkyBlue = new GfxColor (0xFF00BFFF);
	/// <summary>Gets the predefined color of dim gray, or #FF696969.</summary>
	/// <remarks />
	public static GfxColor DimGray = new GfxColor (0xFF696969);
	/// <summary>Gets the predefined color of dodger blue, or #FF1E90FF.</summary>
	/// <remarks />
	public static GfxColor DodgerBlue = new GfxColor (0xFF1E90FF);
	/// <summary>Gets the predefined color of firebrick, or #FFB22222.</summary>
	/// <remarks />
	public static GfxColor Firebrick = new GfxColor (0xFFB22222);
	/// <summary>Gets the predefined color of floral white, or #FFFFFAF0.</summary>
	/// <remarks />
	public static GfxColor FloralWhite = new GfxColor (0xFFFFFAF0);
	/// <summary>Gets the predefined color of forest green, or #FF228B22.</summary>
	/// <remarks />
	public static GfxColor ForestGreen = new GfxColor (0xFF228B22);
	/// <summary>Gets the predefined color of fuchsia, or #FFFF00FF.</summary>
	/// <remarks />
	public static GfxColor Fuchsia = new GfxColor (0xFFFF00FF);
	/// <summary>Gets the predefined color of gainsboro, or #FFDCDCDC.</summary>
	/// <remarks />
	public static GfxColor Gainsboro = new GfxColor (0xFFDCDCDC);
	/// <summary>Gets the predefined color of ghost white, or #FFF8F8FF.</summary>
	/// <remarks />
	public static GfxColor GhostWhite = new GfxColor (0xFFF8F8FF);
	/// <summary>Gets the predefined color of gold, or #FFFFD700.</summary>
	/// <remarks />
	public static GfxColor Gold = new GfxColor (0xFFFFD700);
	/// <summary>Gets the predefined color of goldenrod, or #FFDAA520.</summary>
	/// <remarks />
	public static GfxColor Goldenrod = new GfxColor (0xFFDAA520);
	/// <summary>Gets the predefined color of gray, or #FF808080.</summary>
	/// <remarks />
	public static GfxColor Gray = new GfxColor (0xFF808080);
	/// <summary>Gets the predefined color of green, or #FF008000.</summary>
	/// <remarks />
	public static GfxColor Green = new GfxColor (0xFF008000);
	/// <summary>Gets the predefined color of green yellow, or #FFADFF2F.</summary>
	/// <remarks />
	public static GfxColor GreenYellow = new GfxColor (0xFFADFF2F);
	/// <summary>Gets the predefined color of honeydew, or #FFF0FFF0.</summary>
	/// <remarks />
	public static GfxColor Honeydew = new GfxColor (0xFFF0FFF0);
	/// <summary>Gets the predefined color of hot pink, or #FFFF69B4.</summary>
	/// <remarks />
	public static GfxColor HotPink = new GfxColor (0xFFFF69B4);
	/// <summary>Gets the predefined color of indian red, or #FFCD5C5C.</summary>
	/// <remarks />
	public static GfxColor IndianRed = new GfxColor (0xFFCD5C5C);
	/// <summary>Gets the predefined color of indigo, or #FF4B0082.</summary>
	/// <remarks />
	public static GfxColor Indigo = new GfxColor (0xFF4B0082);
	/// <summary>Gets the predefined color of ivory, or #FFFFFFF0.</summary>
	/// <remarks />
	public static GfxColor Ivory = new GfxColor (0xFFFFFFF0);
	/// <summary>Gets the predefined color of khaki, or #FFF0E68C.</summary>
	/// <remarks />
	public static GfxColor Khaki = new GfxColor (0xFFF0E68C);
	/// <summary>Gets the predefined color of lavender, or #FFE6E6FA.</summary>
	/// <remarks />
	public static GfxColor Lavender = new GfxColor (0xFFE6E6FA);
	/// <summary>Gets the predefined color of lavender blush, or #FFFFF0F5.</summary>
	/// <remarks />
	public static GfxColor LavenderBlush = new GfxColor (0xFFFFF0F5);
	/// <summary>Gets the predefined color of lawn green, or #FF7CFC00.</summary>
	/// <remarks />
	public static GfxColor LawnGreen = new GfxColor (0xFF7CFC00);
	/// <summary>Gets the predefined color of lemon chiffon, or #FFFFFACD.</summary>
	/// <remarks />
	public static GfxColor LemonChiffon = new GfxColor (0xFFFFFACD);
	/// <summary>Gets the predefined color of light blue, or #FFADD8E6.</summary>
	/// <remarks />
	public static GfxColor LightBlue = new GfxColor (0xFFADD8E6);
	/// <summary>Gets the predefined color of light coral, or #FFF08080.</summary>
	/// <remarks />
	public static GfxColor LightCoral = new GfxColor (0xFFF08080);
	/// <summary>Gets the predefined color of light cyan, or #FFE0FFFF.</summary>
	/// <remarks />
	public static GfxColor LightCyan = new GfxColor (0xFFE0FFFF);
	/// <summary>Gets the predefined color of light goldenrod yellow, or #FFFAFAD2.</summary>
	/// <remarks />
	public static GfxColor LightGoldenrodYellow = new GfxColor (0xFFFAFAD2);
	/// <summary>Gets the predefined color of light gray, or #FFD3D3D3.</summary>
	/// <remarks />
	public static GfxColor LightGray = new GfxColor (0xFFD3D3D3);
	/// <summary>Gets the predefined color of light green, or #FF90EE90.</summary>
	/// <remarks />
	public static GfxColor LightGreen = new GfxColor (0xFF90EE90);
	/// <summary>Gets the predefined color of light pink, or #FFFFB6C1.</summary>
	/// <remarks />
	public static GfxColor LightPink = new GfxColor (0xFFFFB6C1);
	/// <summary>Gets the predefined color of light salmon, or #FFFFA07A.</summary>
	/// <remarks />
	public static GfxColor LightSalmon = new GfxColor (0xFFFFA07A);
	/// <summary>Gets the predefined color of light sea green, or #FF20B2AA.</summary>
	/// <remarks />
	public static GfxColor LightSeaGreen = new GfxColor (0xFF20B2AA);
	/// <summary>Gets the predefined color of light sky blue, or #FF87CEFA.</summary>
	/// <remarks />
	public static GfxColor LightSkyBlue = new GfxColor (0xFF87CEFA);
	/// <summary>Gets the predefined color of light slate gray, or #FF778899.</summary>
	/// <remarks />
	public static GfxColor LightSlateGray = new GfxColor (0xFF778899);
	/// <summary>Gets the predefined color of light steel blue, or #FFB0C4DE.</summary>
	/// <remarks />
	public static GfxColor LightSteelBlue = new GfxColor (0xFFB0C4DE);
	/// <summary>Gets the predefined color of light yellow, or #FFFFFFE0.</summary>
	/// <remarks />
	public static GfxColor LightYellow = new GfxColor (0xFFFFFFE0);
	/// <summary>Gets the predefined color of lime, or #FF00FF00.</summary>
	/// <remarks />
	public static GfxColor Lime = new GfxColor (0xFF00FF00);
	/// <summary>Gets the predefined color of lime green, or #FF32CD32.</summary>
	/// <remarks />
	public static GfxColor LimeGreen = new GfxColor (0xFF32CD32);
	/// <summary>Gets the predefined color of linen, or #FFFAF0E6.</summary>
	/// <remarks />
	public static GfxColor Linen = new GfxColor (0xFFFAF0E6);
	/// <summary>Gets the predefined color of magenta, or #FFFF00FF.</summary>
	/// <remarks />
	public static GfxColor Magenta = new GfxColor (0xFFFF00FF);
	/// <summary>Gets the predefined color of maroon, or #FF800000.</summary>
	/// <remarks />
	public static GfxColor Maroon = new GfxColor (0xFF800000);
	/// <summary>Gets the predefined color of medium aquamarine, or #FF66CDAA.</summary>
	/// <remarks />
	public static GfxColor MediumAquamarine = new GfxColor (0xFF66CDAA);
	/// <summary>Gets the predefined color of medium blue, or #FF0000CD.</summary>
	/// <remarks />
	public static GfxColor MediumBlue = new GfxColor (0xFF0000CD);
	/// <summary>Gets the predefined color of medium orchid, or #FFBA55D3.</summary>
	/// <remarks />
	public static GfxColor MediumOrchid = new GfxColor (0xFFBA55D3);
	/// <summary>Gets the predefined color of medium purple, or #FF9370DB.</summary>
	/// <remarks />
	public static GfxColor MediumPurple = new GfxColor (0xFF9370DB);
	/// <summary>Gets the predefined color of medium sea green, or #FF3CB371.</summary>
	/// <remarks />
	public static GfxColor MediumSeaGreen = new GfxColor (0xFF3CB371);
	/// <summary>Gets the predefined color of medium slate blue, or #FF7B68EE.</summary>
	/// <remarks />
	public static GfxColor MediumSlateBlue = new GfxColor (0xFF7B68EE);
	/// <summary>Gets the predefined color of medium spring green, or #FF00FA9A.</summary>
	/// <remarks />
	public static GfxColor MediumSpringGreen = new GfxColor (0xFF00FA9A);
	/// <summary>Gets the predefined color of medium turquoise, or #FF48D1CC.</summary>
	/// <remarks />
	public static GfxColor MediumTurquoise = new GfxColor (0xFF48D1CC);
	/// <summary>Gets the predefined color of medium violet red, or #FFC71585.</summary>
	/// <remarks />
	public static GfxColor MediumVioletRed = new GfxColor (0xFFC71585);
	/// <summary>Gets the predefined color of midnight blue, or #FF191970.</summary>
	/// <remarks />
	public static GfxColor MidnightBlue = new GfxColor (0xFF191970);
	/// <summary>Gets the predefined color of mint cream, or #FFF5FFFA.</summary>
	/// <remarks />
	public static GfxColor MintCream = new GfxColor (0xFFF5FFFA);
	/// <summary>Gets the predefined color of misty rose, or #FFFFE4E1.</summary>
	/// <remarks />
	public static GfxColor MistyRose = new GfxColor (0xFFFFE4E1);
	/// <summary>Gets the predefined color of moccasin, or #FFFFE4B5.</summary>
	/// <remarks />
	public static GfxColor Moccasin = new GfxColor (0xFFFFE4B5);
	/// <summary>Gets the predefined color of navajo white, or #FFFFDEAD.</summary>
	/// <remarks />
	public static GfxColor NavajoWhite = new GfxColor (0xFFFFDEAD);
	/// <summary>Gets the predefined color of navy, or #FF000080.</summary>
	/// <remarks />
	public static GfxColor Navy = new GfxColor (0xFF000080);
	/// <summary>Gets the predefined color of old lace, or #FFFDF5E6.</summary>
	/// <remarks />
	public static GfxColor OldLace = new GfxColor (0xFFFDF5E6);
	/// <summary>Gets the predefined color of olive, or #FF808000.</summary>
	/// <remarks />
	public static GfxColor Olive = new GfxColor (0xFF808000);
	/// <summary>Gets the predefined color of olive drab, or #FF6B8E23.</summary>
	/// <remarks />
	public static GfxColor OliveDrab = new GfxColor (0xFF6B8E23);
	/// <summary>Gets the predefined color of orange, or #FFFFA500.</summary>
	/// <remarks />
	public static GfxColor Orange = new GfxColor (0xFFFFA500);
	/// <summary>Gets the predefined color of orange red, or #FFFF4500.</summary>
	/// <remarks />
	public static GfxColor OrangeRed = new GfxColor (0xFFFF4500);
	/// <summary>Gets the predefined color of orchid, or #FFDA70D6.</summary>
	/// <remarks />
	public static GfxColor Orchid = new GfxColor (0xFFDA70D6);
	/// <summary>Gets the predefined color of pale goldenrod, or #FFEEE8AA.</summary>
	/// <remarks />
	public static GfxColor PaleGoldenrod = new GfxColor (0xFFEEE8AA);
	/// <summary>Gets the predefined color of pale green, or #FF98FB98.</summary>
	/// <remarks />
	public static GfxColor PaleGreen = new GfxColor (0xFF98FB98);
	/// <summary>Gets the predefined color of pale turquoise, or #FFAFEEEE.</summary>
	/// <remarks />
	public static GfxColor PaleTurquoise = new GfxColor (0xFFAFEEEE);
	/// <summary>Gets the predefined color of pale violet red, or #FFDB7093.</summary>
	/// <remarks />
	public static GfxColor PaleVioletRed = new GfxColor (0xFFDB7093);
	/// <summary>Gets the predefined color of papaya whip, or #FFFFEFD5.</summary>
	/// <remarks />
	public static GfxColor PapayaWhip = new GfxColor (0xFFFFEFD5);
	/// <summary>Gets the predefined color of peach puff, or #FFFFDAB9.</summary>
	/// <remarks />
	public static GfxColor PeachPuff = new GfxColor (0xFFFFDAB9);
	/// <summary>Gets the predefined color of peru, or #FFCD853F.</summary>
	/// <remarks />
	public static GfxColor Peru = new GfxColor (0xFFCD853F);
	/// <summary>Gets the predefined color of pink, or #FFFFC0CB.</summary>
	/// <remarks />
	public static GfxColor Pink = new GfxColor (0xFFFFC0CB);
	/// <summary>Gets the predefined color of plum, or #FFDDA0DD.</summary>
	/// <remarks />
	public static GfxColor Plum = new GfxColor (0xFFDDA0DD);
	/// <summary>Gets the predefined color of powder blue, or #FFB0E0E6.</summary>
	/// <remarks />
	public static GfxColor PowderBlue = new GfxColor (0xFFB0E0E6);
	/// <summary>Gets the predefined color of purple, or #FF800080.</summary>
	/// <remarks />
	public static GfxColor Purple = new GfxColor (0xFF800080);
	/// <summary>Gets the predefined color of red, or #FFFF0000.</summary>
	/// <remarks />
	public static GfxColor Red = new GfxColor (0xFFFF0000);
	/// <summary>Gets the predefined color of rosy brown, or #FFBC8F8F.</summary>
	/// <remarks />
	public static GfxColor RosyBrown = new GfxColor (0xFFBC8F8F);
	/// <summary>Gets the predefined color of royal blue, or #FF4169E1.</summary>
	/// <remarks />
	public static GfxColor RoyalBlue = new GfxColor (0xFF4169E1);
	/// <summary>Gets the predefined color of saddle brown, or #FF8B4513.</summary>
	/// <remarks />
	public static GfxColor SaddleBrown = new GfxColor (0xFF8B4513);
	/// <summary>Gets the predefined color of salmon, or #FFFA8072.</summary>
	/// <remarks />
	public static GfxColor Salmon = new GfxColor (0xFFFA8072);
	/// <summary>Gets the predefined color of sandy brown, or #FFF4A460.</summary>
	/// <remarks />
	public static GfxColor SandyBrown = new GfxColor (0xFFF4A460);
	/// <summary>Gets the predefined color of sea green, or #FF2E8B57.</summary>
	/// <remarks />
	public static GfxColor SeaGreen = new GfxColor (0xFF2E8B57);
	/// <summary>Gets the predefined color of sea shell, or #FFFFF5EE.</summary>
	/// <remarks />
	public static GfxColor SeaShell = new GfxColor (0xFFFFF5EE);
	/// <summary>Gets the predefined color of sienna, or #FFA0522D.</summary>
	/// <remarks />
	public static GfxColor Sienna = new GfxColor (0xFFA0522D);
	/// <summary>Gets the predefined color of silver, or #FFC0C0C0.</summary>
	/// <remarks />
	public static GfxColor Silver = new GfxColor (0xFFC0C0C0);
	/// <summary>Gets the predefined color of sky blue, or #FF87CEEB.</summary>
	/// <remarks />
	public static GfxColor SkyBlue = new GfxColor (0xFF87CEEB);
	/// <summary>Gets the predefined color of slate blue, or #FF6A5ACD.</summary>
	/// <remarks />
	public static GfxColor SlateBlue = new GfxColor (0xFF6A5ACD);
	/// <summary>Gets the predefined color of slate gray, or #FF708090.</summary>
	/// <remarks />
	public static GfxColor SlateGray = new GfxColor (0xFF708090);
	/// <summary>Gets the predefined color of snow, or #FFFFFAFA.</summary>
	/// <remarks />
	public static GfxColor Snow = new GfxColor (0xFFFFFAFA);
	/// <summary>Gets the predefined color of spring green, or #FF00FF7F.</summary>
	/// <remarks />
	public static GfxColor SpringGreen = new GfxColor (0xFF00FF7F);
	/// <summary>Gets the predefined color of steel blue, or #FF4682B4.</summary>
	/// <remarks />
	public static GfxColor SteelBlue = new GfxColor (0xFF4682B4);
	/// <summary>Gets the predefined color of tan, or #FFD2B48C.</summary>
	/// <remarks />
	public static GfxColor Tan = new GfxColor (0xFFD2B48C);
	/// <summary>Gets the predefined color of teal, or #FF008080.</summary>
	/// <remarks />
	public static GfxColor Teal = new GfxColor (0xFF008080);
	/// <summary>Gets the predefined color of thistle, or #FFD8BFD8.</summary>
	/// <remarks />
	public static GfxColor Thistle = new GfxColor (0xFFD8BFD8);
	/// <summary>Gets the predefined color of tomato, or #FFFF6347.</summary>
	/// <remarks />
	public static GfxColor Tomato = new GfxColor (0xFFFF6347);
	/// <summary>Gets the predefined color of turquoise, or #FF40E0D0.</summary>
	/// <remarks />
	public static GfxColor Turquoise = new GfxColor (0xFF40E0D0);
	/// <summary>Gets the predefined color of violet, or #FFEE82EE.</summary>
	/// <remarks />
	public static GfxColor Violet = new GfxColor (0xFFEE82EE);
	/// <summary>Gets the predefined color of wheat, or #FFF5DEB3.</summary>
	/// <remarks />
	public static GfxColor Wheat = new GfxColor (0xFFF5DEB3);
	/// <summary>Gets the predefined color of white, or #FFFFFFFF.</summary>
	/// <remarks />
	public static GfxColor White = new GfxColor (0xFFFFFFFF);
	/// <summary>Gets the predefined color of white smoke, or #FFF5F5F5.</summary>
	/// <remarks />
	public static GfxColor WhiteSmoke = new GfxColor (0xFFF5F5F5);
	/// <summary>Gets the predefined color of yellow, or #FFFFFF00.</summary>
	/// <remarks />
	public static GfxColor Yellow = new GfxColor (0xFFFFFF00);
	/// <summary>Gets the predefined color of yellow green, or #FF9ACD32.</summary>
	/// <remarks />
	public static GfxColor YellowGreen = new GfxColor (0xFF9ACD32);
	/// <summary>Gets the predefined color of white transparent, or #00FFFFFF.</summary>
	/// <remarks />
	public static GfxColor Transparent = new GfxColor (0x00FFFFFF);
	
}
