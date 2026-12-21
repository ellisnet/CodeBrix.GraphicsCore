using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// <see cref="WebGpuDevice" /> on machines with fewer adapters than the development box: only the software adapter
/// (Mesa's lavapipe), or no adapter at all. Each scenario runs in a child process whose Vulkan loader sees only the
/// chosen driver (<see cref="ChildTestProcess" />).
/// </summary>
public class RestrictedDriverScenarios
{
    [Fact]
    public void only_the_software_adapter_GpuAuto_runs_on_it_and_writes_one_notice()
    {
        if (ChildTestProcess.IsChild(nameof(only_the_software_adapter_GpuAuto_runs_on_it_and_writes_one_notice)))
        {
            RecordAttempts(WebGpuRenderPath.GpuAuto, WebGpuRenderPath.GpuAuto);
            return;
        }

        //Arrange
        string lavapipe = ChildTestProcess.RequireLavapipe();

        //Act
        Dictionary<string, string> outcome = ChildTestProcess.Run(GetType(), nameof(only_the_software_adapter_GpuAuto_runs_on_it_and_writes_one_notice), lavapipe, TestContext.Current.CancellationToken);

        //Assert
        outcome["0.active"].Should().Be("Cpu");
        outcome["0.adapterType"].Should().Be("CPU");
        outcome["0.backend"].Should().Be("Vulkan");
        outcome["1.active"].Should().Be("Cpu");
        outcome["notices"].Should().Be("1");
        outcome["notice"].Should().Contain("no hardware GPU adapter");
        outcome["notice"].Should().Contain("GpuNoFallback");
    }

    [Fact]
    public void only_the_software_adapter_GpuNoFallback_refuses_it_with_a_clear_error()
    {
        if (ChildTestProcess.IsChild(nameof(only_the_software_adapter_GpuNoFallback_refuses_it_with_a_clear_error)))
        {
            RecordAttempts(WebGpuRenderPath.GpuNoFallback);
            return;
        }

        //Arrange
        string lavapipe = ChildTestProcess.RequireLavapipe();

        //Act
        Dictionary<string, string> outcome = ChildTestProcess.Run(GetType(), nameof(only_the_software_adapter_GpuNoFallback_refuses_it_with_a_clear_error), lavapipe, TestContext.Current.CancellationToken);

        //Assert
        outcome["0.exception"].Should().Be(nameof(WgpuException));
        outcome["0.error"].Should().StartWith("No hardware GPU adapter");
        outcome["0.error"].Should().Contain("llvmpipe");
        outcome["0.error"].Should().Contain("GpuNoFallback");
        outcome["0.error"].Should().Contain("GpuAuto");
        outcome["notices"].Should().Be("0");
    }

    [Fact]
    public void only_the_software_adapter_Cpu_runs_on_it_without_a_notice()
    {
        if (ChildTestProcess.IsChild(nameof(only_the_software_adapter_Cpu_runs_on_it_without_a_notice)))
        {
            RecordAttempts(WebGpuRenderPath.Cpu);
            return;
        }

        //Arrange
        string lavapipe = ChildTestProcess.RequireLavapipe();

        //Act
        Dictionary<string, string> outcome = ChildTestProcess.Run(GetType(), nameof(only_the_software_adapter_Cpu_runs_on_it_without_a_notice), lavapipe, TestContext.Current.CancellationToken);

        //Assert
        outcome["0.active"].Should().Be("Cpu");
        outcome["0.adapterType"].Should().Be("CPU");
        outcome["notices"].Should().Be("0");
    }

    [Fact]
    public void no_adapter_at_all_every_render_path_fails_with_a_clear_error()
    {
        if (ChildTestProcess.IsChild(nameof(no_adapter_at_all_every_render_path_fails_with_a_clear_error)))
        {
            RecordAttempts(WebGpuRenderPath.GpuAuto, WebGpuRenderPath.GpuNoFallback, WebGpuRenderPath.Cpu);
            return;
        }

        //Arrange
        ChildTestProcess.RequireRestrictableVulkan();

        //Act
        Dictionary<string, string> outcome = ChildTestProcess.Run(GetType(), nameof(no_adapter_at_all_every_render_path_fails_with_a_clear_error), ChildTestProcess.MissingManifest(), TestContext.Current.CancellationToken);

        //Assert
        outcome["0.exception"].Should().Be(nameof(WgpuException));
        outcome["0.error"].Should().StartWith("No WebGPU adapter: this machine has neither a GPU (hardware adapter) nor a software adapter.");
        outcome["0.error"].Should().Contain("mesa-vulkan-drivers");
        outcome["1.exception"].Should().Be(nameof(WgpuException));
        outcome["1.error"].Should().StartWith("No hardware GPU adapter, and no software adapter either");
        outcome["1.error"].Should().Contain("GpuNoFallback");
        outcome["2.exception"].Should().Be(nameof(WgpuException));
        outcome["2.error"].Should().StartWith("No software (CPU) adapter");
        outcome["2.error"].Should().Contain("mesa-vulkan-drivers");
        outcome["notices"].Should().Be("0");
    }

    // Child side: creates one device per render path (in order), recording what ran or the exception, and every
    // notice written to Trace.
    private static void RecordAttempts(params WebGpuRenderPath[] renderPaths)
    {
        Dictionary<string, string> outcome = new Dictionary<string, string>();
        using NoticeRecorder recorder = new NoticeRecorder();
        Trace.Listeners.Add(recorder);
        try
        {
            for (int index = 0; index < renderPaths.Length; index++)
            {
                string prefix = index + ".";
                try
                {
                    using WebGpuDevice device = WebGpuDevice.Create(renderPaths[index]);
                    outcome[prefix + "active"] = device.ActiveRenderPath.ToString();
                    outcome[prefix + "adapterType"] = device.AdapterInfo.AdapterType.ToString();
                    outcome[prefix + "adapter"] = device.AdapterInfo.Name;
                    outcome[prefix + "backend"] = device.Backend.ToString();
                }
                catch (Exception exception)
                {
                    outcome[prefix + "exception"] = exception.GetType().Name;
                    outcome[prefix + "error"] = exception.Message;
                }
            }
        }
        finally
        {
            Trace.Listeners.Remove(recorder);
        }

        List<string> notices = recorder.Lines.Where(line => line.StartsWith("CodeBrix.GraphicsCore", StringComparison.Ordinal)).ToList();
        outcome["notices"] = notices.Count.ToString(CultureInfo.InvariantCulture);
        outcome["notice"] = string.Join("\n", notices);
        ChildTestProcess.WriteOutcome(outcome);
    }
}
