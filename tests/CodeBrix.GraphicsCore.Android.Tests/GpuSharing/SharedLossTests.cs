using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;
using Engine = CodeBrix.WebGpu.Native;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;
using static CodeBrix.GraphicsCore.Android.Tests.GpuSharing.SharedGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>
/// A loss that the engine finds by itself, while Skia has work with a texture that is inserted and not submitted. The library
/// cannot prevent it, as it does for <c>wgpuDeviceDestroy</c>: the engine frees its textures, and has to leave Skia the images
/// it was given. The devices here have a memory budget, and the engine gives a device up that is over it. Run them under the
/// validation layer after a change: it shows an image that is gone or in another layout than Skia expects.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class SharedLossTests
{
    private const int Size = 64;

    [Theory]
    [InlineData("drawn into", true)]
    [InlineData("drawn into", false)]
    [InlineData("drawn into, new", true)]
    [InlineData("sampled", true)]
    [InlineData("sampled", false)]
    public void Skia_finishes_what_was_inserted_when_the_engine_loses_the_device(string use, bool applicationHears)
    {
        //Arrange
        using BudgetedGpu gpu = new BudgetedGpu(applicationHears);
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        Texture texture = gpu.Texture(Size);
        Texture other = gpu.Texture(Size);
        bool draws = use.StartsWith("drawn");
        bool isNew = use.EndsWith("new");
        if (!isNew)
        {
            // Both sides have used it, and WebGPU last, in a way that leaves it in another layout than Skia expects.
            gpu.Clear(texture);
            Assert.SkipWhen(gpu.Context.IsDeviceLost, "This driver counts the memory of the whole system, which is over the budget before the test begins.");
            using (GfxSurface before = gpu.Surface(texture)) before.Canvas.DrawRect(0, 0, 10, 10, blue);
            gpu.Insert();
            gpu.Context.Submit(new GfxGpuSubmitInfo { Sync = true });
            if (draws) gpu.Copy(texture, other);
            else gpu.Clear(texture);
        }

        //Act
        GfxSurface surface = draws ? gpu.Surface(texture) : GfxSurface.Create(gpu.Recorder, new GfxImageInfo(Size, Size, GfxColorType.Rgba8888, GfxAlphaType.Premul));
        GfxImage image = draws ? null : gpu.Image(texture);
        if (isNew) surface.Canvas.Clear(GfxColors.Red);
        if (!draws) surface.Canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
        surface.Canvas.DrawRect(20, 20, 10, 10, blue);
        gpu.Insert();
        int pictures = 0;
        int without = 0;
        gpu.Context.RequestReadPixels(surface, new GfxImageInfo(Size, Size, GfxColorType.Rgba8888, GfxAlphaType.Premul), new GfxRectI(0, 0, Size, Size), result =>
        {
            if (result == null) without++;
            else pictures++;
        });
        gpu.Lose();
        bool hadImage = HasImage(texture);
        bool submitted = gpu.Context.Submit(new GfxGpuSubmitInfo { Sync = true });

        //Assert
        (hadImage, submitted, gpu.Context.IsDeviceLost).Should().Be((false, true, true));
        (pictures, without).Should().Be((0, 1), "the texture's content is lost");

        // And everything can go, the texture's last handle before Skia's objects.
        Gpu.TextureRelease(texture);
        Gpu.TextureRelease(other);
        image?.Dispose();
        surface.Dispose();
        gpu.ShouldBeDrained();
    }

    [Fact]
    public void the_image_Skia_uses_outlives_the_loss_and_goes_when_Skia_has_finished()
    {
        //Arrange
        using BudgetedGpu gpu = new BudgetedGpu(true);
        using GfxPaint blue = new GfxPaint { Color = GfxColors.Blue };
        long before = GpuMemory();
        Assert.SkipWhen(before == 0, "This driver does not tell the memory of a process on the GPU.");
        const long Image = 8192L * 8192 * 4;    // so large that the engine gives it memory of its own
        Texture texture = gpu.Texture(8192);
        Texture unused = gpu.Texture(8192);

        //Act
        GfxSurface surface = gpu.Surface(texture);
        surface.Canvas.DrawRect(0, 0, 100, 100, blue);
        gpu.Insert();
        gpu.Lose();
        Gpu.TextureRelease(texture);
        Gpu.TextureRelease(unused);
        long afterLoss = GpuMemory() - before;
        afterLoss.Should().BeInRange(Image, 2 * Image, "of the two textures only the one Skia uses is left");
        bool submitted = gpu.Context.Submit(new GfxGpuSubmitInfo { Sync = true });
        surface.Dispose();
        gpu.ShouldBeDrained();
        long freed = before + afterLoss - GpuMemory();

        //Assert
        submitted.Should().BeTrue();
        freed.Should().BeGreaterThanOrEqualTo(Image);
    }

    /// <summary>A device with a Skia context, on an instance whose memory budget is a small part of what there is.</summary>
    private sealed class BudgetedGpu : IDisposable
    {
        private readonly int* losses = (int*)NativeMemory.AllocZeroed(sizeof(int));
        private readonly Instance instance;
        private readonly Adapter adapter;
        private readonly Device device;
        private readonly Queue queue;
        private readonly SharedGpuDevice shared;

        public BudgetedGpu(bool applicationHears)
        {
            byte percent = 5;
            InstanceExtras extras = new InstanceExtras { Backends = InstanceBackend.Vulkan, BudgetForDeviceLoss = &percent };
            extras.Chain.SType = InstanceExtras.StructType;
            InstanceDescriptor descriptor = new InstanceDescriptor { NextInChain = &extras.Chain };
            instance = Gpu.CreateInstance(&descriptor);
            adapter = GpuSession.RequestAdapter(instance, out string noAdapter);
            Assert.SkipWhen(adapter.IsNull, "This machine has no usable adapter: " + noAdapter);
            DeviceDescriptor request = new DeviceDescriptor { UncapturedErrorCallbackInfo = new UncapturedErrorCallbackInfo { Callback = &OnError } };
            if (applicationHears) request.DeviceLostCallbackInfo = new DeviceLostCallbackInfo { Mode = CallbackMode.AllowSpontaneous, Callback = &OnLost, Userdata1 = losses };
            device = GpuSession.RequestDevice(instance, adapter, &request, out string noDevice);
            device.IsNull.Should().BeFalse(noDevice);
            Assert.SkipUnless(HasBudget(), "The driver has no VK_EXT_memory_budget.");
            queue = Gpu.DeviceGetQueue(device);
            shared = SharedGpuDevice.Find(new Engine.Device(device.Handle));
            using GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext { Instance = instance.Handle, Device = device.Handle, Queue = queue.Handle };
            Context = GfxGpuContext.CreateWebGpu(backend);
            Recorder = Context.CreateRecorder();
            Hears = applicationHears;
        }

        public GfxGpuContext Context { get; }

        public GfxGpuRecorder Recorder { get; }

        private bool Hears { get; }

        private bool HasBudget()
        {
            CodebrixVulkanDeviceInfo info = default;
            Gpu.CodebrixDeviceGetVulkanInfo(device, &info).Should().Be(Status.Success);
            for (nuint index = 0; index < info.EnabledDeviceExtensionCount; index++)
            {
                if (WgpuString.ToManaged(info.EnabledDeviceExtensions[index].Name) == "VK_EXT_memory_budget") return true;
            }

            return false;
        }

        public Texture Texture(uint size)
        {
            TextureDescriptor descriptor = new TextureDescriptor
            {
                Dimension = TextureDimension.Dimension2D, Format = TextureFormat.RGBA8Unorm, MipLevelCount = 1, SampleCount = 1, Usage = AllUsages,
                Size = new Extent3D { Width = size, Height = size, DepthOrArrayLayers = 1 },
            };
            return Gpu.DeviceCreateTexture(device, &descriptor);
        }

        /// <summary>Makes textures until the engine says that the device is lost, and lets it free everything.</summary>
        public void Lose()
        {
            Texture probe = Texture(1);
            HasImage(probe).Should().BeTrue();
            List<Texture> many = new List<Texture>();
            while (many.Count < 200 && !shared.IsLost && HasImage(probe))
            {
                many.Add(Texture(8192));     // nothing is written into it, so most drivers only count it
                Gpu.DevicePoll(device, 0, null);
                Gpu.DevicePoll(device, 0, null);
            }

            // The engine frees the textures of a lost device in the first poll after the GPU has finished, which can take a
            // while when other programs use it too.
            for (int attempt = 0; attempt < 2000 && HasImage(probe); attempt++)
            {
                Thread.Sleep(5);
                Gpu.DevicePoll(device, 0, null);
            }

            bool hasImage = HasImage(probe);
            if (shared.IsLost) hasImage.Should().BeFalse("the engine frees the textures of a lost device");
            Assert.SkipWhen(hasImage, "The engine did not give the device up: the driver counts less memory than " + many.Count + " textures of 256 MB should take.");
            foreach (Texture texture in many) Gpu.TextureRelease(texture);
            Gpu.TextureRelease(probe);
            Volatile.Read(ref *losses).Should().Be(Hears ? 1 : 0);
        }

        public void Clear(Texture texture)
        {
            TextureView view = Gpu.TextureCreateView(texture, null);
            RenderPassColorAttachment attachment = new RenderPassColorAttachment
            {
                View = view, LoadOp = LoadOp.Clear, StoreOp = StoreOp.Store, DepthSlice = Constants.DepthSliceUndefined, ClearValue = new Color { R = 1, A = 1 },
            };
            RenderPassDescriptor descriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &attachment };
            CommandEncoder encoder = Gpu.DeviceCreateCommandEncoder(device, null);
            RenderPassEncoder pass = Gpu.CommandEncoderBeginRenderPass(encoder, &descriptor);
            Gpu.RenderPassEncoderEnd(pass);
            Gpu.RenderPassEncoderRelease(pass);
            Gpu.TextureViewRelease(view);
            Submit(encoder);
        }

        public void Copy(Texture from, Texture to)
        {
            TexelCopyTextureInfo source = new TexelCopyTextureInfo { Texture = from, Aspect = TextureAspect.All };
            TexelCopyTextureInfo destination = new TexelCopyTextureInfo { Texture = to, Aspect = TextureAspect.All };
            Extent3D size = new Extent3D { Width = Size, Height = Size, DepthOrArrayLayers = 1 };
            CommandEncoder encoder = Gpu.DeviceCreateCommandEncoder(device, null);
            Gpu.CommandEncoderCopyTextureToTexture(encoder, &source, &destination, &size);
            Submit(encoder);
        }

        private void Submit(CommandEncoder encoder)
        {
            CommandBuffer commands = Gpu.CommandEncoderFinish(encoder, null);
            Gpu.CommandEncoderRelease(encoder);
            Gpu.QueueSubmit(queue, 1, &commands);
            Gpu.CommandBufferRelease(commands);
        }

        public GfxSurface Surface(Texture texture)
        {
            using GfxGpuBackendTexture wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle);
            return GfxSurface.Create(Recorder, wrapped, GfxColorType.Rgba8888);
        }

        public GfxImage Image(Texture texture)
        {
            using GfxGpuBackendTexture wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle);
            return GfxImage.FromTexture(Recorder, wrapped, GfxColorType.Rgba8888, GfxAlphaType.Premul);
        }

        public void Insert()
        {
            using GfxGpuRecording recording = Recorder.Snap();
            Context.InsertRecording(recording).Should().Be(GfxGpuInsertStatus.Success);
        }

        public void ShouldBeDrained()
        {
            SharedGpuStatistics now = default;
            for (int attempt = 0; attempt < 400; attempt++)
            {
                Context.CheckAsyncWorkCompletion();
                shared.Collect();
                now = shared.GetStatistics();
                if (now.LiveTextures == 0 && now.SkiaSessions == 0 && now.Waiting == 0) break;
                Thread.Sleep(5);
            }

            (now.LiveTextures, now.SkiaSessions, now.Waiting).Should().Be((0, 0, 0), now.ToString());
        }

        public void Dispose()
        {
            Recorder?.Dispose();
            Context?.Dispose();
            if (!queue.IsNull) Gpu.QueueRelease(queue);
            if (!device.IsNull) Gpu.DeviceRelease(device);
            if (!adapter.IsNull) Gpu.AdapterRelease(adapter);
            Gpu.InstanceRelease(instance);
            NativeMemory.Free(losses);
        }

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static void OnLost(Device* device, DeviceLostReason reason, StringView message, void* losses, void* unused) => Interlocked.Increment(ref *(int*)losses);

        // The engine reports what is done with a lost device.
        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
        private static void OnError(Device* device, ErrorType type, StringView message, void* unused1, void* unused2)
        {
        }
    }
}
