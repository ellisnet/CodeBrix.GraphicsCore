using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

/// <summary>
/// Test classes that must not run beside any other test. Most of them measure the memory of the whole process, and whatever
/// a parallel test allocates in that moment would count too. <see cref="WebGpu.Native.Tests.SurfaceTimeLimitTests" /> makes a
/// swapchain for a window: some versions of the Vulkan loader on Linux end the process when another thread asks for the
/// adapters at that moment. Which tests run beside each other depends on the folder the test assembly is in, so such a test
/// can pass in one checkout and fail in another.
/// </summary>
[CollectionDefinition(nameof(RunAloneCollection), DisableParallelization = true)]
public sealed class RunAloneCollection
{
}
