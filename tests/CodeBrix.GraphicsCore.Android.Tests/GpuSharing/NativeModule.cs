using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Buffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>
/// What a native module does, written like one: it has the hand-off and the function table and nothing else, and calls no
/// function of the library.
/// </summary>
internal sealed unsafe class NativeModule
{
    private readonly CodebrixDeviceHandoff handoff;
    private readonly CodebrixProcTable* table;

    public NativeModule(CodebrixDeviceHandoff handoff)
    {
        this.handoff = handoff;
        table = handoff.Procs;
    }

    public Device Device => handoff.Device;

    public CodebrixProcTable* Table => table;

    public Texture Texture(uint width, uint height)
    {
        TextureDescriptor descriptor = new TextureDescriptor
        {
            Dimension = TextureDimension.Dimension2D, Format = TextureFormat.RGBA8Unorm, MipLevelCount = 1, SampleCount = 1,
            Usage = TextureUsage.RenderAttachment | TextureUsage.TextureBinding | TextureUsage.CopySrc | TextureUsage.CopyDst,
            Size = new Extent3D { Width = width, Height = height, DepthOrArrayLayers = 1 },
        };
        return table->DeviceCreateTexture(handoff.Device, &descriptor);
    }

    /// <summary>Fills a texture with one color, in a render pass.</summary>
    public void Clear(Texture texture, double red, double green, double blue, bool withIndex = false)
    {
        TextureView view = table->TextureCreateView(texture, null);
        CommandEncoder encoder = table->DeviceCreateCommandEncoder(handoff.Device, null);
        RenderPassColorAttachment attachment = new RenderPassColorAttachment
        {
            View = view, LoadOp = LoadOp.Clear, StoreOp = StoreOp.Store, DepthSlice = Constants.DepthSliceUndefined, ClearValue = new Color { R = red, G = green, B = blue, A = 1 },
        };
        RenderPassDescriptor descriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &attachment };
        RenderPassEncoder pass = table->CommandEncoderBeginRenderPass(encoder, &descriptor);
        table->RenderPassEncoderEnd(pass);
        table->RenderPassEncoderRelease(pass);
        Submit(encoder, withIndex);
        table->TextureViewRelease(view);
    }

    public void Write(Texture texture, uint x, uint y, uint pixel)
    {
        TexelCopyTextureInfo destination = new TexelCopyTextureInfo { Texture = texture, Aspect = TextureAspect.All, Origin = new Origin3D { X = x, Y = y } };
        TexelCopyBufferLayout layout = new TexelCopyBufferLayout { BytesPerRow = 4, RowsPerImage = 1 };
        Extent3D size = new Extent3D { Width = 1, Height = 1, DepthOrArrayLayers = 1 };
        table->QueueWriteTexture(handoff.Queue, &destination, &pixel, 4, &layout, &size);
    }

    /// <summary>Reads a texture back. Returns null when that did not work.</summary>
    public uint[] Read(Texture texture, uint width, uint height)
    {
        uint stride = (width * 4 + 255) & ~255u;
        BufferDescriptor bufferDescriptor = new BufferDescriptor { Usage = BufferUsage.MapRead | BufferUsage.CopyDst, Size = stride * height };
        Buffer buffer = table->DeviceCreateBuffer(handoff.Device, &bufferDescriptor);
        CommandEncoder encoder = table->DeviceCreateCommandEncoder(handoff.Device, null);
        TexelCopyTextureInfo source = new TexelCopyTextureInfo { Texture = texture, Aspect = TextureAspect.All };
        TexelCopyBufferInfo destination = new TexelCopyBufferInfo { Buffer = buffer, Layout = new TexelCopyBufferLayout { BytesPerRow = stride, RowsPerImage = height } };
        Extent3D size = new Extent3D { Width = width, Height = height, DepthOrArrayLayers = 1 };
        table->CommandEncoderCopyTextureToBuffer(encoder, &source, &destination, &size);
        Submit(encoder, withIndex: false);
        int done = 0;
        table->BufferMapAsync(buffer, MapMode.Read, 0, stride * height, new BufferMapCallbackInfo { Mode = CallbackMode.AllowProcessEvents, Callback = &OnMapped, Userdata1 = &done });
        for (int attempt = 0; attempt < 1000 && Volatile.Read(ref done) == 0; attempt++)
        {
            CodebrixPollResult result = default;
            table->CodebrixDevicePoll(handoff.Device, 1, 0, null, &result);
        }

        uint[] pixels = null;
        if (done == 1)
        {
            pixels = new uint[width * height];
            uint* mapped = (uint*)table->BufferGetConstMappedRange(buffer, 0, stride * height);
            for (uint row = 0; row < height; row++) new ReadOnlySpan<uint>(mapped + row * (stride / 4), (int)width).CopyTo(pixels.AsSpan((int)(row * width)));
            table->BufferUnmap(buffer);
        }

        table->BufferRelease(buffer);
        return pixels;
    }

    // With the index, through a handle of the queue that the module asks for itself: the engine makes a new one each time.
    private void Submit(CommandEncoder encoder, bool withIndex)
    {
        CommandBuffer commands = table->CommandEncoderFinish(encoder, null);
        table->CommandEncoderRelease(encoder);
        if (withIndex)
        {
            Queue queue = table->DeviceGetQueue(handoff.Device);
            ulong index = table->QueueSubmitForIndex(queue, 1, &commands);
            table->DevicePoll(handoff.Device, 0, &index);
            table->QueueRelease(queue);
        }
        else
        {
            table->QueueSubmit(handoff.Queue, 1, &commands);
        }

        table->CommandBufferRelease(commands);
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnMapped(MapAsyncStatus status, StringView message, void* done, void* unused) => Volatile.Write(ref *(int*)done, status == MapAsyncStatus.Success ? 1 : -1);
}
