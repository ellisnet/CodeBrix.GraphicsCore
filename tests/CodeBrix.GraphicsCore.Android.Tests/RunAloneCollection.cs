using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>For tests that count the handles of the whole process: nothing runs beside them.</summary>
[CollectionDefinition(nameof(RunAloneCollection), DisableParallelization = true)]
public sealed class RunAloneCollection
{
}
