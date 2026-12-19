using System;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBBufferTests : HBTests
{
	private const string SimpleText = "1234";

	private const string SerializedSimpleText = "[gid25=0+772|gid26=1+772|gid27=2+772|gid28=3+772]";

	[Fact]
	public void should_have_correct_content_type()
	{
		using (var buffer = new Buffer())
		{
			buffer.Direction = Direction.LeftToRight;

			buffer.ContentType.Should().Be(ContentType.Invalid);

			buffer.AddUtf8(SimpleText);

			buffer.ContentType.Should().Be(ContentType.Unicode);

			Font.Shape(buffer);

			buffer.ContentType.Should().Be(ContentType.Glyphs);
		}
	}

	[Fact]
	public void should_have_default_state_after_reset()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8(SimpleText);

			buffer.Reset();

			buffer.ContentType.Should().Be(ContentType.Invalid);

			buffer.Length.Should().Be(0);
		}
	}

	[Fact]
	public void should_clear_contents()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8(SimpleText);

			buffer.GlyphInfos.Length.Should().Be(SimpleText.Length);

			buffer.ClearContents();

			buffer.GlyphInfos.Should().BeEmpty();
		}
	}

	[Fact]
	public void should_add()
	{
		using (var buffer = new Buffer())
		{
			buffer.ContentType = ContentType.Unicode;

			buffer.Add(55, 1337);

			buffer.Length.Should().Be(1);

			buffer.GlyphInfos[0].Codepoint.Should().Be(55u);

			buffer.GlyphInfos[0].Cluster.Should().Be(1337u);
		}
	}

	[Fact]
	public void should_add_utf_by_string()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("A");

			buffer.Length.Should().Be(1);

			buffer.AddUtf16("B");

			buffer.Length.Should().Be(2);

			buffer.AddUtf32("C");

			buffer.Length.Should().Be(3);
		}
	}

	[Fact]
	public void should_add_utf_by_span()
	{
		using (var buffer = new Buffer())
		{
			var bytes = Encoding.UTF8.GetBytes("A").AsSpan();

			buffer.AddUtf8(bytes);

			buffer.Length.Should().Be(1);

			var utf16 = "B".AsSpan();

			buffer.AddUtf16(utf16);

			buffer.Length.Should().Be(2);

			bytes = Encoding.UTF32.GetBytes("C");

			var utf32 = new int[] { bytes[0] };

			buffer.AddUtf32(utf32);

			buffer.Length.Should().Be(3);
		}
	}

	[Fact]
	public void should_throw_invalid_operation_exception_on_add_utf_when_buffer_is_shaped()
	{
		using (var buffer = new Buffer())
		{
			buffer.Direction = Direction.LeftToRight;

			buffer.AddUtf8(SimpleText);

			Font.Shape(buffer);

			FluentActions.Invoking(() => { buffer.AddUtf8("A"); }).Should().ThrowExactly<InvalidOperationException>();
		}
	}

	[Fact]
	public void should_throw_invalid_operation_exception_on_serialize_glyphs_when_buffer_is_empty()
	{
		using (var buffer = new Buffer())
		{
			FluentActions.Invoking(() => { buffer.SerializeGlyphs(); }).Should().ThrowExactly<InvalidOperationException>();
		}
	}

	[Fact]
	public void should_throw_invalid_operation_exception_on_serialize_glyphs_when_buffer_is_un_shaped()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("A");

			FluentActions.Invoking(() => { buffer.SerializeGlyphs(); }).Should().ThrowExactly<InvalidOperationException>();
		}
	}

	[Fact]
	public void should_serialize_glyphs()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf16(SimpleText);

			buffer.GuessSegmentProperties();

			Font.Shape(buffer);

			var serializedGlyphs = buffer.SerializeGlyphs();

			serializedGlyphs.Should().Be(SerializedSimpleText);
		}
	}

	[Fact]
	public void should_reverse()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("12");

			buffer.Reverse();

			buffer.GlyphInfos[0].Codepoint.Should().Be(50u);
			buffer.GlyphInfos[0].Cluster.Should().Be(1u);

			buffer.GlyphInfos[1].Codepoint.Should().Be(49u);
			buffer.GlyphInfos[1].Cluster.Should().Be(0u);
		}
	}

	[Fact]
	public void should_reverse_clusters()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("12");

			buffer.ReverseClusters();

			buffer.GlyphInfos[0].Codepoint.Should().Be(50u);
			buffer.GlyphInfos[0].Cluster.Should().Be(1u);

			buffer.GlyphInfos[1].Codepoint.Should().Be(49u);
			buffer.GlyphInfos[1].Cluster.Should().Be(0u);
		}
	}

	[Fact]
	public void should_reverse_range()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("123");

			buffer.ReverseRange(0, 2);

			buffer.GlyphInfos[0].Codepoint.Should().Be(50u);
			buffer.GlyphInfos[0].Cluster.Should().Be(1u);

			buffer.GlyphInfos[1].Codepoint.Should().Be(49u);
			buffer.GlyphInfos[1].Cluster.Should().Be(0u);

			buffer.GlyphInfos[2].Codepoint.Should().Be(51u);
			buffer.GlyphInfos[2].Cluster.Should().Be(2u);
		}
	}

	[Fact]
	public void should_append_buffer()
	{
		using (var buffer = new Buffer())
		using (var source = new Buffer())
		{
			buffer.ContentType = ContentType.Unicode;

			source.AddUtf8("123");

			buffer.Append(source, 0, source.Length);
		}
	}

	[Fact]
	public void should_normalize()
	{
		using (var buffer = new Buffer())
		{
			buffer.Direction = Direction.LeftToRight;

			buffer.AddUtf16("Â̶");

			Font.Shape(buffer);

			buffer.NormalizeGlyphs();

			buffer.GlyphPositions[0].XOffset.Should().Be(0);
			buffer.GlyphPositions[0].YOffset.Should().Be(0);
			buffer.GlyphPositions[1].XOffset.Should().Be(-1135);
			buffer.GlyphPositions[1].YOffset.Should().Be(0);
		}
	}

	[Fact]
	public void should_throw_invalid_operation_exception_on_deserialize_glyphs_when_buffer_is_non_empty()
	{
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("A");

			FluentActions.Invoking(() => { buffer.DeserializeGlyphs(SerializedSimpleText); }).Should().ThrowExactly<InvalidOperationException>();
		}
	}

	[Fact]
	public void should_deserialize_glyphs()
	{
		using (var buffer = new Buffer())
		{
			buffer.DeserializeGlyphs(SerializedSimpleText);

			buffer.Length.Should().Be(SimpleText.Length);

			buffer.GlyphInfos[0].Cluster.Should().Be(0u);
			buffer.GlyphInfos[0].Codepoint.Should().Be(25u);

			buffer.GlyphInfos[1].Cluster.Should().Be(1u);
			buffer.GlyphInfos[1].Codepoint.Should().Be(26u);

			buffer.GlyphInfos[2].Cluster.Should().Be(2u);
			buffer.GlyphInfos[2].Codepoint.Should().Be(27u);

			buffer.GlyphInfos[3].Cluster.Should().Be(3u);
			buffer.GlyphInfos[3].Codepoint.Should().Be(28u);
		}
	}

	[Fact]
	public void should_round_trip_json_glyph_serialization()
	{
		//Arrange
		string json;
		//Act
		using (var source = new Buffer())
		{
			source.AddUtf8(SimpleText);
			source.GuessSegmentProperties();
			Font.Shape(source);
			json = source.SerializeGlyphs(Font, SerializeFormat.Json, SerializeFlag.Default);
		}

		//Assert
		using (var destination = new Buffer())
		{
			destination.DeserializeGlyphs(json, Font, SerializeFormat.Json);
			destination.Length.Should().Be(SimpleText.Length);
		}
	}
}
