using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;
using static CodeBrix.GraphicsCore.Android.Tests.GpuSharing.SharedGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>The GPU objects of the Skia API: what they say of themselves, and the rules their handles follow here.</summary>
[Collection(nameof(RunAloneCollection))]
public unsafe class GraphiteTests
{
    [Fact]
    public void a_context_made_from_a_WebGPU_device_says_WebGpu()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        Texture texture = gpu.Texture(20, 30);

        //Act
        using GfxGpuBackendTexture wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle);

        //Assert
        (gpu.Context.Backend, gpu.Recorder.Backend, wrapped.Backend).Should().Be((GfxGpuBackend.WebGpu, GfxGpuBackend.WebGpu, GfxGpuBackend.WebGpu));
        (wrapped.IsValid, wrapped.Dimensions).Should().Be((true, new GfxSizeI(20, 30)));
        GfxGpuContext.IsBackendAvailable(GfxGpuBackend.WebGpu).Should().BeTrue();
        GfxGpuContext.IsBackendAvailable(GfxGpuBackend.Vulkan).Should().BeTrue();
        GfxGpuContext.IsBackendAvailable(GfxGpuBackend.Metal).Should().BeFalse();
        gpu.Context.MaxTextureSize.Should().BeGreaterThan(4095).And.Be(gpu.Recorder.MaxTextureSize);
        gpu.Context.SupportsProtectedContent.Should().BeFalse();
        Gpu.TextureRelease(texture);
    }

    [Fact]
    public void the_budget_and_the_clean_up_reach_Skia()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();

        //Act
        gpu.Context.MaxBudgetedBytes = 12_345_678;
        gpu.Context.PerformDeferredCleanup(TimeSpan.FromSeconds(1));
        gpu.Context.FreeGpuResources();

        //Assert
        gpu.Context.MaxBudgetedBytes.Should().Be(12_345_678);
        gpu.Context.CurrentBudgetedBytes.Should().BeInRange(0, 12_345_678);
    }

    [Fact]
    public void Metal_is_not_supported()
    {
        //Arrange
        using GfxGpuMtlBackendContext metal = new GfxGpuMtlBackendContext { MtlDevice = 1, MtlQueue = 1 };

        //Act
        Action context = () => GfxGpuContext.CreateMetal(metal);
        Action texture = () => GfxGpuBackendTexture.CreateMetal(1, 1, 1);

        //Assert
        context.Should().Throw<PlatformNotSupportedException>();
        texture.Should().Throw<PlatformNotSupportedException>();
    }

    [Fact]
    public void a_release_callback_runs_once_when_Skia_has_finished_and_may_use_WebGPU()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        List<string> released = new List<string>();
        Texture texture = gpu.Texture(16, 16);
        using GfxGpuBackendTexture wrapped = GfxGpuBackendTexture.CreateWebGpu(texture.Handle);
        void Release(string what)
        {
            released.Add(what);
            gpu.SubmitNothing();
        }

        //Act
        GfxSurface surface = GfxSurface.Create(gpu.Recorder, wrapped, GfxColorType.Rgba8888, null, null, () => Release("surface"));
        GfxImage image = GfxImage.FromTexture(gpu.Recorder, wrapped, GfxColorType.Rgba8888, GfxAlphaType.Premul, null, () => Release("image"));
        GfxSurface refused = GfxSurface.Create(gpu.Recorder, wrapped, GfxColorType.RgbaF32, null, null, () => Release("refused"));
        string[] beforeTheEnd = released.ToArray();
        surface.Canvas.Clear(GfxColors.Red);
        image.Dispose();
        surface.Dispose();
        gpu.Insert();
        gpu.Submit(sync: true);

        //Assert
        refused.Should().BeNull();
        beforeTheEnd.Should().Equal("refused");
        released.Order().Should().Equal("image", "refused", "surface");
        Gpu.TextureRelease(texture);
    }

    [Fact]
    public void a_context_on_a_Vulkan_device_of_the_application_draws()
    {
        //Arrange - somebody's Vulkan device, here one the WebGPU engine made and nothing else uses meanwhile
        using SharedGpu gpu = new SharedGpu(withContext: false);
        CodebrixVulkanDeviceInfo info = default;
        Gpu.CodebrixDeviceGetVulkanInfo(gpu.Device.Device, &info).Should().Be(Status.Success);
        delegate* unmanaged<IntPtr, byte*, IntPtr> getInstanceProc = (delegate* unmanaged<IntPtr, byte*, IntPtr>)info.GetInstanceProcAddr;
        IntPtr vulkan = (IntPtr)info.Instance;
        using GfxGpuVkBackendContext backend = new GfxGpuVkBackendContext
        {
            VkInstance = vulkan, VkPhysicalDevice = (IntPtr)info.PhysicalDevice, VkDevice = (IntPtr)info.Device, VkQueue = (IntPtr)info.Queue,
            GraphicsQueueIndex = info.QueueFamilyIndex, MaxApiVersion = info.InstanceApiVersion,
            GetProcedureAddress = (name, instance, device) =>
            {
                IntPtr text = Marshal.StringToCoTaskMemUTF8(name);
                IntPtr address = getInstanceProc(device != IntPtr.Zero ? vulkan : instance, (byte*)text);
                Marshal.FreeCoTaskMem(text);
                return address;
            },
        };
        GfxGpuVkTextureInfo textureInfo = new GfxGpuVkTextureInfo { SampleCount = 1, Format = 37, ImageUsageFlags = 0x97, AspectMask = 1 };

        //Act
        GfxGpuContext context = GfxGpuContext.CreateVulkan(backend);
        context.Should().NotBeNull();
        GfxGpuRecorder recorder = context.CreateRecorder();
        using GfxGpuTextureInfo made = GfxGpuTextureInfo.CreateVulkan(textureInfo);
        GfxGpuBackendTexture texture = recorder.CreateBackendTexture(40, 20, made);
        uint pixel = 0;
        using (GfxSurface surface = GfxSurface.Create(recorder, texture, GfxColorType.Rgba8888))
        {
            surface.Canvas.Clear(GfxColors.Lime);
            using (GfxGpuRecording recording = recorder.Snap()) context.InsertRecording(recording);
            context.RequestReadPixels(surface, new GfxImageInfo(40, 20, GfxColorType.Rgba8888), new GfxRectI(0, 0, 40, 20), result => pixel = MemoryMarshal.Read<uint>(result.GetPlaneData(0)));
            context.Submit(new GfxGpuSubmitInfo { Sync = true });
        }

        //Assert
        pixel.Should().Be(Pixel(0, 255, 0));
        (context.Backend, recorder.Backend, texture.Backend, made.Backend).Should().Be((GfxGpuBackend.Vulkan, GfxGpuBackend.Vulkan, GfxGpuBackend.Vulkan, GfxGpuBackend.Vulkan));
        (made.IsValid, made.SampleCount, made.Mipmapped, texture.IsValid, texture.Dimensions).Should().Be((true, 1, false, true, new GfxSizeI(40, 20)));
        Texture webGpu = gpu.Texture(16, 16);
        Action mixed = () => gpu.Surface(webGpu, recorder: recorder);
        mixed.Should().Throw<PlatformNotSupportedException>().Which.Message.Should().Contain("CreateWebGpu");
        recorder.Snap()?.Dispose();
        context.DeleteBackendTexture(texture);
        texture.Dispose();
        recorder.Dispose();
        context.Dispose();
        Gpu.TextureRelease(webGpu);
    }

    // Skia calls the first two functions without looking whether it got them; an exception in native code ends the process.
    [Theory]
    [InlineData("vkEnumerateInstanceVersion")]
    [InlineData("vkGetPhysicalDeviceProperties")]
    [InlineData("vkCreateFence")]
    [InlineData("vkDestroyDevice")]
    public void a_Vulkan_lookup_that_fails_does_not_end_the_process(string function)
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu(withContext: false);
        using GfxGpuVkBackendContext throwing = VulkanContext(gpu, name => name == function ? throw new InvalidOperationException("no " + name) : null);
        using GfxGpuVkBackendContext missing = VulkanContext(gpu, name => name == function ? IntPtr.Zero : null);
        using GfxGpuVkBackendContext complete = VulkanContext(gpu, _ => null);

        //Act
        Action create = () => GfxGpuContext.CreateVulkan(throwing);
        GfxGpuContext without = GfxGpuContext.CreateVulkan(missing);
        GfxGpuContext context = GfxGpuContext.CreateVulkan(complete);

        //Assert
        create.Should().ThrowExactly<InvalidOperationException>().WithMessage("no " + function);
        without.Should().BeNull();
        context.Should().NotBeNull();
        context.Dispose();
    }

    // The device of the WebGPU engine, which nothing else uses meanwhile. The answer of a lookup is null for the real function.
    private static GfxGpuVkBackendContext VulkanContext(SharedGpu gpu, Func<string, IntPtr?> lookup)
    {
        CodebrixVulkanDeviceInfo info = default;
        Gpu.CodebrixDeviceGetVulkanInfo(gpu.Device.Device, &info).Should().Be(Status.Success);
        delegate* unmanaged<IntPtr, byte*, IntPtr> getInstanceProc = (delegate* unmanaged<IntPtr, byte*, IntPtr>)info.GetInstanceProcAddr;
        IntPtr vulkan = (IntPtr)info.Instance;
        return new GfxGpuVkBackendContext
        {
            VkInstance = vulkan, VkPhysicalDevice = (IntPtr)info.PhysicalDevice, VkDevice = (IntPtr)info.Device, VkQueue = (IntPtr)info.Queue,
            GraphicsQueueIndex = info.QueueFamilyIndex, MaxApiVersion = info.InstanceApiVersion,
            GetProcedureAddress = (name, instance, device) =>
            {
                if (lookup(name) is IntPtr answer) return answer;
                IntPtr text = Marshal.StringToCoTaskMemUTF8(name);
                IntPtr address = getInstanceProc(device != IntPtr.Zero ? vulkan : instance, (byte*)text);
                Marshal.FreeCoTaskMem(text);
                return address;
            },
        };
    }

    [Fact]
    public void the_image_cache_gives_the_same_image_to_Skia_many_times()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        using GfxGpuImageCache cache = new GfxGpuImageCache();
        int uploads = 0;
        using GfxGpuRecorder recorder = gpu.Context.CreateRecorder(-1, (owner, source, mipmapped) =>
        {
            uploads++;
            return cache.FindOrCreate(owner, source, mipmapped);
        });
        using GfxSurface surface = GfxSurface.Create(recorder, new GfxImageInfo(64, 64, GfxColorType.Rgba8888, GfxAlphaType.Premul));
        using GfxImage red = Raster(GfxColors.Red);
        using GfxImage green = Raster(GfxColors.Lime);
        int wrong = 0;

        //Act
        for (int frame = 0; frame < 20; frame++)
        {
            surface.Canvas.Clear(GfxColors.Black);
            surface.Canvas.DrawImage(red, 0, 0, GfxSamplingOptions.Default);
            surface.Canvas.DrawImage(green, 20, 0, GfxSamplingOptions.Default);
            surface.Canvas.DrawImage(red, 40, 0, GfxSamplingOptions.Default);
            using (GfxGpuRecording recording = recorder.Snap()) gpu.Context.InsertRecording(recording);
            uint[] pixels = gpu.Read(surface, 64, 64);
            if (pixels[(5 * 64) + 5] != Pixel(255, 0, 0) || pixels[(5 * 64) + 25] != Pixel(0, 255, 0) || pixels[(5 * 64) + 45] != Pixel(255, 0, 0)) wrong++;
        }

        //Assert
        wrong.Should().Be(0);
        uploads.Should().Be(60);

        // The image Skia was given can still be used directly.
        using (GfxImage direct = cache.FindOrCreate(recorder, red, false))
        {
            (direct.Width, direct.IsTextureBacked).Should().Be((16, true));
            surface.Canvas.Clear(GfxColors.Black);
            surface.Canvas.DrawImage(direct, 0, 0, GfxSamplingOptions.Default);
            surface.Canvas.DrawImage(red, 20, 0, GfxSamplingOptions.Default);
        }

        using (GfxGpuRecording recording = recorder.Snap()) gpu.Context.InsertRecording(recording);
        uint[] last = gpu.Read(surface, 64, 64);
        (last[(5 * 64) + 5], last[(5 * 64) + 25]).Should().Be((Pixel(255, 0, 0), Pixel(255, 0, 0)));
    }

    [Fact]
    public void FreeGpuResources_gives_the_memory_of_the_recorder_back_to_the_system()
    {
        //Arrange
        using SharedGpu gpu = new SharedGpu();
        Assert.SkipUnless(SharedGpu.GpuMemory() > 0, "The driver does not tell how much memory is in use.");
        long filled = 0, kept = 0;

        //Act
        DrawLayers();
        filled = SharedGpu.GpuMemory();
        gpu.Context.PerformDeferredCleanup(TimeSpan.Zero);
        kept = SharedGpu.GpuMemory();
        gpu.Recorder.FreeGpuResources();
        gpu.Context.CheckAsyncWorkCompletion();

        //Assert
        long freed = kept - SharedGpu.GpuMemory();
        freed.Should().BeGreaterThan(16L * 1024 * 1024, $"{filled >> 20} MB were in use, and {kept >> 20} MB after cleaning the context");

        // Layers of different sizes: Skia's recorder keeps their textures.
        void DrawLayers()
        {
            using GfxSurface surface = gpu.Screen(2048, 2048);
            using GfxPaint blur = new GfxPaint { ImageFilter = GfxImageFilter.CreateBlur(9, 9) };
            using GfxPaint red = new GfxPaint { Color = GfxColors.Red };
            for (int size = 500; size <= 2000; size += 500)
            {
                surface.Canvas.SaveLayer(new GfxRect(0, 0, size, size), blur);
                surface.Canvas.DrawCircle(size / 2f, size / 2f, size / 3f, red);
                surface.Canvas.Restore();
                gpu.Insert();
                gpu.Submit(sync: true);
            }
        }
    }

    [Fact]
    public void no_handles_are_left_after_drawing_with_everything()
    {
        //Arrange
        Draw();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        int before = HandleTable.Objects().Length;

        //Act
        for (int index = 0; index < 5; index++) Draw();
        GC.Collect();
        GC.WaitForPendingFinalizers();

        //Assert
        HandleTable.Objects().Length.Should().BeLessThanOrEqualTo(before);

        static void Draw()
        {
            using SharedGpu gpu = new SharedGpu();
            using GfxGpuImageCache cache = new GfxGpuImageCache();
            using GfxGpuRecorder recorder = gpu.Context.CreateRecorder(-1, cache.FindOrCreate);
            using GfxImage red = Raster(GfxColors.Red);
            Texture texture = gpu.Texture(32, 32);
            using (GfxSurface surface = gpu.Surface(texture, recorder: recorder))
            using (GfxImage snapshot = surface.Snapshot())
            using (GfxImage upload = red.ToTextureImage(recorder, true))
            {
                surface.Canvas.DrawImage(red, 0, 0, GfxSamplingOptions.Default);
                surface.Canvas.DrawImage(snapshot, 5, 5, GfxSamplingOptions.Default);
                surface.Canvas.DrawImage(upload, 9, 9, GfxSamplingOptions.Default);
                using GfxGpuRecording recording = recorder.Snap();
                gpu.Context.InsertRecording(recording);
                gpu.Read(surface, 32, 32);
            }

            Gpu.TextureRelease(texture);
        }
    }

    private static GfxImage Raster(GfxColor color)
    {
        using GfxBitmap bitmap = new GfxBitmap(new GfxImageInfo(16, 16));
        bitmap.Erase(color);
        return GfxImage.FromBitmap(bitmap);
    }
}
