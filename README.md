# CodeBrix.GraphicsCore

A GPU graphics stack for .NET: 2D drawing with an API that matches SkiaSharp's, rendered on the GPU by the Graphite renderer or on the CPU, text shaping, vector animation and a WebGPU API - all on one GPU device.
CodeBrix.GraphicsCore is provided as a .NET 10 library and associated `CodeBrix.GraphicsCore.ApacheLicenseForever` NuGet package.

CodeBrix.GraphicsCore supports applications and assemblies that target Microsoft .NET version 10.0 and later.
Microsoft .NET version 10.0 is a Long-Term Supported (LTS) version of .NET, and was released on Nov 11, 2025; and will be actively supported by Microsoft until Nov 14, 2028.
Please update your C#/.NET code and projects to the latest LTS version of Microsoft .NET.

## Installation

```
dotnet add package CodeBrix.GraphicsCore.ApacheLicenseForever
```

Note that the NuGet package ID and the namespace are different - there is no package named plain `CodeBrix.GraphicsCore`:

* NuGet package ID: `CodeBrix.GraphicsCore.ApacheLicenseForever`
* Assembly and primary namespace: `CodeBrix.GraphicsCore` - i.e. `using CodeBrix.GraphicsCore;`
* Drawing: `using CodeBrix.GraphicsCore.Skia;` - text shaping: `using CodeBrix.GraphicsCore.HarfBuzz;` - vector animation: `using CodeBrix.GraphicsCore.Skottie;` - WebGPU: `using CodeBrix.GraphicsCore.WebGpu.Native;`

XML documentation (IntelliSense) ships alongside the assembly.

This package is platform-neutral and has no dependencies. **A library needs only this package.** An **application** also adds the platform package for each platform it runs on:

| Platform | Package |
|---|---|
| Linux x64 | `CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever` |
| Linux arm64 | `CodeBrix.GraphicsCore.LinuxArm64.ApacheLicenseForever` |
| Linux riscv64 | `CodeBrix.GraphicsCore.LinuxRiscv64.ApacheLicenseForever` |
| macOS arm64 (Apple Silicon) | `CodeBrix.GraphicsCore.MacOSArm64.ApacheLicenseForever` |
| macOS x64 (Intel) | `CodeBrix.GraphicsCore.MacOSX64.ApacheLicenseForever` |
| Windows x64 | `CodeBrix.GraphicsCore.WindowsX64.ApacheLicenseForever` |
| Windows arm64 | `CodeBrix.GraphicsCore.WindowsArm64.ApacheLicenseForever` |

For example, for Linux x64:

```
dotnet add package CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever
```

An application that runs on several platforms adds one platform package for each. On Linux, one package serves both X11 and Wayland.

An Android application adds `CodeBrix.GraphicsCore.Android.ApacheLicenseForever` instead; everything about it is in that package's own README and guide.

A platform package contains the native libraries, the assembly that loads and calls them (`CodeBrix.GraphicsCore.Desktop.dll`), and pulls in `CodeBrix.GraphicsCore.ApacheLicenseForever` and `CodeBrix.Sdl3.ZlibLicenseForever` (windows, input and the rest of SDL3). Use the same version of all CodeBrix.GraphicsCore packages.

Without the matching package the project still compiles, and the first call into a native library fails with a `GraphicsCoreNativeLibraryException` that names the package to add. `GraphicsCoreNativeLibraries.EnsureAvailable()` makes that check at start-up.

SVG loading and rendering on this library is the companion package `CodeBrix.GraphicsCore.Svg.ApacheLicenseForever` (see its [README](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/src/CodeBrix.GraphicsCore.Svg/README.md)).

## CodeBrix.GraphicsCore supports:

