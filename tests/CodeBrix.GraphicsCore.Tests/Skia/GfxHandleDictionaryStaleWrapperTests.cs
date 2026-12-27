using System;
using System.Threading;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;
using static CodeBrix.GraphicsCore.Tests.Skia.GfxHandleDictionaryTestHelpers;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

// Coverage for HandleDictionary's stale-wrapper deregistration window (PR #4080, fixes #3817).
//
// GfxObject.Dispose() claims the isDisposed flag under the write lock, RELEASES the lock, runs
// DisposeManaged()/DisposeNative() OUTSIDE the lock, and only then sets Handle = 0 ->
// DeregisterHandle(). A handle can therefore be reused (ABA) by a brand-new wrapper while the old,
// already-disposed wrapper is still parked mid-cleanup. These white-box tests park a wrapper in that
// exact window (via GatedCleanupObject) and prove the late DeregisterHandle of the stale wrapper
// never evicts the live replacement and never raises a DEBUG diagnostic. They use
// a fake, non-owning GfxObject (see GfxHandleDictionaryTestHelpers) so no native memory is touched.
[Collection (HandleDictionaryThreadingCollection.Name)]
public class GfxHandleDictionaryStaleWrapperTests : GfxTest
{
	// --- Address reuse (ABA): a handle freed then re-used for a new native object. The registry
	//     must hand out a fresh wrapper, not the disposed one. ---

	[Fact]
	public void address_reuse_after_dispose_constructs_fresh_wrapper ()
	{
		//Arrange
		var handle = NextHandle ();

		//Act
		var first = HandleDictionary.GetOrAddObject<FakeNativeObject> (
			handle, owns: false, unrefExisting: false,
			(h, o) => new FakeNativeObject (h));
		//Act + Assert
		first.Should().NotBeNull();
		HandleDictionary.GetInstance<FakeNativeObject> (handle, out var fetchedFirst).Should().BeTrue();
		fetchedFirst.Should().BeSameAs(first);

		// Free the handle: public Dispose deregisters it from the registry.
		first.Dispose ();
		first.IsDisposed.Should().BeTrue();
		HandleDictionary.GetInstance<FakeNativeObject> (handle, out _).Should().BeFalse();

		// A new native object reuses the same pointer value: must build a brand-new wrapper.
		var second = HandleDictionary.GetOrAddObject<FakeNativeObject> (
			handle, owns: false, unrefExisting: false,
			(h, o) => new FakeNativeObject (h));

		try {
			second.Should().NotBeNull();
			second.Should().NotBeSameAs(first);
			second.IsDisposed.Should().BeFalse();
			HandleDictionary.GetInstance<FakeNativeObject> (handle, out var fetchedSecond).Should().BeTrue();
			fetchedSecond.Should().BeSameAs(second);
		} finally {
			second.Dispose ();
		}
	}

	// --- Stale wrapper finishing cleanup OUTSIDE the lock must not evict a replacement that took
	//     over the SAME (reused) handle while it was parked mid-cleanup. This pins all three safety
	//     claims in GfxObject.Dispose()'s comment for the "cleanup runs outside the lock" window:
	//       #1 a concurrent GetOrAddObject after the isDisposed CAS sees the disposed wrapper and is
	//          filtered out (GetInstanceNoLocks), so it builds a fresh wrapper;
	//       #3 the stale wrapper's own Handle=0 -> DeregisterHandle is a no-op when the entry now
	//          points to someone else (release), and raises no DEBUG diagnostic
	//          (the deregistering instance is itself already disposed).
	//     Variant below covers claim #2 (RegisterHandle's replacement branch). ---

	[Fact]
	public void stale_wrapper_cleanup_does_not_evict_get_or_add_replacement_for_reused_handle ()
	{
		//Arrange
		SkipOnPlatform (IsBrowser, "WASM is single-threaded; this test requires real OS threads");

		var handle = NextHandle ();

		using var enteredCleanup = new ManualResetEventSlim (false);
		using var releaseCleanup = new ManualResetEventSlim (false);

		//Act
		var first = new GatedCleanupObject (handle, enteredCleanup, releaseCleanup);
		//Act + Assert
		HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var fetchedFirst).Should().BeTrue();
		fetchedFirst.Should().BeSameAs(first);

