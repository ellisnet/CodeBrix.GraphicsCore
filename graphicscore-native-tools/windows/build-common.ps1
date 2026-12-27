# =============================================================================================
# build-common.ps1 - shared machinery for the Windows builds of the CodeBrix.GraphicsCore natives
#                    (win-x64, win-arm64): CodeBrixSkia.dll + codebrix_harfbuzz.dll
# =============================================================================================
#
# Dot-source this from build-win-x64.ps1 / build-win-arm64.ps1; do not run it directly. Shape
# copied from CodeBrix.WebGpu's wgpu-native-tools\windows\build-common.ps1 (Visual Studio found
# with vswhere and its developer environment imported with vcvarsall; native tools run through
# Invoke-Native; the PE machine type read from the header; Windows PowerShell 5.1 and PowerShell 7).
#
# WHAT IT DOES, IN ONE PARAGRAPH
#   The same build as ..\linux\container-build.sh, on the Windows machine itself:
#   codebrix\tools\prepare_source.py makes the scratch copy of the vendored Skia tree (..\skia\ +
#   ..\patches\codebrix\ + the WebGPU layer's Dawn patches + the ..\codebrix\ overlay) under the
#   build root (default C:\cbgc - short, because Dawn's CMake object paths are long), the C API
#   rename header and expected export list are generated, gn + ninja build both libraries (Skia
#   with Graphite on Dawn, Dawn's Direct3D 12 backend through Skia's third_party\dawn\build_dawn.py
#   and CMake, the WebGPU layer, HarfBuzz) with clang-cl (THE COMPILER: pins.txt WINDOWS_COMPILER),
#   the static C runtime (/MT) and FXC (d3dcompiler_47.dll, part of Windows) as the only shader
#   compiler - DXC is neither built nor shipped. The result is gated and described in
#   ..\build-scratch\output\<rid>\BUILD-INFO.txt; `adopt` copies a build whose gates all passed
#   (or were SKIPPED) into the package. Everything compiled comes from this repository; nothing
#   is downloaded (no git-sync-deps, no fetch-gn, DAWN_FETCH_DEPENDENCIES OFF).
#
# PREREQUISITES (checked, named, never installed - see README.txt):
#   * Visual Studio 2022 or newer, or the Build Tools, with "Desktop development with C++" (MSVC
#     x64/x86 build tools + a Windows 11 SDK 10.0.22621 or newer); for win-arm64 also the
#     "MSVC ... ARM64/ARM64EC build tools" component
#   * LLVM (clang-cl, lld-link, llvm-nm) in C:\Program Files\LLVM (or LLVM_DIR=<folder>)
#   * Python 3 (>= 3.9; python.org's installer - the Microsoft Store stub is not enough)
#   * cmake (>= 3.22) and ninja on PATH (Visual Studio's "C++ CMake tools for Windows" component
#     puts both there inside the developer environment, or install them separately)
#   * Git for Windows (its patch.exe applies ..\patches; its bash.exe composes the licence files)
#   * gn.exe at the revision ..\linux\pins.env pins: on PATH, at
#     ..\build-scratch\tools\windows\gn.exe, or named by GN=<path> (the script prints how to get it)
# =============================================================================================

Set-StrictMode -Version 1.0
$ErrorActionPreference = 'Stop'

# ---------------------------------------------------------------------------------------------
# Pins: ..\linux\pins.env (shared by every platform) + pins.txt (Windows only), KEY=VALUE.
# ---------------------------------------------------------------------------------------------
function Read-KeyValueFile {
    param([Parameter(Mandatory)][string] $Path, [Parameter(Mandatory)][hashtable] $Into)
    if (-not (Test-Path -LiteralPath $Path)) { throw "$Path is missing. It is part of the repository; restore it from git." }
    foreach ($line in Get-Content -LiteralPath $Path) {
        $trimmed = $line.Trim()
        if ($trimmed -eq '' -or $trimmed.StartsWith('#')) { continue }
        $eq = $trimmed.IndexOf('=')
        if ($eq -lt 1) { continue }
        $key = $trimmed.Substring(0, $eq).Trim()
        $value = $trimmed.Substring($eq + 1).Trim()
        if ($value.Length -ge 2 -and $value.StartsWith('"') -and $value.EndsWith('"')) { $value = $value.Substring(1, $value.Length - 2) }
        $Into[$key] = $value
    }
}

function Read-Pins {
    param([Parameter(Mandatory)][string] $ToolsDir)
    $pins = @{}
    Read-KeyValueFile -Path (Join-Path $ToolsDir 'linux\pins.env') -Into $pins
    Read-KeyValueFile -Path (Join-Path $ToolsDir 'windows\pins.txt') -Into $pins
    foreach ($required in @('GN_GIT_REVISION', 'COEXIST_SKIASHARP_VERSION', 'COEXIST_HARFBUZZSHARP_VERSION', 'SKIA_LICENSE_FILE_NAME',
                            'HB_LICENSE_FILE_NAME', 'WINDOWS_COMPILER', 'LLVM_DIR_DEFAULT', 'BUILD_ROOT_DEFAULT', 'GN_CIPD_URL_WINDOWS_AMD64',
                            'GN_ZIP_SHA256_WINDOWS_AMD64', 'CMAKE_VERSION_MIN', 'PYTHON_VERSION_MIN', 'WINDOWS_SDK_VERSION_MIN',
                            'SKIA_DLL_NAME', 'HB_DLL_NAME', 'WINDOWS_ALLOWED_IMPORTS')) {
        if (-not $pins.ContainsKey($required)) { throw "No $required in ..\linux\pins.env or windows\pins.txt." }
    }
    if ($pins['WINDOWS_COMPILER'] -ne 'clang-cl' -and $pins['WINDOWS_COMPILER'] -ne 'msvc') {
        throw "windows\pins.txt WINDOWS_COMPILER is '$($pins['WINDOWS_COMPILER'])'; it must be clang-cl or msvc."
    }
    return $pins
}

# ---------------------------------------------------------------------------------------------
# Native commands. Windows PowerShell 5.1 turns every STDERR line of a native command into an
# ErrorRecord when redirected with 2>&1, which $ErrorActionPreference = 'Stop' would turn into a
# termination; so native tools always run through these helpers. $LASTEXITCODE is the tool's.
# ---------------------------------------------------------------------------------------------
function Invoke-Native {
    param([Parameter(Mandatory)][string] $Command, [string[]] $Arguments = @())
    $saved = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try { $output = & $Command @Arguments 2>&1 | ForEach-Object { "$_" } }
    finally { $ErrorActionPreference = $saved }
    return $output
}

# Shows the output live and keeps it in $LogPath; returns the exit code.
function Invoke-NativeLogged {
    param([Parameter(Mandatory)][string] $Command, [string[]] $Arguments = @(), [Parameter(Mandatory)][string] $LogPath)
    $saved = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    try {
        & $Command @Arguments 2>&1 | ForEach-Object { "$_" } | Tee-Object -FilePath $LogPath | Out-Host
        $code = $LASTEXITCODE
    }
    finally { $ErrorActionPreference = $saved }
    return $code
}

function Assert-OnPath {
    param([Parameter(Mandatory)][string] $Tool, [Parameter(Mandatory)][string] $InstallHint)
    $found = Get-Command $Tool -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if (-not $found) {
        throw @"
$Tool is not on PATH.

$InstallHint

This script does not install anything for you. See README.txt (PREREQUISITES).
"@
    }
    return $found.Source
}

function Write-LfText {
    param([Parameter(Mandatory)][string] $Path, [Parameter(Mandatory)][AllowEmptyString()][string] $Text)
    [System.IO.File]::WriteAllText($Path, $Text.Replace("`r`n", "`n"), (New-Object System.Text.UTF8Encoding $false))
}

function Write-LfLines {
    param([Parameter(Mandatory)][string] $Path, [string[]] $Lines = @())
    $text = ''
    if ($Lines.Count -gt 0) { $text = ($Lines -join "`n") + "`n" }
    Write-LfText -Path $Path -Text $text
}

function Get-Sha256 {
    param([Parameter(Mandatory)][string] $Path)
    return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
}

