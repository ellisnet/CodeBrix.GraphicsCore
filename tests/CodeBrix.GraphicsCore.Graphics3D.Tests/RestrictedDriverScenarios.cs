using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>
/// <see cref="GraphicsContext" /> creation on machines with fewer adapters than the development box: only the software
/// adapter (Mesa's lavapipe), or no adapter at all. Each scenario runs in a child process whose Vulkan loader sees only
/// the chosen driver (<see cref="ChildTestProcess" />).
/// </summary>
public class RestrictedDriverScenarios
{
    [Fact]
    public void only_the_software_adapter_GpuAuto_runs_on_it_and_writes_one_notice()
    {
        if (ChildTestProcess.IsChild(nameof(only_the_software_adapter_GpuAuto_runs_on_it_and_writes_one_notice)))
        {
            RecordAttempts(false, WebGpuRenderPath.GpuAuto, WebGpuRenderPath.GpuAuto);
            return;
        }

        //Arrange
        string lavapipe = ChildTestProcess.RequireLavapipe();

        //Act
        Dictionary<string, string> outcome = ChildTestProcess.Run(GetType(), nameof(only_the_software_adapter_GpuAuto_runs_on_it_and_writes_one_notice), lavapipe, TestContext.Current.CancellationToken);

        //Assert
        outcome["0.active"].Should().Be("Cpu");
        outcome["0.adapterType"].Should().Be("CPU");
        outcome["0.rendered"].Should().Be("True");
        outcome["1.active"].Should().Be("Cpu");
        outcome["notices"].Should().Be("1");
        outcome["notice"].Should().Contain("no hardware GPU adapter");
    }

    [Fact]
    public void only_the_software_adapter_GpuNoFallback_refuses_it_with_a_clear_reason()
    {
        if (ChildTestProcess.IsChild(nameof(only_the_software_adapter_GpuNoFallback_refuses_it_with_a_clear_reason)))
        {
            RecordAttempts(false, WebGpuRenderPath.GpuNoFallback);
            return;
        }

        //Arrange
        string lavapipe = ChildTestProcess.RequireLavapipe();

        //Act
        Dictionary<string, string> outcome = ChildTestProcess.Run(GetType(), nameof(only_the_software_adapter_GpuNoFallback_refuses_it_with_a_clear_reason), lavapipe, TestContext.Current.CancellationToken);

        //Assert
        outcome["0.created"].Should().Be("False");
        outcome["0.reason"].Should().StartWith("No hardware GPU adapter");
        outcome["0.reason"].Should().Contain("llvmpipe");
        outcome["0.reason"].Should().Contain("GpuNoFallback");
        outcome["0.exception"].Should().Be(nameof(GraphicsException));
        outcome["notices"].Should().Be("0");
    }

    [Fact]
    public void only_the_software_adapter_an_AdapterSelector_on_GpuAuto_falls_back_to_it()
    {
        if (ChildTestProcess.IsChild(nameof(only_the_software_adapter_an_AdapterSelector_on_GpuAuto_falls_back_to_it)))
        {
            RecordAttempts(true, WebGpuRenderPath.GpuAuto, WebGpuRenderPath.GpuNoFallback, WebGpuRenderPath.Cpu);
            return;
        }

        //Arrange
        string lavapipe = ChildTestProcess.RequireLavapipe();

        //Act
        Dictionary<string, string> outcome = ChildTestProcess.Run(GetType(), nameof(only_the_software_adapter_an_AdapterSelector_on_GpuAuto_falls_back_to_it), lavapipe, TestContext.Current.CancellationToken);

        //Assert
        outcome["0.active"].Should().Be("Cpu");
        outcome["1.created"].Should().Be("False");
        outcome["1.reason"].Should().StartWith("No hardware GPU adapter");
        outcome["2.active"].Should().Be("Cpu");
        outcome["notices"].Should().Be("1");
    }

    [Fact]
    public void no_adapter_at_all_every_render_path_fails_with_a_clear_reason()
    {
        if (ChildTestProcess.IsChild(nameof(no_adapter_at_all_every_render_path_fails_with_a_clear_reason)))
        {
            RecordAttempts(false, WebGpuRenderPath.GpuAuto, WebGpuRenderPath.GpuNoFallback, WebGpuRenderPath.Cpu);
            return;
        }

        //Arrange
        ChildTestProcess.RequireRestrictableVulkan();

        //Act
        Dictionary<string, string> outcome = ChildTestProcess.Run(GetType(), nameof(no_adapter_at_all_every_render_path_fails_with_a_clear_reason), ChildTestProcess.MissingManifest(), TestContext.Current.CancellationToken);

        //Assert
        outcome["0.created"].Should().Be("False");
        outcome["0.reason"].Should().StartWith("No WebGPU adapter: this machine has neither a GPU (hardware adapter) nor a software adapter.");
        outcome["0.reason"].Should().Contain("mesa-vulkan-drivers");
        outcome["1.created"].Should().Be("False");
        outcome["1.reason"].Should().StartWith("No hardware GPU adapter, and no software adapter either");
        outcome["2.created"].Should().Be("False");
        outcome["2.reason"].Should().StartWith("No software (CPU) adapter");
        outcome["2.reason"].Should().Contain("mesa-vulkan-drivers");
        outcome["0.exception"].Should().Be(nameof(GraphicsException));
        outcome["notices"].Should().Be("0");
    }

    // Child side: TryCreate (and Create, for the exception type) per render path, in order, optionally with an adapter
    // selector that accepts everything; records what ran, a small render, and every notice written to Trace.
    private static void RecordAttempts(bool withSelector, params WebGpuRenderPath[] renderPaths)
    {
        Dictionary<string, string> outcome = new Dictionary<string, string>();
        using NoticeRecorder recorder = new NoticeRecorder();
        Trace.Listeners.Add(recorder);
        try
        {
            for (int index = 0; index < renderPaths.Length; index++)
            {
                string prefix = index + ".";
                GraphicsContextOptions options = new GraphicsContextOptions { RenderPath = renderPaths[index] };
                if (withSelector) options.AdapterSelector = _ => true;
                bool created = GraphicsContext.TryCreate(options, out GraphicsContext context, out string reason);
                outcome[prefix + "created"] = created.ToString();
                if (created)
                {
                    using (context)
                    {
                        outcome[prefix + "active"] = context.ActiveRenderPath.ToString();
                        outcome[prefix + "adapterType"] = context.AdapterInfo.AdapterType.ToString();
                        using HeadlessRenderTarget target = context.CreateHeadlessTarget(4, 4);
                        using (GraphicsFrame frame = context.BeginFrame())
                        {
                            using (RenderPass pass = frame.BeginRenderPass(target.View, new Color4(1f, 0f, 0f, 1f)))
                            {
                            }

                            frame.Submit();
                        }

                        byte[] pixels = target.Color.ReadRgba();
                        outcome[prefix + "rendered"] = (pixels[0] == 255 && pixels[1] == 0).ToString();
                    }
                }
                else
                {
                    outcome[prefix + "reason"] = reason;
                    try
                    {
                        GraphicsContext.Create(options).Dispose();
                    }
                    catch (Exception exception)
                    {
                        outcome[prefix + "exception"] = exception.GetType().Name;
                    }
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