		GatedCleanupObject second = null;
		try {
			// Public-dispose W1 on another thread: it claims isDisposed under the write lock,
			// releases the lock, then parks in DisposeManaged BEFORE Handle=0 -> DeregisterHandle runs.
			var disposer = RunOnThread (() => first.Dispose ());
			try {
				enteredCleanup.Wait (10_000, TestContext.Current.CancellationToken).Should().BeTrue("W1 never entered the managed-cleanup window.");
				first.IsDisposed.Should().BeTrue();

				// While W1 is parked mid-cleanup, a new native object reuses the handle. Run the
				// construction under a timeout: if cleanup ever regressed to holding the lock,
				// this would block on the lock and we want a deterministic failure, not a suite hang.
				var creator = RunOnThread (() => HandleDictionary.GetOrAddObject<GatedCleanupObject> (
					handle, owns: false, unrefExisting: false, (h, o) => new GatedCleanupObject (h)));
				creator.Wait (10_000).Should().BeTrue("Replacement construction blocked — cleanup may hold the lock.");
				second = creator.Result;

				// GetInstanceNoLocks filtered the disposed W1, so a brand-new wrapper was published.
				second.Should().NotBeNull();
				second.Should().NotBeSameAs(first);
				second.IsDisposed.Should().BeFalse();
				HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var afterReplace).Should().BeTrue();
				afterReplace.Should().BeSameAs(second);
			} finally {
				// Let W1 finish: Handle=0 -> DeregisterHandle(W1) must NOT evict W2 and must NOT throw.
				releaseCleanup.Set ();
				disposer.Wait (10_000).Should().BeTrue("W1 dispose did not complete.");
			}

