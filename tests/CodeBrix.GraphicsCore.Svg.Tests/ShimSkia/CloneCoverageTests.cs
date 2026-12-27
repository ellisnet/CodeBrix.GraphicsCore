using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.ShimSkia; //Was previously: namespace ShimSkiaSharp.UnitTests;

public class CloneCoverageTests
{
    [Fact]
    public void all_eligible_types_support_clone_or_deep_clone()
    {
        //Arrange
        var types = typeof(GfxPaint).Assembly
            .GetExportedTypes()
            .Where(type => type.Namespace == nameof(ShimSkia))
            .Where(type => type.IsClass);

        //Act
        var missing = types
            .Where(type => !SupportsClone(type))
            .Select(type => type.FullName)
            .ToList();

        //Assert
        (missing.Count == 0).Should().BeTrue($"Missing clone support: {string.Join(", ", missing)}");
    }

    private static bool SupportsClone(Type type)
    {
        if (typeof(ICloneable).IsAssignableFrom(type))
        {
            return true;
        }

        return type.GetInterfaces().Any(HasDeepCloneInterface);
    }

    private static bool HasDeepCloneInterface(Type type)
        => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IDeepCloneable<>);
}
