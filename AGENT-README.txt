================================================================================
AGENT-README: CodeBrix.GraphicsCore
A Guide for AI Coding Agents - CONSUMING the
CodeBrix.GraphicsCore.ApacheLicenseForever NuGet package (and its platform
packages, such as CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever)
================================================================================

OVERVIEW
========
CodeBrix.GraphicsCore is a GPU graphics stack for .NET 10 or later, in one
managed assembly:

  * 2D DRAWING (CodeBrix.GraphicsCore.Skia) - the full SKCanvas / SKPaint /
    SKPath / SKImage / SKSurface API, rendered on the CPU (raster surfaces)
    or on the GPU by the Graphite renderer on a WebGPU device.
  * TEXT SHAPING (CodeBrix.GraphicsCore.HarfBuzz) - the HarfBuzz API and
    SKShaper / DrawShapedText.
  * VECTOR ANIMATION (CodeBrix.GraphicsCore.Skottie, plus
    CodeBrix.GraphicsCore.Skia.SceneGraph and .Resources) - Lottie
    animations.
  * WEBGPU (CodeBrix.GraphicsCore.WebGpu.Native) - a thin, unmarshalled
    binding of the WebGPU C API plus extensions (polling, submission
    indices, logging, native-handle interop - Vulkan on Linux, Direct3D 12
    on Windows, Metal on macOS - fault listeners, sharing contracts).
  * One GPU device for all of it: Graphite, your WebGPU code and the
    CodeBrix.GraphicsCore.Graphics3D package draw on the same device, the
    same queue and the same textures. Windows come from CodeBrix.Sdl3 (a
    package dependency); WebGPU surfaces are created from the window's native
    handles (X11 or Wayland on Linux, Win32 on Windows, a Metal layer on
    macOS).

The managed code is in this package. The native libraries (libCodeBrixSkia
= the renderer + the WebGPU implementation, libcodebrix_harfbuzz = text
shaping) are in one platform package per platform, which the application adds
itself.

Provenance: the drawing, shaping and animation API is ported from SkiaSharp
(SkiaSharp, HarfBuzzSharp, SkiaSharp.HarfBuzz, SkiaSharp.Skottie,
SkiaSharp.SceneGraph, SkiaSharp.Resources) with the same type and member
names; the GPU path is Skia's Graphite renderer on Dawn (Google's WebGPU
implementation), which also implements the WebGPU API. The WebGPU binding is
the API of CodeBrix.WebGpu.Native, carried over to Dawn. Details are in
THIRD-PARTY-NOTICES.txt.

The 3D layer (GraphicsContext, meshes, glTF models, lighting, effects) is a
separate package with its own guide: CodeBrix.GraphicsCore.Graphics3D.
ApacheLicenseForever, src/CodeBrix.GraphicsCore.Graphics3D/AGENT-README.txt.


INSTALLATION
============
    dotnet add package CodeBrix.GraphicsCore.ApacheLicenseForever

and, for each platform the application runs on, its platform package (the
application adds it itself; nothing pulls it in):

    Linux x64:            dotnet add package CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever
    Linux arm64:          dotnet add package CodeBrix.GraphicsCore.LinuxArm64.ApacheLicenseForever
    Linux riscv64:        dotnet add package CodeBrix.GraphicsCore.LinuxRiscv64.ApacheLicenseForever
    macOS Apple Silicon:  dotnet add package CodeBrix.GraphicsCore.MacOSArm64.ApacheLicenseForever
    macOS Intel:          dotnet add package CodeBrix.GraphicsCore.MacOSX64.ApacheLicenseForever
    Windows x64:          dotnet add package CodeBrix.GraphicsCore.WindowsX64.ApacheLicenseForever
    Windows arm64:        dotnet add package CodeBrix.GraphicsCore.WindowsArm64.ApacheLicenseForever

An application that runs on several platforms adds every one of them. On
Linux one package serves both X11 and Wayland.

  Package id:        CodeBrix.GraphicsCore.ApacheLicenseForever
  Assembly:          CodeBrix.GraphicsCore.dll
  Target framework:  net10.0
  License:           Apache-2.0 AND BSD-3-Clause
  Dependencies:      CodeBrix.Sdl3.ZlibLicenseForever (added by NuGet)

  Platform packages: CodeBrix.GraphicsCore.<Platform>.ApacheLicenseForever,
                     each with runtimes/<rid>/native/:
                       LinuxX64 / LinuxArm64 / LinuxRiscv64 (linux-x64 /
                         linux-arm64 / linux-riscv64): libCodeBrixSkia.so,
                         libcodebrix_harfbuzz.so
                       MacOSArm64 / MacOSX64 (osx-arm64 / osx-x64):
                         libCodeBrixSkia.dylib, libcodebrix_harfbuzz.dylib
                       WindowsX64 / WindowsArm64 (win-x64 / win-arm64):
                         CodeBrixSkia.dll, codebrix_harfbuzz.dll
                     (+ LICENSE-CodeBrixSkia.txt, LICENSE-CodeBrixHarfBuzz.txt)
                     Each depends on the main package.

Requirements at run time:
  Linux    a glibc-based distribution with glibc 2.28 or later (x64, arm64)
           or 2.39 or later (riscv64), libfontconfig (for system fonts), and
           for anything on the GPU a Vulkan loader and driver (libvulkan.so.1
           is opened at run time). Without a GPU driver, Mesa's lavapipe
           (Debian: mesa-vulkan-drivers) is the software adapter. A window
           needs an X11 or Wayland session.
  macOS    macOS 11 or later; the GPU path is Metal (every Mac that runs a
           supported macOS has a Metal GPU; there is no software adapter).
  Windows  Direct3D 12 (every Windows 11 PC); shaders are compiled with
           d3dcompiler_47.dll, which is part of Windows, and the C runtime
           is linked in (no Visual C++ redistributable). WARP, part of
           Windows, is the software adapter.
CPU (raster) drawing needs no GPU at all on any platform.

Code that uses the WebGPU binding (pointers everywhere) needs

    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>

Drawing, shaping and animation code does not.


KEY NAMESPACES / USINGS
=======================
    using CodeBrix.GraphicsCore;                   // GraphicsCoreNativeLibraries
    using CodeBrix.GraphicsCore.Skia;              // SK* drawing types, Graphite
    using CodeBrix.GraphicsCore.Skia.SceneGraph;   // InvalidationController
    using CodeBrix.GraphicsCore.Skia.Resources;    // resource providers
    using CodeBrix.GraphicsCore.HarfBuzz;          // Buffer, Face, Font, Blob,
                                                   // SKShaper, DrawShapedText
    using CodeBrix.GraphicsCore.Skottie;           // Animation, AnimationBuilder
    using CodeBrix.GraphicsCore.WebGpu.Native;     // WebGpu, handles, structs
    using CodeBrix.GraphicsCore.WebGpu.Native.Interop;  // FastMemory
    using CodeBrix.GraphicsCore.LinuxX64;          // LinuxX64Runtime (names; one
                                                   // <Platform>Runtime per package)

NAME CLASHES
  * CodeBrix.GraphicsCore.HarfBuzz has types named Buffer, Font, Face and
    Blob; CodeBrix.GraphicsCore.WebGpu.Native has Buffer, Texture, Surface,
    Instance, ... Buffer collides with System.Buffer, and the two namespaces
    collide with each other. Alias what you use:
        using GpuBuffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;
        using HBBuffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;
  * Inside a namespace that starts with CodeBrix.GraphicsCore (your own code
    named so, or code next to Graphics3D), the simple name WebGpu binds to
    the NAMESPACE CodeBrix.GraphicsCore.WebGpu, not to the class: write
    WebGpu.Native.WebGpu.DeviceCreateBuffer(...) or alias the class.

SWITCHING FROM SKIASHARP (3 ordered find-and-replace steps, whole words)
  1. SkiaSharp.Skottie            -> CodeBrix.GraphicsCore.Skottie
  2. SkiaSharp.HarfBuzz           -> CodeBrix.GraphicsCore.HarfBuzz
     HarfBuzzSharp                -> CodeBrix.GraphicsCore.HarfBuzz
  3. SkiaSharp                    -> CodeBrix.GraphicsCore.Skia
     (covers SkiaSharp.SceneGraph -> CodeBrix.GraphicsCore.Skia.SceneGraph and
     SkiaSharp.Resources -> CodeBrix.GraphicsCore.Skia.Resources)
  Whole words: the type SkiaSharpVersion keeps its name. Step 2 can leave
  two identical "using CodeBrix.GraphicsCore.HarfBuzz;" lines in one file
  (warning CS0105) - delete one.
  Packages: remove SkiaSharp, SkiaSharp.NativeAssets.*, HarfBuzzSharp,
  HarfBuzzSharp.NativeAssets.*, SkiaSharp.HarfBuzz, SkiaSharp.Skottie,
  SkiaSharp.SceneGraph, SkiaSharp.Resources; add
  CodeBrix.GraphicsCore.ApacheLicenseForever + the platform package.
  Not available: SkiaSharp.Views.*, SkiaSharp.Vulkan.*, SkiaSharp.Direct3D.*
  and every Ganesh GPU API (see CORE API
  REFERENCE, "What is not in the drawing API"). Everything else - type
  names, member names, overloads, enum values, defaults - is the same.

SWITCHING FROM CODEBRIX.WEBGPU
  CodeBrix.WebGpu.Native          -> CodeBrix.GraphicsCore.WebGpu.Native
  CodeBrix.WebGpu.Graphics        -> CodeBrix.GraphicsCore.Graphics3D
                                     (separate package, own guide)
  Packages: CodeBrix.WebGpu.Native.MitLicenseForever ->
  CodeBrix.GraphicsCore.ApacheLicenseForever + the platform package.
  CodeBrix.WebGpu.Skia (Ganesh sharing) has no counterpart: use Graphite on
  the same device (COMPLETE EXAMPLES 3, 5 and 6). The dropped WebGPU API is
  listed under CORE API REFERENCE, "WebGPU: what is not here".


CORE API REFERENCE
==================

