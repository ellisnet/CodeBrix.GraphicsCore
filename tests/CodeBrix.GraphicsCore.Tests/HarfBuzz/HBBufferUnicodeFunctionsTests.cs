using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz;

public class HBBufferUnicodeFunctionsTests : HBTests
{
	[Fact]
	public void disposing_the_returned_functions_does_not_release_those_of_the_buffer()
	{
		//Arrange
		var released = 0;
		var asked = 0;
		var functions = new UnicodeFunctions(UnicodeFunctions.Default);
		functions.SetScriptDelegate((_, _) =>
		{
			asked++;
			return Script.Latin;
		}, () => released++);
		var buffer = new Buffer { UnicodeFunctions = functions };

		//Act
		buffer.UnicodeFunctions.Dispose();
		buffer.UnicodeFunctions.Dispose();
		var releasedByReturned = released;

		//Assert
		// Nothing may use the functions when they are gone already.
		releasedByReturned.Should().Be(0);
		functions.GetScript('a').Should().Be(Script.Latin);
		functions.Dispose();
		released.Should().Be(0);
		buffer.AddUtf8("abc");
		buffer.GuessSegmentProperties();
		Font.Shape(buffer);
		buffer.Length.Should().Be(3);
		asked.Should().BeGreaterThan(1);
		buffer.Dispose();
		released.Should().Be(1);
	}

	[Fact]
	public void the_returned_functions_can_be_disposed_after_the_buffer()
	{
		//Arrange
		var released = 0;
		var functions = new UnicodeFunctions(UnicodeFunctions.Default);
		functions.SetScriptDelegate((_, _) => Script.Latin, () => released++);
		var buffer = new Buffer { UnicodeFunctions = functions };
		var returned = buffer.UnicodeFunctions;

		//Act
		buffer.Dispose();
		returned.Dispose();
		returned.Dispose();

		//Assert
		released.Should().Be(0);
		functions.GetScript(' ').Should().Be(Script.Latin);
		functions.Dispose();
		released.Should().Be(1);
	}

	[Fact]
	public void the_returned_functions_are_those_of_the_buffer()
	{
		//Arrange
		using var functions = new UnicodeFunctions(UnicodeFunctions.Default);
		functions.SetMirroringDelegate((_, unicode) => unicode + 1);
		using var buffer = new Buffer { UnicodeFunctions = functions };

		//Act
		using var returned = buffer.UnicodeFunctions;

		//Assert
		returned.Handle.Should().Be(functions.Handle);
		returned.GetMirroring('a').Should().Be('b');
	}
}
