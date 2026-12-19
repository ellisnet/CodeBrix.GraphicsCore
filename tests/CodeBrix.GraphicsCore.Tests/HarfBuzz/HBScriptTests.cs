using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBScriptTests : HBTests
{
	public static TheoryData<Script, string> UpdatedScripts => new TheoryData<Script, string> {
		{ Script.Elymaic, "Elym" },
		{ Script.Nandinagari, "Nand" },
		{ Script.NyiakengPuachueHmong, "Hmnp" },
		{ Script.Wancho, "Wcho" },
		{ Script.Chorasmian, "Chrs" },
		{ Script.DivesAkuru, "Diak" },
		{ Script.KhitanSmallScript, "Kits" },
		{ Script.Yezidi, "Yezi" },
		{ Script.CyproMinoan, "Cpmn" },
		{ Script.OldUyghur, "Ougr" },
		{ Script.Tangsa, "Tnsa" },
		{ Script.Toto, "Toto" },
		{ Script.Vithkuqi, "Vith" },
		{ Script.Math, "Zmth" },
		{ Script.Kawi, "Kawi" },
		{ Script.NagMundari, "Nagm" },
		{ Script.Garay, "Gara" },
		{ Script.GurungKhema, "Gukh" },
		{ Script.KiratRai, "Krai" },
		{ Script.OlOnal, "Onao" },
		{ Script.Sunuwar, "Sunu" },
		{ Script.Todhri, "Todr" },
		{ Script.TuluTigalari, "Tutg" },
		{ Script.BeriaErfe, "Berf" },
		{ Script.Sidetic, "Sidt" },
		{ Script.TaiYo, "Tayo" },
		{ Script.TolongSiki, "Tols" },
		{ Script.Jurchen, "Jurc" },
		{ Script.ProtoCuneiform, "Pcun" },
		{ Script.Seal, "Seal" },
	};

	[Theory]
	[MemberData(nameof(UpdatedScripts))]
	public void updated_scripts_match_native_tags(Script script, string tag)
	{
		//Assert
		((uint)script).Should().Be((uint)Tag.Parse(tag));
		script.ToString().Should().Be(tag);
		Script.Parse(tag).Should().Be(script);
		Script.TryParse(tag, out var parsed).Should().BeTrue();
		parsed.Should().Be(script);
	}

	[Fact]
	public void should_create_script_from_string()
	{
		//Act
		var script = Script.Parse("Latn");

		//Assert
		script.Should().Be(Script.Latin);
	}

	[Fact]
	public void equal_scripts_are_equal()
		=> Script.Latin.Should().Be(Script.Latin);

	[Fact]
	public void different_scripts_are_unequal()
		=> Script.Arabic.Should().NotBe(Script.Latin);

	[Fact]
	public void ensure_script_survives_to_string_round_trip()
	{
		//Arrange
		var script = Script.Parse("Latn");
		var str = script.ToString();
		//Act
		var newScript = Script.Parse(str);

		//Assert
		str.Should().Be("Latn");
		newScript.Should().Be(script);
	}

	[InlineData("")]
	[InlineData(null)]
	[Theory]
	public void invalid_string_is_invalid_script(string script)
		=> Script.Parse(script).Should().Be(Script.Invalid);

	[InlineData("x")]
	[InlineData("x123")]
	[Theory]
	public void unknown_string_is_unknown_script(string script)
		=> Script.Parse(script).Should().Be(Script.Unknown);

	[InlineData("wWyZ")]
	[Theory]
	public void weird_string_is_not_unknown_script(string script)
		=> Script.Parse(script).Should().NotBe(Script.Unknown);

	[InlineData("arab")]
	[InlineData("Arab")]
	[InlineData("ARAB")]
	[InlineData("Arabic")]
	[Theory]
	public void script_parsing_is_correct(string script)
		=> Script.Parse(script).Should().Be(Script.Arabic);

	[InlineData(0x61426344, "aBcDeF")]
	[InlineData(0x61426344, "aBcDe")]
	[InlineData(0x61426344, "aBcD")]
	[InlineData(0x61426320, "aBc")]
	[InlineData(0x61422020, "aB")]
	[InlineData(0x61202020, "a")]
	[Theory]
	public void tag_parsing_is_correct(uint expectedTag, string tag)
		=> Tag.Parse(tag).Should().Be((Tag)expectedTag);

	[InlineData("")]
	[InlineData(null)]
	[Theory]
	public void tag_parsing_of_invalid_tags_is_none(string tag)
		=> Tag.Parse(tag).Should().Be(Tag.None);
}