NATIVE LIBRARIES: static class GraphicsCoreNativeLibraries
-----------------------------------------------------------
    const string SkiaLibraryName      = "CodeBrixSkia"
        the renderer + WebGPU native library (libCodeBrixSkia.so on Linux,
        libCodeBrixSkia.dylib on macOS, CodeBrixSkia.dll on Windows)
    const string HarfBuzzLibraryName  = "codebrix_harfbuzz"
        the text-shaping native library (libcodebrix_harfbuzz.so on Linux,
        libcodebrix_harfbuzz.dylib on macOS, codebrix_harfbuzz.dll on Windows)
    static string CurrentRuntimeIdentifier { get; }   e.g. "linux-x64"
    static string GetPlatformPackageId(string runtimeIdentifier)
        package ID of the platform package for that runtime identifier, or
        null when none exists; throws ArgumentNullException on null
    static bool IsAvailable { get; }
        true when both native libraries load in this process
    static void EnsureAvailable()
        loads both native libraries or throws
        GraphicsCoreNativeLibraryException

sealed class GraphicsCoreNativeLibraryException : Exception
    string LibraryName { get; }        the library that failed to load
    string RuntimeIdentifier { get; }  the process's runtime identifier
    Message names the platform package to add when one exists.

The first call into the drawing, shaping or WebGPU API loads the natives on
its own; when they are missing it throws GraphicsCoreNativeLibraryException
(drawing / shaping; possibly wrapped in a TypeInitializationException) or
WgpuException (WebGPU) with the same advice. Call EnsureAvailable() at
start-up for one clear message.

Where the natives are found: the runtimes/<rid>/native/ folders under the
application's folder (where a ProjectReference or a build for "any runtime"
puts them), then the application's own folder (where a build or publish for
the machine's RID puts them), then the operating system's normal search.

static class CodeBrix.GraphicsCore.LinuxX64.LinuxX64Runtime (platform package;
every platform package has the same class for its platform: LinuxArm64Runtime,
LinuxRiscv64Runtime, MacOSArm64Runtime, MacOSX64Runtime, WindowsX64Runtime,
WindowsArm64Runtime, each with its RID and file names)
    const string RuntimeIdentifier = "linux-x64"
    const string SkiaLibraryFileName = "libCodeBrixSkia.so"
    const string SkiaLibraryLicenseFileName = "LICENSE-CodeBrixSkia.txt"
    const string HarfBuzzLibraryFileName = "libcodebrix_harfbuzz.so"
    const string HarfBuzzLibraryLicenseFileName = "LICENSE-CodeBrixHarfBuzz.txt"

2D DRAWING: namespace CodeBrix.GraphicsCore.Skia
-------------------------------------------------
The API is SkiaSharp's, member for member; the XML documentation of every
type and member ships with the assembly. Entry points:

    SKSurface.Create(SKImageInfo)                      CPU (raster) surface
    SKSurface.Create(SKGraphiteRecorder, SKImageInfo)  GPU surface (Graphite)
    SKSurface.Create(SKGraphiteRecorder, SKGraphiteBackendTexture, SKColorType)
                                         GPU surface over YOUR WebGPU texture
    SKBitmap / SKPixmap / SKImage        pixels; SKImage.FromEncodedData,
                                         SKBitmap.Decode, SKCodec (decoding),
                                         SKImage.Encode / SKPixmap.Encode
    SKCanvas                             Draw*, Clip*, Save/Restore, transforms
    SKPaint, SKShader, SKPathEffect, SKImageFilter, SKColorFilter, SKBlender,
    SKRuntimeEffect (runtime shaders), SKPath, SKPathMeasure, SKRegion,
    SKPicture / SKPictureRecorder, SKTextBlob, SKVertices, SKMesh, SKDrawable
    SKTypeface (FromFile / FromStream / FromData / FromFamilyName),
    SKFontManager (the system's fonts: fontconfig on Linux, DirectWrite on
    Windows, CoreText on macOS), SKFont
    SKDocument.CreatePdf, SKSvgCanvas.Create(SKRect bounds, Stream)
    SKColorSpace, SKColorType, SKAlphaType, SKSamplingOptions
    SkiaSharpVersion.Native / NativeMinimum   (the renderer milestone of
                                               the loaded / required natives)

Images: decoding PNG, JPEG, WebP, GIF (animated too), BMP, ICO, WBMP;
encoding PNG, JPEG, WebP. Fonts: TrueType / OpenType / variable / colour
(COLR) fonts.

