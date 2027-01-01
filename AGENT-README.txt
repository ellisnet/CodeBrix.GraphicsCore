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

  * 2D DRAWING (CodeBrix.GraphicsCore.Skia) - the full GfxCanvas / GfxPaint /
    GfxPath / GfxImage / GfxSurface API, rendered on the CPU (raster surfaces)
    or on the GPU by the Graphite renderer on a WebGPU device.
  * TEXT SHAPING (CodeBrix.GraphicsCore.HarfBuzz) - the HarfBuzz API and
    GfxShaper / DrawShapedText.
  * VECTOR ANIMATION (CodeBrix.GraphicsCore.Skottie, plus
    CodeBrix.GraphicsCore.Skia.SceneGraph and .Resources) - Lottie
    animations.
  * WEBGPU (CodeBrix.GraphicsCore.WebGpu.Native) - a thin, unmarshalled
    binding of the WebGPU C API, with shaders in WGSL (for SPIR-V see SHADERS
    IN SPIR-V below), plus extensions (polling, submission
    indices, logging, native-handle interop - Vulkan on Linux, Direct3D 12
    on Windows, Metal on macOS - fault listeners, sharing contracts).
  * One GPU device for all of it: Graphite, your WebGPU code and the
    CodeBrix.GraphicsCore.Graphics3D package draw on the same device, the
    same queue and the same textures. Windows come from CodeBrix.Sdl3 (it
    arrives with the platform package); WebGPU surfaces are created from the
    window's native handles (X11 or Wayland on Linux, Win32 on Windows, a
    Metal layer on macOS).

This package is platform-neutral: all public types and the managed code, with
no native libraries, no declarations of them and no dependencies. The native
libraries (libCodeBrixSkia = the renderer + the WebGPU implementation,
libcodebrix_harfbuzz = text shaping), the assembly that loads and calls them
(CodeBrix.GraphicsCore.Desktop.dll) and CodeBrix.Sdl3 come with a platform
package, one per platform.

  A LIBRARY that draws needs only this package.
  AN APPLICATION (and a test project) also needs the platform package of each
  platform it runs on, and adds it itself.

