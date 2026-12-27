using System;
using System.Collections.Generic;
using CodeBrix.WebGpu.Native;
using Engine = CodeBrix.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>
/// The textures both renderers can use. The WebGPU functions here have the names and parameters of the engine's; they take a
/// handle of any device, also of one the library does not know.
/// </summary>
/// <remarks>
/// The engine makes and frees every image. Graphite draws only into images with the input-attachment usage, which the engine
/// gives to every color target with one sample. <see cref="AndroidWebGpu.EnsureLoaded" /> refuses an engine that does not.
/// </remarks>
internal sealed unsafe partial class SharedGpuDevice
{
    /// <summary>What a texture has to be for Skia to draw into it, for messages.</summary>
    internal const string SharedTextureRules =
        "created with WebGpu.DeviceCreateTexture, two-dimensional, with one layer, one mip level and one sample, the usage RenderAttachment, and the format R8Unorm, RG8Unorm, RGBA8Unorm, RGBA8UnormSrgb, BGRA8Unorm, BGRA8UnormSrgb, RGB10A2Unorm or RGBA16Float";

    // What Skia needs besides RenderAttachment: TextureBinding for the layout it samples in, the copies for its snapshots and read-backs.
    private const TextureUsage UsagesForSkia = TextureUsage.TextureBinding | TextureUsage.CopySrc | TextureUsage.CopyDst;

    private const ulong NoImage = ulong.MaxValue;

    // Textures that fit the rules, for as long as the application has a handle, and every texture Skia uses, for that long.
    private static readonly Dictionary<IntPtr, SharedTexture> ByTexture = new Dictionary<IntPtr, SharedTexture>();

    /// <summary>
    /// <c>wgpuDeviceCreateTexture</c>. A texture that fits <see cref="SharedTextureRules" /> gets the usages Skia needs in addition, and is noted.
    /// </summary>
    /// <param name="descriptor">The WebGPU descriptor.</param>
    /// <returns>The texture; the caller owns one reference.</returns>
    internal Texture DeviceCreateTexture(TextureDescriptor* descriptor)
    {
        if (descriptor == null || !FitsTheRules(descriptor)) return Engine.DeviceCreateTexture(Device, descriptor);
        WaitForDropped();
        TextureDescriptor wider = *descriptor;
        wider.Usage |= UsagesForSkia;
        Texture handle = Engine.DeviceCreateTexture(Device, &wider);
        if (handle.IsNull) return handle;

        // The engine makes the image so when it has views in another format.
        uint flags = 0;
        for (nuint index = 0; index < descriptor->ViewFormatCount; index++)
        {
            if (descriptor->ViewFormats[index] != descriptor->Format) flags = VulkanApi.CreateMutableFormat;
        }

        SharedTexture shared = new SharedTexture(this, handle, (descriptor->Size.Width, descriptor->Size.Height), descriptor->Usage)
        {
            ApplicationReferences = 1,
            BytesPerPixel = descriptor->Format switch { TextureFormat.R8Unorm => 1, TextureFormat.RG8Unorm => 2, TextureFormat.RGBA16Float => 8, _ => 4 },
            Image = new VulkanImage(0, 0, VulkanUsageOf(wider.Usage) | VulkanApi.UsageInputAttachment, flags),
        };
        lock (StateLock)
        {
            createdTextures++;
            ByTexture[handle.Handle] = shared;
        }

        return handle;
    }