GPU DRAWING WITH GRAPHITE (namespace CodeBrix.GraphicsCore.Skia)
-----------------------------------------------------------------
Graphite records drawing on the CPU and submits it to a WebGPU queue. You
give it the WebGPU instance, device and queue (a WebGpuDevice's, any other
device created through CodeBrix.GraphicsCore.WebGpu.Native, or a Graphics3D
GraphicsContext's).

    class SKGraphiteDawnBackendContext : IDisposable
        SKGraphiteDawnBackendContext()
        IntPtr WgpuInstance { get; set; }   Instance.Handle
        IntPtr WgpuDevice   { get; set; }   Device.Handle
        IntPtr WgpuQueue    { get; set; }   Queue.Handle
        (may be disposed once the context is created)

    class SKGraphiteContext : SKObject
        static SKGraphiteContext CreateDawn(SKGraphiteDawnBackendContext)
        static SKGraphiteContext CreateDawn(SKGraphiteDawnBackendContext,
                                            SKGraphiteContextOptions)
            null on failure
        static bool IsBackendAvailable(SKGraphiteBackend)  true for Dawn only
        SKGraphiteRecorder CreateRecorder(long recorderBudgetBytes = -1)
        SKGraphiteInsertStatus InsertRecording(SKGraphiteRecording)
        bool Submit()                                    no wait
        bool Submit(SKGraphiteSubmitInfo { Sync = true })   waits for the GPU
        void CheckAsyncWorkCompletion()   runs finished read-back callbacks
        void RequestReadPixels(SKSurface, SKImageInfo dstInfo, SKRectI src,
                               Action<SKImageReadPixelsResult> callback)
            (+ an overload with rescale gamma / mode); the result is valid
            only inside the callback: GetPlaneData(0), GetPlaneRowBytes(0)
        SKGraphiteBackend Backend; int MaxTextureSize;
        bool IsDeviceLost      always false on Dawn: Skia does not track the
                               loss there; use the WebGPU device-lost callback
        long CurrentBudgetedBytes; long MaxBudgetedBytes { get; set; }
        void FreeGpuResources(); void PerformDeferredCleanup(TimeSpan)
        void DeleteBackendTexture(SKGraphiteBackendTexture)

    class SKGraphiteRecorder : SKObject
        SKGraphiteRecording Snap()        everything drawn since the last Snap
        SKGraphiteBackendTexture CreateBackendTexture(int, int,
                                                      SKGraphiteTextureInfo)
        int MaxTextureSize; SKGraphiteBackend Backend

    class SKGraphiteBackendTexture : SKObject
        static SKGraphiteBackendTexture CreateDawn(IntPtr wgpuTexture)
            wraps a WebGPU texture (Texture.Handle); takes no ownership
        bool IsValid; SKSizeI Dimensions; SKGraphiteBackend Backend

    SKSurface.Create(SKGraphiteRecorder, SKImageInfo[, bool mipmapped]
                     [, SKSurfaceProperties])
    SKSurface.Create(SKGraphiteRecorder, SKGraphiteBackendTexture,
                     SKColorType[, SKColorSpace[, SKSurfaceProperties
                     [, SKGraphiteReleaseDelegate]]])
    SKImage.ToTextureImage(SKGraphiteRecorder[, bool mipmapped])
        uploads a raster image for repeated GPU drawing
    SKGraphiteContext.CreateRecorder(long budget,
        SKGraphiteFindOrCreateImageDelegate findOrCreate[, Action dispose])
        a recorder WITH an image provider (needed to draw raster images;
        SKGraphiteImageCache.FindOrCreate uploads each image once)
    SKImage.FromTexture(SKGraphiteRecorder, SKGraphiteBackendTexture,
                        SKColorType, SKAlphaType[, SKColorSpace[, release]])

The cycle, every frame: draw on surface.Canvas -> recorder.Snap() ->
graphite.InsertRecording(recording) -> graphite.Submit(). Work on one queue
runs in submission order: a Graphics3D frame or your own command buffer
submitted before the Graphite submission lies underneath the Graphite drawing,
anything submitted after lies on top.

Texture requirements for SKGraphiteBackendTexture.CreateDawn: a 2D texture
with RenderAttachment usage, 1 sample, in a NON-sRGB 8-bit format
(RGBA8Unorm with SKColorType.Rgba8888, BGRA8Unorm with SKColorType.Bgra8888).
An sRGB format (BGRA8UnormSrgb, often the first format a window surface
offers) is refused: SKSurface.Create returns null and the native side prints
"validate_backend_texture failed".

The Vulkan and Metal Graphite types (SKGraphiteVkBackendContext,
SKGraphiteMtlBackendContext, CreateVulkan, CreateMetal) exist for API parity
but always fail with these natives: CreateVulkan / CreateMetal return null.
Use CreateDawn.

TEXT SHAPING: namespace CodeBrix.GraphicsCore.HarfBuzz
-------------------------------------------------------
    class SKShaper : IDisposable
        SKShaper(SKTypeface typeface)
        SKShaper.Result Shape(string text, SKFont font)
        SKShaper.Result Shape(string text, float x, float y, SKFont font)
        SKShaper.Result Shape(Buffer buffer, SKFont font)   (+ SKPaint forms)
        Result: uint[] Codepoints (glyph ids), uint[] Clusters,
                SKPoint[] Points, float Width
    static class CanvasExtensions
        canvas.DrawShapedText(SKShaper shaper, string text, float x, float y,
                              SKTextAlign align, SKFont font, SKPaint paint)
        canvas.DrawShapedText(string text, float x, float y, SKTextAlign,
                              SKFont, SKPaint)   (a shaper per call)
        (the overloads without SKTextAlign are obsolete - warning CS0618)
    The HarfBuzz object model: Blob, Face, Font, Buffer (AddUtf8 / AddUtf16 /
    AddUtf32, GuessSegmentProperties, Direction, Script, Language,
    GlyphInfos, GlyphPositions), Feature, Tag, Script, Language,
    UnicodeFunctions, FontFunctions; Font.Shape(Buffer, params Feature[]).
    Extensions: SKStreamAsset.ToHarfBuzzBlob() (BlobExtensions; e.g. on
    typeface.OpenStream()), Font.GetScale / SetScale (FontExtensions),
    ColorExtensions.

VECTOR ANIMATION: namespace CodeBrix.GraphicsCore.Skottie
----------------------------------------------------------
    class Animation : SKObject
        static bool TryCreate(string path, out Animation animation)
        static bool TryCreate(Stream | SKStream | SKData, out Animation)
        static bool TryParse(string json, out Animation animation)
        static Animation Create(...) / Parse(string json)   null on failure
        static AnimationBuilder CreateBuilder(AnimationBuilderFlags = None)
        void Seek(double percent); void SeekFrame(double frame);
        void SeekFrameTime(double seconds | TimeSpan time)
            (each takes an optional InvalidationController)
        void Render(SKCanvas canvas, SKRect destination[, AnimationRenderFlags])
        TimeSpan Duration; double Fps; double InPoint; double OutPoint;
        string Version; SKSize Size
    class AnimationBuilder: SetResourceProvider(ResourceProvider),
        SetFontManager(SKFontManager), Build(path | Stream | SKStream |
        SKData), Stats
    CodeBrix.GraphicsCore.Skia.Resources: ResourceProvider,
        FileResourceProvider, DataUriResourceProvider,
        CachingResourceProvider (images and fonts an animation references)
    CodeBrix.GraphicsCore.Skia.SceneGraph: InvalidationController
        (collects the area a Seek changed)

WHAT IS NOT IN THE DRAWING API (and what to use instead)
---------------------------------------------------------
  * Ganesh, the other GPU backend, is not built. Gone: GRContext,
    GRRecordingContext, GRBackendRenderTarget, GRBackendTexture,
    GRBackendState, GRBackend, GRSurfaceOrigin, GRContextOptions, every
    GRGl* / GRVk* / GRMtl* / GRD3D* type, SKImageTextureReleaseDelegate;
    every member that takes or returns them: SKSurface.Create(GRContext /
    GRRecordingContext, ...), SKSurface.Context, SKCanvas.Context,
    SKImage.FromTexture / FromAdoptedTexture (GR forms), SKImage.IsValid
    (GRContext), SKImage.Subset(GRRecordingContext, ...),
    SKImage.ToTextureImage(GRContext, ...), SKImage.ApplyImageFilter
    (GRContext forms), SKMeshVertexBuffer / SKMeshIndexBuffer Create / Copy /
    Update taking a GRContext, SkiaExtensions.ToGlSizedFormat.
    Instead: Graphite - SKGraphiteContext.CreateDawn, SKGraphiteRecorder,
    SKSurface.Create(recorder, ...), SKImage.ToTextureImage(recorder),
    SKImage.FromTexture(recorder, ...); mesh buffers without a context
    (CPU-side).
  * SKCanvas.Flush() and SKSurface.Flush() exist and do nothing (they only
    ever flushed a Ganesh context). Graphite work reaches the GPU through
    InsertRecording + Submit.
  * Members SkiaSharp marks [Obsolete(..., error: true)] are not included -
    SkiaSharp's own reference assembly omits them too, so code that compiles
    against SkiaSharp is unaffected. Members marked obsolete as a WARNING are
    included and still warn (CS0618): switch to the overload the message
    names (usually the SKSamplingOptions or SKTextAlign one).
  * RAW / DNG camera images are not decoded (SKCodec returns null) - the
    same as current SkiaSharp, which dropped RAW decoding;
    SKEncodedImageFormat.Dng stays for compatibility only.
  * SKDocument.CreateXps works on Windows only; it returns null elsewhere.
    PDF works everywhere.

WEBGPU: namespace CodeBrix.GraphicsCore.WebGpu.Native
------------------------------------------------------
LOADING AND DIAGNOSTICS: static class CodeBrixWebGpuNative

    static void EnsureLoaded();
        Loads libCodeBrixSkia, refuses it unless its contract version equals
        Constants.ApiVersion, then checks every generated struct's size and
        alignment against the native. Call it once at start-up; cheap
        afterwards. Throws WgpuException (missing native - the message lists
        every path tried -, wrong contract version, or a layout mismatch
        listing the structs).
    static uint ExpectedApiVersion { get; }       // Constants.ApiVersion
    static uint ApiVersion { get; }               // what the native reports
    static string LoadedPath { get; }             // null before loading
    static string RuntimeIdentifier { get; }      // e.g. "linux-x64"
    static uint PackedLibraryVersion { get; }     // wgpuGetVersion(): 1 byte per part
    static Version LibraryVersion { get; }        // major part = renderer milestone
    static Version UnpackVersion(uint packed);
    static WgpuBuildInfo BuildInfo { get; }
    static IReadOnlyList<StructLayoutInfo> ManagedStructLayouts();
    static StructLayoutInfo? NativeStructLayout(string cName); // null if unknown
    static IReadOnlyList<StructLayoutCheck> CheckStructLayouts();
    static void VerifyStructLayouts();            // throws on any mismatch
    static CodebrixProcTable* GetProcTable();     // function table for native modules
    static CodebrixProcStatus GetProcStatus(string symbol);
        // what the LOADED native knows about a function: Implemented,
        // Unsupported (always fails), NotAvailableOnBackend; Unknown for a
        // symbol not in the table
    static int ProcOrdinal(string symbol);        // index in CodebrixProcTable.Symbols, or -1
    static string ExportName(string symbol);      // native export for a table symbol
                                                  // (differs only for the two
                                                  // MultiDraw*Indirect functions)

    sealed record WgpuBuildInfo(uint ApiVersion, string WgpuNativeVersion,
        string WgpuCoreVersion, string Backends, string TargetTriple,
        string Profile, string Patches);
        // WgpuNativeVersion: the WebGPU implementation and its commit;
        // WgpuCoreVersion: the renderer, its milestone and commit;
        // Backends: "vulkan" on Linux; Patches: the native fix set
    readonly record struct StructLayoutInfo(string CName, int Size, int Alignment)
        static StructLayoutInfo Of<T>(string cName) where T : unmanaged;
    sealed record StructLayoutCheck(StructLayoutInfo Managed, StructLayoutInfo? Native)
        bool Matches { get; }

    sealed class WgpuException : Exception
        // load / contract / layout failures, and "no adapter fits the render
        // path" from WebGpuDevice.Create and WebGpuAdapters.RequestAdapter

WebGPU errors are NOT exceptions - they come back exactly as in C: status
values, null handles, error scopes and the device's uncaptured-error
callback. The imports install the library resolver themselves, so a call
before EnsureLoaded still finds the native - but only EnsureLoaded checks the
contract version and the layouts. Always call it.

DEVICES: class WebGpuDevice, and GPU or CPU (enum WebGpuRenderPath)

One call gives a ready instance, adapter, device and queue - the usual start
of a program that draws with Graphite or uses the WebGPU API directly:

    using WebGpuDevice gpu = WebGpuDevice.Create();      // GpuAuto
    // gpu.Instance, gpu.Adapter, gpu.Device, gpu.Queue, gpu.Backend

    enum WebGpuRenderPath          // where the work runs; ONE setting
        GpuAuto = 0      a hardware GPU; when there is none, the software
                         adapter, with ONE notice per process written to
                         System.Diagnostics.Trace (information level). Fails
                         only when there is neither. The default.
        GpuNoFallback    a hardware GPU, or a WgpuException naming what is
                         missing. A software (CPU-type) adapter is refused
                         even when it is the only adapter.
        Cpu              the software adapter, even beside a GPU; a
                         WgpuException when there is none (always on macOS)
    enum WebGpuActiveRenderPath { Gpu, Cpu }   what actually runs

    The software adapter is the platform's WebGPU fallback adapter: WARP on
    Windows (part of Windows, through the Direct3D 12 backend) and Mesa's
    lavapipe on Linux (through Vulkan; Debian package mesa-vulkan-drivers).
    macOS has none. It is MUCH slower than a GPU; it is there so a program
    still runs (a server or container without a GPU, a virtual machine) or
    renders the same way on every machine (Cpu).

    sealed class WebGpuDevice : IWebGpuDeviceSource, IDisposable
        static Create()                          GpuAuto
        static Create(WebGpuRenderPath)
        static Create(WebGpuDeviceOptions)       throws WgpuException with a
                                                 clear message (what is
                                                 missing, what to install or
                                                 choose instead)
        static bool TryCreate(WebGpuDeviceOptions, out WebGpuDevice,
                              out string reason)
        Instance, Adapter, Device, Queue, Backend   owned; reading takes no
                                                 reference
        WebGpuRenderPath RenderPath              what was asked for
        WebGpuActiveRenderPath ActiveRenderPath  what runs (decided once)
        WebGpuAdapterDescription AdapterInfo     Name, Vendor, Architecture,
                                                 Description, Backend,
                                                 AdapterType, VendorId,
                                                 DeviceId, IsSoftware
        bool HasUncapturedErrorHandler, IsLost, LostReason, IsDisposed
        Dispose()      releases queue, device, adapter, instance (safe twice)

    sealed class WebGpuDeviceOptions
        RenderPath (default GpuAuto)
        Backends (InstanceBackend; default Primary - the platform's own)
        PowerPreference (default HighPerformance), Label
        RequiredFeatures (IList<FeatureName>), RequiredLimits (Limits?)
        UncapturedError (Action<ErrorType, string>; null = no callback, the
            engine only logs) - runs on the failing call's thread under the
            device's error lock: copy and return, never call WebGPU from it
        DeviceLost (Action<DeviceLostReason, string>) - any thread

    A WebGpuDevice is an IWebGpuDeviceSource: Graphics3D's
    GraphicsContext.Wrap(gpu) shares it.

    Your own instance: static class WebGpuAdapters makes the same choice on it.
        static Adapter RequestAdapter(Instance, WebGpuRenderPath,
            RequestAdapterOptions, out WebGpuActiveRenderPath)  throws WgpuException
        static bool TryRequestAdapter(Instance, WebGpuRenderPath,
            RequestAdapterOptions, out Adapter, out WebGpuActiveRenderPath,
            out string reason)
        static WebGpuActiveRenderPath GetActiveRenderPath(Adapter)
        (BackendType, PowerPreference, FeatureLevel and CompatibleSurface
        come from the options; ForceFallbackAdapter is ignored - the render
        path decides. The adapter's TYPE decides what counts as software:
        AdapterInfo.AdapterType == AdapterType.CPU. A plain
        ForceFallbackAdapter request does not find lavapipe on Linux - the
        engine counts only SwiftShader as Vulkan's fallback - so ask through
        these methods, never through ForceFallbackAdapter yourself.)

THE BINDING: static unsafe partial class WebGpu

One method per C function: the C name without its `wgpu` prefix.

    wgpuCreateInstance                 -> WebGpu.CreateInstance
    wgpuDeviceCreateBuffer             -> WebGpu.DeviceCreateBuffer
    wgpuAdapterRelease                 -> WebGpu.AdapterRelease
    wgpuDevicePoll         (extension) -> WebGpu.DevicePoll
    wgpuCodebrixDeviceGetVulkanInfo    -> WebGpu.CodebrixDeviceGetVulkanInfo

Parameters are the C parameters, in order, with C# names in camelCase. The C
documentation applies unchanged; the XML documentation of every member is
rendered from the specification's own text.

TYPE MAPPING (C -> C#)

    WGPUAdapter, WGPUDevice, ... (objects)  readonly struct Adapter, Device, ...
                                            { IntPtr Handle; IsNull; Null;
                                              Equals; ==; ToString }
    WGPUFoo (struct)                        struct Foo, same members, same order
    WGPUFoo (enum)                          enum Foo : uint, same values
    WGPUFoo (bitflag, WGPUFlags = uint64)   [Flags] enum Foo : ulong
    WGPUBool                                uint   (1 = true, 0 = false)
    size_t                                  nuint
    uint64_t / uint32_t / int32_t / float   ulong / uint / int / float
    T const * / T *                         T*
    void *                                  void*
    WGPUStringView                          StringView { byte* Data; nuint Length; }
    array member/argument                   nuint FooCount + T* Foo (count first)
    WGPUChainedStruct                       ChainedStruct { ChainedStruct* Next; SType SType; }
    extensible struct                       first field ChainedStruct* NextInChain
    extension struct                        first field ChainedStruct Chain, and
                                            const SType StructType (the tag to put
                                            in Chain.SType)
    WGPUFooCallbackInfo                     struct FooCallbackInfo { NextInChain;
                                            [Mode;] Callback; Userdata1; Userdata2 }
    WGPUFooCallback                         delegate* unmanaged[Cdecl]<..., void*, void*, void>
    WGPU_FOO constants                      Constants.Foo (Strlen and WholeMapSize are
                                            static readonly nuint; the rest const)

Enum members are the C entry names in PascalCase; a C entry name that starts
with a digit gets the enum's last word in front: TextureDimension.Dimension2D,
TextureViewDimension.Dimension2DArray. The extension tags of WGPUSType
(InstanceExtras, ...) are members of `SType`; NativeFeature, NativeLimits etc.
are separate types exactly as in the extension header.

CHAINING AN EXTENSION STRUCT

    InstanceExtras extras = new InstanceExtras { Backends = InstanceBackend.Vulkan };
    extras.Chain.SType = InstanceExtras.StructType;
    InstanceDescriptor descriptor = new InstanceDescriptor { NextInChain = &extras.Chain };
    Instance instance = WebGpu.CreateInstance(&descriptor);

All structs in the chain must stay put during the call: locals (as above) or
pinned / unmanaged memory.

STRINGS: WgpuString and WgpuUtf8String

    static class WgpuString
        static StringView Null { get; }      // {null, Strlen}: "no value"
        static StringView Empty { get; }     // {null, 0}
        static bool IsNull(StringView view);
        static string ToManaged(StringView view);  // null view -> null
        static StringView FromPinned(byte* utf8, int length);
    sealed class WgpuUtf8String : IDisposable
        WgpuUtf8String(string value);        // unmanaged UTF-8 + NUL; null -> Null view
        StringView View { get; }
        int ByteLength { get; }

Text IN: a `fixed` UTF-8 literal is the cheapest:

    fixed (byte* entry = "main"u8)
        state.EntryPoint = WgpuString.FromPinned(entry, 4);

Text OUT (callback messages, AdapterInfo, ...): copy it with ToManaged inside
the callback / before the owning struct is freed.

THE ASYNC PATTERN (callback-info structs)

Every asynchronous function takes a FooCallbackInfo by value and returns a
Future. Fill the info with an [UnmanagedCallersOnly] Cdecl method and your user
data pointers, choose a CallbackMode, then pump:

    CallbackMode.AllowProcessEvents   callback runs inside
                                      WebGpu.InstanceProcessEvents(instance) or
                                      WebGpu.DevicePoll(device, wait, null)
    CallbackMode.AllowSpontaneous     may run on any thread at any time
    CallbackMode.WaitAnyOnly          runs inside WebGpu.InstanceWaitAny
                                      (timed waits are enabled on every
                                      instance this library creates)

Adapter and device requests complete through WebGpu.InstanceProcessEvents.
To pass a managed object as user data, use GCHandle.ToIntPtr / FromIntPtr.
An exception must never escape an UnmanagedCallersOnly method.

ERRORS

Set DeviceDescriptor.UncapturedErrorCallbackInfo (Callback, Userdata1/2)
before requesting the device; validation, out-of-memory and internal errors no
error scope catches arrive there with an ErrorType and a message. Error scopes
(DevicePushErrorScope / DevicePopErrorScope) work as in C. A WebGPU error
never ends the process. DevicePoll waiting on a submission index the device
never returned returns 0 and reports a Validation error to the device; use
WebGpu.PollDevice for a structured result.

THE CODEBRIX EXTRAS

    BackendType WebGpu.CodebrixDeviceGetBackend(Device device);
        // Vulkan on Linux, D3D12 on Windows, Metal on macOS; Undefined for
        // a null device

  Vulkan:
    Status CodebrixDeviceGetVulkanInfo(Device, CodebrixVulkanDeviceInfo*);
        // Instance (VkInstance), PhysicalDevice, Device (VkDevice), Queue,
        // QueueFamilyIndex, QueueIndex, InstanceApiVersion,
        // GetInstanceProcAddr. EnabledInstanceExtensions /
        // EnabledDeviceExtensions are NOT reported (count 0, null).
        // Owned by the device; valid while it lives.
    Status CodebrixTextureGetVulkanInfo(Texture, CodebrixVulkanTextureInfo*);
        // VkImage, VkFormat, sample count
  Direct3D 12 (the Windows natives; elsewhere Status.Error, proc status
  NotAvailableOnBackend):
    Status CodebrixDeviceGetD3d12Info(Device, CodebrixD3d12DeviceInfo*);
        // Adapter (IDXGIAdapter*), Device (ID3D12Device*), Queue
        // (ID3D12CommandQueue* - the queue the engine submits to). COM
        // pointers owned by the device (no reference added; AddRef to keep
        // one); valid while it lives.
    Status CodebrixTextureGetD3d12Info(Texture, CodebrixD3d12TextureInfo*);
        // ID3D12Resource* (owned by the texture), DXGI_FORMAT, sample count
  Metal (the macOS natives; elsewhere null, proc status
  NotAvailableOnBackend):
    void* DeviceGetNativeMetalDevice(Device);        // id<MTLDevice>
    void* QueueGetNativeMetalCommandQueue(Queue);    // id<MTLCommandQueue> -
        // the queue the engine submits to
    void* TextureGetNativeMetalTexture(Texture);     // id<MTLTexture>; null
        // once the texture is destroyed, and for a multi-planar texture
        // Objective-C objects owned by the device / texture, borrowed (not
        // retained; retain to keep one); valid while their owner lives.
  Always unsupported here (return a null handle / Status.Error; proc status
  Unsupported or NotAvailableOnBackend): CodebrixDeviceCreateTextureFrom
  VulkanImage / D3d12Resource / MetalTexture (a bare native image cannot be
  wrapped), CodebrixSetMetalPreciseMath,
  DeviceStartGraphicsDebuggerCapture (false) / Stop... (no effect).

  Synchronisation with another renderer on the same device:
    Status CodebrixCommandEncoderTransitionTexture(CommandEncoder, Texture,
        CodebrixTextureState state);
        // checks that the texture's usage allows the state (CopySrc needs
        // CopySrc, CopyDst needs CopyDst, ShaderResource needs
        // TextureBinding, StorageReadWrite needs StorageBinding, ColorTarget /
        // DepthStencilRead / DepthStencilWrite / Present need
        // RenderAttachment) and returns Status.Error otherwise; records
        // nothing - the engine tracks texture states itself.

  Capabilities beyond AdapterGetFeatures / AdapterGetLimits:
    CodebrixDownlevelCapabilities WebGpu.GetDownlevelCapabilities(Adapter);
        // Flags, ShaderModel, WebgpuCompliant (1 = full WebGPU baseline)
    CodebrixTextureFormatFeatures WebGpu.GetTextureFormatFeatures(Adapter, TextureFormat);
        // AllowedUsages + Flags (Filterable, MultisampleX2..X16,
        // MultisampleResolve, Storage*, Blendable); both throw WgpuException
        // for a null adapter / unknown format. The answer is the ADAPTER's:
        // the device must be created with the features a format needs (for
        // the 16-bit normalised formats FeatureName.TextureFormatsTier1,
        // DawnFeatures.Unorm16TextureFormats, DawnFeatures.Unorm16Filterable).
        // Use this method, not the raw CodebrixAdapterGetTextureFormatFeatures
        // (nor its entry in the function table): the raw answer promises
        // multisampling of R32Uint / R32Sint and resolving, blending and
        // filtering of 16-bit normalised formats that the engine refuses.

  Bounded poll that never fails hard:
    CodebrixPollResult WebGpu.PollDevice(Device, bool wait, TimeSpan timeout,
        ulong? submissionIndex = null);
        // QueueEmpty, WaitSucceeded, Poll (no-wait poll, work in flight),
        // Timeout, DeviceLost, InvalidSubmissionIndex, Error. Callbacks of
        // finished work run during the call. timeout <= 0 waits without limit.
    (raw: Status CodebrixDevicePoll(Device, uint wait, ulong timeoutNs,
        ulong* submissionIndex, CodebrixPollResult* result))

  Fault listeners (hear about errors on a device someone else owns):
    sealed class WebGpuFaultListener : IDisposable
        static WebGpuFaultListener Attach(Device device);
        event Action<ErrorType, string> UncapturedError;
        event Action<DeviceLostReason, string> DeviceLost;
        ulong Id { get; }
        // Runs AFTER the device's own callbacks. Raised on the thread that
        // found the fault: keep handlers short, never call WebGpu functions
        // on that device or dispose a listener inside them. Works on every
        // device created through this library (AdapterRequestDevice /
        // AdapterCreateDevice).

  Logging:
    WebGpu.SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void>, void* userdata)
    WebGpu.SetLogLevel(LogLevel)
        // the engine's own diagnostic lines (driver warnings, shader
        // compiler warnings, limit adjustments) arrive here; without a
        // callback they are dropped - nothing is printed to stdout/stderr.

  Contract/diagnostics: CodebrixGetApiVersion, CodebrixGetBuildInfo,
  CodebrixGetStructLayout, CodebrixGetProcStatus (all wrapped by
  CodeBrixWebGpuNative).

  Copying out of mapped memory: CodeBrix.GraphicsCore.WebGpu.Native.Interop.
  FastMemory.Copy(void* source, void* destination, nuint byteCount) and
  CopyRows(source, sourceStride, destination, destinationStride, rowBytes,
  rowCount) - the C runtime memcpy, much faster than span copies on GPUs
  whose mapped memory is uncached.

SHARING CONTRACTS (hand-written)

Two small interfaces let libraries that build on this binding share one GPU
device and one texture WITHOUT referencing each other. The owner implements
them; a consumer accepts them. Graphics3D's GraphicsContext is an
IWebGpuDeviceSource and accepts both (GraphicsContext.Wrap(source),
GraphicsContext.BeginFrame(target, depth), GraphicsContext.WrapTexture(target)).

    interface IWebGpuDeviceSource
        Instance Instance { get; }     // may be null
        Adapter Adapter { get; }       // may be null
        Device Device { get; }         // null = no usable device
        Queue Queue { get; }           // the queue the owner submits to
        BackendType Backend { get; }   // Undefined without a device
        bool HasUncapturedErrorHandler { get; }
            // false = nobody hears errors no scope catches: check risky work
            // in error scopes

    interface IWebGpuTextureTarget
        Texture Texture { get; }  TextureView TextureView { get; }
        TextureFormat Format { get; }  int Width { get; }  int Height { get; }
        int SampleCount { get; }       // pipelines and depth must match
        TextureUsage Usage { get; }    // always includes RenderAttachment
        bool IsInWebGpuPass { get; }
        CommandEncoder BeginWebGpuPass();  // null encoder = unavailable
        void EndWebGpuPass();

  Ownership: the source / target owns every handle; reading a property takes
  NO reference. A consumer that keeps one longer takes its own reference
  (*AddRef) and releases only that.

  The pass protocol: BeginWebGpuPass returns an encoder the TARGET owns.
  Record every command that uses the texture into that encoder, never finish
  / submit / release it yourself, and close your own passes before
  EndWebGpuPass, which finishes and submits it. Between passes no WebGPU work
  may touch the texture. Graphite drawing on the same texture goes BETWEEN
  passes (it submits on its own): see samples/GraphicsCoreDemo/
  GraphicsCoreDemo.Core/Rendering/FinalTarget.cs, a texture that is both an IWebGpuTextureTarget for
  Graphics3D and a Graphite surface.

NATIVE MODULES (C / C++ / Rust code on the same WebGPU objects)

  The .NET side is here: CodeBrixWebGpuNative.GetProcTable() (a
  CodebrixProcTable of one function pointer per exported function, filled
  from the library .NET loaded), CodebrixDeviceHandoff.Fill / From
  (IWebGpuDeviceSource), CodebrixFrameHandoff.Fill / From / BeginWebGpuPass
  (IWebGpuTextureTarget). Every handle is borrowed. The process must load the
  WebGPU implementation exactly once: a module never bundles its own WebGPU
  implementation; it uses the table, or links to the library (Linux
  libCodeBrixSkia.so, SONAME libCodeBrixSkia.so; macOS libCodeBrixSkia.dylib,
  install name @rpath/libCodeBrixSkia.dylib; Windows CodeBrixSkia.dll) after
  CodeBrixWebGpuNative.EnsureLoaded() has run.

  The package carries the module ABI under include/ (NuGet copies nothing
  from there into an application; read it from the package folder, e.g.
  ~/.nuget/packages/codebrix.graphicscore.apachelicenseforever/<version>/
  include/):
    webgpu/webgpu.h, dawn/webgpu.h, dawn/dawn_version.h
                             the standard WebGPU C API as this library
                             implements it (Dawn's headers)
    wgpu.h                   the kept wgpu-native extension API (the two
                             four-argument multi-draw functions are exported
                             as wgpuCodebrixRenderPassEncoderMultiDraw
                             [Indexed]Indirect)
    codebrix_wgpu.h          the CodeBrix extensions
    codebrix_wgpu_procs.h    WGPUCodebrixProcTable and the hand-off structs
    codebrix_wgpu_procs.rs   the same for Rust, crate-free (#[path] or
                             include!; --cfg codebrix_wgpu_direct adds extern
                             declarations that link to CodeBrixSkia)
    LICENSE-CodeBrixWebGpuHeaders.txt   their licences
  Compile with -I<package>/include: #include <webgpu/webgpu.h>, then
  "wgpu.h", "codebrix_wgpu.h", "codebrix_wgpu_procs.h". Check apiVersion,
  functionCount and signatureHash of the table (or the hand-off struct's
  size and version) against the header's constants before use.

WEBGPU ON THIS IMPLEMENTATION (behaviour to know)
--------------------------------------------------
  * Devices are thread-safe: every device is created with implicit device
    synchronisation, so polling from a worker thread while another thread
    records and submits is safe (shared textures still follow the pass
    protocol).
  * Features: AdapterGetFeatures / DeviceGetFeatures list the standard
    features FeatureName names plus the extension features below; the
    engine's own extra features are not listed (some of them exclude each
    other) but AdapterHasFeature answers for them and they can be required
    by value. "Require every listed feature" always creates a device.
  * Extension features (NativeFeature) offered where the GPU has them:
    Immediates (when maxImmediateSize > 0, no feature flag),
    MultiDrawIndirectCount, TextureFormat16bitNorm (unorm16 formats; no
    snorm16), MappablePrimaryBuffers, Subgroup, TimestampQueryInsideEncoders,
    TimestampQueryInsidePasses. Every other NativeFeature value is never
    offered, and requiring it fails the device request.
  * Experimental engine APIs are enabled on every instance and device, and
    GPU timestamps are NOT quantized (full timer resolution).
  * QueueGetTimestampPeriod returns 1 (timestamps are in nanoseconds).
  * DeviceDestroy reports device loss (DeviceLostReason.Destroyed); later
    work on the device does nothing.
  * WGSL and SPIR-V shader modules (ShaderSourceWGSL, ShaderSourceSPIRV,
    DeviceCreateShaderModuleSpirV) are accepted; DeviceCreateShaderModule
    Trusted keeps all checks on.
  * InstanceExtras.Backends chooses the adapter's backend; its validation
    flags switch the engine's backend validation.
  * RenderPassEncoderMultiDrawIndirect / MultiDrawIndexedIndirect have the
    extension-header semantics (draw `count` consecutive indirect records);
    the C# names are unchanged.
  * Surfaces on Linux: SurfaceSourceXlibWindow (X11) and
    SurfaceSourceWaylandSurface (Wayland). The first format a surface offers
    can be an sRGB one: pick BGRA8Unorm / RGBA8Unorm when Graphite draws into
    it.
  * A surface on a WinUI SwapChainPanel (Windows): chain
    SurfaceDescriptorFromWindowsWinUISwapChainPanel { SwapChainPanel } (a COM
    pointer to the panel). SurfaceSourceSwapChainPanel does not work on this
    engine.

DAWN'S OWN EXTENSIONS (WebGpu/Native/DawnExtensions)
  Structs to chain and feature values of the engine that the generated
  binding does not have. Set Chain.SType to the struct's StructType.
    DawnFeatures.HostMappedPointer / Unorm16TextureFormats /
        Unorm16Filterable            FeatureName values: ask with
        AdapterHasFeature, request them in the DeviceDescriptor
    BufferHostMappedPointer { Pointer, DisposeCallback, Userdata }
        in BufferDescriptor: a buffer over your own memory; needs
        DawnFeatures.HostMappedPointer; pointer and size aligned to
    DawnHostMappedPointerLimits { HostMappedPointerAlignment }
        in Limits, for AdapterGetLimits / DeviceGetLimits
    DawnShaderModuleSPIRVOptionsDescriptor { AllowNonUniformDerivatives }
        in ShaderModuleDescriptor, beside the SPIR-V source
    SurfaceDescriptorFromWindowsWinUISwapChainPanel { SwapChainPanel }
        in SurfaceDescriptor

WEBGPU: WHAT IS NOT HERE
------------------------
  Not available on this implementation, at the C# and the native level:
  GLSL shader source (ShaderSourceGLSL, ShaderDefine); pipeline-statistics
  queries; GenerateReport and its report structs; adopting a native device
  (CodebrixInstanceAdopt*Device, VulkanAdoptRequirements, adopt descriptors);
  polygon mode line/point and conservative rasterisation
  (PrimitiveStateExtras); ShaderF64; ray queries; binding arrays;
  cooperative matrices; CommandEncoderClearTexture; pipeline caches
  (CodebrixPipelineCache and its functions). Instead: WGSL or SPIR-V shaders;
  timestamp queries for timing; create the device here and share it out with
  CodebrixDeviceGetVulkanInfo; clear with a render pass (LoadOp.Clear) or
  QueueWriteTexture.

COEXISTING WITH SKIASHARP IN ONE PROCESS
-----------------------------------------
The native libraries have their own file names (libCodeBrixSkia /
CodeBrixSkia and libcodebrix_harfbuzz / codebrix_harfbuzz, with the
platform's extension), export only codebrix_-prefixed names (plus the wgpu*
WebGPU names), hide every third-party symbol and bind their own references
(on Linux through -Bsymbolic; macOS and Windows libraries do so by design). An application may load SkiaSharp's and
HarfBuzzSharp's natives beside them, in either order. In C#, both define the
same type names in different namespaces: alias the namespaces (COMPLETE
EXAMPLES 7). Objects never cross between the two (an SKImage of one is not an
SKImage of the other); move pixels as memory or encoded data. Another WebGPU
implementation that exports the same wgpu* names (for example
CodeBrix.WebGpu.Native's native library) is not supported in the same
process.


COMPLETE EXAMPLES
=================
Every example below was compiled with 0 warnings and run against the Linux x64
natives.

1. CPU drawing, text, PNG out
-----------------------------
    using System.IO;
    using CodeBrix.GraphicsCore.Skia;

    using SKSurface surface = SKSurface.Create(new SKImageInfo(400, 200));
    SKCanvas canvas = surface.Canvas;
    canvas.Clear(SKColors.White);

    using SKPaint fill = new SKPaint { IsAntialias = true };
    fill.Shader = SKShader.CreateLinearGradient(
        new SKPoint(0, 0), new SKPoint(400, 0),
        new[] { SKColors.DeepSkyBlue, SKColors.MediumPurple }, SKShaderTileMode.Clamp);
    canvas.DrawRoundRect(new SKRect(20, 20, 380, 180), 24, 24, fill);

    using SKTypeface typeface = SKTypeface.FromFile("Roboto-Regular.ttf");
    using SKFont font = new SKFont(typeface, 48);
    using SKPaint text = new SKPaint { IsAntialias = true, Color = SKColors.White };
    canvas.DrawText("Hello, GPU", 200, 118, SKTextAlign.Center, font, text);

    using SKImage image = surface.Snapshot();
    using SKData png = image.Encode(SKEncodedImageFormat.Png, 100);
    File.WriteAllBytes("hello.png", png.ToArray());

2. Text shaping and a Lottie animation
--------------------------------------
    using System;
    using System.IO;
    using CodeBrix.GraphicsCore.HarfBuzz;
    using CodeBrix.GraphicsCore.Skia;
    using CodeBrix.GraphicsCore.Skottie;

    // Text shaping: ligatures, kerning and complex scripts through the HarfBuzz shaper.
    using SKTypeface typeface = SKTypeface.FromFile("Roboto-Regular.ttf");
    using SKFont font = new SKFont(typeface, 40);
    using SKShaper shaper = new SKShaper(typeface);
    SKShaper.Result shaped = shaper.Shape("office affinity", font);
    Console.WriteLine(shaped.Codepoints.Length + " glyphs, " + shaped.Width + " px wide");

    using SKSurface surface = SKSurface.Create(new SKImageInfo(640, 360));
    SKCanvas canvas = surface.Canvas;
    canvas.Clear(SKColors.White);
    using (SKPaint ink = new SKPaint { IsAntialias = true, Color = SKColors.Black })
    {
        canvas.DrawShapedText(shaper, "office affinity", 20, 50, SKTextAlign.Left, font, ink);
    }

    // Vector animation: a Lottie (Bodymovin) JSON file, rendered at 1.5 seconds.
    if (Animation.TryCreate("animation.json", out Animation animation))
    {
        using (animation)
        {
            animation.SeekFrameTime(TimeSpan.FromSeconds(1.5));
            animation.Render(canvas, new SKRect(20, 70, 620, 350));
            Console.WriteLine("animation: " + animation.Duration + " at " + animation.Fps + " fps");
        }
    }

    using SKImage image = surface.Snapshot();
    using SKData png = image.Encode(SKEncodedImageFormat.Png, 100);
    File.WriteAllBytes("text-and-animation.png", png.ToArray());

3. Graphite on a Graphics3D device, into a WebGPU texture
---------------------------------------------------------
(CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever supplies
GraphicsContext and GpuTexture.)

    using CodeBrix.GraphicsCore.Graphics3D;
    using CodeBrix.GraphicsCore.Skia;
    using CodeBrix.GraphicsCore.WebGpu.Native;

    // The GPU device, and the Graphite renderer on that same device.
    using GraphicsContext gpu = GraphicsContext.Create();
    using SKGraphiteDawnBackendContext backend = new SKGraphiteDawnBackendContext
    {
        WgpuInstance = gpu.Instance.Handle,
        WgpuDevice = gpu.Device.Handle,
        WgpuQueue = gpu.Queue.Handle,
    };
    using SKGraphiteContext graphite = SKGraphiteContext.CreateDawn(backend);
    using SKGraphiteRecorder recorder = graphite.CreateRecorder();

    // A WebGPU texture, wrapped as a drawing surface.
    using GpuTexture texture = gpu.CreateRenderTexture(512, 512, TextureFormat.RGBA8Unorm, "skia");
    using SKGraphiteBackendTexture backendTexture = SKGraphiteBackendTexture.CreateDawn(texture.Handle.Handle);
    using SKSurface surface = SKSurface.Create(recorder, backendTexture, SKColorType.Rgba8888);

    // Draw as usual, then hand the recording to the GPU.
    surface.Canvas.Clear(SKColors.White);
    using (SKPaint paint = new SKPaint { IsAntialias = true, Color = SKColors.OrangeRed })
    {
        surface.Canvas.DrawCircle(256, 256, 180, paint);
    }

    using (SKGraphiteRecording recording = recorder.Snap())
    {
        graphite.InsertRecording(recording);
    }

    graphite.Submit();
    texture.SaveAsPng("graphite.png");

4. The WebGPU API: a compute shader on a WebGpuDevice
-----------------------------------------------------
    using System;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using CodeBrix.GraphicsCore.WebGpu.Native;
    using GpuBuffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;

    unsafe
    {
        // A GPU when there is one, otherwise the software adapter (WebGpuRenderPath.GpuAuto).
        using WebGpuDevice gpu = WebGpuDevice.Create(new WebGpuDeviceOptions
            { UncapturedError = (type, message) => Console.Error.WriteLine(type + ": " + message) });
        Device device = gpu.Device;
        Queue queue = gpu.Queue;
        Console.WriteLine(gpu.ActiveRenderPath + ": " + gpu.AdapterInfo);

        byte[] wgsl = Encoding.UTF8.GetBytes(
            "@group(0) @binding(0) var<storage, read_write> data: array<u32>;\n" +
            "@compute @workgroup_size(64) fn main(@builtin(global_invocation_id) id: vec3<u32>)" +
            " { data[id.x] = data[id.x] * 2u; }");
        ShaderModule module;
        fixed (byte* code = wgsl)
        {
            ShaderSourceWGSL source = new ShaderSourceWGSL { Code = WgpuString.FromPinned(code, wgsl.Length) };
            source.Chain.SType = ShaderSourceWGSL.StructType;
            ShaderModuleDescriptor descriptor = new ShaderModuleDescriptor { NextInChain = &source.Chain };
            module = WebGpu.DeviceCreateShaderModule(device, &descriptor);
        }

        const ulong size = 256 * sizeof(uint);
        BufferDescriptor storageDescriptor = new BufferDescriptor
            { Usage = BufferUsage.Storage | BufferUsage.CopySrc | BufferUsage.CopyDst, Size = size };
        BufferDescriptor readDescriptor = new BufferDescriptor
            { Usage = BufferUsage.MapRead | BufferUsage.CopyDst, Size = size };
        GpuBuffer storage = WebGpu.DeviceCreateBuffer(device, &storageDescriptor);
        GpuBuffer readback = WebGpu.DeviceCreateBuffer(device, &readDescriptor);
        uint[] input = Enumerable.Range(0, 256).Select(i => (uint)i).ToArray();
        fixed (uint* data = input) WebGpu.QueueWriteBuffer(queue, storage, 0, data, (nuint)size);

        ComputePipeline pipeline;
        fixed (byte* entry = "main"u8)
        {
            ComputePipelineDescriptor descriptor = default;     // Layout null = automatic
            descriptor.Compute.Module = module;
            descriptor.Compute.EntryPoint = WgpuString.FromPinned(entry, 4);
            pipeline = WebGpu.DeviceCreateComputePipeline(device, &descriptor);
        }

        BindGroupLayout layout = WebGpu.ComputePipelineGetBindGroupLayout(pipeline, 0);
        BindGroupEntry entry0 = new BindGroupEntry { Binding = 0, Buffer = storage, Size = size };
        BindGroupDescriptor groupDescriptor = new BindGroupDescriptor { Layout = layout, EntryCount = 1, Entries = &entry0 };
        BindGroup group = WebGpu.DeviceCreateBindGroup(device, &groupDescriptor);

        CommandEncoder encoder = WebGpu.DeviceCreateCommandEncoder(device, null);
        ComputePassEncoder pass = WebGpu.CommandEncoderBeginComputePass(encoder, null);
        WebGpu.ComputePassEncoderSetPipeline(pass, pipeline);
        WebGpu.ComputePassEncoderSetBindGroup(pass, 0, group, 0, null);
        WebGpu.ComputePassEncoderDispatchWorkgroups(pass, 4, 1, 1);
        WebGpu.ComputePassEncoderEnd(pass);
        WebGpu.CommandEncoderCopyBufferToBuffer(encoder, storage, 0, readback, 0, size);
        CommandBuffer commands = WebGpu.CommandEncoderFinish(encoder, null);
        WebGpu.QueueSubmit(queue, 1, &commands);

        int done = 0;
        BufferMapCallbackInfo map = new BufferMapCallbackInfo
            { Mode = CallbackMode.AllowProcessEvents, Callback = &Callbacks.OnMapped, Userdata1 = &done };
        WebGpu.BufferMapAsync(readback, MapMode.Read, 0, (nuint)size, map);
        while (done == 0) WebGpu.DevicePoll(device, 1, null);
        uint* result = (uint*)WebGpu.BufferGetConstMappedRange(readback, 0, (nuint)size);
        Console.WriteLine(result[255]);                          // 510
        WebGpu.BufferUnmap(readback);

        // Release everything you created, newest first (each Release drops one reference); disposing gpu
        // releases the queue, device, adapter and instance.
        WebGpu.CommandBufferRelease(commands);
        WebGpu.ComputePassEncoderRelease(pass);
        WebGpu.CommandEncoderRelease(encoder);
        WebGpu.BindGroupRelease(group);
        WebGpu.BindGroupLayoutRelease(layout);
        WebGpu.ComputePipelineRelease(pipeline);
        WebGpu.BufferRelease(readback);
        WebGpu.BufferRelease(storage);
        WebGpu.ShaderModuleRelease(module);
    }

    static unsafe class Callbacks
    {
        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static void OnMapped(MapAsyncStatus status, StringView message, void* u1, void* u2)
            => *(int*)u1 = status == MapAsyncStatus.Success ? 1 : -1;
    }

5. Graphite on a WebGPU device of your own, with pixel read-back
----------------------------------------------------------------
    using System;
    using System.IO;
    using CodeBrix.GraphicsCore.Skia;
    using CodeBrix.GraphicsCore.WebGpu.Native;

    {
        // WebGpuRenderPath.Cpu: the software adapter even beside a GPU (the same pixels on every machine
        // with the same software adapter); GpuAuto (the default) would take the GPU.
        using WebGpuDevice gpu = WebGpuDevice.Create(WebGpuRenderPath.Cpu);

        using (SKGraphiteDawnBackendContext backend = new SKGraphiteDawnBackendContext
            { WgpuInstance = gpu.Instance.Handle, WgpuDevice = gpu.Device.Handle, WgpuQueue = gpu.Queue.Handle })
        using (SKGraphiteContext graphite = SKGraphiteContext.CreateDawn(backend))
        using (SKGraphiteRecorder recorder = graphite.CreateRecorder())
        {
            SKImageInfo info = new SKImageInfo(256, 256, SKColorType.Rgba8888, SKAlphaType.Premul);
            using SKSurface surface = SKSurface.Create(recorder, info);   // a GPU texture Graphite owns
            surface.Canvas.Clear(SKColors.White);
            using (SKPaint paint = new SKPaint { IsAntialias = true, Color = SKColors.SeaGreen })
            {
                surface.Canvas.DrawCircle(128, 128, 100, paint);
            }

            using (SKGraphiteRecording recording = recorder.Snap())
            {
                graphite.InsertRecording(recording);
            }

            byte[] pixels = null;
            graphite.RequestReadPixels(surface, info, new SKRectI(0, 0, 256, 256), result =>
            {
                if (result != null) pixels = result.GetPlaneData(0).ToArray();
            });
            graphite.Submit(new SKGraphiteSubmitInfo { Sync = true });   // waits; the callback has run

            using SKImage image = SKImage.FromPixelCopy(info, pixels);
            using SKData png = image.Encode(SKEncodedImageFormat.Png, 100);
            File.WriteAllBytes("circle.png", png.ToArray());
        }
    }

6. An SDL3 window: WebGPU surface from X11 / Wayland handles, Graphite
   drawing straight into the window's texture
----------------------------------------------------------------------
(Runs for three seconds. Run it under Wayland with SDL_VIDEO_DRIVER=wayland.)

    using System;
    using CodeBrix.GraphicsCore.Skia;
    using CodeBrix.GraphicsCore.WebGpu.Native;
    using CodeBrix.Sdl3;
    using static CodeBrix.Sdl3.SDL3;

    unsafe
    {
        // 1. SDL3 opens the window.
        if (!SDL_Init(SDL_InitFlags.SDL_INIT_VIDEO)) throw new InvalidOperationException(SDL_GetError());
        SDL_Window* window = SDL_CreateWindow("CodeBrix.GraphicsCore", 800, 600, SDL_WindowFlags.SDL_WINDOW_RESIZABLE);

        // 2. WebGPU: instance, adapter, device, queue (a GPU, or the software adapter when there is none).
        using WebGpuDevice gpu = WebGpuDevice.Create();
        Instance instance = gpu.Instance;
        Adapter adapter = gpu.Adapter;
        Device device = gpu.Device;
        Queue queue = gpu.Queue;

        // 3. The WebGPU surface, from the native handles SDL reports for the window.
        SDL_PropertiesID properties = SDL_GetWindowProperties(window);
        Surface surface;
        SurfaceDescriptor surfaceDescriptor = default;
        if (SDL_GetCurrentVideoDriver() == "wayland")
        {
            SurfaceSourceWaylandSurface wayland = new SurfaceSourceWaylandSurface
            {
                Display = (void*)SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_WAYLAND_DISPLAY_POINTER, IntPtr.Zero),
                Surface = (void*)SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_WAYLAND_SURFACE_POINTER, IntPtr.Zero),
            };
            wayland.Chain.SType = SurfaceSourceWaylandSurface.StructType;
            surfaceDescriptor.NextInChain = &wayland.Chain;
            surface = WebGpu.InstanceCreateSurface(instance, &surfaceDescriptor);
        }
        else
        {
            SurfaceSourceXlibWindow xlib = new SurfaceSourceXlibWindow
            {
                Display = (void*)SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_X11_DISPLAY_POINTER, IntPtr.Zero),
                Window = (ulong)SDL_GetNumberProperty(properties, SDL_PROP_WINDOW_X11_WINDOW_NUMBER, 0),
            };
            xlib.Chain.SType = SurfaceSourceXlibWindow.StructType;
            surfaceDescriptor.NextInChain = &xlib.Chain;
            surface = WebGpu.InstanceCreateSurface(instance, &surfaceDescriptor);
        }

        SurfaceCapabilities capabilities = default;
        WebGpu.SurfaceGetCapabilities(surface, adapter, &capabilities);
        TextureFormat format = TextureFormat.Undefined;          // Skia wants a non-sRGB 8-bit format
        for (nuint i = 0; i < capabilities.FormatCount; i++)
        {
            TextureFormat candidate = capabilities.Formats[i];
            if (candidate == TextureFormat.BGRA8Unorm || candidate == TextureFormat.RGBA8Unorm) { format = candidate; break; }
        }

        WebGpu.SurfaceCapabilitiesFreeMembers(capabilities);

        int width, height;
        SDL_GetWindowSizeInPixels(window, &width, &height);
        SurfaceConfiguration configuration = new SurfaceConfiguration
        {
            Device = device, Format = format, Usage = TextureUsage.RenderAttachment,
            Width = (uint)width, Height = (uint)height,
            AlphaMode = CompositeAlphaMode.Auto, PresentMode = PresentMode.Fifo,
        };
        WebGpu.SurfaceConfigure(surface, &configuration);

        // 4. Skia's Graphite renderer on the same device.
        using SKGraphiteDawnBackendContext backend = new SKGraphiteDawnBackendContext
            { WgpuInstance = instance.Handle, WgpuDevice = device.Handle, WgpuQueue = queue.Handle };
        using SKGraphiteContext graphite = SKGraphiteContext.CreateDawn(backend);
        using SKGraphiteRecorder recorder = graphite.CreateRecorder();
        using SKPaint paint = new SKPaint { IsAntialias = true, Color = SKColors.Gold };
        SKColorType colorType = format == TextureFormat.BGRA8Unorm ? SKColorType.Bgra8888 : SKColorType.Rgba8888;

        // 5. The frame loop: draw each frame with Skia straight into the window's texture, then present.
        bool running = true;
        ulong start = SDL_GetTicks();
        while (running && SDL_GetTicks() - start < 3000)
        {
            SDL_Event e;
            while (SDL_PollEvent(&e))
            {
                if ((SDL_EventType)e.type == SDL_EventType.SDL_EVENT_QUIT) running = false;
            }

            SurfaceTexture frame = default;
            WebGpu.SurfaceGetCurrentTexture(surface, &frame);
            if (frame.Status != SurfaceGetCurrentTextureStatus.SuccessOptimal &&
                frame.Status != SurfaceGetCurrentTextureStatus.SuccessSuboptimal) continue;

            using (SKGraphiteBackendTexture target = SKGraphiteBackendTexture.CreateDawn(frame.Texture.Handle))
            using (SKSurface canvasSurface = SKSurface.Create(recorder, target, colorType))
            {
                canvasSurface.Canvas.Clear(SKColors.MidnightBlue);
                canvasSurface.Canvas.DrawCircle(width / 2f, height / 2f, (SDL_GetTicks() - start) % 1000 / 5f, paint);
                using SKGraphiteRecording recording = recorder.Snap();
                graphite.InsertRecording(recording);
                graphite.Submit();
            }

            WebGpu.SurfacePresent(surface);
            WebGpu.TextureRelease(frame.Texture);
        }

        WebGpu.SurfaceUnconfigure(surface);
        WebGpu.SurfaceRelease(surface);
        SDL_DestroyWindow(window);
        SDL_Quit();
    }

