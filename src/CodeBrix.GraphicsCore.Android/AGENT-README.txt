================================================================================
AGENT-README: CodeBrix.GraphicsCore.Android
A Guide for AI Coding Agents - CONSUMING the
CodeBrix.GraphicsCore.Android.ApacheLicenseForever NuGet package
================================================================================

OVERVIEW
========
This package makes CodeBrix.GraphicsCore work in an Android application. It
has no public types. All types and the whole API are those of
CodeBrix.GraphicsCore.ApacheLicenseForever, and that package's AGENT-README is
the guide to them; this file has only what is particular to Android.

CodeBrix.GraphicsCore does its work through a platform library that it finds
by name at run time. On Android that library is this package's
CodeBrix.GraphicsCore.Android.dll. It carries every operation out with:

  SkiaSharp, SkiaSharp.Skottie      2D drawing (CPU, and Graphite on the GPU),
                                    documents, codecs, Lottie animations
  HarfBuzzSharp                     text shaping
  CodeBrix.WebGpu.Native            WebGPU (the wgpu engine, on Vulkan)

Those packages bring the Android native libraries. The application never
calls them itself for what CodeBrix.GraphicsCore does.


INSTALLATION
============
    dotnet add package CodeBrix.GraphicsCore.Android.ApacheLicenseForever

  Package id:        CodeBrix.GraphicsCore.Android.ApacheLicenseForever
  Assembly:          CodeBrix.GraphicsCore.Android.dll (no public types)
  Target framework:  net11.0-android37.1
  Android:           13 (API level 33) or later
  ABIs:              arm64-v8a and x86_64 (android-arm64, android-x64)
  License:           Apache-2.0 AND BSD-3-Clause
  Dependencies:      CodeBrix.GraphicsCore.ApacheLicenseForever (the same
                     version), SkiaSharp, SkiaSharp.Skottie, HarfBuzzSharp,
                     CodeBrix.WebGpu.Native.MitLicenseForever - all added by
                     NuGet

Who references what:
  - The ANDROID APPLICATION references this package. A project that targets
    several platforms adds it for Android only:
        <ItemGroup Condition="$([MSBuild]::GetTargetPlatformIdentifier('$(TargetFramework)')) == 'android'">
          <PackageReference Include="CodeBrix.GraphicsCore.Android.ApacheLicenseForever" Version="..." />
        </ItemGroup>
  - A LIBRARY references CodeBrix.GraphicsCore.ApacheLicenseForever only, and
    targets net10.0. The same assembly then runs on Android and on the
    desktop. So do CodeBrix.GraphicsCore.Svg and .Graphics3D.
  - Never add a desktop platform package (LinuxX64, WindowsX64 ...) to an
    Android application, nor this one to a desktop application.

Versions:
  - Use the same version of all CodeBrix.GraphicsCore packages. A pair that
    does not fit together is refused at the first call with a
    GraphicsCoreNativeLibraryException that names both versions.
  - The versions NuGet installs with this package are the oldest ones it works
    with (they are in the dependency list of its nuget.org page). An
    application may reference newer ones itself, never older ones. An older
    native library of SkiaSharp or CodeBrix.WebGpu.Native is refused at the
    first call, by an exception that names the package to update.
  - SkiaSharp and SkiaSharp.Skottie have to be the same version, and
    SkiaSharp's native packages the version of SkiaSharp.

Project settings: SupportedOSPlatformVersion 33 or later; RuntimeIdentifiers
android-arm64 and android-x64 or one of them; AllowUnsafeBlocks for code that
uses the WebGPU binding. No permission and no manifest entry is needed.

Trimming: the application can be trimmed, with .NET for Android's default for
Release builds and with <TrimMode>full</TrimMode>. Nothing has to be kept by
hand: CodeBrix.GraphicsCore names the platform library in a way the trimmer
understands.

Start-up check:
    GraphicsCoreNativeLibraries.EnsureAvailable();
loads the 2D and the text library, and throws a
GraphicsCoreNativeLibraryException that says what is wrong.
CodeBrixWebGpuNative.EnsureLoaded() does the same for WebGPU.


