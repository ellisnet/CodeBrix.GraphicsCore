using System;
using System.Linq;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz;

/// <summary>
/// Delegates of the application that throw while HarfBuzz calls them. No exception may reach the native code: that ends
/// the process, the test process as well. It goes to the trace.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public sealed class HBCallbackFailureTests : HBTests, IDisposable
{
	private readonly TraceRecorder trace = new TraceRecorder();

	public void Dispose() =>
		trace.Dispose();

	[Fact]
	public void face_whose_table_delegate_throws_has_no_tables()
	{
		//Arrange
		using var face = new Face((_, _) => throw new NotImplementedException());

		//Act
		using var table = face.ReferenceTable(Tag.Parse("head"));
		using var font = new Font(face);
		using var buffer = Shape(font);

		//Assert
		table.Length.Should().Be(0);
		face.UnitsPerEm.Should().Be(1000);
		face.GlyphCount.Should().Be(0);
		buffer.GlyphInfos.Should().HaveCount(3).And.OnlyContain(info => info.Codepoint == 0);
		AssertTrace(nameof(GetTableDelegate));
	}

	[Fact]
	public void font_functions_that_throw_find_nothing()
	{
		//Arrange
		using var functions = new FontFunctions();
		functions.SetHorizontalFontExtentsDelegate((Font _, object _, out FontExtents _) => throw new NotImplementedException());
		functions.SetVerticalFontExtentsDelegate((Font _, object _, out FontExtents _) => throw new NotImplementedException());
		functions.SetNominalGlyphDelegate((Font _, object _, uint _, out uint _) => throw new NotImplementedException());
		functions.SetVariationGlyphDelegate((Font _, object _, uint _, uint _, out uint _) => throw new NotImplementedException());
		functions.SetHorizontalGlyphAdvanceDelegate((_, _, _) => throw new NotImplementedException());
		functions.SetVerticalGlyphAdvanceDelegate((_, _, _) => throw new NotImplementedException());
		functions.SetHorizontalGlyphOriginDelegate((Font _, object _, uint _, out int _, out int _) => throw new NotImplementedException());
		functions.SetVerticalGlyphOriginDelegate((Font _, object _, uint _, out int _, out int _) => throw new NotImplementedException());
		functions.SetHorizontalGlyphKerningDelegate((_, _, _, _) => throw new NotImplementedException());
		functions.SetGlyphExtentsDelegate((Font _, object _, uint _, out GlyphExtents _) => throw new NotImplementedException());
		functions.SetGlyphContourPointDelegate((Font _, object _, uint _, uint _, out int _, out int _) => throw new NotImplementedException());
		functions.SetGlyphNameDelegate((Font _, object _, uint _, out string _) => throw new NotImplementedException());
		functions.SetGlyphFromNameDelegate((Font _, object _, string _, out uint _) => throw new NotImplementedException());
		using var font = new Font(Font);
		font.SetFontFunctions(functions);

		//Act + Assert
		font.TryGetHorizontalFontExtents(out var extents).Should().BeFalse();
		extents.Should().Be(default(FontExtents));
		font.TryGetVerticalFontExtents(out _).Should().BeFalse();
		font.TryGetNominalGlyph('A', out var glyph).Should().BeFalse();
		glyph.Should().Be(0);
		font.TryGetVariationGlyph('A', 0xFE00, out _).Should().BeFalse();
		font.GetHorizontalGlyphAdvance(49).Should().Be(0);
		font.GetVerticalGlyphAdvance(49).Should().Be(0);
		font.TryGetHorizontalGlyphOrigin(49, out var x, out var y).Should().BeFalse();
		(x, y).Should().Be((0, 0));
		font.TryGetVerticalGlyphOrigin(49, out _, out _).Should().BeFalse();
		font.GetHorizontalGlyphKerning(49, 50).Should().Be(0);
		// HarfBuzz measures the outline then.
		font.TryGetGlyphExtents(49, out var glyphExtents).Should().BeTrue();
		Font.TryGetGlyphExtents(49, out var expected).Should().BeTrue();
		glyphExtents.Width.Should().BeCloseTo(expected.Width, 2);
		font.TryGetGlyphContourPoint(49, 0, out _, out _).Should().BeFalse();
		font.TryGetGlyphName(49, out _).Should().BeFalse();
		font.TryGetGlyphFromName("A", out _).Should().BeFalse();

		trace.Lines.Should().HaveCount(13);
		for (var i = 0; i < 5; i++)
			font.TryGetNominalGlyph('A', out _).Should().BeFalse();
		trace.Lines.Should().HaveCount(13);
	}

	[Theory]
	[InlineData(Direction.LeftToRight)]
	[InlineData(Direction.TopToBottom)]
	public void shaping_with_functions_that_throw_gives_glyphs_without_an_advance(Direction direction)
	{
		//Arrange
		using var functions = new FontFunctions();
		functions.SetNominalGlyphsDelegate((_, _, _, _, _) => throw new NotImplementedException());
		GlyphAdvancesDelegate advances = (_, _, _, _, result) =>
		{
			result.Fill(1234);
			throw new NotImplementedException();
		};
		functions.SetHorizontalGlyphAdvancesDelegate(advances);
		functions.SetVerticalGlyphAdvancesDelegate(advances);
		using var font = new Font(Font);
		font.SetFontFunctions(functions);

		//Act
		using var buffer = Shape(font, direction);
		var asked = direction == Direction.LeftToRight ? font.GetHorizontalGlyphAdvances(new uint[] { 1, 2 }) : font.GetVerticalGlyphAdvances(new uint[] { 1, 2 });

		//Assert
		buffer.GlyphInfos.Should().HaveCount(3);
		buffer.GlyphPositions.Should().OnlyContain(position => position.XAdvance == 0 && position.YAdvance == 0);
		asked.Should().Equal(0, 0);
		trace.Lines.Should().HaveCount(2);
	}

	[Fact]
	public void unicode_functions_that_throw_answer_like_functions_that_are_not_set()
	{
		//Arrange
		using var functions = new UnicodeFunctions(UnicodeFunctions.Default);
		functions.SetCombiningClassDelegate((_, _) => throw new NotImplementedException());
		functions.SetGeneralCategoryDelegate((_, _) => throw new NotImplementedException());
		functions.SetMirroringDelegate((_, _) => throw new NotImplementedException());
		functions.SetScriptDelegate((_, _) => throw new NotImplementedException());
		functions.SetComposeDelegate((UnicodeFunctions _, uint _, uint _, out uint _) => throw new NotImplementedException());
		functions.SetDecomposeDelegate((UnicodeFunctions _, uint _, out uint _, out uint _) => throw new NotImplementedException());
		var empty = UnicodeFunctions.Empty;

		//Act + Assert
		functions.GetCombiningClass(0x301).Should().Be(empty.GetCombiningClass(0x301));
		functions.GetGeneralCategory('A').Should().Be(empty.GetGeneralCategory('A'));
		functions.GetMirroring('(').Should().Be(empty.GetMirroring('('));
		functions.GetScript('A').Should().Be(empty.GetScript('A'));
		functions.TryCompose('A', 0x301, out _).Should().BeFalse();
		functions.TryDecompose(0xC1, out _, out _).Should().BeFalse();
		trace.Lines.Should().HaveCount(6);

		using var buffer = new Buffer { UnicodeFunctions = functions };
		buffer.AddUtf8("(A\u0301)");
		buffer.GuessSegmentProperties();
		Font.Shape(buffer);
		buffer.GlyphInfos.Should().NotBeEmpty();
		trace.Lines.Should().HaveCount(6);
	}

	[Fact]
	public void release_delegates_that_throw_are_called_once()
	{
		//Arrange
		var calls = 0;
		ReleaseDelegate release = () =>
		{
			calls++;
			throw new NotImplementedException();
		};

		//Act
		using (new Blob(IntPtr.Zero, 0, MemoryMode.ReadOnly, release))
		using (new Face((_, _) => null, release))
		using (var functions = new FontFunctions())
		using (var font = new Font(Font))
		{
			functions.SetNominalGlyphDelegate((Font _, object _, uint _, out uint glyph) => (glyph = 0) == 0, release);
			font.SetFontFunctions(functions, null, release);
		}

		//Assert
		calls.Should().Be(4);
		trace.Lines.Should().HaveCount(4).And.OnlyContain(line => line.StartsWith("CodeBrix.GraphicsCore: an exception in ReleaseDelegate,"));
	}

	private static Buffer Shape(Font font, Direction direction = Direction.LeftToRight)
	{
		var buffer = new Buffer();
		buffer.AddUtf8("abc");
		buffer.GuessSegmentProperties();
		buffer.Direction = direction;
		font.Shape(buffer);
		return buffer;
	}

	private void AssertTrace(string callback)
	{
		trace.Lines.Should().ContainSingle();
		trace.Lines[0].Should().StartWith($"CodeBrix.GraphicsCore: an exception in {callback},").And.Contain(nameof(NotImplementedException));

		// An ordinary call on this thread works.
		using var buffer = Shape(Font);
		buffer.GlyphInfos.Select(info => info.Codepoint).Should().NotContain(0u);
	}
}
