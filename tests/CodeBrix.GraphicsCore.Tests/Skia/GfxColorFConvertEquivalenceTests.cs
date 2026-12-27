using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

// Equivalence coverage for the managed port of the implicit GfxColor -> GfxColorF
// conversion operator (previously sk_color4f_from_color via P/Invoke). Every
// assertion compares the managed operator bit-for-bit against the native oracle.
public class GfxColorFConvertEquivalenceTests : GfxTest
{
	// The original native path the managed operator replaces.
	private static unsafe GfxColorF NativeFromColor (GfxColor color)
	{
		GfxColorF f;
		SkiaApi.sk_color4f_from_color ((uint)color, &f);
		return f;
	}

	// BitConverter.SingleToInt32Bits is not available on .NET Framework (net48), so
	// reinterpret the raw float bits directly. This is bit-identical on every runtime
	// and keeps the equivalence checks exact rather than tolerance-based.
	private static unsafe int SingleToBits (float value) => *(int*)&value;

	private static void AssertBitExact (GfxColor src)
	{
		var native = NativeFromColor (src);
		GfxColorF managed = src; // managed implicit operator under test

		(SingleToBits (native.Red) == SingleToBits (managed.Red) &&
			SingleToBits (native.Green) == SingleToBits (managed.Green) &&
			SingleToBits (native.Blue) == SingleToBits (managed.Blue) &&
			SingleToBits (native.Alpha) == SingleToBits (managed.Alpha)).Should().BeTrue($"GfxColor {src}: managed ({managed.Red:R},{managed.Green:R},{managed.Blue:R},{managed.Alpha:R}) " +
			$"!= native ({native.Red:R},{native.Green:R},{native.Blue:R},{native.Alpha:R})");
	}

	[Fact]
	public void managed_from_color_matches_native_for_all_grayscale ()
	{
		for (var c = 0; c <= 255; c++)
			AssertBitExact (new GfxColor ((byte)c, (byte)c, (byte)c, (byte)c));
	}

	[Fact]
	public void managed_from_color_matches_native_for_each_channel_sweep ()
	{
		// Vary one channel across its full range while holding the others at
		// distinct values, so a swapped-channel port would diverge somewhere.
		for (var v = 0; v <= 255; v++) {
			AssertBitExact (new GfxColor ((byte)v, 17, 200, 99));
			AssertBitExact (new GfxColor (17, (byte)v, 200, 99));
			AssertBitExact (new GfxColor (17, 200, (byte)v, 99));
			AssertBitExact (new GfxColor (17, 200, 99, (byte)v));
		}
	}

	[Fact]
	public void managed_from_color_matches_native_for_distinct_channels ()
	{
		//Act + Assert
		var samples = new (byte r, byte g, byte b, byte a)[] {
			(0, 0, 0, 0), (255, 255, 255, 255), (255, 0, 0, 255),
			(0, 255, 0, 255), (0, 0, 255, 255), (10, 20, 30, 40),
			(1, 2, 3, 4), (128, 64, 32, 16), (127, 129, 126, 200),
			(254, 1, 253, 2), (100, 150, 200, 250),
		};
		foreach (var s in samples)
			AssertBitExact (new GfxColor (s.r, s.g, s.b, s.a));
	}

	[MethodImpl (MethodImplOptions.NoInlining)]
	private static float NaiveDivide (int c) => c / 255f;

	[Fact]
	public void equivalence_comparison_detects_a_wrong_port ()
	{
		//Arrange
		// Guard: prove the bit-exact comparison the tests above rely on has teeth.

		// (a) A swapped R/B port (a plausible mistake given SkColor's BGRA memory
		// order) produces different bits and is caught.
		var src = new GfxColor (10, 20, 30, 40);
		var native = NativeFromColor (src);
		//Act
		var swapped = new GfxColorF (native.Blue, native.Green, native.Red, native.Alpha);
		//Act + Assert
		SingleToBits (swapped.Red).Should().NotBe(SingleToBits (native.Red));

		// (b) A naive divide-by-255 differs from the native *(1/255) scale at some
		// inputs (e.g. 127), confirming the exact formula matters.
		var grayNative = NativeFromColor (new GfxColor (127, 127, 127, 127));
		SingleToBits (NaiveDivide (127)).Should().NotBe(SingleToBits (grayNative.Red));
	}
}
