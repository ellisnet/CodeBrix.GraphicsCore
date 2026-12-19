using System;
using CodeBrix.GraphicsCore.Svg.Model.Services;
using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests.Model; //Was previously: namespace Svg.Model.UnitTests;

public class AnimationElementTests
{
    [Fact]
    public void from_svg_parses_animation_elements_and_preserves_animation_attributes()
    {
        //Act + Assert
        var document = LoadDocument();

        var explicitTarget = document!.GetElementById("explicitTarget").Should().BeOfType<SvgCircle>().Which;
        var parentRect = document.GetElementById("parentRect").Should().BeOfType<SvgRectangle>().Which;
        var motionPath = document.GetElementById("motionPath").Should().BeOfType<SvgPath>().Which;

        var animate = document.GetElementById("animate1").Should().BeOfType<SvgAnimate>().Which;
        var set = document.GetElementById("set1").Should().BeOfType<SvgSet>().Which;
        var animateColor = document.GetElementById("animateColor1").Should().BeOfType<SvgAnimateColor>().Which;
        var animateTransform = document.GetElementById("animateTransform1").Should().BeOfType<SvgAnimateTransform>().Which;
        var animateMotion = document.GetElementById("animateMotion1").Should().BeOfType<SvgAnimateMotion>().Which;
        var mpath = document.GetElementById("mpath1").Should().BeOfType<SvgMPath>().Which;

        animate.ReferencedElement.Should().Be(new Uri("#explicitTarget", UriKind.RelativeOrAbsolute));
        animate.TargetElement.Should().BeSameAs(explicitTarget);
        animate.AnimationAttributeName.Should().Be("cx");
        animate.AttributeType.Should().Be(SvgAnimationAttributeType.Xml);
        animate.Restart.Should().Be(SvgAnimationRestart.WhenNotActive);
        animate.AnimationFill.Should().Be(SvgAnimationFill.Freeze);
        animate.CalcMode.Should().Be(SvgAnimationCalcMode.Spline);
        animate.Additive.Should().Be(SvgAnimationAdditive.Sum);
        animate.Accumulate.Should().Be(SvgAnimationAccumulate.Sum);
        animate.ExternalResourcesRequired.Should().BeTrue();
        animate.RequiredFeatures.Should().Be("http://www.w3.org/TR/SVG11/feature#Animation");
        animate.RequiredExtensions.Should().Be("http://example.com/ext");
        animate.SystemLanguage.Should().Be("en,pl");
        animate.Begin.Should().Be("0s");
        animate.Duration.Should().Be("2s");
        animate.End.Should().Be("5s");
        animate.Minimum.Should().Be("1s");
        animate.Maximum.Should().Be("10s");
        animate.RepeatCount.Should().Be("indefinite");
        animate.RepeatDuration.Should().Be("20s");
        animate.From.Should().Be("20");
        animate.To.Should().Be("60");
        animate.By.Should().Be("40");
        animate.Values.Should().Be("20; 40; 60");
        animate.KeySplines.Should().Be("0.42 0 0.58 1;0.42 0 0.58 1");
        animate.OnBeginScript.Should().Be("beginAnimation()");
        animate.OnEndScript.Should().Be("endAnimation()");
        animate.OnRepeatScript.Should().Be("repeatAnimation()");
        animate.OnLoadScript.Should().Be("loadAnimation()");
        animate.KeyTimes.Should().NotBeNull();
        animate.KeyTimes.Count.Should().Be(3);
        animate.KeyTimes[0].Should().Be(0f);
        animate.KeyTimes[1].Should().Be(0.5f);
        animate.KeyTimes[2].Should().Be(1f);

        set.AnimationAttributeName.Should().Be("visibility");
        set.To.Should().Be("hidden");
        set.TargetElement.Should().BeSameAs(parentRect);

        animateColor.AnimationAttributeName.Should().Be("fill");
        animateColor.From.Should().Be("red");
        animateColor.To.Should().Be("blue");

        animateTransform.AnimationAttributeName.Should().Be("transform");
        animateTransform.TransformType.Should().Be(SvgAnimateTransformType.Rotate);
        animateTransform.From.Should().Be("0 35 30");
        animateTransform.To.Should().Be("90 35 30");
        animateTransform.TargetElement.Should().BeSameAs(parentRect);

        animateMotion.TargetElement.Should().BeSameAs(parentRect);
        animateMotion.Begin.Should().Be("0s");
        animateMotion.Duration.Should().Be("4s");
        animateMotion.CalcMode.Should().Be(SvgAnimationCalcMode.Paced);
        animateMotion.Additive.Should().Be(SvgAnimationAdditive.Sum);
        animateMotion.Accumulate.Should().Be(SvgAnimationAccumulate.Sum);
        animateMotion.Values.Should().Be("0; 0.5; 1");
        animateMotion.KeySplines.Should().Be("0.25 0.1 0.25 1;0.25 0.1 0.25 1");
        animateMotion.From.Should().Be("0,0");
        animateMotion.To.Should().Be("10,10");
        animateMotion.By.Should().Be("5,5");
        animateMotion.Rotate.Should().Be("auto");
        animateMotion.Origin.Should().Be("default");
        animateMotion.PathData.Should().NotBeNull();
        (animateMotion.PathData.Count > 0).Should().BeTrue();
        animateMotion.KeyTimes.Should().NotBeNull();
        animateMotion.KeyTimes.Count.Should().Be(3);
        animateMotion.KeyPoints.Should().NotBeNull();
        animateMotion.KeyPoints.Count.Should().Be(3);
        animateMotion.KeyPoints[0].Should().Be(0f);
        animateMotion.KeyPoints[1].Should().Be(0.5f);
        animateMotion.KeyPoints[2].Should().Be(1f);

        mpath.ReferencedPath.Should().Be(new Uri("#motionPath", UriKind.RelativeOrAbsolute));
        mpath.ExternalResourcesRequired.Should().BeTrue();
        mpath.TargetPath.Should().BeSameAs(motionPath);

        var animateXml = animate.GetXML();
        animateXml.Should().Contain("begin=\"0s\"");
        animateXml.Should().Contain("dur=\"2s\"");
        animateXml.Should().Contain("end=\"5s\"");
        animateXml.Should().Contain("repeatCount=\"indefinite\"");
        animateXml.Should().Contain("repeatDur=\"20s\"");
        animateXml.Should().Contain("values=\"20; 40; 60\"");
        animateXml.Should().Contain("from=\"20\"");
        animateXml.Should().Contain("to=\"60\"");
        animateXml.Should().Contain("by=\"40\"");
        animateXml.Should().Contain("keySplines=\"0.42 0 0.58 1;0.42 0 0.58 1\"");
        animateXml.Should().Contain("keyTimes=\"0;0.5;1\"");

        var animateMotionXml = animateMotion.GetXML();
        animateMotionXml.Should().Contain("rotate=\"auto\"");
        animateMotionXml.Should().Contain("origin=\"default\"");
        animateMotionXml.Should().Contain("keyPoints=\"0;0.5;1\"");
    }

