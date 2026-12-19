# HelloWorld

"Hello World" in a window, using as little of the CodeBrix.GraphicsCore stack as possible on Linux x64:

1. **SDL3** (CodeBrix.Sdl3) opens the window.
2. **WebGPU on Dawn** (CodeBrix.GraphicsCore's WebGPU binding) creates the instance, adapter and device. It also creates the window's surface from the X11 or Wayland handles that SDL reports.
3. **Skia's Graphite renderer** (CodeBrix.GraphicsCore.Skia) draws the text straight into the surface's texture. Graphite runs on the same device.

The sample uses no Graphics3D and no Svg. It draws the first frame, then waits in `SDL_WaitEvent`. It draws again only when the window is resized or exposed. Escape or closing the window quits.

Everything is in `Program.cs`. `Gpu.cs` turns the asynchronous adapter and device requests into synchronous calls.

## Start-up timings

The sample prints how long each start-up step took. Every time is measured from the moment the process started, so .NET's own start-up is included. The process start time comes from the kernel, so the times are accurate to about 10 ms.

```
    26 ms  Main entered (.NET runtime start-up)
    53 ms  font loaded (Roboto)
    64 ms  SDL video initialised (x11)
    78 ms  window created
   137 ms  WebGPU instance, adapter and device
   140 ms  WebGPU window surface configured (BGRA8Unorm, 800x450)
   143 ms  Graphite context and recorder
   171 ms  first frame presented
```

(An example run of a Release build. The numbers depend on the machine and its GPU driver. The font is loaded first, so its step also includes loading Skia's native library.)

## Running it

```
dotnet run --project samples/HelloWorld
dotnet run --project samples/HelloWorld -- --exit-after-first-frame
```

`--exit-after-first-frame` exits right after the first frame, which is useful for timing repeated starts. `dotnet run` adds the time it takes to check the build. To time only the program, build it once and run the executable directly:

```
dotnet build samples/HelloWorld -c Release
samples/HelloWorld/bin/Release/net10.0/HelloWorld --exit-after-first-frame
```

In a Wayland session, `SDL_VIDEO_DRIVER=wayland` makes SDL use Wayland instead of XWayland.

## The font

The font is **Roboto** Regular, from the published `CodeBrix.Platform.Fonts.Roboto.OflLicenseForever` package (SIL Open Font License 1.1). That package has no managed API, and a plain .NET application doesn't get its font files in its output. So `HelloWorld.csproj` references it with `GeneratePathProperty="true"` and copies `Roboto-Regular.ttf` and the package's `OFL.txt` from the restored package folder to `Fonts/` in the output. `Program.cs` loads the font from there.
