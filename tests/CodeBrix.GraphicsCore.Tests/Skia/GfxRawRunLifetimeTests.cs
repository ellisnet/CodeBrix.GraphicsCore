using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// A run that <see cref="GfxTextBlobBuilder" /> hands out as a struct has pointers into the memory of the builder and
/// nothing else. The builder must not be collected while the application may still fill the run.
/// </summary>
public sealed class GfxRawRunLifetimeTests
{
	private const int Count = 200;

	[Fact]
	public void builder_of_a_raw_run_stays_until_it_makes_the_blob()
	{
		//Arrange
		using var font = new GfxFont { Size = 20 };

		//Act
		var (run, reference) = HandOut(font);
		Collect();
		Fill(run);
		var bounds = BuildAndLetGo(reference);
		Collect();

		//Assert
		bounds.Should().Be(ExpectedBounds(font));
		reference.IsAlive.Should().BeFalse("nothing needs it after the blob");
	}

	[Fact]
	public void builder_that_was_disposed_is_collected()
	{
		//Arrange
		using var font = new GfxFont { Size = 20 };

		//Act
		var (_, reference) = HandOut(font);
		Dispose(reference);
		Collect();

		//Assert
		reference.IsAlive.Should().BeFalse();
	}

	// Each of them takes the builder's memory without the application having a struct, or with an object that keeps it.
	[Fact]
	public void builder_without_a_raw_run_is_collected_as_before()
	{
		//Arrange
		using var font = new GfxFont { Size = 20 };

		//Act
		var reference = AddRunOnly(font);
		Collect();

		//Assert
		reference.IsAlive.Should().BeFalse();
	}

	[Fact]
	public void builder_is_kept_again_for_the_next_blob()
	{
		//Arrange
		using var font = new GfxFont { Size = 20 };
		var (first, reference) = HandOut(font);
		Fill(first);
		BuildAndLetGo(reference, keep: true, out var kept);

		//Act
		var run = Allocate(kept, font);
		kept = null;
		Collect();
		Fill(run);
		var bounds = BuildAndLetGo(reference);
		Collect();

		//Assert
		bounds.Should().Be(ExpectedBounds(font));
		reference.IsAlive.Should().BeFalse();
	}

	[Fact]
	public void every_kind_of_raw_run_keeps_the_builder()
	{
		//Arrange
		using var font = new GfxFont { Size = 20 };
		var kinds = new Dictionary<string, Action<GfxTextBlobBuilder>>
		{
			["run"] = builder => builder.AllocateRawRun(font, 5, 0, 0),
			["text run"] = builder => builder.AllocateRawTextRun(font, 5, 0, 0, 5),
			["horizontal"] = builder => builder.AllocateRawHorizontalRun(font, 5, 0),
			["horizontal text"] = builder => builder.AllocateRawHorizontalTextRun(font, 5, 0, 5),
			["positioned"] = builder => builder.AllocateRawPositionedRun(font, 5),
			["positioned text"] = builder => builder.AllocateRawPositionedTextRun(font, 5, 5),
			["rotation and scale"] = builder => builder.AllocateRawRotationScaleRun(font, 5),
			["rotation and scale text"] = builder => builder.AllocateRawRotationScaleTextRun(font, 5, 5),
		};

		//Act
		var references = kinds.ToDictionary(kind => kind.Key, kind => Make(kind.Value));
		Collect();

		//Assert
		references.Where(reference => !reference.Value.IsAlive).Select(reference => reference.Key).Should().BeEmpty();
		foreach (var reference in references.Values)
			Dispose(reference);
	}

	// No local of the test itself may hold a builder: the compiler can keep one alive longer than it is used.
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static (GfxRawRunBuffer<float> Run, WeakReference Builder) HandOut(GfxFont font)
	{
		var builder = new GfxTextBlobBuilder();
		return (Allocate(builder, font), new WeakReference(builder));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static GfxRawRunBuffer<float> Allocate(GfxTextBlobBuilder builder, GfxFont font) =>
		builder.AllocateRawHorizontalRun(font, Count, 30);

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static WeakReference Make(Action<GfxTextBlobBuilder> allocate)
	{
		var builder = new GfxTextBlobBuilder();
		allocate(builder);
		return new WeakReference(builder);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static WeakReference AddRunOnly(GfxFont font)
	{
		var builder = new GfxTextBlobBuilder();
		builder.AddHorizontalRun(new ushort[5], font, new float[5], 30);
		builder.AllocateHorizontalRun(font, 5, 30).SetGlyphs(new ushort[5]);
		return new WeakReference(builder);
	}

	private static void Fill(GfxRawRunBuffer<float> run)
	{
		for (var i = 0; i < Count; i++)
		{
			run.Glyphs[i] = (ushort)(i % 50 + 1);
			run.Positions[i] = i * 12;
		}
	}

	private static GfxRect BuildAndLetGo(WeakReference reference) =>
		BuildAndLetGo(reference, keep: false, out _);

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static GfxRect BuildAndLetGo(WeakReference reference, bool keep, out GfxTextBlobBuilder kept)
	{
		var builder = (GfxTextBlobBuilder)reference.Target;
		builder.Should().NotBeNull("the run is not built yet");
		using var blob = builder.Build();
		kept = keep ? builder : null;
		return blob.Bounds;
	}

	private static GfxRect ExpectedBounds(GfxFont font)
	{
		using var builder = new GfxTextBlobBuilder();
		builder.AddHorizontalRun(
			Enumerable.Range(0, Count).Select(i => (ushort)(i % 50 + 1)).ToArray(), font,
			Enumerable.Range(0, Count).Select(i => i * 12f).ToArray(), 30);
		using var blob = builder.Build();
		return blob.Bounds;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Dispose(WeakReference reference) =>
		((GfxTextBlobBuilder)reference.Target).Dispose();

	private static void Collect()
	{
		for (var i = 0; i < 3; i++)
		{
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}
}
