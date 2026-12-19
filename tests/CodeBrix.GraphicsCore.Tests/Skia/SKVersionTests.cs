using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKVersionTests : SKTest
{
	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void native_library_is_compatible()
		=> SkiaSharpVersion.CheckNativeLibraryCompatible().Should().BeTrue();

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void native_version_is_not_zero()
	{
		//Act
		var native = SkiaSharpVersion.Native;
		//Assert
		native.Should().NotBeNull();
		(native > new System.Version(0, 0)).Should().BeTrue();
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void native_minimum_matches_native_version()
	{
		//Arrange
		var native = SkiaSharpVersion.Native;
		//Act
		var minimum = SkiaSharpVersion.NativeMinimum;

		//Assert
		// The native library major version should match what C# expects
		native.Major.Should().Be(minimum.Major);
	}
}
