using System.Numerics;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>A particle system's step makes no garbage once it is warm, with one and with many emitters.</summary>
[Collection(nameof(RunAloneCollection))]
public class ParticleSystemAllocationTests : IClassFixture<GraphicsGpuFixture>
{
    private readonly GraphicsGpuFixture gpu;

    public ParticleSystemAllocationTests(GraphicsGpuFixture fixture)
    {
        gpu = fixture;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(60)]
    public void Update_allocates_nothing_once_warm(int emitters)
    {
        //Arrange
        gpu.RequireDevice();
        GraphicsContext context = gpu.Context;
        using ParticleSystem system = context.CreateParticleSystem(new ParticleSystemOptions { Capacity = 1024 });
        for (int index = 0; index < emitters; index++)
        {
            ParticleEmitter emitter = index == 0 ? system.Emitter : new ParticleEmitter();
            emitter.Position = new Vector3(index, 0f, 0f);
            emitter.Rate = 200f;
            emitter.LifetimeMin = 0.1f;
            emitter.LifetimeMax = 0.2f;
            if (index > 0) system.AddEmitter(emitter);
        }

        int alive = 0;
        long Round()
        {
            using GraphicsFrame frame = context.BeginFrame();
            long bytes = ZeroAllocation.Measure(() =>
            {
                system.Update(frame, 1.0 / 60.0);
                alive = system.AliveAtMost;
            });
            frame.Submit();
            return bytes;
        }

        //Act - longer than the longest life, so that the lists have their final size
        for (int step = 0; step < 30; step++) Round();
        long allocated = ZeroAllocation.Minimum(Round);

        //Assert
        allocated.Should().Be(0);
        alive.Should().BeGreaterThan(0);
        context.TakeErrors().Should().BeEmpty();
    }
}
