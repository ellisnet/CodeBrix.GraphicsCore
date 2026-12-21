#!/usr/bin/env bash
# ==============================================================================================
# build-osx-arm64.sh - build libCodeBrixSkia.dylib + libcodebrix_harfbuzz.dylib for osx-arm64
# ==============================================================================================
#
#   ./build-osx-arm64.sh          build into ../build-scratch/output/osx-arm64/ and run every gate
#   ./build-osx-arm64.sh adopt    copy the last good build + the composed licence files +
#                                 .provenance.txt into
#                                 src/CodeBrix.GraphicsCore.MacOSArm64/runtimes/osx-arm64/native/
#
# Options (environment variables): JOBS=<n>, NINJA_FLAGS="-k 0", GN=<path to gn>,
#   SKIASHARP_NATIVES=<folder with libSkiaSharp.dylib + libHarfBuzzSharp.dylib> (coexistence gate;
#   default: the NuGet cache, versions from ../linux/pins.env).
#
# Routes, chosen from the host:
#   * Apple Silicon Mac (uname -m = arm64): native; every gate runs. THE ROUTE.
#   * Intel Mac: cross-compiled (-target arm64-apple-macos11.0); everything but the coexistence
#     gate runs - that one is SKIPPED (an Intel Mac cannot execute arm64 code).
# Prerequisites and details: README.txt and build-common.sh. It installs nothing.
# ==============================================================================================

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=build-common.sh
. "$SCRIPT_DIR/build-common.sh"

[ "$(uname -s)" = "Darwin" ] || { echo "ERROR: run this on macOS (the Linux build is ../linux/build.sh)." >&2; exit 1; }

case "${1:-build}" in
    build) ;;
    adopt) adopt_macos_build osx-arm64 MacOSArm64 build-osx-arm64.sh; exit 0 ;;
    *) echo "usage: $0 [adopt]" >&2; exit 2 ;;
esac

if [ "$(uname -m)" = "arm64" ]; then
    CAN_RUN=yes; ROUTE="native (Apple Silicon)"
else
    CAN_RUN=no; ROUTE="cross-compiled on $(uname -m) - the coexistence gate cannot run here"
fi

run_macos_build osx-arm64 arm64 arm64 "$CAN_RUN" "$ROUTE" build-osx-arm64.sh
