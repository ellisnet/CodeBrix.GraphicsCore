# =============================================================================================
# build-win-arm64.ps1 - build CodeBrixSkia.dll + codebrix_harfbuzz.dll for win-arm64
# =============================================================================================
#
# USAGE (from any PowerShell prompt - the script imports the Visual Studio developer environment
# itself):
#
#     cd graphicscore-native-tools\windows
#     .\build-win-arm64.ps1               # build into ..\build-scratch\output\win-arm64\ + every gate
#     .\build-win-arm64.ps1 adopt         # copy the last good build + the composed licence files +
#                                         # .provenance.txt into
#                                         # src\CodeBrix.GraphicsCore.WindowsArm64\runtimes\win-arm64\native\
#     .\build-win-arm64.ps1 -BuildRoot D:\cbgc -Jobs 16 -NinjaFlags "-k 0"
#
# (If script execution is blocked: pwsh -NoProfile -ExecutionPolicy Bypass -File .\build-win-arm64.ps1)
#
# Routes, chosen from the host:
#   * x64 Windows machine (THE ROUTE): cross-compiled - vcvarsall x64_arm64, clang-cl
#     --target=arm64-windows (Skia's GN) / --target=arm64-pc-windows-msvc (Dawn's CMake,
#     patches/codebrix/0010). Every gate runs except coexistence, which is SKIPPED: an x64 machine
#     cannot execute ARM64 code. BUILD-INFO.txt says so.
#   * ARM64 Windows machine: native (vcvarsall arm64); every gate runs.
# Prerequisites: as build-win-x64.ps1, plus the Visual Studio component "MSVC Build Tools for
# ARM64/ARM64EC". Details: README.txt and build-common.ps1. It installs nothing.
# Options (environment): as build-win-x64.ps1.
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

if ($Action -eq 'adopt') { Invoke-GraphicsCoreWindowsAdopt -Rid 'win-arm64' -Package 'WindowsArm64' -ScriptName 'build-win-arm64.ps1' }

$hostArch = $env:PROCESSOR_ARCHITECTURE
if ($hostArch -eq 'AMD64') { $vcvarsArch = 'x64_arm64'; $canRun = $false; $route = 'cross-compiled on an x64 host (the coexistence gate cannot run here)' }
elseif ($hostArch -eq 'ARM64') { $vcvarsArch = 'arm64'; $canRun = $true; $route = 'native (ARM64 host)' }
else { throw "win-arm64 is built on an x64 or ARM64 Windows machine; this host is $hostArch." }

Invoke-GraphicsCoreWindowsBuild -Rid 'win-arm64' -GnCpu 'arm64' -VcVarsArch $vcvarsArch -ExpectedMachine 0xAA64 -CanRun $canRun `
                                -Route $route -ScriptName 'build-win-arm64.ps1' -BuildRoot $BuildRoot -Jobs $Jobs -NinjaFlags $NinjaFlags
