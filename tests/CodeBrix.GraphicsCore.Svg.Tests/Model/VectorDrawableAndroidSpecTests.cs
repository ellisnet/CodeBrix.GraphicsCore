using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

public class VectorDrawableAndroidSpecTests
{
    private static readonly AndroidVectorDrawableSpec s_spec = AndroidVectorDrawableSpecGenerator.LoadPinned();
    private static readonly VectorDrawableImplementationContract s_contract = VectorDrawableImplementationContract.CreateDefault();
    private static readonly AndroidVectorDrawableSpecValidator s_validator = new(s_spec, s_contract);

    public static TheoryData<VectorDrawableContractRule> SupportedRuleData =>
        CreateTheoryData(VectorDrawableContractDisposition.Supported);

    public static TheoryData<VectorDrawableContractRule> UnsupportedRuleData =>
        CreateTheoryData(VectorDrawableContractDisposition.Unsupported);

    public static TheoryData<VectorDrawableContractRule> ConstrainedRuleData =>
        CreateTheoryData(VectorDrawableContractDisposition.SupportedWithConstraint);

    public static TheoryData<VectorDrawableContractRule> ExtensionRuleData =>
        CreateTheoryData(VectorDrawableContractDisposition.SupportedExtension);

    [Fact]
    public void pinned_spec_parses_expected_vector_drawable_styleables()
    {
        //Assert
        s_spec.PinnedTag.Should().Be(AndroidVectorDrawableSpecGenerator.PinnedTag);
        s_spec.SourceUrl.Should().Be(AndroidVectorDrawableSpecGenerator.PinnedSourceUrl);
        s_spec.Elements.Keys.OrderBy(static x => x, StringComparer.Ordinal).Should().Equal(new[] { "clip-path", "group", "path", "vector" });

        s_spec.Elements["vector"].Attributes.Keys.Should().Contain("width");
        s_spec.Elements["group"].Attributes.Keys.Should().Contain("rotation");
        s_spec.Elements["path"].Attributes.Keys.Should().Contain("fillType");
        s_spec.Elements["clip-path"].Attributes.Keys.Should().NotContain("fillType");
    }

    [Fact]
    public void pinned_spec_classifies_every_non_hidden_android_attribute()
    {
        //Arrange
        var unclassified = new List<string>();

        //Act
        foreach (var element in s_spec.Elements.Values)
        {
            foreach (var attribute in element.Attributes.Values.Where(static x => x.IsHidden == false))
            {
                if (s_contract.TryGetRule(element.ElementName, attribute.Name, out _))
                {
                    continue;
                }

                unclassified.Add($"{element.ElementName}.android:{attribute.Name}");
            }
        }

        //Assert
        (unclassified.Count == 0).Should().BeTrue($"Unclassified Android VectorDrawable attributes:{Environment.NewLine}{string.Join(Environment.NewLine, unclassified)}");
    }

    [Fact]
    public void pinned_spec_only_allows_explicit_extensions_outside_android_contract()
    {
        //Act + Assert
        var unexpected = s_contract.Rules
            .Where(static x => x.Disposition != VectorDrawableContractDisposition.SupportedExtension)
            .Where(x => s_spec.Elements.TryGetValue(x.ElementName, out var element) == false || element.Attributes.ContainsKey(x.AttributeName) == false)
            .Select(static x => $"{x.ElementName}.android:{x.AttributeName}")
            .ToArray();

        unexpected.Should().BeEmpty();

        var extensions = s_contract.Rules
            .Where(static x => x.Disposition == VectorDrawableContractDisposition.SupportedExtension)
            .Select(static x => $"{x.ElementName}.android:{x.AttributeName}")
            .OrderBy(static x => x, StringComparer.Ordinal)
            .ToArray();

        extensions.Should().Equal(new[] { "clip-path.android:fillType" });
    }

    [Theory]
    [MemberData(nameof(SupportedRuleData))]
    public void from_vector_drawable_accepts_supported_android_attributes(VectorDrawableContractRule rule)
    {
        //Arrange
        var xml = s_contract.BuildSampleXml(rule);
        //Act
        var validation = s_validator.Validate(xml);

        //Assert
        validation.IsValid.Should().BeTrue(validation.ToString());
        SvgService.FromVectorDrawable(xml).Should().NotBeNull();
    }

    [Theory]
    [MemberData(nameof(UnsupportedRuleData))]
    public void from_vector_drawable_rejects_explicit_unsupported_android_attributes(VectorDrawableContractRule rule)
    {
        //Arrange
        var xml = s_contract.BuildSampleXml(rule);
        //Act
        var validation = s_validator.Validate(xml);

        //Assert
        validation.IsValid.Should().BeTrue(validation.ToString());
        FluentActions.Invoking(() => SvgService.FromVectorDrawable(xml)).Should().ThrowExactly<NotSupportedException>();
    }

