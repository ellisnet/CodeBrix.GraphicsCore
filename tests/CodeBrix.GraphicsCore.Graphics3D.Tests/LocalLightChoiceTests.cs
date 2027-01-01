using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using CodeBrix.GraphicsCore.Graphics3D.Lighting;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;
using Gltf = CodeBrix.Graphics3D.Gltf2.Schema2;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>
/// The model renderer's choice of local lights for each instance: an instance that is culled by its bounds is shaded
/// with the chosen lights that reach it only, which does not change the picture. OPT-IN timing, skipped by default:
/// CODEBRIX_GRAPHICS3D_LIGHT_TIMING names a text file that receives the GPU and CPU time of a frame with and without the
/// choice.
/// </summary>
public class LocalLightChoiceTests : IClassFixture<FeatureGpuFixture>
{
    private const string TimingVariable = "CODEBRIX_GRAPHICS3D_LIGHT_TIMING";
    private readonly FeatureGpuFixture gpu;

    public LocalLightChoiceTests(FeatureGpuFixture fixture)
    {
        gpu = fixture;
    }

    private static uint Reaching(Matrix4x4 world, params LocalLight[] lights)
    {
        Vector4[] spheres = new Vector4[lights.Length];
        LocalLightShading.Reaches(lights, Enumerable.Range(0, lights.Length).ToArray(), spheres);
        return LocalLightShading.Reaching(spheres, -Vector3.One, Vector3.One, world);
    }

    private static PointLight Point(Vector3 at, float range) => new PointLight(at, Color4.White, 1f, range);

    [Fact]
    public void Reaching_sets_the_bit_of_every_light_whose_range_touches_the_box()
    {
        //Arrange
        LocalLight[] lights =
        {
            Point(new Vector3(3f, 0f, 0f), 2.1f), Point(new Vector3(3f, 0f, 0f), 1f), Point(Vector3.Zero, 0.1f),
            Point(new Vector3(4f, 4f, 4f), 3.4f), Point(new Vector3(4f, 4f, 4f), 5.3f), Point(new Vector3(900f, 0f, 0f), float.PositiveInfinity),
        };

        //Act / Assert - beside, inside, at the corner (5.2 away), without an end
        Reaching(Matrix4x4.Identity, lights).Should().Be(0b110101u);
        Reaching(Matrix4x4.CreateTranslation(-50f, 0f, 0f), lights).Should().Be(0b100000u);
        Reaching(Matrix4x4.CreateScale(1f, 0.01f, 1f) * Matrix4x4.CreateRotationZ(MathF.PI / 2f), Point(new Vector3(2f, 0f, 0f), 1f), Point(new Vector3(0f, 1.9f, 0f), 1f)).Should().Be(0b10u);
        Reaching(Matrix4x4.CreateScale(-3f, 1f, 1f), Point(new Vector3(7f, 0f, 0f), 4.1f), Point(new Vector3(7f, 0f, 0f), 2f)).Should().Be(1u);
        Reaching(new Matrix4x4(float.NaN, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f), Point(Vector3.Zero, 1f)).Should().Be(1u, "a box that is not a number keeps its lights");
    }

    /// <summary>A floor (one tile for each instance, or one big quad) with spheres on it and lights above it.</summary>
    private sealed class Scene : IDisposable
    {
        private readonly Model tile;
        private readonly Model ball;