    // Everything else about the descriptor is the engine's business, which also says what is wrong with it.
    private static bool FitsTheRules(TextureDescriptor* descriptor) =>
        descriptor->Format is TextureFormat.R8Unorm or TextureFormat.RG8Unorm or TextureFormat.RGBA8Unorm or TextureFormat.RGBA8UnormSrgb
            or TextureFormat.BGRA8Unorm or TextureFormat.BGRA8UnormSrgb or TextureFormat.RGB10A2Unorm or TextureFormat.RGBA16Float
        && (descriptor->Usage & TextureUsage.RenderAttachment) != 0
        && (descriptor->Usage & ~(UsagesForSkia | TextureUsage.StorageBinding | TextureUsage.RenderAttachment)) == 0
        && descriptor->Dimension is TextureDimension.Dimension2D or TextureDimension.Undefined
        && descriptor->Size.DepthOrArrayLayers == 1 && descriptor->MipLevelCount == 1 && descriptor->SampleCount == 1;

    private static uint VulkanUsageOf(TextureUsage usage)
    {
        uint flags = 0;
        if ((usage & TextureUsage.CopySrc) != 0) flags |= VulkanApi.UsageTransferSrc;
        if ((usage & TextureUsage.CopyDst) != 0) flags |= VulkanApi.UsageTransferDst;
        if ((usage & TextureUsage.TextureBinding) != 0) flags |= VulkanApi.UsageSampled;
        if ((usage & TextureUsage.StorageBinding) != 0) flags |= VulkanApi.UsageStorage;
        if ((usage & TextureUsage.RenderAttachment) != 0) flags |= VulkanApi.UsageColorAttachment;
        return flags;
    }

    /// <summary>The texture behind a handle, for Skia to draw into.</summary>
    /// <param name="texture">The WebGPU texture.</param>
    /// <returns>The shared texture, or null for one that does not fit <see cref="SharedTextureRules" />.</returns>
    internal static SharedTexture FindToDraw(Texture texture)
    {
        lock (StateLock) return ByTexture.TryGetValue(texture.Handle, out SharedTexture shared) && shared.CanDrawWithSkia && HasImage(shared) ? shared : null;
    }

    /// <summary>The texture behind a handle, for Skia to sample. <see cref="SharedTexture.WrapImage" /> has to follow at once.</summary>
    /// <param name="texture">The WebGPU texture.</param>
    /// <param name="problem">Receives what keeps Skia from sampling it, or null.</param>
    /// <returns>The shared texture, or null.</returns>
    internal SharedTexture FindToSample(Texture texture, out string problem)
    {
        problem = null;
        lock (StateLock)
        {
            if (!ByTexture.TryGetValue(texture.Handle, out SharedTexture shared))
            {
                TextureUsage usage = Engine.TextureGetUsage(texture);
                if ((usage & TextureUsage.TextureBinding) == 0) problem = "its usage does not have TextureBinding (it is " + usage + ")";
                else if (Engine.TextureGetMipLevelCount(texture) != 1) problem = "it has " + Engine.TextureGetMipLevelCount(texture) + " mip levels instead of one";
                else if (Engine.TextureGetSampleCount(texture) != 1) problem = "it is multisampled";
                else if (Engine.TextureGetDimension(texture) != TextureDimension.Dimension2D || Engine.TextureGetDepthOrArrayLayers(texture) != 1) problem = "it is not two-dimensional with one layer";
                if (problem != null) return null;
                shared = new SharedTexture(this, texture, (Engine.TextureGetWidth(texture), Engine.TextureGetHeight(texture)), usage)
                {
                    IsInitialized = true,   // the application has to have written it: the library can only see to those it noted
                    Image = new VulkanImage(0, 0, VulkanUsageOf(usage), 0),
                };
            }

            if (HasImage(shared)) return shared;
            problem = "it has no Vulkan image";
            return null;
        }
    }

