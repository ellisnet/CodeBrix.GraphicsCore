graphicscore-native-tools/ - how the CodeBrix.GraphicsCore native libraries are built
=====================================================================================

Everything needed to build the native libraries of CodeBrix.GraphicsCore is in this folder. The
build reaches nothing outside this repository: the only networked step is building the build
machine (a container image), and the library build runs with the network switched off.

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
      the composed licence of everything in each library (licenses/).

Both libraries can live in one process with SkiaSharp's own libSkiaSharp.so / libHarfBuzzSharp.so:
different file names, different exported names, hidden third-party code, -Bsymbolic. A gate
proves it on every build.

QUICK START (Linux x86_64 host; podman or docker; nothing else)
-----------------------------------------------------------------
  linux/build.sh            build linux-x64 into build-scratch/output/linux-x64/ and run every gate
  linux/build.sh adopt      copy the result + licence files into
                            src/CodeBrix.GraphicsCore.LinuxX64/runtimes/linux-x64/native/
The first build takes a few minutes on a many-core machine (Dawn/Tint dominate); later builds are
incremental because build-scratch/ is kept. See linux/README.txt for options and details.

LAYOUT
------
  skia/                vendored sources: mono/skia (the SkiaSharp Skia) + three Google chrome/m159
                       fixes, with Dawn and every dependency under skia/third_party/externals/<name>.
                       Made by revendor.sh from vendor-pins.txt. NEVER edited by hand and never
                       modified by the build: it must stay exactly what revendor.sh produces.
  vendor-pins.txt      every vendored tree and its exact commit (read by revendor.sh)
  revendor.sh          the only script that uses the network for SOURCES: re-creates skia/
  patches/skia/        the three Google m159 fixes, applied by revendor.sh (part of skia/)
  patches/codebrix/    OUR changes to the vendored sources, applied by the build to a scratch copy
                       (see patches/codebrix/README.txt for each one and why)
  codebrix/            our own build files, copied into the scratch tree as //codebrix:
                         BUILD.gn, dotfile.gn   the GN root defining the two libraries
                         tools/                 prepare_source.py (scratch copy), gen_c_api_exports.py
                                                (codebrix_ rename + version script),
                                                rename_hb_archive.py (codebrix_hb_ rename)
                         interim/               used only when codebrix/webgpu/ is absent
                         webgpu/                the WebGPU layer (C++ on Dawn; its own README/gni)
  linux/               the container build: Containerfile.x86_64, pins.env, build.sh,
                       container-build.sh, coexistence-check.c, README.txt
  licenses/            components.tsv (every third-party component in each library) and
                       compose-licenses.sh (writes LICENSE-CodeBrixSkia.txt / LICENSE-CodeBrixHarfBuzz.txt)
  build-scratch/       git-ignored working folder (scratch tree, ninja output, results)
  UPSTREAM.txt         where every pin comes from
  BUILD-PROVENANCE.txt the record of the build that produced the committed binaries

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
  4. The libraries are stripped and gated (exported names == expected lists; every function the
     C# in src/CodeBrix.GraphicsCore imports is exported; NEEDED only glibc + libfontconfig;
     glibc floor 2.28; no C++ runtime versions; no libvulkan link; -Bsymbolic; coexistence with
     SkiaSharp's natives in one process).

UPDATING
--------
  New Skia/Dawn/dependency pin: edit vendor-pins.txt, run revendor.sh (network), rebuild; every
  patch in patches/codebrix/ must still apply (the build stops if one does not); update
  UPSTREAM.txt, licenses/components.tsv (+ compose-licenses.sh), BUILD-PROVENANCE.txt and the
  repository's THIRD-PARTY-NOTICES.txt.
  New build-machine tool versions: edit linux/pins.env, then FORCE_IMAGE_REBUILD=1 linux/build.sh.
