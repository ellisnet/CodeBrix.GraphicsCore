using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.HarfBuzz; //was previously: HarfBuzzSharp;

/// <summary>A callback delegate used to retrieve the canonical combining class of a Unicode code point.</summary>
/// <param name="ufuncs">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.UnicodeFunctions" /> instance invoking this callback.</param>
/// <param name="unicode">The Unicode code point to query.</param>
/// <returns>The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.UnicodeCombiningClass" /> for the specified code point.</returns>
/// <remarks />
public delegate UnicodeCombiningClass CombiningClassDelegate (UnicodeFunctions ufuncs, uint unicode);

/// <summary>A callback delegate used to retrieve the general category of a Unicode code point.</summary>
/// <param name="ufuncs">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.UnicodeFunctions" /> instance invoking this callback.</param>
/// <param name="unicode">The Unicode code point to query.</param>
/// <returns>The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.UnicodeGeneralCategory" /> for the specified code point.</returns>
/// <remarks />
public delegate UnicodeGeneralCategory GeneralCategoryDelegate (UnicodeFunctions ufuncs, uint unicode);

/// <summary>A callback delegate used to retrieve the mirrored glyph of a Unicode code point for bidirectional text rendering.</summary>
/// <param name="ufuncs">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.UnicodeFunctions" /> instance invoking this callback.</param>
/// <param name="unicode">The Unicode code point to query.</param>
/// <returns>The mirrored Unicode code point, or the original code point if no mirroring is defined.</returns>
/// <remarks />
public delegate uint MirroringDelegate (UnicodeFunctions ufuncs, uint unicode);

/// <summary>A callback delegate used to retrieve the script of a Unicode code point.</summary>
/// <param name="ufuncs">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.UnicodeFunctions" /> instance invoking this callback.</param>
/// <param name="unicode">The Unicode code point to query.</param>
/// <returns>The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.Script" /> for the specified code point.</returns>
/// <remarks />
public delegate Script ScriptDelegate (UnicodeFunctions ufuncs, uint unicode);

/// <summary>A callback delegate used to compose two Unicode code points into a single code point using Unicode canonical composition.</summary>
/// <param name="ufuncs">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.UnicodeFunctions" /> instance invoking this callback.</param>
/// <param name="a">The first Unicode code point to compose.</param>
/// <param name="b">The second Unicode code point to compose.</param>
/// <param name="ab">When this method returns, contains the composed Unicode code point.</param>
/// <returns><see langword="true" /> if the code points were successfully composed; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool ComposeDelegate (UnicodeFunctions ufuncs, uint a, uint b, out uint ab);

/// <summary>A callback delegate used to decompose a Unicode code point into two code points using Unicode canonical decomposition.</summary>
/// <param name="ufuncs">The <see cref="T:CodeBrix.GraphicsCore.HarfBuzz.UnicodeFunctions" /> instance invoking this callback.</param>
/// <param name="ab">The Unicode code point to decompose.</param>
/// <param name="a">When this method returns, contains the first component of the decomposition.</param>
/// <param name="b">When this method returns, contains the second component of the decomposition.</param>
/// <returns><see langword="true" /> if the code point was successfully decomposed; otherwise, <see langword="false" />.</returns>
/// <remarks />
public delegate bool DecomposeDelegate (UnicodeFunctions ufuncs, uint ab, out uint a, out uint b);

internal static unsafe partial class DelegateProxies
{
	// The answers for a failure are those of HarfBuzz for a function that is not set (hb_unicode_*_nil).

	private static partial int UnicodeCombiningClassProxyImplementation (IntPtr ufuncs, uint unicode, void* user_data) =>
		CallWithUserData (user_data, unicode,
			static (CombiningClassDelegate del, UnicodeFunctions functions, uint u) => (int)del.Invoke (functions, u),
			failure: (int)UnicodeCombiningClass.NotReordered);

	private static partial int UnicodeGeneralCategoryProxyImplementation (IntPtr ufuncs, uint unicode, void* user_data) =>
		CallWithUserData (user_data, unicode,
			static (GeneralCategoryDelegate del, UnicodeFunctions functions, uint u) => (int)del.Invoke (functions, u),
			failure: (int)UnicodeGeneralCategory.OtherLetter);

	private static partial uint UnicodeMirroringProxyImplementation (IntPtr ufuncs, uint unicode, void* user_data) =>
		CallWithUserData (user_data, unicode,
			static (MirroringDelegate del, UnicodeFunctions functions, uint u) => del.Invoke (functions, u),
			failure: unicode);

	private static partial uint UnicodeScriptProxyImplementation (IntPtr ufuncs, uint unicode, void* user_data) =>
		CallWithUserData (user_data, unicode,
			static (ScriptDelegate del, UnicodeFunctions functions, uint u) => (uint)del.Invoke (functions, u),
			failure: (uint)Script.Unknown);

	private static partial int UnicodeComposeProxyImplementation (IntPtr ufuncs, uint a, uint b, uint* ab, void* user_data) =>
		CallWithUserData (user_data, (A: a, B: b, AB: (IntPtr)ab), static (ComposeDelegate del, UnicodeFunctions functions, (uint A, uint B, IntPtr AB) u) => {
			var result = del.Invoke (functions, u.A, u.B, out var abManaged);
			SetValue (u.AB, abManaged);
			return result ? 1 : 0;
		}, failure: 0);

	private static partial int UnicodeDecomposeProxyImplementation (IntPtr ufuncs, uint ab, uint* a, uint* b, void* user_data) =>
		CallWithUserData (user_data, (AB: ab, A: (IntPtr)a, B: (IntPtr)b), static (DecomposeDelegate del, UnicodeFunctions functions, (uint AB, IntPtr A, IntPtr B) u) => {
			var result = del.Invoke (functions, u.AB, out var aManaged, out var bManaged);
			SetValue (u.A, aManaged);
			SetValue (u.B, bManaged);
			return result ? 1 : 0;
		}, failure: 0);
}
