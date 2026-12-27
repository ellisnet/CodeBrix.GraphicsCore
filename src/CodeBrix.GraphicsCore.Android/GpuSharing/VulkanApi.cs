using System;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.WebGpu.Native;
using Engine = CodeBrix.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>
/// The Vulkan objects behind a WebGPU device and the few functions of the operating system's Vulkan loader the
/// sharing code calls itself. Every address comes from the loader's <c>vkGetInstanceProcAddr</c>, which the WebGPU
/// device hands out; no library is loaded by name.
/// </summary>
internal sealed unsafe class VulkanApi
{
    internal const int Success = 0;
    internal const int NotReady = 1;
    internal const int Timeout = 2;
    internal const int ErrorDeviceLost = -4;

    internal const int LayoutColorAttachment = 2;
    internal const int LayoutShaderReadOnly = 5;

    internal const uint UsageTransferSrc = 0x1;
    internal const uint UsageTransferDst = 0x2;
    internal const uint UsageSampled = 0x4;
    internal const uint UsageStorage = 0x8;
    internal const uint UsageColorAttachment = 0x10;
    internal const uint UsageInputAttachment = 0x80;
    internal const uint CreateMutableFormat = 0x8;

    internal const uint ApiVersion11 = (1u << 22) | (1u << 12);

    private const uint StageColorAttachmentOutput = 0x400;
    private const uint StageAllCommands = 0x10000;
    private const uint AccessColorAttachmentWrite = 0x100;
    private const uint AccessMemoryRead = 0x8000;
    private const uint AccessMemoryWrite = 0x10000;
    private const uint SimultaneousUse = 0x4;

    private readonly delegate* unmanaged<IntPtr, byte*, IntPtr> getInstanceProcAddr;
    private readonly delegate* unmanaged<IntPtr, byte*, IntPtr> getDeviceProcAddr;
    private readonly delegate* unmanaged<IntPtr, FenceCreateInfo*, void*, ulong*, int> createFence;
    private readonly delegate* unmanaged<IntPtr, ulong, void*, void> destroyFence;
    private readonly delegate* unmanaged<IntPtr, ulong, int> getFenceStatus;
    private readonly delegate* unmanaged<IntPtr, uint, ulong*, uint, ulong, int> waitForFences;
    private readonly delegate* unmanaged<IntPtr, uint, void*, ulong, int> queueSubmit;
    private ulong commandPool;
    private IntPtr colorWriteBarrier;

    private VulkanApi(in CodebrixVulkanDeviceInfo info)
    {
        Instance = (IntPtr)info.Instance;
        PhysicalDevice = (IntPtr)info.PhysicalDevice;
        Device = (IntPtr)info.Device;
        Queue = (IntPtr)info.Queue;
        QueueFamilyIndex = info.QueueFamilyIndex;
        SkiaApiVersion = info.InstanceApiVersion;
        getInstanceProcAddr = (delegate* unmanaged<IntPtr, byte*, IntPtr>)info.GetInstanceProcAddr;
        getDeviceProcAddr = (delegate* unmanaged<IntPtr, byte*, IntPtr>)InstanceProc("vkGetDeviceProcAddr");

        createFence = (delegate* unmanaged<IntPtr, FenceCreateInfo*, void*, ulong*, int>)DeviceProc("vkCreateFence");
        destroyFence = (delegate* unmanaged<IntPtr, ulong, void*, void>)DeviceProc("vkDestroyFence");
        getFenceStatus = (delegate* unmanaged<IntPtr, ulong, int>)DeviceProc("vkGetFenceStatus");
        waitForFences = (delegate* unmanaged<IntPtr, uint, ulong*, uint, ulong, int>)DeviceProc("vkWaitForFences");
        queueSubmit = (delegate* unmanaged<IntPtr, uint, void*, ulong, int>)DeviceProc("vkQueueSubmit");
    }

    internal IntPtr Instance { get; }

    internal IntPtr PhysicalDevice { get; }

    internal IntPtr Device { get; }

    internal IntPtr Queue { get; }

    internal uint QueueFamilyIndex { get; }

    /// <summary>
    /// The version the instance was made for, which is the highest Skia may use. Skia lowers it to the device's own. With 1.2 or
    /// more it can read the driver's name and version and apply its fixes for driver faults.
    /// </summary>
    internal uint SkiaApiVersion { get; }