7. Beside SkiaSharp in the same process
---------------------------------------
(The project also references the SkiaSharp and SkiaSharp.NativeAssets.Linux
packages.)

    using System;
    using Gc = CodeBrix.GraphicsCore.Skia;
    using Ss = SkiaSharp;

    // Both libraries in one process: each type name exists twice, so alias the namespaces.
    using (Gc.SKSurface ours = Gc.SKSurface.Create(new Gc.SKImageInfo(64, 64)))
    using (Ss.SKSurface theirs = Ss.SKSurface.Create(new Ss.SKImageInfo(64, 64)))
    {
        ours.Canvas.Clear(Gc.SKColors.Red);
        theirs.Canvas.Clear(Ss.SKColors.Blue);

        // Pixels cross between them as plain memory (here: through encoded PNG data).
        using Gc.SKImage image = ours.Snapshot();
        using Gc.SKData png = image.Encode(Gc.SKEncodedImageFormat.Png, 100);
        using Ss.SKImage copy = Ss.SKImage.FromEncodedData(png.ToArray());
        theirs.Canvas.DrawImage(copy, 0, 0, Ss.SKSamplingOptions.Default);
        Console.WriteLine(Gc.SkiaSharpVersion.Native + " / " + Ss.SkiaSharpVersion.Native);
    }


