# GraphicsCoreDemo

A tour of CodeBrix.GraphicsCore on Linux, Windows and macOS: one short scene per feature of CodeBrix.GraphicsCore.Graphics3D, each written to be read as example code (`GraphicsCoreDemo.Core/Scenes/`, one file per scene), plus one scene that draws 2D content with CodeBrix.GraphicsCore.Skia through Skia's Graphite renderer on the same GPU device and one that draws SVG documents with CodeBrix.GraphicsCore.Svg the same way. It runs live in an SDL3 window (Wayland or X11 on Linux, Win32 on Windows, Cocoa with Metal on macOS) or headless into PNG files, and every scene shows the same HUD - drawn with Graphics3D's own text.

| Key | Scene | What it shows |
|---|---|---|
| `antialiasing` | Multisampling | the same scene at 1 sample (left) and 4 samples (right), side by side |
| `models` | Model renderer | `Tint`, `Alpha`, hidden nodes; `EndOpaque` / sky / `EndBlended` with `TwoPassDoubleSided` and `SortBlendedByCurrentPose` against the defaults |
| `culling` | Frustum culling | hundreds of props around a turning camera: the same picture, far fewer instances drawn; a map of what is outside the view |
| `picking` | Picking and the orbit controller | `ScreenToRay` + `NearestBoxHit`, labels following 3D points, `OrbitController` fed plain values from the window's events, `FrameBox` |
| `lights` | Local lights | point lights and a spotlight at dusk |
| `shadows` | Shadows | the sun's shadow from one map, in four cascades, and spotlights casting at night |
| `lod` | Level of detail | `LodInstance` levels dissolving into each other as the camera moves |
| `glow-bloom` | Glow layer and bloom | camera-facing, flat and pulsing glows; bloom at default, strong and off |
| `particles` | GPU particles | sparks (stretched), smoke (lit), a fountain |
| `timings` | Frame timer | GPU time per pass and CPU time per frame (`FrameTimer`) |
| `pond` | Water | a wave field stirred by the pointer, rain, refraction, caustics, sheen |
| `lake` | Water | open-water waves to the horizon, barrels floating on `HeightAt` / `NormalAt` |
| `river` | Water | flowing water (`Flow`) and pools shaped by masks |
| `text` | Text | atlas HUD, labels that follow 3D points, paragraphs, fit-to-box, missing characters, a text texture on a model |
| `skia-graphite` | Skia on Graphite over 3D | CodeBrix.GraphicsCore.Skia drawing straight onto the 3D frame's GPU texture through Graphite, on the Graphics3D context's own Dawn device: paths, linear / radial / sweep gradients, a dashed Bezier, text with `GfxFont`, and a PNG decoded and uploaded by Skia |
| `svg` | SVG documents on Graphite over 3D | three SVG documents (`Assets/svg`) loaded with CodeBrix.GraphicsCore.Svg (`GfxSvg`) and drawn as Skia pictures through Graphite onto the 3D frame: a badge (gradients, dashed ring, star path, drop-shadow filter, text) bouncing in, a compass rose running its own SMIL animation at the scene time (`SetAnimationTime`), a sunset card (clip path, blurred glow, mask, opacity) fading in and out; SVG text uses the sample's Roboto font through a `CustomTypefaceProvider` |

## Layout

