using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class CloneFilterTests
{
    [Fact]
    public void sk_color_filter_deep_clone_clones_blend_mode()
    {
        //Arrange
        SKColorFilter filter = new BlendModeColorFilter(new SKColor(1, 2, 3, 4), SKBlendMode.Src);

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<BlendModeColorFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Color.Should().Be(new SKColor(1, 2, 3, 4));
        typed.Mode.Should().Be(SKBlendMode.Src);
    }

    [Fact]
    public void sk_color_filter_deep_clone_clones_color_matrix()
    {
        //Arrange
        var matrix = new float[] { 1f, 0f, 0.5f, 1f };
        SKColorFilter filter = new ColorMatrixColorFilter(matrix);

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ColorMatrixColorFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Matrix.Should().NotBeSameAs(matrix);
        typed.Matrix.Should().Equal(matrix);
    }

    [Fact]
    public void sk_color_filter_deep_clone_clones_luma()
    {
        //Arrange
        SKColorFilter filter = new LumaColorColorFilter();

        //Act
        var clone = filter.DeepClone();

        //Assert
        clone.Should().NotBeSameAs(filter);
        clone.Should().BeOfType<LumaColorColorFilter>();
    }

    [Fact]
    public void sk_color_filter_deep_clone_clones_table()
    {
        //Arrange
        var tableA = new byte[] { 1, 2 };
        var tableR = new byte[] { 3, 4 };
        var tableG = new byte[] { 5, 6 };
        var tableB = new byte[] { 7, 8 };
        SKColorFilter filter = new TableColorFilter(tableA, tableR, tableG, tableB);

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<TableColorFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.TableA.Should().NotBeSameAs(tableA);
        typed.TableR.Should().NotBeSameAs(tableR);
        typed.TableG.Should().NotBeSameAs(tableG);
        typed.TableB.Should().NotBeSameAs(tableB);
        typed.TableA.Should().Equal(tableA);
        typed.TableR.Should().Equal(tableR);
        typed.TableG.Should().Equal(tableG);
        typed.TableB.Should().Equal(tableB);
    }

    [Fact]
    public void sk_path_effect_deep_clone_clones_dash()
    {
        //Arrange
        var intervals = new float[] { 1f, 2f };
        SKPathEffect effect = new DashPathEffect(intervals, 0.5f);

        //Act
        var clone = effect.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DashPathEffect>().Which;

        clone.Should().NotBeSameAs(effect);
        typed.Intervals.Should().NotBeSameAs(intervals);
        typed.Intervals.Should().Equal(intervals);
        typed.Phase.Should().Be(0.5f);
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_arithmetic()
    {
        //Arrange
        var background = CloneTestData.CreateLeafImageFilter();
        var foreground = CloneTestData.CreateLeafImageFilter();
        var clip = SKRect.Create(1, 2, 3, 4);
        var filter = SKImageFilter.CreateArithmetic(1f, 2f, 3f, 4f, true, background, foreground, clip);

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ArithmeticImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Background.Should().NotBeSameAs(background);
        typed.Foreground.Should().NotBeSameAs(foreground);
        typed.Clip.Should().Be(clip);
        typed.K1.Should().Be(1f);
        typed.K2.Should().Be(2f);
        typed.K3.Should().Be(3f);
        typed.K4.Should().Be(4f);
        typed.EforcePMColor.Should().BeTrue();
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_blend_mode()
    {
        //Arrange
        var background = CloneTestData.CreateLeafImageFilter();
        var foreground = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateBlendMode(SKBlendMode.SrcOver, background, foreground, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<BlendModeImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Background.Should().NotBeSameAs(background);
        typed.Foreground.Should().NotBeSameAs(foreground);
        typed.Mode.Should().Be(SKBlendMode.SrcOver);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_blur()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var clip = SKRect.Create(1, 2, 3, 4);
        var filter = SKImageFilter.CreateBlur(1f, 2f, input, clip);

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<BlurImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.SigmaX.Should().Be(1f);
        typed.SigmaY.Should().Be(2f);
        typed.Clip.Should().Be(clip);
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_color_filter()
    {
        //Arrange
        var colorFilter = CloneTestData.CreateColorMatrixFilter();
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateColorFilter(colorFilter, input, SKRect.Create(2, 3, 4, 5));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ColorFilterImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.ColorFilter.Should().NotBeSameAs(colorFilter);
        typed.Input.Should().NotBeSameAs(input);
        typed.Clip.Should().Be(SKRect.Create(2, 3, 4, 5));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_dilate()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateDilate(2, 3, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DilateImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.RadiusX.Should().Be(2);
        typed.RadiusY.Should().Be(3);
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_displacement_map()
    {
        //Arrange
        var displacement = CloneTestData.CreateLeafImageFilter();
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateDisplacementMapEffect(SKColorChannel.A, SKColorChannel.B, 2f, displacement, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DisplacementMapEffectImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Displacement.Should().NotBeSameAs(displacement);
        typed.Input.Should().NotBeSameAs(input);
        typed.XChannelSelector.Should().Be(SKColorChannel.A);
        typed.YChannelSelector.Should().Be(SKColorChannel.B);
        typed.Scale.Should().Be(2f);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_distant_lit_diffuse()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateDistantLitDiffuse(new SKPoint3(1, 2, 3), new SKColor(1, 2, 3, 4), 1f, 2f, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DistantLitDiffuseImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.Direction.Should().Be(new SKPoint3(1, 2, 3));
        typed.LightColor.Should().Be(new SKColor(1, 2, 3, 4));
        typed.SurfaceScale.Should().Be(1f);
        typed.Kd.Should().Be(2f);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_distant_lit_specular()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateDistantLitSpecular(new SKPoint3(1, 2, 3), new SKColor(1, 2, 3, 4), 1f, 2f, 3f, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<DistantLitSpecularImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.Direction.Should().Be(new SKPoint3(1, 2, 3));
        typed.LightColor.Should().Be(new SKColor(1, 2, 3, 4));
        typed.SurfaceScale.Should().Be(1f);
        typed.Ks.Should().Be(2f);
        typed.Shininess.Should().Be(3f);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_erode()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateErode(2, 3, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ErodeImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.RadiusX.Should().Be(2);
        typed.RadiusY.Should().Be(3);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_image()
    {
        //Arrange
        var image = CloneTestData.CreateImage();
        var filter = SKImageFilter.CreateImage(image, SKRect.Create(0, 0, 10, 10), SKRect.Create(1, 1, 2, 2), SKFilterQuality.Medium);

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ImageImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Image.Should().NotBeSameAs(image);
        typed.Image!.Data.Should().NotBeSameAs(image.Data);
        typed.Image.Width.Should().Be(image.Width);
        typed.Image.Height.Should().Be(image.Height);
        typed.Src.Should().Be(SKRect.Create(0, 0, 10, 10));
        typed.Dst.Should().Be(SKRect.Create(1, 1, 2, 2));
        typed.FilterQuality.Should().Be(SKFilterQuality.Medium);
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_matrix_convolution()
    {
        //Arrange
        var kernel = new float[] { 1f, 0f, 0f, 1f };
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateMatrixConvolution(new SKSizeI(2, 2), kernel, 1f, 2f, new SKPointI(1, 1), SKShaderTileMode.Clamp, true, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<MatrixConvolutionImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Kernel.Should().NotBeSameAs(kernel);
        typed.Kernel.Should().Equal(kernel);
        typed.Input.Should().NotBeSameAs(input);
        typed.KernelSize.Should().Be(new SKSizeI(2, 2));
        typed.Gain.Should().Be(1f);
        typed.Bias.Should().Be(2f);
        typed.KernelOffset.Should().Be(new SKPointI(1, 1));
        typed.TileMode.Should().Be(SKShaderTileMode.Clamp);
        typed.ConvolveAlpha.Should().BeTrue();
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_merge()
    {
        //Arrange
        var filters = new[] { CloneTestData.CreateLeafImageFilter(), CloneTestData.CreateLeafImageFilter() };
        var filter = SKImageFilter.CreateMerge(filters, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<MergeImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Filters.Should().NotBeSameAs(filters);
        typed.Filters![0].Should().NotBeSameAs(filters[0]);
        typed.Filters[1].Should().NotBeSameAs(filters[1]);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_offset()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateOffset(3f, 4f, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<OffsetImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.Dx.Should().Be(3f);
        typed.Dy.Should().Be(4f);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_paint()
    {
        //Arrange
        var paint = CloneTestData.CreatePaint();
        var filter = SKImageFilter.CreatePaint(paint, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PaintImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Paint.Should().NotBeSameAs(paint);
        typed.Paint!.Typeface.Should().NotBeSameAs(paint.Typeface);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_shader()
    {
        //Arrange
        var shader = CloneTestData.CreateLinearGradientShader();
        var filter = SKImageFilter.CreateShader(shader, true, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<ShaderImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Shader.Should().NotBeSameAs(shader);
        typed.Dither.Should().BeTrue();
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_picture()
    {
        //Arrange
        var picture = CloneTestData.CreatePicture();
        var filter = SKImageFilter.CreatePicture(picture, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PictureImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Picture.Should().NotBeSameAs(picture);
        typed.Picture!.Commands.Should().NotBeSameAs(picture.Commands);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_point_lit_diffuse()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreatePointLitDiffuse(new SKPoint3(1, 2, 3), new SKColor(1, 2, 3, 4), 1f, 2f, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PointLitDiffuseImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.Location.Should().Be(new SKPoint3(1, 2, 3));
        typed.LightColor.Should().Be(new SKColor(1, 2, 3, 4));
        typed.SurfaceScale.Should().Be(1f);
        typed.Kd.Should().Be(2f);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_point_lit_specular()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreatePointLitSpecular(new SKPoint3(1, 2, 3), new SKColor(1, 2, 3, 4), 1f, 2f, 3f, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<PointLitSpecularImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.Location.Should().Be(new SKPoint3(1, 2, 3));
        typed.LightColor.Should().Be(new SKColor(1, 2, 3, 4));
        typed.SurfaceScale.Should().Be(1f);
        typed.Ks.Should().Be(2f);
        typed.Shininess.Should().Be(3f);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_spot_lit_diffuse()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateSpotLitDiffuse(new SKPoint3(1, 2, 3), new SKPoint3(4, 5, 6), 1f, 2f, new SKColor(1, 2, 3, 4), 3f, 4f, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<SpotLitDiffuseImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.SpecularExponent.Should().Be(1f);
        typed.CutoffAngle.Should().Be(2f);
        typed.Location.Should().Be(new SKPoint3(1, 2, 3));
        typed.Target.Should().Be(new SKPoint3(4, 5, 6));
        typed.LightColor.Should().Be(new SKColor(1, 2, 3, 4));
        typed.SurfaceScale.Should().Be(3f);
        typed.Kd.Should().Be(4f);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_spot_lit_specular()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateSpotLitSpecular(new SKPoint3(1, 2, 3), new SKPoint3(4, 5, 6), 1f, 2f, new SKColor(1, 2, 3, 4), 3f, 4f, 5f, input, SKRect.Create(1, 1, 2, 2));

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<SpotLitSpecularImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.SpecularExponent.Should().Be(1f);
        typed.CutoffAngle.Should().Be(2f);
        typed.Location.Should().Be(new SKPoint3(1, 2, 3));
        typed.Target.Should().Be(new SKPoint3(4, 5, 6));
        typed.LightColor.Should().Be(new SKColor(1, 2, 3, 4));
        typed.SurfaceScale.Should().Be(3f);
        typed.Ks.Should().Be(4f);
        typed.Shininess.Should().Be(5f);
        typed.Clip.Should().Be(SKRect.Create(1, 1, 2, 2));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_tile()
    {
        //Arrange
        var input = CloneTestData.CreateLeafImageFilter();
        var filter = SKImageFilter.CreateTile(SKRect.Create(1, 2, 3, 4), SKRect.Create(5, 6, 7, 8), input);

        //Act
        var clone = filter.DeepClone();
        //Assert
        var typed = clone.Should().BeOfType<TileImageFilter>().Which;

        clone.Should().NotBeSameAs(filter);
        typed.Input.Should().NotBeSameAs(input);
        typed.Src.Should().Be(SKRect.Create(1, 2, 3, 4));
        typed.Dst.Should().Be(SKRect.Create(5, 6, 7, 8));
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_fractional_morphology_radii()
    {
        //Arrange
        var dilate = SKImageFilter.CreateDilate(0.5f, 1.25f, CloneTestData.CreateLeafImageFilter());
        var erode = SKImageFilter.CreateErode(2.75f, 0.25f, CloneTestData.CreateLeafImageFilter());

        //Act
        var dilateClone = dilate.DeepClone().Should().BeOfType<DilateImageFilter>().Which;
        var erodeClone = erode.DeepClone().Should().BeOfType<ErodeImageFilter>().Which;

        //Assert
        dilateClone.RadiusX.Should().Be(0.5f);
        dilateClone.RadiusY.Should().Be(1.25f);
        erodeClone.RadiusX.Should().Be(2.75f);
        erodeClone.RadiusY.Should().Be(0.25f);
    }

    [Fact]
    public void sk_image_filter_deep_clone_clones_kernel_unit_length()
    {
        //Arrange
        var kernelUnitLength = new SKSize(2f, 3f);
        var input = CloneTestData.CreateLeafImageFilter();
        var filters = new SKImageFilter[]
        {
            new MatrixConvolutionImageFilter(new SKSizeI(1, 1), new[] { 1f }, 1f, 0f, new SKPointI(0, 0), SKShaderTileMode.Clamp, true, input, null) { KernelUnitLength = kernelUnitLength },
            new DistantLitDiffuseImageFilter(new SKPoint3(1, 2, 3), new SKColor(1, 2, 3, 4), 1f, 2f, input, null) { KernelUnitLength = kernelUnitLength },
            new DistantLitSpecularImageFilter(new SKPoint3(1, 2, 3), new SKColor(1, 2, 3, 4), 1f, 2f, 3f, input, null) { KernelUnitLength = kernelUnitLength },
            new PointLitDiffuseImageFilter(new SKPoint3(1, 2, 3), new SKColor(1, 2, 3, 4), 1f, 2f, input, null) { KernelUnitLength = kernelUnitLength },
            new PointLitSpecularImageFilter(new SKPoint3(1, 2, 3), new SKColor(1, 2, 3, 4), 1f, 2f, 3f, input, null) { KernelUnitLength = kernelUnitLength },
            new SpotLitDiffuseImageFilter(new SKPoint3(1, 2, 3), new SKPoint3(4, 5, 6), 1f, 2f, new SKColor(1, 2, 3, 4), 3f, 4f, input, null) { KernelUnitLength = kernelUnitLength },
            new SpotLitSpecularImageFilter(new SKPoint3(1, 2, 3), new SKPoint3(4, 5, 6), 1f, 2f, new SKColor(1, 2, 3, 4), 3f, 4f, 5f, input, null) { KernelUnitLength = kernelUnitLength },
        };

        //Act
        var clones = new SKImageFilter[filters.Length];
        for (var i = 0; i < filters.Length; i++)
        {
            clones[i] = filters[i].DeepClone();
        }

        //Assert
        for (var i = 0; i < filters.Length; i++)
        {
            clones[i].Should().NotBeSameAs(filters[i]);
            clones[i].GetType().Should().Be(filters[i].GetType());
            ((SKSize?)clones[i].GetType().GetProperty("KernelUnitLength").GetValue(clones[i])).Should().Be(kernelUnitLength);
        }
    }
}