ONE GPU DEVICE FOR WEBGPU AND SKIA
==================================
As on the desktop: WebGpuDevice.Create() makes the device,
GfxGpuContext.CreateWebGpu(backend) makes Skia's context on it, and both draw
into the same textures without copies, in the order of the submits. The code is
the same. On Android two renderers share one Vulkan device underneath, which
this package keeps apart and in step. That works for everything that goes
through CodeBrix.GraphicsCore, and leads to these rules.

WHICH WEBGPU TEXTURES SKIA CAN USE

  To DRAW INTO (GfxSurface.Create (recorder, GfxGpuBackendTexture.CreateWebGpu
  (texture.Handle), ...)), the texture must be
    - created with WebGpu.DeviceCreateTexture (Graphics3D does that)
    - two-dimensional, with one layer, one mip level and one sample
    - created with the usage RenderAttachment
    - in one of the formats R8Unorm, RG8Unorm, RGBA8Unorm, RGBA8UnormSrgb,
      BGRA8Unorm, BGRA8UnormSrgb, RGB10A2Unorm, RGBA16Float
  To SAMPLE (GfxImage.FromTexture), it must be
    - two-dimensional, with one layer, one mip level and one sample
    - created with the usage TextureBinding

  Any other texture gives a PlatformNotSupportedException that describes the
  texture and says what to change. In particular:
    - A texture of a WINDOW SURFACE cannot be drawn into by Skia. Draw into a
      texture of your own and copy it to the surface's with
      CommandEncoderCopyTextureToTexture (COMPLETE EXAMPLE below).
    - A multisampled target: let Skia draw into a texture with one sample, and
      resolve or draw the multisampled one with WebGPU.
    - A texture with mip levels or layers: draw into a plain one and copy.

  Making such a texture costs no more than making any other WebGPU texture.

  State every usage you need, also when it works without. A texture that Skia
  can draw into is made with TextureBinding, CopySrc and CopyDst in any case, so
  WebGPU does not complain here when your code uses it in a way the descriptor
  does not allow. The desktop does. TextureGetUsage returns what you asked for.

  One texture belongs to one GfxGpuContext at a time. Using it with a second
  context while the first still has a surface or an image over it throws an
  InvalidOperationException.

WHAT MUST NOT HAPPEN
  Nothing may go past CodeBrix.GraphicsCore to one of its devices, whether Skia
  uses the device or not. A submit it does not see can meet one of another
  thread, which can stop the GPU, and finds textures in a state it does not
  expect:
    - Do not call CodeBrix.WebGpu.Native (namespace CodeBrix.WebGpu.Native)
      with handles from CodeBrix.GraphicsCore. The two bindings have the same
      type names; use CodeBrix.GraphicsCore.WebGpu.Native only.
    - Native code that gets the device calls WebGPU through the function table
      only (NATIVE MODULES below). It never links to the engine's library
      libcodebrix_wgpu.so, loads it or looks functions up in it.
    - Submit to the VkQueue that CodebrixDeviceGetVulkanInfo reports only
      inside WebGpu.RunOnNativeQueue (FRAMES OF ANOTHER RENDERER below), in C#
      or in native code.
  A library that brings its own WebGPU creates a device of its own.

FRAMES OF ANOTHER RENDERER (one with a VkDevice of its own, such as a game engine)
    bool WebGpu.RunOnNativeQueue(Device device, Action action);
  Runs code that submits to the VkQueue by itself. Nothing else uses the queue
  until it returns. It must not wait for the GPU (no fence, no vkQueueWaitIdle)
  and must not call CodeBrix.GraphicsCore. It returns false, without running the
  code, when the device is lost.
  Once for each image: import the other renderer's hardware buffer on the
  VkDevice, make a VkImage of it, and wrap that with
  CodebrixDeviceCreateTextureFromVulkanImage (usage TextureBinding | CopySrc,
  state ShaderResource), GfxGpuBackendTexture.CreateWebGpu and
  GfxImage.FromTexture. Then for each frame:
    1. RunOnNativeQueue: submit a wait for the other renderer's semaphore (a
       sync file) and the barriers that take the image over from
       VK_QUEUE_FAMILY_FOREIGN_EXT into SHADER_READ_ONLY_OPTIMAL.
    2. Draw the GfxImage, insert the recording and submit the context.
    3. RunOnNativeQueue: submit the barrier that gives the image back, from
       SHADER_READ_ONLY_OPTIMAL, and a semaphore to export for the renderer.
  The image, its memory and the semaphores are yours. Free them after the
  GfxImage and the texture, when the GPU has finished with them.

