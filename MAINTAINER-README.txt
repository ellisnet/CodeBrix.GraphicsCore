================================================================================
MAINTAINER-README: CodeBrix.GraphicsCore
Notes for people and agents MAINTAINING this repository - not for package
consumers
================================================================================

If you are CONSUMING a NuGet package, stop reading and open the AGENT-README
file for that package instead (README-INDEX.txt maps them). Everything below
is about the repository itself: how it is laid out, how it builds, how it is
tested, how it is packaged, and the conventions the source follows.


PURPOSE AND SCOPE
=================
This repository produces these NuGet packages: the libraries, and the
platform packages that make them run.

    PackageId:  CodeBrix.GraphicsCore.ApacheLicenseForever
    Assembly:   CodeBrix.GraphicsCore
    Project:    src/CodeBrix.GraphicsCore/CodeBrix.GraphicsCore.csproj
    Consumer documentation: AGENT-README.txt (repo root)

    PackageId:  CodeBrix.GraphicsCore.Graphics3D.ApacheLicenseForever
    Assembly:   CodeBrix.GraphicsCore.Graphics3D
    Project:    src/CodeBrix.GraphicsCore.Graphics3D/CodeBrix.GraphicsCore.Graphics3D.csproj
    Consumer documentation: src/CodeBrix.GraphicsCore.Graphics3D/AGENT-README.txt

    PackageId:  CodeBrix.GraphicsCore.Svg.ApacheLicenseForever
    Assembly:   CodeBrix.GraphicsCore.Svg
    Project:    src/CodeBrix.GraphicsCore.Svg/CodeBrix.GraphicsCore.Svg.csproj
    Consumer documentation: src/CodeBrix.GraphicsCore.Svg/AGENT-README.txt

    The platform packages - one per runtime identifier, each carrying that
    platform's two native libraries and CodeBrix.GraphicsCore.Desktop.dll:

    PackageId:  CodeBrix.GraphicsCore.<Platform>.ApacheLicenseForever
    Assembly:   CodeBrix.GraphicsCore.<Platform>
    Project:    src/CodeBrix.GraphicsCore.<Platform>/CodeBrix.GraphicsCore.<Platform>.csproj
    Consumer documentation: AGENT-README.txt (repo root)

        <Platform>      RID             native libraries
        LinuxX64        linux-x64       libCodeBrixSkia.so, libcodebrix_harfbuzz.so
        LinuxArm64      linux-arm64     libCodeBrixSkia.so, libcodebrix_harfbuzz.so
        LinuxRiscv64    linux-riscv64   libCodeBrixSkia.so, libcodebrix_harfbuzz.so
        MacOSArm64      osx-arm64       libCodeBrixSkia.dylib, libcodebrix_harfbuzz.dylib
        MacOSX64        osx-x64         libCodeBrixSkia.dylib, libcodebrix_harfbuzz.dylib
        WindowsX64      win-x64         CodeBrixSkia.dll, codebrix_harfbuzz.dll
        WindowsArm64    win-arm64       CodeBrixSkia.dll, codebrix_harfbuzz.dll

    The platform package of Android, which works in another way (THE ANDROID
    LIBRARY below):

    PackageId:  CodeBrix.GraphicsCore.Android.ApacheLicenseForever
    Assembly:   CodeBrix.GraphicsCore.Android
    Project:    src/CodeBrix.GraphicsCore.Android/CodeBrix.GraphicsCore.Android.csproj
    Consumer documentation: src/CodeBrix.GraphicsCore.Android/AGENT-README.txt

    The platform names are the family's (the same as the
    CodeBrix.VideoProcessing.OpenCV5 platform packages). One Linux library
    serves both X11 and Wayland (Dawn loads the windowing libraries at run
    time). The projects are identical apart from the RID, the file names and
    the <Platform>Runtime constants class; a new platform is a copy of one of
    them plus an entry in GraphicsCoreNativeLibraries' platform-package map.

    License:    Apache-2.0 (LICENSE); every package declares the expression
                "Apache-2.0 AND BSD-3-Clause" because the native libraries
                and the ported code include BSD-3-Clause code. MIT code
                (the ported SkiaSharp C#) is recorded in
                THIRD-PARTY-NOTICES.txt; MIT is never added to the
                expression.

The main package is platform-neutral: it depends on nothing and declares no
function of its native libraries. A library references it alone; an
application adds the platform package for each platform it runs on. Each
desktop platform package depends on the main package and on
CodeBrix.Sdl3.ZlibLicenseForever, and on nothing else: never on SkiaSharp,
HarfBuzzSharp or CodeBrix.WebGpu, and never on anything that needs a .NET
workload. Those are dependencies of the Android package only.

What the main assembly holds:
    Skia/, HarfBuzz/, Skottie/   the SkiaSharp-family C# (SkiaSharp,
                                 HarfBuzzSharp, SkiaSharp.HarfBuzz,
                                 SkiaSharp.Skottie, .SceneGraph, .Resources),
                                 ported with the Ganesh GPU API removed
    WebGpu/                      the WebGPU binding (the API of
                                 CodeBrix.WebGpu.Native, our own code, on
                                 libCodeBrixSkia instead of libcodebrix_wgpu)
    root                         GraphicsCoreNativeLibraries (+ exception),
                                 NativeBackend.cs (finds the platform library:
                                 THE PLATFORM LAYER below),
                                 RuntimeMarshalling.cs (the ONE
                                 [assembly: DisableRuntimeMarshalling] for the
                                 whole assembly - never add a second),
                                 InternalsVisibleTo.cs

The main assembly declares no function of its own native libraries. Their
declarations, and everything that finds and loads them, are in
CodeBrix.GraphicsCore.Desktop, which is not a package: every platform package
carries its assembly (PACKAGE-TO-PACKAGE REFERENCES).


