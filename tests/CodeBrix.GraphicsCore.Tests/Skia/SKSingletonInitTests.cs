using System;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.Loader;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

// Serialized: SameColorSpaceCreatedDifferentWaysAreTheSameObject asserts the EXACT native refcount
// of the process-wide srgb-linear singleton, which any parallel test creating/decoding into
// srgb-linear would transiently perturb. Running in the DisableParallelization phase removes that
// interference. The remaining identity/flag/cold-start tests here are race-immune and microsecond-fast,
// so serializing the whole (small) class costs nothing meaningful.
[Collection (HandleDictionaryThreadingCollection.Name)]
public class SKSingletonInitTests : SKTest
{
	// --- Singleton identity + dispose-protected flag ---

	[Fact]
	public void sk_color_space_srgb_returns_same_instance_and_is_dispose_protected()
	{
		//Arrange
		var a = SKColorSpace.CreateSrgb();
		//Act
		var b = SKColorSpace.CreateSrgb();
		//Assert
		b.Should().BeSameAs(a);
		a.IgnorePublicDispose.Should().BeTrue();
	}

	[Fact]
	public void sk_color_space_srgb_linear_returns_same_instance_and_is_dispose_protected()
	{
		//Arrange
		var a = SKColorSpace.CreateSrgbLinear();
		//Act
		var b = SKColorSpace.CreateSrgbLinear();
		//Assert
		b.Should().BeSameAs(a);
		a.IgnorePublicDispose.Should().BeTrue();
	}

	[Fact]
	public void same_color_space_created_different_ways_are_the_same_object()
	{
		//Arrange
		// Drain pending finalizers first so a srgb-linear holder created during the earlier parallel
		// phase cannot decrement the native refcount below baseline mid-test. Combined with the
		// serialized collection (no concurrent test increments), the count is then deterministic.
		CollectGarbage();

		//Act
		// get the first instance of the sRGB Linear and capture the steady-state refcount
		var colorspace1 = SKColorSpace.CreateSrgbLinear();
		//Act + Assert
		colorspace1.IgnorePublicDispose.Should().BeTrue();
		var baselineRefCount = colorspace1.GetReferenceCount();

		// create a new one with the same parameters, which will return the same instance
		var colorspace2 = SKColorSpace.CreateRgb(SKColorSpaceTransferFn.Linear, SKColorSpaceXyz.Srgb);
		colorspace2.IgnorePublicDispose.Should().BeTrue();
		colorspace2.Should().BeSameAs(colorspace1);
		colorspace1.GetReferenceCount().Should().Be(baselineRefCount);
		colorspace2.GetReferenceCount().Should().Be(baselineRefCount);

		// create a different one manually, which will return a new instance
		var colorspace3 = SKColorSpace.CreateRgb(
			new SKColorSpaceTransferFn { A = 0.6f, B = 0.5f, C = 0.4f, D = 0.3f, E = 0.2f, F = 0.1f },
			SKColorSpaceXyz.Identity);
		colorspace3.Should().NotBeSameAs(colorspace1);
		colorspace1.GetReferenceCount().Should().Be(baselineRefCount);
		colorspace2.GetReferenceCount().Should().Be(baselineRefCount);

		colorspace3.Dispose();
		colorspace3.IsDisposed.Should().BeTrue();
		colorspace1.GetReferenceCount().Should().Be(baselineRefCount);

		colorspace2.Dispose();
		colorspace2.IsDisposed.Should().BeFalse();
		colorspace1.GetReferenceCount().Should().Be(baselineRefCount);

		colorspace1.Dispose();
		colorspace1.IsDisposed.Should().BeFalse();
		colorspace1.GetReferenceCount().Should().Be(baselineRefCount);
	}

	[Fact]
	public void sk_data_empty_returns_same_instance_and_is_dispose_protected()
	{
		//Arrange
		var a = SKData.Empty;
		//Act
		var b = SKData.Empty;
		//Assert
		b.Should().BeSameAs(a);
		a.IgnorePublicDispose.Should().BeTrue();
	}

	[Fact]
	public void sk_font_manager_default_returns_same_instance_and_is_dispose_protected()
	{
		//Arrange
		var a = SKFontManager.Default;
		//Act
		var b = SKFontManager.Default;
		//Assert
		b.Should().BeSameAs(a);
		a.IgnorePublicDispose.Should().BeTrue();
	}

	[Fact]
	public void sk_typeface_default_returns_same_instance_and_is_dispose_protected()
	{
		//Arrange
		var a = SKTypeface.Default;
		//Act
		var b = SKTypeface.Default;
		//Assert
		b.Should().BeSameAs(a);
		a.IgnorePublicDispose.Should().BeTrue();
	}

	[Fact]
	public void sk_typeface_empty_returns_same_instance_and_is_dispose_protected()
	{
		//Arrange
		var a = SKTypeface.Empty;
		//Act
		var b = SKTypeface.Empty;
		//Assert
		b.Should().BeSameAs(a);
		a.IgnorePublicDispose.Should().BeTrue();
	}

	[Fact]
	public void sk_blender_for_mode_returns_same_instance_and_is_dispose_protected()
	{
		//Arrange
		var a = SKBlender.CreateBlendMode(SKBlendMode.SrcOver);
		//Act
		var b = SKBlender.CreateBlendMode(SKBlendMode.SrcOver);
		//Assert
		b.Should().BeSameAs(a);
		a.IgnorePublicDispose.Should().BeTrue();
	}