NATIVE MODULES (C, C++ or Rust code on the same device)
  They work as on the desktop: CodeBrixWebGpuNative.GetProcTable,
  CodebrixDeviceHandoff.Fill and From, CodebrixFrameHandoff. The headers are in
  the folder include/ of the package
  CodeBrix.GraphicsCore.ApacheLicenseForever (its AGENT-README.txt, NATIVE
  MODULES). What is different on Android:
    - The table is the only way. The engine's library exports functions of the
      same names, so a module that links to it builds and seems to work, but
      its calls go past CodeBrix.GraphicsCore (WHAT MUST NOT HAPPEN).
    - The addresses of WebGpu.GetProcAddress, and of wgpuGetProcAddress in the
      table, are those of the table. Any other name gives null.
    - Threads, textures that Skia uses, and the order of the work follow the
      same rules as in C#. Any native thread can call the table.
    - Every entry of the table can be called. One that is not supported here
      (NOTES FOR ANDROID) or that fails writes an error to the log
      callback, and returns what says so in C: an error status, null or 0.
  Build the module with the NDK for the ABIs of the application and add it with
  AndroidNativeLibrary.

THREADS
  - A GfxGpuContext and its recorders, and all drawing with them, belong to one
    thread at a time.
  - Several threads can work on one device at the same time, each with its own
    GfxGpuContext, and with WebGPU. Their submits take turns by themselves.
  - Do not dispose objects of a GfxGpuContext on another thread while it
    draws. Objects that are never disposed are freed safely.
  - Call WebGpu.DevicePoll (device, 0, null) once a frame, or poll in another
    way. Callbacks run there, and memory of dropped textures is freed.

LOSS OF THE DEVICE
  WebGpuDevice.IsLost, WebGpuDeviceOptions.DeviceLost and the WebGPU
  device-lost callback report a loss, as on the desktop.
  GfxGpuContext.IsDeviceLost is true then as well, also when the device has no
  device-lost callback. Afterwards WebGPU calls report errors and
  SurfaceGetCurrentTexture returns the status Error. Drawing with Skia has no
  effect: InsertRecording returns AddCommandsFailed, and a read-back gives null.
  Dispose what was made with the device, in any order, and create a new device,
  context and surface.

  What was under way:
    - Recordings already inserted can still be submitted, safely. After
      DeviceDestroy they are drawn, and a read-back that Skia was asked for
      before gives its pixels. When the device was lost by itself, the content
      of the WebGPU textures is gone: such a read-back gives null, if it had
      not been submitted yet.
    - A WebGPU buffer map that is pending reports MapAsyncStatus.Aborted, as on
      the desktop. Check the status before you use the memory. Memory mapped
      earlier is gone too: BufferGetMappedRange returns null, so ask for it
      again after every poll.


