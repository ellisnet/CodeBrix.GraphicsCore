using System;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>What the operations share: the HarfBuzzSharp object behind a handle.</summary>
/// <remarks>
/// Most structs and enums have the same layout and values in both libraries, so an operation casts them. Each one cast
/// like this belongs in the list of LayoutTests.
/// </remarks>
internal sealed unsafe partial class AndroidHarfBuzzApi
{
	private static HB.Blob Blob (IntPtr handle) => HandleTable.Get<HB.Blob> (handle);

	private static HB.Buffer Buffer (IntPtr handle) => HandleTable.Get<HB.Buffer> (handle);

	private static HB.Face Face (IntPtr handle) => HandleTable.Get<HB.Face> (handle);

	private static HB.Font Font (IntPtr handle) => HandleTable.Get<HB.Font> (handle);

	private static HB.FontFunctions FontFunctions (IntPtr handle) => HandleTable.Get<HB.FontFunctions> (handle);

	private static HB.UnicodeFunctions UnicodeFunctions (IntPtr handle) => HandleTable.Get<HB.UnicodeFunctions> (handle);
}
