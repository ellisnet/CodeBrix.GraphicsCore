runtimes/linux-riscv64/native/ - the shipped native libraries for Linux riscv64
===============================================================================

This folder holds the native files the CodeBrix.GraphicsCore.LinuxRiscv64 package
ships, packed into the standard NuGet runtimes/linux-riscv64/native/ folder:

  libCodeBrixSkia.so
      The GPU renderer and the WebGPU implementation in one library.
      CodeBrix.GraphicsCore calls it through CodeBrix.GraphicsCore.Desktop.dll,
      which the package also carries; applications never call it directly.

  LICENSE-CodeBrixSkia.txt
      The composed licence text for that library: its own licence and the
      licence of every third-party component compiled into it.

  libcodebrix_harfbuzz.so
      The text-shaping library.

  LICENSE-CodeBrixHarfBuzz.txt
      The licence text for that library.

They are built by graphicscore-native-tools/linux/build.sh riscv64 (a
manylinux_2_39_riscv64 container build with the network off) and adopted into
this folder; see graphicscore-native-tools/README.txt. This README.txt is
never packed.
