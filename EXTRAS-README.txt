================================================================================
EXTRAS-README: CodeBrix.GraphicsCore
Samples, tools and other content in this repository that is not part of a NuGet
package
================================================================================

None of the content below is included in a NuGet package of this repository
(the desktop platform packages, CodeBrix.GraphicsCore.<Platform>, ship the
native libraries that graphicscore-native-tools/ builds, not the tools
themselves).

For runnable, compilable usage of the libraries, read the test projects and
the samples: the "WORKING EXAMPLES ON GITHUB" section of each AGENT-README file
maps feature areas to the files that exercise them.


SAMPLE: GraphicsCoreDemo
========================
    samples/GraphicsCoreDemo/          (README.md inside)
        GraphicsCoreDemo.Core/         all of the program and its Assets/
        GraphicsCoreDemo.Linux/        the head to run on Linux
        GraphicsCoreDemo.Windows/      the head to run on Windows
        GraphicsCoreDemo.MacOS/        the head to run on macOS

A tour of CodeBrix.GraphicsCore: one short scene per feature of
CodeBrix.GraphicsCore.Graphics3D (antialiasing, models, culling, picking,
lights, shadows, level of detail, glow and bloom, particles, frame timings,
three kinds of water, text), each written to be read as example code
(Scenes/, one file per scene), plus the skia-graphite scene: drawing with
CodeBrix.GraphicsCore.Skia through Graphite straight onto the 3D frame's
texture, on the same GPU device and queue as Graphics3D, and the svg scene:
SVG documents loaded with CodeBrix.GraphicsCore.Svg and drawn the same way
(one of them running its own SMIL animation at the scene time). Every scene
shows the same HUD. The files worth reading for your own code (all in
GraphicsCoreDemo.Core/):

    Rendering/FinalTarget.cs     one texture that is both a Graphics3D
                                 IWebGpuTextureTarget and a Graphite surface
    Rendering/DemoRenderer.cs    CreateGraphite(): GfxGpuContext on the
                                 Graphics3D context's instance/device/queue
    Hosting/SdlVideo.cs          the SDL video driver each head runs on
    Hosting/SdlWindowHandles.cs  SDL3 window -> X11 / Wayland / Win32 handles
                                 or a macOS CAMetalLayer -> NativeWindowSource
                                 -> WebGPU surface
    Scenes/SkiaGraphiteScene.cs  paths, gradients, text, an uploaded image
    Scenes/SvgScene.cs           GfxSvg documents (Assets/svg) on Graphite,
                                 SMIL animation, SVG text with the sample's
                                 Roboto font

GraphicsCoreDemo.Core is a class library: it references
src/CodeBrix.GraphicsCore.Graphics3D and src/CodeBrix.GraphicsCore.Svg by
ProjectReference and CodeBrix.Sdl3 by package; it needs no SkiaSharp
package. Each head is a plain net10.0 executable (a csproj and a Program.cs
that calls DemoApp.Run with its platform) that also references
src/CodeBrix.GraphicsCore.Desktop (the calls into the native libraries; in the
packages it is part of every platform package) and its operating system's
platform projects by ProjectReference, whose native libraries arrive in its
output under runtimes/<rid>/native/:

    GraphicsCoreDemo.Linux     LinuxX64, LinuxArm64, LinuxRiscv64
    GraphicsCoreDemo.Windows   WindowsX64, WindowsArm64
    GraphicsCoreDemo.MacOS     MacOSArm64, MacOSX64

The Assets folder is copied next to each head's executable. The projects
are in the solution's Samples folder, are not packable, and build with the
solution.

Run it live, in a window (Left / Right switch scenes, Space pauses, H hides
the HUD, Escape quits) - on Linux:

    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux
    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --scene skia-graphite
    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --tour 5        (next scene every 5 s)
    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --seconds 10    (closes by itself)
    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --list          (the scene keys)

and the same with GraphicsCoreDemo.Windows on Windows and
GraphicsCoreDemo.MacOS on macOS.

