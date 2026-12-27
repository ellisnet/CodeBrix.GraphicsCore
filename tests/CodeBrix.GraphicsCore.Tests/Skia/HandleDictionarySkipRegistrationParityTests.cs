using System;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

// Equivalence / parity coverage for the HandleDictionary "skip global registration?" fast path.
//
// GetInstance / GetOrAddObject decide, on EVERY native-object wrap, whether the wrapper type
// implements IGfxSkipObjectRegistration. That decision is a compile-time invariant, but it used to
// be recomputed with a reflection call (Type.IsAssignableFrom) on every call. It is now cached per
// type in HandleDictionary.SkipObjectRegistration<T>.Value.
//
// These tests are the behaviour-parity proof for that optimization: the cached value must be
// bit-identical to what the original reflection check returned, for skip AND non-skip types, and
// the observable GetInstance / GetOrAddObject tracking behaviour must be unchanged. The oracle is
// the exact original expression, evaluated live here and compared to the cached value.
public class HandleDictionarySkipRegistrationParityTests : GfxTest
{
	private static readonly Type SkipInterface = typeof (IGfxSkipObjectRegistration);

	// The original, pre-optimization predicate — used verbatim as the oracle.
	private static bool ReflectionOracle<T> ()
		where T : GfxObject =>
		SkipInterface.IsAssignableFrom (typeof (T));

	private static void AssertParity<T> ()
		where T : GfxObject =>
		HandleDictionary.SkipObjectRegistration<T>.Value.Should().Be(ReflectionOracle<T> ());

	[Fact]
	public void cached_value_matches_reflection_for_skip_registration_types ()
	{
		//Arrange
		// Types that implement IGfxSkipObjectRegistration — oracle is true.
		AssertParity<GfxPaint> ();
		AssertParity<GfxPath> ();
		AssertParity<GfxBitmap> ();
		AssertParity<GfxRegion> ();
		AssertParity<GfxPictureRecorder> ();
		AssertParity<GfxVertices> ();
		AssertParity<GfxRoundRect> ();
		//Act
		AssertParity<GfxTextBlob> ();

		//Assert
		// And confirm the oracle really is true for these (guards against a vacuous test).
		HandleDictionary.SkipObjectRegistration<GfxPaint>.Value.Should().BeTrue();
		HandleDictionary.SkipObjectRegistration<GfxPath>.Value.Should().BeTrue();
	}

	[Fact]
	public void cached_value_matches_reflection_for_tracked_types ()
	{
		//Arrange
		// Types that do NOT skip registration — oracle is false.
		AssertParity<GfxImage> ();
		AssertParity<GfxShader> ();
		AssertParity<GfxColorSpace> ();
		AssertParity<GfxData> ();
		AssertParity<GfxColorFilter> ();
		AssertParity<GfxImageFilter> ();
		AssertParity<GfxSurface> ();
		//Act
		AssertParity<GfxCanvas> ();

		//Assert
		// And confirm the oracle really is false for these.
		HandleDictionary.SkipObjectRegistration<GfxImage>.Value.Should().BeFalse();
		HandleDictionary.SkipObjectRegistration<GfxShader>.Value.Should().BeFalse();
	}

	[Fact]
	public void tracked_type_still_deduplicates_through_handle_dictionary ()
	{
		//Arrange
		// End-to-end behaviour parity for a non-skip type: GetOrAddObject must register the wrapper
		// and hand back the SAME instance on a second lookup, and GetInstance must find it. A wrong
		// cached value (true) for this type would bypass registration and break both.
		var handle = GfxHandleDictionaryTestHelpers.NextHandle ();

		//Act
		var first = HandleDictionary.GetOrAddObject<ParityTrackedObject> (
			handle, owns: false, unrefExisting: false,
			(h, o) => new ParityTrackedObject (h));
		//Assert
		try
		{
			first.Should().NotBeNull();

			var second = HandleDictionary.GetOrAddObject<ParityTrackedObject> (
				handle, owns: false, unrefExisting: false,
				(h, o) => new ParityTrackedObject (h));
			second.Should().BeSameAs(first);

			HandleDictionary.GetInstance<ParityTrackedObject> (handle, out var fetched).Should().BeTrue();
			fetched.Should().BeSameAs(first);
		}
		finally
		{
			first.Dispose ();
		}

		HandleDictionary.GetInstance<ParityTrackedObject> (handle, out _).Should().BeFalse();
	}

	[Fact]
	public void skip_registration_type_short_circuits_get_instance ()
	{
		//Act
		// A skip-registration type is never stored, so GetInstance must return false without ever
		// touching the dictionary — this is the branch the cached value gates.
		var handle = GfxHandleDictionaryTestHelpers.NextHandle ();
		//Assert
		HandleDictionary.GetInstance<ParitySkippedObject> (handle, out var instance).Should().BeFalse();
		instance.Should().BeNull();
	}

	// A non-owning, native-memory-free wrapper that does NOT skip registration.
	private sealed class ParityTrackedObject : GfxObject
	{
		public ParityTrackedObject (IntPtr handle)
			: base (handle, owns: false)
		{
		}

		protected override void DisposeNative ()
		{
		}
	}

	// A non-owning wrapper that DOES skip registration.
	private sealed class ParitySkippedObject : GfxObject, IGfxSkipObjectRegistration
	{
		public ParitySkippedObject (IntPtr handle)
			: base (handle, owns: false)
		{
		}

		protected override void DisposeNative ()
		{
		}
	}
}