PRESENTING TO THE SCREEN
========================
The window is an Android Surface: from a SurfaceView, or a TextureView's
SurfaceTexture. Get its ANativeWindow with ANativeWindow_fromSurface and chain
a SurfaceSourceAndroidNativeWindow to the SurfaceDescriptor.

  1. START EACH FRAME ON THE CHOREOGRAPHER'S SIGNAL and choose
     PresentMode.Mailbox when the surface offers it (Fifo otherwise). A frame
     asked for earlier waits inside SurfaceGetCurrentTexture for the display,
     and while it waits every other WebGPU submit on the device waits too, on
     all threads.
  2. RELEASE THE WEBGPU SURFACE INSIDE surfaceDestroyed, before the method
     returns: SurfaceUnconfigure, SurfaceRelease, then ANativeWindow_release.
     Android takes the window away then. When another thread draws, make the
     callback wait until that thread has let go. The device, the Skia context
     and all textures stay; keep them for the return of the application.
  3. In surfaceChanged (first time, rotation, return from the background) make
     the WebGPU surface and the texture of its size anew.
  4. Choose TextureFormat.RGBA8Unorm. Ask SurfaceGetCapabilities for the usages:
     with CopyDst, copy your picture into the surface's texture; without it,
     draw it there with a render pass that samples it.
  5. SurfaceGetCurrentTexture can return Outdated or Lost: configure again. With
     Timeout (no buffer within a second) skip the frame and change nothing. With
     Error, make a new surface or see LOSS OF THE DEVICE.
  6. Draw upright, in the window's width and height, whatever way the device is
     held. Android turns the frames when the screen is turned away from the
     panel's own orientation, in the display hardware or in its compositor, and
     there is nothing to configure for it. The Vulkan validation layer reports
     WARNING-Swapchain-PreTransform in that case: a performance hint, not an
     error in your code. On a large screen Android may ignore the orientation an
     activity asks for; the size given to surfaceChanged is the one that counts.


