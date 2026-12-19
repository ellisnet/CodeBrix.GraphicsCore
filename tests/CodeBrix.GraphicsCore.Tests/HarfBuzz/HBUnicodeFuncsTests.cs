using System;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBUnicodeFuncsTests : HBTests
{
	[Fact]
	public void should_be_immutable()
	{
		using (var unicodeFuncs = UnicodeFunctions.Default)
		{
			unicodeFuncs.IsImmutable.Should().BeTrue();
		}
	}

	[Fact]
	public void should_get_script()
	{
		using (var unicodeFuncs = UnicodeFunctions.Default)
		{
			var script = unicodeFuncs.GetScript('A');

			script.Should().Be(Script.Latin);
		}
	}

	[Fact]
	public void should_get_combining_class()
	{
		using (var unicodeFuncs = UnicodeFunctions.Default)
		{
			var combiningClass = unicodeFuncs.GetCombiningClass('A');

			combiningClass.Should().Be(UnicodeCombiningClass.NotReordered);
		}
	}

	[Fact]
	public void should_get_general_category()
	{
		using (var unicodeFuncs = UnicodeFunctions.Default)
		{
			var generalCategory = unicodeFuncs.GetGeneralCategory('A');

			generalCategory.Should().Be(UnicodeGeneralCategory.UppercaseLetter);
		}
	}

	[Fact]
	public void empty_unicode_functions_are_exactly_the_same_instance()
	{
		//Arrange
		var emptyUnicodeFunctions1 = UnicodeFunctions.Empty;
		//Act
		var emptyUnicodeFunctions2 = UnicodeFunctions.Empty;

		//Assert
		emptyUnicodeFunctions2.Should().Be(emptyUnicodeFunctions1);
		emptyUnicodeFunctions2.Handle.Should().Be(emptyUnicodeFunctions1.Handle);
		emptyUnicodeFunctions2.Should().BeSameAs(emptyUnicodeFunctions1);
	}

	[Fact]
	public void empty_unicode_functions_are_not_disposed()
	{
		//Arrange
		var emptyUnicodeFunctions = UnicodeFunctions.Empty;
		//Act
		emptyUnicodeFunctions.Dispose();

		//Assert
		emptyUnicodeFunctions.IsDisposed().Should().BeFalse();
		emptyUnicodeFunctions.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Fact]
	public void should_create_unicode_functions_from_parent()
	{
		using (var unicodeFunctions = new UnicodeFunctions(UnicodeFunctions.Default))
		{
			unicodeFunctions.Parent.Should().NotBeNull();
		}
	}

	[Fact]
	public void should_set_combining_class_delegate()
	{
		using (var unicodeFunctions = new UnicodeFunctions(UnicodeFunctions.Default))
		{
			unicodeFunctions.SetCombiningClassDelegate((f, u) => UnicodeCombiningClass.Above);

			unicodeFunctions.GetCombiningClass(0).Should().Be(UnicodeCombiningClass.Above);
		}
	}

	[Fact]
	public void should_set_general_category_delegate()
	{
		using (var unicodeFunctions = new UnicodeFunctions(UnicodeFunctions.Default))
		{
			unicodeFunctions.SetGeneralCategoryDelegate((f, u) => UnicodeGeneralCategory.Control);

			unicodeFunctions.GetGeneralCategory(0).Should().Be(UnicodeGeneralCategory.Control);
		}
	}

	[Fact]
	public void should_set_mirroring_delegate()
	{
		using (var unicodeFunctions = new UnicodeFunctions(UnicodeFunctions.Default))
		{
			unicodeFunctions.SetMirroringDelegate((f, u) => 1337);

			unicodeFunctions.GetMirroring(0).Should().Be(1337);
		}
	}

	[Fact]
	public void should_set_compose_delegate()
	{
		using (var unicodeFunctions = new UnicodeFunctions(UnicodeFunctions.Default))
		{
			unicodeFunctions.SetComposeDelegate((UnicodeFunctions f, uint a, uint b, out uint ab) =>
			{
				ab = 1337;
				return true;
			});

			unicodeFunctions.TryCompose(1, 2, out var composed).Should().BeTrue();

			composed.Should().Be(1337);
		}
	}

	[Fact]
	public void should_set_decompose_delegate()
	{
		using (var unicodeFunctions = new UnicodeFunctions(UnicodeFunctions.Default))
		{
			unicodeFunctions.SetDecomposeDelegate((UnicodeFunctions f, uint ab, out uint a, out uint b) =>
			{
				a = 1337;
				b = 7331;
				return true;
			});

			unicodeFunctions.TryDecompose(0, out var first, out var second).Should().BeTrue();

			first.Should().Be(1337);
			second.Should().Be(7331);
		}
	}

	[Fact]
	public void false_returning_compose_and_decompose_delegates_should_return_false()
	{
		using (var unicodeFunctions = new UnicodeFunctions(UnicodeFunctions.Empty))
		{
			unicodeFunctions.SetComposeDelegate((UnicodeFunctions f, uint a, uint b, out uint ab) =>
			{
				ab = 0;
				return false;
			});
			unicodeFunctions.SetDecomposeDelegate((UnicodeFunctions f, uint ab, out uint a, out uint b) =>
			{
				a = 0;
				b = 0;
				return false;
			});

			unicodeFunctions.TryCompose('A', 0x0301, out _).Should().BeFalse();
			unicodeFunctions.TryDecompose(0x00C1, out _, out _).Should().BeFalse();
		}
	}
}
