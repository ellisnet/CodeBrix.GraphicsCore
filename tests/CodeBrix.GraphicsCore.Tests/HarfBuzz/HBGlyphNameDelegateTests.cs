using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz;

public class HBGlyphNameDelegateTests : HBTests
{
	// HarfBuzz closes a name with a zero, so one byte of the buffer is not for the name.
	private const int LongestName = Font.NameBufferLength - 1;

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(63)]
	[InlineData(64)]
	[InlineData(65)]
	[InlineData(LongestName)]
	[InlineData(LongestName + 1)]
	[InlineData(5000)]
	public void glyph_name_delegate_gives_the_whole_name_that_fits(int length)
	{
		//Arrange
		var name = Letters(length);
		using var font = NamedFont(name);

		//Act
		var found = font.TryGetGlyphName(1, out var actual);

		//Assert
		found.Should().BeTrue();
		actual.Should().Be(name[..Math.Min(length, LongestName)]);
		font.GlyphToString(1).Should().Be(actual);
	}

	[Theory]
	[InlineData(0, 0, "")]
	[InlineData(1, 1, "")]
	[InlineData(3, 1, "")]
	[InlineData(3, 2, "a")]
	[InlineData(3, 3, "ab")]
	[InlineData(3, 4, "abc")]
	[InlineData(3, 9, "abc")]
	[InlineData(65, 64, null)]
	[InlineData(65, 65, null)]
	[InlineData(65, 66, null)]
	public unsafe void glyph_name_delegate_writes_only_into_the_memory_of_the_caller(int length, int size, string expected)
	{
		//Arrange
		const byte Untouched = 0xAA;
		var name = Letters(length);
		expected ??= name[..Math.Min(length, size - 1)];
		using var font = NamedFont(name);
		var memory = new byte[512];
		memory.AsSpan().Fill(Untouched);

		//Act
		bool found;
		fixed (byte* start = memory)
			found = HarfBuzzApi.hb_font_get_glyph_name(font.Handle, 1, start, (uint)size);

		//Assert
		found.Should().BeTrue();
		if (size > 0)
			Encoding.UTF8.GetString(MemoryMarshal.CreateReadOnlySpanFromNullTerminated((byte*)Marshal.UnsafeAddrOfPinnedArrayElement(memory, 0))).Should().Be(expected);
		memory.Skip(size).Should().OnlyContain(value => value == Untouched);
	}

	[Fact]
	public void glyph_name_is_not_cut_within_a_character()
	{
		//Arrange
		var start = Letters(LongestName - 1);
		using var font = NamedFont(start + "é");

		//Act
		font.TryGetGlyphName(1, out var name);

		//Assert
		name.Should().Be(start);
	}

	[Fact]
	public void glyph_name_delegate_can_give_no_name()
	{
		//Arrange
		using var font = NamedFont(null);

		//Act
		var found = font.TryGetGlyphName(1, out var name);

		//Assert
		found.Should().BeTrue();
		name.Should().BeEmpty();
	}

	[Theory]
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(2)]
	[InlineData(63)]
	[InlineData(64)]
	[InlineData(65)]
	[InlineData(5000)]
	public void glyph_from_name_delegate_gets_the_whole_name(int length)
	{
		//Arrange
		var name = Letters(length);
		string received = null;
		using var font = new Font(Font);
		using var functions = new FontFunctions();
		functions.SetGlyphFromNameDelegate((Font _, object _, string n, out uint glyph) =>
		{
			received = n;
			glyph = 42;
			return true;
		});
		font.SetFontFunctions(functions);

		//Act
		var found = font.TryGetGlyphFromName(name, out var actual);
		var receivedByName = received;
		received = null;
		font.TryGetGlyphFromString(name, out _);

		//Assert
		found.Should().BeTrue();
		actual.Should().Be(42);
		receivedByName.Should().Be(name);
		received.Should().Be(name);
	}

	[Fact]
	public void names_can_have_letters_outside_of_ascii()
	{
		Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows passes text to HarfBuzz in the code page of the system.");

		//Arrange
		const string Name = "Šamaš-𒀭";
		string received = null;
		using var font = new Font(Font);
		using var functions = new FontFunctions();
		functions.SetGlyphNameDelegate((Font _, object _, uint _, out string n) =>
		{
			n = Name;
			return true;
		});
		functions.SetGlyphFromNameDelegate((Font _, object _, string n, out uint glyph) =>
		{
			received = n;
			glyph = 42;
			return true;
		});
		font.SetFontFunctions(functions);

		//Act
		font.TryGetGlyphName(1, out var name);
		font.TryGetGlyphFromName(Name, out _);

		//Assert
		name.Should().Be(Name);
		received.Should().Be(Name);
	}

	[Fact]
	public void serialized_glyphs_have_the_names_of_the_delegate()
	{
		//Arrange
		using var font = NamedFont("Alpha");
		using var buffer = new Buffer();
		buffer.AddUtf8("ab");
		buffer.GuessSegmentProperties();
		font.Shape(buffer);

		//Act
		var text = buffer.SerializeGlyphs(font, SerializeFormat.Text, SerializeFlag.NoClusters | SerializeFlag.NoPositions);

		//Assert
		text.Should().Be("[Alpha|Alpha]");
	}

	private static string Letters(int length) =>
		string.Create(length, 0, (letters, _) =>
		{
			for (var i = 0; i < letters.Length; i++)
				letters[i] = (char)('a' + i % 26);
		});

	private static Font NamedFont(string name)
	{
		var font = new Font(Font);
		using var functions = new FontFunctions();
		functions.SetGlyphNameDelegate((Font _, object _, uint _, out string n) =>
		{
			n = name;
			return true;
		});
		font.SetFontFunctions(functions);
		return font;
	}
}