COMPLETE EXAMPLE: A VIEW DRAWN BY SKIA ON THE GPU
=================================================
Everything here runs on the main thread, where Android also calls the surface
callbacks. Use it as SetContentView (new GfxView (this, Draw)) with
void Draw (GfxCanvas canvas, int width, int height).

    using System;
    using System.Runtime.InteropServices;
    using Android.Content;
    using Android.Graphics;
    using Android.Runtime;
    using Android.Views;
    using CodeBrix.GraphicsCore.Skia;
    using CodeBrix.GraphicsCore.WebGpu.Native;
    using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;
    using GpuSurface = CodeBrix.GraphicsCore.WebGpu.Native.Surface;
    using GpuSurfaceTexture = CodeBrix.GraphicsCore.WebGpu.Native.SurfaceTexture;
    using GpuTexture = CodeBrix.GraphicsCore.WebGpu.Native.Texture;

    namespace MyApp;

    /// <summary>A view that Skia draws with the GPU, one picture for each frame of the display.</summary>
    public sealed unsafe class GfxView : SurfaceView, ISurfaceHolderCallback, Choreographer.IFrameCallback
    {
        private readonly Action<GfxCanvas, int, int> draw;
        private WebGpuDevice device;
        private GfxGpuContext context;
        private GfxGpuImageCache images;
        private GfxGpuRecorder recorder;
        private IntPtr window;
        private GpuSurface surface;
        private GpuTexture picture;
        private int width, height;

        public GfxView(Context owner, Action<GfxCanvas, int, int> draw)
            : base(owner)
        {
            this.draw = draw;
            Holder.AddCallback(this);
        }

        public int Frames { get; private set; }

        [DllImport("android")]
        private static extern IntPtr ANativeWindow_fromSurface(IntPtr environment, IntPtr surface);

        [DllImport("android")]
        private static extern void ANativeWindow_release(IntPtr window);

        public void SurfaceCreated(ISurfaceHolder holder)
        {
        }

        // The window is there, or has another size (rotation).
        public void SurfaceChanged(ISurfaceHolder holder, Format format, int width, int height)
        {
            bool drawing = !surface.IsNull;
            ReleaseSurface();
            (this.width, this.height) = (width, height);
            window = ANativeWindow_fromSurface(JNIEnv.Handle, holder.Surface.Handle);
            CreateSurface();
            if (!drawing) Choreographer.Instance.PostFrameCallback(this);
        }

        // Android takes the window away when this method returns: the WebGPU surface must be gone by then.
        public void SurfaceDestroyed(ISurfaceHolder holder) => ReleaseSurface();

        // The display's signal: a new frame begins.
        public void DoFrame(long frameTimeNanos)
        {
            if (surface.IsNull) return;
            Choreographer.Instance.PostFrameCallback(this);
            if (device.IsLost)
            {
                ReleaseSurface(keepWindow: true);
                ReleaseDevice();
                CreateSurface();
            }

            DrawFrame();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ReleaseSurface();
                ReleaseDevice();
            }

            base.Dispose(disposing);
        }

        private void CreateDevice()
        {
            device = WebGpuDevice.Create();
            using GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext { Instance = device.Instance.Handle, Device = device.Device.Handle, Queue = device.Queue.Handle };
            context = GfxGpuContext.CreateWebGpu(backend);
            images = new GfxGpuImageCache();
            recorder = context.CreateRecorder(-1, images.FindOrCreate);
        }

        private void ReleaseDevice()
        {
            recorder?.Dispose();
            images?.Dispose();
            context?.Dispose();
            device?.Dispose();
            (recorder, images, context, device) = (null, null, null, null);
        }

        private void CreateSurface()
        {
            if (device == null) CreateDevice();
            SurfaceSourceAndroidNativeWindow source = new SurfaceSourceAndroidNativeWindow { Window = (void*)window };
            source.Chain.SType = SurfaceSourceAndroidNativeWindow.StructType;
            SurfaceDescriptor descriptor = new SurfaceDescriptor { NextInChain = &source.Chain };
            surface = Gpu.InstanceCreateSurface(device.Instance, &descriptor);
            if (surface.IsNull) throw new InvalidOperationException("No WebGPU surface for this window.");
            Configure();

            // Skia draws into this texture, not into those of the surface.
            TextureDescriptor texture = new TextureDescriptor
            {
                Dimension = TextureDimension.Dimension2D, Format = TextureFormat.RGBA8Unorm, MipLevelCount = 1, SampleCount = 1,
                Usage = TextureUsage.RenderAttachment | TextureUsage.TextureBinding | TextureUsage.CopySrc,
                Size = new Extent3D { Width = (uint)width, Height = (uint)height, DepthOrArrayLayers = 1 },
            };
            picture = Gpu.DeviceCreateTexture(device.Device, &texture);
        }

        private void Configure()
        {
            SurfaceCapabilities capabilities = default;
            Gpu.SurfaceGetCapabilities(surface, device.Adapter, &capabilities);
            bool canCopy = (capabilities.Usages & TextureUsage.CopyDst) != 0;
            bool hasMailbox = new ReadOnlySpan<PresentMode>(capabilities.PresentModes, (int)capabilities.PresentModeCount).Contains(PresentMode.Mailbox);
            Gpu.SurfaceCapabilitiesFreeMembers(capabilities);
            if (!canCopy) throw new NotSupportedException("Draw the picture into the surface's texture with a render pass instead.");
            SurfaceConfiguration configuration = new SurfaceConfiguration
            {
                Device = device.Device, Format = TextureFormat.RGBA8Unorm, Usage = TextureUsage.RenderAttachment | TextureUsage.CopyDst, Width = (uint)width, Height = (uint)height,
                AlphaMode = CompositeAlphaMode.Auto, PresentMode = hasMailbox ? PresentMode.Mailbox : PresentMode.Fifo,
            };
            Gpu.SurfaceConfigure(surface, &configuration);
        }

        private void ReleaseSurface(bool keepWindow = false)
        {
            if (!picture.IsNull) Gpu.TextureRelease(picture);
            if (!surface.IsNull)
            {
                Gpu.SurfaceUnconfigure(surface);
                Gpu.SurfaceRelease(surface);
            }

            (picture, surface) = (default, default);
            if (keepWindow || window == IntPtr.Zero) return;
            ANativeWindow_release(window);
            window = IntPtr.Zero;
        }

        private void DrawFrame()
        {
            using (GfxGpuBackendTexture target = GfxGpuBackendTexture.CreateWebGpu(picture.Handle))
            using (GfxSurface canvas = GfxSurface.Create(recorder, target, GfxColorType.Rgba8888))
            {
                draw(canvas.Canvas, width, height);
                using GfxGpuRecording recording = recorder.Snap();
                context.InsertRecording(recording);
            }

            context.Submit();

            GpuSurfaceTexture frame = default;
            Gpu.SurfaceGetCurrentTexture(surface, &frame);
            if (frame.Status is SurfaceGetCurrentTextureStatus.SuccessOptimal or SurfaceGetCurrentTextureStatus.SuccessSuboptimal)
            {
                CommandEncoder encoder = Gpu.DeviceCreateCommandEncoder(device.Device, null);
                TexelCopyTextureInfo from = new TexelCopyTextureInfo { Texture = picture, Aspect = TextureAspect.All };
                TexelCopyTextureInfo to = new TexelCopyTextureInfo { Texture = frame.Texture, Aspect = TextureAspect.All };
                Extent3D size = new Extent3D { Width = (uint)width, Height = (uint)height, DepthOrArrayLayers = 1 };
                Gpu.CommandEncoderCopyTextureToTexture(encoder, &from, &to, &size);
                CommandBuffer commands = Gpu.CommandEncoderFinish(encoder, null);
                Gpu.CommandEncoderRelease(encoder);
                Gpu.QueueSubmit(device.Queue, 1, &commands);
                Gpu.CommandBufferRelease(commands);
                Gpu.SurfacePresent(surface);
                Frames++;
            }
            else if (frame.Status is SurfaceGetCurrentTextureStatus.Outdated or SurfaceGetCurrentTextureStatus.Lost)
            {
                Configure();
            }

            if (!frame.Texture.IsNull) Gpu.TextureRelease(frame.Texture);
            Gpu.DevicePoll(device.Device, 0, null);     // runs callbacks and frees what the GPU has finished with
        }
    }


