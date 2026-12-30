using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>WGSL compilation and its diagnostics.</summary>
public class GpuShaderTests : IClassFixture<GraphicsGpuFixture>
{
    private const string Valid = "@compute @workgroup_size(1) fn main() { }\n";
    private const string Broken = "@compute @workgroup_size(1)\nfn main() {\n    let x: f32 = undefined_name;\n}\n";

    private readonly GraphicsGpuFixture gpu;

    public GpuShaderTests(GraphicsGpuFixture fixture)
    {
        gpu = fixture;
    }

    [Fact]
    public void CreateShader_compiles_valid_wgsl()
    {
        //Arrange
        gpu.RequireDevice();

        //Act
        using GpuShader shader = gpu.Context.CreateShader(Valid, "valid");

        //Assert
        shader.Handle.IsNull.Should().BeFalse();
        shader.Source.Should().Be(Valid);
        shader.Label.Should().Be("valid");
    }

    [Fact]
    public void CreateShader_throws_with_the_compiler_diagnostics()
    {
        //Arrange
        gpu.RequireDevice();

        //Act
        Action act = () => gpu.Context.CreateShader(Broken, "broken");

        //Assert
        ShaderCompilationException exception = act.Should().Throw<ShaderCompilationException>().Which;
        exception.Label.Should().Be("broken");
        exception.Diagnostics.Should().Contain("undefined_name");
        exception.Message.Should().Contain("broken");
        gpu.Context.TakeErrors().Should().BeEmpty();
    }

    [Fact]
    public void TryCreateShader_reports_instead_of_throwing()
    {
        //Arrange
        gpu.RequireDevice();
        int live = gpu.Context.LiveResourceCount;

        //Act
        bool compiled = gpu.Context.TryCreateShader(Broken, null, out GpuShader shader, out string diagnostics);

        //Assert
        compiled.Should().BeFalse();
        shader.Should().BeNull();
        diagnostics.Should().NotBeNullOrEmpty();
        gpu.Context.LiveResourceCount.Should().Be(live);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SpirV_is_refused_with_what_to_do_instead(bool passthrough)
    {
        //Arrange
        gpu.RequireDevice();
        int live = gpu.Context.LiveResourceCount;

        //Act
        Action act = () =>
        {
            if (passthrough) gpu.Context.CreateShaderFromSpirVPassthrough(TestShaders.EmptyComputeSpirV, "spirv");
            else gpu.Context.CreateShaderFromSpirV(TestShaders.EmptyComputeSpirV, "spirv");
        };

        //Assert
        ShaderCompilationException exception = act.Should().Throw<ShaderCompilationException>().Which;
        exception.Label.Should().Be("spirv");
        exception.Message.Should().StartWith("The SPIR-V shader 'spirv' was refused:");
        exception.Diagnostics.Should().Contain("This library does not accept SPIR-V").And.Contain("ShaderTranslator.Translate");
        gpu.Context.LiveResourceCount.Should().Be(live);
        gpu.Context.TakeErrors().Should().BeEmpty();
    }

    [Fact]
    public void Trusted_shader_without_runtime_checks_runs()
    {
        //Arrange
        gpu.RequireDevice();
        GraphicsContext context = gpu.Context;
        using GpuShader shader = context.CreateShaderTrusted(TestShaders.Doubler, ShaderRuntimeChecks.None, "trusted");
        using GpuComputePipeline pipeline = context.CreateComputePipeline(shader).Build();
        using GpuBindGroupLayout layout = pipeline.GetBindGroupLayout(0);
        using GpuBuffer data = context.CreateStorageBuffer<uint>(new uint[] { 4, 5 });
        using GpuBindGroup group = context.CreateBindGroup(layout, BindingEntry.ForBuffer(0, data));

        //Act
        using (GraphicsFrame frame = context.BeginFrame())
        {
            using (ComputePass pass = frame.BeginComputePass())
            {
                pass.SetPipeline(pipeline);
                pass.SetBindGroup(0, group);
                pass.Dispatch(1);
            }

            frame.Submit();
        }

        //Assert
        shader.Language.Should().Be(ShaderLanguage.Wgsl);
        shader.Source.Should().Be(TestShaders.Doubler);
        data.Read<uint>().Should().Equal(8u, 10u);
    }
}
