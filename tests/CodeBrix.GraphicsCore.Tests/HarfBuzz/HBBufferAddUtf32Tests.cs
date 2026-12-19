using System;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBBufferAddUtf32Tests : HBTests
{
	public static TheoryData<string> Utf32Strings => new TheoryData<string>
	{
		"",
		"Hello, World!",
		"line1\nline2\ttabbed",
		"日本語のテキスト",
		"e\u0301a\u0300",
		"a😀b",
		"Hi 日本 🎉 café!",
		"\ud800",
		"\udc00",
		new string('x', 5000),
		LongMixed(),
	};

	private static string LongMixed()
	{
		var text = new StringBuilder();
		for (var i = 0; i < 400; i++)
			text.Append("The quick brown fox — 素早い狐 🦊 café ");
		return text.ToString();
	}

	[Theory]
	[MemberData(nameof(Utf32Strings))]
	public void add_utf32_string_matches_byte_array_path(string text)
	{
		//Arrange
		var expected = AddViaBytes(text);
		//Act
		var actual = AddViaString(text);

		//Assert
		actual.Codepoints.Should().Equal(expected.Codepoints);
		actual.Clusters.Should().Equal(expected.Clusters);
	}

	[Theory]
	[MemberData(nameof(Utf32Strings))]
	public void add_utf32_string_shapes_identically(string text)
	{
		//Arrange
		var expected = ShapeViaBytes(text);
		//Act
		var actual = ShapeViaString(text);

		//Assert
		actual.Codepoints.Should().Equal(expected.Codepoints);
		actual.Clusters.Should().Equal(expected.Clusters);
		actual.XAdvances.Should().Equal(expected.XAdvances);
		actual.YAdvances.Should().Equal(expected.YAdvances);
	}

	[Fact]
	public void null_string_throws_argument_null_exception()
	{
		//Act
		using var buffer = new Buffer();

		//Assert
		FluentActions.Invoking(() => buffer.AddUtf32((string)null)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void real_string_produces_expected_glyph_infos()
	{
		//Act
		var result = AddViaString("a😀b");

		//Assert
		result.Codepoints.Should().Equal(new uint[] { 'a', 0x1f600, 'b' });
		result.Clusters.Should().Equal(new uint[] { 0, 1, 2 });
	}

	private static BufferResult AddViaString(string text)
	{
		using var buffer = new Buffer();
		buffer.AddUtf32(text);
		return Snapshot(buffer);
	}

	private static BufferResult AddViaBytes(string text)
	{
		using var buffer = new Buffer();
		buffer.AddUtf32(Encoding.UTF32.GetBytes(text));
		return Snapshot(buffer);
	}

	private ShapeResult ShapeViaString(string text)
	{
		using var buffer = new Buffer();
		buffer.AddUtf32(text);
		return Shape(buffer);
	}

	private ShapeResult ShapeViaBytes(string text)
	{
		using var buffer = new Buffer();
		buffer.AddUtf32(Encoding.UTF32.GetBytes(text));
		return Shape(buffer);
	}

	private static BufferResult Snapshot(Buffer buffer)
	{
		var infos = buffer.GlyphInfos;
		var result = new BufferResult
		{
			Codepoints = new uint[infos.Length],
			Clusters = new uint[infos.Length],
		};
		for (var i = 0; i < infos.Length; i++)
		{
			result.Codepoints[i] = infos[i].Codepoint;
			result.Clusters[i] = infos[i].Cluster;
		}
		return result;
	}

	private ShapeResult Shape(Buffer buffer)
	{
		buffer.GuessSegmentProperties();
		Font.Shape(buffer);

		var infos = buffer.GlyphInfos;
		var positions = buffer.GlyphPositions;
		var result = new ShapeResult
		{
			Codepoints = new uint[infos.Length],
			Clusters = new uint[infos.Length],
			XAdvances = new int[positions.Length],
			YAdvances = new int[positions.Length],
		};
		for (var i = 0; i < infos.Length; i++)
		{
			result.Codepoints[i] = infos[i].Codepoint;
			result.Clusters[i] = infos[i].Cluster;
		}
		for (var i = 0; i < positions.Length; i++)
		{
			result.XAdvances[i] = positions[i].XAdvance;
			result.YAdvances[i] = positions[i].YAdvance;
		}
		return result;
	}

	private class BufferResult
	{
		public uint[] Codepoints;
		public uint[] Clusters;
	}

	private class ShapeResult : BufferResult
	{
		public int[] XAdvances;
		public int[] YAdvances;
	}
}
