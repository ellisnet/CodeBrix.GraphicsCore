using System;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class SvgAnimationClockTests
{
    [Fact]
    public void advance_by_saturates_without_overflow()
    {
        //Arrange
        var clock = new SvgAnimationClock();

        clock.Seek(TimeSpan.MaxValue - TimeSpan.FromTicks(1));
        //Act + Assert
        clock.AdvanceBy(TimeSpan.MaxValue);
        clock.CurrentTime.Should().Be(TimeSpan.MaxValue);

        clock.AdvanceBy(TimeSpan.MinValue);
        clock.CurrentTime.Should().Be(TimeSpan.Zero);
    }
}