Provenance: the drawing, shaping and animation API is ported from SkiaSharp
(SkiaSharp, HarfBuzzSharp, SkiaSharp.HarfBuzz, SkiaSharp.Skottie,
SkiaSharp.SceneGraph, SkiaSharp.Resources) with the same members, its types
renamed (SWITCHING FROM SKIASHARP below); the GPU path is Skia's Graphite
renderer on Dawn (Google's WebGPU implementation), which also implements the
WebGPU API. The WebGPU binding is the API of CodeBrix.WebGpu.Native, carried
over to Dawn. Details are in THIRD-PARTY-NOTICES.txt.

The 3D layer (GraphicsContext, meshes, glTF models, lighting, effects) is a
separate package with its own guide: CodeBrix.GraphicsCore.Graphics3D.
ApacheLicenseForever, src/CodeBrix.GraphicsCore.Graphics3D/AGENT-README.txt.


INSTALLATION
============
    dotnet add package CodeBrix.GraphicsCore.ApacheLicenseForever

A library stops here. An application also adds, for each platform it runs on,
the platform package (nothing pulls it in):

    Linux x64:            dotnet add package CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever
    Linux arm64:          dotnet add package CodeBrix.GraphicsCore.LinuxArm64.ApacheLicenseForever
    Linux riscv64:        dotnet add package CodeBrix.GraphicsCore.LinuxRiscv64.ApacheLicenseForever
    macOS Apple Silicon:  dotnet add package CodeBrix.GraphicsCore.MacOSArm64.ApacheLicenseForever
    macOS Intel:          dotnet add package CodeBrix.GraphicsCore.MacOSX64.ApacheLicenseForever
    Windows x64:          dotnet add package CodeBrix.GraphicsCore.WindowsX64.ApacheLicenseForever
    Windows arm64:        dotnet add package CodeBrix.GraphicsCore.WindowsArm64.ApacheLicenseForever

An application that runs on several platforms adds every one of them. On
Linux one package serves both X11 and Wayland.

On Android, add CodeBrix.GraphicsCore.Android.ApacheLicenseForever instead.
Everything about it is in that package's own README and guide.

  Package id:        CodeBrix.GraphicsCore.ApacheLicenseForever
  Assembly:          CodeBrix.GraphicsCore.dll
  Target framework:  net10.0
  License:           Apache-2.0 AND BSD-3-Clause
  Dependencies:      none

  Platform packages: CodeBrix.GraphicsCore.<Platform>.ApacheLicenseForever,
                     each with CodeBrix.GraphicsCore.<Platform>.dll,
                     CodeBrix.GraphicsCore.Desktop.dll (the same file in all
                     of them; an application gets it once; it has no public
                     types) and runtimes/<rid>/native/:
                       LinuxX64 / LinuxArm64 / LinuxRiscv64 (linux-x64 /
                         linux-arm64 / linux-riscv64): libCodeBrixSkia.so,
                         libcodebrix_harfbuzz.so
                       MacOSArm64 / MacOSX64 (osx-arm64 / osx-x64):
                         libCodeBrixSkia.dylib, libcodebrix_harfbuzz.dylib
                       WindowsX64 / WindowsArm64 (win-x64 / win-arm64):
                         CodeBrixSkia.dll, codebrix_harfbuzz.dll
                     (+ LICENSE-CodeBrixSkia.txt, LICENSE-CodeBrixHarfBuzz.txt)
                     Dependencies: CodeBrix.GraphicsCore.
                     ApacheLicenseForever (the same version) and
                     CodeBrix.Sdl3.ZlibLicenseForever, both added by NuGet.
  Versions:          use the same version of all CodeBrix.GraphicsCore
                     packages in an application.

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

Publishing a self-contained application as a single file gives the SDK's
warning NETSDK1236 about the licence texts that lie beside the native
libraries. The application works; the warning can be ignored.

Code that uses the WebGPU binding (pointers everywhere) needs

    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>

Drawing, shaping and animation code does not.


KEY NAMESPACES / USINGS
=======================
    using CodeBrix.GraphicsCore;                   // GraphicsCoreNativeLibraries
    using CodeBrix.GraphicsCore.Skia;              // Gfx* drawing types, Graphite
    using CodeBrix.GraphicsCore.Skia.SceneGraph;   // InvalidationController
    using CodeBrix.GraphicsCore.Skia.Resources;    // resource providers
    using CodeBrix.GraphicsCore.HarfBuzz;          // Buffer, Face, Font, Blob,
                                                   // GfxShaper, DrawShapedText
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

SWITCHING FROM SKIASHARP
  The members, overloads, enum values and defaults are SkiaSharp's; the
  namespaces and the type names are not. No type of CodeBrix.GraphicsCore.Skia
  is named like one of SkiaSharp's, so one file can use both libraries.

  1. Namespaces, in this order, whole words only:
       SkiaSharp.Skottie             -> CodeBrix.GraphicsCore.Skottie
       SkiaSharp.HarfBuzz            -> CodeBrix.GraphicsCore.HarfBuzz
       HarfBuzzSharp                 -> CodeBrix.GraphicsCore.HarfBuzz
       SkiaSharp                     -> CodeBrix.GraphicsCore.Skia
     (the last also covers SkiaSharp.SceneGraph and SkiaSharp.Resources).
     Two identical "using CodeBrix.GraphicsCore.HarfBuzz;" lines in one file
     (warning CS0105): delete one.

  2. Names, in this order (the first rule that fits wins):
       SKGraphiteDawnBackendContext  -> GfxWebGpuBackendContext
         its members lose the "Wgpu" in front: Instance, Device, Queue
       SKGraphiteBackend.Dawn        -> GfxGpuBackend.WebGpu
       SKGraphiteContext.CreateDawn  -> GfxGpuContext.CreateWebGpu
       SKGraphiteBackendTexture.CreateDawn -> GfxGpuBackendTexture.CreateWebGpu
       SKGraphite... types           -> GfxGpu...
           SKGraphiteRecorder        -> GfxGpuRecorder
       SkiaSharpVersion              -> GfxSkiaVersion
       SK... types                   -> Gfx...
           SKCanvas                  -> GfxCanvas
           SKPaint                   -> GfxPaint
           SKImageInfo               -> GfxImageInfo
       Skia... types                 -> GfxSkia...
           SkiaExtensions            -> GfxSkiaExtensions
       SK inside a method name       -> Gfx
           ToSKColor                 -> ToGfxColor
     Types without the prefix keep their names: Lottie's Animation, HarfBuzz's
     Buffer, Face, Font and Blob, ResourceProvider, InvalidationController,
     CanvasExtensions. Rename type names, not every word that starts with SK:
     SKSL, SKIA or an SK_... constant of your own is not one.

  3. Packages: remove SkiaSharp, SkiaSharp.NativeAssets.*, HarfBuzzSharp,
     HarfBuzzSharp.NativeAssets.*, SkiaSharp.HarfBuzz, SkiaSharp.Skottie,
     SkiaSharp.SceneGraph, SkiaSharp.Resources; add
     CodeBrix.GraphicsCore.ApacheLicenseForever, and in an application the
     platform package.

  Not available: SkiaSharp.Views.*, SkiaSharp.Vulkan.*, SkiaSharp.Direct3D.*
  and every Ganesh GPU API (see CORE API REFERENCE, "What is not in the
  drawing API").

SWITCHING FROM CODEBRIX.WEBGPU
  CodeBrix.WebGpu.Native          -> CodeBrix.GraphicsCore.WebGpu.Native
  CodeBrix.WebGpu.Graphics        -> CodeBrix.GraphicsCore.Graphics3D
                                     (separate package, own guide)
  Packages: CodeBrix.WebGpu.Native.MitLicenseForever ->
  CodeBrix.GraphicsCore.ApacheLicenseForever + the platform package.
  CodeBrix.WebGpu.Skia (Ganesh sharing) has no counterpart: use Graphite on
  the same device (COMPLETE EXAMPLES 3, 5 and 6). Shaders in SPIR-V are
  refused here: SHADERS IN SPIR-V says what to do. The dropped WebGPU API is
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
        package ID of the platform package for that runtime identifier, for
        example "linux-x64" -> "CodeBrix.GraphicsCore.LinuxX64.
        ApacheLicenseForever"; null when none exists; throws
        ArgumentNullException on null. The exception below names the same
        package; call it yourself to say which package to add, for example in
        an installer or a build check.
    static bool IsAvailable { get; }
        true when both native libraries load in this process
    static void EnsureAvailable()
        loads both native libraries or throws
        GraphicsCoreNativeLibraryException

sealed class GraphicsCoreNativeLibraryException : Exception
    string LibraryName { get; }        the library that failed to load
    string RuntimeIdentifier { get; }  the process's runtime identifier
    Message says which of these it is:
      - the application has no platform package: "... the application has no
        CodeBrix.GraphicsCore.Desktop.dll, which comes with the platform
        package ...", with the package to add (GetPlatformPackageId);
      - the platform package is there but its native library for this platform
        is not, or cannot be loaded: the same advice;
      - the platform package and CodeBrix.GraphicsCore are of different
        versions that do not work together: "The platform package <id> and
        CodeBrix.GraphicsCore are of different versions ...", with both
        version numbers. NuGet gives an application such a pair when another
        library asks for a newer CodeBrix.GraphicsCore than the application's
        platform package. Adding a package does not help: set the platform
        package (and every other CodeBrix.GraphicsCore package) to the version
        of CodeBrix.GraphicsCore.

The first call into the drawing, shaping or WebGPU API loads the natives on
its own; when they are missing it throws GraphicsCoreNativeLibraryException
(drawing / shaping; possibly wrapped in a TypeInitializationException) or
WgpuException (WebGPU) with the same advice. Call EnsureAvailable() at
start-up for one clear message.

Where the natives are found: the runtimes/<rid>/native/ folders under the
application's folder (where a ProjectReference or a build for "any runtime"
puts them), then the application's own folder (where a build or publish for
the machine's RID puts them), then the same two places beside
CodeBrix.GraphicsCore.Desktop.dll when that is in another folder (a plug-in),
then the operating system's normal search. Trimmed, single-file and natively
compiled (PublishAot) applications work; the native libraries stay files
beside the executable unless IncludeNativeLibrariesForSelfExtract is set.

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
The API is SkiaSharp's, member for member, with the types renamed (SKCanvas -> GfxCanvas;
SWITCHING FROM SKIASHARP above); the XML documentation of every type and
member ships with the assembly. Entry points:

    GfxSurface.Create(GfxImageInfo)                    CPU (raster) surface
    GfxSurface.Create(GfxGpuRecorder, GfxImageInfo)    GPU surface (Graphite)
    GfxSurface.Create(GfxGpuRecorder, GfxGpuBackendTexture, GfxColorType)
                                         GPU surface over YOUR WebGPU texture
    GfxBitmap / GfxPixmap / GfxImage     pixels; GfxImage.FromEncodedData,
                                         GfxBitmap.Decode, GfxCodec (decoding),
                                         GfxImage.Encode / GfxPixmap.Encode
    GfxCanvas                            Draw*, Clip*, Save/Restore, transforms
    GfxPaint, GfxShader, GfxPathEffect, GfxImageFilter, GfxColorFilter, GfxBlender,
    GfxRuntimeEffect (runtime shaders), GfxPath, GfxPathMeasure, GfxRegion,
    GfxPicture / GfxPictureRecorder, GfxTextBlob, GfxVertices, GfxMesh, GfxDrawable
    GfxTypeface (FromFile / FromStream / FromData / FromFamilyName),
    GfxFontManager (the system's fonts: fontconfig on Linux, DirectWrite on
    Windows, CoreText on macOS), GfxFont
    GfxDocument.CreatePdf, GfxSvgCanvas.Create(GfxRect bounds, Stream)
    GfxColorSpace, GfxColorType, GfxAlphaType, GfxSamplingOptions
    GfxRuntimeEffect on a GPU surface on Windows: a shader that samples a
        picture inside a loop that can end early gets the picture without its
        smaller versions (mip levels), so a picture drawn much smaller there
        looks rougher than on the other platforms
    Text along a path (DrawTextOnPath, GetTextPathOnPath, CreatePathPositioned)
        follows the first contour of the path only; call it for each contour
    GfxSkiaVersion.Native / NativeMinimum     (the renderer milestone of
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

    class GfxWebGpuBackendContext : IDisposable
        GfxWebGpuBackendContext()
        IntPtr Instance { get; set; }       Instance.Handle
        IntPtr Device       { get; set; }   Device.Handle
        IntPtr Queue        { get; set; }   Queue.Handle
        (may be disposed once the context is created)

    class GfxGpuContext : GfxObject
        static GfxGpuContext CreateWebGpu(GfxWebGpuBackendContext)
        static GfxGpuContext CreateWebGpu(GfxWebGpuBackendContext,
                                            GfxGpuContextOptions)
            null on failure
        static bool IsBackendAvailable(GfxGpuBackend)      true for WebGpu only
        GfxGpuRecorder CreateRecorder(long recorderBudgetBytes = -1)
        GfxGpuInsertStatus InsertRecording(GfxGpuRecording)
        bool Submit()                                    no wait
        bool Submit(GfxGpuSubmitInfo { Sync = true })       waits for the GPU
        void CheckAsyncWorkCompletion()   runs finished read-back callbacks
        void RequestReadPixels(GfxSurface, GfxImageInfo dstInfo, GfxRectI src,
                               Action<GfxImageReadPixelsResult> callback)
            (+ an overload with rescale gamma / mode); the result is valid
            only inside the callback: GetPlaneData(0), GetPlaneRowBytes(0)
        GfxGpuBackend Backend; int MaxTextureSize;
        bool IsDeviceLost      true once the device has been lost or destroyed;
                               the WebGPU device-lost callback tells you when
        long CurrentBudgetedBytes; long MaxBudgetedBytes { get; set; }
        void FreeGpuResources(); void PerformDeferredCleanup(TimeSpan)
        void DeleteBackendTexture(GfxGpuBackendTexture)

    class GfxGpuRecorder : GfxObject
        GfxGpuRecording Snap()            everything drawn since the last Snap
        GfxGpuBackendTexture CreateBackendTexture(int, int,
                                                      GfxGpuTextureInfo)
        int MaxTextureSize; GfxGpuBackend Backend
        long CurrentBudgetedBytes         the recorder's own cache, beside the
                                          one of the context; CreateRecorder
                                          gives it its budget
        void FreeGpuResources(); void PerformDeferredCleanup(TimeSpan)
            give that cache's GPU memory back: when memory is short, not in
            every frame, and on the recorder's thread

    class GfxGpuBackendTexture : GfxObject
        static GfxGpuBackendTexture CreateWebGpu(IntPtr wgpuTexture)
            wraps a WebGPU texture (Texture.Handle); takes no ownership
        bool IsValid; GfxSizeI Dimensions; GfxGpuBackend Backend

    GfxSurface.Create(GfxGpuRecorder, GfxImageInfo[, bool mipmapped]
                     [, GfxSurfaceProperties])
    GfxSurface.Create(GfxGpuRecorder, GfxGpuBackendTexture,
                     GfxColorType[, GfxColorSpace[, GfxSurfaceProperties
                     [, GfxGpuReleaseDelegate]]])
    GfxImage.ToTextureImage(GfxGpuRecorder[, bool mipmapped])
        uploads a raster image for repeated GPU drawing
    GfxGpuContext.CreateRecorder(long budget,
        GfxGpuFindOrCreateImageDelegate findOrCreate[, Action dispose])
        a recorder WITH an image provider (needed to draw raster images;
        GfxGpuImageCache.FindOrCreate uploads each image once)
    GfxImage.FromTexture(GfxGpuRecorder, GfxGpuBackendTexture,
                        GfxColorType, GfxAlphaType[, GfxColorSpace[, release]])

The cycle, every frame: draw on surface.Canvas -> recorder.Snap() ->
graphite.InsertRecording(recording) -> graphite.Submit(). Work on one queue
runs in submission order: a Graphics3D frame or your own command buffer
submitted before the Graphite submission lies underneath the Graphite drawing,
anything submitted after lies on top.

Dispose every GPU surface, on the thread that uses its recorder: its memory is
then released at once. A surface you forget is not deleted by the garbage
collector's thread, where Skia would crash. Its recorder deletes it with the
next Snap() or GfxSurface.Create(recorder, ...) after the collector found it,
or when the recorder is disposed; until then it keeps its GPU memory. See WHO
KEEPS WHAT for what else keeps a surface.

Texture requirements for GfxGpuBackendTexture.CreateWebGpu: a 2D texture
with RenderAttachment usage, 1 sample, in a NON-sRGB 8-bit format
(RGBA8Unorm with GfxColorType.Rgba8888, BGRA8Unorm with GfxColorType.Bgra8888).
An sRGB format (BGRA8UnormSrgb, often the first format a window surface
offers) is refused: GfxSurface.Create returns null and the native side prints
"validate_backend_texture failed".

The Vulkan and Metal Graphite types (GfxGpuVkBackendContext,
GfxGpuMtlBackendContext, CreateVulkan, CreateMetal) exist for API parity
but always fail with these natives: CreateVulkan / CreateMetal return null.
Use CreateWebGpu.

WHO KEEPS WHAT
--------------
Some objects use memory that belongs to another one. While you hold such an
object, the garbage collector leaves its owner alone, so holding only the first
is enough:
    surface.Canvas, surface.SurfaceProperties   keep the surface (CPU and GPU);
                                                canvas.Surface returns it
    the canvas of GfxPictureRecorder            keeps the recorder
    the page canvas of GfxDocument              keeps the document
    GfxNWayCanvas, GfxOverdrawCanvas            keep the canvases they draw to,
                                                and so their surfaces, until
                                                RemoveCanvas / RemoveAll
    PeekPixels() of a bitmap, surface or image  keeps that object; so does a
                                                surface, image or bitmap made
                                                from that pixmap
    GfxTextBlobBuilder's run buffers            keep the builder
    a GPU surface                               keeps its GfxGpuRecorder, and
                                                that its GfxGpuContext
A GfxRawRunBuffer is a struct and keeps nothing. Instead, a builder that has
handed one out keeps itself until Build() or Dispose(). So always do one of the
two: a builder you drop before that is never freed. After Build() the memory of
every run belongs to the finished blob: do not write into a run any more.
This is about forgotten objects only. Dispose() frees at once, whoever still
holds a dependent object: a canvas of a disposed surface is disposed with it
(its Handle is zero). A member of a disposed object that needs the native object
throws an ObjectDisposedException. As an argument a disposed object throws too,
or counts as none where a call can do without one: a disposed image or picture
draws nothing, a paint with a disposed shader has no shader. Do not depend on
that.
A canvas also ends without being disposed itself, and then:
    in a GfxNWayCanvas or a             it is taken out; drawing goes on to the
    GfxOverdrawCanvas                   others, or to nothing when none is left
    its surface is disposed, or the     using it throws an
    GfxGpuRecorder of its GPU surface;  ObjectDisposedException. A GPU surface
    the page of an XPS document ended   without its recorder can still be read
                                        with the context, but Snapshot() throws
    EndRecording() of a picture         what is drawn to it is thrown away until
    recorder; EndPage() of a PDF        the next BeginRecording() or BeginPage()
EndRecording() without BeginRecording() gives an empty picture.
The raw WebGPU functions check no handle: a null or released one is an error of
the engine, or ends the process.
Pixels at an address of your own (IntPtr) stay yours: nothing keeps them. A
release delegate you pass runs when the surface, image or bitmap is gone.
That of a GfxData a typeface was made from runs when the typeface is gone too;
on macOS the system can keep the font longer. So free or change such memory in
the delegate, never right after Dispose().
Always dispose a GfxDocument and an SVG canvas: that writes the end of the
file. One you forget is finished only if you still hold the GfxWStream you
passed; otherwise it stays incomplete.

A .NET Stream of yours that throws while native code uses it (it was disposed,
a disk or network error) counts as a failed read or write. The exception does
not reach you, except where this says so; it goes to System.Diagnostics Trace,
once for each stream.
Decoding then gives what it gives for a file that ends there: null, or a
picture with the lower part missing and GfxCodecResult.IncompleteInput from
GetPixels. A stream that gives nothing more ends there too, whatever its Length
says. Encode returns false.
GfxDocument.Close() and GfxPicture.Serialize(stream) throw the first exception
of the stream, also one from an earlier page. They throw an IOException when a
file (a path, or a GfxFileWStream) could not be written completely, for example
on a full disk, and when a stream class of yours returned false from OnWrite.
Dispose() does not throw, it writes the failure to the trace, so call Close()
first when you have to know. GfxSvgCanvas has no Close(): write to a
MemoryStream first.
The methods of a GfxManagedStream or GfxManagedWStream that you call yourself
answer the same way: Read gives 0, Write false. Where managed code reads the
stream itself (GfxTypeface.FromStream, GfxData.Create of a stream that cannot
seek) you get the exception.

The same holds for all code of yours that native code calls: the methods of a
GfxDrawable or GfxTraceMemoryDump, release delegates, glyph path and read-back
callbacks, HarfBuzz delegates. An exception goes to the trace, and the native
code goes on as if you had answered nothing: a drawable keeps what it drew before,
its bounds are empty, a font has no such table or glyph.

TEXT SHAPING: namespace CodeBrix.GraphicsCore.HarfBuzz
-------------------------------------------------------
    class GfxShaper : IDisposable
        GfxShaper(GfxTypeface typeface)
        GfxShaper.Result Shape(string text, GfxFont font)
        GfxShaper.Result Shape(string text, float x, float y, GfxFont font)
        GfxShaper.Result Shape(Buffer buffer, GfxFont font)  (+ GfxPaint forms)
        Result: uint[] Codepoints (glyph ids), uint[] Clusters,
                GfxPoint[] Points, float Width
    static class CanvasExtensions
        canvas.DrawShapedText(GfxShaper shaper, string text, float x, float y,
                              GfxTextAlign align, GfxFont font, GfxPaint paint)
        canvas.DrawShapedText(string text, float x, float y, GfxTextAlign,
                              GfxFont, GfxPaint)  (a shaper per call)
        (the overloads without GfxTextAlign are obsolete - warning CS0618)
    The HarfBuzz object model: Blob, Face, Font, Buffer (AddUtf8 / AddUtf16 /
    AddUtf32, GuessSegmentProperties, Direction, Script, Language,
    GlyphInfos, GlyphPositions), Feature, Tag, Script, Language,
    UnicodeFunctions, FontFunctions; Font.Shape(Buffer, params Feature[]).
    Extensions: GfxStreamAsset.ToHarfBuzzBlob() (BlobExtensions; e.g. on
    typeface.OpenStream()), Font.GetScale / SetScale (FontExtensions),
    ColorExtensions.

VECTOR ANIMATION: namespace CodeBrix.GraphicsCore.Skottie
----------------------------------------------------------
    class Animation : GfxObject
        static bool TryCreate(string path, out Animation animation)
        static bool TryCreate(Stream | GfxStream | GfxData, out Animation)
        static bool TryParse(string json, out Animation animation)
        static Animation Create(...) / Parse(string json)   null on failure
        static AnimationBuilder CreateBuilder(AnimationBuilderFlags = None)
        void Seek(double percent); void SeekFrame(double frame);
        void SeekFrameTime(double seconds | TimeSpan time)
            (each takes an optional InvalidationController)
        void Render(GfxCanvas canvas, GfxRect destination[, AnimationRenderFlags])
        TimeSpan Duration; double Fps; double InPoint; double OutPoint;
        string Version; GfxSize Size
    class AnimationBuilder: SetResourceProvider(ResourceProvider),
        SetFontManager(GfxFontManager), Build(path | Stream | GfxStream |
        GfxData), Stats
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
    every member that takes or returns them: GfxSurface.Create(GRContext /
    GRRecordingContext, ...), GfxSurface.Context, GfxCanvas.Context,
    GfxImage.FromTexture / FromAdoptedTexture (GR forms), GfxImage.IsValid
    (GRContext), GfxImage.Subset(GRRecordingContext, ...),
    GfxImage.ToTextureImage(GRContext, ...), GfxImage.ApplyImageFilter
    (GRContext forms), GfxMeshVertexBuffer / GfxMeshIndexBuffer Create / Copy /
    Update taking a GRContext, GfxSkiaExtensions.ToGlSizedFormat.
    Instead: Graphite - GfxGpuContext.CreateWebGpu, GfxGpuRecorder,
    GfxSurface.Create(recorder, ...), GfxImage.ToTextureImage(recorder),
    GfxImage.FromTexture(recorder, ...); mesh buffers without a context
    (CPU-side).
  * GfxCanvas.Flush() and GfxSurface.Flush() exist and do nothing (they only
    ever flushed a Ganesh context). Graphite work reaches the GPU through
    InsertRecording + Submit.
  * Members SkiaSharp marks [Obsolete(..., error: true)] are not included -
    SkiaSharp's own reference assembly omits them too, so code that compiles
    against SkiaSharp is unaffected. Members marked obsolete as a WARNING are
    included and still warn (CS0618): switch to the overload the message
    names (usually the GfxSamplingOptions or GfxTextAlign one).
  * RAW / DNG camera images are not decoded (GfxCodec returns null), as in
    SkiaSharp; GfxEncodedImageFormat.Dng is there for compatibility only.
  * GfxDocument.CreateXps works on Windows only; it returns null elsewhere.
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
    static string LoadedPath { get; }             // null before loading; the
                                                  // full path, unless the .NET
                                                  // runtime or the system found
                                                  // the file elsewhere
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
        UncapturedError (Action<ErrorType, string>; null = no callback, such
            errors are only logged, see ERRORS below) - runs on the failing call's thread under the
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
error scope catches arrive there with an ErrorType and a message. Without a
callback they are logged: at LogLevel.Error to the callback given to
WebGpu.SetLogCallback, or, when there is none or its level is lower, to
System.Diagnostics.Trace. Error scopes
(DevicePushErrorScope / DevicePopErrorScope) work as in C. An error that the
engine reports in one of these ways never ends the process, handled or not. A
null or released handle and a wrong pointer are not reported: they end it, as in
C. DevicePoll waiting on a submission index the device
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
    bool RunOnNativeQueue(Device, Action);
        // not on a desktop: throws a PlatformNotSupportedException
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
        // WebGpuExtendedFeatures.Unorm16TextureFormats, WebGpuExtendedFeatures.Unorm16Filterable).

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
        // device created through this library (AdapterRequestDevice; in
        // native code wgpuAdapterCreateDevice too).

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
  * On Windows, textureSample, textureSampleBias and textureSampleCompare in a
    loop whose number of passes is not fixed can read the first mip level only:
    the Direct3D compiler cannot do more there. A texture with mip levels that
    is drawn much smaller looks rougher then than on the other platforms. With
    textureSampleLevel or textureSampleGrad it is the same everywhere.
  * Shader modules are made from WGSL (ShaderSourceWGSL). SPIR-V
    (ShaderSourceSPIRV, DeviceCreateShaderModuleSpirV) is refused: see SHADERS
    IN SPIR-V. DeviceCreateShaderModuleTrusted keeps all checks on.
  * InstanceExtras.Backends chooses the adapter's backend; its validation
    flags switch the engine's backend validation.
  * RenderPassEncoderMultiDrawIndirect / MultiDrawIndexedIndirect have the
    extension-header semantics (draw `count` consecutive indirect records);
    the C# names are unchanged.
  * Surfaces on Linux: SurfaceSourceXlibWindow (X11) and
    SurfaceSourceWaylandSurface (Wayland). The first format a surface offers
    can be an sRGB one: pick BGRA8Unorm / RGBA8Unorm when Graphite draws into
    it.
  * SurfaceGetCurrentTexture can answer Timeout, without a texture, after
    waiting for a second: skip that frame. See WINDOW SURFACES.
  * A surface on a WinUI SwapChainPanel (Windows): chain
    SurfaceDescriptorFromWindowsWinUISwapChainPanel { SwapChainPanel } or
    SurfaceSourceSwapChainPanel { PanelNative }. See WINDOW SURFACES.

EXTENDED FEATURES (outside the WebGPU standard)
  Structs to chain and feature values of the desktop engine (Dawn: Linux,
  macOS and Windows) that the WebGPU standard does not have. All are optional:
  ask first. Set Chain.SType to the struct's StructType.
    WebGpuExtendedFeatures.HostMappedPointer / Unorm16TextureFormats /
        Unorm16Filterable            FeatureName values: ask with
        AdapterHasFeature, request them in the DeviceDescriptor
    BufferHostMappedPointer { Pointer, DisposeCallback, Userdata }
        in BufferDescriptor: a buffer over your own memory; needs
        WebGpuExtendedFeatures.HostMappedPointer; pointer and size aligned to
        HostMappedPointerAlignment. DisposeCallback comes once, when the engine
        no longer uses the memory. When the buffer cannot be made it never
        comes (the device reports an error): the memory is still yours
    HostMappedPointerLimits { HostMappedPointerAlignment }
        in Limits, for AdapterGetLimits / DeviceGetLimits
    ShaderModuleSPIRVOptionsDescriptor { AllowNonUniformDerivatives }
        no effect: SPIR-V is refused (SHADERS IN SPIR-V)
    SurfaceDescriptorFromWindowsWinUISwapChainPanel { SwapChainPanel }
        in SurfaceDescriptor (WINDOW SURFACES)

WEBGPU: WHAT IS NOT HERE
------------------------
  SPIR-V shaders are refused: see SHADERS IN SPIR-V. The border color of a
  sampler (SamplerDescriptorExtras) is accepted and ignored; the only sign is a
  warning to the log callback.
  Not available on this implementation, at the C# and the native level:
  GLSL shader source (ShaderSourceGLSL, ShaderDefine); pipeline-statistics
  queries; GenerateReport and its report structs; adopting a native device
  (CodebrixInstanceAdopt*Device, VulkanAdoptRequirements, adopt descriptors);
  polygon mode line/point and conservative rasterisation
  (PrimitiveStateExtras); ShaderF64; ray queries; binding arrays;
  cooperative matrices; CommandEncoderClearTexture; pipeline caches
  (CodebrixPipelineCache and its functions). Instead: WGSL shaders;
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
HarfBuzzSharp's natives beside them, in either order. In C#, one file can
import both drawing namespaces, SkiaSharp and CodeBrix.GraphicsCore.Skia: no
type name is in both (COMPLETE EXAMPLES 7). The HarfBuzz and Lottie types do
have the same names (Buffer, Font, Animation, ...): alias those. Objects never
cross between the two (a GfxImage is not an image of SkiaSharp's); move pixels
as memory or encoded data. Another WebGPU
implementation that exports the same wgpu* names (for example
CodeBrix.WebGpu.Native's native library) is not supported in the same
process.


SHADERS IN SPIR-V: TRANSLATE THEM TO WGSL
=========================================
1. THIS LIBRARY TAKES WGSL. IT REFUSES SPIR-V, on every platform and by every
   way in: a ShaderSourceSPIRV in the chain of a ShaderModuleDescriptor
   (DeviceCreateShaderModule, DeviceCreateShaderModuleTrusted),
   DeviceCreateShaderModuleSpirV, and Graphics3D's CreateShaderFromSpirV and
   CreateShaderFromSpirVPassthrough. It is refused like a shader that does not
   compile: you get a module, the module is in error, and the device reports a
   validation error (to an error scope, or to the uncaptured-error callback;
   Graphics3D throws a ShaderCompilationException) with this text:

     This library does not accept SPIR-V: its shader compiler cannot handle
     every SPIR-V module, and one that it cannot handle would end the process.
     Translate the shader to WGSL with ShaderTranslator.Translate of the
     package CodeBrix.GraphicsCore.Shader.ApacheLicenseForever, and pass the
     WGSL (ShaderSourceWGSL).

   InstanceFeatureName.ShaderSourceSPIRV is never offered; an instance that
   asks for it is created without it.

2. WHY. The shader compiler of the WebGPU implementation does not answer some
   SPIR-V modules with an error, valid modules among them: it ends the
   process, and nothing can catch that. The translator is made so that a
   module it cannot handle comes back as a result you can look at.

3. WHAT TO DO.
   a. Add the package to the application:
          dotnet add package CodeBrix.GraphicsCore.Shader.ApacheLicenseForever
      It has its own native library for each desktop platform and needs no GPU.
   b. Translate the module: ShaderTranslator.Translate(words).
   c. Check Success. Translate does not throw for a bad module.
   d. Pass Wgsl to DeviceCreateShaderModule.

    using System;
    using System.IO;
    using System.Runtime.InteropServices;
    using CodeBrix.GraphicsCore.Shader;
    using CodeBrix.GraphicsCore.WebGpu.Native;

    static unsafe class SpirVShaders
    {
        // The WGSL of a SPIR-V file. Do this once: when the application is built, or when it loads the shader.
        public static string ToWgsl(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            if (bytes.Length % 4 != 0) throw new InvalidDataException(path + " is no SPIR-V: it consists of 4-byte words.");
            ShaderTranslationResult result = ShaderTranslator.Translate(MemoryMarshal.Cast<byte, uint>(bytes));
            if (!result.Success) throw new InvalidDataException(path + ": " + result.Status + ": " + result.Message);
            return result.Wgsl;
        }

        // A shader module from WGSL. The caller releases it with ShaderModuleRelease.
        public static ShaderModule CreateModule(Device device, string wgsl)
        {
            using WgpuUtf8String code = new WgpuUtf8String(wgsl);
            ShaderSourceWGSL source = new ShaderSourceWGSL { Code = code.View };
            source.Chain.SType = ShaderSourceWGSL.StructType;
            ShaderModuleDescriptor descriptor = new ShaderModuleDescriptor { NextInChain = &source.Chain };
            return WebGpu.DeviceCreateShaderModule(device, &descriptor);
        }
    }

   In use, on a device of yours:

    string wgsl = SpirVShaders.ToWgsl("shader.spv");
    ShaderModule module = SpirVShaders.CreateModule(device, wgsl);

   With Graphics3D: gpu.CreateShader(SpirVShaders.ToWgsl("shader.spv")).
   Groups, bindings, locations and the names of the entry points stay as they
   were; other names may change.
   Set the options (the second argument, a ShaderTranslationOptions) for what
   your shaders and your device are: AdjustCoordinateSpace for shaders written
   for Vulkan's clip space, where Y points the other way, and Features for the
   optional features the device was created with.

4. WHEN. Once per shader: while you build the application (then ship the WGSL,
   and the application does not need the translator), or when it loads the
   shader. Keep the WGSL: the same module and options always give the same
   text. Do not translate in every frame.

5. LIMITS. Some modules come back as Unsupported because the WGSL would not
   mean the same; Message says what would be lost. AllowLosses = true
   translates them all the same and lists each loss in Warnings: use it only
   when you know that the difference does not matter for that shader. A few
   cases are translated wrongly WITHOUT A WORD. They are listed in the guide
   of that package, section LOSSES, under "NOT FOUND, and translated wrongly
   without a word". Read that list before you translate shaders you did not
   write, and compare the picture.

6. WHEN THE TRANSLATOR REFUSES A MODULE, read Status and Message, then change
   the shader, not the options. The usual reasons, from that guide's COMMON
   PITFALLS TO AVOID: a combined image-sampler (GLSL's sampler2D) ends as
   InvalidInput - compile the shader with a separate texture and sampler; push
   constants end as ValidationFailed - use a uniform buffer; a point size
   written in the vertex shader (gl_PointSize) ends as Unsupported - remove
   it. When you have the source, writing the shader in WGSL is the surest way.
   The bytes of a .spv file have to be in this machine's order.


WINDOW SURFACES: WHAT TO EXPECT
===============================
GETTING THE NEXT TEXTURE
------------------------
WebGpu.SurfaceGetCurrentTexture waits until the window system has a buffer for
the window. A window system may hold the buffers back for as long as nobody can
see the window: it is hidden, minimised or covered, or the display is off. It
depends on the window system whether it does; many go on giving buffers.

  Linux (Vulkan)       the call gives up after ONE SECOND: Status is Timeout and
                       Texture is null
  macOS (Metal)        the same, after about a second; that limit is Metal's own
  Windows (Direct3D)   never Timeout: the call waits only for the GPU to finish
                       an earlier frame of yours

Timeout means: NO FRAME THIS TIME. Nothing is wrong.
  DO      draw nothing, do not call SurfacePresent, leave the surface as it is,
          and try again at the next frame.
  DO NOT  configure or create the surface again, treat it as an error or as a
          lost device, or call again at once in a loop that does nothing else.

What it costs: each attempt can hold the calling thread for the whole second.
On the thread that runs the window, the application then reacts to nothing
during that time. So do not ask for frames while the window is hidden or
minimised (the toolkit says when), or draw on another thread.

Every status:

    // Returns the texture to draw into, or null when there is no frame this time. Release it after SurfacePresent.
    static unsafe Texture NextTexture(Surface surface, SurfaceConfiguration* configuration)
    {
        SurfaceTexture frame = default;
        WebGpu.SurfaceGetCurrentTexture(surface, &frame);
        switch (frame.Status)
        {
            case SurfaceGetCurrentTextureStatus.SuccessOptimal:
            case SurfaceGetCurrentTextureStatus.SuccessSuboptimal:  // good; configure when it suits you
                return frame.Texture;
            case SurfaceGetCurrentTextureStatus.Timeout:            // no buffer: try at the next frame
                return Texture.Null;
            case SurfaceGetCurrentTextureStatus.Outdated:           // the window changed: set its size, configure
                WebGpu.SurfaceConfigure(surface, configuration);
                return Texture.Null;
            case SurfaceGetCurrentTextureStatus.Lost:               // configure; if that does not help, create a
                WebGpu.SurfaceConfigure(surface, configuration);    // new surface from the window
                return Texture.Null;
            default:                                                // Error: not configured, for example; the
                return Texture.Null;                                // device's error says what is wrong
        }
    }

Graphics3D does this for you: WindowSurface.TryAcquire answers Skipped for a
Timeout and leaves the surface alone. It waits in the same way.

CONFIGURING A WINDOW ON LINUX
-----------------------------
Do not configure a window's surface while another thread makes a GraphicsContext
or asks for an adapter: a fault in the system's Vulkan loader can then end the
process.

A SURFACE ON A SWAPCHAINPANEL (WinUI, Windows only)
---------------------------------------------------
For the panel of the Windows App SDK (Microsoft.UI.Xaml.Controls.
SwapChainPanel), not for the one of UWP (Windows.UI.Xaml).

Two structs do it, and they mean the same:
    SurfaceDescriptorFromWindowsWinUISwapChainPanel { SwapChainPanel }
        the engine's own; use this one in new code
    SurfaceSourceSwapChainPanel { PanelNative }
        the one of the wgpu-native API, for code that has it already

  * THE POINTER is a COM interface pointer of the panel: its IUnknown, its
    ISwapChainPanelNative or any other. The engine asks it for
    ISwapChainPanelNative (of microsoft.ui.xaml.media.dxinterop.h) itself.
  * WHO KEEPS THE PANEL. The surface takes a reference of its own and gives it
    back when it is released. You still release the pointer you got.
  * THE THREAD. SurfaceConfigure calls the panel (SetSwapChain) on the thread
    you call it on. WinUI objects belong to the thread of their window:
    configure the surface there.
  * NOT PROVIDED: no control, no XAML code, no help with sizes or scaling. The
    application owns the panel and tells the surface its size in PIXELS, at the
    start and after each change of the panel's size or scale (the panel's size
    times CompositionScaleX / CompositionScaleY). Nothing scales the picture
    back for the display's scale: that is the application's to arrange.
  * A NULL POINTER is refused: InstanceCreateSurface returns a surface in error
    and the log callback gets "SwapChainPanel is nullptr.". A COM object that is
    no such panel is accepted there and refused by SurfaceConfigure: the device
    reports an error, and may be lost by it. A pointer that is no COM object
    ends the process, like any wrong pointer.
  * ON OTHER PLATFORMS InstanceCreateSurface returns a surface in error, and
    the log callback gets "Unsupported sType".

    // panel: a Microsoft.UI.Xaml.Controls.SwapChainPanel; on the thread of its window
    IntPtr pointer = ((WinRT.IWinRTObject)panel).NativeObject.ThisPtr;      // borrowed from the panel
    SurfaceDescriptorFromWindowsWinUISwapChainPanel source = new SurfaceDescriptorFromWindowsWinUISwapChainPanel { SwapChainPanel = (void*)pointer };
    source.Chain.SType = SurfaceDescriptorFromWindowsWinUISwapChainPanel.StructType;
    SurfaceDescriptor descriptor = new SurfaceDescriptor { NextInChain = &source.Chain };
    Surface surface = WebGpu.InstanceCreateSurface(instance, &descriptor);
    SurfaceConfiguration configuration = new SurfaceConfiguration
    {
        Device = device, Format = TextureFormat.BGRA8Unorm, Usage = TextureUsage.RenderAttachment,
        Width = (uint)(panel.ActualWidth * panel.CompositionScaleX), Height = (uint)(panel.ActualHeight * panel.CompositionScaleY),
        PresentMode = PresentMode.Fifo, AlphaMode = CompositeAlphaMode.Auto,
    };
    WebGpu.SurfaceConfigure(surface, &configuration);


COMPLETE EXAMPLES
=================
1. CPU drawing, text, PNG out
-----------------------------
    using System.IO;
    using CodeBrix.GraphicsCore.Skia;

    using GfxSurface surface = GfxSurface.Create(new GfxImageInfo(400, 200));
    GfxCanvas canvas = surface.Canvas;
    canvas.Clear(GfxColors.White);

    using GfxPaint fill = new GfxPaint { IsAntialias = true };
    fill.Shader = GfxShader.CreateLinearGradient(
        new GfxPoint(0, 0), new GfxPoint(400, 0),
        new[] { GfxColors.DeepSkyBlue, GfxColors.MediumPurple }, GfxShaderTileMode.Clamp);
    canvas.DrawRoundRect(new GfxRect(20, 20, 380, 180), 24, 24, fill);

    using GfxTypeface typeface = GfxTypeface.FromFile("Roboto-Regular.ttf");
    using GfxFont font = new GfxFont(typeface, 48);
    using GfxPaint text = new GfxPaint { IsAntialias = true, Color = GfxColors.White };
    canvas.DrawText("Hello, GPU", 200, 118, GfxTextAlign.Center, font, text);

    using GfxImage image = surface.Snapshot();
    using GfxData png = image.Encode(GfxEncodedImageFormat.Png, 100);
    File.WriteAllBytes("hello.png", png.ToArray());

2. Text shaping and a Lottie animation
--------------------------------------
    using System;
    using System.IO;
    using CodeBrix.GraphicsCore.HarfBuzz;
    using CodeBrix.GraphicsCore.Skia;
    using CodeBrix.GraphicsCore.Skottie;

    // Text shaping: ligatures, kerning and complex scripts through the HarfBuzz shaper.
    using GfxTypeface typeface = GfxTypeface.FromFile("Roboto-Regular.ttf");
    using GfxFont font = new GfxFont(typeface, 40);
    using GfxShaper shaper = new GfxShaper(typeface);
    GfxShaper.Result shaped = shaper.Shape("office affinity", font);
    Console.WriteLine(shaped.Codepoints.Length + " glyphs, " + shaped.Width + " px wide");

    using GfxSurface surface = GfxSurface.Create(new GfxImageInfo(640, 360));
    GfxCanvas canvas = surface.Canvas;
    canvas.Clear(GfxColors.White);
    using (GfxPaint ink = new GfxPaint { IsAntialias = true, Color = GfxColors.Black })
    {
        canvas.DrawShapedText(shaper, "office affinity", 20, 50, GfxTextAlign.Left, font, ink);
    }

    // Vector animation: a Lottie (Bodymovin) JSON file, rendered at 1.5 seconds.
    if (Animation.TryCreate("animation.json", out Animation animation))
    {
        using (animation)
        {
            animation.SeekFrameTime(TimeSpan.FromSeconds(1.5));
            animation.Render(canvas, new GfxRect(20, 70, 620, 350));
            Console.WriteLine("animation: " + animation.Duration + " at " + animation.Fps + " fps");
        }
    }

    using GfxImage image = surface.Snapshot();
    using GfxData png = image.Encode(GfxEncodedImageFormat.Png, 100);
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
    using GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext
    {
        Instance = gpu.Instance.Handle,
        Device = gpu.Device.Handle,
        Queue = gpu.Queue.Handle,
    };
    using GfxGpuContext graphite = GfxGpuContext.CreateWebGpu(backend);
    using GfxGpuRecorder recorder = graphite.CreateRecorder();

    // A WebGPU texture, wrapped as a drawing surface.
    using GpuTexture texture = gpu.CreateRenderTexture(512, 512, TextureFormat.RGBA8Unorm, "skia");
    using GfxGpuBackendTexture backendTexture = GfxGpuBackendTexture.CreateWebGpu(texture.Handle.Handle);
    using GfxSurface surface = GfxSurface.Create(recorder, backendTexture, GfxColorType.Rgba8888);

    // Draw as usual, then hand the recording to the GPU.
    surface.Canvas.Clear(GfxColors.White);
    using (GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.OrangeRed })
    {
        surface.Canvas.DrawCircle(256, 256, 180, paint);
    }

    using (GfxGpuRecording recording = recorder.Snap())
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

        using (GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext
            { Instance = gpu.Instance.Handle, Device = gpu.Device.Handle, Queue = gpu.Queue.Handle })
        using (GfxGpuContext graphite = GfxGpuContext.CreateWebGpu(backend))
        using (GfxGpuRecorder recorder = graphite.CreateRecorder())
        {
            GfxImageInfo info = new GfxImageInfo(256, 256, GfxColorType.Rgba8888, GfxAlphaType.Premul);
            using GfxSurface surface = GfxSurface.Create(recorder, info);  // a GPU texture Graphite owns
            surface.Canvas.Clear(GfxColors.White);
            using (GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.SeaGreen })
            {
                surface.Canvas.DrawCircle(128, 128, 100, paint);
            }

            using (GfxGpuRecording recording = recorder.Snap())
            {
                graphite.InsertRecording(recording);
            }

            byte[] pixels = null;
            graphite.RequestReadPixels(surface, info, new GfxRectI(0, 0, 256, 256), result =>
            {
                if (result != null) pixels = result.GetPlaneData(0).ToArray();
            });
            graphite.Submit(new GfxGpuSubmitInfo { Sync = true });       // waits; the callback has run

            using GfxImage image = GfxImage.FromPixelCopy(info, pixels);
            using GfxData png = image.Encode(GfxEncodedImageFormat.Png, 100);
            File.WriteAllBytes("circle.png", png.ToArray());
        }
    }

