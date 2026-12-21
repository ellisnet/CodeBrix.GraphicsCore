runtimes/win-arm64/native/ - the shipped native libraries for Windows arm64
===========================================================================

This folder holds the four files the CodeBrix.GraphicsCore.WindowsArm64 package
ships, packed into the standard NuGet runtimes/win-arm64/native/ folder:

  CodeBrixSkia.dll
      The GPU renderer and the WebGPU implementation in one library. The
      managed code in CodeBrix.GraphicsCore calls it; applications never call
      it directly.

  LICENSE-CodeBrixSkia.txt
      The composed licence text for that library: its own licence and the
      licence of every third-party component compiled into it.

  codebrix_harfbuzz.dll
      The text-shaping library.

  LICENSE-CodeBrixHarfBuzz.txt
      The licence text for that library.

They are built by the scripts in graphicscore-native-tools/windows/ (run on
Windows; see the README.txt there) and adopted into this folder; see
graphicscore-native-tools/README.txt. This README.txt is never packed.