        public Scene(GraphicsContext context, int perSide, bool oneFloor, int lights, float range, bool shadows = false, float ballSize = 0.3f)
        {
            Gltf.ModelRoot floorRoot = Gltf.ModelRoot.CreateModel();
            TestGltf.AddMesh(floorRoot, "tile", TestGltf.Material(floorRoot, "tile", new Vector4(0.8f, 0.8f, 0.8f, 1f), 0f, 0.6f), TestGltf.Quad(1f));
            tile = TestGltf.Load(context, floorRoot, "tile");
            Gltf.ModelRoot ballRoot = Gltf.ModelRoot.CreateModel();
            TestGltf.AddMesh(ballRoot, "ball", TestGltf.Material(ballRoot, "ball", new Vector4(0.9f, 0.5f, 0.3f, 1f), 0.2f, 0.4f), TestGltf.Sphere(ballSize, 12, 8));
            ball = TestGltf.Load(context, ballRoot, "ball");
            Matrix4x4 flat = Matrix4x4.CreateRotationX(-MathF.PI / 2f);
            float half = perSide * 0.5f;
            if (oneFloor) Instances.Add(tile.CreateInstance(Matrix4x4.CreateScale(perSide) * flat));
            for (int z = 0; z < perSide; z++)
            {
                for (int x = 0; x < perSide; x++)
                {
                    Vector3 at = new Vector3(x + 0.5f - half, 0f, z + 0.5f - half);
                    if (!oneFloor) Instances.Add(tile.CreateInstance(flat * Matrix4x4.CreateTranslation(at)));
                    Instances.Add(ball.CreateInstance(Matrix4x4.CreateTranslation(at + new Vector3(0f, ballSize, 0f))));
                }
            }

            Lighting = new SceneLighting { Ambient = AmbientLighting.Hemisphere, AmbientColor = new Color4(0.03f, 0.03f, 0.04f), LightIntensity = 0.1f };
            int side = (int)MathF.Ceiling(MathF.Sqrt(lights));
            for (int index = 0; index < lights; index++)
            {
                Vector3 at = new Vector3((((index % side) + 0.5f) / side * perSide) - half, 1.1f, (((index / side) + 0.5f) / side * perSide) - half);
                Color4 color = new Color4(0.4f + (0.6f * (index % 3) / 2f), 0.7f, 1f - (0.6f * (index % 4) / 3f));
                if (index % 4 == 3) Lighting.LocalLights.Add(new SpotLight(at, new Vector3(0.2f, -1f, 0.1f), color, 2f, range, 0.5f, 0.9f) { CastsShadows = shadows });
                else Lighting.LocalLights.Add(new PointLight(at, color, 1.2f, range));
            }

            Camera = new Camera { Position = new Vector3(0f, perSide * 0.62f, perSide * 0.55f), Target = new Vector3(0f, 0f, perSide * 0.03f), FarPlane = perSide * 4f };
        }

        public List<ModelInstance> Instances { get; } = new List<ModelInstance>();

        public SceneLighting Lighting { get; }

        public Camera Camera { get; }

        public void Dispose()
        {
            tile.Dispose();
            ball.Dispose();
        }
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(4, false)]
    [InlineData(1, true)]
    [InlineData(4, true)]
    public void the_choice_of_lights_does_not_change_the_picture(int samples, bool shadows)
    {
        //Arrange
        gpu.RequireDevice();
        GraphicsContext context = gpu.Context;
        using Scene scene = new Scene(context, 8, false, 16, 1.7f, shadows);
        using ModelRenderer renderer = context.CreateModelRenderer();
        renderer.FrustumCulling = true;
        byte[] Render()
        {
            using HeadlessRenderTarget target = context.CreateHeadlessTargetWithSamples(256, 256, samples, TextureFormat.RGBA8UnormSrgb);
            using (GraphicsFrame frame = context.BeginFrame())
            {
                using (RenderPass pass = frame.BeginRenderPass(target.View, Color4.Black))
                {
                    renderer.Begin(pass, scene.Camera, scene.Lighting);
                    foreach (ModelInstance instance in scene.Instances) renderer.Draw(instance);
                    renderer.End();
                }

                frame.Submit();
            }

            context.TakeErrors().Should().BeEmpty();
            return target.ReadRgba();
        }

        (int Few, int All) Count()
        {
            uint[] masks = renderer.Path.LastPlan.Instances.Take(renderer.Path.LastPlan.InstanceCount).Select(r => r.Flags >> 1).ToArray();
            return (masks.Count(m => BitOperations.PopCount(m) < 16), masks.Count(m => m == 0xFFFFu));
        }

        //Act
        renderer.Path.LightChoiceDisabled = true;
        byte[] every = Render();
        (int fewWithout, int allWithout) = Count();
        renderer.Path.LightChoiceDisabled = false;
        byte[] chosen = Render();
        (int fewWith, int allWith) = Count();
        int drawn = renderer.Path.LastPlan.InstanceCount;
        scene.Instances[scene.Instances.Count / 2].NeverCull = true;
        byte[] neverCull = Render();
        (_, int allNeverCull) = Count();

        //Assert - the lights light something, most instances have few of them, and the picture is the same
        renderer.LastLocalLightCount.Should().Be(16);
        every.Where((value, index) => index % 4 == 0 && value > 80).Count().Should().BeGreaterThan(1000);
        (fewWithout, allWithout).Should().Be((0, drawn));
        (fewWith, allWith).Should().Be((drawn, 0));
        allNeverCull.Should().Be(1, "its bounds are not trusted");
        Same(chosen);
        Same(neverCull);

        // With four samples a pixel on an outline can be shaded far outside its triangle, where a left out light reaches.
        void Same(byte[] pixels)
        {
            if (samples == 1) pixels.Should().Equal(every);
            else pixels.Where((value, index) => value != every[index]).Count().Should().BeLessThan(every.Length / 2000);
        }
    }

