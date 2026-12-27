using Xunit;

namespace CodeBrix.GraphicsCore.Tests;

/// <summary>
/// Test classes that must not run beside any other test: they measure the memory of the whole process, and whatever a
/// parallel test allocates in that moment would count too. Which tests run beside each other depends on the folder the
/// test assembly is in, so such a test can pass in one checkout and fail in another.
/// </summary>
[CollectionDefinition(nameof(RunAloneCollection), DisableParallelization = true)]
public sealed class RunAloneCollection
{
}