NOTES FOR ANDROID
=================
What is not listed here works as the main AGENT-README describes it. An
operation that is not supported throws a PlatformNotSupportedException whose
message says "is not supported on Android" and names it.

GPU and Skia
  * GfxGpuContext.CreateMetal, GfxGpuBackendTexture.CreateMetal: not supported.
    Use CreateWebGpu.
  * Textures Skia can draw into or sample: see ONE GPU DEVICE above.
  * GfxGpuContext.CreateVulkan works here (on the desktop it returns null), on
    a Vulkan device of your own. Such a context cannot use WebGPU textures. Use
    CreateWebGpu unless you have your own Vulkan code. When GetProcedureAddress
    throws, CreateVulkan throws that exception; when it does not have a function
    Skia needs, CreateVulkan returns null.
  * GfxGpuRecorder.FreeGpuResources works, but does nothing while one of the
    recorder's surfaces is alive: dispose them first. Call it when the system
    asks for memory, together with GfxGpuContext.FreeGpuResources.
    GfxGpuRecorder.PerformDeferredCleanup and GfxGpuRecorder.CurrentBudgetedBytes
    are not supported: SkiaSharp has no function for them.
  * Antialiased edges on Intel GPUs: Skia does not use its internal
    multisampling there, so path edges can look slightly different from other
    GPUs. Not an error. But a curve exactly 1 wide has gaps then, as with
    InternalMultisampleCount = 1 on every GPU: draw it 1.01 wide.
  * Intel GPUs: about once in several hundred drawings one or two pixels at the
    edge of a letter came out wrong, for one frame. SkiaSharp does it without
    this package too. There is nothing to do about it.
  * Skia corrects known faults of GPU drivers. On a device whose Vulkan is
    version 1.1 it is not told the driver's name, because SkiaSharp has no way
    to pass it, so some of those corrections may not be applied there.
  * On a Samsung tablet the memory of the process grew by about 0.1 MB a minute
    while frames were presented, and not otherwise; on another device it did
    not. The objects this package holds do not become more meanwhile. Where the
    memory goes is not known.
  * Android 16 with an Adreno 7xx GPU: a translucent fill can come out with
    holes. On a Samsung device with Android 16 and an Adreno 730 GPU, Skia's
    Graphite renderer drew a translucent area with large rectangular holes.
    Other Android devices (with Adreno 6xx, Mali and Intel GPUs) drew the
    same thing correctly. It is believed to be an interaction between
    SkiaSharp's Graphite GPU backend and the Adreno 7xx GPU or its driver -
    SkiaSharp alone, without this package, draws it wrong too - and a GPU
    driver update or a SkiaSharp update with improved Graphite support may
    resolve it. On such a device these operations MAY meet it when they come
    in this order, on one GPU surface in one frame, with Skia's internal
    multisampling on (the default):
      1. A path is stroked: a line, a curve, an outline.
      2. A path that overlaps that stroke is FILLED with a translucent color
         (alpha below 255).
      3. Something else is stroked afterwards: a frame, an axis.
    Examples: the filled area under or between the curves of a chart, a
    translucent highlight or selection over outlined shapes, a translucent
    region over the lines of a map. These are drawn correctly there: an
    opaque fill; a fill drawn BEFORE the stroke it overlaps; a fill with no
    stroke before it, or with none after it; everything Skia draws with the
    CPU. Antialiasing on or off makes no difference. If it shows, create the
    context with one sample - GfxGpuContext.CreateWebGpu (backend, new
    GfxGpuContextOptions { InternalMultisampleCount = 1 }) - or draw that
    part with the CPU. With one sample Skia keeps a picture of each large path
    in the recorder, up to the recorder's budget. Path objects that are made
    anew for each drawing, as in charts, fill it: give CreateRecorder a smaller
    budget, or call GfxGpuRecorder.FreeGpuResources now and then, not in every
    frame.
  * An image that an image provider returned to Skia can be used directly only
    while the image it was uploaded from is alive; afterwards a
    PlatformNotSupportedException says so. Upload it again.
  * WebGpuRenderPath.Cpu: Android has no software adapter, so creating a device
    fails. Use GpuAuto, and draw with the CPU (GfxSurface.Create (imageInfo))
    when WebGpuDevice.TryCreate returns false.

