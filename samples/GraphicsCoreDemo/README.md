# GraphicsCoreDemo

A tour of CodeBrix.GraphicsCore on Linux x64: one short scene per feature of CodeBrix.GraphicsCore.Graphics3D, each written to be read as example code (`Scenes/`, one file per scene), plus one scene that draws 2D content with CodeBrix.GraphicsCore.Skia through Skia's Graphite renderer on the same GPU device and one that draws SVG documents with CodeBrix.GraphicsCore.Svg the same way. It runs live in an SDL3 window (X11 or Wayland) or headless into PNG files, and every scene shows the same HUD - drawn with Graphics3D's own text.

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
| `skia-graphite` | Skia on Graphite over 3D | CodeBrix.GraphicsCore.Skia drawing straight onto the 3D frame's GPU texture through Graphite, on the Graphics3D context's own Dawn device: paths, linear / radial / sweep gradients, a dashed Bezier, text with `SKFont`, and a PNG decoded and uploaded by Skia |
| `svg` | SVG documents on Graphite over 3D | three SVG documents (`Assets/svg`) loaded with CodeBrix.GraphicsCore.Svg (`SKSvg`) and drawn as Skia pictures through Graphite onto the 3D frame: a badge (gradients, dashed ring, star path, drop-shadow filter, text) bouncing in, a compass rose running its own SMIL animation at the scene time (`SetAnimationTime`), a sunset card (clip path, blurred glow, mask, opacity) fading in and out; SVG text uses the sample's Roboto font through a `CustomTypefaceProvider` |

## How it fits together

One GPU device for everything. `GraphicsContext.Create` (Graphics3D) creates the Dawn instance, adapter, device and queue; `SKGraphiteContext.CreateDawn` makes Skia's Graphite context on the SAME instance, device and queue (an `SKGraphiteDawnBackendContext` filled with the context's `Instance.Handle`, `Device.Handle` and `Queue.Handle`).

The final picture of each frame is one RGBA8 texture (`Rendering/FinalTarget.cs`) that both renderers draw into:

* Graphics3D sees it as an `IWebGpuTextureTarget`: `GraphicsContext.BeginFrame(target)` records into the encoder the target hands out, and the frame's `Submit` makes the target finish the encoder and submit it to the device's queue.
* Skia sees the same texture as a Graphite surface: `SKGraphiteBackendTexture.CreateDawn(texture)` and `SKSurface.Create(recorder, backendTexture, SKColorType.Rgba8888)`. A drawing is recorded on the surface's canvas, then `recorder.Snap()`, `graphite.InsertRecording(recording)` and `graphite.Submit()` put it on the same queue.

Work on one queue runs in submission order, so each frame is: the scene's 3D picture into an RGBA16Float HDR target (1 or 4 samples), bloom when the scene uses it, the tone mapper writing the final target - one Graphics3D frame; then the scene's work between frames (the `skia-graphite` scene's Skia drawing and the `svg` scene's SVG pictures, on top of the 3D picture); then a second Graphics3D frame that LOADS the picture and draws the scene's 2D overlay and the HUD with the sprite batch and the atlas text. No copy, no read-back, no second texture. Every pass is timed by the `FrameTimer`. Scenes see only the scene time and its step, and input as plain values - a scene that uses the pointer plays a script of its own until you take over.

The window comes from CodeBrix.Sdl3. The sample reads the window's native handles with `SDL_GetWindowProperties` (X11: the `Display*` and the window id; Wayland: the `wl_display*` and the `wl_surface*`, `Hosting/SdlWindowHandles.cs`) and gives them to `GraphicsContext.CreateWindowSurface`, so Dawn creates the WebGPU surface - SDL never links Dawn.

The sample needs no SkiaSharp package: CodeBrix.GraphicsCore carries the Skia API, and the Linux x64 platform project brings `libCodeBrixSkia.so` (Skia + Dawn + the WebGPU layer) and `libcodebrix_harfbuzz.so`, copied to the output under `runtimes/linux-x64/native/`. Headless PNG files are encoded by CodeBrix.GraphicsCore.Skia too (`SKImage.Encode`). The sample is not packed and is not part of any NuGet package.

## Running it

Live, in a window (Left / Right switch scenes, Space pauses, H hides the HUD, Escape quits; a scene's own keys are in its HUD):

```
dotnet run --project samples/GraphicsCoreDemo
dotnet run --project samples/GraphicsCoreDemo -- --scene skia-graphite
dotnet run --project samples/GraphicsCoreDemo -- --tour 5              # the next scene every 5 seconds
dotnet run --project samples/GraphicsCoreDemo -- --seconds 10          # closes by itself
dotnet run --project samples/GraphicsCoreDemo -- --list                # the scene keys
```

SDL picks the video driver of the session. Under X11 it uses `x11`. In a Wayland session SDL uses `wayland` when it can; to make sure, choose it explicitly - either option works:

```
SDL_VIDEO_DRIVER=wayland dotnet run --project samples/GraphicsCoreDemo
dotnet run --project samples/GraphicsCoreDemo -- --video-driver wayland
```

The first line the sample prints names the driver and the window handles it used (`SDL video driver: wayland; window: ...`). Under Wayland, `--video-driver x11` runs it through XWayland instead.

Headless, writing PNG files at a fixed time step (frame n shows scene time n / fps; nothing reads a clock, so the same command always gives the same pictures):

```
dotnet run --project samples/GraphicsCoreDemo -- --headless out --scene all
dotnet run --project samples/GraphicsCoreDemo -- --headless out --scene shadows --stills 1,4,7 --frames 48 --fps 24
```

Each scene writes `out/<scene>/still-<T>s.png` for each still time (its own when `--stills` is not given) and `out/<scene>/frames/frame-NNNN.png` (the first 24 frames; `--frames 0` for none). A headless HUD leaves the frame timer's measured numbers out, because they differ from run to run; `--timings` shows them. `--size WIDTHxHEIGHT` and `--no-hud` work in both modes. A headless run needs no display; it exits with code 2 when WebGPU reported an error.

## Credits

The models are public-domain (CC0, Creative Commons Zero) assets by Kenney (www.kenney.nl); only the files the sample uses are included, each pack's licence beside its models in `Assets/`:

* **Cube Pets** - `Assets/cube-pets/`, licence `LICENSE-Kenney-cube-pets.txt` (its colour map, `Textures/colormap.png`, is also the image the `skia-graphite` scene draws)
* **Survival Kit** - `Assets/survival-kit/`, licence `LICENSE-Kenney-survival-kit.txt`

The SVG documents of the `svg` scene (`Assets/svg/badge.svg`, `rose.svg`, `sunset.svg`) were written for this sample; they contain no third-party content and are under this repository's licence.

The font is **Roboto** (Regular and Bold) - Copyright 2011 The Roboto Project Authors - under the SIL Open Font License 1.1, in `Assets/fonts-roboto/` with its `OFL.txt`.

Thank you, Kenney, for the wonderful free assets.
