patches/codebrix/ - CodeBrix.GraphicsCore's own changes to the vendored sources
==============================================================================

The vendored tree (graphicscore-native-tools/skia/) is never edited: it stays exactly what
revendor.sh produces, without the files of REMOVED-UPSTREAM-FILES.txt. Every change the native
build needs is a patch here, applied IN ORDER by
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
built. Each has a header that says what it changes and why.

  0010-dawn-build-for-macos-and-windows.patch
      third_party/dawn/build_dawn.py, cmake_utils.py, BUILD.gn - macOS and Windows only (every
      change sits in a macOS-only or Windows-only branch; the Linux build is not affected).
      macOS: Dawn built for MACOSX_DEPLOYMENT_TARGET (11.0) instead of Dawn's CMake default 12.0,
      hidden visibility and per-function sections (as on Linux), and only
      -Wunguarded-availability-new kept of the warnings (counted into BUILD-INFO.txt). Windows: clang-cl given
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

  0013-drawable-without-a-snapshot-draws-nothing.patch
      src/core/SkRecordCanvas.cpp, src/xamarin/SkManagedDrawable.cpp. A drawable that gives no
      snapshot when a picture is recorded gets an empty one; before, drawing such a picture read
      through a null pointer. The managed drawable's bounds start with an empty rectangle.

  0014-file-stream-reports-failed-writes.patch
      include/core/SkStream.h, src/core/SkStream.cpp, src/core/SkOSFile.h,
      src/ports/SkOSFile_stdio.cpp, include/c/sk_stream.h, src/c/sk_stream.cpp. SkFILEWStream
      remembers a write, flush or close that failed. New C function sk_filewstream_finish: writes
      what is buffered, closes the file when asked to, and says whether all of it was written.
      bytesWritten() no longer asks a file that is gone, which ended the process.

  0015-readers-end-at-a-read-of-nothing.patch
      src/codec/SkWebpCodec.cpp, src/core/SkStream.cpp. Two loops that read a stream until it says
      that it is at its end also stop when a read gives nothing.

  0016-dawn-without-the-spirv-reader.patch
      third_party/dawn/build_dawn.py. Dawn is built without Tint's SPIR-V reader on every platform:
      some SPIR-V modules end the process in it, the WebGPU layer refuses SPIR-V, and Skia gives
      Dawn WGSL. Applies after 0010.

  0017-windows-font-stream-without-a-copy.patch
      src/ports/SkTypeface_win_dw.cpp - Windows only. A font from a stream that cannot be copied
      gives no typeface; before, DirectWrite was given a stream that was not there, which ended
      the process.

  0018-windows-folder-names-in-utf-8.patch
      src/ports/SkOSFile_stdio.cpp - Windows only (inside `#ifdef _WIN32`). sk_isdir() finds a
      folder whose name is not ASCII, which skresources::FileResourceProvider needs. Applies after
      0014.

  0019-windows-files-are-not-inherited.patch
      src/ports/SkOSFile_stdio.cpp - Windows only (inside `#ifdef _WIN32`). A process that the
      application starts does not inherit the files that Skia has open; it kept them locked until it
      ended. Applies after 0018.

  0020-mac-font-stream-without-a-copy.patch
      src/ports/SkTypeface_mac_ct.cpp - macOS only. A font from a stream that cannot be copied
      gives no typeface; before, the missing copy was asked for its length, which ended the
      process. What 0017 does on Windows.

  0021-c-api-cleans-a-recorder.patch
      include/c/sk_graphite.h, src/c/sk_graphite.cpp. New C functions that give back the GPU memory a
      Graphite recorder keeps in its own cache, and say how much it is:
      sk_graphite_recorder_free_gpu_resources, sk_graphite_recorder_perform_deferred_cleanup,
      sk_graphite_recorder_get_current_budgeted_bytes. Skia had them, the C API did not.

  0022-icon-stream-shorter-than-its-length.patch
      src/codec/SkIcoCodec.cpp. An icon or cursor from a stream that gives fewer bytes than its
      length is refused as incomplete; before, the missing copy was asked for its size, which ended
      the process.
