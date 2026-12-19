using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_path_verb_t
/// <summary>Verbs contained in an <see cref="T:CodeBrix.GraphicsCore.Skia.SKPath" />.</summary>
/// <remarks>In the description below, the number of points returned represents the number of valid entries on the return array of points that is passed to <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" />.</remarks>
public enum SKPathVerb {
	// MOVE_SK_PATH_VERB = 0
	/// <summary>Move command, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> will return a single point.</summary>
	Move = 0,
	// LINE_SK_PATH_VERB = 1
	/// <summary>Line path, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> will return two points.</summary>
	Line = 1,
	// QUAD_SK_PATH_VERB = 2
	/// <summary>Quad command, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> will return three points.</summary>
	Quad = 2,
	// CONIC_SK_PATH_VERB = 3
	/// <summary>Conic path, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> will return three points, plus the <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.RawIterator.ConicWeight" /> point.</summary>
	Conic = 3,
	// CUBIC_SK_PATH_VERB = 4
	/// <summary>Cubic path, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> will return four points.</summary>
	Cubic = 4,
	// CLOSE_SK_PATH_VERB = 5
	/// <summary>Close path, a call to <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.Iterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> or <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.RawIterator.Next(CodeBrix.GraphicsCore.Skia.SKPoint[])" /> will return one point (contour's <see cref="M:CodeBrix.GraphicsCore.Skia.SKPath.MoveTo(CodeBrix.GraphicsCore.Skia.SKPoint)" /> point).</summary>
	Close = 5,
	// DONE_SK_PATH_VERB = 6
	/// <summary>The path is completed, points will not contain any data.</summary>
	Done = 6,
}