    [Fact]
    public void measures_the_choice_of_lights()
    {
        //Arrange
        string file = Environment.GetEnvironmentVariable(TimingVariable);
        Assert.SkipWhen(string.IsNullOrWhiteSpace(file), "Opt-in: set " + TimingVariable + " to a text file to receive frame times with and without the choice of lights for each instance.");
        gpu.RequireDevice();
        gpu.Require(FeatureName.TimestampQuery);
        GraphicsContext context = gpu.Context;
        using StreamWriter output = new StreamWriter(file);
        output.WriteLine(context.AdapterInfo.Name + ", " + context.AdapterInfo.Backend + ", 1280 x 720");
        (string Name, int PerSide, bool OneFloor, int Lights, float Range, float Ball)[] scenes =
        {
            ("many small lights, floor of tiles", 24, false, 16, 3.5f, 0.3f),
            ("many small lights, one floor", 24, true, 16, 3.5f, 0.3f),
            ("one big floor every light reaches", 24, true, 16, 80f, 0.02f),
            ("few lights (2), floor of tiles", 24, false, 2, 6f, 0.3f),
            ("8192 instances, 16 small lights", 64, false, 16, 9f, 0.3f),
        };

        foreach (int samples in new[] { 1, 4 })
        {
            foreach ((string name, int perSide, bool oneFloor, int lights, float range, float ball) in scenes)
            {
                using Scene scene = new Scene(context, perSide, oneFloor, lights, range, false, ball);
                using HeadlessRenderTarget target = context.CreateHeadlessTargetWithSamples(1280, 720, samples, TextureFormat.RGBA16Float);
                using GpuTimer timer = context.CreateTimer(1);
                (string Label, ModelRenderer Renderer)[] ways = { ("every light", context.CreateModelRenderer()), ("choice", context.CreateModelRenderer()) };
                ways[0].Renderer.Path.LightChoiceDisabled = true;
                List<double>[] gpuTimes = ways.Select(_ => new List<double>()).ToArray();
                List<double>[] cpuTimes = ways.Select(_ => new List<double>()).ToArray();
                double[] read = new double[1];
                for (int round = 0; round < 70; round++)
                {
                    for (int step = 0; step < ways.Length; step++)
                    {
                        int way = (round + step) % ways.Length;
                        ModelRenderer renderer = ways[way].Renderer;
                        renderer.FrustumCulling = true;
                        long start = Stopwatch.GetTimestamp();
                        using (GraphicsFrame frame = context.BeginFrame())
                        {
                            using (RenderPass pass = frame.BeginRenderPass(target.View, Color4.Black, 1f, new RenderPassOptions { Timestamps = timer.Pass(0) }))
                            {
                                renderer.Begin(pass, scene.Camera, scene.Lighting);
                                foreach (ModelInstance instance in scene.Instances) renderer.Draw(instance);
                                renderer.End();
                            }

                            timer.Resolve(frame);
                            frame.Submit();
                        }

                        double cpu = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                        timer.TryReadMilliseconds(read).Should().BeTrue();
                        if (round < 9) continue;
                        cpuTimes[way].Add(cpu);
                        gpuTimes[way].Add(read[0]);
                    }
                }

                output.WriteLine(name + ", " + samples + " sample(s), lights " + ways[1].Renderer.LastLocalLightCount + ", lights per instance " + ways[1].Renderer.Path.LastPlan.Instances.Take(ways[1].Renderer.Path.LastPlan.InstanceCount).Average(r => BitOperations.PopCount(r.Flags >> 1)).ToString("0.0"));
                for (int way = 0; way < ways.Length; way++)
                {
                    output.WriteLine(FormattableString.Invariant($"  {ways[way].Label,-12} GPU ms median {At(gpuTimes[way], 0.5):0.000} lower quarter {At(gpuTimes[way], 0.25):0.000}   CPU ms median {At(cpuTimes[way], 0.5):0.000} lower quarter {At(cpuTimes[way], 0.25):0.000}"));
                    ways[way].Renderer.Dispose();
                }

                output.Flush();
            }
        }

        //Assert
        context.TakeErrors().Should().BeEmpty();
    }

    private static double At(List<double> times, double part) => times.OrderBy(t => t).ElementAt((int)(times.Count * part));
}