    [Fact]
    public void animation_elements_expose_spec_defaults()
    {
        //Arrange
        var animate = new SvgAnimate();
        var set = new SvgSet();
        var animateMotion = new SvgAnimateMotion();
        //Act
        var animateTransform = new SvgAnimateTransform();

        //Assert
        animate.AttributeType.Should().Be(SvgAnimationAttributeType.Auto);
        animate.Restart.Should().Be(SvgAnimationRestart.Always);
        animate.AnimationFill.Should().Be(SvgAnimationFill.Remove);
        animate.CalcMode.Should().Be(SvgAnimationCalcMode.Linear);
        animate.Additive.Should().Be(SvgAnimationAdditive.Replace);
        animate.Accumulate.Should().Be(SvgAnimationAccumulate.None);

        set.AttributeType.Should().Be(SvgAnimationAttributeType.Auto);
        set.Restart.Should().Be(SvgAnimationRestart.Always);
        set.AnimationFill.Should().Be(SvgAnimationFill.Remove);

        animateMotion.CalcMode.Should().Be(SvgAnimationCalcMode.Paced);
        animateMotion.Additive.Should().Be(SvgAnimationAdditive.Replace);
        animateMotion.Accumulate.Should().Be(SvgAnimationAccumulate.None);
        animateMotion.Rotate.Should().Be("0");

        animateTransform.AttributeType.Should().Be(SvgAnimationAttributeType.Auto);
        animateTransform.CalcMode.Should().Be(SvgAnimationCalcMode.Linear);
        animateTransform.TransformType.Should().Be(SvgAnimateTransformType.Translate);
    }

    [Fact]
    public void svg_element_animation_value_api_reads_writes_and_clears_typed_attributes()
    {
        //Act
        var rectangle = new SvgRectangle();

        //Assert
        rectangle.TrySetAnimationValue("width", "25").Should().BeTrue();
        rectangle.ContainsAttribute("width").Should().BeTrue();

        var width = rectangle.GetAnimationValue("width").Should().BeOfType<SvgUnit>().Which;
        width.Value.Should().Be(25f);

        rectangle.ClearAnimationValue("width").Should().BeTrue();
        rectangle.ContainsAttribute("width").Should().BeFalse();
    }

