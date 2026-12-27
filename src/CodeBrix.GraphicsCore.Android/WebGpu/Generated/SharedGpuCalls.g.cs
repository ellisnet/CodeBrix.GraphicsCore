using Engine = CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android;

// Written by tools/native-layer/android_webgpu.py from NativeFunctions.g.cs; do not edit.
/// <summary>
/// The WebGPU calls that concern what a GPU device can share between WebGPU and Skia. Every one
/// that comes through CodeBrix.GraphicsCore goes through an object of this class, which passes it on as it is. Code
/// that shares devices derives from it and gives its own object to <see cref="AndroidWebGpu" />.
/// </summary>
internal unsafe class SharedGpuCalls
{
    /// <inheritdoc cref="Engine.WebGpu.CodebrixDevicePoll" />
    public virtual Engine.Status CodebrixDevicePoll(Engine.Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, Engine.CodebrixPollResult* result) =>
        Engine.WebGpu.CodebrixDevicePoll(device, wait, timeoutNs, submissionIndex, result);

    /// <inheritdoc cref="Engine.WebGpu.CodebrixGetBuildInfo" />
    public virtual void CodebrixGetBuildInfo(Engine.CodebrixBuildInfo* info) =>
        Engine.WebGpu.CodebrixGetBuildInfo(info);

    /// <inheritdoc cref="Engine.WebGpu.DeviceAddRef" />
    public virtual void DeviceAddRef(Engine.Device device) =>
        Engine.WebGpu.DeviceAddRef(device);

    /// <inheritdoc cref="Engine.WebGpu.DeviceCreateTexture" />
    public virtual Engine.Texture DeviceCreateTexture(Engine.Device device, Engine.TextureDescriptor* descriptor) =>
        Engine.WebGpu.DeviceCreateTexture(device, descriptor);

    /// <inheritdoc cref="Engine.WebGpu.DeviceDestroy" />
    public virtual void DeviceDestroy(Engine.Device device) =>
        Engine.WebGpu.DeviceDestroy(device);

    /// <inheritdoc cref="Engine.WebGpu.DeviceGetQueue" />
    public virtual Engine.Queue DeviceGetQueue(Engine.Device device) =>
        Engine.WebGpu.DeviceGetQueue(device);

    /// <inheritdoc cref="Engine.WebGpu.DevicePoll" />
    public virtual uint DevicePoll(Engine.Device device, uint wait, ulong* submissionIndex) =>
        Engine.WebGpu.DevicePoll(device, wait, submissionIndex);

    /// <inheritdoc cref="Engine.WebGpu.DeviceRelease" />
    public virtual void DeviceRelease(Engine.Device device) =>
        Engine.WebGpu.DeviceRelease(device);

    /// <inheritdoc cref="Engine.WebGpu.QueueAddRef" />
    public virtual void QueueAddRef(Engine.Queue queue) =>
        Engine.WebGpu.QueueAddRef(queue);

    /// <inheritdoc cref="Engine.WebGpu.QueueRelease" />
    public virtual void QueueRelease(Engine.Queue queue) =>
        Engine.WebGpu.QueueRelease(queue);

    /// <inheritdoc cref="Engine.WebGpu.QueueSubmit" />
    public virtual void QueueSubmit(Engine.Queue queue, nuint commandCount, Engine.CommandBuffer* commands) =>
        Engine.WebGpu.QueueSubmit(queue, commandCount, commands);

    /// <inheritdoc cref="Engine.WebGpu.QueueSubmitForIndex" />
    public virtual ulong QueueSubmitForIndex(Engine.Queue queue, nuint commandCount, Engine.CommandBuffer* commands) =>
        Engine.WebGpu.QueueSubmitForIndex(queue, commandCount, commands);

    /// <inheritdoc cref="Engine.WebGpu.QueueWriteTexture" />
    public virtual void QueueWriteTexture(Engine.Queue queue, Engine.TexelCopyTextureInfo* destination, void* data, nuint dataSize, Engine.TexelCopyBufferLayout* dataLayout, Engine.Extent3D* writeSize) =>
        Engine.WebGpu.QueueWriteTexture(queue, destination, data, dataSize, dataLayout, writeSize);

    /// <inheritdoc cref="Engine.WebGpu.SurfaceAddRef" />
    public virtual void SurfaceAddRef(Engine.Surface surface) =>
        Engine.WebGpu.SurfaceAddRef(surface);

    /// <inheritdoc cref="Engine.WebGpu.SurfaceConfigure" />
    public virtual void SurfaceConfigure(Engine.Surface surface, Engine.SurfaceConfiguration* config) =>
        Engine.WebGpu.SurfaceConfigure(surface, config);

    /// <inheritdoc cref="Engine.WebGpu.SurfaceGetCurrentTexture" />
    public virtual void SurfaceGetCurrentTexture(Engine.Surface surface, Engine.SurfaceTexture* surfaceTexture) =>
        Engine.WebGpu.SurfaceGetCurrentTexture(surface, surfaceTexture);

    /// <inheritdoc cref="Engine.WebGpu.SurfacePresent" />
    public virtual Engine.Status SurfacePresent(Engine.Surface surface) =>
        Engine.WebGpu.SurfacePresent(surface);

    /// <inheritdoc cref="Engine.WebGpu.SurfaceRelease" />
    public virtual void SurfaceRelease(Engine.Surface surface) =>
        Engine.WebGpu.SurfaceRelease(surface);

    /// <inheritdoc cref="Engine.WebGpu.SurfaceUnconfigure" />
    public virtual void SurfaceUnconfigure(Engine.Surface surface) =>
        Engine.WebGpu.SurfaceUnconfigure(surface);

    /// <inheritdoc cref="Engine.WebGpu.TextureAddRef" />
    public virtual void TextureAddRef(Engine.Texture texture) =>
        Engine.WebGpu.TextureAddRef(texture);

    /// <inheritdoc cref="Engine.WebGpu.TextureDestroy" />
    public virtual void TextureDestroy(Engine.Texture texture) =>
        Engine.WebGpu.TextureDestroy(texture);

    /// <inheritdoc cref="Engine.WebGpu.TextureGetUsage" />
    public virtual Engine.TextureUsage TextureGetUsage(Engine.Texture texture) =>
        Engine.WebGpu.TextureGetUsage(texture);

    /// <inheritdoc cref="Engine.WebGpu.TextureRelease" />
    public virtual void TextureRelease(Engine.Texture texture) =>
        Engine.WebGpu.TextureRelease(texture);
}
