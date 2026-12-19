using System;
using System.Globalization;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

public class SvgConditionalProcessingTests
{
    [Fact]
    public void has_system_language_matches_primary_language_prefix()
    {
        //Arrange
        using var _ = new SystemLanguageOverrideScope(CultureInfo.GetCultureInfo("en-US"));

        //Act
        var group = LoadGroup("en");

        //Assert
        group.HasSystemLanguage().Should().BeTrue();
    }

    [Fact]
    public void has_system_language_does_not_match_more_specific_requested_language()
    {
        //Arrange
        using var _ = new SystemLanguageOverrideScope(CultureInfo.GetCultureInfo("en"));

        //Act
        var group = LoadGroup("en-US");

        //Assert
        group.HasSystemLanguage().Should().BeFalse();
    }

    [Fact]
    public void has_system_language_does_not_treat_legacy_jw_tag_as_invariant_culture()
    {
        //Arrange
        using var _ = new SystemLanguageOverrideScope(CultureInfo.InvariantCulture);

        //Act
        var group = LoadGroup("jw");

        //Assert
        group.HasSystemLanguage().Should().BeFalse();
    }

    private static SvgGroup LoadGroup(string systemLanguage)
    {
        var document = SvgService.FromSvg($$"""
            <svg xmlns="http://www.w3.org/2000/svg">
              <g id="target" systemLanguage="{{systemLanguage}}" />
            </svg>
            """);

        document.Should().NotBeNull();
        return document.GetElementById("target").Should().BeOfType<SvgGroup>().Which;
    }

    private sealed class SystemLanguageOverrideScope : IDisposable
    {
        private readonly CultureInfo _previousOverride;

        public SystemLanguageOverrideScope(CultureInfo overrideCulture)
        {
            _previousOverride = SvgService.s_systemLanguageOverride;
            SvgService.s_systemLanguageOverride = overrideCulture;
        }

        public void Dispose()
        {
            SvgService.s_systemLanguageOverride = _previousOverride;
        }
    }
}