REPOSITORY LAYOUT
=================
    src/CodeBrix.GraphicsCore/              the main library (managed code)
    src/CodeBrix.GraphicsCore.Desktop/      the desktop platform library: native
                                            declarations, library loading,
                                            version checks (not a package:
                                            inside every platform package)
    src/CodeBrix.GraphicsCore.Graphics3D/   the Graphics3D library, with its own
                                            README.md and AGENT-README.txt
    src/CodeBrix.GraphicsCore.Svg/          the SVG library (CodeBrix.SkiaSvg on
                                            this repository's Skia API), with its
                                            own README.md and AGENT-README.txt
    src/CodeBrix.GraphicsCore.<Platform>/   the desktop platform packages (LinuxX64,
                                            LinuxArm64, LinuxRiscv64, MacOSArm64,
                                            MacOSX64, WindowsX64, WindowsArm64):
                                            the adopted native libraries under
                                            runtimes/<rid>/native/ (+ their
                                            licence files, .provenance.txt and
                                            a README.txt that is never packed)
                                            and the <Platform>Runtime constants
    src/CodeBrix.GraphicsCore.Android/      the Android package: the platform
                                            library of Android, with its own
                                            README.md, AGENT-README.txt and
                                            THIRD-PARTY-NOTICES.txt
    tests/CodeBrix.GraphicsCore.Android.Tests/
                                            tests of the Android library, on a
                                            desktop (THE ANDROID LIBRARY below)
    tests/CodeBrix.GraphicsCore.Android.DesktopScenes/
                                            the program those tests start, to
                                            compare with the desktop library
    tests/CodeBrix.GraphicsCore.Tests/      tests of the main library (Skia/,
                                            HarfBuzz/, Skottie/, WebGpu/,
                                            Content/ test assets) and of the
                                            desktop platform packages' constants
    tests/CodeBrix.GraphicsCore.Graphics3D.Tests/
                                            tests of the Graphics3D library
                                            (Assets/ test assets)
    tests/CodeBrix.GraphicsCore.Svg.Tests/  tests of the Svg library (Assets/,
                                            TestAssets/ copied to the output;
                                            Externals/resvg and ChromeReference/
                                            read in place; a nested
                                            .gitattributes keeps them byte for
                                            byte)
    samples/HelloWorld/                     the sample applications
    samples/GraphicsCoreDemo/               (EXTRAS-README.txt, and README.md in
                                            each): each is a <Name>.Core library
                                            holding the whole program plus three
                                            one-line heads - <Name>.Linux,
                                            <Name>.Windows, <Name>.MacOS - that
                                            pick the SDL video driver / window
                                            kind and reference that operating
                                            system's platform projects
    graphicscore-native-tools/              everything that builds the native
                                            libraries (NATIVE LIBRARIES below,
                                            and its README.txt)
    tools/binding-regeneration/             the scripts that regenerate the WebGPU
                                            binding (README.txt there)
    tools/native-layer/                     the script that splits native
                                            declarations between the main library
                                            and the desktop library (THE PLATFORM
                                            LAYER below)
    tools/gfx-rename/                       the script that gives SkiaSharp's type
                                            names the names used here, with its
                                            name lists, and the comparison of the
                                            public API (THE GFX NAMES below)

    Root files:
      CodeBrix.GraphicsCore.slnx   the solution. Its Solution Items folder
                                   lists .gitattributes, .gitignore,
                                   AGENT-README.txt, EXTRAS-README.txt,
                                   global.json, icon-codebrix-128.png,
                                   LICENSE, MAINTAINER-README.txt,
                                   nuget.config, README-INDEX.txt, README.md
                                   and THIRD-PARTY-NOTICES.txt; its Tests
                                   folder holds the test projects; its
                                   Samples folder holds the sample projects
                                   (Cores and heads).
      global.json                  selects the Microsoft.Testing.Platform test
                                   runner; pins no SDK.
      nuget.config                 nuget.org only.
      .gitattributes               LF everywhere; vendored upstream trees and
                                   the shipped natives are never converted.
      icon-codebrix-128.png, LICENSE, README.md, AGENT-README.txt,
      MAINTAINER-README.txt, EXTRAS-README.txt, README-INDEX.txt,
      THIRD-PARTY-NOTICES.txt, and the AI-agent pointer files
      (AGENTS.md, CLAUDE.md, .clinerules, .cursorrules,
      .cursor/rules/agent-readme.mdc, .windsurfrules,
      .github/copilot-instructions.md, .junie/guidelines.md).


BUILDING
========
    dotnet build --configuration Release CodeBrix.GraphicsCore.slnx

The whole solution needs the .NET 11 SDK with its android workload, because of
CodeBrix.GraphicsCore.Android. Every other project builds without the workload
(dotnet build <project>).

The build must report 0 warnings and 0 errors, in Debug and Release.
GenerateDocumentationFile is on for every packable project, so CS1591 is
fixed by writing the doc comment - never with NoWarn.

The native libraries are NOT built by dotnet; graphicscore-native-tools/
builds them and they are adopted into
src/CodeBrix.GraphicsCore.<Platform>/runtimes/<rid>/native/ and committed.
Each platform project packs and copies them only when present, so the
solution also builds without them (it prints a plain message, never a
warning). Projects in this repository that reference a platform project (the
test projects, the samples' heads) get its natives in their output under
runtimes/<rid>/native/, which the assembly's import resolver probes for the
machine's own RID. They also reference CodeBrix.GraphicsCore.Desktop
themselves, because the platform projects do not pass it on (PACKAGE-TO-PACKAGE
REFERENCES); without it the first drawing call reports a missing platform
package.


NATIVE FIX LIST - DO THESE AT THE NEXT NATIVE REBUILD
=====================================================
Known faults that can only be fixed in the native libraries. READ THIS LIST
BEFORE STARTING ANY WORK THAT REBUILDS THE BINARIES: the code is shared, so
each fix needs all desktop platforms rebuilt and adopted, and should not miss
the next one. Delete an entry when its fix is in the adopted binaries of all
desktop platforms.

Waiting for the next rebuild: the clean-up of a recorder's GPU memory, and the
small one on icons below. The
path to the SPIR-V fault is closed in the adopted libraries of all desktop
platforms; its text stays as the rule that keeps it closed.

  "Our layer" is graphicscore-native-tools/codebrix/webgpu/src/: edit it
  directly. A Dawn fix is a new patch in codebrix/webgpu/dawn-patches/ (never
  an edit of the vendored tree); first check whether a newer Dawn has it.
  A Skia fix is a new patch in graphicscore-native-tools/patches/codebrix/, on
  the same terms. The Skia paths below are under graphicscore-native-tools/skia/.

SOME SPIR-V SHADERS END THE PROCESS, VALID ONES INCLUDED (PATH CLOSED)
   Where:   Dawn's shader compiler (Tint) and its SPIR-V reader. On an internal
            error it never returns: ~InternalCompilerError() in
            src/tint/utils/ice/ice.cc reports the error and then traps. Seen with
              - a comparison read at a level of detail other than constant 0
              - a loop header with a phi and more than one way in (segfault)
              - atomic exchange / load / store on floats; signed min / max on
                unsigned integers, and the reverse
              - a sampler used with a separate multisampled texture
              - constructing a structure with an array of row-major matrices
              - infinite or NaN float constants
              - gaps over 64 KiB between block members (takes all memory)
              - ArrayStride on a non-array; an entry point without a name;
                types larger than 1 GiB
            The list is not proven complete.
   Now:     THE PATH IS CLOSED, and these faults are not fixed. No SPIR-V of an
            application reaches Dawn:
              - managed code refuses it on every platform (SpirVRefusal in
                src/CodeBrix.GraphicsCore/WebGpu/Native/, called by the
                overrides by hand in DesktopWebGpu and AndroidWebGpu)
              - our layer refuses it, for native code that calls the library
                itself (RefuseSpirV and CreateShaderModule in wrappers.cpp),
                with the same text, and does not offer the instance feature
              - Dawn is built without the reader (patches/codebrix/0016; each
                platform's build has a gate for it)
            Skia and Dawn's own shaders do not need it: they are WGSL.
            Applications translate with CodeBrix.GraphicsCore.Shader (root
            AGENT-README.txt, SHADERS IN SPIR-V).
   Fix:     none planned. KEEP THE PATH CLOSED: do not open it again before
            every case above comes back as a compile error, tested against the
            Dawn pin of that time, in Dawn's compiler as well as its reader.
            Our layer's part and patch 0016 are in the adopted libraries of all
            desktop platforms. Keep this text: the reason why the path stays
            closed is recorded nowhere else.

THE GPU MEMORY A RECORDER KEEPS CANNOT BE GIVEN BACK
   Where:   our C API, graphicscore-native-tools/skia/include/c/sk_graphite.h and
            its implementation: the functions are missing. Not a fault in Skia.
   Fault:   a Graphite recorder has a cache of GPU resources of its own, beside
            the one of the context, with its own budget (Skia's default is
            kDefaultRecorderBudget in include/gpu/graphite/Recorder.h). Skia can
            empty it: Recorder::freeGpuResources() and
            Recorder::performDeferredCleanup(). GfxGpuContext offers both for the
            context's cache; GfxGpuRecorder offers neither. So an application
            that lives long with one recorder keeps what the recorder once cached
            until the budget is full, also when the operating system asks for
            memory.
   Seen:    in CodeBrix.Android, which draws all canvases with one recorder. On a
            Galaxy Tab S8 (Adreno 730, Vulkan) each visit to a page with a chart
            (CodeBrix.Plotter.GraphicsCore) left about 4 MB of GPU memory: 227 MB
            at the start, 473 MB after 60 visits, then no more than 550 MB (the
            same after 100 and after 140 visits). Cleaning the context with
            PerformDeferredCleanup, when Android asks for memory, gave nothing
            back. Pages without a chart did not grow in this way.
   Unknown: that the memory is in the recorder's cache is inferred from the
            limit and from what the context's clean-up does not free, not measured.
            Nor is it known which objects of a chart take it. Find that out first:
            pictures or paths that are made anew for each chart, and can never be
            found again in the cache, would be worth a fix of their own.
   Now:     it is a limit, not a leak without end. CreateRecorder takes a budget
            (recorderBudgetBytes), which lowers the limit without a rebuild. Too
            small a budget makes Skia make the same resources again in every
            frame, so measure before setting one.
   Fix:     add sk_graphite_recorder_free_gpu_resources and
            sk_graphite_recorder_perform_deferred_cleanup to the C API, then
            FreeGpuResources() and PerformDeferredCleanup(TimeSpan) to
            GfxGpuRecorder, in the words of GfxGpuContext and with the recorder's
            thread rule. The native layer changes with it (THE PLATFORM LAYER: run
            split), for the desktop platforms and for Android. Test: draw with
            many different images, drop them, clean up, and the recorder's budgeted
            bytes go down (Skia has currentBudgetedBytes() for a recorder too; add
            it with the same change).
   After:   CodeBrix.Android calls it where it cleans the context
            (CanvasGpuDevice.CleanUp), and CodeBrix.Platform where its desktop
            heads do.

Smaller ones, by the same rule:
  - Icons and cursors: SkIcoCodec::MakeFromStream in src/codec/SkIcoCodec.cpp
    copies the stream with the length it claims and uses the copy without asking
    whether there is one, which ends the process when fewer bytes come.
    There is no patch and none is needed: GfxCodec.Create gives Skia a copy of
    its own (IsIcon there). Fix, when the libraries are rebuilt for something
    else: return kIncompleteInput when there is no copy.


NATIVE LIBRARIES
================
Before rebuilding, read NATIVE FIX LIST above: known faults wait there for the
next rebuild.

Start with graphicscore-native-tools/README.txt (what is built, layout, how
the build works, updating) and graphicscore-native-tools/linux/README.txt
(the container, options, outputs, gates). In short:

  Linux (from the repo root; podman or docker; nothing installed on the host;
  arm64 and riscv64 run under qemu-user emulation on an x86_64 host):
      graphicscore-native-tools/linux/build.sh x64       (or arm64, riscv64, all)
      graphicscore-native-tools/linux/build.sh adopt x64 (or arm64, riscv64, all)
  The first command builds the architecture's image if needed (the ONLY
  networked step: manylinux base pinned by digest - manylinux_2_28 for x64
  and arm64, manylinux_2_39 for riscv64 - clang/lld/llvm and headers from
  dnf, cmake/ninja from the image's pip at pinned versions, gn from CIPD with
  a pinned sha256 per architecture - all in linux/pins.env), then runs the
  build with the network off in build-scratch/ (git-ignored, kept between
  runs so ninja rebuilds incrementally; one out/<rid>/ folder per
  architecture) and runs every gate. "adopt" copies the gated result, the
  composed licence files and .provenance.txt into the architecture's
  platform project; it refuses a build with a failed gate.

  macOS and Windows: built on those machines with the scripts in
  graphicscore-native-tools/macos/ and graphicscore-native-tools/windows/
  (their README.txt files: prerequisites, commands, gates, adopt).

  Vendored sources: graphicscore-native-tools/skia/ is made by revendor.sh
  from vendor-pins.txt (mono/skia + Dawn + every dependency under
  skia/third_party/externals/<name>, trimmed of tests/docs) and is NEVER
  edited by hand or by the build; only the files that REMOVED-UPSTREAM-FILES.txt
  lists are deleted from it, again after every revendor.sh. patches/skia/ holds
  the three upstream Google chrome/m159 fixes, which revendor.sh applies (they
  are part of the vendored tree). UPSTREAM.txt records where every pin comes from;
  BUILD-PROVENANCE.txt records the builds that produced the committed Linux
  binaries, .provenance.txt beside each platform's binaries their own build.

  Our own changes: patches/codebrix/*.patch (each with a header saying what
  and why; listed in patches/codebrix/README.txt), applied IN ORDER by
  codebrix/tools/prepare_source.py to the scratch copy only, then the
  WebGPU layer's own Dawn patches (codebrix/webgpu/dawn-patches/: 0001 =
  Vulkan texture info for wgpuCodebrixTextureGetVulkanInfo, 0002 = routes
  Dawn's log output into the layer's log callback instead of stdout/stderr,
  0003 = Direct3D 12 texture info for wgpuCodebrixTextureGetD3d12Info - it
  compiles only on Windows, and the Windows build needs it, 0004 = the Metal
  device, command queue and texture for wgpuDeviceGetNativeMetalDevice /
  QueueGetNativeMetalCommandQueue / TextureGetNativeMetalTexture - it compiles
  only on macOS, and the macOS build needs it, 0005 = runs the dispose callback of
  a buffer over the application's memory that outlives the loss of its device,
  0006 = compiles shaders that read textures in a loop that can end early, such
  as Perlin noise and matrix convolution, with FXC - it compiles only on Windows,
  0007 = gives SurfaceGetCurrentTexture a time limit on Vulkan, 0008 = no dispose
  callback for a buffer over the application's memory that could not be made, and
  0009 = reads no constant that macOS 11 lacks - both compile only on macOS).
  Both sets show up in BuildInfo.Patches. Our build files
  (codebrix/BUILD.gn, dotfile.gn, tools/) are overlaid as //codebrix. The
  build stops when a patch no longer applies.

  Gates (every build, on every platform): exported names == expected lists
  (codebrix_* = every SK_C_API / SK_X_API function minus gr_*; wgpu* ==
  codebrix/webgpu/expected-exports.txt; codebrix_hb_* = every public hb_*);
  no gr_* code in the library at all; every EntryPoint the C# imports is
  exported; coexistence with SkiaSharp's own natives in one process (loaded
  first; both draw, both shape, ours creates a WebGPU instance). Linux
  (container-build.sh) adds: NEEDED only glibc libraries + libfontconfig;
  glibc floor 2.28 (2.39 on riscv64); no C++ runtime symbol versions (static
  libstdc++/libgcc); no libvulkan link; -Bsymbolic. macOS and Windows add
  their own (system dependencies only, minimum macOS, code signature; static
  C runtime, Direct3D 12 only, no DXC) - see their README.txt files. The
  coexistence gate is SKIPPED when the SkiaSharp natives are not in the NuGet
  package cache (see SKIASHARP_NATIVES in linux/README.txt), and on Windows
  for win-arm64 when it is cross-compiled on an x64 machine.

  Licence composition: licenses/components.tsv lists every third-party
  component compiled into each library; licenses/compose-licenses.sh writes
  LICENSE-CodeBrixSkia.txt and LICENSE-CodeBrixHarfBuzz.txt (PART 1 = this
  repository's LICENSE, then each component's full licence text, origin and
  commit). Update components.tsv whenever a component is added, removed or
  re-pinned, and keep THIRD-PARTY-NOTICES.txt in step.

  Deterministic rebuild: a from-scratch build (build-scratch deleted)
  produces byte-identical libraries to an incremental one with the same
  image. The toolchain is NOT pinned to an exact version: clang/lld/llvm
  come from the base image's AppStream at image-build time (a minimum major
  version is checked; the version received is recorded in BUILD-INFO.txt
  and BUILD-PROVENANCE.txt). Rebuilding the image later may bring a newer
  clang and different - still deterministic - bytes.

  Another runtime identifier needs its own container or toolchain, a
  platform project like src/CodeBrix.GraphicsCore.LinuxX64, and an entry in
  GraphicsCoreNativeLibraries' platform-package map.

THE C API RENAME (codebrix_ prefix)
  Every function declared SK_C_API in include/c/*.h or SK_X_API in
  include/xamarin/*.h is exported as codebrix_<name> (codebrix_sk_canvas_clear,
  codebrix_skottie_*, codebrix_sksg_*, codebrix_skresources_*), except the
  Ganesh gr_* functions, which are not compiled. codebrix/tools/
  gen_c_api_exports.py generates a forced-include header (#define sk_x
  codebrix_sk_x for every name) passed to every compile, plus the linker
  version script and the expected export list - no vendored C API file is
  edited. The C# keeps its internal method names and points every import (in
  CodeBrix.GraphicsCore.Desktop) at the prefixed name: [LibraryImport(SKIA, EntryPoint = "codebrix_<C name>")]
  (SKIA = GraphicsCoreNativeLibraries.SkiaLibraryName = "CodeBrixSkia").
  A few Ganesh-typed sk_* functions stay exported (the rule is "every C API
  function minus gr_*") but are not imported, and some return null without
  Ganesh (patch 0005). ApiTests.library_imports_use_the_codebrix_native_names
  and library_imports_have_no_ganesh_functions check the C# side.

THE HARFBUZZ RENAME
  libcodebrix_harfbuzz is built as SkiaSharp's HarfBuzzSharp native is, into
  an archive; codebrix/tools/rename_hb_archive.py (llvm-objcopy
  --redefine-syms) renames every global default-visibility hb_* symbol
  (exactly HB_EXTERN's) to codebrix_hb_*, and the archive is linked whole.
  The C# imports use HARFBUZZ = "codebrix_harfbuzz" and EntryPoint =
  "codebrix_hb_<name>".

THE WEBGPU LAYER (graphicscore-native-tools/codebrix/webgpu/)
  Our own C++, compiled into libCodeBrixSkia (sources, include dirs and
  defines in webgpu_layer.gni, imported by //codebrix/BUILD.gn):
    src/forwarders.cpp   every standard webgpu.h function as an exported
                         wgpu* symbol forwarding to Dawn's native proc table
                         (generated/dawn_forwarders.inc), so Skia's own
                         webgpu_cpp.h calls go through it too and Dawn's own
                         C entry points are never linked: ONE Dawn per
                         process
    src/wrappers.cpp     instance / adapter / device creation: feature
                         enumeration limited to the API's named features +
                         translated wgpu-native NativeFeature values; toggles
                         (allow_unsafe_apis on instances and devices,
                         timestamp_quantization off; the caller's own
                         DawnTogglesDescriptor wins); implicit device
                         synchronisation on every device; fault-listener
                         trampolines; the Dawn log sink; the refusal of SPIR-V
                         shaders (NATIVE FIX LIST: keep it); wgpu-native's
                         struct for a WinUI panel turned into Dawn's
    src/extensions.cpp, capabilities.cpp
                         the kept wgpu.h extensions (wgpu-native semantics;
                         wgpuDeviceCreateShaderModuleSpirV stays exported and
                         refuses every module) and the codebrix extensions
    src/vulkan.cpp, d3d12.cpp, metal.cpp
                         the native-handle getters of each backend (Vulkan on
                         Linux, Direct3D 12 on Windows, Metal on macOS; each
                         file compiles to stubs on the other platforms)
    include/             wgpu.h (the kept wgpu-native extension API, its
                         names, values and layouts), codebrix_wgpu.h,
                         codebrix_wgpu_procs.h (function table + hand-off
                         structs with layout static_asserts)
    expected-exports.txt the exact wgpu* export list (a gate)
  wgpu.h's RenderPassEncoderMultiDrawIndirect / MultiDrawIndexedIndirect
  differ in signature from Dawn's functions of the same name: they are
  exported as wgpuCodebrixRenderPassEncoderMultiDraw[Indexed]Indirect and
  the C# EntryPoints point there (CodeBrixWebGpuNative.ExportName).

  Regenerating after a Dawn update (in the repository, python3 -I):
      codebrix/webgpu/tools/run_dawn_generator.py <scratch> webgpu_dawn_native_proc
      codebrix/webgpu/tools/generate_forwarders.py <scratch>/src/dawn/native/webgpu_dawn_native_proc.cpp
      codebrix/webgpu/tools/make_expected_exports.py
  (run_dawn_generator.py runs Dawn's own generator with the vendored
  jinja2/markupsafe and writes nothing into the vendored tree.)

  The C# binding (src/CodeBrix.GraphicsCore/WebGpu/Native/Generated/*.g.cs and
  the desktop library's DesktopFunctions.g.cs) and the layer's generated/proc_status.inc, struct_layouts.inc,
  binding-exports.txt and include/codebrix_wgpu_procs.h are generated by
  CodeBrix.WebGpu's binding generator on specifications trimmed to this
  library's API:

      tools/binding-regeneration/regenerate.sh <CodeBrix.WebGpu checkout>

  It works in a temporary clone of CodeBrix.WebGpu and writes into this
  repository; on an unchanged API its output is identical to the committed
  files (pass a scratch copy of the repository as the second argument to
  compare). include/codebrix_wgpu.h is hand-written and kept in step with the
  trimmed codebrix.yml by hand. tools/binding-regeneration/README.txt has the
  details. After regenerating, rebuild the natives and run the tests: the
  WebGpu tests keep the C# and the layer tables in step (struct layouts
  native == managed at load time; the proc-status column of the C# table ==
  the layer's table; every EntryPoint exported - the native import gate).

  Hand-written beside the generated binding, and never touched by the
  generator: WebGpu/Native/DawnExtensions/ (Dawn structs and feature values
  the specifications do not have). They are not in ManagedStructLayouts(),
  because the native layer does not report their layouts;
  DawnExtensionsTests checks them against include-dawn/dawn/webgpu.h, so look
  at that header again after a Dawn update.
  The table of texture format features (src/capabilities.cpp) follows Dawn's
  Format.cpp by hand: compare the two after a Dawn update.
  TextureFormatFeaturesTests compares its answers with what Dawn accepts.
  WebGpu.GetTextureFormatFeatures (C#) also clears the flags that Dawn refuses
  (DesktopWebGpu.RefusedFormatFeatures), whatever the native table says.

NATIVE LOADING (managed side, in CodeBrix.GraphicsCore.Desktop)
  One DllImportResolver for the whole assembly (WgpuLibrary.cs, installed when
  DesktopSkiaApi, DesktopHarfBuzzApi or DesktopWebGpu is created) resolves
  both "CodeBrixSkia" and "codebrix_harfbuzz": runtimes/<rid>/native/ under
  the application base folder, then the base folder, then the assembly's
  folder the same way, then the operating system's search. The assembly's
  folder (another one than the application's for a plug-in) is searched by the
  runtime, through DllImportSearchPath.AssemblyDirectory: never use
  Assembly.Location there, it gives everyone who publishes with PublishAot
  warning IL3000.
  GraphicsCoreNativeLibraries uses the same probing. The constructors of
  DesktopSkiaApi and DesktopHarfBuzzApi turn a DllNotFoundException into
  GraphicsCoreNativeLibraryException naming the platform package.
  DesktopSkiaApi's also checks the version (NativeMinimum from the main
  library's Skia/VersionConstants.cs) against the milestone the native
  reports; WgpuLibrary.EnsureLoaded checks the WebGPU contract version.


THE PLATFORM LAYER
==================
The main library works through a platform library that it finds by name:
CodeBrix.GraphicsCore.Desktop on Linux, macOS and Windows,
CodeBrix.GraphicsCore.Android on Android (NativeBackend.cs). All of it is
internal, shared through InternalsVisibleTo. Without a platform library the
first native operation throws GraphicsCoreNativeLibraryException, which names
the platform package to add.

A platform library from another version of the layer is refused. NuGet can
combine a newer main package with an older platform package, when another
library asks for the newer one; the platform library would then lack
operations. NativeLayerContract.Hash, in the main library, is a hash of all
operations' names and signatures and of NativeBackend's abstract members. It is
a constant, so the platform library carries the value it was compiled with, and
reports it (NativeBackend.ContractHash). Another value, or a platform library
that does not load against this main library, gives a
GraphicsCoreNativeLibraryException that names both assembly versions. The
versions themselves are not compared: the packages are stamped per build and
can differ by a minute within one release.

  NativeBackend       what a platform library supplies: one object per native
                      API, library loading, and the answers that depend on the
                      native library (export names, the function table for
                      native modules, texture format flags the engine refuses,
                      the renderer versions that are accepted)
  Native<Api>         one abstract class per native API: SkiaApi, SkottieApi,
                      SceneGraphApi, ResourcesApi, HarfBuzzApi, WebGpu. One
                      virtual method per native function; not overridden, it
                      throws PlatformNotSupportedException naming the function
  <Api>               the static class the library's code calls. Each method
                      passes the call to the platform library's object
  Desktop<Api>        in CodeBrix.GraphicsCore.Desktop: overrides every method
                      with the LibraryImport declaration in its nested class
                      Native

Calls into the operating system stay in the main library: Kernel32.dll
(PlatformLock), ole32.dll (GfxAutoCoInitialize), the C library in the two
PlatformConfiguration.cs files, and memcpy (FastMemory).

Both assemblies need [assembly: DisableRuntimeMarshalling]; without it, bool
and struct parameters are passed differently.

THE THREE PARTS ARE WRITTEN BY A SCRIPT, tools/native-layer/native_layer.py
(python3, standard library only):

    python3 -I tools/native-layer/native_layer.py split
    python3 -I tools/native-layer/native_layer.py check
    python3 -I tools/native-layer/native_layer.py join

  split   turns every LibraryImport declaration it finds in an API class of
          src/CodeBrix.GraphicsCore into the three parts: the forwarder in the
          same file, Native<file name> beside it, and Desktop<file name> in
          the same folder of src/CodeBrix.GraphicsCore.Desktop. It also
          rewrites the last two from forwarders that are already there, and
          writes the hash (NativeLayerContract.cs), so running it again
          changes nothing. Never edit the last two or the hash by hand.
  check   changes nothing and fails when split would change a file.
  join    the reverse: puts the declarations back into the API files and
          deletes the other two parts and the hash.

  Run split after any change of an operation, of NativeBackend's abstract
  members, or of the name of a type they use: the hash depends on them.
  After changing the script itself, run its self-test:
      python3 -I tools/native-layer/selftest/run.py

  Merging a new upstream SkiaSharp binding: run join, merge upstream's changes
  into the *.generated.cs files as LibraryImport declarations with codebrix_
  entry points (the form join leaves), rename (THE GFX NAMES), run split,
  build, test.
  One new or changed function: write its LibraryImport declaration into the
  API file (in place of the old forwarder) and run split. To remove one,
  delete its forwarder and run split.
  The WebGPU binding: tools/binding-regeneration/regenerate.sh runs split.

  Disposed objects: a disposed object's handle is null, and native code reads
  through it, which ends the process. So the forwarders pass each handle through
  NativeHandle.Live, which throws an ObjectDisposedException for null. Tables at
  the top of the script say what is checked:
      HANDLES           each handle type and the class to name in the exception.
                        The script stops on a type it does not know
      NULL_IS_NONE      parameters for which the library itself passes null
      NULL_IS_HARMLESS  parameters for which the native function looks for null
                        before it uses them, so that these calls never failed
  A new operation is checked unless it is in one of the last two. Releasing an
  object is never checked, and neither is the raw WebGPU binding.
  DisposedObjectTests (CodeBrix.GraphicsCore.Tests) calls every public member on
  a disposed object and with one for each argument. It fails when a call ends the
  process, when a member returns that is not in its list, and when it cannot make
  an object of a new type: give Samples one.

  A desktop operation that needs more than the call: override it by hand in
  Desktop<Api>.cs, as DesktopWebGpu.cs does, and run split, which then leaves
  its own override out.

  The script stops on a declaration form it does not know. The libraries it
  moves are the ones in its LIBRARIES; everything else is an operating-system
  call and stays.

NativeBackendTests (CodeBrix.GraphicsCore.Tests) fails when an operation has no
desktop override, when an import is not exported by the native library of the
machine running the tests, when the main library imports one of its own native
libraries, and when a platform library with another hash is not refused.


THE ANDROID LIBRARY
===================
src/CodeBrix.GraphicsCore.Android/ is the platform library of Android. It
overrides the operations of THE PLATFORM LAYER with calls to the public C# API
of SkiaSharp, HarfBuzzSharp and CodeBrix.WebGpu.Native. It never calls their
native libraries itself, and uses no reflection on them.

  AndroidBackend.cs     what NativeBackend asks for
  HandleTable.cs        the handles. The main library calls an object by an
                        IntPtr; here that is a number for a SkiaSharp object,
                        counted. Its remarks say which method to use for what
                        a native function promises its caller
  NotOnAndroid.cs       the list of operations that are not supported: an
                        attribute with the reason, on an override that throws
  NativeRelease.cs      a release function of the main library as a delegate
  Skia/, HarfBuzz/, Skottie/
                        one file for each header of the C API, named like the
                        generated files. Android<Api>.Objects.cs has what the
                        operations of an API share
  WebGpu/               the WebGPU operations
  GpuSharing/           one GPU device for WebGPU and Skia; see below

An operation is an override with the native function's name:
  - Read what the C function returns: a reference or a borrowed pointer.
    graphicscore-native-tools/skia/src/c/ has the C functions.
  - Structs and enums that are the same in both libraries are cast. Add each
    one to LayoutTests, which fails when a new version of SkiaSharp changes it.
  - A NATIVE PATCH OF OURS IS NOT IN SKIASHARP'S LIBRARY. Every patch in
    patches/codebrix/ that changes what Skia does needs its counterpart here, in
    managed code: 0013 = AndroidSkiaApi.sk_manageddrawable.cs (an empty picture
    for a drawable without a snapshot), 0014 = FileWStream in
    AndroidSkiaApi.sk_stream.cs, 0015 = readNothing in
    AndroidSkiaApi.sk_managedstream.cs, 0016 = the refusal of SPIR-V in
    AndroidWebGpu. The test of the patch has to run on this layer too. 0017 to
    0019 change only Windows and need none: AndroidLayer.SkipOnWindows skips their
    tests, and others about what the engines do only on Windows, when this layer's
    tests run there. 0020 changes only macOS, where AndroidLayer.SkipOnMacOS does the
    same; it also skips the tests that need a GfxGpuContext, which this layer makes
    only on Vulkan.
  - An empty array of the application arrives as a null pointer. Where SkiaSharp
    throws for null and the native function does nothing, or makes nothing, use
    Items instead of Array (AndroidSkiaApi.Objects.cs).
  - Never return something made up. Not possible with the public API at all:
    NotOnAndroid (the attribute and the exception). Not possible with these
    arguments: throw NotOnAndroid.With ("...").

The WebGPU operations: CodeBrix.WebGpu.Native is a binding of the same C headers
to another engine (wgpu), with the same names, signatures, structs and values.
So most operations only cast, and a script writes those:

    python3 -I tools/native-layer/android_webgpu.py split      (or check)

  WebGpu/Generated/     what it writes: AndroidFunctions.g.cs, the overrides, and
                        SharedGpuCalls.g.cs, the functions that make, drop, use or
                        submit something WebGPU and Skia can share, and the one
                        for the engine's build information (the list SHARED in
                        the script). Those go through an object whose
                        methods are virtual, given to AndroidWebGpu when it is
                        created. Never call one of them past that object
  WebGpu/AndroidWebGpu*.cs
                        the overrides written by hand, where the engines differ.
                        The script leaves out what it finds there

  - Run it after native_layer.py split changed the WebGPU operations, and after
    adding or removing an override by hand. regenerate.sh runs it.
  - A new version of CodeBrix.WebGpu.Native: change it in both .csproj files (the
    library's and the tests'), run the tests. WebGpuBindingTests compares the two
    compiled bindings with WebGpu/accepted-binding-differences.txt and fails for
    anything that list does not have. It says how to accept a change.
  - The engine's natives are built with changes of its own, whose names are in its
    build information. Skia needs some of them: AndroidWebGpu.RequireChangesForSkia
    refuses an engine without them. When Skia needs another, name it there.
  - The two contract versions (Constants.ApiVersion in each binding) number two
    different contracts. Never compare them with each other.
  - A device without an uncaptured-error callback gets one from the library
    (UncapturedErrorLog in the main library, which the desktop library uses too):
    such errors go to the application's log callback, or else to
    System.Diagnostics Trace, which Android writes to its log.

One GPU for WebGPU and Skia (GpuSharing/): GfxGpuContext.CreateWebGpu makes a
Graphite context of SkiaSharp on the Vulkan device behind the WebGPU device. The
two renderers know nothing of each other, so DeviceSharing, the object the calls
of SHARED go through, and SharedGpuDevice keep these rules:

  - Lock: one lock for each device around EVERY submit to its queue: WebGPU's,
    Skia's, the present, the fences, and the making of a Skia context, which
    submits work of its own. Never held while waiting for the GPU. A waiting
    wgpuDevicePoll waits on a Vulkan fence and then polls without waiting, because
    the engine lets no submit through while it waits.
  - Queue handles: the engine makes a NEW handle whenever it is asked for the
    device's queue. Every one has to be known (DeviceGetQueue is in SHARED): two
    threads on the Vulkan queue at once hang the GPU.
  - Whose image: always the engine's. Skia draws only into images with the
    input-attachment usage, which the engine gives to every color target with one
    sample, not to depth textures, multisampled ones, or those of a surface. Skia
    makes its own depth and multisample attachments. Textures that fit
    SharedTextureRules get the usages Skia needs in addition, and are noted while
    the application has a handle; no other texture is given to Skia to draw into.
  - Lifetime of a texture: the engine frees the image when its own work is done
    and no handle is left. It does not know of Skia's work, so the library holds a
    reference from Skia's first wrapper until Skia has released the last, which it
    does when the GPU has finished. The reference goes in Collect, never inside
    Skia's callback. No wgpuTextureDestroy reaches the engine while Skia uses the
    texture: it would free the image at once.
  - New textures: the engine clears a texture before the first use it knows of.
    Skia's use is none, so a texture Skia draws into first would be cleared
    afterwards. The first hand-over has a pass that loads the texture and draws
    nothing: the engine then clears it before Skia comes, if nothing is in it yet.
  - Memory: the engine frees nothing before the GPU has finished with it, so a loop
    that makes and drops textures faster than the GPU works would fill the memory.
    Beyond MaxDroppedBytes a new texture waits for the GPU.
  - Loss of the device: the engine destroys its textures in the next poll. An image
    it has handed out (CodebrixTextureGetVulkanInfo, which HasImage calls before
    Skia sees the texture) lives on until the last wgpuTextureRelease, which then
    frees it at once and waits for nothing: hence the reference above. The engine's
    image views do not live on; Skia has its own.
    Nothing can be inserted into a Skia context after a loss (BeginInsert), because
    the engine hands out no image and moves no texture any more. Wrapping a texture
    and drawing go on without effect, for the application that does not know yet.
    For what was inserted before:
      wgpuDeviceDestroy  the textures are moved to Skia's layout first, and the
                         engine's call waits until Skia has submitted and drawn
      a loss the engine  Skia still submits. The layouts are not known, so
      finds itself       DiscardForSkia changes them without the content, and
                         read-backs that wait for that submit give null
    SharedLossTests lose devices of the second kind, over a memory budget. The
    library hears of every loss (NoteLoss), also without the application's callback.
  - Layouts: while Skia has wrappers, both sides meet in one "home" layout.
    Before Skia's submit WebGPU moves the image there (hand-over). For a texture
    that is there already the engine puts no barrier, so the library adds one
    behind the color writes: Skia's covers its drawing, but not the change of
    layout its render pass begins with. An operation that is not drawing on a
    canvas (snapshot, read-back, copy, drawing a surface) leaves another layout:
    GraphiteRecorder.Disturb notes it, it counts from the moment the recording
    is inserted, and a last invisible draw puts the image back (settle). The
    next WebGPU submit begins with a change of state that makes the engine wait
    for what Skia did (hand-back).
  - Lifetime: Skia crashes when anything with GPU memory is deleted after its
    context, so recorders, recordings, surfaces and images hold the context
    (HandleTable.Attach), and the context holds the device. So does whatever is
    made of such an image: a shader, a filter, a paint, a recorded picture
    (GraphiteHold). An operation that makes something of an object which may have
    GPU memory in it returns Holding (...); a test finds one that does not.
  - Surfaces are deleted on their recorder's thread: GfxGpuRecorder does that.
  - Image providers: SkiaSharp ends the object a provider returns. An uploaded
    image can be given many times because it has a cache of SkiaSharp's own
    (GraphiteUpload).
  - The Backend property of a context made from a WebGPU device says WebGpu, as on
    the desktop.

Pixels prove little about layouts and barriers: with each of those safeguards
switched off they stay right on the GPUs tried. The Khronos validation layer shows
it. After any change in GpuSharing/, run the tests under it (it comes with the
Android emulator, in emulator/lib64/vulkan/layers of the SDK):

    VK_ADD_LAYER_PATH=<that folder> VK_INSTANCE_LAYERS=VK_LAYER_KHRONOS_validation
    VK_LAYER_VALIDATE_SYNC=1 VK_LAYER_DEBUG_ACTION=VK_DBG_LAYER_ACTION_LOG_MSG
    VK_LAYER_REPORT_FLAGS=error,warn VK_LAYER_LOG_FILENAME=stdout

  - Log to stdout, not to a file: the layer empties the file for every new Vulkan
    instance, and nearly every test makes one.
  - Run SharedLossTests under it as well: with an engine that frees the images they
    crash or give errors about them.
  - SHARED_GPU_FAULTS=NoHandOver (or NoSettle, NoHandBack) switches a safeguard
    off; SharedTextureTests must then give errors, or the layer is not at work.
  - Use the newest layer there is: an older one does not check everything. The one
    for Android is a library in the release files of the Vulkan-ValidationLayers
    repository. Put it into a test application's APK (lib/<ABI>/) and make the
    WebGPU instance with InstanceFlag.Validation; the messages go to the log
    callback. It can be loaded only about a hundred times in one process, once for
    each instance, so run the tests in parts.
  - Expected: SYNC-HAZARD-WRITE-AFTER-WRITE about the depth aspect of an
    attachment (Skia's own), and for shaders of the WebGPU tests
    VUID-StandaloneSpirv-None-10684 (the engine's).

On a device (compared with the desktop library on an x64 PC), these differences
are expected and are not faults:
  - The 32-bit color type of the platform is RGBA, not BGRA. Compare with red and
    blue exchanged; the text of a scene that names the type differs too.
  - The edges of letters: SkiaSharp's Android build of Skia smooths text with a
    fixed gamma (skia_use_fixed_gamma_text), the desktop builds do not.
  - System fonts, and single color values by 1 or 2 (gradients, rotated images,
    noise), because another processor or GPU rounds in another way.
  - Texts of .NET exceptions: a trimmed Release application has keys in their
    place.

tests/CodeBrix.GraphicsCore.Android.Tests compiles that source for net10.0 and
runs it on Linux, macOS or Windows. NativeBackend.UseForTests, which only the
tests can reach, chooses it in place of the desktop library.
  - OperationTests: every operation is implemented or on the list.
  - PackageTests: the package's dependencies, and that its AGENT-README names every
    operation on the list that an application can reach.
  - SceneTests: every method marked [Scene] is drawn there and, in a second
    process (CodeBrix.GraphicsCore.Android.DesktopScenes), with the desktop
    library; the results have to be equal byte for byte. Pictures (Scene.Picture)
    are also drawn by the GPU, through Graphite into a WebGPU texture, and compared
    the same way; differences of the shader compilers are listed in the test, and
    on Windows, where the desktop library draws with Direct3D 12, rounding is
    accepted. That
    comparison turns Skia's internal multisampling off: by default Skia
    antialiases paths with four samples, but not on Intel through Vulkan, so on
    such a machine path edges look different from the desktop's. A difference
    counts only when it repeats: SkiaSharp's Skia sometimes sets one or two
    pixels wrong on an Intel GPU (the comment in SceneTests says how often). One
    pixel of the desktop library's own picture (shaped_text) was wrong once on
    such a GPU as well. It never came again, and why is not known.
  - GpuSharing/: both renderers on one device.
  - With -p:WithMainTests=true the main library's own tests, and those of
    Graphics3D, run on it as well, and none may fail. A test of something only
    the desktop library has calls AndroidLayer.Skip with the reason, right before
    the first step that is different; in the other test projects that call is not
    compiled. Run it after every change of the Android library.


THE GFX NAMES
=============
No public type here is named like a SkiaSharp type, so that both libraries can
be used in one file:

    types              SK... -> Gfx...            SKCanvas -> GfxCanvas
                       Skia... -> GfxSkia...      SkiaExtensions -> GfxSkiaExtensions
                       SKGraphite... -> GfxGpu... SKGraphiteContext -> GfxGpuContext
                       SkiaSharpVersion -> GfxSkiaVersion
    method names       ...SK... -> ...Gfx...      ToSKColor -> ToGfxColor
    "Dawn"             WebGpu, or dropped         CreateDawn -> CreateWebGpu

Types without the prefix keep their names, and so do the internal classes named
after a native API (SkiaApi, HarfBuzzApi ...), the native entry points, the
SkiaLibraryName constants (the native library's name) and the property
GfxSvg.SkiaModel.

Merging SkiaSharp code (upstream still uses the old names): EVERY merge needs
the rename. Bring the namespaces to this repository's form first, because a
name written SkiaSharp.SKPaint is taken for the real SkiaSharp's and kept. Then
run tools/gfx-rename/gfx_rename.py (python3, standard library only) on the
folder that holds the new code, which can be this repository:

    python3 -B tools/gfx-rename/gfx_rename.py --profile graphicscore --dry-run --report <file.txt> <folder>
    python3 -B tools/gfx-rename/gfx_rename.py --profile graphicscore <folder>

  * It renames whole identifiers in code, doc comments, strings, project files
    and docs, and the files named after a type. It never changes a
    "//was previously:" comment, graphicscore-native-tools/, its own folder or
    src/CodeBrix.GraphicsCore.Android/, whose code uses the real SkiaSharp.
    A second run changes nothing.
  * It works from the lists in names/, never from a pattern. A new upstream
    name is reported under "Unlisted ... names" and not changed: add it to the
    list it belongs to and run again, until none is reported.
        names/types-public.txt, types-internal.txt    types
        names/members.txt                             members with SK in the name
        names/scoped.txt                              members renamed only for
                                                      certain types
        names/tests-graphicscore.txt                  test classes and methods
        names/keep.txt                                names that stay
        names/keep-tables.txt                         lines that stay: rename
                                                      tables in the docs
  * Afterwards run tools/native-layer/native_layer.py split: the names are part
    of the platform layer's hash.
  * After changing the script, run its self-test:
        python3 -B tools/gfx-rename/selftest/run.py
  * The profiles consumer and platform do the same for repositories that use
    this one. They skip files that use the real SkiaSharp. make_aliases.py
    drafts alias files for source compiled against both libraries;
    check_clashes.py looks for a new name that is already taken.
    build_names.py made the first lists; running it again loses the lines added
    by hand.

The public API of a build against that of the last release with the old names
(its listing is in tools/gfx-rename/compare-api/), once the names are translated
(exit code 0: no difference):

    tools/gfx-rename/compare-api/run-compare.sh <this repository> Release <folder for the report>

It ends with "the APIs differ" and exit code 1, because of exactly three
differences, all in CodeBrix.GraphicsCore.Svg and all intended:
  - Extra: the property GfxSvgSettings.EnableExternalResources, the switch for
    what a document may fetch. The owner decided on it; CodeBrix.SkiaSvg has the
    same one on SKSvgSettings.
  - Extra: the property GfxSvgSettings.EnableSystemFonts. The owner decided that
    the fonts an application registers are the only ones, without falling back to
    those of the system (TypefaceProviders/RegisteredFonts.cs); this is the switch
    for applications that want both.
  - Changed declaration: GfxSkiaSvgAssetLoader also implements
    ISvgExternalResourceOptions, which carries that switch. The interface is
    internal, so nothing changes for a consumer.
The script has no list of accepted differences, so read its report: Missing has
to be 0, Extra 2 and Changed 1, with the names above. Anything else is a
mistake, or needs the owner's decision and a line here.

It also fails when CodeBrix.GraphicsCore.Desktop.dll or, when it was built,
CodeBrix.GraphicsCore.Android.dll has a public type; they must have none. The
.NET SDK for Android would write a public class Resource into the latter; the
property AndroidGenerateResourceDesigner in its project file stops that.


TESTING
=======
    dotnet test --solution CodeBrix.GraphicsCore.slnx

or, for a reliable exit code, build and execute the test assemblies directly:

    dotnet build CodeBrix.GraphicsCore.slnx
    dotnet tests/CodeBrix.GraphicsCore.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Tests.dll
    dotnet tests/CodeBrix.GraphicsCore.Graphics3D.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Graphics3D.Tests.dll
    dotnet tests/CodeBrix.GraphicsCore.Svg.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Svg.Tests.dll
    dotnet tests/CodeBrix.GraphicsCore.Android.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Android.Tests.dll

One namespace only (example):

    dotnet tests/CodeBrix.GraphicsCore.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Tests.dll \
        -namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests

THE TEST RUNNER IS Microsoft.Testing.Platform (MTP), selected by global.json at
the repo root. Do not delete that file: without it `dotnet test` falls back to
the VSTest bridge, which fails on the .NET 10 SDK. MTP output ends in a "Test
run summary:" block.

Test dependencies: xunit.v3, xunit.runner.visualstudio, Microsoft.NET.Test.Sdk
and SilverAssertions.ApacheLicenseForever. No coverage collector is referenced.
Every test project but the Android tests references
CodeBrix.GraphicsCore.Desktop and all desktop platform projects, so the committed
native libraries are copied into the test output (each under
runtimes/<rid>/native/; the resolver picks the machine's own). The Android tests
reference the packages that library is built on instead. The Svg tests also
reference
CodeBrix.Imaging.ApacheLicenseForever (reading and comparing rendered PNGs;
the Svg library itself does not use it).

GPU tests need a GPU adapter of the platform's backend (Vulkan on Linux,
Direct3D 12 on Windows, Metal on macOS); the WebGPU and Graphics3D suites
create real devices. Tests for one backend's native handles skip on the
others.

Render-path tests (WebGpuRenderPath: GpuAuto / GpuNoFallback / Cpu):
RestrictedDriverScenarios.cs in CodeBrix.GraphicsCore.Tests and
CodeBrix.GraphicsCore.Graphics3D.Tests run each scenario in a child process -
the test assembly again, through `dotnet exec` and xUnit's -method filter -
with VK_DRIVER_FILES / VK_ICD_FILENAMES limited to Mesa's lavapipe manifest
(/usr/share/vulkan/icd.d/lvp_icd.json) or to a file that does not exist. The
Vulkan loader reads those variables when a process creates its Vulkan
instance, so they cannot be set in-process. Linux only; the lavapipe
scenarios skip unless mesa-vulkan-drivers is installed. The in-process
render-path tests skip when the machine lacks a hardware or a software
adapter.

Dawn and the software adapter: Dawn's forceFallbackAdapter finds only
SwiftShader on Vulkan (not built here) and nothing on D3D12, so
WebGpuAdapters picks the software adapter (lavapipe, WARP) by
AdapterType == CPU from the adapter list; WARP needs dawn_enable_d3d12 in the
Windows native build. Dawn's Null backend is never chosen.

TEST POLICY - natives and skips:
  * The natives are committed, so tests that need them FAIL when they are
    missing or do not load: the drawing / shaping / animation tests (a
    GraphicsCoreNativeLibraryException) and the Graphics3D GPU tests
    (GpuRequirement: fail when the native is missing; skip only when it
    loads but no usable adapter exists).
  * The WebGpu tests in the main test project (NativeLibraryPresence) skip
    only while the native library (libCodeBrixSkia.so / .dylib,
    CodeBrixSkia.dll) is absent from the test output altogether; once the
    file is there, a load failure fails them.
  * The Svg tests need the natives for everything that draws: they FAIL
    (GraphicsCoreNativeLibraryException) when the natives are missing.
  * Every other skip is a platform or opt-in skip: Windows-only font paths
    and XPS documents, the window system or GPU API of another platform, pixel
    formats raster code cannot address, upstream skips carried over, and the
    Graphics3D gallery / corpus / timing tests that run only when their
    environment variable is set (CODEBRIX_GRAPHICS3D_RENDER_OUTPUT,
    _MODEL_CORPUS, _POLYHAVEN, _MODEL_TIMING, _ANIMATION_TIMING,
    _ENVIRONMENT_TIMING, _WATER_STRESS, ...), and in the Svg tests: resvg
    cases whose reference image was made with macOS text rendering (Linux
    renders glyphs through FreeType; Common/LinuxTestGate.cs), resvg cases
    whose picture differs from the reference for the reason in their Skip
    text (SVG 2, undefined by the specification, a choice of the reference or
    no reference, another font, a setting of the SVG parser that is off by
    default; a Skip never says "TODO", and goes when a change makes the row
    pass), the Windows-only "Sign in"
    comparison and XPS export, and Common/OSXTheory's non-macOS/Linux skip. A
    new skip must be one of those kinds - never "native missing".
  * Load-sensitive: Graphics3D FrameTimerTests bounds a median CPU time. The
    class runs alone (RunAloneCollection), so other tests do not disturb it, but
    other programs on a busy machine can. Run it again before treating a failure
    as a regression.
  * SceneTests of the Android library: a GPU picture that differs is drawn again,
    and only a difference that repeats fails.

Test assets carry an identified licence each (licence file beside the asset
or the licence in the font's name table); THIRD-PARTY-NOTICES.txt item 6
lists them. CodeBrix.SkiaSvg's W3C SVG 1.1 pixel-comparison suite
(W3CTestSuiteTests, run on macOS only) was not ported and its
corpus not copied: its resources/ folder carries fonts under other licences
(GNU FreeFont, GPL-3.0-or-later) - see
tests/CodeBrix.GraphicsCore.Svg.Tests/Externals/README.txt. Tests whose
upstream assets had no identifiable licence were not ported; restoring them
means adding an asset with a known licence first.


PACKAGE-TO-PACKAGE REFERENCES
=============================
The packages are published in LOCKSTEP: one build, one version, all of them
pushed together - never a subset. Graphics3D, Svg, Android and the desktop
platform projects reference the main project by ProjectReference, and that stays so:
at pack time a ProjectReference becomes a package dependency on the main
package at the version of that same build, which is always one that is
published with it. Do not switch these references to PackageReferences.

Graphics3D pins CodeBrix.Imaging.ApacheLicenseForever and
CodeBrix.Graphics3D.Gltf2.MitLicenseForever; the demo sample
(samples/GraphicsCoreDemo/GraphicsCoreDemo.Core) pins the same versions,
and the Svg tests the same CodeBrix.Imaging. Bump them together.
Svg pins CodeBrix.SvgParse.MsplLicenseForever (its only dependency besides
the main package). The animation code uses SvgParse internals
(SvgElementAddress), granted to the assembly name CodeBrix.GraphicsCore.Svg
by InternalsVisibleTo in CodeBrix.SvgParse: pin only a version that has it.

CodeBrix.GraphicsCore.Desktop has no package. Each platform project references
it with PrivateAssets="all", which keeps it out of the package's dependencies,
and its target IncludeDesktopAssemblyInPackage puts the assembly into
lib/net10.0. No XML documentation goes with it: it has no public types. An
application with several platform packages gets the file once, because it is
the same file in all of them. PlatformPackageTests (CodeBrix.GraphicsCore.Tests)
opens the packages of the build and fails when the assembly is missing or a
dependency is wrong. PrivateAssets has a price in the solution: see BUILDING.

Android pins SkiaSharp, SkiaSharp.Skottie, HarfBuzzSharp and
CodeBrix.WebGpu.Native.MitLicenseForever. NuGet treats these versions as the
minimum for every application, so they are also the oldest versions the library
supports. The Android tests pin the same versions; bump both together
(PackageTests compares them).

CodeBrix.Sdl3.ZlibLicenseForever is pinned in the desktop platform projects
and in the samples' Core projects (GraphicsCoreDemo.Core, HelloWorld.Core);
bump all of them together. Nothing else here uses it: the main library's code
must not.


PACKAGING AND PUBLISHING
========================
Every packable csproj carries the family's date-stamped version block
(1.<years since 2026>.<UTC day of year>.<UTC minute of day>) and
GeneratePackageOnBuild, so every build produces fresh packages under
src/<project>/bin/<Configuration>/, all at the same version. (When a build
crosses a full minute the versions can differ by one. Then build again.)
"dotnet pack" does not build (that is how it works with GeneratePackageOnBuild):
it packs what the last build left, under a new version number. So build, and
use "dotnet pack -o <folder>" only right after a build, to collect the packages
in one folder.

Publishing (lockstep, see PACKAGE-TO-PACKAGE REFERENCES):
  1. Commit the natives of all seven platforms, each built from the same
     source. Every .provenance.txt lists the same patches, except that a patch
     which changes only the code of other platforms may be missing from it:
     patches/codebrix/README.txt says which platform such a patch is for.
  2. Delete the old packages in src/*/bin/Release/ (each build adds new ones
     beside the earlier ones).
  3. dotnet build --configuration Release CodeBrix.GraphicsCore.slnx
  4. Push all packages of that build: the main package first, then the others.

Each package contains its assembly and XML docs, icon-codebrix-128.png,
README.md, AGENT-README.txt and THIRD-PARTY-NOTICES.txt (the main and
desktop platform packages share the root README.md / AGENT-README.txt;
Graphics3D, Svg and Android pack their own, Android its own notices too).

A DOCUMENT THAT SHIPS IN A DESKTOP PACKAGE SAYS ONE THING ABOUT ANDROID: which
package an application adds there. The root README.md and AGENT-README.txt have
one passage each for that, with Android in one line that names the package. Who
builds for a desktop needs no workload and should never wonder about one, so
everything else is in src/CodeBrix.GraphicsCore.Android/. PlatformPackageTests
checks the packages of the root documents. (The Svg package names Android's VectorDrawable format, and
the WebGPU binding the standard's surface type for Android; that is meant.)

Each desktop platform package also contains
CodeBrix.GraphicsCore.Desktop.dll in lib/net10.0 and
runtimes/<rid>/native/ with the native libraries and the licence text
beside each (LICENSE-CodeBrixSkia.txt, LICENSE-CodeBrixHarfBuzz.txt) - unzip
the package after any change to its pack lines. The macOS and Windows
natives are built on those machines and committed there (adopt), so all
packages are packed together from one machine. Graphics3D's
PackageContentTests check its package. The main package also carries the
native-module headers under include/ (webgpu/webgpu.h from the vendored
Dawn tree; dawn/webgpu.h and dawn/dawn_version.h - Dawn's generated headers
for the pinned Dawn, adopted by linux/build.sh adopt into
graphicscore-native-tools/codebrix/webgpu/include-dawn/; wgpu.h,
codebrix_wgpu.h, codebrix_wgpu_procs.h / .rs from
graphicscore-native-tools/codebrix/webgpu/include/; and
LICENSE-CodeBrixWebGpuHeaders.txt composed by
graphicscore-native-tools/licenses/compose-headers-license.sh, also run by
adopt). The native build gates that the header set compiles as C11 and
C++17. Jeremy publishes.


CODING CONVENTIONS
==================
- File layout: no leading blank line; (preserved upstream header for ported
  files); usings (System.* first, alphabetical, one block, none below the
  namespace); file-scoped namespace (ported files add
  "//was previously: <namespace>;"); the code.
- Own CodeBrix code carries no provenance comments: the WebGpu/ folder and
  Graphics3D came from CodeBrix.WebGpu (our own repository) and have no
  "//was previously:" lines. The SkiaSharp-family files have them, and so do
  the Svg files that came from Svg.Skia (through CodeBrix.SkiaSvg): they
  keep Svg.Skia's header and CodeBrix.SkiaSvg's
  "//Was previously: namespace <Svg.Skia namespace>;" comment verbatim
  (it names the UPSTREAM namespace - never add a "was previously:
  CodeBrix.SkiaSvg" line). Svg files without one are CodeBrix.SkiaSvg's own.
  Behaviour that departs from Svg.Skia inside such a file is marked where it
  happens with a "//was previously: <upstream code or behaviour>" comment
  (CodeBrix.SkiaSvg's convention; its MAINTAINER-README lists the filter and
  reference-cycle departures), including this repository's own: a missing
  external SVG font document does not fail rendering
  (SvgFontTextRenderer.TryGetSvgFont) and ToXps returns false where Skia
  has no XPS backend (GfxPictureExtensions).
- Svg: GfxSvg and the scene-graph / animation / interaction types are in the
  plain CodeBrix.GraphicsCore.Svg namespace despite their source folders
  (public API - do not add sub-namespaces). Where the shim types
  (CodeBrix.GraphicsCore.Svg.ShimSkia) and the real Skia types meet, the
  source qualifies the real ones in full (CodeBrix.GraphicsCore.Skia.GfxPicture).
- SkiaSharp's global-using aliases (NativeAliases) are not allowed here:
  every ported file declares the file-local "using sk_xxx_t =
  System.IntPtr;" aliases it uses.
- The ported #if branches were resolved to the net10.0 branch; the only
  remaining condition is #if DEBUG (SkiaSharp's Debug-only object checks).
- No global usings, no ImplicitUsings, no LangVersion, no NoWarn.
- XML doc comments on every public member.
- Tests: <ClassUnderTest>Tests.cs, method names Member_snake_case or
  snake_case, //Arrange //Act //Assert, expression-bodied single statements,
  SilverAssertions fluent style, TestContext.Current.CancellationToken.

NULLABILITY - A SITUATIONAL EXCEPTION. The family forbids "?" on reference
types; this repository relaxes that ONLY to keep ported code compatible with
the libraries it came from. <Nullable> stays unset in every project, and each
ported file keeps the nullable context it had in its source project:
  * Files from SkiaSharp, HarfBuzzSharp, SkiaSharp.Skottie, .SceneGraph and
    .Resources (projects with nullable enabled project-wide) carry
    "#nullable enable" at the top (after any preserved header, above the
    usings) and keep their "?" annotations - unless the file had
    "#nullable disable", which then becomes no directive.
  * *.generated.cs files get NO directive: the compiler treats them as
    generated code, whose nullable context is disabled by default - the
    context they had upstream too (adding "enable" produces warnings
    SkiaSharp never had).
  * Files from SkiaSharp.HarfBuzz, the WebGpu/ binding, Graphics3D and Svg
    (CodeBrix.SkiaSvg had nullable off) stay unannotated (no "?" on
    reference types, no directive).
  * Test projects: nullable unset, no directives.
  * New code follows the family rule (no "?" on reference types, no "!").

API PARITY RULES (main assembly)
  * The Skia API's members, overloads and defaults are SkiaSharp's; its types
    have the names of THE GFX NAMES, and the WebGPU binding has
    CodeBrix.WebGpu's names. Do not rename anything beyond those rules, and
    never give a public type a name that a SkiaSharp type has.
  * Departures from SkiaSharp in the Graphite types, to keep in a merge:
    GC.KeepAlive after every native call that takes a managed object's handle,
    and a surface nobody disposed is deleted by its recorder
    (GfxSurface.Dispose (bool), GfxGpuRecorder.AdoptSurface), never on the
    finalizer thread, where Skia crashes while the recorder is in use. That
    holds for every GfxSurface object of a Graphite surface: a second object
    finds the recorder in GfxGpuRecorder's table of native surfaces. So a new
    operation that returns an existing native surface must make its object
    with GfxSurface.GetObjectOfCanvas, never with GfxSurface.GetObject. A
    recorder also keeps its context.
  * Departures from SkiaSharp in who keeps whom, to keep in a merge. SkiaSharp
    lets the owner of native memory be collected while an object that uses the
    memory is still held, which then reads or writes freed memory:
      - GfxObject.OwnedBy also keeps the owner from the child (a surface's
        canvas and properties, a picture recorder's and a document's canvas).
        Use it for every new object whose native memory another one owns.
      - GfxNWayCanvas and GfxOverdrawCanvas keep their canvases, a GfxRunBuffer
        its builder.
      - They also take a canvas out before the native one is deleted: with the
        object whose end ends it (GfxObject.NativeLifetime, LeaveNWayCanvases).
        A new kind of canvas that ends in another way has to call
        LeaveNWayCanvases, as GfxDocument does for an XPS page and
        GfxGpuRecorder for its surfaces. Skia's overdraw canvas cannot be without
        a canvas, so it gets a stand-in that draws nothing.
      - A GfxPictureRecorder begins and ends an empty recording after each one
        (End). Skia's recorder gives its commands to the picture, but its canvas
        goes on adding to them, also when the picture is gone.
      - A GfxTextBlobBuilder that handed out a GfxRawRunBuffer keeps itself until
        Build or Dispose (withRuns). The struct has pointers only, as SkiaSharp's
        has, under which the builder can be collected.
      - GfxSurface.Create, GfxImage.FromPixels and GfxBitmap.InstallPixels keep
        the owner of a pixmap's pixels (GfxPixmap.pixelSource). Image and bitmap
        do it with Skia's release callback, because native objects such as a
        picture keep the pixels longer than the managed object lives.
      - The finalizer of a GfxDocument aborts it, and that of an SVG canvas
        leaves the native canvas alone, when their stream is being collected
        too (OutputStreamReference): deleting them writes to the stream.
      - HarfBuzz Blob.FromStream pins its bytes until HarfBuzz releases them.
  * Departure from SkiaSharp for disposed objects: a call that needs the native
    object throws an ObjectDisposedException (THE PLATFORM LAYER). In SkiaSharp
    it ends the process.
  * Departure from SkiaSharp for the text of annotations (GfxCanvas.DrawUrl...,
    DrawNamedDestination..., DrawLinkDestinationAnnotation with a string): the
    letters outside of ASCII are percent-encoded UTF-8. SkiaSharp writes "?" for
    each. The Android library must go on using SkiaSharp's overloads that take
    data, not those that take a string. NonAsciiTextTests compares the bytes in
    the PDF file on both.
  * Departure from SkiaSharp for icons and cursors: GfxCodec.Create copies them
    before Skia gets them (NATIVE FIX LIST, icons and cursors).
  * Departure from SkiaSharp when Skia can make no shader: GfxShader.CreatePicture
    and CreateImage return null, as every other factory of a shader does.
    SkiaSharp's throw an ArgumentNullException for the picture or image that is
    there.
  * Departures from SkiaSharp for application code that throws in a callback, to
    keep in a merge. In SkiaSharp the exception runs into the native code that
    called it, which ends the process:
      - Every callback of the two DelegateProxies classes (Skia/, HarfBuzz/) calls
        the application through one of the guards in DelegateProxies.cs, a new
        one too. They answer with a failure and write the exception to
        System.Diagnostics Trace (CallbackFailures). ApiTests checks it and names
        the callbacks without a guard, with the reasons.
      - After a read that failed or gave nothing the stream says that it is at its
        end, as SkStream::isAtEnd promises: some native loops read until then and
        do not look at how much they got.
      - A drawable whose OnSnapshot throws gives an empty picture: Skia draws a
        picture that lacks a drawable's snapshot through a null pointer.
      - GfxDocument.Close and GfxPicture.Serialize throw the exception of the
        stream after the native call (WriteFailureWatch), never in the callback.
        They also throw when a stream class answered false or a file could not be
        written completely.
      - GfxGpuContext.CreateVulkan (Android only) throws the exception of the
        application's function lookup. VulkanLookup there looks up the first two
        functions before Skia, which calls them without looking whether it got
        them.
      - A stream without a position counts what was written, for PDF documents.
        The JPEG encoding looks whether the flush at its end failed.
  * Ganesh stays out: no GR* type, no member taking one, no gr_* import
    (ApiTests enforces the imports).
  * SkiaSharp's [Obsolete(..., error: true)] public members are left out,
    matching SkiaSharp's reference assembly (which strips them); obsolete
    WARNING members stay.
  * The dropped WebGPU features (GLSL, pipeline statistics, GenerateReport,
    device adoption, polygon modes, conservative rasterisation, ShaderF64,
    ray query, binding arrays, cooperative matrix, ClearTexture, pipeline
    cache) are absent at both levels; do not re-add them without a native
    implementation on Dawn.


PROVENANCE AND VENDORED SOURCES
===============================
THIRD-PARTY-NOTICES.txt records every piece of third-party code in the
repository and in the native libraries, with origin and licence: the ported
SkiaSharp C# (MIT), dotnet/runtime's HashCode (MIT), the wgpu-native
extension API restated in wgpu.h and the binding (MIT), webgpu-headers
(BSD-3-Clause), Graphics3D's tone-mapping curves, the Svg code from Svg.Skia
(MIT, through CodeBrix.SkiaSvg), the test and sample assets (among them the
resvg corpus, MPL-2.0, and W3C SVG 1.1 suite documents, W3C 3-clause BSD). The native libraries' complete notices are the composed
LICENSE-CodeBrixSkia.txt / LICENSE-CodeBrixHarfBuzz.txt.
graphicscore-native-tools/ holds the vendored native sources, vendor-pins.txt
and UPSTREAM.txt (every pin and where it came from).


NOTES
=====
- The native libraries carry "codebrix" in every file name and export their C
  interface under codebrix_-prefixed names (plus the wgpu* WebGPU names), so
  an application can load them beside the SkiaSharp and HarfBuzzSharp native
  libraries without conflict. Coexisting with another library that exports
  wgpu* (CodeBrix.WebGpu's libcodebrix_wgpu) is not a goal.
- Not built: RAW/DNG decoding (dng_sdk + piex are not vendored). SkiaSharp
  has none either, so this is no gap in SkiaSharp parity.
- The demo sample is the end-to-end check of Graphite and Graphics3D on one
  device and of the window paths (X11 / Wayland through
  GraphicsCoreDemo.Linux, Win32 and Metal through the .Windows / .MacOS
  heads); run it headless after native or layer changes and look at the PNGs:
      dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --headless <folder> --scene all
- TO FIX IN A FUTURE VERSION - SVG text in a generic font family is slow
  where many fonts are installed. On a Linux laptop with several hundred font
  families, one card with three short texts in "sans-serif" took about half a
  second to load, nine tenths of it in GetFontStyles (about 30 ms a call,
  where MatchFamily takes about 1 ms). Two causes, both in the search and not
  in the drawing:
    1. GfxSkiaSvgAssetLoader.GetProviderTypeface stores "nothing found" (null)
       in _providerTypefaceCache, but the next lookup takes a stored null for
       invalid, removes it and searches again. So every new character
       searches again. A stored null has to count as an answer; only an entry
       whose Handle is zero is invalid.
    2. FontManagerTypefaceProvider.FromFamilyName calls GetFontStyles only to
       see whether the family has any styles. MatchFamily alone, or an answer
       that is kept for each family name, avoids the call.
  Null is the usual answer for "sans-serif": where it resolves to the default
  typeface, FromFamilyName rejects the match and the default is used later.
  Keep that result when fixing the two causes, and check that replacing
  FontManager or the list of providers still leads to a new search. The code
  is the same in CodeBrix.SkiaSvg and CodeBrix.GraphicsCore.Svg: fix both.
- TO ADD IN A FUTURE VERSION - the function table for native modules on
  Android. Android and the desktop are meant to offer the same, and this is a
  gap: on the desktop, native code (Rust, C, C++) can draw with the
  application's WebGPU device (root AGENT-README.txt, NATIVE MODULES). On
  Android CodeBrixWebGpuNative.GetProcTable throws
  PlatformNotSupportedException, and with it CodebrixDeviceHandoff.Fill / From.
  It is C# work in src/CodeBrix.GraphicsCore.Android/ only: no native library
  has to be rebuilt, and no public name is added.
    Where: AndroidWebGpu.CreateProcTable. DesktopBackend.CreateProcTable is the
           model for the header and the order of the entries.
    1. The table has to be the MAIN library's: CodebrixProcTable.Symbols in
       its order, its signature hash, and Constants.ApiVersion of the main
       binding. Never hand out the table of CodeBrix.WebGpu.Native: it is
       longer, has another order and numbers another contract.
    2. A function whose override only casts can be the engine's own export,
       found by name.
    3. Every other function needs an entry point in C# (UnmanagedCallersOnly,
       Cdecl) that calls the override: the functions of SHARED in
       tools/native-layer/android_webgpu.py, which must never go past
       DeviceSharing (two threads on the Vulkan queue at once hang the GPU),
       and the overrides written by hand in WebGpu/AndroidWebGpu*.cs. Let the
       script write these entry points and the choice between 2 and 3, so that a
       function that moves to SHARED later cannot keep a direct entry.
    4. No exception may leave such an entry point: it would end the process.
       Report it through the log callback and return what the C function returns
       on failure. That goes for the operations of NotOnAndroid too; no entry
       may be null.
    5. WebGpu.GetProcAddress gives addresses of the engine for the functions of
       3 as well. Give the same entry points there.
    Tests: turn the_function_table_for_native_modules_is_refused in
           AndroidWebGpuTests around; call every kind of entry through the
           table; submit through it while Skia draws on the same device, under
           the validation layer (THE ANDROID LIBRARY); run a small native module
           on a device. The tests of CodebrixProcTable and the hand-offs in
           CodeBrix.GraphicsCore.Tests must pass with -p:WithMainTests=true,
           without a skip for this.
    Documents: src/CodeBrix.GraphicsCore.Android/AGENT-README.txt says in two
           places that it is not supported (WHAT MUST NOT HAPPEN, and the list
           of what is not supported). A module on Android uses the table only:
           linking to the engine's library would go past DeviceSharing.
    Then:  CodeBrix.Android can let native modules draw in its
           WebGpuRenderView. Its MAINTAINER-README.txt, NOTES, says how.
- IDEAS FOR A FUTURE VERSION - CodeBrix.GraphicsCore.Graphics3D. Found while
  games with 3D scenes, effects and many lights were built on it. Nothing here
  is a wrong picture: 1 to 3 are about speed and garbage, 4 and 5 are things
  that are missing. It is all C# and WGSL: no native library has to be rebuilt.
  Every new member is added beside the old ones, which keep working as today.
    1. A sky that changes. GraphicsContext.CreateProceduralSky takes 6 to 9 ms
       of CPU time on a laptop even with very small cubes, so a day that turns
       into night costs a picture each time the sky is made again. Reason:
       EnvironmentBaker.Build makes three cube textures, a uniform buffer, a
       view for every face and level, and the bind groups, submits the frame
       more than once and then drops all of it except the cubes.
         Idea:  bake into an EnvironmentMap that exists already, for example
                GraphicsContext.UpdateProceduralSky(map, sky). It keeps the
                textures, views, groups and the buffer, and records everything
                into one submit, or into the frame of the caller. Only for maps
                with IsProcedural true and with the sizes they were made with.
                Spreading the faces over several pictures would be a second
                step.
         Tests: an updated map has the same pixels as a new one with the same
                options; an update of a map from a panorama is refused.
    2. Garbage in each picture. ParticleSystem.Update allocates every time:
       about 300 bytes for one emitter and 4 KB for 60. Reason: new lists in
       Update, PlanStep and SpawnBatches and the array of counts.
         Idea:  keep the lists and the array as fields and clear them. PlanStep
                and SpawnBatches are static and tested alone: let them fill
                lists that they are given.
         Tests: GC.GetAllocatedBytesForCurrentThread does not grow over a
                number of updates with one and with many emitters.
    3. Many local lights. PbrModelRenderPath chooses up to 16 local lights for
       the whole view, and the loop under LOCAL_LIGHTS in PbrBodyShader visits
       all of them in every pixel, also where none of them reaches the object.
         Idea:  choose per instance: compare the bounding sphere of the
                instance with the range of each chosen light and put one bit
                for each light into the instance flags (bit 0 is taken by
                "receives shadows"). The loop then visits only the set bits. An
                unlimited range (0) always sets its bit. Measure first: it pays
                with many small lights in a large scene, and not with one big
                ground that all of them reach.
         Tests: the same pixels with and without the choice.
    4. Lit particles and local lights. ParticleSystem.DrawLit uses the ambient
       and the key light only, as its documentation says. So a fire or a torch
       does not light its own smoke.
         Idea:  add the chosen local lights, calculated once for each particle
                in the vertex shader, and make it a choice that is off at
                first, so that existing scenes look the same.
    5. Models that are not in a folder. GraphicsContext.LoadModel(Stream) can
       find the .bin and the pictures beside a .gltf or .glb only in a folder
       on the disk. That leaves out models in an Android asset, in an archive
       or in an embedded resource. ModelTextureCache has the same limit: it is
       keyed by the full path and can only be filled by the loader.
         Idea:  an overload with a function that opens a file by its name,
                LoadModel(Stream stream, Func<string, Stream> openFile,
                ModelLoadOptions options = null). Schema.ReadContext.Create
                takes such a function already. The pictures have to be read
                through it too, and the cache needs a key that is not a path
                on the disk, for example a name given with the options.
         Until then: read the files yourself, load a model that carries
                everything in itself, and set shared pictures with
                Model.SetMaterialTexture.
         Tests: a model with a .bin and a picture beside it, loaded from
                memory only, has the same pixels as from the folder; two models
                with one picture share the texture; a missing file says its
                name.


================================================================================
END OF MAINTAINER-README
