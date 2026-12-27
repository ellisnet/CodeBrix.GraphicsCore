using System.Threading;
using CodeBrix.WebGpu.Native;
using SkiaSharp;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>
/// One texture both renderers use: a WebGPU texture whose image the WebGPU engine made, and while Skia works with it, the Skia
/// objects wrapping that image. It has no Dispose. The engine keeps the image for its own work and for the application's
/// handles; for Skia's work it has to be given a reference, from the first wrapper until Skia has reported that it is
/// finished with the last one.
/// </summary>
internal sealed class SharedTexture
{
    // Everything below is guarded by the state lock of SharedGpuDevice.
    internal int ApplicationReferences;         // to the WebGPU texture; zero when the library does not count them, because Skia only samples it
    internal int SkiaUses;                      // wrappers Skia has not released yet
    internal bool Destroyed;                    // wgpuTextureDestroy was asked for
    internal bool IsInitialized;                // the engine knows that the image has content, so it does not clear it later
    internal bool HandBackNeeded;               // the WebGPU engine must be made to put a barrier behind Skia's work
    internal CodebrixTextureState HandBackState;

    // The Skia session: from the first wrapper to the release of the last one.
    internal GraphiteContext SessionContext;
    internal SKGraphiteBackendTexture SessionTexture;
    internal bool HomeIsDraw;                   // the layout both sides agree on at every hand-over
    internal int ForeignKindUses;               // wrappers whose natural last layout is not the home layout
    internal bool LayoutDisturbed;              // a snapshot or read-back may have left another layout
    internal long HandedOverAt = -1;            // the WebGPU submit count after the last hand-over to Skia

    /// <summary>Describes a texture.</summary>
    /// <param name="device">The device it is on.</param>
    /// <param name="handle">The WebGPU texture.</param>
    /// <param name="size">The width and height in pixels.</param>
    /// <param name="usage">The WebGPU usage the application asked for.</param>
    internal SharedTexture(SharedGpuDevice device, Texture handle, (uint Width, uint Height) size, TextureUsage usage)
    {
        Device = device;
        Handle = handle;
        Width = size.Width;
        Height = size.Height;
        Usage = usage;
    }

    /// <summary>The device the texture is on.</summary>
    internal SharedGpuDevice Device { get; }

    /// <summary>The WebGPU texture. Valid while the application or Skia has a reference to it.</summary>
    internal Texture Handle { get; }

    /// <summary>The width in pixels.</summary>
    internal uint Width { get; }

    /// <summary>The height in pixels.</summary>
    internal uint Height { get; }

    /// <summary>The WebGPU usage the application asked for. The engine's texture can have more.</summary>
    internal TextureUsage Usage { get; }

    /// <summary>The size of a pixel of a texture the application created, for <see cref="SharedGpuDevice.MaxDroppedBytes" />.</summary>
    internal int BytesPerPixel { get; init; }

    /// <summary>The Vulkan image, known from the first time Skia needs it.</summary>
    internal VulkanImage Image { get; set; }

    /// <summary>True when Skia can draw into it; false when Skia can only sample it.</summary>
    internal bool CanDrawWithSkia => (Image.Usage & VulkanApi.UsageInputAttachment) != 0;

    /// <summary>
    /// Wraps the image as a surface Skia draws into. The wrapper keeps the image alive until Skia has finished the GPU
    /// work that uses it, whatever is disposed first.
    /// </summary>
    /// <param name="context">The context the recording will be inserted into.</param>
    /// <param name="recorder">A recorder of that context.</param>
    /// <param name="colorType">How Skia reads the pixels.</param>
    /// <param name="colorSpace">The color space, or null.</param>
    /// <param name="properties">Surface properties, or null.</param>
    /// <param name="released">Told when Skia has finished with the image, or null. It is called once, also when there is no surface.</param>
    /// <returns>The surface, or null when Skia refuses the image.</returns>
    internal SKSurface WrapSurface(GraphiteContext context, SKGraphiteRecorder recorder, SKColorType colorType, SKColorSpace colorSpace = null, SKSurfaceProperties properties = null, SKGraphiteReleaseDelegate released = null)
    {
        SkiaUse use = Device.BeginSkiaUse(this, context, true, released);
        SKSurface surface = null;
        try
        {
            surface = SKSurface.Create(recorder, use.BackendTexture, colorType, colorSpace, properties, use.Release);
        }
        finally
        {
            if (surface == null) use.Release();
        }

        return surface;
    }

    /// <summary>
    /// Wraps the image as an <see cref="SKImage" /> Skia samples, without a copy. Later WebGPU work changes what the
    /// image shows. The lifetime rule is that of <see cref="WrapSurface" />.
    /// </summary>
    /// <param name="context">The context the recording will be inserted into.</param>
    /// <param name="recorder">A recorder of that context.</param>
    /// <param name="colorType">How Skia reads the pixels.</param>
    /// <param name="alphaType">What the alpha channel means.</param>
    /// <param name="colorSpace">The color space, or null.</param>
    /// <param name="released">Told when Skia has finished with the image, or null. It is called once, also when there is no image.</param>
    /// <returns>The image, or null when Skia refuses it.</returns>
    internal SKImage WrapImage(GraphiteContext context, SKGraphiteRecorder recorder, SKColorType colorType, SKAlphaType alphaType, SKColorSpace colorSpace = null, SKGraphiteReleaseDelegate released = null)
    {
        SkiaUse use = Device.BeginSkiaUse(this, context, false, released);
        SKImage image = null;
        try
        {
            image = SKImage.FromTexture(recorder, use.BackendTexture, colorType, alphaType, colorSpace, use.Release);
        }
        finally
        {
            if (image == null) use.Release();
        }

        return image;
    }

    /// <summary>
    /// Says that a recording just inserted, or the context itself, does something to the image that is not drawing (a
    /// snapshot, a read-back), which leaves it in a copy layout. The next submit puts it back where WebGPU expects it.
    /// </summary>
    internal void MarkLayoutDisturbed() => Device.MarkLayoutDisturbed(this);
}

/// <summary>The Vulkan image of a WebGPU texture and how the engine made it.</summary>
/// <param name="Image">The <c>VkImage</c>.</param>
/// <param name="Format">The <c>VkFormat</c>.</param>
/// <param name="Usage">The <c>VkImageUsageFlags</c>.</param>
/// <param name="Flags">The <c>VkImageCreateFlags</c>.</param>
internal readonly record struct VulkanImage(ulong Image, uint Format, uint Usage, uint Flags);

/// <summary>One wrapper Skia holds on a shared texture. Released exactly once, from whichever thread Skia lets go on.</summary>
/// <param name="texture">The texture.</param>
/// <param name="backendTexture">What Skia knows of the image. All wrappers of one session share it, and with it the layout Skia tracks.</param>
/// <param name="foreignKind">Whether the wrapper leaves another layout than the agreed one.</param>
/// <param name="released">What the application wants to know of the release, or null.</param>
internal sealed class SkiaUse(SharedTexture texture, SKGraphiteBackendTexture backendTexture, bool foreignKind, SKGraphiteReleaseDelegate released)
{
    private int ended;

    /// <summary>What Skia knows of the image.</summary>
    internal SKGraphiteBackendTexture BackendTexture { get; } = backendTexture;

    /// <summary>Skia's release callback. It only counts: Skia destroys its image views after this returns, so the image is not let go here.</summary>
    internal void Release()
    {
        if (Interlocked.Exchange(ref ended, 1) != 0) return;
        texture.Device.EndSkiaUse(texture, foreignKind);
        if (released != null) texture.Device.RunOutsideSubmit(released);
    }
}
