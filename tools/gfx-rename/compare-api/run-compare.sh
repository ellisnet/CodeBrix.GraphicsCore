#!/bin/bash
# Compares the public API of a built CodeBrix.GraphicsCore tree with the published 1.0.361.30, after the rename.
# Usage: run-compare.sh <root of the built tree> [Release|Debug] [folder for the dump and the report]
# The ten assemblies of the published packages are compared. CodeBrix.GraphicsCore.Desktop.dll has no public API of its
# own; it is dumped apart, and must be empty.
set -euo pipefail
here="$(cd "$(dirname "$0")" && pwd)"
root="$(cd "$1" && pwd)"
configuration="${2:-Release}"
out="${3:-$PWD}"
mkdir -p "$out"

dotnet build "$here/ApiDump/ApiDump.csproj" -c Release --nologo -v quiet
dump=(dotnet "$here/ApiDump/bin/Release/net10.0/ApiDump.dll")

assemblies=()
for name in CodeBrix.GraphicsCore CodeBrix.GraphicsCore.{Graphics3D,Svg,LinuxX64,LinuxArm64,LinuxRiscv64,WindowsX64,WindowsArm64,MacOSX64,MacOSArm64}; do
    assemblies+=("$root/src/$name/bin/$configuration/net10.0/$name.dll")
done
"${dump[@]}" -o "$out/api-new.txt" "${assemblies[@]}"

desktop="$root/src/CodeBrix.GraphicsCore.Desktop/bin/$configuration/net10.0/CodeBrix.GraphicsCore.Desktop.dll"
if [ -f "$desktop" ]; then
    "${dump[@]}" -o "$out/api-desktop.txt" "$desktop"
    if [ "$(tr -d '\n' < "$out/api-desktop.txt" | wc -c)" -ne 0 ]; then
        echo "WARNING: CodeBrix.GraphicsCore.Desktop has public types: $out/api-desktop.txt"
    fi
fi

python3 "$here/compare_api.py" "$here/api-1.0.361.30.txt" "$out/api-new.txt" --report "$out/api-compare.txt"
