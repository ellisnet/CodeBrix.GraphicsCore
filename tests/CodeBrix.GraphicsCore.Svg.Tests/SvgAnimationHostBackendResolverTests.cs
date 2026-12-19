using CodeBrix.SvgParse;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests; //Was previously: namespace Svg.Skia.UnitTests;

public class SvgAnimationHostBackendResolverTests
{
    [Fact]
    public void resolve_default_prefers_render_loop()
    {
        //Arrange
        var capabilities = new SvgAnimationHostBackendCapabilities(
            isHostReady: true,
            supportsDispatcherTimer: true,
            supportsRenderLoop: true,
            supportsNativeComposition: false);

        //Act
        var resolution = SvgAnimationHostBackendResolver.Resolve(
            SvgAnimationHostBackend.Default,
            capabilities,
            hasAnimations: true);

        //Assert
        resolution.ActualBackend.Should().Be(SvgAnimationHostBackend.RenderLoop);
        resolution.FallbackReason.Should().BeNull();
        resolution.IsFallback.Should().BeFalse();
    }

    [Fact]
    public void resolve_render_loop_falls_back_to_dispatcher_timer()
    {
        //Arrange
        var capabilities = new SvgAnimationHostBackendCapabilities(
            isHostReady: true,
            supportsDispatcherTimer: true,
            supportsRenderLoop: false,
            supportsNativeComposition: false);

        //Act
        var resolution = SvgAnimationHostBackendResolver.Resolve(
            SvgAnimationHostBackend.RenderLoop,
            capabilities,
            hasAnimations: true);

        //Assert
        resolution.ActualBackend.Should().Be(SvgAnimationHostBackend.DispatcherTimer);
        resolution.FallbackReason.Should().Be("Render-loop animation playback is unavailable; falling back to dispatcher timer.");
        resolution.IsFallback.Should().BeTrue();
    }

    [Fact]
    public void resolve_default_falls_back_to_manual_when_host_is_not_ready()
    {
        //Arrange
        var capabilities = new SvgAnimationHostBackendCapabilities(
            isHostReady: false,
            supportsDispatcherTimer: false,
            supportsRenderLoop: false,
            supportsNativeComposition: false);

        //Act
        var resolution = SvgAnimationHostBackendResolver.Resolve(
            SvgAnimationHostBackend.Default,
            capabilities,
            hasAnimations: true);

        //Assert
        resolution.ActualBackend.Should().Be(SvgAnimationHostBackend.Manual);
        resolution.FallbackReason.Should().Be("Animation playback requires an attached UI host.");
        resolution.IsFallback.Should().BeTrue();
    }

    [Fact]
    public void resolve_no_animations_falls_back_to_manual()
    {
        //Arrange
        var capabilities = new SvgAnimationHostBackendCapabilities(
            isHostReady: true,
            supportsDispatcherTimer: true,
            supportsRenderLoop: true,
            supportsNativeComposition: false);

        //Act
        var resolution = SvgAnimationHostBackendResolver.Resolve(
            SvgAnimationHostBackend.DispatcherTimer,
            capabilities,
            hasAnimations: false);

        //Assert
        resolution.ActualBackend.Should().Be(SvgAnimationHostBackend.Manual);
        resolution.FallbackReason.Should().Be("SVG source does not contain animation elements.");
        resolution.IsFallback.Should().BeTrue();
    }

    [Fact]
    public void resolve_manual_remains_manual_without_fallback()
    {
        //Arrange
        var capabilities = new SvgAnimationHostBackendCapabilities(
            isHostReady: false,
            supportsDispatcherTimer: false,
            supportsRenderLoop: false,
            supportsNativeComposition: false);

        //Act
        var resolution = SvgAnimationHostBackendResolver.Resolve(
            SvgAnimationHostBackend.Manual,
            capabilities,
            hasAnimations: false);

        //Assert
        resolution.ActualBackend.Should().Be(SvgAnimationHostBackend.Manual);
        resolution.FallbackReason.Should().BeNull();
        resolution.IsFallback.Should().BeFalse();
    }

    [Fact]
    public void resolve_default_prefers_native_composition_when_supported()
    {
        //Arrange
        var capabilities = new SvgAnimationHostBackendCapabilities(
            isHostReady: true,
            supportsDispatcherTimer: true,
            supportsRenderLoop: true,
            supportsNativeComposition: true);

        //Act
        var resolution = SvgAnimationHostBackendResolver.Resolve(
            SvgAnimationHostBackend.Default,
            capabilities,
            hasAnimations: true);

        //Assert
        resolution.ActualBackend.Should().Be(SvgAnimationHostBackend.NativeComposition);
        resolution.FallbackReason.Should().BeNull();
        resolution.IsFallback.Should().BeFalse();
    }

    [Fact]
    public void resolve_native_composition_falls_back_to_render_loop()
    {
        //Arrange
        var capabilities = new SvgAnimationHostBackendCapabilities(
            isHostReady: true,
            supportsDispatcherTimer: true,
            supportsRenderLoop: true,
            supportsNativeComposition: false);

        //Act
        var resolution = SvgAnimationHostBackendResolver.Resolve(
            SvgAnimationHostBackend.NativeComposition,
            capabilities,
            hasAnimations: true);

        //Assert
        resolution.ActualBackend.Should().Be(SvgAnimationHostBackend.RenderLoop);
        resolution.FallbackReason.Should().Be("Native composition animation playback is unavailable; falling back to render loop.");
        resolution.IsFallback.Should().BeTrue();
    }
}
