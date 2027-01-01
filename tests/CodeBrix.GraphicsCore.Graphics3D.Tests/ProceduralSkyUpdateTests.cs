using System;
using System.Linq;
using System.Numerics;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>
/// Changing the sky of an environment that exists: every texel as in a new environment, in the same textures, in a frame
/// of its own or the caller's; what is refused; and no garbage once warm.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public class ProceduralSkyUpdateTests : IClassFixture<GraphicsGpuFixture>
{
    private const int Size = 32;
    private static readonly EnvironmentOptions Small = new EnvironmentOptions { CubeSize = 64, IrradianceSize = 8, IrradianceSourceSize = 16, PrefilteredSize = 32, PrefilteredMipLevels = 4, SpecularSampleCount = 32 };
    private readonly GraphicsGpuFixture gpu;

    public ProceduralSkyUpdateTests(GraphicsGpuFixture fixture)
    {
        gpu = fixture;
    }

    private static ProceduralSkyOptions Night => new ProceduralSkyOptions
    {
        SunDirection = new Vector3(0.7f, -0.2f, 0.3f),
        SunColor = new Color4(1f, 0.4f, 0.2f),
        SunIntensity = 0.5f,
        SunAngularRadius = 0.1f,
        ZenithColor = new Color4(0.01f, 0.01f, 0.05f),
        HorizonColor = new Color4(0.3f, 0.1f, 0.05f),
        GroundColor = new Color4(0.02f, 0.03f, 0.01f),
        Turbidity = 7f,
        Intensity = 0.8f,
    };

    /// <summary>Every texel of every level of the three cubes.</summary>
    private static float[] Texels(EnvironmentMap map) => new[] { map.RadianceArray, map.IrradianceArray, map.PrefilteredArray }
        .SelectMany(texture => Enumerable.Range(0, texture.MipLevelCount)
            .SelectMany(mip => Enumerable.Range(0, 6).SelectMany(face => TestEnvironments.ReadHalf(texture, mip, face))))
        .ToArray();

    [Fact]
    public void an_updated_sky_has_every_texel_of_a_new_one_in_the_same_textures()
    {
        //Arrange
        gpu.RequireDevice();
        GraphicsContext context = gpu.Context;
        using EnvironmentMap map = context.CreateProceduralSky(null, Small);
        using EnvironmentMap day = context.CreateProceduralSky(null, Small);
        using EnvironmentMap night = context.CreateProceduralSky(Night, Small);
        GpuTexture radiance = map.Radiance;

        //Act
        float[] before = Texels(map);
        context.UpdateProceduralSky(map, Night);
        float[] updated = Texels(map);
        using (GraphicsFrame frame = context.BeginFrame())
        {
            context.UpdateProceduralSky(frame, map, null);
            frame.Submit();
        }

        float[] back = Texels(map);

        //Assert
        before.Should().Equal(Texels(day));
        updated.Should().Equal(Texels(night));
        updated.Should().NotEqual(before);
        back.Should().Equal(before);
        map.Radiance.Should().BeSameAs(radiance);
        context.TakeErrors().Should().BeEmpty();
    }

    [Fact]
    public void an_update_in_the_callers_frame_changes_what_is_drawn_after_it()
    {
        //Arrange
        gpu.RequireDevice();
        GraphicsContext context = gpu.Context;
        using EnvironmentMap map = context.CreateProceduralSky(null, Small);
        using EnvironmentMap night = context.CreateProceduralSky(Night, Small);
        using SkyboxRenderer sky = context.CreateSkyboxRenderer();
        using HeadlessRenderTarget first = context.CreateHeadlessTarget(Size, Size, TextureFormat.RGBA16Float);
        using HeadlessRenderTarget second = context.CreateHeadlessTarget(Size, Size, TextureFormat.RGBA16Float);
        using HeadlessRenderTarget expected = context.CreateHeadlessTarget(Size, Size, TextureFormat.RGBA16Float);
        Camera camera = new Camera { Position = Vector3.Zero, Target = new Vector3(0.3f, 0.2f, -1f) };
        void Draw(GraphicsFrame frame, HeadlessRenderTarget target, EnvironmentMap environment)
        {
            using RenderPass pass = frame.BeginRenderPass(target.View, Color4.Black);
            sky.Draw(pass, camera, environment);
        }

        //Act
        using (GraphicsFrame frame = context.BeginFrame())
        {
            Draw(frame, first, map);
            context.UpdateProceduralSky(frame, map, Night);
            Draw(frame, second, map);
            Draw(frame, expected, night);
            frame.Submit();
        }

        //Assert
        second.Color.ReadPixels().Should().Equal(expected.Color.ReadPixels());
        first.Color.ReadPixels().Should().NotEqual(expected.Color.ReadPixels());
        context.TakeErrors().Should().BeEmpty();
    }

    [Fact]
    public void UpdateProceduralSky_refuses_what_it_cannot_update()
    {
        //Arrange
        gpu.RequireDevice();
        GraphicsContext context = gpu.Context;
        using EnvironmentMap panorama = context.CreateEnvironment(TestEnvironments.Constant(Vector3.One), Small);
        using EnvironmentMap map = context.CreateProceduralSky(null, Small);
        EnvironmentMap disposed = context.CreateProceduralSky(null, Small);
        context.UpdateProceduralSky(disposed, Night);
        disposed.Dispose();
        using GraphicsContext other = GraphicsContext.Create();
        using GraphicsFrame frame = context.BeginFrame();
        Action ofPanorama = () => context.UpdateProceduralSky(panorama, Night);
        Action ofDisposed = () => context.UpdateProceduralSky(disposed, Night);
        Action ofOther = () => other.UpdateProceduralSky(map, Night);
        Action ofNull = () => context.UpdateProceduralSky(null, Night);
        Action update = () => context.UpdateProceduralSky(frame, map, Night);

        //Act / Assert
        ofPanorama.Should().Throw<ArgumentException>().WithMessage("*panorama*");
        ofDisposed.Should().Throw<ObjectDisposedException>();
        ofOther.Should().Throw<ArgumentException>().WithMessage("*another context*");
        ofNull.Should().Throw<ArgumentNullException>();
        using (frame.BeginComputePass())
        {
            update.Should().Throw<InvalidOperationException>().WithMessage("*pass is still open*");
        }

        update.Should().NotThrow();
        update.Should().Throw<InvalidOperationException>().WithMessage("*once per frame*");
        frame.Submit();
        context.TakeErrors().Should().BeEmpty();
    }

    [Fact]
    public void UpdateProceduralSky_allocates_nothing_once_warm()
    {
        //Arrange
        gpu.RequireDevice();
        GraphicsContext context = gpu.Context;
        using EnvironmentMap map = context.CreateProceduralSky(null, Small);
        ProceduralSkyOptions night = Night;
        long Round()
        {
            using GraphicsFrame frame = context.BeginFrame();
            long bytes = ZeroAllocation.Measure(() => context.UpdateProceduralSky(frame, map, night));
            frame.Submit();
            return bytes;
        }

        //Act
        Round();
        Round();
        long allocated = ZeroAllocation.Minimum(Round);

        //Assert
        allocated.Should().Be(0);
    }
}