    /// <summary>Reads the Vulkan objects of a WebGPU device; null when the device does not run on Vulkan.</summary>
    internal static VulkanApi FromDevice(Device device)
    {
        CodebrixVulkanDeviceInfo info = default;
        return Engine.CodebrixDeviceGetVulkanInfo(device, &info) == Status.Success ? new VulkanApi(info) : null;
    }

    /// <summary>The lookup Skia is given (the shape of <c>SKGraphiteVkGetProcedureAddressDelegate</c>).</summary>
    internal IntPtr Resolve(string name, IntPtr instance, IntPtr device)
    {
        if (device != IntPtr.Zero)
        {
            IntPtr address = Lookup(getDeviceProcAddr, device, name);
            if (address != IntPtr.Zero) return address;
        }

        return Lookup(getInstanceProcAddr, instance, name);
    }

    internal ulong CreateFence()
    {
        FenceCreateInfo info = new FenceCreateInfo { Type = 8 };
        ulong fence = 0;
        return createFence(Device, &info, null, &fence) == Success ? fence : 0;
    }

    internal void DestroyFence(ulong fence) => destroyFence(Device, fence, null);

    internal int FenceStatus(ulong fence) => getFenceStatus(Device, fence);

    internal int WaitFence(ulong fence, ulong nanoseconds) => waitForFences(Device, 1, &fence, 1, nanoseconds);

    /// <summary>Submits no work, only a fence that signals once everything submitted to the queue before it is finished. The queue lock must be held.</summary>
    internal int SubmitFence(ulong fence) => queueSubmit(Queue, 0, null, fence);

    /// <summary>
    /// Submits a barrier behind every color attachment written so far: whatever follows on the queue waits for them, layout changes
    /// included. The queue lock must be held.
    /// </summary>
    /// <returns>The <c>VkResult</c>.</returns>
    internal int SubmitColorWriteBarrier()
    {
        if (colorWriteBarrier == IntPtr.Zero)
        {
            MemoryBarrier barrier = new MemoryBarrier { Type = 46, SourceAccess = AccessColorAttachmentWrite, DestinationAccess = AccessMemoryRead | AccessMemoryWrite };
            int result = Record(StageColorAttachmentOutput, &barrier, null, 0, out colorWriteBarrier);
            if (result != Success) return result;
        }

        return SubmitCommands(colorWriteBarrier);
    }

    private int SubmitCommands(IntPtr commands)
    {
        SubmitInfo submit = new SubmitInfo { Type = 4, CommandBufferCount = 1, CommandBuffers = &commands };
        return queueSubmit(Queue, 1, &submit, 0);
    }

    /// <summary>
    /// Submits a change of layout for images whose layout is not known. Their content is lost. The queue lock must be held.
    /// </summary>
    /// <param name="attachments">The images to draw into.</param>
    /// <param name="sampled">The images to sample.</param>
    /// <returns>The <c>VkResult</c>.</returns>
    internal int SubmitDiscard(ulong[] attachments, ulong[] sampled)
    {
        ImageMemoryBarrier[] barriers = new ImageMemoryBarrier[attachments.Length + sampled.Length];
        for (int index = 0; index < barriers.Length; index++)
        {
            bool draw = index < attachments.Length;
            barriers[index] = new ImageMemoryBarrier
            {
                Type = 45, SourceAccess = AccessMemoryWrite, DestinationAccess = AccessMemoryRead | AccessMemoryWrite, OldLayout = 0, NewLayout = draw ? LayoutColorAttachment : LayoutShaderReadOnly,
                SourceQueueFamily = uint.MaxValue, DestinationQueueFamily = uint.MaxValue, Image = draw ? attachments[index] : sampled[index - attachments.Length], AspectMask = 1, LevelCount = 1, LayerCount = 1,
            };
        }

        int result;
        IntPtr commands;
        fixed (ImageMemoryBarrier* first = barriers) result = Record(StageAllCommands, null, first, (uint)barriers.Length, out commands);
        return result == Success ? SubmitCommands(commands) : result;
    }

