using System.IO;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class SKImageTests
{
    [Fact]
    public void from_stream_reads_all_bytes()
    {
        //Arrange
        var data = new byte[] { 1, 2, 3, 4, 5 };
        using var ms = new MemoryStream(data);
        //Act
        var result = SKImage.FromStream(ms);
        //Assert
        result.Should().Equal(data);
    }
}
