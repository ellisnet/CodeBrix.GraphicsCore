using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// Buffers over the application's own memory (<see cref="BufferHostMappedPointer" />) and the loss of their device: in
/// every order of calls the process goes on, and the dispose callback, which frees the memory here, runs exactly once.
/// Each test runs all orders in a child process, because an engine that gets one wrong ends the process.
/// </summary>
public sealed unsafe class HostMappedBufferTests
{
    // What an application can do, in order. lose: the engine finds the device lost. destroy: wgpuDeviceDestroy.
    // work: a submitted copy out of the buffer, which may still run at the next step. drop: the last reference of the
    // buffer goes. end: wgpuBufferDestroy. release: the last reference of the device goes.
    private static readonly string[] Orders =
    {
        "drop poll release", "drop release", "release drop", "work drop poll release", "end drop release",
        "lose poll drop release", "lose poll drop poll release", "lose poll poll drop poll poll release",
        "lose drop poll release", "lose drop release", "lose poll release drop", "lose release drop",
        "drop lose poll release", "drop lose release", "lose poll end drop release", "lose poll end poll release drop",
        "lose events drop events release", "work lose poll drop release", "work drop lose poll release", "work lose drop release",
        "destroy poll drop release", "destroy drop release", "destroy release drop", "drop destroy release",
        "lose poll destroy drop release", "lose poll drop destroy poll release", "lose poll queue drop release",
    };

    [Fact]
    public void Every_order_of_calls_after_a_loss_runs_the_dispose_callback_once_on_the_GPU()
        => Check(nameof(Every_order_of_calls_after_a_loss_runs_the_dispose_callback_once_on_the_GPU), WebGpuRenderPath.GpuNoFallback);

    [Fact]
    public void Every_order_of_calls_after_a_loss_runs_the_dispose_callback_once_on_the_software_adapter()
        => Check(nameof(Every_order_of_calls_after_a_loss_runs_the_dispose_callback_once_on_the_software_adapter), WebGpuRenderPath.Cpu);

    private static void Check(string scenario, WebGpuRenderPath renderPath)
    {
        if (ChildTestProcess.IsChild(scenario))
        {
            RunOrders(renderPath);
            return;
        }

        //Arrange
        if (renderPath == WebGpuRenderPath.Cpu) AdapterInventory.RequireSoftware();
        else AdapterInventory.RequireHardware();
        using (WebGpuDevice gpu = WebGpuDevice.Create(renderPath))
        {
            Assert.SkipWhen(WebGpu.AdapterHasFeature(gpu.Adapter, WebGpuExtendedFeatures.HostMappedPointer) == 0, "The adapter has no buffers over the application's memory.");
        }

        //Act
        (int exitCode, Dictionary<string, string> outcome, string log) = ChildTestProcess.RunUnrestricted(typeof(HostMappedBufferTests), scenario, TestContext.Current.CancellationToken);

        //Assert
        List<string> wrong = Orders.Where(order => outcome == null || !outcome.TryGetValue(order, out string result) || result != "once")
            .Select(order => order + ": " + (outcome != null && outcome.TryGetValue(order, out string result) ? result : "not reached")).ToList();
        string.Join("; ", wrong).Should().BeEmpty();
        Assert.True(exitCode == 0, "exit code " + exitCode + ":\n" + log);
    }

