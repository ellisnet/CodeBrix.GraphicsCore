linux/ - building the CodeBrix.GraphicsCore natives for Linux (x64, arm64, riscv64)
=====================================================================================

  ./build.sh <arch>          build libCodeBrixSkia.so + libcodebrix_harfbuzz.so for linux-<arch> and
                             gate them; <arch> is x64 (the default), arm64 or riscv64; "all" builds
                             the three in turn
  ./build.sh adopt <arch>    copy the last good <arch> build + the composed licence files into its
                             platform package (+ .provenance.txt):
                               x64     src/CodeBrix.GraphicsCore.LinuxX64/runtimes/linux-x64/native/
                               arm64   src/CodeBrix.GraphicsCore.LinuxArm64/runtimes/linux-arm64/native/
                               riscv64 src/CodeBrix.GraphicsCore.LinuxRiscv64/runtimes/linux-riscv64/native/
                             ("adopt all" adopts the three)

Shape copied from CodeBrix.Sdl3's sdl3-native-tools/linux/ (build.sh, container-build.sh,
Containerfile.<arch>, pins.env).

PREREQUISITES
-------------
  An x86_64 Linux host with podman (default) or docker. For arm64 and riscv64 the host also needs
  qemu-user emulation registered with binfmt_misc (Debian: sudo apt install qemu-user-binfmt); on
  an arm64 or riscv64 host that architecture's image runs natively instead. Nothing else: the
  compiler, gn, ninja, cmake and every header live in the build images; every source lives in
  ../skia/. This script installs nothing on the host; a missing engine or emulator is named, with
  the command to install it.
  Disk: about 1 GB of build-scratch/ per architecture plus one image per architecture (about
  2.5 GB each). A first x64 build on 24 cores takes under five minutes (after the image exists);
  incremental builds take one or two. Under qemu-user emulation a first arm64 or riscv64 build
  takes far longer (each compile runs emulated).

FILES
-----
  pins.env              every build-machine pin: base images (by digest), cmake/ninja versions, gn
                        revision + per-architecture sha256, the dnf package list, the gate limits
                        (glibc floor per architecture, allowed NEEDED entries), the SkiaSharp
                        versions the coexistence gate loads
  Containerfile.x86_64  the build images codebrix-graphicscore-build-<x86_64|aarch64|riscv64>:
  Containerfile.aarch64   manylinux_2_28_x86_64 / manylinux_2_28_aarch64 (AlmaLinux 8, glibc 2.28)
  Containerfile.riscv64   or manylinux_2_39_riscv64 (Rocky Linux 10, glibc 2.39) + clang/lld/llvm
                        (dnf) + fontconfig/X11/xcb/wayland/xkbcommon/libdrm headers + cmake/ninja
                        (pip) + gn (CIPD, the architecture's own build, sha256-checked). Building
                        one is the ONE networked step; it records the exact package and tool
                        versions in the image (copied into every BUILD-INFO.txt).
  build.sh              host side: builds the image if needed, then runs container-build.sh with
                        --network none, mounting ../ as /work, src/CodeBrix.GraphicsCore.Desktop
                        read-only as /csharp (for the import gate) and SkiaSharp's two natives
                        read-only as /skiasharp (for the coexistence gate)
  container-build.sh    container side: scratch tree, export lists, gn gen, ninja, strip, gates,
                        BUILD-INFO.txt
  coexistence-check.c   the coexistence gate's program (compiled and run inside the container)

OPTIONS (environment variables of build.sh)
-------------------------------------------
  CONTAINER_ENGINE=podman|docker    FORCE_IMAGE_REBUILD=1    JOBS=<n>
  NINJA_FLAGS="-k 0"                keep going after a compile error (see every error at once)
  SKIASHARP_NATIVES=<dir>           folder with libSkiaSharp.so + libHarfBuzzSharp.so for the
                                    coexistence gate, for the architecture being built (default:
                                    the linux-<arch> natives of SkiaSharp.NativeAssets.Linux and
                                    HarfBuzzSharp.NativeAssets.Linux at the versions in pins.env,
                                    from ~/.nuget/packages; when absent the gate is SKIPPED)
  CODEBRIX_WITHOUT_WEBGPU_LAYER=1   build without codebrix/webgpu/ (interim: Dawn's own dawn_proc
                                    wgpu* entry points, pointed at dawn::native's proc table)

OUTPUT (build-scratch/output/linux-<arch>/, git-ignored)
-----------------------------------------------------
  libCodeBrixSkia.so, libcodebrix_harfbuzz.so   stripped; what the package ships
  BUILD-INFO.txt                                 image, toolchain, package versions, pins,
                                                 patches, gn args, sizes, sha256, gate results
  unstripped/                                    pre-strip twins (crash triage), export lists,
                                                 expected lists, the C# entry-point list, gates.txt

GATES (all must pass; build.sh adopt refuses a build with a failed gate)
------------------------------------------------------------------------
  * libCodeBrixSkia exports exactly codebrix_<every SK_C_API / SK_X_API function minus gr_*>
    plus exactly the wgpu* names of codebrix/webgpu/expected-exports.txt - nothing else; no gr_*
    function is in the library at all.
  * libcodebrix_harfbuzz exports exactly codebrix_<every public hb_* function> - nothing else.
  * Every native function the C# in src/CodeBrix.GraphicsCore.Desktop imports (each
    EntryPoint = "...") is exported by its library (a missing one would be an
    EntryPointNotFoundException); finding no import there fails too.
  * NEEDED entries only from pins.env's allowed lists (glibc libraries; libfontconfig.so.1 for
    libCodeBrixSkia); highest GLIBC_ symbol version <= the architecture's floor (2.28 for x64 and
    arm64, 2.39 for riscv64); no GLIBCXX_/CXXABI_/GCC_ versions (the C++ runtime is static);
    libvulkan is never linked (Dawn loads it at run time); libCodeBrixSkia is linked -Bsymbolic.
  * Coexistence: SkiaSharp's libSkiaSharp.so and libHarfBuzzSharp.so are loaded FIRST with
    RTLD_GLOBAL, then ours; each Skia draws into a raster surface and reads the pixel back, each
    HarfBuzz fills a buffer, ours creates and releases a WebGPU instance, and ours exports no
    unprefixed sk_* / hb_* name.

THE BARE-HOST ROUTE
-------------------
  Not supported: the container fixes the glibc floor and the toolchain. To investigate a build
  by hand, run the image interactively with the same mounts:
    podman run --rm -it --network none -v "$PWD/..":/work:Z codebrix-graphicscore-build-x86_64 bash
  (codebrix-graphicscore-build-aarch64 / -riscv64 with --platform linux/arm64 / linux/riscv64 for
  the other two).
