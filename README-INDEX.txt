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
      .NET: 2D drawing with SkiaSharp's API under other type names (CPU or
      Graphite on WebGPU), text shaping, vector animation and a WebGPU API on
      one GPU device. A library needs only this package. Also covers the
      platform packages an application adds, such as
      CodeBrix.GraphicsCore.LinuxX64.ApacheLicenseForever (native libraries,
      CodeBrix.Sdl3 for the window), and coming from SkiaSharp.
  src/CodeBrix.GraphicsCore.Graphics3D/AGENT-README.txt
      CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever - a 2D and 3D
      graphics layer over the WebGPU API of CodeBrix.GraphicsCore.
  src/CodeBrix.GraphicsCore.Svg/AGENT-README.txt
      CodeBrix.GraphicsCore.Svg.ApacheLicenseForever - SVG loading and
      rendering (hit testing, scene graph, SMIL animation, export) on
      CodeBrix.GraphicsCore's Skia API; CodeBrix.SkiaSvg on CodeBrix.GraphicsCore.

  src/CodeBrix.GraphicsCore.Android/AGENT-README.txt
      CodeBrix.GraphicsCore.Android.ApacheLicenseForever - the platform package
      of Android: what an Android application adds, how one GPU device is shared,
      presenting, and what is different from the desktop.

MAINTAINER AND EXTRAS
---------------------
  MAINTAINER-README.txt
      Building, testing, the native build, packaging,
      versioning and provenance notes for maintainers.
  EXTRAS-README.txt
      The sample applications, the native tools and the test projects.
  graphicscore-native-tools/README.txt
      How the native libraries are built: what is built, layout, the build
      steps, updating pins.
  graphicscore-native-tools/linux/README.txt
      The Linux container builds (x64, arm64, riscv64): prerequisites,
      options, outputs, gates.
  graphicscore-native-tools/macos/README.txt
      The macOS builds (osx-arm64, osx-x64, both on one Apple Silicon Mac):
      prerequisites, commands, outputs, gates, adopt.
  graphicscore-native-tools/windows/README.txt
      The Windows builds (win-x64, win-arm64, both on one Windows x64
      machine): prerequisites, commands, outputs, gates, adopt.
  graphicscore-native-tools/patches/codebrix/README.txt
      Each of this repository's own patches to the vendored sources, and why.
  tools/binding-regeneration/README.txt
      Regenerating the WebGPU binding from CodeBrix.WebGpu's generator.
  tests/CodeBrix.GraphicsCore.Svg.Tests/Externals/README.txt
      The resvg test corpus the Svg tests compare against: origin, pin, what
      was copied.
  src/CodeBrix.GraphicsCore.<Platform>/runtimes/<rid>/native/README.txt
      The native files each platform package ships (one per platform:
      LinuxX64, LinuxArm64, LinuxRiscv64, MacOSArm64, MacOSX64, WindowsX64,
      WindowsArm64).

SAMPLES
-------
  samples/GraphicsCoreDemo/README.md
      The GraphicsCoreDemo sample: what each scene shows, how Graphite and
      Graphics3D share one device, its Core library and its Linux / Windows /
      macOS heads, running it live (Wayland or X11 on Linux) and headless,
      credits.
  samples/HelloWorld/README.md
      The HelloWorld sample: "Hello World" in a window with the minimum of
      the stack (SDL3, WebGPU on Dawn, Graphite), timing its start-up; its
      Core library and its Linux / Windows / macOS heads.

GENERAL
-------
  README.md
      Human-facing overview shown on GitHub and nuget.org
      (CodeBrix.GraphicsCore's and the platform packages' package readme).
  src/CodeBrix.GraphicsCore.Graphics3D/README.md
      CodeBrix.GraphicsCore.Graphics3D's package readme.
  src/CodeBrix.GraphicsCore.Svg/README.md
      CodeBrix.GraphicsCore.Svg's package readme.
  src/CodeBrix.GraphicsCore.Android/README.md
      CodeBrix.GraphicsCore.Android's package readme.
  README-INDEX.txt
      This file.
  THIRD-PARTY-NOTICES.txt
      What came from where, and under which licences.
  src/CodeBrix.GraphicsCore.Android/THIRD-PARTY-NOTICES.txt
      The same for the Android package.

================================================================================
