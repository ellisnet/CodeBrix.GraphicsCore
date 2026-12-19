using System;
using System.IO;
using System.Numerics;
using System.Text;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.SvgParse;
using CodeBrix.SvgParse.Transforms;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

public class VectorDrawableTests
{
    [Fact]
    public void from_vector_drawable_maps_root_size_opacity_and_paint_alpha()
    {
        //Arrange
        const string xml = """
            <vector xmlns:android="http://schemas.android.com/apk/res/android"
                android:width="24dp"
                android:height="16sp"
                android:viewportWidth="24"
                android:viewportHeight="16"
                android:alpha="0.5">
                <path
                    android:name="shape"
                    android:fillColor="#804488cc"
                    android:fillAlpha="0.5"
                    android:strokeColor="#40221100"
                    android:strokeAlpha="0.25"
                    android:strokeWidth="2"
                    android:pathData="M0,0 L24,0 L24,16 L0,16 Z" />
            </vector>
            """;

        //Act
        var document = SvgService.FromVectorDrawable(xml);

        //Assert
        document.Should().NotBeNull();
        document!.Width.Type.Should().Be(SvgUnitType.Pixel);
        document.Width.Value.Should().Be(24f);
        document.Height.Type.Should().Be(SvgUnitType.Pixel);
        document.Height.Value.Should().Be(16f);
        document.ViewBox.Width.Should().Be(24f);
        document.ViewBox.Height.Should().Be(16f);
        document.Opacity.Should().Be(0.5f);

        var path = document.GetElementById("shape").Should().BeOfType<SvgPath>().Which;
        var fill = path.Fill.Should().BeOfType<SvgColorServer>().Which;
        var stroke = path.Stroke.Should().BeOfType<SvgColorServer>().Which;

        ((int)fill.ColorValue.A).Should().Be(255);
        ((int)stroke.ColorValue.A).Should().Be(255);
        path.FillOpacity.Should().BeApproximately(0.5f * (128f / 255f), 0.001f);
        path.StrokeOpacity.Should().BeApproximately(0.25f * (64f / 255f), 0.001f);
        path.StrokeWidth.Value.Should().Be(2f);
    }

