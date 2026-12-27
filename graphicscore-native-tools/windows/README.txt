windows/ - building the CodeBrix.GraphicsCore natives for Windows (win-x64, win-arm64)
======================================================================================

  .\build-win-x64.ps1            build CodeBrixSkia.dll + codebrix_harfbuzz.dll (win-x64) and gate them
  .\build-win-x64.ps1 adopt      copy the last good build + the composed licence files + .provenance.txt
                                 into src\CodeBrix.GraphicsCore.WindowsX64\runtimes\win-x64\native\
  .\build-win-arm64.ps1          the same for win-arm64
  .\build-win-arm64.ps1 adopt    ... into src\CodeBrix.GraphicsCore.WindowsArm64\runtimes\win-arm64\native\

  (Windows PowerShell 5.1 or PowerShell 7, from any prompt - the scripts import the Visual Studio
  developer environment themselves. If script execution is blocked:
      pwsh -NoProfile -ExecutionPolicy Bypass -File .\build-win-x64.ps1 )

Both RIDs are built on ONE x64 Windows machine: win-x64 natively, win-arm64 cross-compiled
(vcvarsall x64_arm64). On an ARM64 Windows machine win-arm64 is native and win-x64 cross-compiled.
Shape copied from CodeBrix.WebGpu's wgpu-native-tools\windows\.