MINIMUM VIABLE PROJECT TEMPLATE
===============================
    <Project Sdk="Microsoft.NET.Sdk">
      <PropertyGroup>
        <OutputType>Exe</OutputType>
        <TargetFramework>net10.0</TargetFramework>
        <AllowUnsafeBlocks>true</AllowUnsafeBlocks>  <!-- WebGPU code only -->
      </PropertyGroup>
      <ItemGroup>
        <PackageReference Include="CodeBrix.GraphicsCore.ApacheLicenseForever" Version="*" />
        <PackageReference Include="CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever" Version="*" />
      </ItemGroup>
    </Project>

    // Program.cs
    using System;
    using CodeBrix.GraphicsCore;
    using CodeBrix.GraphicsCore.Skia;

    GraphicsCoreNativeLibraries.EnsureAvailable();
    Console.WriteLine("Native library: " + SkiaSharpVersion.Native);

(Pin real versions instead of "*" in anything you keep; the two packages
come from the same build and are published together.)


PERFORMANCE TIPS
================
  * Keep one SKGraphiteContext and one SKGraphiteRecorder per device for the
    application's lifetime; create surfaces over textures once and reuse
    them (recreate on resize only).
  * Snap, insert and submit once per frame, not per draw call.
  * Raster images need an image provider. A recorder made with plain
    CreateRecorder() has none, and Graphite then DROPS every raster SKImage
    drawn on its surfaces (logged "Couldn't convert SkImage to a
    Graphite-backed representation"). Create the recorder with one - with
    SKGraphiteImageCache each image is uploaded once and reused:
        using var cache = new SKGraphiteImageCache();
        using var recorder = graphite.CreateRecorder(-1, cache.FindOrCreate);
    or upload per draw: graphite.CreateRecorder(-1, (r, image, mipmapped) =>
    image.ToTextureImage(r, mipmapped)). Images you upload yourself with
    SKImage.ToTextureImage(recorder) draw with any recorder.
    A callback of your own must not keep the image it is given: that image
    may be valid only during the call, and using it later then throws an
    ObjectDisposedException. Key your own bookkeeping by image.UniqueId. The
    image the callback returns is handed over to Skia (its SKImage is
    disposed), so keep uploaded images in an SKGraphiteImageCache.
  * Graphite read-back (RequestReadPixels) is asynchronous: request it AFTER
    InsertRecording (a request made before the insert reads the surface
    without that drawing), keep going, and pick up the result with
    CheckAsyncWorkCompletion; Submit with Sync = true waits for the GPU.
  * Cache SKTypeface / SKFont / SKShaper objects; shaping a string again is
    cheap, creating a shaper per call is not (DrawShapedText without a
    shaper argument creates one).
  * WebGPU calls are direct native calls with no marshalling. Keep
    descriptors on the stack, pass UTF-8 literals with `fixed`, submit few
    large command buffers, map buffers with AllowProcessEvents and poll with
    wait = 0 from the frame loop.
  * Copy out of mapped read-back buffers with FastMemory.Copy / CopyRows.


COMMON PITFALLS TO AVOID
========================
  * FORGETTING THE PLATFORM PACKAGE. The project compiles without it and
    fails at the first native call. Add it, and call
    GraphicsCoreNativeLibraries.EnsureAvailable() at start-up.
  * AN sRGB TEXTURE FOR GRAPHITE. SKGraphiteBackendTexture.CreateDawn over a
    BGRA8UnormSrgb / RGBA8UnormSrgb texture makes SKSurface.Create return
    null. Configure the window surface (or create the texture) with
    BGRA8Unorm / RGBA8Unorm and match the SKColorType.
  * DRAWING WITHOUT SUBMITTING. Nothing reaches the GPU until
    recorder.Snap() -> graphite.InsertRecording(...) -> graphite.Submit().
    SKCanvas.Flush / SKSurface.Flush do nothing.
  * DRAWING WITH GRAPHITE INSIDE AN OPEN WEBGPU PASS on the same texture.
    Close the pass (EndWebGpuPass / submit your encoder) first; work on the
    queue runs in submission order.
  * DISPOSING THE DEVICE BEFORE GRAPHITE. Dispose surfaces, backend
    textures, the recorder and the context before releasing the WebGPU
    device (C# `using` declarations dispose in reverse order - declare the
    device first).
  * NAME CLASHES: Buffer (System, HarfBuzz, WebGPU), Font / Face (HarfBuzz),
    WebGpu (namespace vs class inside CodeBrix.GraphicsCore.*). Alias them.
  * OBSOLETE WARNINGS after switching: the SkiaSharp members that warn
    (DrawImage without SKSamplingOptions, DrawShapedText without
    SKTextAlign, ...) warn here too - use the overload the message names.
  * NOT CALLING CodeBrixWebGpuNative.EnsureLoaded. Imports work without it,
    but only EnsureLoaded checks the contract version and struct layouts.
  * No uncaptured-error callback on a device you request: errors that no
    scope catches are then not reported to you. Always set
    DeviceDescriptor.UncapturedErrorCallbackInfo.Callback.
  * Struct and string memory must outlive the call: never pass the address
    of a field of a managed object without `fixed`; keep chained structs
    alive. StringView length is in BYTES. WGPUBool is `uint` (1 / 0).
  * Every Create* / Get* that returns an object handle gives you a
    reference: release it with the matching *Release. Structs with
    API-allocated members (AdapterInfo, SurfaceCapabilities, SupportedFeatures)
    need their *FreeMembers. Release a surface texture after SurfacePresent.
  * QueueWriteBuffer / QueueWriteTexture are staged until the next
    QueueSubmit.
  * Callbacks must be static [UnmanagedCallersOnly(CallConvs = new[] {
    typeof(CallConvCdecl) })] methods matching the callback-info field's
    function pointer type exactly; no exception may escape them.
  * LOSING A DEVICE WHILE BUFFERS OVER YOUR OWN MEMORY ARE ALIVE. If a device
    is lost while buffers made with BufferHostMappedPointer still exist,
    releasing that device can abort the whole process, and the buffers'
    dispose callbacks never come. It is a defect in Dawn, and no order of
    calls avoids it. Without such buffers, losing and releasing a device is
    clean, for Graphite too.


WHAT THIS PACKAGE DOES NOT DO
=============================
  * No Ganesh GPU backend and no GR* types - Graphite on WebGPU is the GPU
    path (see "What is not in the drawing API").
  * No views or UI controls (no SkiaSharp.Views counterpart) and no window
    or event loop of its own - CodeBrix.Sdl3 (a dependency) opens windows.
  * No RAW / DNG image decoding (nor in current SkiaSharp); no XPS documents
    outside Windows.
  * Native libraries only for the seven platforms above (no Android, no
    32-bit, no musl): GetPlatformPackageId returns null for every other
    runtime identifier.
  * The native-handle interop functions each work on their own platform
    only: wgpuCodebrixDeviceGetVulkanInfo / TextureGetVulkanInfo on Linux,
    wgpuCodebrixDeviceGetD3d12Info / TextureGetD3d12Info on Windows,
    wgpuDeviceGetNativeMetalDevice / QueueGetNativeMetalCommandQueue /
    TextureGetNativeMetalTexture on macOS; elsewhere they report "not
    available".
  * No Vulkan or Metal Graphite contexts (CreateVulkan / CreateMetal return
    null) - only CreateDawn.
  * The WebGPU features listed under "WebGPU: what is not here" (GLSL,
    pipeline statistics, device adoption, pipeline caches, ...).
  * No object model over WebGPU (no IDisposable wrappers, no renderers) -
    that is CodeBrix.GraphicsCore.Graphics3D.
  * No coexistence with a second WebGPU implementation exporting the same
    wgpu* names in one process.


WORKING EXAMPLES ON GITHUB
==========================
  Native libraries and the platform package:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Tests/GraphicsCoreNativeLibrariesTests.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Tests/LinuxX64RuntimeTests.cs
  Drawing (one test file per type - SKCanvasTests, SKPaintTests, SKPathTests,
  SKShaderTests, SKImageTests, SKBitmapTests, SKSurfaceTests, SKCodecTests,
  SKFontTests, SKTypefaceTests, SKTextBlobTests, SKRuntimeEffectTests,
  SKMeshTests, SKDocumentTests, ...):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Tests/Skia
  Text shaping (SKShaperTests in Skia/, the HarfBuzz object model in
  HarfBuzz/):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Tests/Skia/SKShaperTests.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Tests/HarfBuzz
  Vector animation:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Tests/Skottie
  WebGPU (loading, adapters, devices, compute, render-to-texture, error
  scopes, polling, buffer maps, extras, fault listeners, sharing contracts,
  hand-offs, the function table):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Tests/WebGpu
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Tests/WebGpu/WebGpuTests.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Tests/WebGpu/GpuSession.cs
  Graphite + Graphics3D on one device, an SDL3 window from X11 / Wayland /
  Win32 handles or a macOS CAMetalLayer (the sample application):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/samples/GraphicsCoreDemo/GraphicsCoreDemo.Core/Rendering/FinalTarget.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/samples/GraphicsCoreDemo/GraphicsCoreDemo.Core/Rendering/DemoRenderer.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/samples/GraphicsCoreDemo/GraphicsCoreDemo.Core/Scenes/SkiaGraphiteScene.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/samples/GraphicsCoreDemo/GraphicsCoreDemo.Core/Hosting/SdlWindowHandles.cs


QUICK REFERENCE CARD
====================
  Check natives   GraphicsCoreNativeLibraries.EnsureAvailable()
  CPU surface     SKSurface.Create(new SKImageInfo(w, h))
  Graphite        new SKGraphiteDawnBackendContext { WgpuInstance, WgpuDevice,
                  WgpuQueue } -> SKGraphiteContext.CreateDawn(b)
                  -> context.CreateRecorder()
  GPU surface     SKSurface.Create(recorder, new SKImageInfo(w, h))
                  SKSurface.Create(recorder,
                      SKGraphiteBackendTexture.CreateDawn(texture.Handle),
                      SKColorType.Rgba8888)            (non-sRGB texture)
  Per frame       draw -> recorder.Snap() -> context.InsertRecording(r)
                  -> context.Submit()
  Read back       context.RequestReadPixels(surface, info, rect, callback);
                  context.Submit(new SKGraphiteSubmitInfo { Sync = true })
  GPU image       image.ToTextureImage(recorder)
  Shape text      new SKShaper(typeface).Shape(text, font);
                  canvas.DrawShapedText(shaper, text, x, y, align, font, paint)
  Animation       Animation.TryCreate(path, out a); a.SeekFrameTime(t);
                  a.Render(canvas, rect)
  WebGPU load     CodeBrixWebGpuNative.EnsureLoaded()
  WebGPU call     WebGpu.<CNameWithoutWgpu>(...)        all unsafe, all raw
  Handle          Device d; d.IsNull; Device.Null; d.Handle (IntPtr)
  Chain           ext.Chain.SType = Ext.StructType; desc.NextInChain = &ext.Chain
  String in/out   WgpuString.FromPinned(p, n) / WgpuString.ToManaged(view)
  Async           FooCallbackInfo { Mode = AllowProcessEvents, Callback = &Static,
                  Userdata1 = &state } ; pump InstanceProcessEvents / DevicePoll
  Errors          DeviceDescriptor.UncapturedErrorCallbackInfo.Callback
  Window surface  SurfaceSourceXlibWindow { Display, Window },
                  SurfaceSourceWaylandSurface { Display, Surface },
                  SurfaceSourceWindowsHWND { Hinstance, Hwnd } or
                  SurfaceSourceMetalLayer { Layer } chained on
                  SurfaceDescriptor -> WebGpu.InstanceCreateSurface
  SDL handles     SDL_GetWindowProperties(window) + SDL_PROP_WINDOW_X11_* /
                  SDL_PROP_WINDOW_WAYLAND_* / SDL_PROP_WINDOW_WIN32_*
                  properties; macOS: SDL_WINDOW_METAL + SDL_Metal_CreateView
                  + SDL_Metal_GetLayer
  Namespaces      SkiaSharp -> CodeBrix.GraphicsCore.Skia;
                  HarfBuzzSharp, SkiaSharp.HarfBuzz -> CodeBrix.GraphicsCore.HarfBuzz;
                  SkiaSharp.Skottie -> CodeBrix.GraphicsCore.Skottie
  Target          .NET 10 or later; natives for linux-x64/arm64/riscv64,
                  osx-arm64/x64, win-x64/arm64 (one platform package each)
  License         Apache-2.0 AND BSD-3-Clause


================================================================================
END OF AGENT-README
================================================================================
