================================================================================
EXTRAS-README: CodeBrix.GraphicsCore
Samples, tools and other content in this repository that is not part of a NuGet
package
================================================================================

None of the content below is included in the CodeBrix.GraphicsCore,
CodeBrix.GraphicsCore.Graphics3D, CodeBrix.GraphicsCore.Svg or
CodeBrix.GraphicsCore.LinuxX64 packages
(the LinuxX64 package ships the native libraries that
graphicscore-native-tools/ builds, not the tools themselves).

For runnable, compilable usage of the libraries, read the test projects and
the samples: the "WORKING EXAMPLES ON GITHUB" section of each AGENT-README file
maps feature areas to the files that exercise them.


SAMPLE: GraphicsCoreDemo
========================
    samples/GraphicsCoreDemo/          (README.md inside)

A tour of CodeBrix.GraphicsCore on Linux x64: one short scene per feature of
CodeBrix.GraphicsCore.Graphics3D (antialiasing, models, culling, picking,
lights, shadows, level of detail, glow and bloom, particles, frame timings,
three kinds of water, text), each written to be read as example code
(Scenes/, one file per scene), plus the skia-graphite scene: drawing with
CodeBrix.GraphicsCore.Skia through Graphite straight onto the 3D frame's
texture, on the same GPU device and queue as Graphics3D, and the svg scene:
SVG documents loaded with CodeBrix.GraphicsCore.Svg and drawn the same way
(one of them running its own SMIL animation at the scene time). Every scene
shows the same HUD. The files worth reading for your own code:

    Rendering/FinalTarget.cs     one texture that is both a Graphics3D
                                 IWebGpuTextureTarget and a Graphite surface
    Rendering/DemoRenderer.cs    CreateGraphite(): SKGraphiteContext on the
                                 Graphics3D context's instance/device/queue
    Hosting/SdlWindowHandles.cs  SDL3 window -> X11 / Wayland native handles
                                 -> NativeWindowSource -> WebGPU surface
    Scenes/SkiaGraphiteScene.cs  paths, gradients, text, an uploaded image
    Scenes/SvgScene.cs           SKSvg documents (Assets/svg) on Graphite,
                                 SMIL animation, SVG text with the sample's
                                 Roboto font

It references src/CodeBrix.GraphicsCore.Graphics3D,
src/CodeBrix.GraphicsCore.Svg and src/CodeBrix.GraphicsCore.LinuxX64 by
ProjectReference (the natives arrive in
its output under runtimes/linux-x64/native/) and CodeBrix.Sdl3 by package; it
needs no SkiaSharp package. It is in the solution's Samples folder, is not
packable, and builds with the solution.

Run it live, in a window (Left / Right switch scenes, Space pauses, H hides
the HUD, Escape quits):

    dotnet run --project samples/GraphicsCoreDemo
    dotnet run --project samples/GraphicsCoreDemo -- --scene skia-graphite
    dotnet run --project samples/GraphicsCoreDemo -- --tour 5        (next scene every 5 s)
    dotnet run --project samples/GraphicsCoreDemo -- --seconds 10    (closes by itself)
    dotnet run --project samples/GraphicsCoreDemo -- --list          (the scene keys)

SDL picks the session's video driver: x11 under X11. In a Wayland session,
choose Wayland explicitly with either

    SDL_VIDEO_DRIVER=wayland dotnet run --project samples/GraphicsCoreDemo
    dotnet run --project samples/GraphicsCoreDemo -- --video-driver wayland

The first line printed names the driver and the window handles used.

Run it headless (no display needed), writing PNG files at a fixed time step
- the same command always gives the same pictures:

    dotnet run --project samples/GraphicsCoreDemo -- --headless out --scene all
    dotnet run --project samples/GraphicsCoreDemo -- --headless out --scene shadows --stills 1,4,7 --frames 48 --fps 24

Each scene writes out/<scene>/still-<T>s.png and out/<scene>/frames/. A
headless run exits with code 2 when WebGPU reported an error. --size WxH,
--no-hud and --timings work in both modes. Its assets (Kenney models, CC0;
Roboto, OFL; the svg scene's SVG documents, authored for it) are credited in
its README.md and in THIRD-PARTY-NOTICES.txt.


SAMPLE: HelloWorld
==================
    samples/HelloWorld/                (README.md inside)

"Hello World" in a window with the minimum of the stack: SDL3 opens the
window, Dawn makes the WebGPU device and the window's surface, and Graphite
draws the text straight into the surface's texture - no Graphics3D, no Svg.
It prints how long each start-up step took, measured from process start, up
to the first frame presented. It references src/CodeBrix.GraphicsCore and
src/CodeBrix.GraphicsCore.LinuxX64 by ProjectReference (CodeBrix.Sdl3 comes
with CodeBrix.GraphicsCore), and the published
CodeBrix.Platform.Fonts.Roboto.OflLicenseForever package for its font: the
build copies Roboto-Regular.ttf and the package's OFL.txt from the restored
package to Fonts/ in the output. It is in the solution's Samples folder, is
not packable, and builds with the solution.

    dotnet run --project samples/HelloWorld
    dotnet run --project samples/HelloWorld -- --exit-after-first-frame


NATIVE TOOLS
============
    graphicscore-native-tools/

The vendored sources (skia/, made by revendor.sh from vendor-pins.txt), our
patches, build files and WebGPU layer (patches/, codebrix/), the container
build (linux/) and the licence composition (licenses/) that produce the
native libraries the platform packages ship. See
graphicscore-native-tools/README.txt, linux/README.txt and
patches/codebrix/README.txt; MAINTAINER-README.txt (NATIVE LIBRARIES)
summarises them. build-scratch/ is a git-ignored working folder.


BINDING REGENERATION
====================
    tools/binding-regeneration/

The scripts that regenerate the WebGPU binding (the generated C# and the
native layer's tables) from CodeBrix.WebGpu's binding generator, trimmed to
this library's API. See tools/binding-regeneration/README.txt and
MAINTAINER-README.txt (THE WEBGPU LAYER).

TEST PROJECTS
=============
    tests/CodeBrix.GraphicsCore.Tests/
        Skia/, HarfBuzz/, Skottie/   drawing, shaping and animation tests
        WebGpu/                      the WebGPU binding on real devices
        Content/                     test fonts and animations (licences in
                                     THIRD-PARTY-NOTICES.txt)
        GraphicsCoreNativeLibrariesTests.cs, LinuxX64RuntimeTests.cs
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
        skipped on Linux (Common/LinuxTestGate.cs), and upstream's
        not-yet-passing cases carry Skip = "TODO".

xUnit v3; all three reference the LinuxX64 project, so the committed natives
are in their output. Run them as described in MAINTAINER-README.txt (TESTING).