function ConvertTo-ForwardSlashes { param([Parameter(Mandatory)][string] $Path) return $Path.Replace('\', '/') }

# Sorted, unique, ordinal (the LC_ALL=C order of the Linux gate).
function Get-SortedUnique {
    param([object[]] $Items = @())
    $set = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::Ordinal)
    foreach ($item in $Items) {
        if ($null -eq $item) { continue }
        $s = "$item".Trim()
        if ($s -ne '') { [void]$set.Add($s) }
    }
    $array = New-Object string[] $set.Count
    $set.CopyTo($array)
    [System.Array]::Sort($array, [System.StringComparer]::Ordinal)
    return $array      # callers wrap the call in @(...)
}

# Names in $A that are not in $B (ordinal).
function Get-Missing {
    param([string[]] $A = @(), [string[]] $B = @())
    $set = New-Object 'System.Collections.Generic.HashSet[string]' ([System.StringComparer]::Ordinal)
    foreach ($b in $B) { [void]$set.Add($b) }
    return @($A | Where-Object { -not $set.Contains($_) })      # callers wrap the call in @(...)
}

# ---------------------------------------------------------------------------------------------
# Visual Studio (from CodeBrix.WebGpu's build-common.ps1, which runs on Jeremy's machine).
# ---------------------------------------------------------------------------------------------
function Find-VisualStudio {
    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (-not (Test-Path -LiteralPath $vswhere)) {
        throw @"
vswhere.exe was not found at
    $vswhere
which means no Visual Studio 2017-or-newer installer is present. Install Visual Studio 2022 or
newer, or the Build Tools, with "Desktop development with C++" - see README.txt.
"@
    }
    $installPath = & $vswhere -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath | Select-Object -First 1
    if (-not $installPath) { throw 'No Visual Studio installation with the C++ toolset was found. Install the "Desktop development with C++" workload.' }
    $version = & $vswhere -path $installPath -property installationVersion | Select-Object -First 1
    $display = & $vswhere -path $installPath -property catalog_productDisplayVersion | Select-Object -First 1
    $name    = & $vswhere -path $installPath -property displayName | Select-Object -First 1
    return [pscustomobject]@{ Path = $installPath; Version = $version; DisplayVersion = $display; DisplayName = $name }
}

function Test-Arm64ToolsPresent {
    param([Parameter(Mandatory)][string] $VsInstallPath)
    $msvcRoot = Join-Path $VsInstallPath 'VC\Tools\MSVC'
    if (-not (Test-Path -LiteralPath $msvcRoot)) { return $false }
    foreach ($toolset in Get-ChildItem -LiteralPath $msvcRoot -Directory) {
        foreach ($hostDir in @('Hostx64', 'Hostarm64')) {
            if (Test-Path -LiteralPath (Join-Path $toolset.FullName "bin\$hostDir\arm64\cl.exe")) { return $true }
        }
    }
    return $false
}

# Import a developer environment into THIS PowerShell process. $ArchArgument is what vcvarsall
# takes: x64, arm64, x64_arm64 (ARM64 from an x64 host), arm64_amd64 (x64 from an ARM64 host).
function Import-DeveloperEnvironment {
    param([Parameter(Mandatory)][string] $VsInstallPath, [Parameter(Mandatory)][string] $ArchArgument)
    $vcvarsall = Join-Path $VsInstallPath 'VC\Auxiliary\Build\vcvarsall.bat'
    if (-not (Test-Path -LiteralPath $vcvarsall)) { throw "vcvarsall.bat was not found in $VsInstallPath. The C++ workload is not installed in THIS instance." }
    Write-Host "  developer environment: vcvarsall.bat $ArchArgument"
    # The invocation CodeBrix.WebGpu / llama-native-tools use (run for real); keep it.
    $output = & "$env:COMSPEC" /s /c "`"$vcvarsall`" $ArchArgument >nul 2>&1 && set"
    if ($LASTEXITCODE -ne 0) { throw "vcvarsall.bat $ArchArgument failed (exit $LASTEXITCODE). The toolset for that target is probably not installed in this Visual Studio instance." }
    foreach ($line in $output) {
        $eq = $line.IndexOf('=')
        if ($eq -lt 1) { continue }
        Set-Item -Path "Env:$($line.Substring(0, $eq))" -Value $line.Substring($eq + 1)
    }
}

# ---------------------------------------------------------------------------------------------
# The other prerequisites.
# ---------------------------------------------------------------------------------------------

# A real python.exe (the Microsoft Store's python.exe / python3.exe "app execution alias" stubs in
# ...\WindowsApps\ are skipped). CODEBRIX_PYTHON=<python.exe> wins.
function Find-Python {
    param([Parameter(Mandatory)][string] $MinVersion)
    $candidates = @()
    if ($env:CODEBRIX_PYTHON) { $candidates += $env:CODEBRIX_PYTHON }
    $py = Get-Command py -CommandType Application -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($py) {
        $exe = Invoke-Native $py.Source @('-3', '-c', 'import sys; print(sys.executable)')
        if ($LASTEXITCODE -eq 0 -and $exe) { $candidates += ("$(@($exe)[0])").Trim() }
    }
    foreach ($name in @('python', 'python3')) {
        foreach ($c in @(Get-Command $name -CommandType Application -ErrorAction SilentlyContinue)) {
            if ($c.Source -notmatch '\\WindowsApps\\') { $candidates += $c.Source }
        }
    }
    foreach ($c in $candidates) {
        if (-not $c -or -not (Test-Path -LiteralPath $c)) { continue }
        $v = Invoke-Native $c @('-c', 'import sys; print("%d.%d.%d" % sys.version_info[:3])')
        if ($LASTEXITCODE -ne 0 -or -not $v) { continue }
        $v = ("$(@($v)[0])").Trim()
        if ([version]$v -ge [version]$MinVersion) { return [pscustomobject]@{ Path = $c; Version = $v } }
        Write-Host "  note: $c is Python $v, older than $MinVersion - skipped."
    }
    throw @"
No Python $MinVersion or newer was found (the Microsoft Store's python.exe stub does not count).
Install it from https://www.python.org/downloads/windows/ (tick "Add python.exe to PATH"), or:
    winget install Python.Python.3.13
or set CODEBRIX_PYTHON to the full path of a python.exe. Then open a new prompt and re-run.
"@
}

# gn.exe at the pinned revision: GN=<path>, then ..\build-scratch\tools\windows\gn.exe, then PATH.
function Find-Gn {
    param([Parameter(Mandatory)][hashtable] $Pins, [Parameter(Mandatory)][string] $ToolsDir)
    $short = $Pins['GN_GIT_REVISION'].Substring(0, 12)
    $local = Join-Path $ToolsDir 'build-scratch\tools\windows\gn.exe'
    $candidates = @()
    if ($env:GN) { $candidates += $env:GN }
    $candidates += $local
    foreach ($c in @(Get-Command gn -CommandType Application -ErrorAction SilentlyContinue)) { $candidates += $c.Source }
    foreach ($c in $candidates) {
        if (-not (Test-Path -LiteralPath $c)) { continue }
        $v = Invoke-Native $c @('--version')
        if ($LASTEXITCODE -eq 0 -and ("$v" -match [regex]::Escape("($short)"))) { return [pscustomobject]@{ Path = $c; Version = ("$(@($v)[0])").Trim() } }
        Write-Host "  note: $c is gn '$v', not the pinned revision $short - skipped."
    }
    $dir = Split-Path -Parent $local
    throw @"
gn.exe at the pinned revision $($Pins['GN_GIT_REVISION']) was not found
(looked at `$env:GN, $local and PATH).

This script downloads nothing. Get gn from Chrome Infrastructure Package Deployment (CIPD) - the
binary mono/skia's bin/fetch-gn uses - yourself, in PowerShell:

    New-Item -ItemType Directory -Force "$dir" | Out-Null
    Invoke-WebRequest -Uri "$($Pins['GN_CIPD_URL_WINDOWS_AMD64'])" -OutFile "$dir\gn.zip"
    (Get-FileHash "$dir\gn.zip" -Algorithm SHA256).Hash   # must be $($Pins['GN_ZIP_SHA256_WINDOWS_AMD64'].ToUpperInvariant())
    Expand-Archive "$dir\gn.zip" -DestinationPath "$dir" -Force; Remove-Item "$dir\gn.zip"
    & "$dir\gn.exe" --version                              # must print "... ($short)"

(build-scratch\ is git-ignored.) Or put that gn.exe on PATH, or set GN to its full path. Then re-run.
"@
}

