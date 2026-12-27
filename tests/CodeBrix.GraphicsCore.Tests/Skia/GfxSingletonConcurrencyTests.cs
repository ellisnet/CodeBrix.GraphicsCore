using System;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

// Proposed gap-filling tests for PR #4080.
[Collection (HandleDictionaryThreadingCollection.Name)]
public class GfxSingletonConcurrencyTests : GfxTest
{
	// PROBABILISTIC deadlock canary (NOT a deterministic race proof).
	//
	// Every thread touches the same set of singleton accessors. Each accessor's factory
	// transitively acquires several locks, e.g. GfxTypeface.Default:
	//   defaultTypefaceLock -> GfxFontManager.Default lock -> GfxFontStyle cctor -> HD lock.
	// No other test exercises this multi-lock path (the author's concurrent test only
	// hammers CreateSrgb, a single-lock path). Because the threads run unsynchronized
	// after the barrier, at any instant they sit at different accessors and therefore
	// hold different locks. If the PRODUCT code ever acquires the same pair of locks in
	// opposite orders across two of these factories (a lock-order inversion in our code,
	// not one the test manufactures), this contention can surface it as a hang. The test
	// cannot create an inversion the product does not have, so a clean run is necessary
	// but not sufficient evidence.
	//
	// The Assert.Same checks are the deterministic part: a correct singleton must
	// always return one instance regardless of interleaving.
	//
	// Execution is delegated to RunConcurrent, which runs the body on N dedicated
	// background threads released together by a Barrier and joins them against a
	// shared deadline. That matters here: if the product code does have a
	// lock-order inversion across these factories, the contention surfaces as a
	// failed Join (a deterministic test FAILURE) instead of a hung suite, and the
	// background threads never keep the host process alive after a hang.
	[Fact]
	public void all_singleton_accessors_are_stable_under_contention()
	{
		//Arrange
		SkipOnPlatform(IsBrowser, "WASM is single-threaded; this test requires real OS threads");

		const int threadCount = 32;

		var colorSpaces = new GfxColorSpace[threadCount];
		var colorSpaceLinears = new GfxColorSpace[threadCount];
		var datas = new GfxData[threadCount];
		var fontManagers = new GfxFontManager[threadCount];
		var typefaces = new GfxTypeface[threadCount];
		var empties = new GfxTypeface[threadCount];
		var blenders = new GfxBlender[threadCount];

		GfxHandleDictionaryTestHelpers.RunConcurrent(threadCount, i =>
		{
			colorSpaces[i] = GfxColorSpace.CreateSrgb();
			colorSpaceLinears[i] = GfxColorSpace.CreateSrgbLinear();
			datas[i] = GfxData.Empty;
			fontManagers[i] = GfxFontManager.Default;
			typefaces[i] = GfxTypeface.Default;
			empties[i] = GfxTypeface.Empty;
			blenders[i] = GfxBlender.CreateBlendMode(GfxBlendMode.SrcOver);
		}, deadlockMessage: "Singleton accessors deadlocked under contention (possible product-side lock-order inversion).");

		AssertAllSame(colorSpaces);
		AssertAllSame(colorSpaceLinears);
		AssertAllSame(datas);
		AssertAllSame(fontManagers);
		AssertAllSame(typefaces);
		AssertAllSame(empties);
		//Act
		AssertAllSame(blenders);

		//Assert
		colorSpaces[0].IgnorePublicDispose.Should().BeTrue();
		colorSpaces[0].IsDisposed.Should().BeFalse();
		fontManagers[0].IgnorePublicDispose.Should().BeTrue();
		fontManagers[0].IsDisposed.Should().BeFalse();
		typefaces[0].IgnorePublicDispose.Should().BeTrue();
		typefaces[0].IsDisposed.Should().BeFalse();
	}

	// DETERMINISTIC clear-path test for the PR's central new behavior.
	//
	// Uses the same seam as GfxObjectTest.ImmediateRecreationObject: override
	// DisposeNative() to run adversarial code at the exact mid-dispose window.
	// At that point isDisposed==1, Handle is still the original, and the wrapper
	// is STILL registered in the HandleDictionary (deregistration happens later,
	// when Handle is set to zero). Crucially, the new Dispose() design releases
	// the HD write lock BEFORE running cleanup, so a re-entrant GetObject here
	// acquires the lock cleanly.
	//
	// This forces exactly the interleaving "look up a handle whose registered
	// wrapper is disposed-but-not-yet-deregistered" and asserts:
	//   1. GetInstanceNoLocks filters the disposed wrapper (returns a fresh one).
	//   2. RegisterHandle replaces the disposed entry WITHOUT double-disposing it.
	//   3. The trailing DeregisterHandle(this) is a no-op because the entry now
	//      points at the fresh wrapper (weak.Target != this), so the replacement
	//      survives.
	[Fact]
	public void disposed_wrapper_is_filtered_and_replaced_during_reentrant_get_object()
	{
		//Arrange
		var handle = GetNextPtr();

		//Act
		var original = ReentrantGetObject.Create(handle, refetchDuringDispose: true);
		//Act + Assert
		HandleDictionary.instances[handle].Target.Should().BeSameAs(original);

		original.Dispose();

		// The flag was captured INSIDE DisposeNative, proving isDisposed was
		// already set while we were still registered.
		original.WasDisposedDuringRefetch.Should().BeTrue();

		// The disposed wrapper was filtered out: we got a brand new instance.
		var refetched = original.Refetched;
		refetched.Should().NotBeNull();
		refetched.Should().NotBeSameAs(original);
		refetched.IsDisposed.Should().BeFalse();

		// The replacement was NOT disposed by RegisterHandle (no double dispose).
		refetched.DestroyedNative.Should().BeFalse();

		// The dictionary now holds the fresh wrapper, and the disposed one's
		// trailing DeregisterHandle did not evict it.
		GfxObject.GetInstance<ReentrantGetObject>(handle, out var current).Should().BeTrue();
		current.Should().BeSameAs(refetched);

		refetched.Dispose();
		GfxObject.GetInstance<ReentrantGetObject>(handle, out _).Should().BeFalse();
	}

	private static void AssertAllSame<T>(T[] instances)
		where T : class
	{
		instances[0].Should().NotBeNull();
		for (var i = 1; i < instances.Length; i++)
			instances[i].Should().BeSameAs(instances[0]);
	}

	private class ReentrantGetObject : GfxObject
	{
		private readonly bool refetchDuringDispose;

		public ReentrantGetObject(IntPtr handle, bool owns, bool refetchDuringDispose)
			: base(handle, owns)
		{
			this.refetchDuringDispose = refetchDuringDispose;
		}

		public bool DestroyedNative { get; private set; }

		public bool WasDisposedDuringRefetch { get; private set; }

		public ReentrantGetObject Refetched { get; private set; }

		protected override void DisposeNative()
		{
			if (refetchDuringDispose)
			{
				WasDisposedDuringRefetch = IsDisposed;
				Refetched = Create(Handle, refetchDuringDispose: false);
			}

			DestroyedNative = true;
			base.DisposeNative();
		}

		public static ReentrantGetObject Create(IntPtr handle, bool refetchDuringDispose) =>
			GetOrAddObject(handle, true, (h, o) => new ReentrantGetObject(h, o, refetchDuringDispose));
	}
}
