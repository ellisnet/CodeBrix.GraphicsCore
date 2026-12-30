using CodeBrix.GraphicsCore.Tests;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// <c>wgpuCodebrixSetMetalPreciseMath</c> is kept for source compatibility but Dawn has no process-wide precise-math
/// switch: the call always fails and the proc status says so.
/// </summary>
public class MetalPreciseMathTests
{
    [Fact]
    public void SetMetalPreciseMath_always_returns_an_error()
    {
        //Arrange
        NativeLibraryPresence.RequireNative();
        CodeBrixWebGpuNative.EnsureLoaded();

        //Act
        Status on = WebGpu.CodebrixSetMetalPreciseMath(1);
        Status off = WebGpu.CodebrixSetMetalPreciseMath(0);

        //Assert
        on.Should().Be(Status.Error);
        off.Should().Be(Status.Error);
    }

    [Fact]
    public void SetMetalPreciseMath_is_unsupported_in_the_proc_status_table()
    {
        AndroidLayer.Skip("the engine is another one, with its own version, build information and function states.");
        //Arrange
        NativeLibraryPresence.RequireNative();

        //Act
        CodebrixProcStatus status = CodeBrixWebGpuNative.GetProcStatus("wgpuCodebrixSetMetalPreciseMath");

        //Assert
        status.Should().Be(CodebrixProcStatus.Unsupported);
    }
}
