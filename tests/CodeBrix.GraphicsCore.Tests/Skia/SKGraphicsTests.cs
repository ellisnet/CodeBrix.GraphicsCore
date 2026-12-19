using System.Collections.Generic;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKGraphicsTests : SKTest
{
	public SKGraphicsTests()
	{
		SKGraphics.Init();
	}

	[Fact]
	public unsafe void get_font_cache_limit_is_not_zero()
	{
		//Act
		var limit = SKGraphics.GetFontCacheLimit();

		//Assert
		limit.Should().NotBe(0);
	}

	[Fact]
	public unsafe void get_font_cache_limit_updates_and_returns_previous()
	{
		//Act
		var limit = SKGraphics.GetFontCacheLimit();
		//Act + Assert
		limit.Should().NotBe(0);

		var oldLimit = SKGraphics.SetFontCacheLimit(limit + 1);
		oldLimit.Should().Be(limit);

		var newLimit = SKGraphics.SetFontCacheLimit(limit);
		newLimit.Should().Be(limit + 1);
	}

	[Fact]
	public unsafe void get_memory_dump()
	{
		//Arrange
		using var dump = new TextWriterDump(true, true);

		//Act
		SKGraphics.DumpMemoryStatistics(dump);

		//Assert
		dump.Lines.Should().NotBeEmpty();
	}

	private sealed class TextWriterDump : SKTraceMemoryDump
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
