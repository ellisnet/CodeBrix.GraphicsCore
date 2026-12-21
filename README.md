# CodeBrix.GraphicsCore

A GPU graphics stack for .NET: 2D drawing with an API that matches SkiaSharp's, rendered on the GPU by the Graphite renderer or on the CPU, text shaping, vector animation and a WebGPU API - all on one GPU device, in a window provided by CodeBrix.Sdl3.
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

The package pulls in `CodeBrix.Sdl3.ZlibLicenseForever` (windows, input and the rest of SDL3) automatically.

The native libraries are not in this package. An application adds the platform package for each platform it runs on itself:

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

Without the matching package the project still compiles, and the first call into a native library fails with a `GraphicsCoreNativeLibraryException` that names the package to add. `GraphicsCoreNativeLibraries.EnsureAvailable()` makes that check at start-up.

SVG loading and rendering on this library is the companion package `CodeBrix.GraphicsCore.Svg.ApacheLicenseForever` (CodeBrix.SkiaSvg moved onto CodeBrix.GraphicsCore - see its [README](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/src/CodeBrix.GraphicsCore.Svg/README.md)).

## CodeBrix.GraphicsCore supports:

* **2D drawing** - the full canvas API: paths and path effects, linear / radial / sweep / conical gradients and other shaders, image filters, colour filters and blenders, runtime shader effects, clipping, regions, pictures, meshes, vertices and atlases
* **GPU rendering with Graphite** - a drawing surface over any WebGPU texture (or a texture Graphite creates), recordings submitted to the WebGPU device's queue, images uploaded to the GPU, asynchronous pixel read-back
* **CPU rendering** - raster surfaces and bitmaps in every common colour type, colour spaces and colour management
* **Images** - decoding PNG, JPEG, WebP, GIF (animated too), BMP, ICO and WBMP; encoding PNG, JPEG and WebP
* **Documents** - PDF documents and an SVG canvas
* **Text** - fonts from files, streams or the system's font configuration; variable and colour fonts; text blobs and glyph runs
* **Text shaping** - the HarfBuzz API (buffers, faces, fonts, features, scripts) and `SKShaper` / `DrawShapedText` for ligatures, kerning and complex scripts
* **Vector animation** - Lottie animations: loading, seeking and rendering, with a scene graph and resource providers
* **WebGPU** - the complete WebGPU C API as a thin, unmarshalled .NET binding, plus device polling, submission indices, logging, native-handle interop (Vulkan on Linux, Direct3D 12 on Windows, Metal on macOS), fault listeners and contracts for sharing one device and one texture between libraries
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
```

### Draw on the GPU with Graphite, on a WebGPU texture

Here the GPU device comes from the CodeBrix.GraphicsCore.Graphics3D package; any WebGPU device created through `CodeBrix.GraphicsCore.WebGpu.Native` works the same way.

```csharp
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
```

## Coming from SkiaSharp

The drawing API is SkiaSharp's - the same type and member names - so switching is a namespace change. Apply these three find-and-replace steps to your C# files, in this order, matching whole words only:

1. `SkiaSharp.Skottie` -> `CodeBrix.GraphicsCore.Skottie`
2. `SkiaSharp.HarfBuzz` -> `CodeBrix.GraphicsCore.HarfBuzz`, then `HarfBuzzSharp` -> `CodeBrix.GraphicsCore.HarfBuzz`
3. `SkiaSharp` -> `CodeBrix.GraphicsCore.Skia` (this also covers `SkiaSharp.SceneGraph` and `SkiaSharp.Resources`; type names such as `SkiaSharpVersion` keep their names)

Then swap the packages: remove `SkiaSharp`, `HarfBuzzSharp`, `SkiaSharp.HarfBuzz`, `SkiaSharp.Skottie`, `SkiaSharp.SceneGraph`, `SkiaSharp.Resources` and their `NativeAssets` packages, and add `CodeBrix.GraphicsCore.ApacheLicenseForever` plus the platform package for each platform the application runs on (for example `CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever`).

The GPU API is the one difference: the Ganesh GPU backend and its `GR*` types (`GRContext`, `GRBackendRenderTarget`, `GRBackendTexture`, ...) and every member that takes them are not included. GPU drawing goes through Graphite instead: `SKGraphiteContext`, `SKGraphiteRecorder` and `SKSurface.Create(recorder, ...)`, on a WebGPU device - see the second sample above. CPU drawing needs no change.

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