# Git for Windows: usr\bin holds patch.exe (prepare_source.py applies ..\patches with it), bin
# holds bash.exe (compose-licenses.sh at adopt time).
function Find-GitForWindows {
    $roots = @()
    foreach ($c in @(Get-Command git -CommandType Application -ErrorAction SilentlyContinue)) {
        $roots += (Split-Path -Parent (Split-Path -Parent $c.Source))      # ...\Git\cmd\git.exe -> ...\Git
    }
    $roots += (Join-Path $env:ProgramFiles 'Git')
    foreach ($r in $roots) {
        if ((Test-Path -LiteralPath (Join-Path $r 'usr\bin\patch.exe')) -and (Test-Path -LiteralPath (Join-Path $r 'bin\bash.exe'))) {
            return [pscustomobject]@{ Root = $r; UsrBin = (Join-Path $r 'usr\bin'); Bash = (Join-Path $r 'bin\bash.exe') }
        }
    }
    throw @"
Git for Windows was not found (its usr\bin\patch.exe applies the patches in ..\patches and its
bin\bash.exe composes the licence files). Install it:
    winget install Git.Git
then open a new prompt and re-run.
"@
}

function Find-Llvm {
    param([Parameter(Mandatory)][hashtable] $Pins)
    $dir = if ($env:LLVM_DIR) { $env:LLVM_DIR } else { $Pins['LLVM_DIR_DEFAULT'] }
    foreach ($tool in @('clang-cl.exe', 'lld-link.exe', 'llvm-nm.exe')) {
        if (-not (Test-Path -LiteralPath (Join-Path $dir "bin\$tool"))) {
            throw @"
LLVM's bin\$tool was not found under $dir.
Install LLVM (clang-cl, lld-link, llvm-nm):
    winget install LLVM.LLVM
It lands in C:\Program Files\LLVM, which this script uses by default; anywhere else, set LLVM_DIR
to the folder that holds bin\clang-cl.exe. Then re-run.
"@
        }
    }
    $v = Invoke-Native (Join-Path $dir 'bin\clang-cl.exe') @('--version')
    return [pscustomobject]@{ Dir = $dir; Version = ("$(@($v)[0])").Trim() }
}

# PE machine type, read straight from the header: 0x8664 x64, 0xAA64 ARM64.
function Get-PeMachine {
    param([Parameter(Mandatory)][string] $Path)
    $fs = [System.IO.File]::OpenRead($Path)
    try {
        $br = New-Object System.IO.BinaryReader($fs)
        $fs.Position = 0x3C
        $fs.Position = $br.ReadInt32()
        if ($br.ReadUInt32() -ne 0x00004550) { throw "$Path is not a PE image." }
        return [int]$br.ReadUInt16()
    }
    finally { $fs.Dispose() }
}

# dumpbin /exports: "ordinal hint RVA name" (a .def alias adds " = internal name" - the exported
# name is the FIRST token after the RVA).
function Get-DllExports {
    param([Parameter(Mandatory)][string] $Path)
    $out = Invoke-Native 'dumpbin' @('/nologo', '/exports', $Path)
    if ($LASTEXITCODE -ne 0) { throw "dumpbin /exports $Path failed (exit $LASTEXITCODE)." }
    $names = @()
    foreach ($line in $out) {
        if ($line -match '^\s*\d+\s+[0-9A-Fa-f]+\s+[0-9A-Fa-f]+\s+(\S+)') { $names += $Matches[1] }
    }
    return @(Get-SortedUnique $names)
}

function Get-DllDependents {
    param([Parameter(Mandatory)][string] $Path)
    $out = Invoke-Native 'dumpbin' @('/nologo', '/dependents', $Path)
    if ($LASTEXITCODE -ne 0) { throw "dumpbin /dependents $Path failed (exit $LASTEXITCODE)." }
    $deps = @()
    $inList = $false
    foreach ($line in $out) {
        $text = $line.Trim()
        if ($text -like 'Image has the following dependencies*') { $inList = $true; continue }
        if ($text -like 'Image has the following delay load dependencies*') { $inList = $true; continue }
        if ($inList) {
            if ($text -eq '') { continue }
            if ($text -like 'Summary*') { break }
            $deps += $text
        }
    }
    return $deps
}

# ---------------------------------------------------------------------------------------------
# The gate.
# ---------------------------------------------------------------------------------------------
$script:GateLines = New-Object System.Collections.Generic.List[string]
$script:GateFailed = $false
function Add-Gate {
    param([Parameter(Mandatory)][string] $Status, [Parameter(Mandatory)][string] $Message)
    $line = "  [$Status] $Message"
    Write-Host $line
    $script:GateLines.Add($line)
    if ($Status -ne 'ok' -and $Status -ne 'SKIPPED') { $script:GateFailed = $true }
}
function Add-GateDetail {
    param([string[]] $Lines = @())
    foreach ($l in ($Lines | Select-Object -First 60)) { $t = "        $l"; Write-Host $t; $script:GateLines.Add($t) }
}

# Exactly the expected names, nothing else.
function Test-ExportSet {
    param([string[]] $Expected, [string[]] $Actual, [Parameter(Mandatory)][string] $What)
    $missing = @(Get-Missing $Expected $Actual)
    $extra = @(Get-Missing $Actual $Expected)
    if ($missing.Count -eq 0 -and $extra.Count -eq 0) { Add-Gate 'ok' "$What == expected ($($Expected.Count))"; return }
    Add-Gate 'FAIL' "$What differ from expected ($($missing.Count) missing, $($extra.Count) unexpected):"
    Add-GateDetail (@($missing | ForEach-Object { "< $_" }) + @($extra | ForEach-Object { "> $_" }))
}

