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
This repository produces ten NuGet packages: three libraries and seven
platform packages.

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
    platform's two native libraries:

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

The main package does NOT depend on the platform packages: consumers add the
platform package for each platform they run on. Each platform package depends
on the main package.

What the main assembly holds:
    Skia/, HarfBuzz/, Skottie/   the SkiaSharp-family C# (SkiaSharp,
                                 HarfBuzzSharp, SkiaSharp.HarfBuzz,
                                 SkiaSharp.Skottie, .SceneGraph, .Resources),
                                 ported with the Ganesh GPU API removed
    WebGpu/                      the WebGPU binding (the API of
                                 CodeBrix.WebGpu.Native, our own code, on
                                 libCodeBrixSkia instead of libcodebrix_wgpu)
    root                         GraphicsCoreNativeLibraries (+ exception),
                                 RuntimeMarshalling.cs (the ONE
                                 [assembly: DisableRuntimeMarshalling] for the
                                 whole assembly - never add a second),
                                 InternalsVisibleTo.cs


REPOSITORY LAYOUT
=================
    src/CodeBrix.GraphicsCore/              the main library (managed code)
    src/CodeBrix.GraphicsCore.Graphics3D/   the Graphics3D library, with its own
                                            README.md and AGENT-README.txt
    src/CodeBrix.GraphicsCore.Svg/          the SVG library (CodeBrix.SkiaSvg on
                                            this repository's Skia API), with its
                                            own README.md and AGENT-README.txt
    src/CodeBrix.GraphicsCore.<Platform>/   the seven platform packages (LinuxX64,
                                            LinuxArm64, LinuxRiscv64, MacOSArm64,
                                            MacOSX64, WindowsX64, WindowsArm64):
                                            the adopted native libraries under
                                            runtimes/<rid>/native/ (+ their
                                            licence files, .provenance.txt and
                                            a README.txt that is never packed)
                                            and the <Platform>Runtime constants
    tests/CodeBrix.GraphicsCore.Tests/      tests of the main library (Skia/,
                                            HarfBuzz/, Skottie/, WebGpu/,
                                            Content/ test assets) and of the
                                            seven platform packages' constants
    tests/CodeBrix.GraphicsCore.Graphics3D.Tests/
                                            tests of the Graphics3D library
                                            (Assets/ test assets)
    tests/CodeBrix.GraphicsCore.Svg.Tests/  tests of the Svg library (Assets/,
                                            TestAssets/ copied to the output;
                                            Externals/resvg and ChromeReference/
                                            read in place; a nested
                                            .gitattributes keeps them byte for
                                            byte)
    samples/HelloWorld/                     the two sample applications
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

    Root files:
      CodeBrix.GraphicsCore.slnx   the solution. Its Solution Items folder
                                   lists .gitattributes, .gitignore,
                                   AGENT-README.txt, EXTRAS-README.txt,
                                   global.json, icon-codebrix-128.png,
                                   LICENSE, MAINTAINER-README.txt,
                                   nuget.config, README-INDEX.txt, README.md
                                   and THIRD-PARTY-NOTICES.txt; its Tests
                                   folder holds the three test projects; its
                                   Samples folder holds the eight sample
                                   projects (two Cores, six heads).
      global.json                  selects the Microsoft.Testing.Platform test
                                   runner; pins no SDK.
      nuget.config                 nuget.org only.
      .gitattributes               LF everywhere; vendored upstream trees and
                                   the shipped natives are never converted.
      icon-codebrix-128.png, LICENSE, README.md, AGENT-README.txt,
      MAINTAINER-README.txt, EXTRAS-README.txt, README-INDEX.txt,
      THIRD-PARTY-NOTICES.txt, and the eight AI-agent pointer files
      (AGENTS.md, CLAUDE.md, .clinerules, .cursorrules,
      .cursor/rules/agent-readme.mdc, .windsurfrules,
      .github/copilot-instructions.md, .junie/guidelines.md).


BUILDING
========
    dotnet build --configuration Release CodeBrix.GraphicsCore.slnx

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
machine's own RID.


NATIVE FIX LIST - DO THESE AT THE NEXT NATIVE REBUILD
=====================================================
Known faults that can only be fixed in the native libraries. READ THIS LIST
BEFORE STARTING ANY WORK THAT REBUILDS THE BINARIES: the code is shared, so
each fix needs all seven platforms rebuilt and adopted, and should not miss
the next one. Last checked against the source on 2026-12-23. Delete an entry
when its fix is in the adopted binaries of all seven platforms. "G" numbers
are those of the GraphicsCore FIXLIST of 2026-12-21 / 2026-12-22 (its G2 was
C# only and is done).

    1  DevicePoll accepts another device's submission index    our layer
    2  Texture format table promises what Dawn refuses (G3)    our layer
    3  Releasing a lost device can abort the process (G4)      Dawn
    4  Some SPIR-V shaders end the process (G1)                Dawn

  "Our layer" is graphicscore-native-tools/codebrix/webgpu/src/: edit it
  directly. A Dawn fix is a new patch in codebrix/webgpu/dawn-patches/ (never
  an edit of the vendored tree); first check whether a newer Dawn has it.

1. A NEW DEVICE CAN INHERIT A FREED DEVICE'S SUBMISSION COUNT
   Where:   extensions.cpp, StateOf(). It keeps one QueueState per WGPUQueue
            ADDRESS and never removes one.
   Fault:   when a device is released and a later device's queue gets the
            same address, the new queue starts with the old queue's counts.
            wgpuDevicePoll and wgpuCodebrixDevicePoll then accept a submission
            index the device never returned (instead of the Validation error /
            InvalidSubmissionIndex), and the device's first own index is not
            1. Waiting on a device's own submissions should be unaffected: its
            indices still only grow.
   Seen:    macOS arm64, 2026-12-23: 150 devices made and released in turn;
            every reused address (148 of 150) accepted a bad index. The code
            is the same on every platform.
   Test:    DevicePollTests.DevicePoll_with_a_foreign_submission_index_and_
            no_scope_reaches_the_uncaptured_error_callback fails now and then
            because of this (5 of 21 parallel runs of the WebGpu tests alone;
            never when run by itself or with -parallel none). Until the
            rebuild, that failure is this fault, not a regression.
   Fix:     give every new device's queue a fresh QueueState, for example by
            replacing the map entry where wrappers.cpp creates the device
            (wgpuAdapterRequestDevice AND wgpuAdapterCreateDevice). Do not
            free the old state: a late work-done callback may still use it.
   After:   add a test that makes and releases devices until a queue address
            repeats, then checks that a foreign index is refused.

2. THE TEXTURE FORMAT TABLE PROMISES WHAT DAWN REFUSES (G3)
   Where:   capabilities.cpp, the fixed table behind
            wgpuCodebrixAdapterGetTextureFormatFeatures.
   Fault:   it sets flags for which Dawn then reports a validation error:
              R32Uint, R32Sint            MultisampleX4: never valid
              R16/RG16/RGBA16 Snorm       MultisampleResolve: never valid
              R16/RG16/RGBA16 Unorm       MultisampleResolve: only with
                                          Unorm16TextureFormats
              R16/RG16/RGBA16 Unorm       Blendable: only with
                                          TextureFormatsTier1
              all six 16-bit norm formats Filterable: only with
                                          Unorm16TextureFormats or
                                          Unorm16Filterable
            Dawn's rules: ComputeFormatCapabilities() and
            sampleTypeForNorm16Formats in its src/dawn/native/Format.cpp.
   Now:     WebGpu.GetTextureFormatFeatures (C#) clears these flags. The raw
            CodebrixAdapterGetTextureFormatFeatures call and native modules
            that use the function table still get the wrong answer.
   Fix:     put the same rules in the table. wgpuAdapterGetFormatCapabilities
            is no help: it can only return Linux DRM data.
   After:   the C# correction (RefusedFormatFeatures) only clears flags, so
            it may stay; remove the "raw call is uncorrected" remarks from
            its XML docs and AGENT-README.txt.

3. RELEASING A LOST DEVICE CAN ABORT THE PROCESS (G4)
   Where:   Dawn, src/dawn/native/Queue.cpp, ~QueueBase():
            DAWN_CHECK(mTasksInFlight->Empty()).
   Fault:   if a device is lost while a buffer made with
            BufferHostMappedPointer is alive, the buffer's dispose callback is
            queued (vulkan/BufferVk.cpp) after the queue has stopped running
            tasks. The callback never comes, and releasing the device aborts.
            No correct order of calls avoids it. Losing and releasing a device
            without such buffers is clean.
   Seen:    Linux, Vulkan, on an Intel GPU and on lavapipe, with a forced
            loss: make the buffer, lose the device, poll, release the buffer,
            release the device. d3d12/BufferD3D12.cpp queues its callback the
            same way (not run). Metal uses another path, the callback task
            manager (metal/BufferMTL.mm; not run). Dawn's main branch of
            2026-12-22 still had the fault.
   Fix:     run the dispose callback at once when the device is already
            disconnected, or empty the queue once more when the device is
            destroyed. Removing the check alone is not enough: the callback
            would still never come.
   After:   remove the pitfall from AGENT-README.txt (COMMON PITFALLS TO
            AVOID) and the sentence on BufferHostMappedPointer.

4. SOME SPIR-V SHADERS END THE PROCESS, VALID ONES INCLUDED (G1)
   Where:   Dawn's shader compiler (Tint), reached by DeviceCreateShaderModule
            with ShaderSourceSPIRV. On an internal error it never returns:
            ~InternalCompilerError() in src/tint/utils/ice/ice.cc reports the
            error and then traps.
   Fault:   the process ends instead of the module failing. Seen with:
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
   Now:     consumers avoid it by sending WGSL (CodeBrix.GraphicsCore.Shader
            translates SPIR-V to WGSL).
   Fix:     the hardest of the four, and there may be no small patch: an
            internal error would have to come back as a compile error, and the
            segfault and the memory case are separate faults. At least re-test
            these cases whenever the Dawn pin moves.

Not faults, but they also need a rebuild - decide on each at that time:
  - Surface acquire has no time limit: Dawn calls vkAcquireNextImageKHR with
    an endless timeout (vulkan/SwapChainVk.cpp), so SurfaceGetCurrentTexture
    can block the calling thread (about 1 s per frame was measured on X11
    with the monitor off).
  - SKGraphiteContext.IsDeviceLost is always false: Skia's Dawn shared
    context does not override isDeviceLost(). Documented; use the device-lost
    callback.
  - SurfaceSourceSwapChainPanel (WinUI) is not translated for Dawn. The C#
    struct SurfaceDescriptorFromWindowsWinUISwapChainPanel is the way that
    should work; neither has been tried in a real WinUI window.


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
  edited by hand or by the build. patches/skia/ holds the three upstream
  Google chrome/m159 fixes, which revendor.sh applies (they are part of the
  vendored tree). UPSTREAM.txt records where every pin comes from;
  BUILD-PROVENANCE.txt records the build that produced the committed
  binaries.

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
  only on macOS, and the macOS build needs it).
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
  edited. The C# keeps its internal method names and points every import at
  the prefixed name: [LibraryImport(SKIA, EntryPoint = "codebrix_<C name>")]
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
                         trampolines; the Dawn log sink
    src/extensions.cpp, capabilities.cpp
                         the kept wgpu.h extensions (wgpu-native semantics)
                         and the codebrix extensions (contract version 5)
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

  The C# binding (src/CodeBrix.GraphicsCore/WebGpu/Native/Generated/*.g.cs)
  and the layer's generated/proc_status.inc, struct_layouts.inc,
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
  WebGpu.GetTextureFormatFeatures (C#) clears flags that the native table
  (src/capabilities.cpp) promises and Dawn refuses. It only clears, so it
  stays right when the table is corrected; TextureFormatFeaturesTests compares
  the answers with what Dawn accepts.

NATIVE LOADING (managed side)
  One DllImportResolver for the whole assembly
  (WebGpu/Native/Interop/WgpuLibrary.cs, installed by the static
  constructors of WebGpu, SkiaApi and HarfBuzzApi) resolves both
  "CodeBrixSkia" and "codebrix_harfbuzz": runtimes/<rid>/native/ under the
  application base folder, then the base folder, then the assembly's folder
  the same way, then the operating system's search.
  GraphicsCoreNativeLibraries uses the same probing. SkiaApi's static
  constructor turns a DllNotFoundException into
  GraphicsCoreNativeLibraryException naming the platform package; the
  version check (SkiaSharpVersion, NativeMinimum from
  Skia/VersionConstants.cs) compares the milestone the native reports.


TESTING
=======
    dotnet test --solution CodeBrix.GraphicsCore.slnx

or, for a reliable exit code, build and execute the test assemblies directly:

    dotnet build CodeBrix.GraphicsCore.slnx
    dotnet tests/CodeBrix.GraphicsCore.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Tests.dll
    dotnet tests/CodeBrix.GraphicsCore.Graphics3D.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Graphics3D.Tests.dll
    dotnet tests/CodeBrix.GraphicsCore.Svg.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Svg.Tests.dll

One namespace only (example):

    dotnet tests/CodeBrix.GraphicsCore.Tests/bin/Debug/net10.0/CodeBrix.GraphicsCore.Tests.dll \
        -namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests

THE TEST RUNNER IS Microsoft.Testing.Platform (MTP), selected by global.json at
the repo root. Do not delete that file: without it `dotnet test` falls back to
the VSTest bridge, which fails on the .NET 10 SDK. MTP output ends in a "Test
run summary:" block.

Test dependencies: xunit.v3, xunit.runner.visualstudio, Microsoft.NET.Test.Sdk
and SilverAssertions.ApacheLicenseForever. No coverage collector is referenced.
Every test project references all seven platform projects, so the committed
native libraries are copied into the test output (each under
runtimes/<rid>/native/; the resolver picks the machine's own). The Svg tests also reference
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
    and XPS documents, pixel formats raster code cannot address, OpenGL
    adapters (none on Linux), upstream skips carried over, and the
    Graphics3D gallery / corpus / timing tests that run only when their
    environment variable is set (CODEBRIX_GRAPHICS3D_RENDER_OUTPUT,
    _MODEL_CORPUS, _POLYHAVEN, _MODEL_TIMING, _ANIMATION_TIMING,
    _ENVIRONMENT_TIMING, _WATER_STRESS, ...), and in the Svg tests: resvg
    cases whose reference image was made with macOS text rendering (Linux
    renders glyphs through FreeType; Common/LinuxTestGate.cs), upstream's
    not-yet-passing resvg cases (Skip = "TODO" - remove the Skip when a
    change makes a row pass), the Windows-only "Sign in" comparison and XPS
    export, and Common/OSXTheory's non-macOS/Linux skip. A new skip must be one of
    those kinds - never "native missing".
  * Load-sensitive: Graphics3D FrameTimerTests bounds a median CPU time; it
    can fail in a fully parallel run on a busy machine. Re-run it alone (or
    the suite with -parallel none) before treating it as a regression.

Test assets carry an identified licence each (licence file beside the asset
or the licence in the font's name table); THIRD-PARTY-NOTICES.txt item 6
lists them. CodeBrix.SkiaSvg's W3C SVG 1.1 pixel-comparison suite
(W3CTestSuiteTests, 526 rows, run on macOS only) was not ported and its
corpus not copied: its resources/ folder carries fonts under other licences
(GNU FreeFont, GPL-3.0-or-later) - see
tests/CodeBrix.GraphicsCore.Svg.Tests/Externals/README.txt. Tests whose
upstream assets had no identifiable licence were not ported; restoring them
means adding an asset with a known licence first.


PACKAGE-TO-PACKAGE REFERENCES
=============================
The ten packages are published in LOCKSTEP: one build, one version, all ten
pushed together - never a subset. Graphics3D, Svg and the seven platform
projects reference the main project by ProjectReference, and that stays so:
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
by InternalsVisibleTo in CodeBrix.SvgParse (published from 1.0.353.1380).

CodeBrix.Sdl3.ZlibLicenseForever is pinned in src/CodeBrix.GraphicsCore and
in samples/GraphicsCoreDemo/GraphicsCoreDemo.Core; bump the two together.


PACKAGING AND PUBLISHING
========================
Every packable csproj carries the family's date-stamped version block
(1.<years since 2026>.<UTC day of year>.<UTC minute of day>) and
GeneratePackageOnBuild, so every build produces fresh packages under
src/<project>/bin/<Configuration>/, all ten at the same version.

Publishing (lockstep, see PACKAGE-TO-PACKAGE REFERENCES):
  1. Commit the natives of all seven platforms (each built from the same
     source - every .provenance.txt lists the same patches).
  2. Delete the old packages in src/*/bin/Release/ (each build adds ten more
     beside the earlier ones).
  3. dotnet build --configuration Release CodeBrix.GraphicsCore.slnx
  4. Push the ten packages of that build: the main package first, then the
     other nine.

Each package contains its assembly and XML docs, icon-codebrix-128.png,
README.md, AGENT-README.txt and THIRD-PARTY-NOTICES.txt (the main and
platform packages share the root README.md / AGENT-README.txt; Graphics3D
and Svg pack their own). Each platform package also contains
runtimes/<rid>/native/ with the native libraries and the licence text
beside each (LICENSE-CodeBrixSkia.txt, LICENSE-CodeBrixHarfBuzz.txt) - unzip
the package after any change to its pack lines. The macOS and Windows
natives are built on those machines and committed there (adopt), so all ten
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
  reference-cycle departures), including this repository's two: a missing
  external SVG font document no longer fails rendering
  (SvgFontTextRenderer.TryGetSvgFont) and ToXps returns false where Skia
  has no XPS backend (SKPictureExtensions).
- Svg: SKSvg and the scene-graph / animation / interaction types are in the
  plain CodeBrix.GraphicsCore.Svg namespace despite their source folders
  (public API - do not add sub-namespaces). Where the shim types
  (CodeBrix.GraphicsCore.Svg.ShimSkia) and the real Skia types meet, the
  source qualifies the real ones in full (CodeBrix.GraphicsCore.Skia.SKPicture).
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
  * Public type and member names are SkiaSharp's (and CodeBrix.WebGpu's);
    only namespaces change. Do not rename for style.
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
  itself dropped RAW/DNG decoding, so this is no gap in SkiaSharp parity.
- The demo sample is the end-to-end check of Graphite and Graphics3D on one
  device and of the window paths (X11 / Wayland through
  GraphicsCoreDemo.Linux, Win32 and Metal through the .Windows / .MacOS
  heads); run it headless after native or layer changes and look at the PNGs:
      dotnet run --project samples/GraphicsCoreDemo/GraphicsCoreDemo.Linux -- --headless <folder> --scene all


================================================================================
END OF MAINTAINER-README
