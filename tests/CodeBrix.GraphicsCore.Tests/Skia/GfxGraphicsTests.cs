using System.Collections.Generic;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxGraphicsTests : GfxTest
{
	public GfxGraphicsTests()
	{
		GfxGraphics.Init();
	}

	[Fact]
	public unsafe void get_font_cache_limit_is_not_zero()
	{
		//Act
		var limit = GfxGraphics.GetFontCacheLimit();

		//Assert
		limit.Should().NotBe(0);
	}

	[Fact]
	public unsafe void get_font_cache_limit_updates_and_returns_previous()
	{
		//Act
		var limit = GfxGraphics.GetFontCacheLimit();
		//Act + Assert
		limit.Should().NotBe(0);

		var oldLimit = GfxGraphics.SetFontCacheLimit(limit + 1);
		oldLimit.Should().Be(limit);

		var newLimit = GfxGraphics.SetFontCacheLimit(limit);
		newLimit.Should().Be(limit + 1);
	}

	[Fact]
	public unsafe void get_memory_dump()
	{
		//Arrange
		using var dump = new TextWriterDump(true, true);

		//Act
		GfxGraphics.DumpMemoryStatistics(dump);

		//Assert
		dump.Lines.Should().NotBeEmpty();
	}

	private sealed class TextWriterDump : GfxTraceMemoryDump
	{
		public TextWriterDump(bool detailedDump, bool dumpWrappedObjects)
			: base(detailedDump, dumpWrappedObjects)
		{
		}

		public List<string> Lines { get; } = new List<string>();

		protected internal override void OnDumpNumericValue(string dumpName, string valueName, string units, ulong value) =>
			Lines.Add($"{dumpName}.{valueName} = {value} {units}");

		protected internal override void OnDumpStringValue(string dumpName, string valueName, string value) =>
			Lines.Add($"{dumpName}.{valueName} = '{value}'");
	}
}