    // The memory still belongs to the application then, so the callback must not come. The first address does not pass the
    // validation; the second does, and nothing is there, so the graphics driver refuses it.
    [Theory]
    [InlineData(0x10010)]
    [InlineData(0x10000)]
    public void a_buffer_that_cannot_be_made_does_not_call_back(long address)
    {
        //Arrange
        Assert.SkipWhen(address % 4096 == 0 && OperatingSystem.IsMacOS(), "Metal does not look at the memory here.");
        Memory memory = default;
        BufferHostMappedPointer host = new BufferHostMappedPointer { Pointer = (void*)address, DisposeCallback = &OnRefused, Userdata = &memory };
        host.Chain.SType = BufferHostMappedPointer.StructType;
        BufferDescriptor descriptor = new BufferDescriptor { NextInChain = &host.Chain, Usage = BufferUsage.CopySrc, Size = 256 * 1024 };
        int errors;

        //Act
        using (GpuSession session = GpuSession.CreateWithFeatures(WebGpuExtendedFeatures.HostMappedPointer))
        {
            Assert.SkipWhen(session.SkipReason != null, session.SkipReason ?? string.Empty);
            Buffer buffer = WebGpu.DeviceCreateBuffer(session.Device, &descriptor);
            WebGpu.DevicePoll(session.Device, 0, null);
            WebGpu.InstanceProcessEvents(session.Instance);
            errors = session.UncapturedErrors.Count + session.DeviceLostCount;
            WebGpu.BufferRelease(buffer);
        }

        //Assert
        errors.Should().BeGreaterThan(0);
        memory.Calls.Should().Be(0);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnRefused(void* userdata) => ((Memory*)userdata)->Calls++;

    // Child side. The outcome is written before and after each order, so it names the one that ended the process.
    private static void RunOrders(WebGpuRenderPath renderPath)
    {
        Dictionary<string, string> outcome = new Dictionary<string, string>();
        foreach (string order in Orders)
        {
            outcome[order] = "ended the process";
            ChildTestProcess.WriteOutcome(outcome);
            outcome[order] = RunOrder(renderPath, order);
            ChildTestProcess.WriteOutcome(outcome);
        }
    }

    // "once", or how often the callback had run after each step.
    private static string RunOrder(WebGpuRenderPath renderPath, string order)
    {
        const ulong Size = 256 * 1024; // a multiple of every platform's alignment
        InstanceExtras extras = new InstanceExtras { Backends = GpuSession.PlatformBackend };
        extras.Chain.SType = InstanceExtras.StructType;
        InstanceDescriptor instanceDescriptor = new InstanceDescriptor { NextInChain = &extras.Chain };
        Instance instance = WebGpu.CreateInstance(&instanceDescriptor);
        Adapter adapter = WebGpuAdapters.RequestAdapter(instance, renderPath, default, out _);
        FeatureName feature = WebGpuExtendedFeatures.HostMappedPointer;
        DeviceDescriptor deviceDescriptor = new DeviceDescriptor { RequiredFeatureCount = 1, RequiredFeatures = &feature };
        Device device = GpuSession.RequestDevice(instance, adapter, &deviceDescriptor, out string message);
        if (device.IsNull) return "no device: " + message;
        Queue queue = WebGpu.DeviceGetQueue(device);

        Memory memory = new Memory { Pointer = Allocate((nuint)Size) };
        BufferHostMappedPointer host = new BufferHostMappedPointer { Pointer = memory.Pointer, DisposeCallback = &OnDispose, Userdata = &memory };
        host.Chain.SType = BufferHostMappedPointer.StructType;
        BufferDescriptor descriptor = new BufferDescriptor { NextInChain = &host.Chain, Usage = BufferUsage.CopySrc | BufferUsage.CopyDst, Size = Size };
        Buffer buffer = WebGpu.DeviceCreateBuffer(device, &descriptor);

        List<string> calls = new List<string> { "created " + memory.Calls };
        bool wrong = memory.Calls != 0;
        bool gone = false; // whether anything has ended the buffer yet; before that the callback must not come
        foreach (string step in order.Split(' ').Append("events"))
        {
            switch (step)
            {
                case "lose": Lose(device); break;
                case "destroy": WebGpu.DeviceDestroy(device); gone = true; break;
                case "poll": WebGpu.DevicePoll(device, 0, null); break;
                case "events": WebGpu.InstanceProcessEvents(instance); break;
                case "work": Copy(device, queue, buffer, Size); break;
                case "end": WebGpu.BufferDestroy(buffer); gone = true; break;
                case "drop": WebGpu.BufferRelease(buffer); gone = true; break;
                case "queue": WebGpu.QueueRelease(queue); queue = Queue.Null; break;
                case "release":
                    if (!queue.IsNull) WebGpu.QueueRelease(queue);
                    WebGpu.DeviceRelease(device);
                    gone = true;
                    wrong |= memory.Calls != 1 && !OperatingSystem.IsMacOS(); // nothing can run it later, except on Metal
                    break;
                default: throw new InvalidOperationException(step);
            }

            calls.Add(step + " " + memory.Calls);
            wrong |= memory.Calls > (gone ? 1 : 0);
        }

        // Metal says itself when it no longer uses the memory: a moment after the last command buffer has finished.
        for (int attempt = 0; attempt < 2000 && memory.Calls == 0 && OperatingSystem.IsMacOS(); attempt++)
        {
            Thread.Sleep(1);
            WebGpu.InstanceProcessEvents(instance);
        }

        WebGpu.AdapterRelease(adapter);
        WebGpu.InstanceRelease(instance);
        return wrong || memory.Calls != 1 ? string.Join(", ", calls) : "once";
    }

    // A loss as the engine reports one it finds itself. Not in the WebGPU API: Dawn exports it for tests.
    private static void Lose(Device device)
    {
        fixed (byte* name = "wgpuDeviceForceLoss"u8)
        fixed (byte* message = "lost by the test"u8)
        {
            delegate* unmanaged[Cdecl]<Device, DeviceLostReason, StringView, void> forceLoss =
                (delegate* unmanaged[Cdecl]<Device, DeviceLostReason, StringView, void>)WebGpu.GetProcAddress(WgpuString.FromPinned(name, 19));
            forceLoss(device, DeviceLostReason.Unknown, WgpuString.FromPinned(message, 16));
        }
    }

    private static void Copy(Device device, Queue queue, Buffer source, ulong size)
    {
        BufferDescriptor descriptor = new BufferDescriptor { Usage = BufferUsage.CopyDst, Size = size };
        Buffer target = WebGpu.DeviceCreateBuffer(device, &descriptor);
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(device, null);
        for (int i = 0; i < 100; i++) WebGpu.CommandEncoderCopyBufferToBuffer(encoder, source, 0, target, 0, size);
        CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
        WebGpu.QueueSubmit(queue, 1, &commands);
        WebGpu.CommandBufferRelease(commands);
        WebGpu.CommandEncoderRelease(encoder);
        WebGpu.BufferRelease(target);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnDispose(void* userdata)
    {
        Memory* memory = (Memory*)userdata;
        if (++memory->Calls == 1) Free(memory->Pointer);
    }

    // Direct3D 12 takes only memory that is a whole allocation of VirtualAlloc.
    private static void* Allocate(nuint size)
    {
        void* memory = OperatingSystem.IsWindows() ? VirtualAlloc(null, size, 0x3000 /* MEM_COMMIT | MEM_RESERVE */, 4 /* PAGE_READWRITE */) : NativeMemory.AlignedAlloc(size, 64 * 1024);
        if (memory == null) throw new OutOfMemoryException();
        return memory;
    }

    private static void Free(void* memory)
    {
        if (OperatingSystem.IsWindows()) VirtualFree(memory, 0, 0x8000 /* MEM_RELEASE */);
        else NativeMemory.AlignedFree(memory);
    }

    [DllImport("kernel32")]
    private static extern void* VirtualAlloc(void* address, nuint size, uint allocationType, uint protection);

    [DllImport("kernel32")]
    private static extern int VirtualFree(void* address, nuint size, uint freeType);

    private struct Memory
    {
        public void* Pointer;
        public int Calls;
    }
}
