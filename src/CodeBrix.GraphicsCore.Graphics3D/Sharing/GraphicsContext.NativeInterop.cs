using System;
using System.Collections.Generic;
using CodeBrix.GraphicsCore.Graphics3D.Interop;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Graphics3D;

/// <summary>
/// The native-device interop of <see cref="GraphicsContext" />: the Vulkan / Direct3D 12 / Metal objects behind a
/// context, and textures over images the application owns.
/// </summary>
public sealed unsafe partial class GraphicsContext
{
    /// <summary>The MTLDevice behind the context on the Metal backend (borrowed), or <see cref="IntPtr.Zero" />.</summary>
    public IntPtr MetalDevice
    {
        get
        {
            ThrowIfDisposed();
            return (IntPtr)WebGpu.Native.WebGpu.DeviceGetNativeMetalDevice(Device);
        }
    }

    /// <summary>
    /// The MTLCommandQueue the context submits on, on the Metal backend (borrowed), or <see cref="IntPtr.Zero" />.
    /// Work another Metal renderer commits to this queue is ordered with the context's own submissions.
    /// </summary>
    public IntPtr MetalCommandQueue
    {
        get
        {
            ThrowIfDisposed();
            return (IntPtr)WebGpu.Native.WebGpu.QueueGetNativeMetalCommandQueue(Queue);
        }
    }

    /// <summary>The Vulkan objects behind the context (instance, physical device, device, queue, extensions).</summary>
    /// <param name="info">The objects, or null.</param>
    /// <returns>False when the device is not on the Vulkan backend.</returns>
    public bool TryGetVulkanInfo(out VulkanDeviceInfo info)
    {
        ThrowIfDisposed();
        CodebrixVulkanDeviceInfo native = default;
        if (WebGpu.Native.WebGpu.CodebrixDeviceGetVulkanInfo(Device, &native) != Status.Success)
        {
            info = null;
            return false;
        }

        info = new VulkanDeviceInfo
        {
            Instance = (IntPtr)native.Instance,
            PhysicalDevice = (IntPtr)native.PhysicalDevice,
            Device = (IntPtr)native.Device,
            Queue = (IntPtr)native.Queue,
            QueueFamilyIndex = native.QueueFamilyIndex,
            QueueIndex = native.QueueIndex,
            InstanceApiVersion = native.InstanceApiVersion,
            GetInstanceProcAddr = (IntPtr)native.GetInstanceProcAddr,
            EnabledInstanceExtensions = Names(native.EnabledInstanceExtensions, native.EnabledInstanceExtensionCount),
            EnabledDeviceExtensions = Names(native.EnabledDeviceExtensions, native.EnabledDeviceExtensionCount),
        };
        return true;
    }

    /// <summary>The Direct3D 12 objects behind the context (adapter, device, queue).</summary>
    /// <param name="info">The objects, or null.</param>
    /// <returns>False when the device is not on the Direct3D 12 backend.</returns>
    public bool TryGetD3D12Info(out D3D12DeviceInfo info)
    {
        ThrowIfDisposed();
        CodebrixD3d12DeviceInfo native = default;
        if (WebGpu.Native.WebGpu.CodebrixDeviceGetD3d12Info(Device, &native) != Status.Success)
        {
            info = null;
            return false;
        }

        info = new D3D12DeviceInfo { Adapter = (IntPtr)native.Adapter, Device = (IntPtr)native.Device, Queue = (IntPtr)native.Queue };
        return true;
    }

    /// <summary>
    /// Wraps a VkImage the application owns as a texture of this context (Vulkan backend). The image must have been
    /// created on this context's VkDevice with the usages <paramref name="usage" /> implies; releasing the texture never
    /// frees the image. The current engine (Dawn) cannot wrap a bare VkImage, so this throws
    /// <see cref="GraphicsException" /> there; share the other way round (create the texture here and hand its native
    /// image to the other renderer).
    /// </summary>
    /// <param name="image">The VkImage handle.</param>
    /// <param name="width">The width in texels.</param>
    /// <param name="height">The height in texels.</param>
    /// <param name="format">The WebGPU format matching the image's VkFormat.</param>
    /// <param name="usage">The WebGPU usages the image supports.</param>
    /// <param name="mipLevelCount">The mip levels.</param>
    /// <param name="sampleCount">The sample count.</param>
    /// <param name="initialState">The image's current state (only <see cref="CodebrixTextureState.Undefined" /> is exact on this engine).</param>
    /// <param name="label">A label, or null.</param>
    /// <returns>The texture (<see cref="GpuTexture.IsExternal" /> is true).</returns>
    /// <exception cref="GraphicsException">The context is not on Vulkan, or the engine rejected the image.</exception>
    public GpuTexture CreateTextureFromVulkanImage(IntPtr image, int width, int height, TextureFormat format, TextureUsage usage, int mipLevelCount = 1, int sampleCount = 1, CodebrixTextureState initialState = CodebrixTextureState.Undefined, string label = null) =>
        CreateExternalTexture(ExternalKind.Vulkan, image, width, height, format, usage, mipLevelCount, sampleCount, initialState, label);