	[Fact]
	public void sk_font_style_statics_are_dispose_protected()
	{
		//Assert
		SKFontStyle.Normal.IgnorePublicDispose.Should().BeTrue();
		SKFontStyle.Bold.IgnorePublicDispose.Should().BeTrue();
		SKFontStyle.Italic.IgnorePublicDispose.Should().BeTrue();
		SKFontStyle.BoldItalic.IgnorePublicDispose.Should().BeTrue();
	}

	// --- Dispose() is a no-op on dispose-protected wrappers ---

	[Fact]
	public void dispose_on_dispose_protected_singleton_is_no_op()
	{
		//Arrange
		var srgb = SKColorSpace.CreateSrgb();
		var handleBefore = srgb.Handle;

		//Act
		srgb.Dispose();

		//Assert
		srgb.IsDisposed.Should().BeFalse();
		SKColorSpace.CreateSrgb().Handle.Should().Be(handleBefore);
		SKColorSpace.CreateSrgb().Should().BeSameAs(srgb);
	}

	// --- SKTypeface.CreateDefault never returns null even on a cold backing field ---

	[Fact]
	public void sk_typeface_create_default_is_not_null()
	{
		// Regression net for an earlier draft of this PR where CreateDefault
		// returned the (now lazy-initialized) `empty` backing field on match
		// failure rather than the Empty property — so the call could observe
		// null if Empty hadn't been accessed yet.
		SKTypeface.CreateDefault().Should().NotBeNull();
	}

	// --- SKPaint construction touches the DefaultFont lazy initializer ---

	[Fact]
	public void sk_paint_construction_does_not_throw()
	{
		//Act
		// Smoke test: exercises the SKPaint -> DefaultFont path. The factory
		// inside DefaultFont's LazyInitializer references SKTypeface.Default,
		// SKFont.DefaultSize, SKFont.DefaultScaleX, SKFont.DefaultSkewX —
		// any compile-time typo in those identifiers would fail to build,
		// any runtime cycle would throw here.
		using var paint = new SKPaint();
		//Assert
		paint.Should().NotBeNull();
	}

	// --- #3817 cold-start cctor cycle (best-effort) ---

	// When SKFontManager.Default is the FIRST SkiaSharp managed type touched
	// in a freshly loaded SkiaSharp assembly, the pre-fix cctor chain
	// (SKFontManager -> SKObject base -> SKTypeface) re-entered
	// SKFontManager.Default while its cctor was still running, leaving
	// defaultManager null and throwing TypeInitializationException out of
	// the chain.
	//
	// This test exercises the path via an isolated AssemblyLoadContext so
	// SkiaSharp's cctors run from cold. The result is reliable against the
	// fix that landed in this PR; if a future refactor re-introduces a
	// similar cycle, that runtime would land here and throw.
	//
	// Caveat: cctor ordering inside the isolated assembly depends on the
	// runtime's choice of which dependent cctor to trigger first. We
	// minimize that by accessing SKFontManager.Default *via reflection*
	// and not touching any other SkiaSharp type from inside the ALC.
	[Fact]
	public void issue3817_sk_font_manager_default_does_not_throw_from_cold_start()
	{
		//Arrange
		SkipOnPlatform(IsBrowser || IsAndroid || IsIOS || IsMacCatalyst, "AssemblyDependencyResolver is not supported on this platform (browser WASM, Android, iOS, Mac Catalyst); cold-start ALC isolation is a desktop-only technique.");

		//Act
		var alc = new IsolatedSkiaSharpLoadContext(typeof(SKFontManager).Assembly);
		//Assert
		try
		{
			var asm = alc.LoadFromAssemblyName(typeof(SKFontManager).Assembly.GetName());
			var fmType = asm.GetType(typeof(SKFontManager).FullName, throwOnError: true);
			var defaultProp = fmType.GetProperty(nameof(SKFontManager.Default), BindingFlags.Public | BindingFlags.Static);
			defaultProp.Should().NotBeNull();

			object value;
			try
			{
				value = defaultProp.GetValue(null);
			}
			catch (TargetInvocationException ex)
			{
				// Surface the real cold-start failure (the Issue #3817 cctor
				// cycle) with its original stack intact, rather than throw
				// ex.InnerException; which resets the stack and NREs when
				// InnerException is null.
				ExceptionDispatchInfo.Capture(ex.InnerException ?? ex).Throw();
				throw; // unreachable; satisfies definite-assignment of value
			}

			value.Should().NotBeNull();
		}
		finally
		{
			alc.Unload();
		}
	}

	private sealed class IsolatedSkiaSharpLoadContext : AssemblyLoadContext
	{
		private readonly AssemblyDependencyResolver _resolver;

		public IsolatedSkiaSharpLoadContext(Assembly hostAssembly)
			: base("CodeBrix.GraphicsCore.Skia.Issue3817", isCollectible: true)
		{
			_resolver = new AssemblyDependencyResolver(hostAssembly.Location);
		}

		protected override Assembly Load(AssemblyName assemblyName)
		{
			var path = _resolver.ResolveAssemblyToPath(assemblyName);
			return path != null ? LoadFromAssemblyPath(path) : null;
		}

		protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
		{
			var path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
			return path != null ? LoadUnmanagedDllFromPath(path) : IntPtr.Zero;
		}
	}
}
