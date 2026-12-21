#!/usr/bin/env bash
# ==============================================================================================
# compose-licenses.sh - THE generator of LICENSE-CodeBrixSkia.txt and LICENSE-CodeBrixHarfBuzz.txt
# ==============================================================================================
#
#   ./compose-licenses.sh                write licenses/LICENSE-CodeBrixSkia.txt and
#                                        licenses/LICENSE-CodeBrixHarfBuzz.txt
#   ./compose-licenses.sh <dir>          the same, then copy both files into <dir> (linux/build.sh
#                                        adopt passes the LinuxX64 package's native folder)
#   ./compose-licenses.sh --check        exit 1 unless both files in licenses/ are exactly what the
#                                        inputs compose now
#   ./compose-licenses.sh --platform macos|windows <dir>
#                                        compose the two files for that platform's libraries
#                                        straight into <dir> (macos/build-common.sh and
#                                        windows/build-common.ps1 adopt pass the package's native
#                                        folder); licenses/ is not written. --platform linux is
#                                        the default and the files in licenses/ are Linux's.
#
# Each file ships beside its library and holds the licences of everything in it:
#   PART 1  CodeBrix.GraphicsCore's own licence: ../../LICENSE (Apache-2.0), verbatim - our own
#           code in the library (the WebGPU layer, codebrix/webgpu/) and our patches;
#   PART 2  every third-party component compiled into the library on the platform (components.tsv,
#           in its order; its optional 9th column names the platforms of a row), with origin and
#           commit, each licence text printed verbatim FROM THE VENDORED TREE (skia/...). Identical
#           texts are printed once per file.
# The C++ runtime is named, not reproduced: Linux links the GCC C++ runtime (libstdc++, libgcc)
# statically, covered by the GCC Runtime Library Exception, which places no condition on the
# library; macOS uses the operating system's libc++ (not in the library); Windows links the
# Microsoft C/C++ runtime statically (/MT).
#
# Deterministic: no dates, no paths of this machine; LC_ALL=C. Reads only this repository.
# Modelled on CodeBrix.WebGpu.VR's hmd-native-tools/licenses/compose-license-codebrixhmd.sh.
# ==============================================================================================
set -euo pipefail
trap 'rc=$?; echo "ERROR: compose-licenses.sh failed (exit $rc) at line $LINENO: $BASH_COMMAND" >&2' ERR
export LC_ALL=C

LIC="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
TOOLS_DIR="$(cd "$LIC/.." && pwd)"
REPO_DIR="$(cd "$TOOLS_DIR/.." && pwd)"
SKIA="$TOOLS_DIR/skia"
TSV="$LIC/components.tsv"
OWN_LICENSE="$REPO_DIR/LICENSE"
TAB="$(printf '\t')"
PLATFORM=linux

# sha256 of stdin: sha256sum (Linux, Git for Windows) or shasum (macOS).
sha256_of_stdin() {
    if command -v sha256sum > /dev/null 2>&1; then sha256sum | cut -d' ' -f1; else shasum -a 256 | cut -d' ' -f1; fi
}

# The file names of the two libraries and the C++ runtime paragraph, per platform.
lib_file() {   # $1 skia|harfbuzz
    case "$PLATFORM:$1" in
        linux:skia) echo "libCodeBrixSkia.so" ;;          linux:harfbuzz) echo "libcodebrix_harfbuzz.so" ;;
        macos:skia) echo "libCodeBrixSkia.dylib" ;;       macos:harfbuzz) echo "libcodebrix_harfbuzz.dylib" ;;
        windows:skia) echo "CodeBrixSkia.dll" ;;          windows:harfbuzz) echo "codebrix_harfbuzz.dll" ;;
    esac
}
runtime_paragraph() {
    case "$PLATFORM" in
        linux)
            echo "The library also contains the GCC C++ runtime (libstdc++, libgcc), linked"
            echo "statically; it is licensed under the GPL-3.0 with the GCC Runtime Library"
            echo "Exception, which places no conditions on the library." ;;
        macos)
            echo "The library uses the C++ runtime of macOS (libc++), which is part of the"
            echo "operating system and is not contained in the library." ;;
        windows)
            echo "The library also contains the Microsoft C/C++ runtime (the Universal CRT,"
            echo "vcruntime and the Microsoft C++ Standard Library), linked statically from the"
            echo "Visual Studio Build Tools and the Windows SDK: the C++ Standard Library is"
            echo "licensed under the Apache-2.0 with the LLVM Exception, which places no conditions"
            echo "on compiled code; the C runtime is distributable code under the Visual Studio"
            echo "and Windows SDK licence terms." ;;
    esac
}

die() { echo "ERROR: $*" >&2; exit 1; }
banner() { printf '%s\n' '================================================================================'; }
rule() { printf '%s\n' '--------------------------------------------------------------------------------'; }

[ -f "$OWN_LICENSE" ] || die "missing $OWN_LICENSE"
[ -f "$TSV" ] || die "missing $TSV"

