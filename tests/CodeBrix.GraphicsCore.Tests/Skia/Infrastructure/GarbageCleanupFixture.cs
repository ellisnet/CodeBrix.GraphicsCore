using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

[assembly: AssemblyFixture(typeof(CodeBrix.GraphicsCore.Tests.Skia.GarbageCleanupFixture))]

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GarbageCleanupFixture : IDisposable
{
	public GarbageCleanupFixture()
	{
	}

	public void Dispose()
	{
		GC.Collect();
		GC.WaitForPendingFinalizers();

		var staticObjects = HandleDictionary.instances.Values
			.Select(o => o.Target)
			.Where(o => !IsExpectedToBeDead(o))
			.Cast<GfxObject>()
			.ToList();
		var staticChildren = staticObjects
			.SelectMany(o => o.OwnedObjects.Values)
			.ToList();

		// make sure nothing is alive
		var aliveObjects = HandleDictionary.instances.Values
			.Select(o => o.Target)
			.Where(o => IsExpectedToBeDead(o))
			.Cast<GfxObject>()
			.ToList();
		foreach (var o in staticChildren)
			aliveObjects.Remove(o);
#if DEBUG
		foreach (var o in aliveObjects)
			Console.WriteLine($"Found an alive object {o} that was created at: {HandleDictionary.stackTraces[o.Handle]}");
#endif
		aliveObjects.Should().BeEmpty();

#if DEBUG
		// make sure all the exceptions are accounted for
		var exceptions = HandleDictionary.exceptions
			.ToList();
		exceptions.Should().BeEmpty();

		// make sure all the GCHandles are freed
		var gcHandles = GCHandleProxy.allocatedHandles.Values
			.Select(o => o.Target)
			.ToList();
		gcHandles.Should().BeEmpty();
#endif
	}

	private bool IsExpectedToBeDead(object instance)
	{
		if (instance == null)
			return false;

		var skobject = instance.Should().BeAssignableTo<GfxObject>().Which;

		// Dispose-protected singleton wrappers are marked with IgnorePublicDispose = true
		// and live for the process lifetime.
		if (skobject.IgnorePublicDispose)
			return false;

		return true;
	}
}
