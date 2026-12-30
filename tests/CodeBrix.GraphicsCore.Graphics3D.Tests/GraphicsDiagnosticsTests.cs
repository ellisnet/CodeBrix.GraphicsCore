using System;
using System.Collections.Concurrent;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>Engine version, build info, struct layouts, instance limits and the log callback.</summary>
[Collection(nameof(RunAloneCollection))]
public class GraphicsDiagnosticsTests : IClassFixture<GraphicsGpuFixture>
{
    private readonly GraphicsGpuFixture gpu;

    public GraphicsDiagnosticsTests(GraphicsGpuFixture fixture)
    {
        gpu = fixture;
    }

    [Fact]
    public void EngineVersion_matches_the_build_info()
    {
        AndroidLayer.Skip("the engine is another one, with its own version, build information and function states.");
        //Arrange
        gpu.RequireDevice();

        //Act
        Version version = GraphicsDiagnostics.EngineVersion;
        GraphicsBuildInfo build = GraphicsDiagnostics.BuildInfo;

        //Assert
        version.Major.Should().Be(159);
        build.EngineVersion.Should().StartWith("Dawn ");
        build.CoreVersion.Should().StartWith("Skia m" + version.Major);
        build.TargetTriple.Should().NotBeNullOrEmpty();
        build.Backends.Should().NotBeNullOrEmpty();
        build.ApiVersion.Should().Be(GraphicsDiagnostics.NativeApiVersion);
        build.ToString().Should().Contain(build.TargetTriple);
    }

    [Fact]
    public void TryGetNativeStructLayout_knows_the_limits_struct()
    {
        //Arrange
        gpu.RequireDevice();

        //Act
        bool known = GraphicsDiagnostics.TryGetNativeStructLayout("Limits", out ulong size, out ulong alignment);
        bool prefixed = GraphicsDiagnostics.TryGetNativeStructLayout("WGPULimits", out ulong prefixedSize, out _);
        bool unknown = GraphicsDiagnostics.TryGetNativeStructLayout("NoSuchStruct", out _, out _);

        //Assert
        known.Should().BeTrue();
        prefixed.Should().BeTrue();
        prefixedSize.Should().Be(size);
        size.Should().Be((ulong)System.Runtime.CompilerServices.Unsafe.SizeOf<Limits>());
        alignment.Should().Be(8UL);
        unknown.Should().BeFalse();
    }

    [Fact]
    public void Timed_waits_on_futures_are_available()
    {
        AndroidLayer.Skip("the engine has no futures.");
        //Arrange
        gpu.RequireDevice();

        //Act
        ulong count = GraphicsDiagnostics.TimedWaitAnyMaxCount;

        //Assert
        count.Should().BeGreaterThan(0UL);
    }

    private const string UnreachableCode = @"
@compute @workgroup_size(1) fn main() {
    return;
    var unused: u32 = 1u;
}
";

    [Fact]
    public void Log_callback_receives_engine_messages_at_the_chosen_level()
    {
        AndroidLayer.Skip("the engine does not log the warnings of the shader compiler.");
        //Arrange
        gpu.RequireDevice();
        ConcurrentQueue<(LogLevel Level, string Message)> messages = new ConcurrentQueue<(LogLevel, string)>();
        LogLevel previous = GraphicsDiagnostics.LogLevel;

        //Act
        try
        {
            // The engine logs a shader's compilation warnings through the device's logging callback, which this
            // library routes into the log callback: a shader with unreachable code compiles with one warning.
            GraphicsDiagnostics.LogLevel = LogLevel.Debug;
            GraphicsDiagnostics.SetLogCallback((level, message) => messages.Enqueue((level, message)));
            using (GraphicsContext context = GraphicsContext.Create())
            {
                using GpuShader shader = context.CreateShader(UnreachableCode, "unreachable");
                context.WaitIdle();
            }
        }
        finally
        {
            GraphicsDiagnostics.SetLogCallback(null);
            GraphicsDiagnostics.LogLevel = previous;
        }

        //Assert
        messages.Should().NotBeEmpty();
        messages.Should().Contain(entry => entry.Level == LogLevel.Warn && entry.Message.Contains("unreachable"));
        messages.Should().OnlyContain(entry => entry.Level <= LogLevel.Debug && entry.Level != LogLevel.Off);
    }

    [Fact]
    public void LogLevel_rejects_unknown_levels()
    {
        //Arrange / Act
        Action act = () => GraphicsDiagnostics.LogLevel = (LogLevel)42;

        //Assert
        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