compose() {   # $1 library key (skia|harfbuzz), $2 file name, $3 library file name, $4 one-line what
    local key="$1" name="$2" lib="$3" what="$4" count
    count="$(grep -v '^#' "$TSV" | awk -F"$TAB" -v k="$key" -v p="$PLATFORM" '$1 == k && ($9 == "" || index("," $9 ",", "," p ",") > 0)' | wc -l)"
    count=$((count))
    banner
    echo "$name - the licences of everything in $lib"
    banner
    echo
    echo "$lib is a native library of CodeBrix.GraphicsCore:"
    echo "$what."
    echo "It is built from two kinds of source, whose licences follow:"
    echo
    echo "  PART 1  CodeBrix.GraphicsCore's own code and build changes - Apache-2.0"
    echo "  PART 2  the $count third-party components compiled into the library, each with"
    echo "          the licence text it ships, as vendored in the CodeBrix.GraphicsCore"
    echo "          repository (graphicscore-native-tools/skia/)"
    echo
    runtime_paragraph
    echo
    banner
    echo "PART 1 - CodeBrix.GraphicsCore (Apache-2.0; the repository's LICENSE, verbatim)"
    banner
    echo
    cat "$OWN_LICENSE"
    echo
    banner
    echo "PART 2 - third-party components"
    banner
    local printed="" comp folder origin commit licence files compiled platforms f sum n=0
    while IFS="$TAB" read -r k comp folder origin commit licence files compiled platforms; do
        [ "$k" = "$key" ] || continue
        if [ -n "$platforms" ]; then
            case ",$platforms," in *",$PLATFORM,"*) ;; *) continue ;; esac
        fi
        n=$((n + 1))
        echo
        rule
        echo "$n. $comp"
        rule
        echo "   origin   : $origin"
        echo "   commit   : $commit"
        echo "   licence  : $licence"
        echo "   compiled : $compiled"
        IFS=',' read -r -a flist <<< "$files"
        for f in "${flist[@]}"; do
            [ -f "$SKIA/$f" ] || die "licence file skia/$f of '$comp' is missing from the vendored tree"
            sum="$(sha256_of_stdin < "$SKIA/$f")"
            echo
            if printf '%s\n' "$printed" | grep -q "^$sum "; then
                echo "   [$(basename "$f"): the same text as printed above for $(printf '%s\n' "$printed" | grep "^$sum " | sed -n 1p | cut -d' ' -f2-)]"
                continue
            fi
            printed="$printed
$sum $comp"
            echo "   --- ${f#third_party/externals/} ---"
            echo
            cat "$SKIA/$f"
        done
    done < <(grep -v '^#' "$TSV" | grep .)
    echo
    banner
    echo "END OF $name"
    banner
}

compose_all() {   # $1 output folder
    compose skia "LICENSE-CodeBrixSkia.txt" "$(lib_file skia)" \
        "Skia with the Graphite GPU backend on Dawn, Skia's C API, and WebGPU on Dawn" > "$1/LICENSE-CodeBrixSkia.txt"
    compose harfbuzz "LICENSE-CodeBrixHarfBuzz.txt" "$(lib_file harfbuzz)" \
        "the HarfBuzz text shaping engine" > "$1/LICENSE-CodeBrixHarfBuzz.txt"
}

if [ "${1:-}" = "--platform" ]; then
    case "${2:-}" in
        linux) shift 2 ;;
        macos|windows)
            PLATFORM="$2"
            [ -n "${3:-}" ] || die "--platform $2 needs the output folder: compose-licenses.sh --platform $2 <dir>"
            mkdir -p "$3"
            compose_all "$3"
            for f in LICENSE-CodeBrixSkia.txt LICENSE-CodeBrixHarfBuzz.txt; do
                echo "  $3/$f ($PLATFORM): $(( $(wc -l < "$3/$f") )) lines, sha256 $(sha256_of_stdin < "$3/$f")"
            done
            exit 0 ;;
        *) die "--platform takes linux, macos or windows" ;;
    esac
fi

case "${1:-}" in
    --check)
        tmp="$(mktemp -d)"
        compose_all "$tmp"
        rc=0
        for f in LICENSE-CodeBrixSkia.txt LICENSE-CodeBrixHarfBuzz.txt; do
            if cmp -s "$tmp/$f" "$LIC/$f"; then echo "[ok] licenses/$f is up to date"; else echo "[FAIL] licenses/$f differs from what the inputs compose (run ./compose-licenses.sh)"; rc=1; fi
        done
        rm -rf "$tmp"
        exit "$rc"
        ;;
    "")
        compose_all "$LIC"
        ;;
    *)
        compose_all "$LIC"
        mkdir -p "$1"
        cp "$LIC/LICENSE-CodeBrixSkia.txt" "$LIC/LICENSE-CodeBrixHarfBuzz.txt" "$1/"
        ;;
esac
for f in LICENSE-CodeBrixSkia.txt LICENSE-CodeBrixHarfBuzz.txt; do
    echo "  licenses/$f: $(( $(wc -l < "$LIC/$f") )) lines, sha256 $(sha256_of_stdin < "$LIC/$f")"
done
