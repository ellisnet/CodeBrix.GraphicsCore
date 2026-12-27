# CodeBrix.GraphicsCore.Android

The Android platform package of [CodeBrix.GraphicsCore](https://github.com/ellisnet/CodeBrix.GraphicsCore), a graphics stack for .NET: 2D drawing on the CPU or the GPU, text shaping, vector animation and a WebGPU API - all on one GPU device. With this package, code written against CodeBrix.GraphicsCore runs on Android unchanged.
CodeBrix.GraphicsCore.Android is provided as a .NET for Android library and associated `CodeBrix.GraphicsCore.Android.ApacheLicenseForever` NuGet package.

CodeBrix.GraphicsCore.Android supports Android applications that target `net11.0-android37.1` and later, running on Android 13 (API 33) and later, on ARM64 (`arm64-v8a`) and x64 (`x86_64`).

## Installation

Add this package to your **Android application**:

```
dotnet add package CodeBrix.GraphicsCore.Android.ApacheLicenseForever
```

It pulls in the following automatically; no version pinning is needed in the consuming project:

* `CodeBrix.GraphicsCore.ApacheLicenseForever` - all types and the API. All CodeBrix.GraphicsCore packages are published together at the same version; always use the same version of all of them.
* `SkiaSharp` and `SkiaSharp.Skottie` - 2D drawing and Lottie animations
* `HarfBuzzSharp` - text shaping
* `CodeBrix.WebGpu.Native.MitLicenseForever` - the WebGPU engine

These four bring the Android native libraries; this package has none of its own.

A `net10.0` library shared between desktop and Android applications references only `CodeBrix.GraphicsCore.ApacheLicenseForever`. So do the companion packages `CodeBrix.GraphicsCore.Svg.ApacheLicenseForever` (SVG) and `CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever` (2D and 3D rendering on WebGPU), which work on Android too. The Android application adds this package.

There is nothing to set up in code: CodeBrix.GraphicsCore finds this package by itself, also in a trimmed application. Without it, the first drawing call fails with a `GraphicsCoreNativeLibraryException` that names the package to add.

## Sample Code

### Draw on the CPU and show the picture

The code is the same as on every other platform, up to the last step, where the pixels go into an Android bitmap:

```csharp
using Android.Graphics;
using Android.Widget;
using CodeBrix.GraphicsCore.Skia;

GfxImageInfo info = new GfxImageInfo(400, 200, GfxColorType.Rgba8888, GfxAlphaType.Premul);
using GfxSurface surface = GfxSurface.Create(info);
surface.Canvas.Clear(GfxColors.White);
using GfxPaint paint = new GfxPaint { IsAntialias = true, Color = GfxColors.OrangeRed };
surface.Canvas.DrawCircle(200, 100, 80, paint);

// Bitmap.Config.Argb8888 has the byte order of GfxColorType.Rgba8888.
Bitmap bitmap = Bitmap.CreateBitmap(info.Width, info.Height, Bitmap.Config.Argb8888);
IntPtr pixels = bitmap.LockPixels();
surface.ReadPixels(info, pixels, bitmap.RowBytes, 0, 0);
bitmap.UnlockPixels();
imageView.SetImageBitmap(bitmap);
```

### Draw with the GPU

Skia draws with its Graphite renderer on a WebGPU device, into a WebGPU texture:

```csharp
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;

using WebGpuDevice device = WebGpuDevice.Create();
using GfxWebGpuBackendContext backend = new GfxWebGpuBackendContext
{
    Instance = device.Instance.Handle, Device = device.Device.Handle, Queue = device.Queue.Handle,
};
using GfxGpuContext context = GfxGpuContext.CreateWebGpu(backend);
using GfxGpuRecorder recorder = context.CreateRecorder();
```

`AGENT-README.txt` in the package has a complete view that draws this way, one picture for each frame of the display.

## What is different on Android

Drawing, text, images, documents, animations and WebGPU have the same API and give the same pictures as on the desktop. The exceptions - which textures Skia can draw into or sample, how to present, dates in PDF files, the parts of the WebGPU API that this engine does not have - are listed in `AGENT-README.txt`, each with what to do instead.

## Documentation

The NuGet package includes `AGENT-README.txt`, a guide to the Android specifics written for AI coding agents. The API itself is documented in the `AGENT-README.txt` of `CodeBrix.GraphicsCore.ApacheLicenseForever`:
https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/AGENT-README.txt

## License

CodeBrix.GraphicsCore.Android is licensed under the Apache License 2.0 - see the
[LICENSE](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/LICENSE) file.

For licensing and provenance information about the open source code included in
this package, see `THIRD-PARTY-NOTICES.txt` in the package, or
[on GitHub](https://github.com/ellisnet/CodeBrix.GraphicsCore/blob/main/src/CodeBrix.GraphicsCore.Android/THIRD-PARTY-NOTICES.txt).