WebGPU (another engine than on the desktop: wgpu, not Dawn)
  * WebGpu.InstanceWaitAny, WebGpu.DeviceGetLostFuture: not supported, there
    are no futures. Use callbacks with CallbackMode.AllowProcessEvents, and
    InstanceProcessEvents, DevicePoll or WebGpu.PollDevice.
  * An instance with InstanceLimits.TimedWaitAnyMaxCount above 0: not
    supported. Leave it 0 and use WebGpu.PollDevice with a timeout.
  * WebGpu.ExternalTextureAddRef, ExternalTextureRelease,
    ExternalTextureSetLabel: not supported. Nothing creates external textures;
    import the planes as ordinary textures.
  * A buffer over your own memory (BufferHostMappedPointer): not supported, and
    WebGpuExtendedFeatures.HostMappedPointer is never offered. Use
    QueueWriteBuffer or a mapped buffer.
  * Native modules use the function table and never link to the library
    (NATIVE MODULES). In the table, the functions that are not supported here
    log an error and return a failure instead of throwing.
  * FeatureName.Subgroups and NativeFeature.Subgroup are always offered
    together, and shaders compile with and without the line "enable
    subgroups;". Write the line: the standard and the desktop want it.
  * FeatureName.TextureFormatsTier1, TextureFormatsTier2 and
    TextureComponentSwizzle are never offered. For the 16-bit normalised
    formats request NativeFeature.TextureFormat16bitNorm or
    WebGpuExtendedFeatures.Unorm16TextureFormats.
  * SPIR-V shaders are refused with the same message as on the desktop, and
    ShaderModuleSPIRVOptionsDescriptor has no effect. The package that
    translates them to WGSL (CodeBrix.GraphicsCore.Shader) has native libraries
    for the desktop platforms only: translate while you build the application
    and ship the WGSL.
  * The ...SetLabel functions do nothing. Give labels in the descriptors.
  * DeviceStartGraphicsDebuggerCapture reports success only while RenderDoc is
    loaded in the application's process. No other debugger is recognised.
  * CodeBrixWebGpuNative.LibraryVersion, BuildInfo and GetProcStatus describe
    the wgpu engine. The Metal and Direct3D functions fail, as they do on a
    Linux desktop. WebGpu.GetProcAddress gives the addresses of the function
    table, and null for a function of the engine that is not in it.
  * An error that nobody handles goes to the application's log callback
    (WebGpu.SetLogCallback), or else to System.Diagnostics.Trace, which .NET
    writes to Android's log.