    [Fact]
    public void open_vector_drawable_stream_maps_names_and_clip_path()
    {
        //Arrange
        const string xml = """
            <vector xmlns:android="http://schemas.android.com/apk/res/android"
                android:width="24dp"
                android:height="24dp"
                android:viewportWidth="24"
                android:viewportHeight="24">
                <group android:name="outer">
                    <clip-path
                        android:name="clipper"
                        android:pathData="M2,2 L22,2 L22,22 L2,22 Z" />
                    <path
                        android:name="fill"
                        android:fillColor="#ff0000"
                        android:pathData="M0,0 L24,0 L24,24 L0,24 Z" />
                </group>
            </vector>
            """;

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));
        //Act
        var document = SvgService.OpenVectorDrawable(stream);

        //Assert
        document.Should().NotBeNull();
        var group = document!.GetElementById("outer").Should().BeOfType<SvgGroup>().Which;
        var clipPath = document.GetElementById("clipper").Should().BeOfType<SvgClipPath>().Which;
        var path = document.GetElementById("fill").Should().BeOfType<SvgPath>().Which;

        clipPath.Should().NotBeNull();
        path.Should().NotBeNull();

        var clipWrapper = group.Children.Should().ContainSingle().Which.Should().BeOfType<SvgGroup>().Which;
        (clipWrapper.ClipPath?.ToString()).Should().Be("#clipper");
        clipWrapper.Children.Should().ContainSingle().Which.Should().BeSameAs(path);
    }

    [Fact]
    public void open_vector_drawable_stream_maps_clip_path_fill_type()
    {
        //Arrange
        const string xml = """
            <vector xmlns:android="http://schemas.android.com/apk/res/android"
                android:width="24dp"
                android:height="24dp"
                android:viewportWidth="24"
                android:viewportHeight="24">
                <group>
                    <clip-path
                        android:name="clipper"
                        android:fillType="evenOdd"
                        android:pathData="M1,1 L23,1 L23,23 L1,23 Z M7,7 L17,7 L17,17 L7,17 Z" />
                    <path
                        android:fillColor="#ff0000"
                        android:pathData="M0,0 L24,0 L24,24 L0,24 Z" />
                </group>
            </vector>
            """;

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(xml));
        //Act
        var document = SvgService.OpenVectorDrawable(stream);

        //Assert
        document.Should().NotBeNull();
        var clipPath = document!.GetElementById("clipper").Should().BeOfType<SvgClipPath>().Which;
        var clipPathElement = clipPath.Children.Should().ContainSingle().Which.Should().BeOfType<SvgPath>().Which;

        clipPathElement.ClipRule.Should().Be(SvgClipRule.EvenOdd);
    }

    [Fact]
    public void from_vector_drawable_computes_group_transform_matrix()
    {
        //Arrange
        const string xml = """
            <vector xmlns:android="http://schemas.android.com/apk/res/android"
                android:width="24dp"
                android:height="24dp"
                android:viewportWidth="24"
                android:viewportHeight="24">
                <group
                    android:name="group"
                    android:rotation="45"
                    android:pivotX="12"
                    android:pivotY="10"
                    android:scaleX="2"
                    android:scaleY="3"
                    android:translateX="4"
                    android:translateY="5">
                    <path
                        android:fillColor="#ff0000"
                        android:pathData="M0,0 L1,0 L1,1 Z" />
                </group>
            </vector>
            """;

        //Act + Assert
        var document = SvgService.FromVectorDrawable(xml);

        document.Should().NotBeNull();
        var group = document!.GetElementById("group").Should().BeOfType<SvgGroup>().Which;
        var matrix = group.Transforms.Should().ContainSingle().Which.Should().BeOfType<SvgMatrix>().Which;

        var expected =
            Matrix3x2.CreateTranslation(-12f, -10f) *
            Matrix3x2.CreateScale(2f, 3f) *
            Matrix3x2.CreateRotation((float)(Math.PI / 4.0)) *
            Matrix3x2.CreateTranslation(16f, 15f);

        matrix.Points[0].Should().BeApproximately(expected.M11, 0.0001f);
        matrix.Points[1].Should().BeApproximately(expected.M12, 0.0001f);
        matrix.Points[2].Should().BeApproximately(expected.M21, 0.0001f);
        matrix.Points[3].Should().BeApproximately(expected.M22, 0.0001f);
        matrix.Points[4].Should().BeApproximately(expected.M31, 0.0001f);
        matrix.Points[5].Should().BeApproximately(expected.M32, 0.0001f);
    }

    [Theory]
    [InlineData("width", "0dp")]
    [InlineData("height", "-1dp")]
    [InlineData("viewportWidth", "0")]
    [InlineData("viewportHeight", "-1")]
    public void from_vector_drawable_rejects_non_positive_vector_metrics(string attributeName, string value)
    {
        //Arrange
        var width = attributeName == "width" ? value : "24dp";
        var height = attributeName == "height" ? value : "24dp";
        var viewportWidth = attributeName == "viewportWidth" ? value : "24";
        var viewportHeight = attributeName == "viewportHeight" ? value : "24";

        //Act
        var xml = $"""
            <vector xmlns:android="http://schemas.android.com/apk/res/android"
                android:width="{width}"
                android:height="{height}"
                android:viewportWidth="{viewportWidth}"
                android:viewportHeight="{viewportHeight}">
                <path android:fillColor="#ff0000" android:pathData="M0,0 L1,0 L1,1 Z" />
            </vector>
            """;

        //Assert
        var exception = FluentActions.Invoking(() => SvgService.FromVectorDrawable(xml)).Should().ThrowExactly<FormatException>().Which;
        exception.Message.Should().Contain($"{attributeName} > 0");
    }

    [Theory]
    [InlineData("""<vector xmlns:android="http://schemas.android.com/apk/res/android" android:width="24dp" android:height="24dp" android:viewportWidth="24" android:viewportHeight="24" android:tint="#ffffff"><path android:fillColor="#ff0000" android:pathData="M0,0 L1,0 L1,1 Z" /></vector>""")]
    [InlineData("""<vector xmlns:android="http://schemas.android.com/apk/res/android" android:width="24dp" android:height="24dp" android:viewportWidth="24" android:viewportHeight="24"><path android:fillColor="#ff0000" android:trimPathStart="0.1" android:pathData="M0,0 L1,0 L1,1 Z" /></vector>""")]
    [InlineData("""<vector xmlns:android="http://schemas.android.com/apk/res/android" android:width="24dp" android:height="24dp" android:viewportWidth="24" android:viewportHeight="24"><path android:fillColor="@color/accent" android:pathData="M0,0 L1,0 L1,1 Z" /></vector>""")]
    public void from_vector_drawable_rejects_unsupported_features(string xml)
        => FluentActions.Invoking(() => SvgService.FromVectorDrawable(xml)).Should().ThrowExactly<NotSupportedException>();
}
