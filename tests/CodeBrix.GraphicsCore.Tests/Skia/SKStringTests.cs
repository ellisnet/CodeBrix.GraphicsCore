using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKStringTests : SKTest
{
	[Fact]
	public void string_is_marshaled_correctly ()
	{
		using (var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "SpiderSymbol.ttf")))
		{
			typeface.FamilyName.Should().Be("SpiderSymbol");
		}
	}
}