| Project | What it is |
|---|---|
| `GraphicsCoreDemo.Core/` | A class library with all of the program and its `Assets/`: `DemoApp.cs` (the command line and the choice of mode), `Hosting/` (the live window, the headless runner, the video driver and the window's native handles), `Rendering/`, `Hud/` and `Scenes/`. |
| `GraphicsCoreDemo.Linux/` | The head to run on Linux. It references the three Linux platform projects (x64, arm64, riscv64). |
| `GraphicsCoreDemo.Windows/` | The head to run on Windows. It references the two Windows platform projects (x64, arm64). |
| `GraphicsCoreDemo.MacOS/` | The head to run on macOS. It references the two macOS platform projects (arm64, x64). |

Each head is a plain `net10.0` executable: a csproj and a `Program.cs` whose `Main` calls `DemoApp.Run(args, HeadPlatform.<platform>)`. It also references `CodeBrix.GraphicsCore.Desktop`, the calls into the native libraries (in the NuGet packages, every platform package contains it). The platform projects copy their native libraries to the head's output under `runtimes/<rid>/native/`, where CodeBrix.GraphicsCore finds the ones for the machine it runs on, and the `Assets` folder of `GraphicsCoreDemo.Core` is copied next to the head's executable. The platform decides only the live window's video driver and how its surface is made (`Hosting/SdlVideo.cs`, `Hosting/SdlWindowHandles.cs`); headless runs are the same on every platform.

## How it fits together

One GPU device for everything. `GraphicsContext.Create` (Graphics3D) creates the Dawn instance, adapter, device and queue; `GfxGpuContext.CreateWebGpu` makes Skia's Graphite context on the SAME instance, device and queue (a `GfxWebGpuBackendContext` filled with the context's `Instance.Handle`, `Device.Handle` and `Queue.Handle`).

The final picture of each frame is one RGBA8 texture (`GraphicsCoreDemo.Core/Rendering/FinalTarget.cs`) that both renderers draw into:

* Graphics3D sees it as an `IWebGpuTextureTarget`: `GraphicsContext.BeginFrame(target)` records into the encoder the target hands out, and the frame's `Submit` makes the target finish the encoder and submit it to the device's queue.
* Skia sees the same texture as a Graphite surface: `GfxGpuBackendTexture.CreateWebGpu(texture)` and `GfxSurface.Create(recorder, backendTexture, GfxColorType.Rgba8888)`. A drawing is recorded on the surface's canvas, then `recorder.Snap()`, `graphite.InsertRecording(recording)` and `graphite.Submit()` put it on the same queue.

Work on one queue runs in submission order, so each frame is: the scene's 3D picture into an RGBA16Float HDR target (1 or 4 samples), bloom when the scene uses it, the tone mapper writing the final target - one Graphics3D frame; then the scene's work between frames (the `skia-graphite` scene's Skia drawing and the `svg` scene's SVG pictures, on top of the 3D picture); then a second Graphics3D frame that LOADS the picture and draws the scene's 2D overlay and the HUD with the sprite batch and the atlas text. No copy, no read-back, no second texture. Every pass is timed by the `FrameTimer`. Scenes see only the scene time and its step, and input as plain values - a scene that uses the pointer plays a script of its own until you take over.

The window comes from CodeBrix.Sdl3. The sample reads the window's native handles from its SDL properties with CodeBrix.Sdl3's `SDLNativeWindowHandles` (X11: the `Display*` and the window id; Wayland: the `wl_display*` and the `wl_surface*`; Windows: the `HINSTANCE` and the `HWND`, `Hosting/SdlWindowHandles.cs`) and gives them to `GraphicsContext.CreateWindowSurface`, so Dawn creates the WebGPU surface - SDL never links Dawn. On macOS the window is created with `SDL_WINDOW_METAL`; `SDL_Metal_CreateView` and `SDL_Metal_GetLayer` give the `CAMetalLayer` the surface is made on (`NativeWindowSource.FromMetalLayer`), and the Metal view is destroyed after the surface and before the window (`Hosting/LiveRunner.cs`).

The sample needs no SkiaSharp package: CodeBrix.GraphicsCore carries the Skia API, and the platform projects bring the native libraries - on Linux `libCodeBrixSkia.so` (Skia + Dawn + the WebGPU layer) and `libcodebrix_harfbuzz.so` - copied to the head's output under `runtimes/<rid>/native/`. Headless PNG files are encoded by CodeBrix.GraphicsCore.Skia too (`GfxImage.Encode`). The sample is not packed and is not part of any NuGet package.

## Running it

