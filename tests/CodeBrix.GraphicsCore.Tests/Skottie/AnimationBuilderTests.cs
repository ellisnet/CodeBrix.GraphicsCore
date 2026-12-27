using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skia.Resources;
using CodeBrix.GraphicsCore.Skia.SceneGraph;
using CodeBrix.GraphicsCore.Skottie;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class AnimationBuilderTests : GfxTest
{
	public static TheoryData<string> DefaultLottieFiles =>
		AnimationTests.DefaultLottieFiles;

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void default_builder_is_the_same_as_default_create(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var data = GfxData.Create(path);
		var directAnimation = Animation.Create(data);

		//Act
		var builderAnimation = Animation.CreateBuilder().Build(data);
		//Assert
		builderAnimation.Should().NotBeNull();
		builderAnimation.Handle.Should().NotBe(IntPtr.Zero);
	
		builderAnimation.Duration.Should().Be(directAnimation.Duration);
		builderAnimation.Fps.Should().Be(directAnimation.Fps);
		builderAnimation.InPoint.Should().Be(directAnimation.InPoint);
		builderAnimation.OutPoint.Should().Be(directAnimation.OutPoint);
		builderAnimation.Version.Should().Be(directAnimation.Version);
		builderAnimation.Size.Should().Be(directAnimation.Size);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void default_builder_has_stats(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var data = GfxData.Create(path);

		var builder = Animation.CreateBuilder();
		//Act
		var animation = builder.Build(data);
		//Act + Assert
		animation.Should().NotBeNull();
	
		var stats = builder.Stats;
		(stats.SceneParseTime >= TimeSpan.Zero).Should().BeTrue();
		(stats.JsonParseTime >= TimeSpan.Zero).Should().BeTrue();
		(stats.TotalLoadTime >= TimeSpan.Zero).Should().BeTrue();
		(stats.JsonSize > 0).Should().BeTrue();
		(stats.AnimatorCount > 0).Should().BeTrue();
	}
}