    [Fact]
    public void animation_elements_deep_copy_preserves_concrete_types_and_children()
    {
        //Act
        var document = LoadDocument();

        //Assert
        var animate = document!.GetElementById("animate1").Should().BeOfType<SvgAnimate>().Which;
        var set = document.GetElementById("set1").Should().BeOfType<SvgSet>().Which;
        var animateColor = document.GetElementById("animateColor1").Should().BeOfType<SvgAnimateColor>().Which;
        var animateTransform = document.GetElementById("animateTransform1").Should().BeOfType<SvgAnimateTransform>().Which;
        var animateMotion = document.GetElementById("animateMotion1").Should().BeOfType<SvgAnimateMotion>().Which;
        var mpath = document.GetElementById("mpath1").Should().BeOfType<SvgMPath>().Which;

        var animateClone = animate.DeepCopy().Should().BeOfType<SvgAnimate>().Which;
        var setClone = set.DeepCopy().Should().BeOfType<SvgSet>().Which;
        var animateColorClone = animateColor.DeepCopy().Should().BeOfType<SvgAnimateColor>().Which;
        var animateTransformClone = animateTransform.DeepCopy().Should().BeOfType<SvgAnimateTransform>().Which;
        var animateMotionClone = animateMotion.DeepCopy().Should().BeOfType<SvgAnimateMotion>().Which;
        var mpathClone = mpath.DeepCopy().Should().BeOfType<SvgMPath>().Which;

        animateClone.Should().NotBeSameAs(animate);
        setClone.Should().NotBeSameAs(set);
        animateColorClone.Should().NotBeSameAs(animateColor);
        animateTransformClone.Should().NotBeSameAs(animateTransform);
        animateMotionClone.Should().NotBeSameAs(animateMotion);
        mpathClone.Should().NotBeSameAs(mpath);

        animateClone.GetXML().Should().Be(animate.GetXML());
        setClone.GetXML().Should().Be(set.GetXML());
        animateColorClone.GetXML().Should().Be(animateColor.GetXML());
        animateTransformClone.GetXML().Should().Be(animateTransform.GetXML());
        animateMotionClone.GetXML().Should().Be(animateMotion.GetXML());
        mpathClone.GetXML().Should().Be(mpath.GetXML());

        var clonedMPath = animateMotionClone.Children.Should().ContainSingle().Which.Should().BeOfType<SvgMPath>().Which;
        clonedMPath.Should().NotBeSameAs(mpath);
        clonedMPath.ReferencedPath.Should().Be(mpath.ReferencedPath);
    }

    private static SvgDocument LoadDocument()
    {
        return SvgService.FromSvg(AnimationSvg);
    }

    private const string AnimationSvg = """
        <svg xmlns="http://www.w3.org/2000/svg"
             xmlns:xlink="http://www.w3.org/1999/xlink"
             width="120"
             height="120"
             viewBox="0 0 120 120">
          <defs>
            <path id="motionPath" d="M0,0 L100,0" />
          </defs>
          <circle id="explicitTarget" cx="20" cy="20" r="5" />
          <rect id="parentRect" x="10" y="10" width="50" height="40" fill="red">
            <animate id="animate1"
                     xlink:href="#explicitTarget"
                     requiredFeatures="http://www.w3.org/TR/SVG11/feature#Animation"
                     requiredExtensions="http://example.com/ext"
                     systemLanguage="en,pl"
                     externalResourcesRequired="true"
                     begin="0s"
                     dur="2s"
                     end="5s"
                     min="1s"
                     max="10s"
                     restart="whenNotActive"
                     repeatCount="indefinite"
                     repeatDur="20s"
                     fill="freeze"
                     attributeName="cx"
                     attributeType="xml"
                     calcMode="spline"
                     values="20; 40; 60"
                     keyTimes="0;0.5;1"
                     keySplines="0.42 0 0.58 1;0.42 0 0.58 1"
                     from="20"
                     to="60"
                     by="40"
                     additive="sum"
                     accumulate="sum"
                     onbegin="beginAnimation()"
                     onend="endAnimation()"
                     onrepeat="repeatAnimation()"
                     onload="loadAnimation()" />
            <set id="set1"
                 begin="1s"
                 dur="3s"
                 attributeName="visibility"
                 to="hidden" />
            <animateColor id="animateColor1"
                          attributeName="fill"
                          from="red"
                          to="blue" />
            <animateTransform id="animateTransform1"
                              attributeName="transform"
                              type="rotate"
                              from="0 35 30"
                              to="90 35 30" />
            <animateMotion id="animateMotion1"
                           begin="0s"
                           dur="4s"
                           values="0; 0.5; 1"
                           keyTimes="0;0.5;1"
                           keySplines="0.25 0.1 0.25 1;0.25 0.1 0.25 1"
                           from="0,0"
                           to="10,10"
                           by="5,5"
                           additive="sum"
                           accumulate="sum"
                           path="M0,0 L10,10"
                           keyPoints="0;0.5;1"
                           rotate="auto"
                           origin="default">
              <mpath id="mpath1"
                     xlink:href="#motionPath"
                     externalResourcesRequired="true" />
            </animateMotion>
          </rect>
        </svg>
        """;
}
