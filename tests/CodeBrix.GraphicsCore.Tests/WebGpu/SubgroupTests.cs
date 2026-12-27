using System;
using System.Linq;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>The standard's subgroups feature: one shader text for every engine, checked against the same sums made on the CPU.</summary>
public unsafe class SubgroupTests
{
    private const int InvocationsPerWorkgroup = 64;
    private const int Workgroups = 8;

    // Each invocation leaves the sum of its subgroup, the first member's number, its own place in the subgroup, and the size.
    private const string SumOfSubgroup =
        "enable subgroups;\n"
        + "@group(0) @binding(0) var<storage, read_write> data: array<vec4u>;\n"
        + "@compute @workgroup_size(64) fn main(@builtin(global_invocation_id) id: vec3u, @builtin(subgroup_invocation_id) place: u32, @builtin(subgroup_size) size: u32) {\n"
        + "  let sum = subgroupAdd(data[id.x].x);\n"
        + "  data[id.x] = vec4u(sum, subgroupBroadcastFirst(id.x), place, size);\n"
        + "}\n";

    [Fact]
    public void a_shader_that_enables_subgroups_adds_up_what_the_CPU_adds_up()
    {
        //Arrange
        using (GpuSession any = GpuSession.CreateForThisPlatform())
        {
            Assert.SkipWhen(any.SkipReason != null, any.SkipReason ?? string.Empty);
            Assert.SkipWhen(WebGpu.AdapterHasFeature(any.Adapter, FeatureName.Subgroups) == 0, "The adapter lacks subgroups.");
        }

        using GpuSession gpu = GpuSession.CreateWithFeatures(FeatureName.Subgroups);
        const int count = InvocationsPerWorkgroup * Workgroups;
        const ulong size = count * 16;
        uint[] numbers = Enumerable.Range(0, count).Select(index => (uint)((index * 7919) % 1000)).ToArray();
        uint[] input = numbers.SelectMany(number => new[] { number, 0u, 0u, 0u }).ToArray();
        ShaderModule module = gpu.CreateWgslModule(SumOfSubgroup);
        ComputePipeline pipeline = gpu.CreateComputePipeline(module, PipelineLayout.Null);
        BindGroupLayout layout = WebGpu.ComputePipelineGetBindGroupLayout(pipeline, 0);
        Buffer storage = gpu.CreateBuffer(BufferUsage.Storage | BufferUsage.CopySrc | BufferUsage.CopyDst, size);
        Buffer readback = gpu.CreateBuffer(BufferUsage.MapRead | BufferUsage.CopyDst, size);
        fixed (uint* data = input) WebGpu.QueueWriteBuffer(gpu.Queue, storage, 0, data, (nuint)size);
        BindGroupEntry binding = new BindGroupEntry { Binding = 0, Buffer = storage, Size = size };
        BindGroupDescriptor groupDescriptor = new BindGroupDescriptor { Layout = layout, EntryCount = 1, Entries = &binding };
        BindGroup group = WebGpu.DeviceCreateBindGroup(gpu.Device, &groupDescriptor);
        AdapterInfo info = default;
        WebGpu.AdapterGetInfo(gpu.Adapter, &info);
        (uint smallest, uint largest) = (info.SubgroupMinSize, info.SubgroupMaxSize);
        WebGpu.AdapterInfoFreeMembers(info);

        //Act
        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(gpu.Device, null);
        ComputePassEncoder pass = WebGpu.CommandEncoderBeginComputePass(encoder, null);
        WebGpu.ComputePassEncoderSetPipeline(pass, pipeline);
        WebGpu.ComputePassEncoderSetBindGroup(pass, 0, group, 0, null);
        WebGpu.ComputePassEncoderDispatchWorkgroups(pass, Workgroups, 1, 1);
        WebGpu.ComputePassEncoderEnd(pass);
        WebGpu.CommandEncoderCopyBufferToBuffer(encoder, storage, 0, readback, 0, size);
        CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
        WebGpu.QueueSubmit(gpu.Queue, 1, &commands);
        MapAsyncStatus mapped = GpuSession.MapRead(gpu.Device, readback, (nuint)size);
        uint[] output = new ReadOnlySpan<uint>(WebGpu.BufferGetConstMappedRange(readback, 0, (nuint)size), count * 4).ToArray();
        WebGpu.BufferUnmap(readback);

        //Assert
        gpu.UncapturedErrors.Should().BeEmpty();
        mapped.Should().Be(MapAsyncStatus.Success);
        (int Index, uint Sum, uint First, uint Place, uint Size)[] results = Enumerable.Range(0, count)
            .Select(index => (index, output[index * 4], output[(index * 4) + 1], output[(index * 4) + 2], output[(index * 4) + 3])).ToArray();
        foreach (IGrouping<uint, (int Index, uint Sum, uint First, uint Place, uint Size)> subgroup in results.GroupBy(result => result.First))
        {
            uint sum = (uint)subgroup.Sum(member => numbers[member.Index]);
            uint members = (uint)subgroup.Count();
            subgroup.Should().OnlyContain(member => member.Sum == sum && member.Size >= members && member.Place < member.Size && member.Index / InvocationsPerWorkgroup == subgroup.Key / InvocationsPerWorkgroup);
            subgroup.Select(member => member.Place).Should().OnlyHaveUniqueItems();
        }

        results.Should().OnlyContain(result => result.Size >= Math.Max(smallest, 1) && result.Size <= largest);
        TestContext.Current.SendDiagnosticMessage("subgroups of {0} to {1}; {2} subgroups of size {3} ran", smallest, largest, results.Select(result => result.First).Distinct().Count(), string.Join(", ", results.Select(result => result.Size).Distinct()));

        WebGpu.CommandBufferRelease(commands);
        WebGpu.ComputePassEncoderRelease(pass);
        WebGpu.CommandEncoderRelease(encoder);
        WebGpu.BindGroupRelease(group);
        WebGpu.BufferRelease(readback);
        WebGpu.BufferRelease(storage);
        WebGpu.BindGroupLayoutRelease(layout);
        WebGpu.ComputePipelineRelease(pipeline);
        WebGpu.ShaderModuleRelease(module);
    }
}