WHAT IS BUILT
-------------
The same two libraries as on Linux (..\README.txt), with the Windows backends:
  CodeBrixSkia.dll         Skia m159, Graphite on Dawn (Dawn's DIRECT3D 12 backend only),
                           DirectWrite fonts (no GDI font manager, as SkiaSharp), XPS, Skottie, the
                           C API renamed codebrix_*, the WebGPU layer (wgpu*). Exports exactly
                           codebrix_* + the wgpu* names of ..\codebrix\webgpu\expected-exports.txt.
  codebrix_harfbuzz.dll    HarfBuzz; exports exactly codebrix_hb_* (every public hb_* function).
No "lib" prefix: the C# loads "CodeBrixSkia" / "codebrix_harfbuzz". The C runtime is STATIC (/MT;
Dawn's CMake MultiThreaded), so no Visual C++ Redistributable is needed. The shader compiler is
FXC - d3dcompiler_47.dll, part of Windows, which Dawn loads from System32 at run time - and only
FXC: DXC (dxcompiler.dll / dxil.dll) is never built or shipped (dawn_use_built_dxc = false).

THE COMPILER
------------
pins.txt WINDOWS_COMPILER=clang-cl: LLVM's clang-cl + lld-link with the Build Tools' headers and
libraries and the Windows SDK (SkiaSharp's choice). msvc switches Skia, Dawn and HarfBuzz to cl.exe
+ link.exe + lib.exe - but ..\codebrix\webgpu\src and ..\codebrix\webgpu\dawn-patches use
__attribute__((weak / visibility)), which cl.exe rejects; those need MSVC spellings first.

PREREQUISITES (the scripts check them and name what is missing; they never install anything)
-----------------------------------------------------------------------------------------------
  1. Visual Studio 2022 or newer, or the Visual Studio Build Tools, with the workload
     "Desktop development with C++" including
       - MSVC x64/x86 build tools
       - a Windows 11 SDK, 10.0.22621 or newer (Skia's DirectWrite code needs IDWriteFontSet4)
       - for win-arm64: "MSVC Build Tools for ARM64/ARM64EC"
       - optional: "C++ CMake tools for Windows" (puts cmake and ninja on PATH inside the
         developer environment - covers item 4)
     winget install Microsoft.VisualStudio.2022.BuildTools   (then add the components above in
     the Visual Studio Installer)
  2. LLVM (clang-cl, lld-link, llvm-nm):   winget install LLVM.LLVM
     Default location C:\Program Files\LLVM; elsewhere set LLVM_DIR=<folder>.
  3. Python 3.9 or newer from python.org:  winget install Python.Python.3.13
     (the Microsoft Store "python.exe" stub does not count; CODEBRIX_PYTHON=<python.exe> picks one)
  4. cmake 3.22 or newer and ninja on PATH (item 1's CMake component, or
     winget install Kitware.CMake  and  winget install Ninja-build.Ninja).
  5. Git for Windows:                      winget install Git.Git
     Its usr\bin\patch.exe applies ..\patches (put at the END of PATH for the build only); its
     bin\bash.exe runs ..\licenses\compose-licenses.sh at adopt time.
  6. gn.exe at the revision ..\linux\pins.env pins (GN_GIT_REVISION). The script looks at
     GN=<path>, then ..\build-scratch\tools\windows\gn.exe, then PATH, and checks `gn --version`.
     When it is missing the script prints these steps:
         New-Item -ItemType Directory -Force ..\build-scratch\tools\windows | Out-Null
         Invoke-WebRequest -Uri "https://chrome-infra-packages.appspot.com/dl/gn/gn/windows-amd64/+/git_revision:dc390672c2b73f5bd3f72fff33a00bb12f88c1d6" -OutFile ..\build-scratch\tools\windows\gn.zip
         (Get-FileHash ..\build-scratch\tools\windows\gn.zip -Algorithm SHA256).Hash
             # A3D2113C2F56F3011E00E86A77F017318F2A7E341CAFD98BAAC70B10EB2B3A44
         Expand-Archive ..\build-scratch\tools\windows\gn.zip -DestinationPath ..\build-scratch\tools\windows -Force
         ..\build-scratch\tools\windows\gn.exe --version    # ... (dc390672c2b7)
  7. Optional, for the coexistence gate: SkiaSharp.NativeAssets.Win32 and
     HarfBuzzSharp.NativeAssets.Win32 at the versions in ..\linux\pins.env in the NuGet cache
     (restore them in any scratch project). Without them that gate is SKIPPED.

THE BUILD ROOT
--------------
The scratch copy of the Skia tree, the gn/ninja build folders and Dawn's CMake build live under
C:\cbgc (pins.txt BUILD_ROOT_DEFAULT; -BuildRoot <folder> overrides): Dawn's CMake object paths
are long, and Windows build tools stop at 260 characters, so the root must be short. Allow a few
GB. The results go to ..\build-scratch\output\<rid>\ in the repository (git-ignored).

FILES
-----
  pins.txt               the Windows-only pins: THE COMPILER, LLVM and build-root defaults, gn CIPD
                         URL + zip sha256, tool floors, DLL names, the allowed imports (the shared
                         pins are read from ..\linux\pins.env)
  build-common.ps1       the build, the gate, BUILD-INFO.txt, adopt (dot-sourced by the two scripts)
  build-win-x64.ps1, build-win-arm64.ps1   one per RID; -BuildRoot, -Jobs, -NinjaFlags "-k 0"
  compat\dlfcn.h         dlopen/dlsym on LoadLibraryA/GetProcAddress, so the coexistence gate
                         compiles ..\linux\coexistence-check.c unchanged

HOW THE BUILD WORKS
-------------------
  1. ..\codebrix\tools\prepare_source.py mirrors ..\skia\ into <build root>\skia\ and applies
     ..\patches\codebrix\ (0010 adapts Skia's Dawn build to Windows: the arm64 target for clang-cl,
     the host's rc.exe/mt.exe, no /WHOLEARCHIVE) and the WebGPU layer's Dawn patches; ..\codebrix\
     is overlaid. gen_c_api_exports.py writes the codebrix_ rename header (forced in with /FI) and
     the expected export list into <build root>\gen\.
  2. gn gen <build root>\skia\out\<rid> with the Linux feature set and the Windows backends
     (target_os="win", Dawn D3D12 only, DirectWrite, /MT; win_vc / win_sdk / the toolset version
     from the developer environment; the args are printed and recorded in BUILD-INFO.txt); ninja
     builds both libraries.
  3. Export control (..\codebrix\BUILD.gn): a .def file with exactly the expected names; HarfBuzz's
     public functions are exported as "codebrix_hb_x=hb_x" entries, so only the prefixed names are
     exported. Each DLL gets a PDB (public symbols; named by file name only) and a link map.
  4. Gate, BUILD-INFO.txt. Nothing is fetched at any step (no git-sync-deps, no fetch-gn,
     DAWN_FETCH_DEPENDENCIES=OFF).

OUTPUT (..\build-scratch\output\<rid>\)
-------------------------------------
  CodeBrixSkia.dll, codebrix_harfbuzz.dll   what the package ships (as linked)
  BUILD-INFO.txt     toolchain (Visual Studio, MSVC toolset, SDK, LLVM, cmake, ninja, gn + its
                     sha256, Python, patch), pins, patches, gn args, sizes, sha256, imports, gates
  unstripped\        the PDBs (crash triage, never shipped), export lists, expected lists, the C#
                     entry-point list, the ninja log, gates.txt
  include\dawn\      Dawn's generated webgpu.h / dawn_version.h (compared with the committed copy)

GATES (all must pass or be SKIPPED; adopt refuses a build with a failed gate)
-----------------------------------------------------------------------------
  * PE machine type of the RID (0x8664 x64, 0xAA64 ARM64).
  * CodeBrixSkia.dll exports exactly codebrix_<every SK_C_API / SK_X_API function minus gr_*>
    plus exactly the WebGPU layer's wgpu* names - nothing else; no gr_* function is linked (link
    map).
  * codebrix_harfbuzz.dll exports exactly codebrix_<every public hb_* function> - nothing else.
  * Every native function the C# in src\CodeBrix.GraphicsCore.Desktop imports
    (EntryPoint = "...") is exported by its library; finding no import there fails too.
  * Imports: Windows system DLLs only (pins.txt WINDOWS_ALLOWED_IMPORTS + the api-ms-win-* / ext-ms-* API sets);
    no vcruntime / msvcp / ucrtbase / api-ms-win-crt (the C runtime is static); no dxcompiler /
    dxil; no dxcompiler.dll / dxil.dll built anywhere.
  * Dawn's CMake configuration (cmake_dawn\CMakeCache.txt): D3D12 on; D3D11, Vulkan, Metal,
    OpenGL/GLES off; DAWN_USE_BUILT_DXC off; CMAKE_MSVC_RUNTIME_LIBRARY MultiThreaded; SPIR-V reader
    on; no dependency fetching.
  * The native-module headers compile as C11 and C++17 (clang-cl); Dawn's generated
    dawn/webgpu.h and dawn_version.h equal the committed codebrix\webgpu\include-dawn\ copies.
  * Coexistence: ..\linux\coexistence-check.c (with compat\dlfcn.h, built by cl for the RID) loads
    SkiaSharp's libSkiaSharp.dll and libHarfBuzzSharp.dll FIRST, then ours; each Skia draws and
    reads a pixel back, each HarfBuzz fills a buffer, ours creates a WebGPU instance, and ours
    exports no unprefixed sk_* / hb_* name. SKIPPED for win-arm64 built on an x64 machine (it
    cannot execute ARM64 code - output\win-arm64\unstripped\coexistence-check.exe runs it on an ARM64 Windows
    machine to run it there), and when SkiaSharp's natives are not in the NuGet cache.