    [Theory]
    [MemberData(nameof(ConstrainedRuleData))]
    public void from_vector_drawable_applies_conditional_attribute_rules(VectorDrawableContractRule rule)
    {
        //Arrange
        var acceptedXml = s_contract.BuildSampleXml(rule);
        //Act + Assert
        var acceptedValidation = s_validator.Validate(acceptedXml);

        acceptedValidation.IsValid.Should().BeTrue(acceptedValidation.ToString());
        SvgService.FromVectorDrawable(acceptedXml).Should().NotBeNull();

        rule.RejectedValue.Should().NotBeNull();
        var rejectedXml = s_contract.BuildSampleXml(rule, rule.RejectedValue);
        var rejectedValidation = s_validator.Validate(rejectedXml);

        rejectedValidation.IsValid.Should().BeTrue(rejectedValidation.ToString());
        FluentActions.Invoking(() => SvgService.FromVectorDrawable(rejectedXml)).Should().ThrowExactly<NotSupportedException>();
    }

    [Theory]
    [MemberData(nameof(ExtensionRuleData))]
    public void validator_requires_extensions_to_be_explicit(VectorDrawableContractRule rule)
    {
        //Arrange
        var xml = s_contract.BuildSampleXml(rule);
        var strictValidation = s_validator.Validate(xml);
        //Act
        var extensionValidation = s_validator.Validate(xml, allowImplementationExtensions: true);

        //Assert
        strictValidation.IsValid.Should().BeFalse();
        strictValidation.Errors.Should().Contain(static x => x.Contains("android:fillType", StringComparison.Ordinal));
        extensionValidation.IsValid.Should().BeTrue(extensionValidation.ToString());
        SvgService.FromVectorDrawable(xml).Should().NotBeNull();
    }

    [Fact]
    public void validator_rejects_unknown_android_attribute()
    {
        //Arrange
        const string xml = """
            <vector xmlns:android="http://schemas.android.com/apk/res/android"
                android:width="24dp"
                android:height="24dp"
                android:viewportWidth="24"
                android:viewportHeight="24">
                <path
                    android:unknown="1"
                    android:fillColor="#ff336699"
                    android:pathData="M0,0 L2,0 L2,2 Z" />
            </vector>
            """;

        //Act
        var validation = s_validator.Validate(xml);

        //Assert
        validation.IsValid.Should().BeFalse();
        validation.Errors.Should().Contain(static x => x.Contains("android:unknown", StringComparison.Ordinal));
    }

    [Fact]
    public void validator_rejects_invalid_element_nesting()
    {
        //Arrange
        const string xml = """
            <vector xmlns:android="http://schemas.android.com/apk/res/android"
                android:width="24dp"
                android:height="24dp"
                android:viewportWidth="24"
                android:viewportHeight="24">
                <path
                    android:fillColor="#ff336699"
                    android:pathData="M0,0 L2,0 L2,2 Z">
                    <group />
                </path>
            </vector>
            """;

        //Act
        var validation = s_validator.Validate(xml);

        //Assert
        validation.IsValid.Should().BeFalse();
        validation.Errors.Should().Contain(static x => x.Contains("<path> cannot contain <group>", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("width", "0dp")]
    [InlineData("height", "-1dp")]
    [InlineData("viewportWidth", "0")]
    [InlineData("viewportHeight", "-1")]
    public void validator_rejects_non_positive_required_vector_metrics(string attributeName, string value)
    {
        //Arrange
        var width = attributeName == "width" ? value : "24dp";
        var height = attributeName == "height" ? value : "24dp";
        var viewportWidth = attributeName == "viewportWidth" ? value : "24";
        var viewportHeight = attributeName == "viewportHeight" ? value : "24";

        var xml = $"""
            <vector xmlns:android="http://schemas.android.com/apk/res/android"
                android:width="{width}"
                android:height="{height}"
                android:viewportWidth="{viewportWidth}"
                android:viewportHeight="{viewportHeight}">
                <path
                    android:fillColor="#ff336699"
                    android:pathData="M0,0 L2,0 L2,2 Z" />
            </vector>
            """;

        //Act
        var validation = s_validator.Validate(xml);

        //Assert
        validation.IsValid.Should().BeFalse();
        validation.Errors.Should().Contain(x => x.Contains($":{attributeName} > 0", StringComparison.Ordinal));
    }

    private static TheoryData<VectorDrawableContractRule> CreateTheoryData(VectorDrawableContractDisposition disposition)
    {
        var data = new TheoryData<VectorDrawableContractRule>();
        foreach (var rule in s_contract.Rules.Where(x => x.Disposition == disposition))
        {
            data.Add(rule);
        }

        return data;
    }
}