# ---------------------------------------------------------------------------------------------
# THE WHOLE BUILD, for one RID.
# ---------------------------------------------------------------------------------------------
function Invoke-GraphicsCoreWindowsBuild {
    param(
        [Parameter(Mandatory)][string] $Rid,               # win-x64 | win-arm64
        [Parameter(Mandatory)][string] $GnCpu,             # x64 | arm64
        [Parameter(Mandatory)][string] $VcVarsArch,        # x64 | x64_arm64 | arm64 | arm64_amd64
        [Parameter(Mandatory)][int]    $ExpectedMachine,   # 0x8664 | 0xAA64
        [Parameter(Mandatory)][bool]   $CanRun,            # can this host execute the target's code
        [Parameter(Mandatory)][string] $Route,
        [Parameter(Mandatory)][string] $ScriptName,
        [string] $BuildRoot = '',
        [int]    $Jobs = 0,
        [string] $NinjaFlags = ''
    )

    $toolsDir  = Split-Path -Parent $PSScriptRoot          # graphicscore-native-tools\
    $repoDir   = Split-Path -Parent $toolsDir
    $pins      = Read-Pins $toolsDir
    if (-not $BuildRoot) { $BuildRoot = $pins['BUILD_ROOT_DEFAULT'] }
    $src       = Join-Path $BuildRoot 'skia'
    $gen       = Join-Path $BuildRoot 'gen'
    $buildRel  = "out/$Rid"
    $build     = Join-Path $src "out\$Rid"
    $outDir    = Join-Path $toolsDir "build-scratch\output\$Rid"
    $skiaDll   = $pins['SKIA_DLL_NAME']
    $hbDll     = $pins['HB_DLL_NAME']
    $compiler  = $pins['WINDOWS_COMPILER']
    if ($Jobs -le 0) { $Jobs = [Environment]::ProcessorCount }
    $startedAt = (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd HH:mm:ss') + ' UTC'
    $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
    $osCaption = (Get-CimInstance Win32_OperatingSystem).Caption
    $osVersion = [System.Environment]::OSVersion.Version.ToString()
    $machineName = if ($ExpectedMachine -eq 0xAA64) { 'ARM64' } else { 'x64' }

    Write-Host '=============================================================================='
    Write-Host " CodeBrix.GraphicsCore natives - $Rid"
    Write-Host '=============================================================================='
    Write-Host "  started    : $startedAt"
    Write-Host "  host       : $env:PROCESSOR_ARCHITECTURE, $osCaption $osVersion"
    Write-Host "  route      : $Route"
    Write-Host "  compiler   : $compiler (windows\pins.txt WINDOWS_COMPILER)"
    Write-Host "  build root : $BuildRoot"
    Write-Host "  jobs       : $Jobs"
    Write-Host ''

    # --- 1. prerequisites, all of them, before anything is compiled ---------------------------
    Write-Host '--- prerequisites ---'
    if (-not (Test-Path -LiteralPath (Join-Path $toolsDir 'skia\BUILD.gn')) -or -not (Test-Path -LiteralPath (Join-Path $toolsDir 'skia\third_party\externals\dawn'))) {
        throw "The vendored tree $toolsDir\skia is missing or incomplete; it is part of the repository."
    }
    $layerGni = Join-Path $toolsDir 'codebrix\webgpu\webgpu_layer.gni'
    $layerExpected = Join-Path $toolsDir 'codebrix\webgpu\expected-exports.txt'
    if (-not (Test-Path -LiteralPath $layerGni) -or -not (Test-Path -LiteralPath $layerExpected)) {
        throw 'The WebGPU layer (codebrix\webgpu\webgpu_layer.gni + expected-exports.txt) is missing; the Windows build needs it.'
    }
    $vs = Find-VisualStudio
    Write-Host "  Visual Studio : $($vs.DisplayName) $($vs.DisplayVersion) [$($vs.Version)] at $($vs.Path)"
    if ($GnCpu -eq 'arm64' -and -not (Test-Arm64ToolsPresent $vs.Path)) {
        throw @"
The ARM64 C++ build tools are not installed in THIS Visual Studio instance ($($vs.Path)).
Add the component "MSVC Build Tools for ARM64/ARM64EC" (Visual Studio 2022: "MSVC v143 - VS 2022 C++
ARM64/ARM64EC build tools (Latest)") with the Visual Studio Installer, then re-run.
"@
    }
    Import-DeveloperEnvironment -VsInstallPath $vs.Path -ArchArgument $VcVarsArch
    $null = Assert-OnPath 'dumpbin' 'dumpbin ships with the C++ build tools; it is on PATH inside the developer environment.'
    $null = Assert-OnPath 'cl' 'cl ships with the C++ build tools; it is on PATH inside the developer environment.'
    $vcToolsVersion = "$env:VCToolsVersion".Trim()
    $sdkDir = "$env:WindowsSdkDir".TrimEnd('\')
    $sdkVersion = "$env:WindowsSDKVersion".TrimEnd('\')
    if (-not $vcToolsVersion -or -not $sdkDir -or -not $sdkVersion) { throw 'The developer environment has no VCToolsVersion / WindowsSdkDir / WindowsSDKVersion - is a Windows SDK installed with the C++ workload?' }
    if ([version]$sdkVersion -lt [version]($pins['WINDOWS_SDK_VERSION_MIN'])) {
        throw "The Windows SDK the developer environment selected is $sdkVersion; Skia's DirectWrite font manager needs $($pins['WINDOWS_SDK_VERSION_MIN']) or newer. Add a Windows 11 SDK (10.0.22621 or newer) with the Visual Studio Installer."
    }
    $llvm = Find-Llvm $pins
    $python = Find-Python $pins['PYTHON_VERSION_MIN']
    $git = Find-GitForWindows
    $cmakePath = Assert-OnPath 'cmake' 'Install cmake: the Visual Studio Installer component "C++ CMake tools for Windows" (on PATH inside the developer environment), or   winget install Kitware.CMake'
    $cmakeVersionLine = "$(@(Invoke-Native $cmakePath @('--version'))[0])".Trim()
    if ($cmakeVersionLine -match '(\d+\.\d+(\.\d+)?)') {
        if ([version]($Matches[1]) -lt [version]($pins['CMAKE_VERSION_MIN'])) { throw "cmake is $($Matches[1]); Dawn needs $($pins['CMAKE_VERSION_MIN']) or newer." }
    }
    $ninjaPath = Assert-OnPath 'ninja' 'Install ninja: the Visual Studio Installer component "C++ CMake tools for Windows" (on PATH inside the developer environment), or   winget install Ninja-build.Ninja'
    $ninjaVersion = "$(@(Invoke-Native $ninjaPath @('--version'))[0])".Trim()
    $gn = Find-Gn -Pins $pins -ToolsDir $toolsDir
    $gnSha = Get-Sha256 $gn.Path
    $patchVersion = "$(@(Invoke-Native (Join-Path $git.UsrBin 'patch.exe') @('--version'))[0])".Trim()
    $clVersion = "$(@(Invoke-Native 'cl') | Where-Object { $_ -match 'Compiler Version' } | Select-Object -First 1)".Trim()

    Write-Host "  MSVC toolset  : $vcToolsVersion  ($clVersion)"
    Write-Host "  Windows SDK   : $sdkVersion at $sdkDir"
    Write-Host "  LLVM          : $($llvm.Version) at $($llvm.Dir)"
    Write-Host "  python        : $($python.Version) at $($python.Path)"
    Write-Host "  cmake         : $cmakeVersionLine [$cmakePath]"
    Write-Host "  ninja         : $ninjaVersion [$ninjaPath]"
    Write-Host "  gn            : $($gn.Version) [$($gn.Path), sha256 $gnSha]"
    Write-Host "  patch         : $patchVersion [Git for Windows, $($git.Root)]"
    if ($CanRun) { Write-Host "  execute       : $machineName code runs here - the coexistence gate will run" }
    else { Write-Host "  execute       : $machineName code does NOT run on this $env:PROCESSOR_ARCHITECTURE machine - the coexistence gate will be SKIPPED" }
    Write-Host ''

    # The build's environment: a python3.cmd beside nothing else (Skia's toolchain runs
    # "cmd /c python3 ..."), Git's patch.exe at the END of PATH (its usr\bin also has a link.exe and
    # a find.exe, which must not shadow MSVC's / Windows' own), Python for Dawn's CMake.
    New-Item -ItemType Directory -Force -Path $BuildRoot, (Join-Path $BuildRoot 'bin'), $gen | Out-Null
    [System.IO.File]::WriteAllText((Join-Path $BuildRoot 'bin\python3.cmd'), "@`"$($python.Path)`" %*`r`n", (New-Object System.Text.ASCIIEncoding))
    $env:PATH = (Join-Path $BuildRoot 'bin') + ';' + $env:PATH + ';' + $git.UsrBin + ';' + (Join-Path $llvm.Dir 'bin')
    $env:Python3_ROOT_DIR = Split-Path -Parent $python.Path
    $env:Python3_ROOT = $env:Python3_ROOT_DIR
    $env:PYTHONDONTWRITEBYTECODE = '1'

    # --- 2. source ------------------------------------------------------------------------------
    Write-Host '--- source ---'
    # prepare_source.py splits its "<patches dir>:<subdir>" argument at the first ':' - so the
    # Dawn-patches folder is passed RELATIVE to graphicscore-native-tools\ (no drive letter).
    Push-Location $toolsDir
    try {
        $out = Invoke-Native $python.Path @('-I', (Join-Path $toolsDir 'codebrix\tools\prepare_source.py'), (Join-Path $toolsDir 'skia'),
                                            (Join-Path $toolsDir 'codebrix'), (Join-Path $toolsDir 'patches\codebrix'), $src,
                                            'codebrix/webgpu/dawn-patches:third_party/externals/dawn')
        $code = $LASTEXITCODE
    }
    finally { Pop-Location }
    $out | ForEach-Object { Write-Host "  $_" }
    if ($code -ne 0) { throw "prepare_source.py failed (exit $code) - see above." }
    $patchNames = @()
    foreach ($d in @('patches\skia', 'patches\codebrix')) {
        $patchNames += @(Get-ChildItem -LiteralPath (Join-Path $toolsDir $d) -Filter '*.patch' | Sort-Object Name | ForEach-Object { $_.BaseName })
    }
    $patchNames += @(Get-ChildItem -LiteralPath (Join-Path $toolsDir 'codebrix\webgpu\dawn-patches') -Filter '*.patch' | Sort-Object Name | ForEach-Object { "$($_.BaseName)(dawn)" })
    $patchNamesText = $patchNames -join ','
    $out = Invoke-Native $python.Path @('-I', (Join-Path $toolsDir 'codebrix\tools\gen_c_api_exports.py'), $src, $gen, $layerExpected)
    $out | ForEach-Object { Write-Host "  $_" }
    if ($LASTEXITCODE -ne 0) { throw "gen_c_api_exports.py failed (exit $LASTEXITCODE)." }
    Write-Host ''

    # --- 3. gn ----------------------------------------------------------------------------------
    # The Linux feature set (..\linux\container-build.sh GN_ARGS) with the Windows backends: Dawn's
    # Direct3D 12 backend only, DirectWrite fonts (no GDI font manager, as SkiaSharp), the static C
    # runtime (/MT), the C API rename header as a forced include (/FI).
    $genGn = '/' + (ConvertTo-ForwardSlashes $gen)            # GN's spelling of a system-absolute path: /C:/...
    $extraCflags = '"-DSKIA_C_DLL", "/MT", "-DSK_AVOID_SLOW_RASTER_PIPELINE_BLURS", "-DSK_ENABLE_LEGACY_SHADERCONTEXT", "-DSK_USE_SAFE_INSET_FOR_TEXTURE_SAMPLING", ' +
                   "`"/FI$(ConvertTo-ForwardSlashes (Join-Path $gen 'codebrix_c_api_rename.h'))`""
    if ($compiler -eq 'clang-cl') { $compilerArgs = "clang_win=`"$(ConvertTo-ForwardSlashes $llvm.Dir)`"" } else { $compilerArgs = '' }
    $gnArgsLines = @(
        "target_os=`"win`" target_cpu=`"$GnCpu`" is_official_build=true is_debug=false",
        $compilerArgs,
        "win_vc=`"$(ConvertTo-ForwardSlashes (Join-Path $vs.Path 'VC'))`" win_toolchain_version=`"$vcToolsVersion`"",
        "win_sdk=`"$(ConvertTo-ForwardSlashes $sdkDir)`" win_sdk_version=`"$sdkVersion`"",
        'skia_enable_ganesh=false skia_enable_graphite=true skia_use_dawn=true',
        'skia_use_vulkan=false skia_use_gl=false skia_use_direct3d=false',
        'dawn_enable_vulkan=false dawn_enable_opengles=false dawn_enable_d3d11=false dawn_enable_d3d12=true dawn_enable_metal=false',
        'skia_use_icu=false skia_use_harfbuzz=false skia_use_partition_alloc=false',
        'skia_use_system_expat=false skia_use_system_libjpeg_turbo=false',
        'skia_use_system_libpng=false skia_use_system_libwebp=false skia_use_system_zlib=false',
        'skia_enable_skottie=true skia_use_fontconfig=false skia_use_freetype=false skia_enable_fontmgr_win=true skia_enable_fontmgr_win_gdi=false',
        'skia_use_dng_sdk=false skia_use_piex=false skia_enable_tools=false',
        "extra_asmflags=[] extra_cflags=[ $extraCflags ] extra_ldflags=[]",
        "codebrix_gen_dir=`"$genGn`" codebrix_with_webgpu_layer=true codebrix_nm=`"$(ConvertTo-ForwardSlashes (Join-Path $llvm.Dir 'bin\llvm-nm.exe'))`"",
        "codebrix_patch_names=`"$patchNamesText`""
    ) | Where-Object { $_ -ne '' }
    Write-Host '--- gn gen ---'
    $gnArgsLines | ForEach-Object { Write-Host "  $_" }
    New-Item -ItemType Directory -Force -Path $build | Out-Null
    Write-LfLines -Path (Join-Path $build 'args.gn') -Lines $gnArgsLines
    Push-Location $src
    try {
        $out = Invoke-Native $gn.Path @('gen', $buildRel, "--root=$src", "--dotfile=$(Join-Path $src 'codebrix\dotfile.gn')", "--script-executable=$($python.Path)")
        $code = $LASTEXITCODE
    }
    finally { Pop-Location }
    $out | ForEach-Object { Write-Host "  $_" }
    if ($code -ne 0) { throw "gn gen failed (exit $code) - see above." }
    Write-Host ''

    # --- 4. ninja -------------------------------------------------------------------------------
    Write-Host '--- ninja ---'
    $ninjaLog = Join-Path $BuildRoot "ninja-$Rid.log"
    $ninjaArgs = @('-C', $build, '-j', "$Jobs")
    if ($NinjaFlags) { $ninjaArgs += @($NinjaFlags -split '\s+' | Where-Object { $_ -ne '' }) }
    $ninjaArgs += 'codebrix:codebrix'
    $ninjaWatch = [System.Diagnostics.Stopwatch]::StartNew()
    $code = Invoke-NativeLogged -Command $ninjaPath -Arguments $ninjaArgs -LogPath $ninjaLog
    if ($code -ne 0) { throw "ninja failed (exit $code) - the log is $ninjaLog." }
    Write-Host "  ninja finished in $([int]$ninjaWatch.Elapsed.TotalSeconds)s"
    Write-Host ''

    # --- 5. collect -----------------------------------------------------------------------------
    Write-Host '--- collecting ---'
    if (Test-Path -LiteralPath $outDir) { Remove-Item -LiteralPath $outDir -Recurse -Force }
    $u = Join-Path $outDir 'unstripped'
    New-Item -ItemType Directory -Force -Path $outDir, $u, (Join-Path $outDir 'include\dawn') | Out-Null
    foreach ($dll in @($skiaDll, $hbDll)) {
        $built = Join-Path $build $dll
        if (-not (Test-Path -LiteralPath $built)) { throw "$built was not produced." }
        Copy-Item -LiteralPath $built -Destination (Join-Path $outDir $dll)
        $pdb = [System.IO.Path]::ChangeExtension($built, '.pdb')
        if (Test-Path -LiteralPath $pdb) { Copy-Item -LiteralPath $pdb -Destination $u }
    }
    Copy-Item -LiteralPath (Join-Path $gen 'expected-exports-skia.txt') -Destination (Join-Path $u 'expected-exports-skia.txt')
    Copy-Item -LiteralPath (Join-Path $build 'gen\codebrix\expected-exports-harfbuzz.txt') -Destination (Join-Path $u 'expected-exports-harfbuzz.txt')
    foreach ($h in @('webgpu.h', 'dawn_version.h')) {
        Copy-Item -LiteralPath (Join-Path $build "gen\third_party\dawn\include\dawn\$h") -Destination (Join-Path $outDir "include\dawn\$h")
    }
    Copy-Item -LiteralPath $ninjaLog -Destination (Join-Path $u 'ninja.log')
    Write-Host "  $outDir  (the DLLs ship as linked; their PDBs - public symbols - are in unstripped\)"
    Write-Host ''

    # --- 6. the gate ----------------------------------------------------------------------------
    Write-Host '--- gates ---'
    $script:GateLines.Clear()
    $script:GateFailed = $false
    $skiaPath = Join-Path $outDir $skiaDll
    $hbPath = Join-Path $outDir $hbDll

    foreach ($p in @($skiaPath, $hbPath)) {
        $m = Get-PeMachine $p
        if ($m -eq $ExpectedMachine) { Add-Gate 'ok' ('{0}: PE machine 0x{1:X4} ({2})' -f (Split-Path -Leaf $p), $m, $machineName) }
        else { Add-Gate 'FAIL' ('{0}: PE machine 0x{1:X4}, expected 0x{2:X4} ({3})' -f (Split-Path -Leaf $p), $m, $ExpectedMachine, $machineName) }
    }

    # exports == expected lists
    $skiaExports = @(Get-DllExports $skiaPath)
    $hbExports = @(Get-DllExports $hbPath)
    Write-LfLines -Path (Join-Path $u 'exports-skia.txt') -Lines $skiaExports
    Write-LfLines -Path (Join-Path $u 'exports-harfbuzz.txt') -Lines $hbExports
    $skiaExpected = @(Get-SortedUnique (Get-Content -LiteralPath (Join-Path $u 'expected-exports-skia.txt')))
    $hbExpected = @(Get-SortedUnique (Get-Content -LiteralPath (Join-Path $u 'expected-exports-harfbuzz.txt')))
    $skiaCb = @($skiaExports | Where-Object { $_.StartsWith('codebrix_') })
    $skiaWg = @($skiaExports | Where-Object { $_.StartsWith('wgpu') })
    Test-ExportSet -Expected @($skiaExpected | Where-Object { $_.StartsWith('codebrix_') }) -Actual $skiaCb -What "$skiaDll codebrix_* exports (every SK_C_API/SK_X_API function minus gr_*)"
    Test-ExportSet -Expected @($skiaExpected | Where-Object { -not $_.StartsWith('codebrix_') }) -Actual @($skiaExports | Where-Object { -not $_.StartsWith('codebrix_') }) -What "$skiaDll wgpu* exports (codebrix\webgpu\expected-exports.txt)"
    $other = @($skiaExports | Where-Object { -not $_.StartsWith('codebrix_') -and -not $_.StartsWith('wgpu') })
    if ($other.Count -gt 0) { Add-Gate 'FAIL' "$skiaDll exports names that are neither codebrix_* nor wgpu*: $(($other | Select-Object -First 20) -join ' ')" }
    else { Add-Gate 'ok' "$skiaDll exports nothing but codebrix_* and wgpu*" }
    $map = Join-Path $build ([System.IO.Path]::ChangeExtension($skiaDll, '.map'))
    if (Test-Path -LiteralPath $map) {
        if (Select-String -LiteralPath $map -Pattern '\sgr_[a-z][A-Za-z0-9_]*' -CaseSensitive -Quiet) { Add-Gate 'FAIL' "$skiaDll contains Ganesh gr_* C API functions (see its link map $map)" }
        else { Add-Gate 'ok' "$skiaDll contains no Ganesh gr_* C API function (link map)" }
    }
    else { Add-Gate 'FAIL' "the link map $map was not written (codebrix/BUILD.gn passes /MAP)" }
    Test-ExportSet -Expected $hbExpected -Actual $hbExports -What "$hbDll codebrix_hb_* exports (every public hb_* function)"
    $hbOther = @($hbExports | Where-Object { -not $_.StartsWith('codebrix_hb_') })
    if ($hbOther.Count -gt 0) { Add-Gate 'FAIL' "$hbDll exports names other than codebrix_hb_*: $(($hbOther | Select-Object -First 20) -join ' ')" }
    else { Add-Gate 'ok' "$hbDll exports nothing but codebrix_hb_*" }

    # every C# EntryPoint is exported; none found at all is a failure (the declarations have moved)
    $cs = Join-Path $repoDir 'src\CodeBrix.GraphicsCore.Desktop'
    if (Test-Path -LiteralPath $cs) {
        $files = @(Get-ChildItem -LiteralPath $cs -Recurse -Filter '*.cs' -File | ForEach-Object { $_.FullName })
        $entries = @()
        foreach ($m in @(Select-String -LiteralPath $files -Pattern 'EntryPoint *= *"([A-Za-z0-9_]+)"' -AllMatches -CaseSensitive)) {
            foreach ($mm in $m.Matches) { $entries += $mm.Groups[1].Value }
        }
        $entries = @(Get-SortedUnique $entries)
        Write-LfLines -Path (Join-Path $u 'csharp-entry-points.txt') -Lines $entries
        $csHb = @($entries | Where-Object { $_.StartsWith('codebrix_hb_') })
        $csSk = @($entries | Where-Object { -not $_.StartsWith('codebrix_hb_') })
        $missHb = @(Get-Missing $csHb $hbExports)
        $missSk = @(Get-Missing $csSk $skiaExports)
        if ($csHb.Count -eq 0) { Add-Gate 'FAIL' "no codebrix_hb_* import found in the C# under $cs" }
        elseif ($missHb.Count -gt 0) { Add-Gate 'FAIL' "C# imports $($missHb.Count) codebrix_hb_* functions $hbDll does not export: $(($missHb | Select-Object -First 20) -join ' ')" }
        else { Add-Gate 'ok' "every one of the C#'s $($csHb.Count) codebrix_hb_* imports is exported by $hbDll" }
        $csWg = @($csSk | Where-Object { $_.StartsWith('wgpu') })
        if ($csWg.Count -eq 0 -or $csWg.Count -eq $csSk.Count) { Add-Gate 'FAIL' "$($csSk.Count - $csWg.Count) codebrix_* and $($csWg.Count) wgpu* imports found in the C# under $cs" }
        elseif ($missSk.Count -gt 0) { Add-Gate 'FAIL' "C# imports $($missSk.Count) functions $skiaDll does not export: $(($missSk | Select-Object -First 30) -join ' ')" }
        else { Add-Gate 'ok' "every one of the C#'s $($csSk.Count) codebrix_* + wgpu* imports is exported by $skiaDll" }
    }
    else { Add-Gate 'SKIPPED' "C# import check: $cs not found" }

    # imports: Windows system DLLs only; static C runtime; no DXC
    $allowed = @($pins['WINDOWS_ALLOWED_IMPORTS'] -split '\s+' | Where-Object { $_ -ne '' } | ForEach-Object { $_.ToLowerInvariant() })
    $depsRecord = @{}
    foreach ($p in @($skiaPath, $hbPath)) {
        $name = Split-Path -Leaf $p
        $deps = @(Get-DllDependents $p)
        $depsRecord[$name] = $deps -join ' '
        $crt = @($deps | Where-Object { $_ -match '^(?i)(vcruntime|msvcp|msvcr|ucrtbase|api-ms-win-crt)' })
        $dxc = @($deps | Where-Object { $_ -match '^(?i)(dxcompiler|dxil)' })
        $unexpected = @($deps | Where-Object { ($allowed -notcontains $_.ToLowerInvariant()) -and ($_ -notmatch '^(?i)(api-ms-win-|ext-ms-)') })
        if ($deps.Count -eq 0) { Add-Gate 'FAIL' "$name : no imports parsed from dumpbin /dependents - check the parser" }
        if ($crt.Count -gt 0) { Add-Gate 'FAIL' "$name imports the Visual C++ runtime ($($crt -join ' ')) - the static C runtime (/MT) did not take" }
        if ($dxc.Count -gt 0) { Add-Gate 'FAIL' "$name imports DXC ($($dxc -join ' ')) - only FXC (d3dcompiler_47.dll) may be used" }
        $unexpectedNonCrt = @($unexpected | Where-Object { ($crt -notcontains $_) -and ($dxc -notcontains $_) })
        if ($unexpectedNonCrt.Count -gt 0) { Add-Gate 'FAIL' "$name imports DLLs that are not on windows\pins.txt WINDOWS_ALLOWED_IMPORTS: $($unexpectedNonCrt -join ' ')" }
        if ($deps.Count -gt 0 -and $crt.Count -eq 0 -and $dxc.Count -eq 0 -and $unexpectedNonCrt.Count -eq 0) {
            Add-Gate 'ok' "$name imports Windows system DLLs only (static C runtime, no redistributable): $($deps -join ' ')"
        }
    }
    $builtDxc = @(Get-ChildItem -LiteralPath $build -Recurse -Filter '*.dll' -File -ErrorAction SilentlyContinue | Where-Object { $_.Name -match '^(?i)(dxcompiler|dxil)' })
    if ($builtDxc.Count -gt 0) { Add-Gate 'FAIL' "DXC was built: $(($builtDxc | ForEach-Object { $_.FullName }) -join ' ')" }
    else { Add-Gate 'ok' 'no dxcompiler.dll / dxil.dll was built' }

    # Dawn's CMake configuration: Direct3D 12 only, no DXC, static CRT, SPIR-V reader, no fetching
    $cache = Join-Path $build 'cmake_dawn\CMakeCache.txt'
    $cacheLines = @()
    if (Test-Path -LiteralPath $cache) { $cacheLines = @(Get-Content -LiteralPath $cache) }
    $badCfg = @()
    foreach ($want in @('DAWN_ENABLE_D3D12=ON', 'DAWN_ENABLE_D3D11=OFF', 'DAWN_ENABLE_VULKAN=OFF', 'DAWN_ENABLE_METAL=OFF', 'DAWN_ENABLE_OPENGLES=OFF',
                        'DAWN_ENABLE_DESKTOP_GL=OFF', 'DAWN_USE_BUILT_DXC=OFF', 'DAWN_FETCH_DEPENDENCIES=OFF', 'TINT_BUILD_SPV_READER=ON',
                        'CMAKE_MSVC_RUNTIME_LIBRARY=MultiThreaded')) {
        $k = $want.Substring(0, $want.IndexOf('='))
        $v = $want.Substring($want.IndexOf('=') + 1)
        $pattern = '^' + [regex]::Escape($k) + ':[A-Z]*=' + [regex]::Escape($v) + '$'
        if (-not ($cacheLines | Where-Object { $_ -cmatch $pattern })) { $badCfg += $want }
    }
    if ($badCfg.Count -eq 0) { Add-Gate 'ok' 'Dawn configured Direct3D 12-only, no DXC, static CRT, SPIR-V reader on, no dependency fetching (cmake_dawn\CMakeCache.txt)' }
    else { Add-Gate 'FAIL' "Dawn's CMakeCache.txt ($cache) does not have: $($badCfg -join ' ')" }

    # the native-module headers compile as C11 and C++17; Dawn's generated webgpu.h is the committed one
    $hdr = Join-Path $BuildRoot "hdr-$Rid"
    if (Test-Path -LiteralPath $hdr) { Remove-Item -LiteralPath $hdr -Recurse -Force }
    New-Item -ItemType Directory -Force -Path (Join-Path $hdr 'webgpu'), (Join-Path $hdr 'dawn') | Out-Null
    Copy-Item -LiteralPath (Join-Path $src 'third_party\externals\dawn\include\webgpu\webgpu.h') -Destination (Join-Path $hdr 'webgpu\webgpu.h')
    foreach ($h in @('webgpu.h', 'dawn_version.h')) { Copy-Item -LiteralPath (Join-Path $outDir "include\dawn\$h") -Destination (Join-Path $hdr "dawn\$h") }
    foreach ($h in @('wgpu.h', 'codebrix_wgpu.h', 'codebrix_wgpu_procs.h')) { Copy-Item -LiteralPath (Join-Path $toolsDir "codebrix\webgpu\include\$h") -Destination (Join-Path $hdr $h) }
    Write-LfText -Path (Join-Path $hdr 'check.c') -Text "#include <webgpu/webgpu.h>`n#include `"wgpu.h`"`n#include `"codebrix_wgpu.h`"`n#include `"codebrix_wgpu_procs.h`"`nint codebrix_header_check(void) { return (int)sizeof(WGPUCodebrixProcTable); }`n"
    $clangCl = Join-Path $llvm.Dir 'bin\clang-cl.exe'
    $hc = Invoke-Native $clangCl @('/nologo', '/Zs', '/TC', '/std:c11', "/I$hdr", (Join-Path $hdr 'check.c'))
    $hcCode = $LASTEXITCODE
    $hx = Invoke-Native $clangCl @('/nologo', '/Zs', '/TP', '/std:c++17', "/I$hdr", (Join-Path $hdr 'check.c'))
    if ($hcCode -eq 0 -and $LASTEXITCODE -eq 0) { Add-Gate 'ok' 'native-module headers (webgpu.h, wgpu.h, codebrix_wgpu.h, codebrix_wgpu_procs.h) compile as C11 and C++17 (clang-cl)' }
    else { Add-Gate 'FAIL' "native-module headers do not compile: $((@($hc) + @($hx) | Select-Object -First 6) -join ' ')" }
    foreach ($h in @('webgpu.h', 'dawn_version.h')) {
        $committed = Join-Path $toolsDir "codebrix\webgpu\include-dawn\dawn\$h"
        if (Test-Path -LiteralPath $committed) {
            $a = [System.IO.File]::ReadAllText((Join-Path $outDir "include\dawn\$h")).Replace("`r", '')
            $b = [System.IO.File]::ReadAllText($committed).Replace("`r", '')
            if ($a -ceq $b) { Add-Gate 'ok' "Dawn's generated dawn/$h == the committed codebrix/webgpu/include-dawn/dawn/$h (line endings aside)" }
            else { Add-Gate 'FAIL' "Dawn's generated dawn/$h differs from the committed codebrix/webgpu/include-dawn/dawn/$h (the same Dawn pin must generate the same header on every platform)" }
        }
    }

    # coexistence with SkiaSharp's own natives in one process (..\linux\coexistence-check.c compiled
    # unchanged against compat\dlfcn.h: dlopen = LoadLibraryA, dlsym = GetProcAddress)
    $coexistOutput = @('  not run')
    $nuget = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $env:USERPROFILE '.nuget\packages' }
    if ($env:SKIASHARP_NATIVES) {
        $ss = Join-Path $env:SKIASHARP_NATIVES 'libSkiaSharp.dll'
        $hbs = Join-Path $env:SKIASHARP_NATIVES 'libHarfBuzzSharp.dll'
    }
    else {
        $ss = Join-Path $nuget "skiasharp.nativeassets.win32\$($pins['COEXIST_SKIASHARP_VERSION'])\runtimes\$Rid\native\libSkiaSharp.dll"
        $hbs = Join-Path $nuget "harfbuzzsharp.nativeassets.win32\$($pins['COEXIST_HARFBUZZSHARP_VERSION'])\runtimes\$Rid\native\libHarfBuzzSharp.dll"
    }
    # The program is built for the RID's architecture in every case and kept in unstripped\, so a
    # cross-built win-arm64 can be checked later on an ARM64 machine:
    #     coexistence-check.exe <libSkiaSharp.dll> <libHarfBuzzSharp.dll> <CodeBrixSkia.dll> <codebrix_harfbuzz.dll>
    $exe = Join-Path $u 'coexistence-check.exe'
    $co = Invoke-Native 'cl' @('/nologo', '/O1', '/MT', "/I$(Join-Path $toolsDir 'windows\compat')", (Join-Path $toolsDir 'linux\coexistence-check.c'),
                               "/Fe:$exe", "/Fo:$(Join-Path $u 'coexistence-check.obj')")
    $coBuilt = ($LASTEXITCODE -eq 0)
    Remove-Item -LiteralPath (Join-Path $u 'coexistence-check.obj') -ErrorAction SilentlyContinue
    if (-not $coBuilt) {
        Add-Gate 'FAIL' "coexistence: cl could not build the program: $((@($co) | Select-Object -Last 5) -join ' ')"
    }
    elseif (-not $CanRun) {
        Add-Gate 'SKIPPED' "coexistence: this $env:PROCESSOR_ARCHITECTURE machine cannot execute $machineName code (built here by cross-compiling; unstripped\coexistence-check.exe runs the check on an ARM64 Windows machine)"
    }
    elseif (-not (Test-Path -LiteralPath $ss) -or -not (Test-Path -LiteralPath $hbs)) {
        Add-Gate 'SKIPPED' "coexistence: SkiaSharp.NativeAssets.Win32 $($pins['COEXIST_SKIASHARP_VERSION']) / HarfBuzzSharp.NativeAssets.Win32 $($pins['COEXIST_HARFBUZZSHARP_VERSION']) are not in $nuget (restore them in any scratch project, or set SKIASHARP_NATIVES=<folder with libSkiaSharp.dll + libHarfBuzzSharp.dll>)"
    }
    else {
        # The staged DLLs (the bytes that ship), passed by full path.
        $coexistOutput = @(Invoke-Native $exe @($ss, $hbs, $skiaPath, $hbPath))
        $coexistCode = $LASTEXITCODE
        Add-GateDetail $coexistOutput
        if ($coexistCode -eq 0) { Add-Gate 'ok' "coexistence with SkiaSharp $($pins['COEXIST_SKIASHARP_VERSION']) / HarfBuzzSharp $($pins['COEXIST_HARFBUZZSHARP_VERSION']) natives in one process ($machineName)" }
        else { Add-Gate 'FAIL' "coexistence with SkiaSharp natives (exit $coexistCode)" }
    }
    Write-Host ''
    Write-LfLines -Path (Join-Path $u 'gates.txt') -Lines @($script:GateLines)

    # --- 7. BUILD-INFO.txt ------------------------------------------------------------------------
    $stopwatch.Stop()
    $info = New-Object System.Collections.Generic.List[string]
    $info.Add("CodeBrix.GraphicsCore natives - $Rid - BUILD-INFO")
    $info.Add("built      : $startedAt ($([int]$stopwatch.Elapsed.TotalSeconds)s)")
    $info.Add("by         : graphicscore-native-tools/windows/$ScriptName ($Route)")
    $info.Add("host       : $osCaption $osVersion ($env:PROCESSOR_ARCHITECTURE)")
    $info.Add('network    : not used - every source is in the repository (no fetch step exists in this build)')
    $info.Add('webgpu     : codebrix/webgpu layer compiled in')
    $info.Add('')
    $info.Add('toolchain:')
    $info.Add("  compiler: $compiler (windows/pins.txt WINDOWS_COMPILER)")
    $info.Add("  Visual Studio: $($vs.DisplayName) $($vs.DisplayVersion) [$($vs.Version)]; vcvarsall $VcVarsArch")
    $info.Add("  MSVC toolset $vcToolsVersion ($clVersion)")
    $info.Add("  Windows SDK $sdkVersion")
    $info.Add("  LLVM: $($llvm.Version)")
    $info.Add("  $cmakeVersionLine")
    $info.Add("  ninja $ninjaVersion")
    $info.Add("  gn $($gn.Version) (sha256 of gn.exe: $gnSha)")
    $info.Add("  Python $($python.Version)")
    $info.Add("  $patchVersion (Git for Windows)")
    $info.Add('')
    $info.Add('sources (vendor-pins.txt):')
    foreach ($line in Get-Content -LiteralPath (Join-Path $toolsDir 'vendor-pins.txt')) {
        $t = $line.Trim()
        if ($t -eq '' -or $t.StartsWith('#')) { continue }
        $f = @($t -split '\s+')
        if ($f.Count -ge 3) { $info.Add(('  {0,-48} {1}' -f $f[0], $f[2])) }
    }
    $info.Add('patches (skia, codebrix, dawn):')
    foreach ($n in $patchNames) { $info.Add("  $n") }
    $info.Add('')
    $info.Add('gn args:')
    foreach ($l in $gnArgsLines) { $info.Add("  $l") }
    $info.Add('')
    foreach ($dll in @($skiaDll, $hbDll)) {
        $p = Join-Path $outDir $dll
        $info.Add("${dll}: $((Get-Item -LiteralPath $p).Length) bytes, sha256 $(Get-Sha256 $p)")
        $pdb = Join-Path $u ([System.IO.Path]::ChangeExtension($dll, '.pdb'))
        if (Test-Path -LiteralPath $pdb) { $info.Add("  PDB (unstripped/, never shipped): $((Get-Item -LiteralPath $pdb).Length) bytes, sha256 $(Get-Sha256 $pdb)") }
        $info.Add("  imports: $($depsRecord[$dll])")
    }
    $info.Add("  exports: $skiaDll $($skiaCb.Count) codebrix_* + $($skiaWg.Count) wgpu*; $hbDll $($hbExports.Count) codebrix_hb_*")
    $info.Add('')
    $info.Add('gates:')
    foreach ($l in $script:GateLines) { $info.Add($l) }
    Write-LfLines -Path (Join-Path $outDir 'BUILD-INFO.txt') -Lines @($info)

    Write-Host "  outputs in build-scratch\output\$Rid\ ($([int]$stopwatch.Elapsed.TotalSeconds)s total)"
    if ($script:GateFailed) {
        Write-Host "GATES FAILED - see $(Join-Path $u 'gates.txt')"
        exit 1
    }
    Write-Host 'ALL GATES PASSED (a SKIPPED gate is named above)'
    Write-Host ''
    Write-Host '=============================================================================='
    Write-Host " Outputs are in graphicscore-native-tools\build-scratch\output\$Rid\"
    Write-Host "   $skiaDll, $hbDll   the files the package ships"
    Write-Host '   BUILD-INFO.txt                          toolchain, pins, gn args, sizes, sha256, gates'
    Write-Host '   unstripped\                             PDBs + export lists + gate log; never shipped'
    Write-Host " To put them into the package (with the composed licence files):  .\$ScriptName adopt"
    Write-Host '=============================================================================='
    exit 0
}

# ---------------------------------------------------------------------------------------------
# adopt: copy the last good build of -Rid + the composed licence files + .provenance.txt into
# src\CodeBrix.GraphicsCore.<Package>\runtimes\<rid>\native\.
# ---------------------------------------------------------------------------------------------
function Invoke-GraphicsCoreWindowsAdopt {
    param([Parameter(Mandatory)][string] $Rid, [Parameter(Mandatory)][string] $Package, [Parameter(Mandatory)][string] $ScriptName)
    $toolsDir = Split-Path -Parent $PSScriptRoot
    $repoDir = Split-Path -Parent $toolsDir
    $pins = Read-Pins $toolsDir
    $outDir = Join-Path $toolsDir "build-scratch\output\$Rid"
    $info = Join-Path $outDir 'BUILD-INFO.txt'
    foreach ($f in @($pins['SKIA_DLL_NAME'], $pins['HB_DLL_NAME'], 'BUILD-INFO.txt')) {
        if (-not (Test-Path -LiteralPath (Join-Path $outDir $f))) { throw "No build output in $outDir ($f is missing) - run .\$ScriptName first." }
    }
    if (Select-String -LiteralPath $info -Pattern '[FAIL]' -SimpleMatch -Quiet) { throw "The last $Rid build failed a gate (see $info); not adopting." }
    $project = Join-Path $repoDir "src\CodeBrix.GraphicsCore.$Package"
    if (-not (Test-Path -LiteralPath $project)) { throw "The package project $project is missing." }
    $dest = Join-Path $project "runtimes\$Rid\native"
    New-Item -ItemType Directory -Force -Path $dest | Out-Null
    foreach ($f in @($pins['SKIA_DLL_NAME'], $pins['HB_DLL_NAME'])) { Copy-Item -LiteralPath (Join-Path $outDir $f) -Destination (Join-Path $dest $f) -Force }
    $git = Find-GitForWindows
    $out = Invoke-Native $git.Bash @((ConvertTo-ForwardSlashes (Join-Path $toolsDir 'licenses\compose-licenses.sh')), '--platform', 'windows', (ConvertTo-ForwardSlashes $dest))
    $out | ForEach-Object { Write-Host "  $_" }
    if ($LASTEXITCODE -ne 0) { throw "compose-licenses.sh --platform windows failed (exit $LASTEXITCODE)." }
    $provenance = "PROVENANCE of the native libraries in this folder (written by graphicscore-native-tools/windows/$ScriptName adopt)`n" +
                  "adopted: $((Get-Date).ToUniversalTime().ToString('yyyy-MM-dd HH:mm:ss')) UTC`n`n" +
                  [System.IO.File]::ReadAllText($info)
    Write-LfText -Path (Join-Path $dest '.provenance.txt') -Text $provenance
    Write-Host "Adopted into ${dest}:"
    Get-ChildItem -LiteralPath $dest -Force | ForEach-Object { Write-Host ('  {0,12}  {1}' -f $_.Length, $_.Name) }
    exit 0
}