* **2D drawing** - the full canvas API: paths and path effects, linear / radial / sweep / conical gradients and other shaders, image filters, colour filters and blenders, runtime shader effects, clipping, regions, pictures, meshes, vertices and atlases
* **GPU rendering with Graphite** - a drawing surface over any WebGPU texture (or a texture Graphite creates), recordings submitted to the WebGPU device's queue, images uploaded to the GPU, asynchronous pixel read-back
* **CPU rendering** - raster surfaces and bitmaps in every common colour type, colour spaces and colour management
* **Images** - decoding PNG, JPEG, WebP, GIF (animated too), BMP, ICO and WBMP; encoding PNG, JPEG and WebP
* **Documents** - PDF documents and an SVG canvas
* **Text** - fonts from files, streams or the system's font configuration; variable and colour fonts; text blobs and glyph runs
* **Text shaping** - the HarfBuzz API (buffers, faces, fonts, features, scripts) and `GfxShaper` / `DrawShapedText` for ligatures, kerning and complex scripts
* **Vector animation** - Lottie animations: loading, seeking and rendering, with a scene graph and resource providers
* **WebGPU** - the WebGPU C API as a thin, unmarshalled .NET binding, with shaders in WGSL (SPIR-V is refused; the package CodeBrix.GraphicsCore.Shader.ApacheLicenseForever translates it to WGSL), plus device polling, submission indices, logging, native-handle interop (Vulkan on Linux, Direct3D 12 on Windows, Metal on macOS), fault listeners and contracts for sharing one device and one texture between libraries
* **Windows** - WebGPU surfaces created from the native handles of an SDL3 window (X11 or Wayland on Linux, Win32 on Windows, a Metal layer on macOS)
* **GPU or CPU** - `WebGpuDevice.Create()` gives a ready WebGPU device in one call. One setting, `WebGpuRenderPath`, chooses where it runs: `GpuAuto` (the default: a GPU, or the operating system's software adapter when there is no GPU), `GpuNoFallback` (a GPU or a clear error) or `Cpu` (the software adapter: WARP on Windows, Mesa's lavapipe on Linux; macOS has none)
* **One GPU device** - Graphite, your own WebGPU code and the CodeBrix.GraphicsCore.Graphics3D package draw on the same device and the same textures, in submission order, with no copies
* **Side by side** - the native libraries use their own file and export names, so an application can also load SkiaSharp in the same process
* **Start-up check** - `GraphicsCoreNativeLibraries` reports which platform package is missing

## Sample Code

### Draw on the CPU and save a PNG

```csharp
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
```

### Draw on the GPU with Graphite, on a WebGPU texture

Here the GPU device comes from the CodeBrix.GraphicsCore.Graphics3D package; any WebGPU device created through `CodeBrix.GraphicsCore.WebGpu.Native` works the same way.

```csharp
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
```

## Coming from SkiaSharp

The drawing API is SkiaSharp's, with other namespaces and other type names, so that both libraries can be used in one file. Members, overloads and defaults are the same. Apply these steps to your C# files, matching whole words only:

1. Namespaces, in this order:

   ```
   SkiaSharp.Skottie    -> CodeBrix.GraphicsCore.Skottie
   SkiaSharp.HarfBuzz   -> CodeBrix.GraphicsCore.HarfBuzz
   HarfBuzzSharp        -> CodeBrix.GraphicsCore.HarfBuzz
   SkiaSharp            -> CodeBrix.GraphicsCore.Skia
   ```

2. Type names, and `SK` inside method names:

   ```
   SKGraphite...        -> GfxGpu...          SKGraphiteContext -> GfxGpuContext
   SkiaSharpVersion     -> GfxSkiaVersion
   SK...                -> Gfx...             SKCanvas -> GfxCanvas
   Skia...              -> GfxSkia...         SkiaExtensions -> GfxSkiaExtensions
   ...SK...()           -> ...Gfx...()        ToSKColor() -> ToGfxColor()
   ```

   Types without the prefix, such as Lottie's `Animation` and HarfBuzz's `Buffer`, keep their names. In the Graphite types, "Dawn" became "WebGpu" (`CreateWebGpu`); `AGENT-README.txt` has the complete rules.

3. Packages: remove `SkiaSharp`, `HarfBuzzSharp`, `SkiaSharp.HarfBuzz`, `SkiaSharp.Skottie`, `SkiaSharp.SceneGraph`, `SkiaSharp.Resources` and their `NativeAssets` packages, and add `CodeBrix.GraphicsCore.ApacheLicenseForever` - and in an application the platform package for each platform it runs on.

The GPU API is different: the Ganesh GPU backend and its `GR*` types (`GRContext`, `GRBackendRenderTarget`, `GRBackendTexture`, ...) and every member that takes them are not included. GPU drawing goes through Graphite instead: `GfxGpuContext`, `GfxGpuRecorder` and `GfxSurface.Create(recorder, ...)`, on a WebGPU device - see the second sample above. CPU drawing needs no change.

## Documentation

The NuGet package includes `AGENT-README.txt`, a complete API reference and usage guide written for AI coding agents - point your agent at that file when it is writing code against this library.

Additional sample code and usage examples are available in the `CodeBrix.GraphicsCore.Tests` project:
https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/tests/CodeBrix.GraphicsCore.Tests

and in the `GraphicsCoreDemo` sample application (an SDL3 window with Graphite and 3D drawing on one GPU device):
https://github.com/ellisnet/CodeBrix.GraphicsCore/tree/main/samples/GraphicsCoreDemo

## License

CodeBrix.GraphicsCore is licensed under the Apache License 2.0 - see the
[LICENSE](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/LICENSE) file.

For licensing and provenance information about the open source code included in
this package, see [THIRD-PARTY-NOTICES.txt](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/THIRD-PARTY-NOTICES.txt).
