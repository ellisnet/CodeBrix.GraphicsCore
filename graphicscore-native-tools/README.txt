graphicscore-native-tools/ - how the CodeBrix.GraphicsCore native libraries are built
=====================================================================================

Everything needed to build the native libraries of CodeBrix.GraphicsCore is in this folder. The
build reaches nothing outside this repository: on Linux the only networked step is building the
build machine (a container image), and the library build runs with the network switched off; on
macOS and Windows the build runs on the machine itself, with tools the maintainer installs, and
has no step that fetches anything (no git-sync-deps, no fetch-gn, DAWN_FETCH_DEPENDENCIES=OFF).

WHAT IS BUILT
-------------
  libCodeBrixSkia.so       (P/Invoke name "CodeBrixSkia")
      Skia milestone 159 with the Graphite GPU backend on Dawn (Ganesh is not built), Skottie
      with its scene graph and resource modules, Skia's C API (mono/skia's, the one SkiaSharp
      uses) with every export renamed codebrix_<name>, Dawn + Tint (Vulkan backend, X11 and
      Wayland surfaces) linked statically and hidden, and the CodeBrix WebGPU layer
      (codebrix/webgpu/) exporting the wgpu* API on Dawn. Exports: codebrix_* and wgpu* only.
  libcodebrix_harfbuzz.so  (P/Invoke name "codebrix_harfbuzz")
      HarfBuzz built as SkiaSharp's HarfBuzzSharp native is, with every public hb_* function
      renamed codebrix_hb_*. Exports: codebrix_hb_* only.
  LICENSE-CodeBrixSkia.txt, LICENSE-CodeBrixHarfBuzz.txt
      the composed licence of everything in each library (licenses/; per platform).

  Per platform (the C# loads "CodeBrixSkia" / "codebrix_harfbuzz"):
    linux-x64, linux-arm64, linux-riscv64
                          libCodeBrixSkia.so     libcodebrix_harfbuzz.so    Dawn: Vulkan    fonts: fontconfig
    osx-arm64, osx-x64    libCodeBrixSkia.dylib  libcodebrix_harfbuzz.dylib Dawn: Metal     fonts: CoreText
    win-x64, win-arm64    CodeBrixSkia.dll       codebrix_harfbuzz.dll      Dawn: D3D12     fonts: DirectWrite
  macOS: minimum macOS 11.0, ad-hoc signed, the system's libc++. Windows: static C runtime (/MT),
  FXC (d3dcompiler_47.dll, part of Windows) as the only shader compiler - no DXC.

Both libraries can live in one process with SkiaSharp's own libSkiaSharp / libHarfBuzzSharp:
different file names, different exported names, hidden third-party code, -Bsymbolic (Linux) /
two-level namespace (macOS) / per-DLL imports (Windows). A gate proves it on every build that
can execute the RID's code.

QUICK START (Linux x86_64 host; podman or docker; nothing else)
-----------------------------------------------------------------
  linux/build.sh x64        build linux-x64 into build-scratch/output/linux-x64/ and run every gate
                            (arm64 and riscv64 the same, under qemu-user emulation; all = the three)
  linux/build.sh adopt x64  copy the result + licence files into
                            src/CodeBrix.GraphicsCore.LinuxX64/runtimes/linux-x64/native/
                            (adopt arm64 / riscv64 / all likewise)
The first build is the long one (Dawn/Tint dominate; the emulated arm64 and riscv64 builds take
much longer than x64's); later builds are incremental because build-scratch/ is kept.
See linux/README.txt for options and details.

QUICK START (macOS: one Apple Silicon Mac builds both RIDs)
-------------------------------------------------------------
  Xcode Command Line Tools, Python 3 (>= 3.9), cmake (>= 3.22), ninja, gn at the pinned revision
  (macos/README.txt PREREQUISITES; the scripts name anything missing and install nothing).
  macos/build-osx-arm64.sh          build osx-arm64 into build-scratch/output/osx-arm64/ + every gate
  macos/build-osx-arm64.sh adopt    copy it + licence files into src/CodeBrix.GraphicsCore.MacOSArm64/runtimes/osx-arm64/native/
  macos/build-osx-x64.sh            osx-x64 (cross-compiled; coexistence gate under Rosetta 2)
  macos/build-osx-x64.sh adopt      ... into src/CodeBrix.GraphicsCore.MacOSX64/runtimes/osx-x64/native/

QUICK START (Windows: one x64 machine builds both RIDs)
---------------------------------------------------------
  Visual Studio 2022+ / Build Tools (C++ x64 + ARM64 tools, Windows SDK >= 10.0.22621), LLVM,
  Python 3 (>= 3.9), cmake (>= 3.22), ninja, Git for Windows, gn.exe at the pinned revision
  (windows/README.txt PREREQUISITES; the scripts name anything missing and install nothing).
  windows\build-win-x64.ps1           build win-x64 into build-scratch\output\win-x64\ + every gate
  windows\build-win-x64.ps1 adopt     copy it + licence files into src\CodeBrix.GraphicsCore.WindowsX64\runtimes\win-x64\native\
  windows\build-win-arm64.ps1         win-arm64 (cross-compiled; the coexistence gate is SKIPPED on x64)
  windows\build-win-arm64.ps1 adopt   ... into src\CodeBrix.GraphicsCore.WindowsArm64\runtimes\win-arm64\native\

LAYOUT
------
  skia/                vendored sources: mono/skia (the SkiaSharp Skia) + three Google chrome/m159
                       fixes, with Dawn and every dependency under skia/third_party/externals/<name>.
                       Made by revendor.sh from vendor-pins.txt. NEVER edited by hand and never
                       modified by the build: it must stay exactly what revendor.sh produces, without
                       the files of REMOVED-UPSTREAM-FILES.txt.
  vendor-pins.txt      every vendored tree and its exact commit (read by revendor.sh)
  revendor.sh          the only script that uses the network for SOURCES: re-creates skia/
  patches/skia/        the three Google m159 fixes, applied by revendor.sh (part of skia/)
  patches/codebrix/    OUR changes to the vendored sources, applied by the build to a scratch copy
                       (see patches/codebrix/README.txt for each one and why)
  codebrix/            our own build files, copied into the scratch tree as //codebrix:
                         BUILD.gn, dotfile.gn   the GN root defining the two libraries
                         tools/                 prepare_source.py (scratch copy), gen_c_api_exports.py
                                                (codebrix_ rename + version script),
                                                rename_hb_archive.py (codebrix_hb_ rename, Linux),
                                                export_lists.py (the export files of macOS and
                                                Windows: exported-symbols lists, -alias_list, .def)
                         interim/               used only when codebrix/webgpu/ is absent
                         webgpu/                the WebGPU layer (C++ on Dawn; webgpu_layer.gni)
  linux/               the container build: Containerfile.<arch>, pins.env, build.sh,
                       container-build.sh, coexistence-check.c (the coexistence gate's program on
                       every platform), README.txt
  macos/               the macOS build: pins.txt, build-common.sh, build-osx-arm64.sh,
                       build-osx-x64.sh, README.txt
  windows/             the Windows build: pins.txt, build-common.ps1, build-win-x64.ps1,
                       build-win-arm64.ps1, compat/dlfcn.h, README.txt
  licenses/            components.tsv (every third-party component in each library) and
                       compose-licenses.sh (writes LICENSE-CodeBrixSkia.txt / LICENSE-CodeBrixHarfBuzz.txt;
                       --platform macos|windows composes those platforms' files at adopt time)
  build-scratch/       git-ignored working folder (scratch tree, ninja output, results)
  UPSTREAM.txt         where every pin comes from
  REMOVED-UPSTREAM-FILES.txt
                       the CI and AI-agent files deleted from skia/ after revendor.sh made it
  BUILD-PROVENANCE.txt the record of the builds that produced the committed Linux binaries (macOS and
                       Windows: .provenance.txt beside the binaries in each platform project)

HOW THE BUILD WORKS
-------------------
  1. codebrix/tools/prepare_source.py mirrors skia/ into build-scratch/skia/ (time stamps kept, so
     ninja rebuilds only what changed), applies patches/codebrix/*.patch (and the WebGPU layer's
     codebrix/webgpu/dawn-patches/*.patch, relative to Dawn) and overlays codebrix/.
  2. codebrix/tools/gen_c_api_exports.py reads every SK_C_API function in include/c/*.h and
     SK_X_API function in include/xamarin/*.h, leaves out the Ganesh gr_* API, and writes a
     forced-include header (#define sk_x codebrix_sk_x), the linker version script and the
     expected export list. The vendored C API compiles unchanged and defines the prefixed names.
  3. gn gen with codebrix/dotfile.gn (root //codebrix) and the arguments in
     linux/container-build.sh (official build, Graphite + Dawn, no Ganesh/GL/Vulkan-Ganesh, no ICU,
     no HarfBuzz inside Skia, every dependency from the vendored tree, SkiaSharp's extra defines);
     ninja builds Skia, the C API, Dawn (through Skia's third_party/dawn/build_dawn.py, CMake),
     the WebGPU layer and HarfBuzz. clang + lld; libstdc++/libgcc linked statically.
     macOS (macos/build-common.sh) and Windows (windows/build-common.ps1) run the same steps with
     the platform's backend, font manager and toolchain (Apple clang + ld; clang-cl + lld-link),
     their args printed and recorded in BUILD-INFO.txt; patches/codebrix/0010 adapts Skia's Dawn
     build to them.
  4. The libraries are stripped and gated (exported names == expected lists; every function the
     C# in src/CodeBrix.GraphicsCore.Desktop imports is exported; NEEDED only glibc + libfontconfig;
     glibc floor 2.28 (riscv64: 2.39); no C++ runtime versions; no libvulkan link;
     -Bsymbolic; coexistence with SkiaSharp's natives in one process). macOS and Windows have the same export, C# import and
     coexistence gates, plus their own: macOS - thin arch, system-only dependencies, minimum
     macOS 11.0 (also in every Dawn object), valid signature; Windows - PE machine type, system-only
     imports (no Visual C++ runtime, no DXC), Dawn configured D3D12-only with the static runtime.

UPDATING
--------
  New Skia/Dawn/dependency pin: edit vendor-pins.txt, run revendor.sh (network), delete the
  files of REMOVED-UPSTREAM-FILES.txt again (revendor.sh brings them back), rebuild; every patch in
  patches/codebrix/ must still apply (the build stops if one does not); update
  UPSTREAM.txt, licenses/components.tsv (+ compose-licenses.sh), BUILD-PROVENANCE.txt and the
  repository's THIRD-PARTY-NOTICES.txt.
  New build-machine tool versions: edit linux/pins.env, then FORCE_IMAGE_REBUILD=1 linux/build.sh.
  macOS / Windows: macos/pins.txt and windows/pins.txt (the gn revision and the coexistence
  versions they share are read from linux/pins.env).
