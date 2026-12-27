using CodeBrix.GraphicsCore.HarfBuzz;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz;

public class HBLanguageNameTests : HBTests
{
	[Fact]
	public void language_of_a_buffer_has_its_name()
	{
		//Arrange
		using var buffer = new Buffer();
		var original = new Language("en_US");

		//Act
		buffer.Language = original;
		var language = buffer.Language;

		//Assert
		language.Name.Should().Be("en-us");
		language.ToString().Should().Be("en-us");
		language.Should().Be(original);
		language.GetHashCode().Should().Be(original.GetHashCode());
	}

	[Fact]
	public void default_language_has_a_name()
	{
		//Act
		var name = Language.Default.Name;

		//Assert
		name.Should().NotBeNullOrEmpty();
		new Language(name).Should().Be(Language.Default);
	}

	[Fact]
	public void name_stays_after_dispose()
	{
		//Arrange
		using var buffer = new Buffer { Language = new Language("de") };
		var language = buffer.Language;

		//Act
		language.Dispose();

		//Assert
		language.Name.Should().Be("de");
	}

	[Fact]
	public void a_buffer_without_a_language_has_no_name()
	{
		//Arrange
		using var buffer = new Buffer();

		//Act
		var name = buffer.Language.Name;

		//Assert
		name.Should().BeNull();
	}
}