2D drawing, text and documents
  * GfxImageInfo.PlatformColorType is Rgba8888 (Bgra8888 on the desktop). It
    is the color type of new GfxImageInfo (w, h) and new GfxBitmap (w, h), and
    the order of the bytes in Android's own Argb_8888 bitmaps. Code that reads
    pixels has to look at ColorType, or ask for a fixed one.
  * Dates in PDF metadata: the moment is right, but it can be given in another
    time zone than the one of the device: while the local date and the UTC date
    differ, and always in a zone that is not whole hours, because SkiaSharp
    writes whole hours only. On the night of a change of the clocks in a zone
    that is not whole hours there can be a half hour whose date is left out.
  * Text looks slightly lighter or darker than on the desktop at the edges of
    the letters: SkiaSharp's Android library smooths text with another
    gamma. Positions and sizes are the same.
  * Fonts: GfxTypeface.Default and GfxFontManager use Android's fonts, whose
    families differ from the desktop's ("sans-serif", no "Arial"). For the same
    look everywhere ship the font: GfxTypeface.FromStream.
  * Language.Name throws a PlatformNotSupportedException for a language that
    was neither made from its name nor is one of the system's cultures.
    Make languages with new Language ("...").
  * XPS documents (GfxDocument.CreateXps): null, as on Linux and macOS.
  * Colors can differ by 1 or 2 of 255 between processors and GPUs. Do not
    compare pictures with the desktop's byte for byte.
  * GfxObject reference counts, for those who read them in tests, count
    CodeBrix.GraphicsCore's own references only.
  * Picture images, runtime effects, meshes, Lottie, SVG and codecs: no
    difference.

Files: the application's assets are not files. Open them with the
AssetManager and pass the stream: GfxTypeface.FromStream, GfxImage.
FromEncodedData, Animation.TryCreate take one. Copy a stream that cannot seek
into a MemoryStream first.


TOGETHER WITH SKIASHARP
=======================
SkiaSharp is part of the application, so its types can be used too, in the
same file: no CodeBrix.GraphicsCore type is named like one of SkiaSharp's. The
objects are separate. To pass a picture from one to the other share the pixels
(PeekPixels and InstallPixels) or encode it. Never draw with a SkiaSharp GPU
context on a device of CodeBrix.GraphicsCore.


COMMON PITFALLS TO AVOID
========================
  1. DO NOT reference this package from a shared library: it would force every
     consumer to Android.
  2. DO NOT let Skia draw into the surface's own texture. Copy.
  3. DO NOT keep a WebGPU surface after surfaceDestroyed has returned.
  4. DO NOT run a free loop that presents. Start frames with the
     Choreographer.
  5. DO NOT mix the namespaces CodeBrix.WebGpu.Native and
     CodeBrix.GraphicsCore.WebGpu.Native.
  6. DO NOT make a new GPU device after every return from the background.
     Keep it; only the surface goes.
  7. A recorder made with plain CreateRecorder () drops raster images. Make it
     with an image provider, as the example does.


WORKING EXAMPLES ON GITHUB
==========================
The scenes that are drawn with this library and with the desktop library and
compared:
  https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Android.Tests/Scenes
WebGPU and Skia on one device, every order of use and release:
  https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Android.Tests/GpuSharing


QUICK REFERENCE CARD
====================
  Package          CodeBrix.GraphicsCore.Android.ApacheLicenseForever
                   (Android application only)
  Namespaces       those of CodeBrix.GraphicsCore; none of its own
  Android          13 or later, arm64-v8a and x86_64
  Device           WebGpuDevice.TryCreate -> GfxGpuContext.CreateWebGpu
  Draw into        2D, 1 layer, 1 level, 1 sample, RenderAttachment
  Sample           2D, 1 layer, 1 level, 1 sample, TextureBinding
  Present          Choreographer, Mailbox, copy into the surface's texture
  Background       release the surface in surfaceDestroyed, keep the rest
  Not supported    PlatformNotSupportedException, names the operation

================================================================================
END OF AGENT-README
================================================================================
