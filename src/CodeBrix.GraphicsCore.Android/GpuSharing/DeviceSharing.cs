using CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>
/// The WebGPU calls of the main library on their way to the engine, with everything that concerns a texture, the queue or a
/// surface passed to the <see cref="SharedGpuDevice" /> of its device. A device that is not on Vulkan has none; its
/// calls go straight on.
/// </summary>
internal sealed unsafe class DeviceSharing : SharedGpuCalls
{
    public override void DeviceAddRef(Device device) => SharedGpuDevice.DeviceAddRef(device);

    public override void DeviceRelease(Device device) => SharedGpuDevice.DeviceRelease(device);

    public override void DeviceDestroy(Device device)
    {
        if (SharedGpuDevice.Find(device) is { } shared) shared.DeviceDestroy();
        else base.DeviceDestroy(device);
    }

    public override uint DevicePoll(Device device, uint wait, ulong* submissionIndex) =>
        SharedGpuDevice.Find(device) is { } shared ? shared.DevicePoll(wait, submissionIndex) : base.DevicePoll(device, wait, submissionIndex);

    public override Status CodebrixDevicePoll(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result) =>
        SharedGpuDevice.Find(device) is { } shared ? shared.CodebrixDevicePoll(wait, timeoutNs, submissionIndex, result) : base.CodebrixDevicePoll(device, wait, timeoutNs, submissionIndex, result);

    public override Texture DeviceCreateTexture(Device device, TextureDescriptor* descriptor) =>
        SharedGpuDevice.Find(device) is { } shared ? shared.DeviceCreateTexture(descriptor) : base.DeviceCreateTexture(device, descriptor);

    public override TextureUsage TextureGetUsage(Texture texture) => SharedGpuDevice.TextureGetUsage(texture);

    public override void TextureAddRef(Texture texture) => SharedGpuDevice.TextureAddRef(texture);

    public override void TextureRelease(Texture texture) => SharedGpuDevice.TextureRelease(texture);

    public override void TextureDestroy(Texture texture) => SharedGpuDevice.TextureDestroy(texture);

    public override Queue DeviceGetQueue(Device device) => SharedGpuDevice.DeviceGetQueue(device);

    public override void QueueAddRef(Queue queue) => SharedGpuDevice.QueueAddRef(queue);

    public override void QueueRelease(Queue queue) => SharedGpuDevice.QueueRelease(queue);

    public override void QueueSubmit(Queue queue, nuint commandCount, CommandBuffer* commands)
    {
        if (SharedGpuDevice.Find(queue) is { } shared) shared.QueueSubmitForIndex(commandCount, commands);
        else base.QueueSubmit(queue, commandCount, commands);
    }

    public override ulong QueueSubmitForIndex(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        SharedGpuDevice.Find(queue) is { } shared ? shared.QueueSubmitForIndex(commandCount, commands) : base.QueueSubmitForIndex(queue, commandCount, commands);

    public override void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* dataLayout, Extent3D* writeSize) =>
        SharedGpuDevice.QueueWriteTexture(queue, destination, data, dataSize, dataLayout, writeSize);

    public override void SurfaceConfigure(Surface surface, SurfaceConfiguration* config) => SharedGpuDevice.SurfaceConfigure(surface, config);

    public override void SurfaceUnconfigure(Surface surface) => SharedGpuDevice.SurfaceUnconfigure(surface);

    public override void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* surfaceTexture) => SharedGpuDevice.SurfaceGetCurrentTexture(surface, surfaceTexture);

    public override Status SurfacePresent(Surface surface) => SharedGpuDevice.SurfacePresent(surface);

    public override void SurfaceAddRef(Surface surface) => SharedGpuDevice.SurfaceAddRef(surface);

    public override void SurfaceRelease(Surface surface) => SharedGpuDevice.SurfaceRelease(surface);
}