Run the head for the operating system you are on, from the repository's root. Live, in a window (Left / Right switch scenes, Space pauses, H hides the HUD, Escape quits; a scene's own keys are in its HUD):

```
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --scene skia-graphite
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --tour 5              # the next scene every 5 seconds
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --seconds 10          # closes by itself
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --list                # the scene keys
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Windows
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.MacOS
```

The options are the same for every head (`--help` lists them).

### The render path

`--render-path` chooses where the work runs (`GraphicsContextOptions.RenderPath`), live and headless, on every head:

```
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --render-path gpu-auto          # the default
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --render-path gpu-no-fallback
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --render-path cpu
```

* `gpu-auto` - a hardware GPU; when there is none, the software adapter.
* `gpu-no-fallback` - a hardware GPU, or a clear error naming what is missing.
* `cpu` - the software adapter even beside a GPU: Mesa's lavapipe on Linux (the Debian package `mesa-vulkan-drivers`), WARP on Windows. macOS has none. It is much slower than a GPU.

The `Device:` line the sample prints starts with what actually runs (`GraphicsContext.ActiveRenderPath`, `Gpu` or `Cpu`), then the backend and the adapter. An unknown value is an error (exit code 1), and so is a render path no adapter fits.

### The video driver

The Linux head chooses SDL's video driver itself and never relies on SDL's own order (SDL3 may pick x11 even in a Wayland session):

1. `--video-driver x11` or `--video-driver wayland`, when given.
2. Otherwise `SDL_VIDEO_DRIVER`, when it is set.
3. Otherwise `wayland` when `WAYLAND_DISPLAY` is set or `XDG_SESSION_TYPE` is `wayland` - a native Wayland client, never XWayland.
4. Otherwise `x11`.

When the chosen driver cannot start, the program says which driver it chose and why, and exits with code 1 - it never falls back to another driver. To run through XWayland in a Wayland session on purpose:

```
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --video-driver x11
```

The Windows head uses SDL's `windows` driver and the macOS head its `cocoa` driver; `--video-driver` is for the Linux head only. The first line the sample prints names the driver and the window handles it used (`SDL video driver: wayland; window: ...`).

Headless, writing PNG files at a fixed time step (frame n shows scene time n / fps; nothing reads a clock, so the same command always gives the same pictures):

```
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --headless out --scene all
dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --headless out --scene shadows --stills 1,4,7 --frames 48 --fps 24
```

Each scene writes `out/<scene>/still-<T>s.png` for each still time (its own when `--stills` is not given) and `out/<scene>/frames/frame-NNNN.png` (the first 24 frames; `--frames 0` for none). A headless HUD leaves the frame timer's measured numbers out, because they differ from run to run; `--timings` shows them. `--size WIDTHxHEIGHT` and `--no-hud` work in both modes. A headless run needs no display; it exits with code 2 when WebGPU reported an error.

## Credits

The models are public-domain (CC0, Creative Commons Zero) assets by Kenney (www.kenney.nl); only the files the sample uses are included, each pack's licence beside its models in `GraphicsCoreDemo.Core/Assets/`:

* **Cube Pets** - `Assets/cube-pets/`, licence `LICENSE-Kenney-cube-pets.txt` (its colour map, `Textures/colormap.png`, is also the image the `skia-graphite` scene draws)
* **Survival Kit** - `Assets/survival-kit/`, licence `LICENSE-Kenney-survival-kit.txt`

The SVG documents of the `svg` scene (`GraphicsCoreDemo.Core/Assets/svg/badge.svg`, `rose.svg`, `sunset.svg`) were written for this sample; they contain no third-party content and are under this repository's licence.

The font is **Roboto** (Regular and Bold) - Copyright 2011 The Roboto Project Authors - under the SIL Open Font License 1.1, in `GraphicsCoreDemo.Core/Assets/fonts-roboto/` with its `OFL.txt`.

Thank you, Kenney, for the wonderful free assets.
