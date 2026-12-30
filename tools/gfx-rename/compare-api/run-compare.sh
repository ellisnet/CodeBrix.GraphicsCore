#!/bin/bash
# Compares the public API of a built CodeBrix.GraphicsCore tree with that of the last release with the old names (the
# listing beside this script), after the rename.
# Usage: run-compare.sh <root of the built tree> [Release|Debug] [folder for the dump and the report]
# The assemblies with a public API are compared. The platform libraries have none; they are dumped apart below.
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

# The platform libraries behind the packages have no public type of their own. The Android one is checked when it was built.
for library in "Desktop/bin/$configuration/net10.0" "Android/bin/$configuration/$(sed -n 's/.*<TargetFramework>\(.*\)<.*/\1/p' "$root/src/CodeBrix.GraphicsCore.Android/CodeBrix.GraphicsCore.Android.csproj")"; do
    name="${library%%/*}"
    assembly="$root/src/CodeBrix.GraphicsCore.$library/CodeBrix.GraphicsCore.$name.dll"
    dumped="$out/api-${name,,}.txt"
    if [ -f "$assembly" ]; then
        "${dump[@]}" -o "$dumped" "$assembly"
        if grep -q . "$dumped"; then
            echo "FAILED: CodeBrix.GraphicsCore.$name has public types: $dumped" >&2
            exit 1
        fi
    else
        echo "not checked, because it was not built: $assembly"
    fi
done

python3 "$here/compare_api.py" "$here/api-1.0.361.30.txt" "$out/api-new.txt" --report "$out/api-compare.txt"