The Linux head chooses SDL's video driver itself and never relies on SDL's
own order: SDL_VIDEO_DRIVER when it is set; otherwise wayland when
WAYLAND_DISPLAY is set or XDG_SESSION_TYPE=wayland (a native Wayland client,
never XWayland); otherwise x11. --video-driver x11|wayland overrides both,
for example to run through XWayland in a Wayland session:

    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --video-driver x11

When the chosen driver cannot start, the program says which driver and why,
and exits with code 1 - it never falls back to another driver. The Windows
head uses the windows driver (the surface on the window's HWND), the macOS
head the cocoa driver with a Metal view (the surface on its CAMetalLayer).
The first line printed names the driver and the window handles used.

--render-path gpu-auto|gpu-no-fallback|cpu chooses where the work runs, live
and headless, on every head (GraphicsContextOptions.RenderPath): gpu-auto
(the default) a hardware GPU, or the software adapter when there is none;
gpu-no-fallback a hardware GPU or a clear error; cpu the software adapter
(Mesa's lavapipe on Linux, WARP on Windows; macOS has none) - much slower:

    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --render-path cpu

The "Device:" line starts with what actually runs (Gpu or Cpu). An unknown
value is an error.

Run it headless (no display needed), writing PNG files at a fixed time step
- the same command always gives the same pictures:

    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --headless out --scene all
    dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --headless out --scene shadows --stills 1,4,7 --frames 48 --fps 24

Each scene writes out/<scene>/still-<T>s.png and out/<scene>/frames/. A
headless run exits with code 2 when WebGPU reported an error. --size WxH,
--no-hud and --timings work in both modes. Its assets (Kenney models, CC0;
Roboto, OFL; the svg scene's SVG documents, authored for it) are credited in
its README.md and in THIRD-PARTY-NOTICES.txt.


SAMPLE: HelloWorld
==================
    samples/HelloWorld/                (README.md inside)
        HelloWorld.Core/               all of the program
        HelloWorld.Linux/              the head to run on Linux
        HelloWorld.Windows/            the head to run on Windows
        HelloWorld.MacOS/              the head to run on macOS

"Hello World" in a window with the minimum of the stack: SDL3 opens the
window, Dawn makes the WebGPU device and the window's surface, and Graphite
draws the text straight into the surface's texture - no Graphics3D, no Svg. It
prints how long each start-up step took, measured from process start, up to
the first frame presented. The device is one WebGpuDevice on the render path
--render-path gpu-auto|gpu-no-fallback|cpu asks for (default gpu-auto, the
same values as GraphicsCoreDemo's); its timing line says which runs (Gpu or
Cpu) and the adapter's name. HelloWorld.Core is a class library that
references src/CodeBrix.GraphicsCore by ProjectReference, CodeBrix.Sdl3 by
package, and the published CodeBrix.Platform.Fonts.Roboto.OflLicenseForever
package for its font: the build copies Roboto-Regular.ttf and the package's
OFL.txt from the restored package to Fonts/ in the output of each head. Each
head is a plain net10.0 executable (a csproj and a Program.cs that calls
HelloWorldApp.Run with its platform) that references
CodeBrix.GraphicsCore.Desktop and its operating system's platform projects, as
GraphicsCoreDemo's heads do. The heads choose SDL's video driver by the same
rule as GraphicsCoreDemo's (on Linux: SDL_VIDEO_DRIVER when set, otherwise
wayland in a Wayland session, otherwise x11; no fallback). The projects are
in the solution's Samples folder, are not packable, and build with the
solution.

    dotnet run --project samples/HelloWorld/HelloWorld.Linux
    dotnet run --project samples/HelloWorld/HelloWorld.Linux -- --exit-after-first-frame
    dotnet run --project samples/HelloWorld/HelloWorld.Linux -- --render-path cpu
    dotnet run --project samples/HelloWorld/HelloWorld.Windows      (on Windows)
    dotnet run --project samples/HelloWorld/HelloWorld.MacOS        (on macOS)


NATIVE TOOLS
============
    graphicscore-native-tools/

The vendored sources (skia/, made by revendor.sh from vendor-pins.txt), our
patches, build files and WebGPU layer (patches/, codebrix/), the builds
(linux/ - containers, run here; macos/ and windows/ - run on those
machines) and the licence composition (licenses/) that produce the native
libraries the platform packages ship. See
graphicscore-native-tools/README.txt, the README.txt in linux/, macos/ and
windows/, and patches/codebrix/README.txt; MAINTAINER-README.txt (NATIVE LIBRARIES)
summarises them. build-scratch/ is a git-ignored working folder.


BINDING REGENERATION
====================
    tools/binding-regeneration/

The scripts that regenerate the WebGPU binding (the generated C# and the
native layer's tables) from CodeBrix.WebGpu's binding generator, trimmed to
this library's API. See tools/binding-regeneration/README.txt and
MAINTAINER-README.txt (THE WEBGPU LAYER).


PLATFORM LAYER
==============
    tools/native-layer/

native_layer.py splits each native declaration into the forwarder of the main
library, the abstract operation and the desktop library's call;
android_webgpu.py writes the Android library's WebGPU operations from them;
selftest/ checks the first. See MAINTAINER-README.txt (THE PLATFORM LAYER,
THE ANDROID LIBRARY).


THE GFX NAMES
=============
    tools/gfx-rename/

The script that gives SkiaSharp's type names the names used here, for merging a
new SkiaSharp version; its self-test; and compare-api/, which compares the
public API of a built tree with the one it began with. See
MAINTAINER-README.txt (THE GFX NAMES).


TEST PROJECTS
=============
    tests/CodeBrix.GraphicsCore.Tests/
        Skia/, HarfBuzz/, Skottie/   drawing, shaping and animation tests
        WebGpu/                      the WebGPU binding on real devices
        Content/                     test fonts and animations (licences in
                                     THIRD-PARTY-NOTICES.txt)
        GraphicsCoreNativeLibrariesTests.cs, and <Platform>RuntimeTests.cs
        for each desktop platform package
    tests/CodeBrix.GraphicsCore.Graphics3D.Tests/
        the Graphics3D library on real devices; Assets/ (fonts, models, an
        HDR environment - a licence file beside each set)
    tests/CodeBrix.GraphicsCore.Svg.Tests/
        the Svg library (ported from CodeBrix.SkiaSvg's tests): loading,
        rendering, hit testing, scene graph, animation, interaction, the
        drawing model (ShimSkia/), and pixel comparisons against the resvg
        suite. Assets/ and TestAssets/ (fonts, SVG documents, a few W3C SVG
        1.1 suite documents, Android attrs.xml) are copied to the output;
        Externals/resvg (the resvg test corpus, MPL-2.0; Externals/README.txt)
        and ChromeReference/ are read in place. A THIRD-PARTY-NOTICES.txt is
        beside each set; .gitattributes there keeps them byte for byte.
        resvg cases whose reference was made with macOS text rendering are
        skipped on Linux (Common/LinuxTestGate.cs), and a case whose picture
        differs on purpose or by a choice of the reference has the reason in
        its Skip text.

    tests/CodeBrix.GraphicsCore.Android.Tests/
        the Android library, compiled for a desktop and run there: every
        operation, scenes compared with the desktop library (which
        tests/CodeBrix.GraphicsCore.Android.DesktopScenes/ draws), and WebGPU
        and Skia on one device

xUnit v3; all but the Android tests reference CodeBrix.GraphicsCore.Desktop and
the desktop platform projects, so the committed natives are in their output (the
resolver picks the machine's own). Run them as described in MAINTAINER-README.txt
(TESTING).

RestrictedDriverScenarios.cs (in the first two) tests the render paths on a
machine with only the software adapter, or with no adapter: each scenario
test starts its own test assembly again (`dotnet exec`, xUnit's -method
filter) in a child process whose Vulkan loader sees one driver manifest
(VK_DRIVER_FILES / VK_ICD_FILENAMES) - Mesa's lavapipe, or a file that does
not exist - and asserts on what the child records (ChildTestProcess.cs).
They run on Linux; the lavapipe ones skip where lavapipe is not installed.
