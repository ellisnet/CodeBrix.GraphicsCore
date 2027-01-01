using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>
/// Test classes that must not run beside any other test, so this collection runs on its own (after the parallel ones,
/// one class at a time):
/// <list type="bullet">
/// <item>Tests that change the PROCESS-WIDE native log level and log callback (<see cref="GraphicsDiagnostics" />): the
/// engine calls the callback on whichever thread makes a WebGPU call, so while one is installed every other test's WebGPU
/// calls allocate the log messages on their own threads.</item>
/// <item>Tests that measure "allocates nothing once warm" with <see cref="System.GC.GetAllocatedBytesForCurrentThread" />:
/// while other test classes run in parallel, that per-thread figure now and then jumps by the unused rest of the thread's
/// allocation quantum (just under 8 KB) in a window where the thread allocates nothing - in arbitrary statements, with no
/// garbage collection in between, never when the tests run alone - and such a test fails without a real allocation.
/// Running alone makes that rare but not impossible on a busy machine, so these tests also measure through
/// <see cref="ZeroAllocation" /> (several independent measurements, the smallest must be zero).</item>
/// <item>Tests that make a swapchain for a window (<see cref="WindowSurfaceTests" />): some versions of the Vulkan loader on
/// Linux end the process when one thread makes a swapchain while another one makes a graphics context.</item>
/// <item>Tests that change the decoding configuration all images share (<see cref="ImageUploadTests" />): adding a format to
/// it while another test looks one up by its file extension makes that other test fail.</item>
/// </list>
/// </summary>
[CollectionDefinition(nameof(RunAloneCollection), DisableParallelization = true)]
public sealed class RunAloneCollection
{
}
