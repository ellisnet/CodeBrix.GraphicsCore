using System;
using System.IO;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skia.SceneGraph;
using CodeBrix.GraphicsCore.Skottie;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class AnimationTests : GfxTest
{
	public static TheoryData<string> DefaultLottieFiles =>
		new TheoryData<string>
		{
			"LottieLogo1.json",
			"LottieLogo1_bom.json",
		};

	[Theory]
	[InlineData("LottieLogo1.json", 0)]
	[InlineData("LottieLogo1_bom.json", 3)]
	public void ensure_lottie_has_correct_preamble(string filename, int preamble)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		//Act
		var data = GfxData.Create(path);

		//Assert
		Utils.GetPreambleSize(data).Should().Be(preamble);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_try_parse(string filename)
	{
		//Arrange
		SkipOnPlatform(IsIOS || IsMacCatalyst, "Lottie parsing fails on iOS/MacCatalyst");

		var path = Path.Combine(PathToImages, filename);
		//Act
		var result = Animation.TryParse(File.ReadAllText(path), out var animation);

		//Assert
		result.Should().BeTrue();
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_parse(string filename)
	{
		//Arrange
		SkipOnPlatform(IsIOS || IsMacCatalyst, "Lottie parsing fails on iOS/MacCatalyst");

		var path = Path.Combine(PathToImages, filename);
		//Act
		var animation = Animation.Parse(File.ReadAllText(path));

		//Assert
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_try_create_from_sk_data(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var data = GfxData.Create(path);
		//Act
		var result = Animation.TryCreate(data, out var animation);

		//Assert
		result.Should().BeTrue();
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_create_from_sk_data(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var data = GfxData.Create(path);
		//Act
		var animation = Animation.Create(data);

		//Assert
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_try_create_from_sk_stream(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var fileStream = File.OpenRead(path);
		using var managedStream = new GfxManagedStream(fileStream);
		//Act
		var result = Animation.TryCreate(managedStream, out var animation);

		//Assert
		result.Should().BeTrue();
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_create_from_sk_stream(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var fileStream = File.OpenRead(path);
		using var managedStream = new GfxManagedStream(fileStream);
		//Act
		var animation = Animation.Create(managedStream);

		//Assert
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_try_create_from_stream(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var fileStream = File.OpenRead(path);
		//Act
		var result = Animation.TryCreate(fileStream, out var animation);

		//Assert
		result.Should().BeTrue();
		(animation?.Handle).Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_create_from_stream(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var fileStream = File.OpenRead(path);
		//Act
		var animation = Animation.Create(fileStream);

		//Assert
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_try_create_from_non_seekable_stream(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var fileStream = File.OpenRead(path);
		using var nonseekable = new NonSeekableReadOnlyStream(fileStream);
		//Act
		var result = Animation.TryCreate(nonseekable, out var animation);

		//Assert
		result.Should().BeTrue();
		(animation?.Handle).Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_create_from_non_seekable_stream(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		using var fileStream = File.OpenRead(path);
		using var nonseekable = new NonSeekableReadOnlyStream(fileStream);
		//Act
		var animation = Animation.Create(nonseekable);

		//Assert
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_try_create_from_file(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		//Act
		var result = Animation.TryCreate(path, out var animation);

		//Assert
		result.Should().BeTrue();
		(animation?.Handle).Should().NotBe(IntPtr.Zero);
	}

	[Theory]
	[MemberData(nameof(DefaultLottieFiles))]
	public void when_default_create_from_file(string filename)
	{
		//Arrange
		var path = Path.Combine(PathToImages, filename);
		//Act
		var animation = Animation.Create(path);

		//Assert
		animation.Should().NotBeNull();
		animation.Handle.Should().NotBe(IntPtr.Zero);
	}

	private Animation BuildDefaultAnimation() =>
		BuildAnimation("LottieLogo1.json");

	private Animation BuildAnimation(string filename)
	{
		var path = Path.Combine(PathToImages, filename);
		var result = Animation.TryCreate(path, out var animation);

		result.Should().BeTrue();
		(animation?.Handle).Should().NotBe(IntPtr.Zero);

		return animation;
	}

	[Fact]
	public void when_seek_without_controller()
	{
		//Act + Assert
		var animation = BuildDefaultAnimation();

		animation.Seek(.1);
	}

	[Fact]
	public void when_seek_with_controller()
	{
		//Act + Assert
		var animation = BuildDefaultAnimation();

		var controller = new InvalidationController();

		animation.Seek(.1, controller);
	}

	[Fact]
	public void when_seek_frame_without_controller()
	{
		//Act + Assert
		var animation = BuildDefaultAnimation();

		animation.SeekFrame(.1);
	}

	[Fact]
	public void when_seek_frame_with_controller()
	{
		//Act + Assert
		var animation = BuildDefaultAnimation();

		var controller = new InvalidationController();

		animation.SeekFrame(.1, controller);
	}

	[Fact]
	public void when_seek_frame_time_without_controller()
	{
		//Act + Assert
		var animation = BuildDefaultAnimation();

		animation.SeekFrameTime(.1);
	}

	[Fact]
	public void when_seek_frame_time_with_controller()
	{
		//Act + Assert
		var animation = BuildDefaultAnimation();

		var controller = new InvalidationController();

		animation.SeekFrameTime(.1, controller);
	}

	[Fact]
	public void when_seek_frame_time_span_without_controller()
	{
		//Act + Assert
		var animation = BuildDefaultAnimation();

		animation.SeekFrameTime(TimeSpan.FromSeconds(.1));
	}

	[Fact]
	public void when_seek_frame_time_span_with_controller()
	{
		//Act + Assert
		var animation = BuildDefaultAnimation();

		var controller = new InvalidationController();

		animation.SeekFrameTime(TimeSpan.FromSeconds(.1), controller);
	}

	[Fact]
	public void when_duration()
	{
		//Act
		var animation = BuildDefaultAnimation();

		//Assert
		animation.Duration.Should().Be(TimeSpan.FromSeconds(5.9666666));
	}

	[Fact]
	public void when_fps()
	{
		//Act
		var animation = BuildDefaultAnimation();

		//Assert
		animation.Fps.Should().Be(30);
	}

	[Fact]
	public void when_in_point()
	{
		//Act
		var animation = BuildDefaultAnimation();

		//Assert
		animation.InPoint.Should().Be(0);
	}

	[Fact]
	public void when_out_point()
	{
		//Act
		var animation = BuildDefaultAnimation();

		//Assert
		animation.OutPoint.Should().Be(179);
	}

	[Fact]
	public void when_version()
	{
		//Act
		var animation = BuildDefaultAnimation();

		//Assert
		animation.Version.Should().Be("4.4.26");
	}

	[Fact]
	public void when_size()
	{
		//Act
		var animation = BuildDefaultAnimation();

		//Assert
		animation.Size.Should().Be(new GfxSize(375, 667));
	}

	[Fact]
	public void can_render()
	{
		//Arrange
		var animation = BuildDefaultAnimation();

		using var bmp = new GfxBitmap((int)animation.Size.Width, (int)animation.Size.Height);
		bmp.Erase(GfxColors.Red);
		var beforePixels = bmp.Pixels;

		using var canvas = new GfxCanvas(bmp);
		animation.Seek(0.1);
		animation.Render(canvas, bmp.Info.Rect);
		//Act
		var afterPixels = bmp.Pixels;

		//Assert
		afterPixels.Should().NotEqual(beforePixels);
	}
}
