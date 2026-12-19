================================================================================
README-INDEX: CodeBrix.GraphicsCore
Map of the README files in this repository
================================================================================

If you are an AI coding agent: find the NuGet package you are consuming below
and read its AGENT-README file in full. Read MAINTAINER-README.txt only if you
are changing this repository itself.

AGENT-README FILES (consumer documentation, one per NuGet package)
------------------------------------------------------------------
  AGENT-README.txt
      CodeBrix.GraphicsCore.ApacheLicenseForever - a GPU graphics stack for
      .NET: 2D drawing with SkiaSharp's API (CPU or Graphite on WebGPU), text
      shaping, vector animation and a WebGPU API on one GPU device, in a
      CodeBrix.Sdl3 window. Also covers the platform packages, such as
      CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever.
  src/CodeBrix.GraphicsCore.Graphics3D/AGENT-README.txt
      CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever - a 2D and 3D
      graphics layer over the WebGPU API of CodeBrix.GraphicsCore.
  src/CodeBrix.GraphicsCore.Svg/AGENT-README.txt
      CodeBrix.GraphicsCore.Svg.ApacheLicenseForever - SVG loading and
      rendering (hit testing, scene graph, SMIL animation, export) on
      CodeBrix.GraphicsCore's Skia API; CodeBrix.SkiaSvg on CodeBrix.GraphicsCore.

MAINTAINER AND EXTRAS
---------------------
  MAINTAINER-README.txt
      Building, testing, the native build, the local feed, packaging,
      versioning and provenance notes for maintainers.
  EXTRAS-README.txt
      The sample application, the native tools and the test projects.
  graphicscore-native-tools/README.txt
      How the native libraries are built: what is built, layout, the build
      steps, updating pins.
  graphicscore-native-tools/linux/README.txt
      The Linux x64 container build: prerequisites, options, outputs, gates.
  graphicscore-native-tools/patches/codebrix/README.txt
      Each of this repository's own patches to the vendored sources, and why.
  tools/binding-regeneration/README.txt
      Regenerating the WebGPU binding from CodeBrix.WebGpu's generator.
  tests/CodeBrix.GraphicsCore.Svg.Tests/Externals/README.txt
      The resvg test corpus the Svg tests compare against: origin, pin, what
      was copied.
  src/CodeBrix.GraphicsCore.LinuxX64/runtimes/linux-x64/native/README.txt
      The native files the Linux x64 platform package ships.

SAMPLES
-------
  samples/GraphicsCoreDemo/README.md
      The GraphicsCoreDemo sample: what each scene shows, how Graphite and
      Graphics3D share one device, running it live (X11 / Wayland) and
      headless, credits.
  samples/HelloWorld/README.md
      The HelloWorld sample: "Hello World" in a window with the minimum of
      the stack (SDL3, WebGPU on Dawn, Graphite), timing its start-up.

GENERAL
-------
  README.md
      Human-facing overview shown on GitHub and nuget.org
      (CodeBrix.GraphicsCore's and the platform packages' package readme).
  src/CodeBrix.GraphicsCore.Graphics3D/README.md
      CodeBrix.GraphicsCore.Graphics3D's package readme.
  src/CodeBrix.GraphicsCore.Svg/README.md
      CodeBrix.GraphicsCore.Svg's package readme.
  README-INDEX.txt
      This file.
  THIRD-PARTY-NOTICES.txt
      What came from where, and under which licences.

================================================================================