6. An SDL3 window: WebGPU surface from X11 / Wayland handles, Graphite
   drawing straight into the window's texture
----------------------------------------------------------------------
(CodeBrix.Sdl3 comes with the platform package. A library that uses it adds
CodeBrix.Sdl3.ZlibLicenseForever itself.)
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
        using GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext
            { Instance = instance.Handle, Device = device.Handle, Queue = queue.Handle };
        using GfxGpuContext graphite = GfxGpuContext.CreateWebGpu(backend);
        using GfxGpuRecorder recorder = graphite.CreateRecorder();
        using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.Gold };
        GfxColorType colorType = format == TextureFormat.BGRA8Unorm ? GfxColorType.Bgra8888 : GfxColorType.Rgba8888;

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

            using (GfxGpuBackendTexture target = GfxGpuBackendTexture.CreateWebGpu(frame.Texture.Handle))
            using (GfxSurface canvasSurface = GfxSurface.Create(recorder, target, colorType))
            {
                canvasSurface.Canvas.Clear(GfxColors.MidnightBlue);
                canvasSurface.Canvas.DrawCircle(width / 2f, height / 2f, (SDL_GetTicks() - start) % 1000 / 5f, paint);
                using GfxGpuRecording recording = recorder.Snap();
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
    using CodeBrix.GraphicsCore.Skia;
    using Ss = SkiaSharp;

    // Both libraries in one file. "using SkiaSharp;" would do as well: the alias only shows which is which.
    using (GfxSurface ours = GfxSurface.Create(new GfxImageInfo(64, 64)))
    using (Ss.SKSurface theirs = Ss.SKSurface.Create(new Ss.SKImageInfo(64, 64)))
    {
        ours.Canvas.Clear(GfxColors.Red);
        theirs.Canvas.Clear(Ss.SKColors.Blue);

        // Pixels cross between them as plain memory (here: through encoded PNG data).
        using GfxImage image = ours.Snapshot();
        using GfxData png = image.Encode(GfxEncodedImageFormat.Png, 100);
        using Ss.SKImage copy = Ss.SKImage.FromEncodedData(png.ToArray());
        theirs.Canvas.DrawImage(copy, 0, 0, Ss.SKSamplingOptions.Default);
        Console.WriteLine(GfxSkiaVersion.Native + " / " + Ss.SkiaSharpVersion.Native);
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
    Console.WriteLine("Native library: " + GfxSkiaVersion.Native);

(Pin real versions instead of "*" in anything you keep, the same version for
both: they come from the same build and are published together. Add a platform
package for every other platform the application runs on. A class library
references only CodeBrix.GraphicsCore.ApacheLicenseForever.)


PERFORMANCE TIPS
================
  * Keep one GfxGpuContext and one GfxGpuRecorder per device for the
    application's lifetime; create surfaces over textures once and reuse
    them (recreate on resize only).
  * Snap, insert and submit once per frame, not per draw call.
  * Raster images need an image provider. A recorder made with plain
    CreateRecorder() has none, and Graphite then DROPS every raster GfxImage
    drawn on its surfaces (logged "Couldn't convert SkImage to a
    Graphite-backed representation"). Create the recorder with one - with
    GfxGpuImageCache each image is uploaded once and reused:
        using var cache = new GfxGpuImageCache();
        using var recorder = graphite.CreateRecorder(-1, cache.FindOrCreate);
    or upload per draw: graphite.CreateRecorder(-1, (r, image, mipmapped) =>
    image.ToTextureImage(r, mipmapped)). Images you upload yourself with
    GfxImage.ToTextureImage(recorder) draw with any recorder.
    A callback of your own must not keep the image it is given: that image
    may be valid only during the call, and using it later then throws an
    ObjectDisposedException. Key your own bookkeeping by image.UniqueId. The
    image the callback returns is handed over to Skia (its GfxImage is
    disposed), so keep uploaded images in a GfxGpuImageCache.
  * Graphite read-back (RequestReadPixels) is asynchronous: request it AFTER
    InsertRecording (a request made before the insert reads the surface
    without that drawing), keep going, and pick up the result with
    CheckAsyncWorkCompletion; Submit with Sync = true waits for the GPU.
  * Cache GfxTypeface / GfxFont / GfxShaper objects; shaping a string again is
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
    fails at the first native call. Add it to the application (a library does
    not need one), and call GraphicsCoreNativeLibraries.EnsureAvailable() at
    start-up.
  * A PLATFORM PACKAGE OF ANOTHER VERSION than CodeBrix.GraphicsCore. When the
    two do not work together, the first native call says so and names both
    versions. Use one version for all CodeBrix.GraphicsCore packages.
  * EXPECTING CodeBrix.Sdl3 FROM THIS PACKAGE. It comes with the platform
    packages. A library that opens windows references
    CodeBrix.Sdl3.ZlibLicenseForever itself.
  * AN sRGB TEXTURE FOR GRAPHITE. GfxGpuBackendTexture.CreateWebGpu over a
    BGRA8UnormSrgb / RGBA8UnormSrgb texture makes GfxSurface.Create return
    null. Configure the window surface (or create the texture) with
    BGRA8Unorm / RGBA8Unorm and match the GfxColorType.
  * DRAWING WITHOUT SUBMITTING. Nothing reaches the GPU until
    recorder.Snap() -> graphite.InsertRecording(...) -> graphite.Submit().
    GfxCanvas.Flush / GfxSurface.Flush do nothing.
  * DRAWING WITH GRAPHITE INSIDE AN OPEN WEBGPU PASS on the same texture.
    Close the pass (EndWebGpuPass / submit your encoder) first; work on the
    queue runs in submission order.
  * DISPOSING THE DEVICE BEFORE GRAPHITE. Dispose surfaces, backend
    textures, the recorder and the context before releasing the WebGPU
    device (C# `using` declarations dispose in reverse order - declare the
    device first).
  * CURVES EXACTLY 1 WIDE, DRAWN BY THE GPU WITH ONE SAMPLE. In a context made
    with GfxGpuContextOptions.InternalMultisampleCount = 1 such a curve has
    gaps. Draw it 1.01 wide, or leave the option alone (the default is 4).
  * NAME CLASHES: Buffer (System, HarfBuzz, WebGPU), Font / Face (HarfBuzz),
    WebGpu (namespace vs class inside CodeBrix.GraphicsCore.*). Alias them.
  * OBSOLETE WARNINGS after switching: the SkiaSharp members that warn
    (DrawImage without GfxSamplingOptions, DrawShapedText without
    GfxTextAlign, ...) warn here too - use the overload the message names.
  * NOT CALLING CodeBrixWebGpuNative.EnsureLoaded. Imports work without it,
    but only EnsureLoaded checks the contract version and struct layouts.
  * PASSING SPIR-V. DeviceCreateShaderModule and DeviceCreateShaderModuleSpirV
    refuse it with a validation error. Translate it once to WGSL with
    CodeBrix.GraphicsCore.Shader: SHADERS IN SPIR-V.
  * TREATING Timeout AS A FAILURE. SurfaceGetCurrentTexture gives this status,
    and no texture, when the window system holds the window's buffers back.
    Skip the frame: no drawing, no SurfacePresent, no new surface. The call may
    have waited for a second, so do not draw a hidden window on the thread that
    runs it: WINDOW SURFACES.
  * A SWAPCHAINPANEL FROM THE WRONG FRAMEWORK OR THREAD. It has to be the panel
    of the Windows App SDK, and SurfaceConfigure has to run on the thread of its
    window. The application sets the size in pixels: WINDOW SURFACES.
  * No uncaptured-error callback on a device you request: errors that no
    scope catches are then only logged (see ERRORS). Always set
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


WHAT THIS PACKAGE DOES NOT DO
=============================
  * No Ganesh GPU backend and no GR* types - Graphite on WebGPU is the GPU
    path (see "What is not in the drawing API").
  * No views or UI controls (no SkiaSharp.Views counterpart) and no window
    or event loop of its own - CodeBrix.Sdl3 (it comes with the platform
    packages) opens windows.
  * No RAW / DNG image decoding (nor in SkiaSharp); no XPS documents
    outside Windows.
  * Native libraries only for the platforms listed under INSTALLATION:
    GetPlatformPackageId returns null for a runtime identifier without a
    platform package (for example 32-bit systems and Linux with musl).
  * The native-handle interop functions each work on their own platform
    only: wgpuCodebrixDeviceGetVulkanInfo / TextureGetVulkanInfo on Linux,
    wgpuCodebrixDeviceGetD3d12Info / TextureGetD3d12Info on Windows,
    wgpuDeviceGetNativeMetalDevice / QueueGetNativeMetalCommandQueue /
    TextureGetNativeMetalTexture on macOS; elsewhere they report "not
    available".
  * No Vulkan or Metal Graphite contexts (CreateVulkan / CreateMetal return
    null) - only CreateWebGpu.
  * The WebGPU features listed under "WebGPU: what is not here" (GLSL,
    pipeline statistics, device adoption, pipeline caches, ...).
  * No SPIR-V shaders: translate them to WGSL (SHADERS IN SPIR-V).
  * No waiting without end for a window that nobody sees: on Linux and macOS
    SurfaceGetCurrentTexture gives up after a second with the status Timeout
    (WINDOW SURFACES).
  * No WinUI control and no XAML integration. A surface can be made on a
    SwapChainPanel of the application; its size and scaling are the
    application's (WINDOW SURFACES).
  * No object model over WebGPU (no IDisposable wrappers, no renderers) -
    that is CodeBrix.GraphicsCore.Graphics3D.
  * No coexistence with a second WebGPU implementation exporting the same
    wgpu* names in one process.


WORKING EXAMPLES ON GITHUB
==========================
  Native libraries and the platform package:
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Tests/GraphicsCoreNativeLibrariesTests.cs
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Tests/LinuxX64RuntimeTests.cs
  Drawing (one test file per type - GfxCanvasTests, GfxPaintTests, GfxPathTests,
  GfxShaderTests, GfxImageTests, GfxBitmapTests, GfxSurfaceTests, GfxCodecTests,
  GfxFontTests, GfxTypefaceTests, GfxTextBlobTests, GfxRuntimeEffectTests,
  GfxMeshTests, GfxDocumentTests, ...):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Tests/Skia
  Text shaping (GfxShaperTests in Skia/, the HarfBuzz object model in
  HarfBuzz/):
    https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/tests/CodeBrix.GraphicsCore.Tests/Skia/GfxShaperTests.cs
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
  CPU surface     GfxSurface.Create(new GfxImageInfo(w, h))
  Graphite        new GfxWebGpuBackendContext { Instance, Device,
                  Queue } -> GfxGpuContext.CreateWebGpu(b)
                  -> context.CreateRecorder()
  GPU surface     GfxSurface.Create(recorder, new GfxImageInfo(w, h))
                  GfxSurface.Create(recorder,
                      GfxGpuBackendTexture.CreateWebGpu(texture.Handle),
                      GfxColorType.Rgba8888)           (non-sRGB texture)
  Per frame       draw -> recorder.Snap() -> context.InsertRecording(r)
                  -> context.Submit()
  Read back       context.RequestReadPixels(surface, info, rect, callback);
                  context.Submit(new GfxGpuSubmitInfo { Sync = true })
  GPU image       image.ToTextureImage(recorder)
  Shape text      new GfxShaper(typeface).Shape(text, font);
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
                  WinUI: SurfaceDescriptorFromWindowsWinUISwapChainPanel
  Next texture    WebGpu.SurfaceGetCurrentTexture(surface, &frame); Success* ->
                  draw, present, release; Timeout -> skip this frame, change
                  nothing; Outdated / Lost -> SurfaceConfigure
  Shaders         WGSL. SPIR-V: ShaderTranslator.Translate(words).Wgsl from
                  CodeBrix.GraphicsCore.Shader.ApacheLicenseForever first
  SDL handles     SDL_GetWindowProperties(window) + SDL_PROP_WINDOW_X11_* /
                  SDL_PROP_WINDOW_WAYLAND_* / SDL_PROP_WINDOW_WIN32_*
                  properties; macOS: SDL_WINDOW_METAL + SDL_Metal_CreateView
                  + SDL_Metal_GetLayer
  Packages        library: CodeBrix.GraphicsCore.ApacheLicenseForever;
                  application: also one platform package per platform
  From SkiaSharp  SKCanvas -> GfxCanvas, SKPaint -> GfxPaint, ...;
                  SKGraphiteContext -> GfxGpuContext
  Namespaces      SkiaSharp -> CodeBrix.GraphicsCore.Skia;
                  HarfBuzzSharp, SkiaSharp.HarfBuzz -> CodeBrix.GraphicsCore.HarfBuzz;
                  SkiaSharp.Skottie -> CodeBrix.GraphicsCore.Skottie
  Target          .NET 10 or later; natives for linux-x64/arm64/riscv64,
                  osx-arm64/x64, win-x64/arm64 (one platform package each)
  License         Apache-2.0 AND BSD-3-Clause


================================================================================
END OF AGENT-README
================================================================================