    // The state lock must be held. A destroyed texture has none any more; BeginSkiaUse says that.
    private static bool HasImage(SharedTexture texture)
    {
        if (texture.Image.Image != 0 || texture.Destroyed) return true;
        CodebrixVulkanTextureInfo info = default;
        if (Engine.CodebrixTextureGetVulkanInfo(texture.Handle, &info) == Status.Success)
        {
            texture.Image = texture.Image with { Image = (ulong)info.Image, Format = info.Format };
            return true;
        }

        // On a lost device the engine gives out no image any more. The application may not know of the loss yet, so it can go on drawing;
        // BeginInsert sees to it that nothing of that ever reaches Vulkan. SkiaSharp wants a handle that is not zero.
        if (!texture.Device.IsLost) return false;
        texture.Image = texture.Image with { Image = NoImage, Format = VulkanFormatOf(Engine.TextureGetFormat(texture.Handle)) };
        return true;
    }

    private static uint VulkanFormatOf(TextureFormat format) => format switch
    {
        TextureFormat.R8Unorm => 9,
        TextureFormat.RG8Unorm => 16,
        TextureFormat.RGBA8Unorm => 37,
        TextureFormat.RGBA8UnormSrgb => 43,
        TextureFormat.BGRA8Unorm => 44,
        TextureFormat.BGRA8UnormSrgb => 50,
        TextureFormat.RGB10A2Unorm => 64,
        TextureFormat.RGBA16Float => 97,
        _ => 0,
    };

    /// <summary><c>wgpuTextureGetUsage</c>, as the application gave it: the engine's texture can have more.</summary>
    /// <param name="texture">The texture.</param>
    /// <returns>The usage.</returns>
    internal static TextureUsage TextureGetUsage(Texture texture)
    {
        lock (StateLock)
        {
            if (ByTexture.TryGetValue(texture.Handle, out SharedTexture shared)) return shared.Usage;
        }

        return Engine.TextureGetUsage(texture);
    }

    /// <summary><c>wgpuTextureAddRef</c>.</summary>
    /// <param name="texture">The texture.</param>
    internal static void TextureAddRef(Texture texture)
    {
        Engine.TextureAddRef(texture);
        lock (StateLock)
        {
            if (ByTexture.TryGetValue(texture.Handle, out SharedTexture shared) && shared.ApplicationReferences != 0) shared.ApplicationReferences++;
        }
    }

    /// <summary><c>wgpuTextureRelease</c>.</summary>
    /// <param name="texture">The texture.</param>
    internal static void TextureRelease(Texture texture)
    {
        lock (StateLock)
        {
            // Under the lock, because the address can be given to a new texture the moment the native one is gone.
            Engine.TextureRelease(texture);
            if (!ByTexture.TryGetValue(texture.Handle, out SharedTexture shared) || shared.ApplicationReferences == 0 || --shared.ApplicationReferences != 0) return;
            shared.Device.droppedBytes += (long)shared.Width * shared.Height * shared.BytesPerPixel;
            shared.Device.ForgetIfUnused(shared);
        }
    }

    /// <summary><c>wgpuTextureDestroy</c>. While Skia still uses the texture the call is remembered and made afterwards.</summary>
    /// <param name="texture">The texture.</param>
    internal static void TextureDestroy(Texture texture)
    {
        SharedTexture shared;
        lock (StateLock) shared = ByTexture.GetValueOrDefault(texture.Handle);
        if (shared == null)
        {
            Engine.TextureDestroy(texture);
            return;
        }

        // Under the submit lock: a layout change of the library that is being recorded can name the texture.
        lock (shared.Device.SubmitLock)
        {
            lock (StateLock)
            {
                shared.Destroyed = true;
                if (shared.SkiaUses != 0) return;
                shared.Device.DropHandBack(shared);
            }

            Engine.TextureDestroy(texture);
        }
    }

    // The state lock must be held for these two.
    private void ForgetIfUnused(SharedTexture texture)
    {
        if (texture.ApplicationReferences != 0 || texture.SkiaUses != 0) return;
        ByTexture.Remove(texture.Handle.Handle);
        DropHandBack(texture);
    }

    private void DropHandBack(SharedTexture texture)
    {
        if (!texture.HandBackNeeded) return;
        texture.HandBackNeeded = false;
        handBacks.Remove(texture);
    }
}
