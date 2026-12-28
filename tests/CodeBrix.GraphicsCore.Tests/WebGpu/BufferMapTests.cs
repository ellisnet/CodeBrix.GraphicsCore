using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// <c>BufferMapAsync</c> with <see cref="Constants.WholeMapSize" /> maps from the offset to the end of the buffer
/// (the WebGPU rule wgpu-native once broke, upstream #602), and what becomes of a map when the device goes. Every test skips, with the reason, when the machine has no
/// adapter.
/// </summary>
public unsafe class BufferMapTests : IClassFixture<GpuFixture>
{
    private const int Words = 16;
    private const ulong Size = Words * sizeof(uint);

    private readonly GpuSession gpu;

    public BufferMapTests(GpuFixture fixture)
    {
        gpu = fixture.Session;
    }

    private void RequireGpu() => Assert.SkipWhen(gpu.SkipReason != null, gpu.SkipReason ?? string.Empty);

    private Buffer CreateFilledReadback(uint[] words)
    {
        Buffer upload = gpu.CreateBuffer(BufferUsage.CopySrc | BufferUsage.CopyDst, Size);
        Buffer readback = gpu.CreateBuffer(BufferUsage.MapRead | BufferUsage.CopyDst, Size);
        fixed (uint* data = words) WebGpu.QueueWriteBuffer(gpu.Queue, upload, 0, data, (nuint)Size);
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(gpu.Device, null);
        WebGpu.CommandEncoderCopyBufferToBuffer(encoder, upload, 0, readback, 0, Size);
        CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
        WebGpu.QueueSubmit(gpu.Queue, 1, &commands);
        WebGpu.CommandBufferRelease(commands);
        WebGpu.CommandEncoderRelease(encoder);
        WebGpu.BufferRelease(upload);
        return readback;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    public void BufferMapAsync_with_WholeMapSize_maps_from_the_offset_to_the_end(int offset)
    {
        //Arrange
        RequireGpu();
        gpu.ClearUncapturedErrors();
        uint[] words = Enumerable.Range(0, Words).Select(i => 0xA5000000u + (uint)i).ToArray();
        Buffer readback = CreateFilledReadback(words);
        int skipped = offset / sizeof(uint);

        //Act
        MapAsyncStatus mapped = GpuSession.MapRead(gpu.Device, readback, (nuint)offset, Constants.WholeMapSize);
        uint* range = mapped == MapAsyncStatus.Success
            ? (uint*)WebGpu.BufferGetConstMappedRange(readback, (nuint)offset, (nuint)(Size - (ulong)offset))
            : null;
        uint[] output = range == null ? Array.Empty<uint>() : new ReadOnlySpan<uint>(range, Words - skipped).ToArray();
        if (mapped == MapAsyncStatus.Success) WebGpu.BufferUnmap(readback);

        //Assert
        mapped.Should().Be(MapAsyncStatus.Success);
        output.Should().Equal(words.Skip(skipped));
        gpu.UncapturedErrors.Should().BeEmpty();
        WebGpu.BufferRelease(readback);
    }

    // The GPU still writes the buffer, so the map cannot have completed.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void a_map_pending_when_the_device_goes_is_aborted(bool byTheLastRelease)
    {
        //Arrange
        RequireGpu();
        const ulong Large = 64 * 1024 * 1024;
        Device device = GpuSession.RequestDevice(gpu.Instance, gpu.Adapter, null, out string message);
        device.IsNull.Should().BeFalse(message);
        Queue queue = WebGpu.DeviceGetQueue(device);
        BufferDescriptor descriptor = new BufferDescriptor { Usage = BufferUsage.CopySrc | BufferUsage.CopyDst, Size = Large };
        Buffer one = WebGpu.DeviceCreateBuffer(device, &descriptor);
        Buffer other = WebGpu.DeviceCreateBuffer(device, &descriptor);
        descriptor.Usage = BufferUsage.MapRead | BufferUsage.CopyDst;
        Buffer readback = WebGpu.DeviceCreateBuffer(device, &descriptor);
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(device, null);
        for (int copy = 0; copy < 10; copy++) WebGpu.CommandEncoderCopyBufferToBuffer(encoder, copy % 2 == 0 ? one : other, 0, copy % 2 == 0 ? other : one, 0, Large);
        WebGpu.CommandEncoderCopyBufferToBuffer(encoder, one, 0, readback, 0, Large);
        CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
        WebGpu.QueueSubmit(queue, 1, &commands);
        int status = 0;
        BufferMapCallbackInfo info = new BufferMapCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnMapped, Userdata1 = &status };

        //Act
        WebGpu.BufferMapAsync(readback, MapMode.Read, 0, (nuint)Large, info);
        int before = Volatile.Read(ref status);
        if (byTheLastRelease)
        {
            WebGpu.QueueRelease(queue);
            WebGpu.DeviceRelease(device);
        }
        else
        {
            WebGpu.DeviceDestroy(device);
        }

        // An engine can report it only when the GPU has finished the copies, so this waits for a time, not for a number of polls.
        for (Stopwatch waiting = Stopwatch.StartNew(); Volatile.Read(ref status) == 0 && waiting.Elapsed < TimeSpan.FromSeconds(10);)
        {
            if (!byTheLastRelease) WebGpu.DevicePoll(device, 0, null);
            WebGpu.InstanceProcessEvents(gpu.Instance);
            if (Volatile.Read(ref status) == 0) Thread.Sleep(1);
        }

        //Assert
        before.Should().Be(0);
        ((MapAsyncStatus)status).Should().Be(MapAsyncStatus.Aborted);
        ((IntPtr)WebGpu.BufferGetConstMappedRange(readback, 0, 64)).Should().Be(IntPtr.Zero);
        WebGpu.CommandBufferRelease(commands);
        WebGpu.CommandEncoderRelease(encoder);
        WebGpu.BufferRelease(one);
        WebGpu.BufferRelease(other);
        WebGpu.BufferRelease(readback);
        if (byTheLastRelease) return;
        WebGpu.QueueRelease(queue);
        WebGpu.DeviceRelease(device);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnMapped(MapAsyncStatus status, StringView message, void* result, void* unused) => Volatile.Write(ref *(int*)result, (int)status);
}
