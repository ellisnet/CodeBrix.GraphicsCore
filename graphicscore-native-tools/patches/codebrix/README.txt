patches/codebrix/ - CodeBrix.GraphicsCore's own changes to the vendored sources
==============================================================================

The vendored tree (graphicscore-native-tools/skia/) is never edited: it stays exactly what
revendor.sh produces. Every change the native build needs is a patch here, applied IN ORDER by
codebrix/tools/prepare_source.py to the scratch copy the build compiles
(build-scratch/skia/). Each patch starts with a header saying what it changes and why; the diff
paths are relative to skia/ (patch -p1). The build stops if a patch no longer applies (after a
pin update: rework the patch, or drop it when upstream has made it unnecessary).

(patches/skia/ is different: those are three upstream Google chrome/m159 fixes, applied by
revendor.sh and therefore part of the vendored tree.)

  0001-dawn-build-from-vendored-trees-only.patch
      third_party/dawn/cmake_utils.py, build_dawn.py. Skia's Dawn build insists on egl-registry,
      opengl-registry, glslang and swiftshader checkouts that are not vendored and not compiled
      (OpenGL/GLES backends, Tint GLSL validator/command-line tools, SwiftShader are all off);
      also: Wayland surface support explicit, position-independent code, hidden visibility and
      per-function sections for Dawn, so it links statically into a shared library that exports
      nothing of Dawn's own; -mretpoline on x64 (Spectre v2 mitigation, as SkiaSharp's x64 Linux
      build compiles its native code - Skia itself gets it from linux/container-build.sh).

  0002-c-api-without-ganesh-gr-context.patch
      gn/core.gni. Ganesh is removed: the Ganesh C API (include/c/gr_context.h,
      src/c/gr_context.cpp - every gr_* function) is not compiled at all.

  0003-skresources-without-experimental-ffmpeg.patch
      modules/skresources/BUILD.gn. Drops the dependency on //experimental/ffmpeg:video_decoder
      (empty unless FFmpeg video assets are enabled; experimental/ is not vendored).

  0004-spirv-tools-vul-without-trimmed-folders.patch
      SPIRV-Tools and Vulkan-Utility-Libraries CMakeLists.txt. Their test/ and scripts/ folders
      are trimmed by revendor.sh but added unconditionally; the add_subdirectory() calls become
      conditional on the folder existing.

  0005-c-api-without-ganesh.patch
      src/c/sk_image.cpp, src/c/sk_surface.cpp. The C API functions that call Ganesh-only code
      keep existing (the export list stays "every C API function minus gr_*") but, through
      mono/skia's own SK_ONLY_GPU(...) macro, return nullptr without Ganesh;
      sk_image_is_valid / sk_image_make_subset use a null recorder (raster / CPU) and
      sk_image_make_with_filter filters on the CPU - what each already did for a null context.

  0006-core-depends-on-dawn-for-c-api.patch
      BUILD.gn. Skia's :core (which holds the C API, including src/c/sk_graphite_dawn.cpp) now
      depends on //third_party/dawn when skia_use_dawn is set, so Dawn's generated
      webgpu/webgpu_cpp.h is on its include path and built first.

  0007-dawn-cmake-cpu-name-for-riscv64.patch
      third_party/dawn/cmake_utils.py. The Linux table that maps GN's target_cpu to CMake's
      processor name had no riscv64 entry (build_dawn.py stopped with KeyError: 'riscv64');
      adds "riscv64". Nothing changes for the other architectures.

The WebGPU layer may carry its own Dawn patches in codebrix/webgpu/dawn-patches/ (diff paths
relative to third_party/externals/dawn); the build applies them after these when the layer is
built. They are documented there.

  0010-dawn-build-for-macos-and-windows.patch
      third_party/dawn/build_dawn.py, cmake_utils.py, BUILD.gn - macOS and Windows only (every
      change sits in a macOS-only or Windows-only branch; Linux runs the code it ran before).
      macOS: Dawn built for MACOSX_DEPLOYMENT_TARGET (11.0) instead of Dawn's CMake default 12.0,
      Tint's SPIR-V reader on (wgpuDeviceCreateShaderModuleSpirV, as on Linux), hidden visibility
      and per-function sections (as on Linux), and only -Wunguarded-availability-new kept of the
      warnings (counted into BUILD-INFO.txt). Windows: SPIR-V reader on; clang-cl given
      --target=arm64-pc-windows-msvc for win-arm64 (cross-compiled on x64); DAWN_SUPPORTS_CXX_MODULES
      preset OFF (CMake cannot scan C++20 modules for clang-cl); rc.exe / mt.exe from
      the HOST's SDK folder (the arm64 ones cannot run on x64); spaces escaped in Dawn's depfile;
      no /WHOLEARCHIVE:dawn_combined.lib (it would force Dawn's own wgpu* entry points in beside
      the WebGPU layer's - duplicate symbols). Applies after 0001, whose text it extends.

  0011-skia-mac-link-without-malformed-version-flag.patch
      gn/skia/BUILD.gn - macOS only (the line sits inside `if (is_mac)`). Skia passes every macOS
      link "-Wl,macosx_version_min=<min>" (no leading dash, no comma); Xcode 27's linker
      (ld-27200) reads the bare "macosx_version_min=11.0" as an input file and stops. The flag is
      dropped: the "-target <arch>-apple-macos<min>" of the same block already sets the minimum
      macOS, which the macOS gate checks (11.0 in both dylibs).

  0012-graphite-dawn-reports-a-lost-device.patch
      src/gpu/graphite/dawn/DawnSharedContext.cpp, DawnSharedContext.h. Graphite's Dawn context
      never said that its device was lost (sk_graphite_context_is_device_lost, the C#'s
      GfxGpuContext.IsDeviceLost); it now asks Dawn, which keeps the state. Nothing in Graphite's
      Dawn code reads the answer, so drawing does not change.
