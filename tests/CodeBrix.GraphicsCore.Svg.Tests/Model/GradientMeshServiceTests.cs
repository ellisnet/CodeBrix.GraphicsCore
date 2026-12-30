using CodeBrix.GraphicsCore.Svg.Model;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model;

public class GradientMeshServiceTests
{
    [Fact]
    public void ToShader_is_a_linear_gradient_from_the_first_point_to_the_last()
    {
        //Arrange
        var mesh = new GradientMesh();
        mesh.Points.Add(new GradientMeshPoint(new GfxPoint(1, 2), new GfxColor(255, 0, 0, 255)));
        mesh.Points.Add(new GradientMeshPoint(new GfxPoint(50, 60), new GfxColor(0, 255, 0, 255)));
        mesh.Points.Add(new GradientMeshPoint(new GfxPoint(3, 4), new GfxColor(0, 0, 255, 255)));

        //Act
        var shader = GradientMeshService.ToShader(mesh);

        //Assert
        var gradient = shader.Should().BeOfType<LinearGradientShader>().Which;
        gradient.Start.Should().Be(new GfxPoint(1, 2));
        gradient.End.Should().Be(new GfxPoint(3, 4));
        gradient.Colors.Should().HaveCount(2);
    }

    [Fact]
    public void ToShader_is_null_for_less_than_two_points()
    {
        //Arrange
        var mesh = new GradientMesh();
        mesh.Points.Add(new GradientMeshPoint(new GfxPoint(1, 2), new GfxColor(255, 0, 0, 255)));

        //Act and assert
        GradientMeshService.ToShader(mesh).Should().BeNull();
    }
}
