runtimes/osx-arm64/native/ - the shipped native libraries for macOS arm64 (Apple Silicon)
=========================================================================================

This folder holds the native files the CodeBrix.GraphicsCore.MacOSArm64 package
ships, packed into the standard NuGet runtimes/osx-arm64/native/ folder:

  libCodeBrixSkia.dylib
      The GPU renderer and the WebGPU implementation in one library.
      CodeBrix.GraphicsCore calls it through CodeBrix.GraphicsCore.Desktop.dll,
      which the package also carries; applications never call it directly.

  LICENSE-CodeBrixSkia.txt
      The composed licence text for that library: its own licence and the
      licence of every third-party component compiled into it.

  libcodebrix_harfbuzz.dylib
      The text-shaping library.

  LICENSE-CodeBrixHarfBuzz.txt
      The licence text for that library.

They are built by the scripts in graphicscore-native-tools/macos/ (run on a
Mac; see the README.txt there) and adopted into this folder; see
graphicscore-native-tools/README.txt. This README.txt is never packed.