    /// <summary>
    /// Wraps an ID3D12Resource the application owns as a texture of this context (Direct3D 12 backend); see
    /// <see cref="CreateTextureFromVulkanImage" /> for the rules.
    /// </summary>
    /// <param name="resource">The ID3D12Resource.</param>
    /// <param name="width">The width in texels.</param>
    /// <param name="height">The height in texels.</param>
    /// <param name="format">The WebGPU format matching the resource's DXGI format.</param>
    /// <param name="usage">The WebGPU usages the resource supports.</param>
    /// <param name="mipLevelCount">The mip levels.</param>
    /// <param name="sampleCount">The sample count.</param>
    /// <param name="initialState">The resource's current state (only <see cref="CodebrixTextureState.Undefined" /> is exact on this engine).</param>
    /// <param name="label">A label, or null.</param>
    /// <returns>The texture.</returns>
    /// <exception cref="GraphicsException">The context is not on Direct3D 12, or the engine rejected the resource.</exception>
    public GpuTexture CreateTextureFromD3D12Resource(IntPtr resource, int width, int height, TextureFormat format, TextureUsage usage, int mipLevelCount = 1, int sampleCount = 1, CodebrixTextureState initialState = CodebrixTextureState.Undefined, string label = null) =>
        CreateExternalTexture(ExternalKind.D3D12, resource, width, height, format, usage, mipLevelCount, sampleCount, initialState, label);

    /// <summary>
    /// Wraps an MTLTexture the application owns as a texture of this context (Metal backend; Metal has no explicit
    /// states, so none is passed); see <see cref="CreateTextureFromVulkanImage" /> for the rules.
    /// </summary>
    /// <param name="texture">The MTLTexture.</param>
    /// <param name="width">The width in texels.</param>
    /// <param name="height">The height in texels.</param>
    /// <param name="format">The WebGPU format matching the texture's pixel format.</param>
    /// <param name="usage">The WebGPU usages the texture supports.</param>
    /// <param name="mipLevelCount">The mip levels.</param>
    /// <param name="sampleCount">The sample count.</param>
    /// <param name="label">A label, or null.</param>
    /// <returns>The texture.</returns>
    /// <exception cref="GraphicsException">The context is not on Metal, or the engine rejected the texture.</exception>
    public GpuTexture CreateTextureFromMetalTexture(IntPtr texture, int width, int height, TextureFormat format, TextureUsage usage, int mipLevelCount = 1, int sampleCount = 1, string label = null) =>
        CreateExternalTexture(ExternalKind.Metal, texture, width, height, format, usage, mipLevelCount, sampleCount, CodebrixTextureState.Undefined, label);

    private enum ExternalKind
    {
        Vulkan,
        D3D12,
        Metal,
    }

    private GpuTexture CreateExternalTexture(ExternalKind kind, IntPtr image, int width, int height, TextureFormat format, TextureUsage usage, int mipLevelCount, int sampleCount, CodebrixTextureState initialState, string label)
    {
        ThrowIfDisposed();
        if (image == IntPtr.Zero) throw new ArgumentException("The native image handle is null.", nameof(image));
        if (width < 1) throw new ArgumentOutOfRangeException(nameof(width));
        if (height < 1) throw new ArgumentOutOfRangeException(nameof(height));
        if (mipLevelCount < 1) throw new ArgumentOutOfRangeException(nameof(mipLevelCount));
        if (sampleCount < 1) throw new ArgumentOutOfRangeException(nameof(sampleCount));
        using Utf8Text text = new Utf8Text();
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Label = text.View(label),
            Usage = usage,
            Dimension = TextureDimension.Dimension2D,
            Size = new Extent3D { Width = (uint)width, Height = (uint)height, DepthOrArrayLayers = 1 },
            Format = format,
            MipLevelCount = (uint)mipLevelCount,
            SampleCount = (uint)sampleCount,
        };
        BeginGuard();
        Texture texture = kind switch
        {
            ExternalKind.Vulkan => WebGpu.Native.WebGpu.CodebrixDeviceCreateTextureFromVulkanImage(Device, (void*)image, &descriptor, initialState),
            ExternalKind.D3D12 => WebGpu.Native.WebGpu.CodebrixDeviceCreateTextureFromD3d12Resource(Device, (void*)image, &descriptor, initialState),
            _ => WebGpu.Native.WebGpu.CodebrixDeviceCreateTextureFromMetalTexture(Device, (void*)image, &descriptor, initialState),
        };
        TextureView view = texture.IsNull ? TextureView.Null : WebGpu.Native.WebGpu.TextureCreateView(texture, null);
        string error = EndGuard();
        if (error != null || texture.IsNull || view.IsNull)
        {
            if (!view.IsNull) WebGpu.Native.WebGpu.TextureViewRelease(view);
            if (!texture.IsNull) WebGpu.Native.WebGpu.TextureRelease(texture);
            throw new GraphicsException("The " + kind + " image could not be wrapped as a texture" + LabelText(label) + ": " + (error ?? "the engine returned no texture (wrong backend, or an invalid descriptor; GraphicsDiagnostics.SetLogCallback receives the details)."));
        }

        return new GpuTexture(this, texture, view, width, height, format, mipLevelCount, usage, false, label) { IsExternal = true };
    }

    private static IReadOnlyList<string> Names(CodebrixName* names, nuint count)
    {
        string[] result = new string[(int)count];
        for (int index = 0; index < result.Length; index++) result[index] = WgpuString.ToManaged(names[index].Name) ?? string.Empty;
        return result;
    }

}
