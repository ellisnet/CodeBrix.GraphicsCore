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
#
# Each file ships beside its library and holds the licences of everything in it:
#   PART 1  CodeBrix.GraphicsCore's own licence: ../../LICENSE (Apache-2.0), verbatim - our own
#           code in the library (the WebGPU layer, codebrix/webgpu/) and our patches;
#   PART 2  every third-party component compiled into the library (components.tsv, in its
#           order), with origin and commit, each licence text printed verbatim FROM THE VENDORED
#           TREE (skia/...). Identical texts are printed once per file.
# The statically linked GCC C++ runtime (libstdc++, libgcc) is covered by the GCC Runtime Library
# Exception, which places no condition on the library; it is named, not reproduced.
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

die() { echo "ERROR: $*" >&2; exit 1; }
banner() { printf '%s\n' '================================================================================'; }
rule() { printf '%s\n' '--------------------------------------------------------------------------------'; }

[ -f "$OWN_LICENSE" ] || die "missing $OWN_LICENSE"
[ -f "$TSV" ] || die "missing $TSV"

compose() {   # $1 library key (skia|harfbuzz), $2 file name, $3 library file name, $4 one-line what
    local key="$1" name="$2" lib="$3" what="$4" count
    count="$(grep -v '^#' "$TSV" | awk -F"$TAB" -v k="$key" '$1 == k' | wc -l)"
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
    echo "The library also contains the GCC C++ runtime (libstdc++, libgcc), linked"
    echo "statically; it is licensed under the GPL-3.0 with the GCC Runtime Library"
    echo "Exception, which places no conditions on the library."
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
    local printed="" comp folder origin commit licence files compiled f sum n=0
    while IFS="$TAB" read -r k comp folder origin commit licence files compiled; do
        [ "$k" = "$key" ] || continue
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
            sum="$(sha256sum < "$SKIA/$f" | cut -d' ' -f1)"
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
    compose skia "LICENSE-CodeBrixSkia.txt" "libCodeBrixSkia.so" \
        "Skia with the Graphite GPU backend on Dawn, Skia's C API, and WebGPU on Dawn" > "$1/LICENSE-CodeBrixSkia.txt"
    compose harfbuzz "LICENSE-CodeBrixHarfBuzz.txt" "libcodebrix_harfbuzz.so" \
        "the HarfBuzz text shaping engine" > "$1/LICENSE-CodeBrixHarfBuzz.txt"
}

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
    echo "  licenses/$f: $(wc -l < "$LIC/$f") lines, sha256 $(sha256sum < "$LIC/$f" | cut -d' ' -f1)"
done
