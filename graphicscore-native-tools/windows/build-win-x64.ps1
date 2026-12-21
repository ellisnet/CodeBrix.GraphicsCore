# =============================================================================================
# build-win-x64.ps1 - build CodeBrixSkia.dll + codebrix_harfbuzz.dll for win-x64
# =============================================================================================
#
# USAGE (from any PowerShell prompt - the script imports the Visual Studio developer environment
# itself):
#
#     cd graphicscore-native-tools\windows
#     .\build-win-x64.ps1                 # build into ..\build-scratch\output\win-x64\ + every gate
#     .\build-win-x64.ps1 adopt           # copy the last good build + the composed licence files +
#                                         # .provenance.txt into
#                                         # src\CodeBrix.GraphicsCore.WindowsX64\runtimes\win-x64\native\
#     .\build-win-x64.ps1 -BuildRoot D:\cbgc -Jobs 16 -NinjaFlags "-k 0"
#
# (If script execution is blocked: pwsh -NoProfile -ExecutionPolicy Bypass -File .\build-win-x64.ps1)
#
# Routes, chosen from the host: an x64 Windows machine builds natively (vcvarsall x64); an ARM64
# Windows machine cross-compiles (vcvarsall arm64_amd64) and runs the coexistence gate under x64
# emulation. Prerequisites and details: README.txt and build-common.ps1. It installs nothing.
# Options (environment): GN=<gn.exe>, LLVM_DIR=<LLVM folder>, CODEBRIX_PYTHON=<python.exe>,
#   SKIASHARP_NATIVES=<folder with libSkiaSharp.dll + libHarfBuzzSharp.dll> (coexistence gate;
#   default: the NuGet cache, versions from ..\linux\pins.env).
# =============================================================================================

[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [ValidateSet('build', 'adopt')]
    [string] $Action = 'build',
    [string] $BuildRoot = '',
    [int]    $Jobs = 0,
    [string] $NinjaFlags = ''
)

Set-StrictMode -Version 1.0
$ErrorActionPreference = 'Stop'

. "$PSScriptRoot\build-common.ps1"

if ($Action -eq 'adopt') { Invoke-GraphicsCoreWindowsAdopt -Rid 'win-x64' -Package 'WindowsX64' -ScriptName 'build-win-x64.ps1' }

$hostArch = $env:PROCESSOR_ARCHITECTURE
if ($hostArch -eq 'AMD64') { $vcvarsArch = 'x64'; $route = 'native (x64 host)' }
elseif ($hostArch -eq 'ARM64') { $vcvarsArch = 'arm64_amd64'; $route = 'cross-compiled on an ARM64 host; coexistence gate under x64 emulation' }
else { throw "win-x64 is built on an x64 (or ARM64) Windows machine; this host is $hostArch." }

Invoke-GraphicsCoreWindowsBuild -Rid 'win-x64' -GnCpu 'x64' -VcVarsArch $vcvarsArch -ExpectedMachine 0x8664 -CanRun $true `
                                -Route $route -ScriptName 'build-win-x64.ps1' -BuildRoot $BuildRoot -Jobs $Jobs -NinjaFlags $NinjaFlags
