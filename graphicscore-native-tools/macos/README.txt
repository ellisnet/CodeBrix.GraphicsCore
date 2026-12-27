macos/ - building the CodeBrix.GraphicsCore natives for macOS (osx-arm64, osx-x64)
==================================================================================

  ./build-osx-arm64.sh          build libCodeBrixSkia.dylib + libcodebrix_harfbuzz.dylib (osx-arm64)
                                and gate them
  ./build-osx-arm64.sh adopt    copy the last good build + the composed licence files + .provenance.txt
                                into src/CodeBrix.GraphicsCore.MacOSArm64/runtimes/osx-arm64/native/
  ./build-osx-x64.sh            the same for osx-x64
  ./build-osx-x64.sh adopt      ... into src/CodeBrix.GraphicsCore.MacOSX64/runtimes/osx-x64/native/

Both RIDs are built on ONE Apple Silicon Mac: osx-arm64 natively, osx-x64 cross-compiled (its
coexistence gate runs under Rosetta 2). An Intel Mac works too (osx-x64 native, osx-arm64
cross-compiled with that gate SKIPPED). Two THIN dylibs in two RID folders, never a universal
binary. Shape copied from CodeBrix.WebGpu's wgpu-native-tools/macos/.

WHAT IS BUILT
-------------
The same two libraries as on Linux (../README.txt), with the macOS backends:
  libCodeBrixSkia.dylib       Skia m159, Graphite on Dawn (Dawn's METAL backend only), CoreText
                              fonts, Skottie, the C API renamed codebrix_*, the WebGPU layer
                              (wgpu*). Exports exactly codebrix_* + the wgpu* names of
                              ../codebrix/webgpu/expected-exports.txt.
  libcodebrix_harfbuzz.dylib  HarfBuzz; exports exactly codebrix_hb_* (every public hb_* function).
Minimum macOS 11.0 for BOTH RIDs (pins.txt MACOS_DEPLOYMENT_TARGET). The C++ runtime is macOS's
own libc++ (a static C++ runtime is not possible on macOS). Each dylib is stripped (strip -x) and
then ad-hoc signed (codesign --sign -).

PREREQUISITES (the scripts check them and name what is missing; they never install anything)
-----------------------------------------------------------------------------------------------
  1. Xcode Command Line Tools (or Xcode):      xcode-select --install
     clang, ld, libtool, ar, nm, otool, lipo, strip, codesign, xcrun, patch, file, shasum and the
     macOS SDK.
  2. Python 3, 3.9 or newer - the Command Line Tools' /usr/bin/python3 is enough
     (or: brew install python).
  3. cmake 3.22 or newer, and ninja:          brew install cmake ninja
     (Skia's third_party/dawn/build_dawn.py builds Dawn with CMake + ninja.)
  4. gn at the revision ../linux/pins.env pins (GN_GIT_REVISION). The script looks at GN=<path>,
     then ../build-scratch/tools/macos/gn, then PATH, and checks `gn --version`. When it is
     missing the script prints these steps (Apple Silicon; an Intel Mac uses the mac-amd64 URL
     and sha256 in pins.txt):
         mkdir -p ../build-scratch/tools/macos && cd ../build-scratch/tools/macos
         curl -fL -o gn.zip "https://chrome-infra-packages.appspot.com/dl/gn/gn/mac-arm64/+/git_revision:dc390672c2b73f5bd3f72fff33a00bb12f88c1d6"
         shasum -a 256 gn.zip    # 63712cd01b91b10c76e9fe46499f2598c630eacad28ad89f3bd6ef31e84591a0
         unzip -o gn.zip gn && chmod 755 gn && rm gn.zip
         ./gn --version          # ... (dc390672c2b7)
  5. Optional, for the coexistence gate: SkiaSharp.NativeAssets.macOS and
     HarfBuzzSharp.NativeAssets.macOS at the versions in ../linux/pins.env
     (COEXIST_SKIASHARP_VERSION / COEXIST_HARFBUZZSHARP_VERSION) in the NuGet cache - restore them
     in any scratch project. Without them that one gate is SKIPPED.
  6. Optional, for osx-x64's coexistence gate on Apple Silicon: Rosetta 2
     (softwareupdate --install-rosetta).
Disk: ../build-scratch/ holds the scratch Skia tree and one build folder per RID (allow a few GB).

FILES
-----
  pins.txt            the macOS-only pins: deployment target, gn CIPD URLs + zip sha256, tool
                      floors, the dylib names (the shared pins are read from ../linux/pins.env)
  build-common.sh     the build, the gate, BUILD-INFO.txt, adopt (sourced by the two scripts)
  build-osx-arm64.sh, build-osx-x64.sh   one per RID

HOW THE BUILD WORKS
-------------------
  1. ../codebrix/tools/prepare_source.py mirrors ../skia/ into ../build-scratch/skia/ and applies
     ../patches/codebrix/ (0010 adapts Skia's Dawn build to macOS; 0011 drops Skia's malformed
     -Wl,macosx_version_min= link flag, which Xcode 27's linker refuses) and the WebGPU layer's
     Dawn patches; ../codebrix/ is overlaid. gen_c_api_exports.py writes the codebrix_ rename header and
     the expected export list into ../build-scratch/gen-macos/.
  2. gn gen ../build-scratch/skia/out/<rid> with the Linux feature set and the macOS backends
     (target_os="mac", Dawn Metal only, skia_use_fonthost_mac, no fontconfig/FreeType - the args
     are printed and recorded in BUILD-INFO.txt); ninja builds both libraries. Dawn is built by
     CMake for MACOSX_DEPLOYMENT_TARGET=11.0 and CMAKE_OSX_ARCHITECTURES=<arch>.
  3. Export control (../codebrix/BUILD.gn): ld -exported_symbols_list with exactly the expected
     names (+ -u for every C API name, so libskia.a's members are loaded); HarfBuzz's public hb_*
     functions get codebrix_hb_* aliases (-alias_list) and only the aliases are exported.
  4. Strip, sign, gate, BUILD-INFO.txt. Nothing is fetched at any step (no git-sync-deps, no
     fetch-gn, DAWN_FETCH_DEPENDENCIES=OFF). GIT_CEILING_DIRECTORIES stops git at build-scratch/,
     so Dawn's version generator does not take this repository's commit for Dawn's (it writes the
     all-zero kDawnVersion of the committed dawn_version.h, as the Linux and Windows builds do).

OPTIONS (environment variables)
-------------------------------
  JOBS=<n>                    parallel jobs (default: all cores)
  NINJA_FLAGS="-k 0"          keep going after a compile error
  GN=<path>                   the gn binary to use
  SKIASHARP_NATIVES=<dir>     folder holding libSkiaSharp.dylib + libHarfBuzzSharp.dylib for the
                              coexistence gate (default: the NuGet cache, $NUGET_PACKAGES honoured)

OUTPUT (../build-scratch/output/<rid>/, git-ignored)
----------------------------------------------------
  libCodeBrixSkia.dylib, libcodebrix_harfbuzz.dylib   stripped + ad-hoc signed; what the package ships
  BUILD-INFO.txt     toolchain (clang, SDK, cmake, ninja, gn + its sha256, python), pins, patches,
                     gn args, sizes, sha256, LC_UUID, dependencies, gate results
  unstripped/        the pre-strip twins (crash triage; an official build has no DWARF, so there
                     is no dSYM), export lists, expected lists, the C# entry-point list, the ninja
                     log, gates.txt
  include/dawn/      Dawn's generated webgpu.h / dawn_version.h (compared with the committed copy)

GATES (all must pass or be SKIPPED; adopt refuses a build with a failed gate)
-----------------------------------------------------------------------------
  * Thin Mach-O of the RID's architecture.
  * libCodeBrixSkia exports exactly codebrix_<every SK_C_API / SK_X_API function minus gr_*> plus
    exactly the WebGPU layer's wgpu* names - nothing else; no gr_* function is in it at all.
  * libcodebrix_harfbuzz exports exactly codebrix_<every public hb_* function> - nothing else.
  * Every native function the C# in src/CodeBrix.GraphicsCore.Desktop imports
    (EntryPoint = "...") is exported by its library; finding no import there fails too.
  * Dependencies: /usr/lib (libSystem, libc++, libobjc) and /System/Library/Frameworks only;
    install name @rpath/<file>; no LC_RPATH.
  * Minimum macOS 11.0 in both dylibs AND in every object of Dawn's archive.
  * Valid code signature (ad-hoc) after stripping.
  * Dawn's CMake configuration (cmake_dawn/CMakeCache.txt): Metal on; Vulkan, D3D11, D3D12,
    OpenGL/GLES off; SPIR-V reader on; no dependency fetching; the deployment target; the arch.
  * The native-module headers compile as C11 and C++17; Dawn's generated dawn/webgpu.h and
    dawn_version.h equal the committed codebrix/webgpu/include-dawn/ copies.
  * Coexistence: ../linux/coexistence-check.c (plain dlopen/dlsym, compiled for the RID's arch)
    loads SkiaSharp's libSkiaSharp.dylib and libHarfBuzzSharp.dylib FIRST (RTLD_GLOBAL), then
    ours; each Skia draws and reads a pixel back, each HarfBuzz fills a buffer, ours creates a
    WebGPU instance, and ours exports no unprefixed sk_* / hb_* name. SKIPPED when SkiaSharp's
    natives are not in the NuGet cache or the Mac cannot execute the RID's code.
  * [info] the number of Dawn compile warnings about an API newer than macOS 11.0 used without an
    availability check (-Wunguarded-availability-new), also in BUILD-INFO.txt.
