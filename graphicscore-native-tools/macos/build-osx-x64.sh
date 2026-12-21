#!/usr/bin/env bash
# ==============================================================================================
# build-osx-x64.sh - build libCodeBrixSkia.dylib + libcodebrix_harfbuzz.dylib for osx-x64
# ==============================================================================================
#
#   ./build-osx-x64.sh            build into ../build-scratch/output/osx-x64/ and run every gate
#   ./build-osx-x64.sh adopt      copy the last good build + the composed licence files +
#                                 .provenance.txt into
#                                 src/CodeBrix.GraphicsCore.MacOSX64/runtimes/osx-x64/native/
#
# Options (environment variables): as build-osx-arm64.sh.
#
# Routes, chosen from the host:
#   * Apple Silicon Mac: cross-compiled (-target x86_64-apple-macos11.0; Dawn's CMake with
#     CMAKE_OSX_ARCHITECTURES=x86_64); the coexistence gate runs under Rosetta 2 when it is
#     installed (softwareupdate --install-rosetta), and is SKIPPED otherwise. THE ROUTE.
#   * Intel Mac: native; every gate runs.
# Prerequisites and details: README.txt and build-common.sh. It installs nothing.
# ==============================================================================================

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=build-common.sh
. "$SCRIPT_DIR/build-common.sh"

[ "$(uname -s)" = "Darwin" ] || { echo "ERROR: run this on macOS (the Linux build is ../linux/build.sh)." >&2; exit 1; }

case "${1:-build}" in
    build) ;;
    adopt) adopt_macos_build osx-x64 MacOSX64 build-osx-x64.sh; exit 0 ;;
    *) echo "usage: $0 [adopt]" >&2; exit 2 ;;
esac

if [ "$(uname -m)" = "x86_64" ]; then
    CAN_RUN=yes; ROUTE="native (Intel Mac)"
else
    ROUTE="cross-compiled on $(uname -m)"
    # Rosetta 2 present? (the test CodeBrix.WebGpu / CodeBrix.Sdl3 use)
    if /usr/bin/pgrep -q oahd 2>/dev/null || [ -f /Library/Apple/usr/libexec/oah/libRosettaRuntime ]; then
        CAN_RUN=yes; ROUTE="$ROUTE, coexistence gate under Rosetta 2"
    else
        CAN_RUN=no; ROUTE="$ROUTE - Rosetta 2 is not installed, the coexistence gate cannot run"
    fi
fi

run_macos_build osx-x64 x86_64 x64 "$CAN_RUN" "$ROUTE" build-osx-x64.sh