			// W2 survived the stale wrapper's deregistration and is still the registered instance.
			HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var survivor).Should().BeTrue();
			survivor.Should().BeSameAs(second);
			second.IsDisposed.Should().BeFalse();
		} finally {
			// Dispose the replacement on every path so an assertion failure mid-window cannot leak
			// a live wrapper and have GarbageCleanupFixture mask the real failure.
			second?.Dispose ();
		}

		HandleDictionary.GetInstance<GatedCleanupObject> (handle, out _).Should().BeFalse();
	}

	// --- Same window as above, but the replacement is constructed via a DIRECT constructor (no
	//     GetOrAddObject), so it travels through RegisterHandle. This pins claim #2: RegisterHandle's
	//     replacement branch only disposes an existing entry when it is NOT disposed (line guarded by
	//     !obj.IsDisposed) — a stale disposed W1 is simply overwritten, never recursively disposed,
	//     and W1's later DeregisterHandle still no-ops without evicting W2 or throwing. ---

	[Fact]
	public void stale_wrapper_cleanup_does_not_evict_direct_ctor_replacement_for_reused_handle ()
	{
		//Arrange
		SkipOnPlatform (IsBrowser, "WASM is single-threaded; this test requires real OS threads");

		var handle = NextHandle ();

		using var enteredCleanup = new ManualResetEventSlim (false);
		using var releaseCleanup = new ManualResetEventSlim (false);

		//Act
		var first = new GatedCleanupObject (handle, enteredCleanup, releaseCleanup);
		//Act + Assert
		HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var fetchedFirst).Should().BeTrue();
		fetchedFirst.Should().BeSameAs(first);

		GatedCleanupObject second = null;
		try {
			var disposer = RunOnThread (() => first.Dispose ());
			try {
				enteredCleanup.Wait (10_000, TestContext.Current.CancellationToken).Should().BeTrue("W1 never entered the managed-cleanup window.");
				first.IsDisposed.Should().BeTrue();

				// Direct-construct the replacement: its base ctor RegisterHandle sees the disposed W1
				// entry, skips the dispose-the-old branch (!obj.IsDisposed is false), and overwrites it.
				// Timeout-guarded so a cleanup-holds-the-lock regression fails deterministically.
				var creator = RunOnThread (() => new GatedCleanupObject (handle));
				creator.Wait (10_000).Should().BeTrue("Replacement construction blocked — cleanup may hold the lock.");
				second = creator.Result;

				second.Should().NotBeNull();
				second.Should().NotBeSameAs(first);
				second.IsDisposed.Should().BeFalse();
				HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var afterReplace).Should().BeTrue();
				afterReplace.Should().BeSameAs(second);
			} finally {
				releaseCleanup.Set ();
				disposer.Wait (10_000).Should().BeTrue("W1 dispose did not complete.");
			}

			HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var survivor).Should().BeTrue();
			survivor.Should().BeSameAs(second);
			second.IsDisposed.Should().BeFalse();
		} finally {
			second?.Dispose ();
		}

		HandleDictionary.GetInstance<GatedCleanupObject> (handle, out _).Should().BeFalse();
	}

	// --- Two stale wrappers in flight at once: W1 and W2 are BOTH parked in DisposeManaged (disposed,
	//     lock released, Handle not yet zeroed) for the same reused handle, while a live W3 owns the
	//     registry slot. When the two stale wrappers later run DeregisterHandle — in an order DIFFERENT
	//     from how they were published — neither may evict W3 nor throw. This stresses the "only remove
	//     if the entry still points to THIS instance" guard across overlapping stale deregistrations,
	//     which the single-stale-wrapper tests above do not exercise. ---

	[Fact]
	public void two_stale_wrappers_deregistering_do_not_evict_third_replacement_for_reused_handle ()
	{
		//Arrange
		SkipOnPlatform (IsBrowser, "WASM is single-threaded; this test requires real OS threads");

		var handle = NextHandle ();

		using var entered1 = new ManualResetEventSlim (false);
		using var release1 = new ManualResetEventSlim (false);
		using var entered2 = new ManualResetEventSlim (false);
		using var release2 = new ManualResetEventSlim (false);

		var w1 = new GatedCleanupObject (handle, entered1, release1);
		GatedCleanupObject w2 = null, w3 = null;
		//Act
		ThreadResult disposer1 = null, disposer2 = null;

		//Assert
		try {
			// Park W1 (disposed) in its cleanup window.
			disposer1 = RunOnThread (() => w1.Dispose ());
			entered1.Wait (10_000, TestContext.Current.CancellationToken).Should().BeTrue("W1 never entered the managed-cleanup window.");
			w1.IsDisposed.Should().BeTrue();

			// Overwrite the disposed W1 with W2 (direct ctor -> RegisterHandle overwrite-stale branch),
			// then park W2 (disposed) in ITS cleanup window too. Now two stale wrappers are pending.
			var make2 = RunOnThread (() => new GatedCleanupObject (handle, entered2, release2));
			make2.Wait (10_000).Should().BeTrue("W2 construction blocked — cleanup may hold the lock.");
			w2 = make2.Result;
			w2.Should().NotBeSameAs(w1);
			HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var afterW2).Should().BeTrue();
			afterW2.Should().BeSameAs(w2);

			disposer2 = RunOnThread (() => w2.Dispose ());
			entered2.Wait (10_000, TestContext.Current.CancellationToken).Should().BeTrue("W2 never entered the managed-cleanup window.");
			w2.IsDisposed.Should().BeTrue();

			// Overwrite the disposed W2 with the live W3.
			var make3 = RunOnThread (() => new GatedCleanupObject (handle));
			make3.Wait (10_000).Should().BeTrue("W3 construction blocked — cleanup may hold the lock.");
			w3 = make3.Result;
			w3.Should().NotBeSameAs(w1);
			w3.Should().NotBeSameAs(w2);
			w3.IsDisposed.Should().BeFalse();
			HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var afterW3).Should().BeTrue();
			afterW3.Should().BeSameAs(w3);

			try {
				// Drain the two stale wrappers in an order DIFFERENT from publication (W2 before W1).
				// Each runs Handle=0 -> DeregisterHandle; the entry is the live W3, so both must no-op.
				release2.Set ();
				disposer2.Wait (10_000).Should().BeTrue("W2 dispose did not complete.");
				release1.Set ();
				disposer1.Wait (10_000).Should().BeTrue("W1 dispose did not complete.");
			} finally {
				// Belt-and-braces in case an assertion above threw before the ordered drain.
				release1.Set ();
				release2.Set ();
			}

			// Both stale deregistrations ran; W3 must still be the registered instance.
			HandleDictionary.GetInstance<GatedCleanupObject> (handle, out var survivor).Should().BeTrue();
			survivor.Should().BeSameAs(w3);
			w3.IsDisposed.Should().BeFalse();
		} finally {
			// Unblock anything still parked and make sure all wrappers are drained/disposed so an early
			// assertion failure cannot leak a wrapper and have GarbageCleanupFixture mask the real cause.
			release1.Set ();
			release2.Set ();
			disposer1?.Wait (10_000);
			disposer2?.Wait (10_000);
			w3?.Dispose ();
		}

		HandleDictionary.GetInstance<GatedCleanupObject> (handle, out _).Should().BeFalse();
	}
}
