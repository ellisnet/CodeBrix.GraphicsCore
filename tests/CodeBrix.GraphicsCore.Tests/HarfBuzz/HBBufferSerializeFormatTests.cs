using System;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.HarfBuzz;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz;

public class HBBufferSerializeFormatTests : HBTests
{
	[Theory]
	[InlineData(SerializeFormat.Invalid)]
	[InlineData((SerializeFormat)12345)]
	public async Task serializing_with_an_unknown_format_throws(SerializeFormat format)
	{
		//Act
		var act = () => WithinTime(buffer => buffer.SerializeGlyphs(Font, format, SerializeFlag.Default));

		//Assert
		(await act.Should().ThrowExactlyAsync<ArgumentException>()).Which.ParamName.Should().Be("format");
	}

	[Theory]
	[InlineData(SerializeFormat.Text)]
	[InlineData(SerializeFormat.Json)]
	public async Task serializing_past_the_end_stops_at_the_end(SerializeFormat format)
	{
		//Act
		var whole = await WithinTime(buffer => buffer.SerializeGlyphs(0, 3, Font, format, SerializeFlag.Default));
		var past = await WithinTime(buffer => buffer.SerializeGlyphs(0, 100, Font, format, SerializeFlag.Default));
		var none = await WithinTime(buffer => buffer.SerializeGlyphs(50, 100, Font, format, SerializeFlag.Default));

		//Assert
		whole.Should().NotBeEmpty();
		past.Should().Be(whole);
		none.Should().BeEmpty();
	}

	// A call that never returns keeps its thread, but not the test.
	private static Task<string> WithinTime(Func<Buffer, string> serialize) =>
		Task.Run(() =>
		{
			using var buffer = new Buffer();
			buffer.AddUtf8("abc");
			buffer.GuessSegmentProperties();
			Font.Shape(buffer);
			return serialize(buffer);
		}, TestContext.Current.CancellationToken).WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
}
