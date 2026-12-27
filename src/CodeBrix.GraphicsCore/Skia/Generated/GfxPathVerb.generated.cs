using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_path_verb_t
/// <summary>Verbs contained in an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPath" />.</summary>
/// <remarks>In the description below, the number of points returned represents the number of valid entries on the return array of points that is passed to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" />.</remarks>
public enum GfxPathVerb {
	// MOVE_SK_PATH_VERB = 0
	/// <summary>Move command, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> will return a single point.</summary>
	Move = 0,
	// LINE_SK_PATH_VERB = 1
	/// <summary>Line path, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> will return two points.</summary>
	Line = 1,
	// QUAD_SK_PATH_VERB = 2
	/// <summary>Quad command, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> will return three points.</summary>
	Quad = 2,
	// CONIC_SK_PATH_VERB = 3
	/// <summary>Conic path, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> will return three points, plus the <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.RawIterator.ConicWeight" /> point.</summary>
	Conic = 3,
	// CUBIC_SK_PATH_VERB = 4
	/// <summary>Cubic path, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> will return four points.</summary>
	Cubic = 4,
	// CLOSE_SK_PATH_VERB = 5
	/// <summary>Close path, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.GfxPoint[])" /> will return one point (contour's <see cref="M:CodeBrix.GraphicsCore.Skia.GfxPath.MoveTo(CodeBrix.GraphicsCore.Skia.GfxPoint)" /> point).</summary>
	Close = 5,
	// DONE_SK_PATH_VERB = 6
	/// <summary>The path is completed, points will not contain any data.</summary>
	Done = 6,
}
