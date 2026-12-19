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

The WebGPU layer may carry its own Dawn patches in codebrix/webgpu/dawn-patches/ (diff paths
relative to third_party/externals/dawn); the build applies them after these when the layer is
built. They are documented there.
