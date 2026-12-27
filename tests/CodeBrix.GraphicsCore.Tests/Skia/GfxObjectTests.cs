using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxObjectTests : GfxTest
{
	[Fact]
	public void can_instantiate_abstract_classes_with_implementation()
	{
		//Arrange
		var handle = GetNextPtr();

		//Act
		var obj = GfxObject.GetOrAddObject<AbstractObject>(handle, (h, o) => new ConcreteObject(h, o));

		//Assert
		obj.Should().NotBeNull();
		obj.Should().BeOfType<ConcreteObject>();
	}

	private abstract class AbstractObject : GfxObject
	{
		public AbstractObject(IntPtr handle, bool owns)
			: base(handle, owns)
		{
		}
	}

	private class ConcreteObject : AbstractObject
	{
		public ConcreteObject(IntPtr handle, bool owns)
			: base(handle, owns)
		{
		}
	}

	[Fact]
	public void same_handle_returns_same_reference_and_releases_object()
	{
		//Arrange
		SkipOnMono();

		var handle = GetNextPtr();
		TestConstruction(handle);

		//Act
		CollectGarbage();

		//Assert
		// there should be nothing if the GC ran
		GfxObject.GetInstance<LifecycleObject>(handle, out var inst).Should().BeFalse();
		inst.Should().BeNull();

		static void TestConstruction(IntPtr h)
		{
			// make sure there is nothing
			GfxObject.GetInstance(h, out LifecycleObject i).Should().BeFalse();
			i.Should().BeNull();

			// get/create the object
			var first = LifecycleObject.GetObject(h);

			// get the same one
			GfxObject.GetInstance(h, out i).Should().BeTrue();
			i.Should().NotBeNull();

			// compare
			i.Should().BeSameAs(first);

			// get/create the object
			var second = LifecycleObject.GetObject(h);

			// compare
			second.Should().BeSameAs(first);
		}
	}

	[Fact]
	public void objects_with_the_same_handle_but_do_not_own_their_handles_are_created_and_collected_correctly()
	{
		//Arrange
		SkipOnMono();

		var handle = GetNextPtr();

		Construct(handle);

		//Act
		CollectGarbage();

		//Assert
		// they should be gone
		GfxObject.GetInstance<LifecycleObject>(handle, out _).Should().BeFalse();

		static void Construct(IntPtr handle)
		{
			// create two objects with the same handle
			var inst1 = new LifecycleObject(handle, false);
			var inst2 = new LifecycleObject(handle, false);

			// they should never be the same
			inst2.Should().NotBeSameAs(inst1);
		}
	}

	[Fact]
	public void objects_with_the_same_handle_but_do_not_own_their_handles_are_created_and_disposed_correctly()
	{
		//Arrange
		var handle = GetNextPtr();

		var inst = Construct(handle);

		//Act
		CollectGarbage();

		//Assert
		// the second object is still alive
		GfxObject.GetInstance<LifecycleObject>(handle, out var obj).Should().BeTrue();
		obj.Value.Should().Be(2);
		obj.Should().BeSameAs(inst);

		static LifecycleObject Construct(IntPtr handle)
		{
			// create two objects
			var inst1 = new LifecycleObject(handle, false) { Value = 1 };
			var inst2 = new LifecycleObject(handle, false) { Value = 2 };

			// make sure thy are different and the first is disposed
			inst2.Should().NotBeSameAs(inst1);
			inst1.DestroyedManaged.Should().BeTrue();

			// because the object does not own the handle, the native is untouched
			inst1.DestroyedNative.Should().BeFalse();

			return inst2;
		}
	}

	[Fact]
	public void objects_with_the_same_handle_and_own_their_handles_throw_in_debug_builds_but_not_release()
	{
		//Arrange
		var handle = GetNextPtr();

		//Act
		var inst1 = new LifecycleObject(handle, true) { Value = 1 };

		//Assert
#if DEBUG
		var ex = FluentActions.Invoking(() => new LifecycleObject(handle, true) { Value = 2 }).Should().ThrowExactly<InvalidOperationException>().Which;
		ex.Message.Should().Contain($"H: {handle.ToString("x")} ");
#else
		var inst2 = new LifecycleObject(handle, true) { Value = 2 };
		inst1.DestroyedNative.Should().BeTrue();

		inst1.Dispose();
		inst2.Dispose();
#endif
	}

	[Fact]
	public void dispose_invalidates_object()
	{
		//Arrange
		var handle = GetNextPtr();

		//Act
		var obj = LifecycleObject.GetObject(handle);

		//Act + Assert
		obj.Handle.Should().Be(handle);
		obj.DestroyedNative.Should().BeFalse();

		obj.Dispose();

		obj.Handle.Should().Be(IntPtr.Zero);
		obj.DestroyedNative.Should().BeTrue();
	}

	[Fact]
	public void dispose_does_not_invalidate_object_if_it_is_not_owned()
	{
		//Arrange
		var handle = GetNextPtr();

		//Act
		var obj = LifecycleObject.GetObject(handle, false);

		//Act + Assert
		obj.DestroyedNative.Should().BeFalse();

		obj.Dispose();

		obj.DestroyedNative.Should().BeFalse();
	}

	[Fact]
	public void exceptions_thrown_in_the_constructor_fail_gracefully()
	{
		//Act + Assert
		BrokenObject broken = null;
		try
		{
			broken = new BrokenObject();
		}
		catch (Exception)
		{
		}
		finally
		{
			broken?.Dispose();
			broken = null;
		}

		// trigger the finalizer
		CollectGarbage();
	}

	private class LifecycleObject : GfxObject
	{
		public bool DestroyedNative = false;
		public bool DestroyedManaged = false;

		public LifecycleObject(IntPtr handle, bool owns)
			: base(handle, owns)
		{
		}

		public object Value { get; set; }

		protected override void DisposeNative()
		{
			DestroyedNative = true;
		}

		protected override void DisposeManaged()
		{
			DestroyedManaged = true;
		}

		public static LifecycleObject GetObject(IntPtr handle, bool owns = true) =>
			GetOrAddObject(handle, owns, (h, o) => new LifecycleObject(h, o));

		public static LifecycleObject GetProtectedObject(IntPtr handle, bool owns = true) =>
			GetOrAddDisposeProtectedObject(handle, owns, unrefExisting: false, (h, o) => new LifecycleObject(h, o));
	}

	private class BrokenObject : GfxObject
	{
		public BrokenObject()
			: base(broken_native_method(), true)
		{
		}

		private static IntPtr broken_native_method()
		{
			throw new Exception("BREAK!");
		}
	}

	[Fact]
	public void ensure_concurrency_results_in_correct_deregistration()
	{
		//Arrange
		var handle = GetNextPtr();

		//Act
		var obj = new ImmediateRecreationObject(handle, true);
		//Act + Assert
		obj.NewInstance.Should().BeNull();
		(HandleDictionary.instances[handle]?.Target).Should().Be(obj);

		obj.Dispose();
		GfxObject.GetInstance<ImmediateRecreationObject>(handle, out _).Should().BeTrue();

		var newObj = obj.NewInstance;

		var weakReference = HandleDictionary.instances[handle];
		weakReference.IsAlive.Should().BeTrue();
		weakReference.Target.Should().NotBe(obj);
		weakReference.Target.Should().Be(newObj);

		newObj.Dispose();
		GfxObject.GetInstance<ImmediateRecreationObject>(handle, out _).Should().BeFalse();
	}

	private class ImmediateRecreationObject : GfxObject
	{
		public ImmediateRecreationObject(IntPtr handle, bool shouldRecreate)
			: base(handle, true)
		{
			ShouldRecreate = shouldRecreate;
		}

		public bool ShouldRecreate { get; }

		public ImmediateRecreationObject NewInstance { get; private set; }

		protected override void DisposeNative()
		{
			base.DisposeNative();

			if (ShouldRecreate)
				NewInstance = new ImmediateRecreationObject(Handle, false);
		}
	}

	[Fact]
	public void prevent_public_disposal_on_live_wrapper_does_not_throw()
	{
		//Arrange
		// Happy path: promoting a live (non-disposed) wrapper must never trip the
		// DEBUG state guard. This locks in "no false positives".
		var handle = GetNextPtr();
		var obj = new LifecycleObject(handle, true);

		//Act
		obj.PreventPublicDisposal();

		//Act + Assert
		obj.IgnorePublicDispose.Should().BeTrue();
		obj.IsDisposed.Should().BeFalse();

		// Dispose-protected wrappers no-op on public Dispose(), so tear down internally.
		obj.DisposeInternal();
	}

	[Fact]
	public void get_or_add_dispose_protected_on_live_existing_instance_returns_same_instance_without_throwing()
	{
		//Arrange
		// Real promotion path (not the internal method in isolation): an already-registered,
		// live wrapper is fetched again as dispose-protected. GetInstanceNoLocks finds it
		// live and PreventPublicDisposal promotes the SAME instance under the HD lock — the
		// state guard must not trip. This covers the production GetOrAddDisposeProtectedObject
		// flow that the singleton accessors use.
		var handle = GetNextPtr();
		var original = new LifecycleObject(handle, true);

		//Act
		var promoted = LifecycleObject.GetProtectedObject(handle);

		//Act + Assert
		promoted.Should().BeSameAs(original);
		promoted.IgnorePublicDispose.Should().BeTrue();
		promoted.IsDisposed.Should().BeFalse();

		promoted.DisposeInternal();
	}

	[Fact]
	public void prevent_public_disposal_on_disposed_wrapper_throws()
	{
		//Arrange
#if DEBUG
		// GetInstanceNoLocks filters disposed wrappers before they can be promoted, so
		// under correct locking PreventPublicDisposal only ever sees a live wrapper.
		// Observing a disposed wrapper here is the promote/dispose race symptom (the HD
		// lock contract was violated) and must throw. This is the deterministic check
		// that proves the guard has teeth.
		var handle = GetNextPtr();
		var obj = new LifecycleObject(handle, true);

		//Act
		// Normal public dispose (not protected → proceeds and claims disposal).
		obj.Dispose();
		//Assert
		obj.IsDisposed.Should().BeTrue();

		FluentActions.Invoking(() => obj.PreventPublicDisposal()).Should().ThrowExactly<InvalidOperationException>();

		// The symmetric "mirror" guard inside Dispose() (throwing when IgnorePublicDispose
		// is observed set after the in-lock disposal claim) only fires under a genuine
		// concurrent race: nothing overridable runs between the lock release and that
		// re-check, so it cannot be forced deterministically without a test seam. It is
		// defense-in-depth for the same footgun this test exercises from the promote side.
#else
		Assert.Skip("PreventPublicDisposal state guard is only active in DEBUG builds.");
#endif
	}

	[Fact]
	public void managed_objects_are_disposed_before_native()
	{
		//Arrange
		var parent1 = ParentChildWorld.GetParent("Root");
		var child1 = parent1.Child;

		parent1.Dispose();

		var unownedParent = ParentChildWorld.DisposeUnownedManagedParent;
		var unownedChild =  ParentChildWorld.DisposeUnownedManagedChild;

		var managedParent = ParentChildWorld.DisposeManagedParent;
		var managedChild = ParentChildWorld.DisposeManagedChild;

		var nativeParent = ParentChildWorld.DisposeNativeParent;
		//Act
		var nativeChild = ParentChildWorld.DisposeNativeChild;

		//Act + Assert
		child1.IsDisposed.Should().BeTrue();
		parent1.IsDisposed.Should().BeTrue();

		unownedParent.State.Should().Be("DisposeUnownedManaged");
		unownedChild.State.Should().Be("DisposeUnownedManaged");

		managedParent.State.Should().Be("DisposeUnownedManaged");
		managedChild.State.Should().Be("DisposeUnownedManaged");

		nativeParent.State.Should().Be("DisposeUnownedManaged");
		nativeChild.State.Should().Be("DisposeUnownedManaged");

		unownedParent.Dispose();
		managedParent.Dispose();
		nativeParent.Dispose();
	}

	private static class ParentChildWorld
	{
		public static readonly IntPtr ParentHandle = GetNextPtr();
		public static readonly IntPtr ChildHandle = GetNextPtr();

		public static ParentObject GetParent(string state) =>
			GfxObject.GetOrAddObject(ParentHandle, (h, o) => new ParentObject(state, h, o));

		public static ParentObject DisposeManagedParent;
		public static ChildObject DisposeManagedChild;

		public static ParentObject DisposeNativeParent;
		public static ChildObject DisposeNativeChild;

		public static ParentObject DisposeUnownedManagedParent;
		public static ChildObject DisposeUnownedManagedChild;
	}

	private class ParentObject : GfxObject
	{
		public ParentObject(string state, IntPtr handle, bool owns)
			: base(handle, owns)
		{
			State = state;
		}

		public ChildObject Child =>
			OwnedBy(GetOrAddObject(ParentChildWorld.ChildHandle, false, (h, o) => new ChildObject(State, h, o)), this);

		public string State { get; }

		protected override void DisposeUnownedManaged()
		{
			base.DisposeUnownedManaged();

			if (State == "Root")
			{
				ParentChildWorld.DisposeUnownedManagedParent = ParentChildWorld.GetParent("DisposeUnownedManaged");
				ParentChildWorld.DisposeUnownedManagedChild = ParentChildWorld.DisposeUnownedManagedParent.Child;
			}
		}

		protected override void DisposeManaged()
		{
			base.DisposeManaged();

			if (State == "Root")
			{
				ParentChildWorld.DisposeManagedParent = ParentChildWorld.GetParent("DisposeManaged");
				ParentChildWorld.DisposeManagedChild = ParentChildWorld.DisposeManagedParent.Child;
			}
		}

		protected override void DisposeNative()
		{
			base.DisposeNative();

			if (State == "Root")
			{
				ParentChildWorld.DisposeNativeParent = ParentChildWorld.GetParent("DisposeNative");
				ParentChildWorld.DisposeNativeChild = ParentChildWorld.DisposeNativeParent.Child;
			}
		}

		public override string ToString() =>
			$"Parent: {State}";
	}

	private class ChildObject : GfxObject
	{
		public ChildObject(string state, IntPtr handle, bool owns)
			: base(handle, owns)
		{
			State = state;
		}

		public string State { get; }

		public override string ToString() =>
			$"Child: {State}";
	}
}