    /// <summary>Destroys what <see cref="SubmitColorWriteBarrier" /> and <see cref="SubmitDiscard" /> made. The GPU must have finished with it.</summary>
    internal void DestroyCommands()
    {
        if (commandPool != 0) ((delegate* unmanaged<IntPtr, ulong, void*, void>)DeviceProc("vkDestroyCommandPool"))(Device, commandPool, null);
        commandPool = 0;
        colorWriteBarrier = IntPtr.Zero;
    }

    // A command buffer with one barrier before everything that follows, recorded once and submitted any number of times.
    private int Record(uint sourceStage, MemoryBarrier* memory, ImageMemoryBarrier* images, uint imageCount, out IntPtr recorded)
    {
        recorded = IntPtr.Zero;
        int result;
        if (commandPool == 0)
        {
            ulong pool = 0;
            CommandPoolCreateInfo poolInfo = new CommandPoolCreateInfo { Type = 39, QueueFamilyIndex = QueueFamilyIndex };
            result = ((delegate* unmanaged<IntPtr, CommandPoolCreateInfo*, void*, ulong*, int>)DeviceProc("vkCreateCommandPool"))(Device, &poolInfo, null, &pool);
            if (result != Success) return result;
            commandPool = pool;
        }

        IntPtr commands = IntPtr.Zero;
        CommandBufferAllocateInfo allocate = new CommandBufferAllocateInfo { Type = 40, CommandPool = commandPool, Count = 1 };
        CommandBufferBeginInfo begin = new CommandBufferBeginInfo { Type = 42, Flags = SimultaneousUse };
        result = ((delegate* unmanaged<IntPtr, CommandBufferAllocateInfo*, IntPtr*, int>)DeviceProc("vkAllocateCommandBuffers"))(Device, &allocate, &commands);
        if (result == Success) result = ((delegate* unmanaged<IntPtr, CommandBufferBeginInfo*, int>)DeviceProc("vkBeginCommandBuffer"))(commands, &begin);
        if (result == Success)
        {
            ((delegate* unmanaged<IntPtr, uint, uint, uint, uint, MemoryBarrier*, uint, void*, uint, ImageMemoryBarrier*, void>)DeviceProc("vkCmdPipelineBarrier"))(
                commands, sourceStage, StageAllCommands, 0, memory == null ? 0u : 1u, memory, 0, null, imageCount, images);
            result = ((delegate* unmanaged<IntPtr, int>)DeviceProc("vkEndCommandBuffer"))(commands);
        }

        if (result == Success) recorded = commands;
        return result;
    }

    private IntPtr InstanceProc(string name) => Require(Lookup(getInstanceProcAddr, Instance, name), name);

    private IntPtr DeviceProc(string name) => Require(Lookup(getDeviceProcAddr, Device, name), name);

    private static IntPtr Require(IntPtr address, string name) =>
        address != IntPtr.Zero ? address : throw new NotSupportedException("The Vulkan driver does not offer " + name + ".");

    private static IntPtr Lookup(delegate* unmanaged<IntPtr, byte*, IntPtr> lookup, IntPtr owner, string name)
    {
        byte[] text = Encoding.UTF8.GetBytes(name + "\0");
        fixed (byte* start = text) return lookup(owner, start);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct CommandPoolCreateInfo
    {
        public uint Type;
        public void* Next;
        public uint Flags, QueueFamilyIndex;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct CommandBufferAllocateInfo
    {
        public uint Type;
        public void* Next;
        public ulong CommandPool;
        public uint Level, Count;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct CommandBufferBeginInfo
    {
        public uint Type;
        public void* Next;
        public uint Flags;
        public void* Inheritance;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryBarrier
    {
        public uint Type;
        public void* Next;
        public uint SourceAccess, DestinationAccess;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ImageMemoryBarrier
    {
        public uint Type;
        public void* Next;
        public uint SourceAccess, DestinationAccess;
        public int OldLayout, NewLayout;
        public uint SourceQueueFamily, DestinationQueueFamily;
        public ulong Image;
        public uint AspectMask, BaseLevel, LevelCount, BaseLayer, LayerCount;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SubmitInfo
    {
        public uint Type;
        public void* Next;
        public uint WaitCount;
        public void* WaitSemaphores, WaitStages;
        public uint CommandBufferCount;
        public IntPtr* CommandBuffers;
        public uint SignalCount;
        public void* SignalSemaphores;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FenceCreateInfo
    {
        public uint Type;
        public void* Next;
        public uint Flags;
    }
}
