# HelloWorld

"Hello World" in a window, using as little of the CodeBrix.GraphicsCore stack as possible, on Linux, Windows and macOS:

1. **SDL3** (CodeBrix.Sdl3) opens the window.
2. **WebGPU on Dawn** (CodeBrix.GraphicsCore's WebGPU binding) creates the instance, adapter, device and queue in one `WebGpuDevice`, on the render path asked for (a hardware GPU, or the software adapter). It also creates the window's surface from the native handles that SDL reports: an X11 window, a Wayland surface, a Win32 window's HWND, or on macOS the `CAMetalLayer` of the window's Metal view.
3. **Skia's Graphite renderer** (CodeBrix.GraphicsCore.Skia) draws the text straight into the surface's texture. Graphite runs on the same device.

The sample uses no Graphics3D and no Svg. It draws the first frame, then waits in `SDL_WaitEvent`. It draws again only when the window is resized or exposed. Escape or closing the window quits.

## Layout

| Project | What it is |
|---|---|
| `HelloWorld.Core/` | A class library with all of the program. `HelloWorldApp.cs` is the program itself; `SdlVideo.cs` starts SDL on the video driver the head's platform calls for; `HeadPlatform.cs` names the platforms. |
| `HelloWorld.Linux/` | The head to run on Linux. It references the three Linux platform projects (x64, arm64, riscv64). |
| `HelloWorld.Windows/` | The head to run on Windows. It references the two Windows platform projects (x64, arm64). |
| `HelloWorld.MacOS/` | The head to run on macOS. It references the two macOS platform projects (arm64, x64). |

Each head is a plain `net10.0` executable: a csproj and a `Program.cs` whose `Main` calls `HelloWorldApp.Run(args, HeadPlatform.<platform>)`. It also references `CodeBrix.GraphicsCore.Desktop`, the calls into the native libraries (in the NuGet packages, every platform package contains it). The platform projects copy their native libraries to the head's output under `runtimes/<rid>/native/`, where CodeBrix.GraphicsCore finds the ones for the machine it runs on.

What the platform changes:

* **Linux** - SDL's video driver is chosen by the head, never by SDL's own order (SDL3 may pick x11 even in a Wayland session). When `SDL_VIDEO_DRIVER` is set, it is used. Otherwise, when `WAYLAND_DISPLAY` is set or `XDG_SESSION_TYPE` is `wayland`, the driver is `wayland`, so the program runs as a native Wayland client and never through XWayland. Otherwise it is `x11`. When the chosen driver cannot start, the program says which driver it chose and why, and exits with code 1; it never falls back to another driver. The surface is made on the X11 window or the Wayland surface. A small red label in the window's bottom-right corner says which window system it runs on, from the driver SDL reports: `Wayland`, `X11`, or `X11 (XWayland)` when the x11 driver runs inside a Wayland session (`SDL_VIDEO_DRIVER=x11` there).
* **Windows** - SDL's `windows` driver; the surface is made on the window's HWND and HINSTANCE.
* **macOS** - SDL's `cocoa` driver; the window is created with `SDL_WINDOW_METAL`, `SDL_Metal_CreateView` and `SDL_Metal_GetLayer` give its `CAMetalLayer`, and the surface is made on that layer. The Metal view is destroyed after the surface is released and before the window.

SDL only reports the handles (read with CodeBrix.Sdl3's `SDLNativeWindowHandles`); Dawn makes the surface, so SDL never links Dawn.

## Start-up timings

The sample prints how long each start-up step took. Every time is measured from the moment the process started, so .NET's own start-up is included. The process start time comes from the kernel, so the times are accurate to about 10 ms.

```
    26 ms  Main entered (.NET runtime start-up)
    53 ms  font loaded (Roboto)
    64 ms  SDL video initialised (x11)
    78 ms  window created
   137 ms  WebGPU instance, adapter and device (Gpu: Intel(R) UHD Graphics (ADL-S GT1))
   140 ms  WebGPU window surface configured (BGRA8Unorm, 800x450)
   143 ms  Graphite context and recorder
   171 ms  first frame presented
```

(An example run of a Release build. The numbers depend on the machine and its GPU driver. The font is loaded first, so its step also includes loading Skia's native library. The third line names the SDL video driver the program runs on.)

## Running it

Run the head for the operating system you are on, from the repository's root:

```
dotnet run --project samples/HelloWorld/HelloWorld.Linux
dotnet run --project samples/HelloWorld/HelloWorld.Linux -- --exit-after-first-frame
dotnet run --project samples/HelloWorld/HelloWorld.Windows
dotnet run --project samples/HelloWorld/HelloWorld.MacOS
```

`--exit-after-first-frame` exits right after the first frame, which is useful for timing repeated starts. `dotnet run` adds the time it takes to check the build. To time only the program, build it once and run the executable directly:

```
dotnet build samples/HelloWorld/HelloWorld.Linux -c Release
samples/HelloWorld/HelloWorld.Linux/bin/Release/net10.0/HelloWorld.Linux --exit-after-first-frame
```

On Linux, `SDL_VIDEO_DRIVER=x11` runs the program through XWayland in a Wayland session.

### The render path

`--render-path` chooses where the WebGPU work runs (`WebGpuRenderPath`), on every head:

```
dotnet run --project samples/HelloWorld/HelloWorld.Linux -- --render-path gpu-auto           # the default
dotnet run --project samples/HelloWorld/HelloWorld.Linux -- --render-path gpu-no-fallback
dotnet run --project samples/HelloWorld/HelloWorld.Linux -- --render-path cpu
```

* `gpu-auto` - a hardware GPU; when there is none, the software adapter.
* `gpu-no-fallback` - a hardware GPU, or a clear error naming what is missing.
* `cpu` - the software adapter even beside a GPU: Mesa's lavapipe on Linux (the Debian package `mesa-vulkan-drivers`), WARP on Windows. macOS has none. It is much slower than a GPU.

The timing line of the device says which one runs, `Gpu` or `Cpu`, and the adapter's name. An unknown value, or no device for the path, stops the program with a message and exit code 1.

## The font

The font is **Roboto** Regular, from the published `CodeBrix.Platform.Fonts.Roboto.OflLicenseForever` package (SIL Open Font License 1.1). That package has no managed API, and a plain .NET application doesn't get its font files in its output. So `HelloWorld.Core/HelloWorld.Core.csproj` references it with `GeneratePathProperty="true"` and copies `Roboto-Regular.ttf` and the package's `OFL.txt` from the restored package folder to `Fonts/` in the output. Items copied to the output of `HelloWorld.Core` are copied to the output of each head too, so the font lands next to the head's executable, and `HelloWorldApp.cs` loads it from there.
