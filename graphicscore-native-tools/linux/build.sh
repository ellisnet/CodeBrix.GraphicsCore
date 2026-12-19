#!/usr/bin/env bash
# ==============================================================================================
# build.sh - build libCodeBrixSkia.so + libcodebrix_harfbuzz.so for linux-x64, from this
#            repository only
# ==============================================================================================
#
#   ./build.sh                build linux-x64 (the only Linux RID for now)
#   ./build.sh x64            the same
#   ./build.sh adopt          copy the last build's outputs into the LinuxX64 package
#                             (src/CodeBrix.GraphicsCore.LinuxX64/runtimes/linux-x64/native/) and
#                             compose the licence files beside them
#
# Options (environment variables):
#   CONTAINER_ENGINE=podman|docker   force an engine (default: podman, then docker)
#   FORCE_IMAGE_REBUILD=1            rebuild the derived build image even if it exists
#   JOBS=<n>                         parallel compile jobs (default: all cores)
#   NINJA_FLAGS=...                  extra ninja flags (e.g. "-k 0" to see every compile error)
#   SKIASHARP_NATIVES=<dir>          folder holding SkiaSharp's libSkiaSharp.so and
#                                    libHarfBuzzSharp.so for the coexistence gate (default: the
#                                    SkiaSharp.NativeAssets.Linux / HarfBuzzSharp.NativeAssets.Linux
#                                    versions named in pins.env, from ~/.nuget/packages)
#   CODEBRIX_WITHOUT_WEBGPU_LAYER=1  build without codebrix/webgpu/ even if it exists (interim)
#
# WHAT THIS DOES, IN ONE PARAGRAPH
#   It makes sure the derived build image exists (base manylinux_2_28 image + clang/lld/llvm +
#   cmake + ninja + gn + the -devel headers Skia and Dawn need - see Containerfile.x86_64;
#   building it is the one step that uses the network), then runs container-build.sh inside it
#   WITH THE NETWORK DISABLED, mounting graphicscore-native-tools/ as /work. Everything compiled
#   comes from this repository: the vendored Skia tree in skia/ (with Dawn and every dependency
#   under skia/third_party/externals/), our own GN root, C++ and tools in codebrix/, our patches
#   in patches/codebrix/. The build works in build-scratch/ (git-ignored; kept between runs so
#   a rebuild is incremental) and leaves the results in build-scratch/output/linux-x64/.
#
# WHY A CONTAINER: glibc symbol versioning is forward-only; the manylinux_2_28 image fixes the
# floor at glibc 2.28 so the libraries load on every current Linux distribution.
#
# THIS SCRIPT NEVER INSTALLS ANYTHING ON YOUR MACHINE. Shape copied from CodeBrix.Sdl3's
# sdl3-native-tools/linux/build.sh.
# ==============================================================================================

set -euo pipefail

trap 'rc=$?; echo "ERROR: build.sh failed (exit $rc) at line $LINENO: $BASH_COMMAND" >&2' ERR

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
TOOLS_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"            # graphicscore-native-tools/
REPO_DIR="$(cd "$TOOLS_DIR/.." && pwd)"
OUTPUT_DIR="$TOOLS_DIR/build-scratch/output/linux-x64"
PACKAGE_NATIVE_DIR="$REPO_DIR/src/CodeBrix.GraphicsCore.LinuxX64/runtimes/linux-x64/native"

# shellcheck source=pins.env
. "$SCRIPT_DIR/pins.env"

pick_engine() {
    if [ -n "${CONTAINER_ENGINE:-}" ]; then
        command -v "$CONTAINER_ENGINE" > /dev/null 2>&1 || {
            echo "ERROR: CONTAINER_ENGINE=$CONTAINER_ENGINE is not on PATH." >&2; exit 1; }
        echo "$CONTAINER_ENGINE"; return
    fi
    if command -v podman > /dev/null 2>&1; then echo podman; return; fi
    if command -v docker > /dev/null 2>&1; then echo docker; return; fi
    cat >&2 <<'EOF'
ERROR: neither podman nor docker is installed.

  This script does not install anything. Install a container engine yourself:

    Debian-based Linux:  sudo apt install podman

  Then re-run. See README.txt (PREREQUISITES).
EOF
    exit 1
}

adopt() {
    [ -f "$OUTPUT_DIR/$SKIA_LIB_NAME" ] && [ -f "$OUTPUT_DIR/$HB_LIB_NAME" ] || {
        echo "ERROR: no build output in $OUTPUT_DIR - run ./build.sh first." >&2; exit 1; }
    if grep -q '\[FAIL\]' "$OUTPUT_DIR/BUILD-INFO.txt"; then
        echo "ERROR: the last build failed a gate (see $OUTPUT_DIR/BUILD-INFO.txt); not adopting." >&2; exit 1
    fi
    mkdir -p "$PACKAGE_NATIVE_DIR"
    cp "$OUTPUT_DIR/$SKIA_LIB_NAME" "$OUTPUT_DIR/$HB_LIB_NAME" "$PACKAGE_NATIVE_DIR/"
    bash "$TOOLS_DIR/licenses/compose-licenses.sh" "$PACKAGE_NATIVE_DIR"
    # Dawn's generated public headers for the native-module headers the main package ships (include/).
    mkdir -p "$TOOLS_DIR/codebrix/webgpu/include-dawn/dawn"
    cp "$OUTPUT_DIR/include/dawn/webgpu.h" "$OUTPUT_DIR/include/dawn/dawn_version.h" "$TOOLS_DIR/codebrix/webgpu/include-dawn/dawn/"
    bash "$TOOLS_DIR/licenses/compose-headers-license.sh"
    {
        echo "PROVENANCE of the native libraries in this folder (written by graphicscore-native-tools/linux/build.sh adopt)"
        echo "adopted: $(date -u '+%Y-%m-%d %H:%M:%S UTC')"
        echo
        cat "$OUTPUT_DIR/BUILD-INFO.txt"
    } > "$PACKAGE_NATIVE_DIR/.provenance.txt"
    echo "Adopted into $PACKAGE_NATIVE_DIR:"
    ls -la "$PACKAGE_NATIVE_DIR"
}

TARGET="${1:-x64}"
case "$TARGET" in
    x64) ;;
    adopt) adopt; exit 0 ;;
    *) echo "usage: $0 [x64|adopt]" >&2; exit 2 ;;
esac

ENGINE="$(pick_engine)"
[ "$(uname -m)" = x86_64 ] || { echo "ERROR: linux-x64 is built on an x86_64 host." >&2; exit 1; }
[ -f "$TOOLS_DIR/skia/BUILD.gn" ] || { echo "ERROR: the vendored tree $TOOLS_DIR/skia is missing; it is part of the repository." >&2; exit 1; }

DERIVED="$DERIVED_IMAGE_PREFIX-x86_64"
BASE="${IMAGE_X64%%:*}@$IMAGE_X64_DIGEST"

echo "container engine : $ENGINE"
echo "tools folder     : $TOOLS_DIR"
echo "base pin         : $BASE"

if [ "${FORCE_IMAGE_REBUILD:-0}" != "1" ] && "$ENGINE" image exists "$DERIVED" 2>/dev/null; then
    echo "image            : $DERIVED (already built - reusing)"
else
    echo "image            : $DERIVED - building it now."
    echo "                   THIS IS THE ONE STEP THAT USES THE NETWORK: dnf (clang/lld/llvm + headers),"
    echo "                   pip (cmake $CMAKE_VERSION, ninja $NINJA_VERSION), CIPD (gn $GN_GIT_REVISION, sha256-checked)."
    "$ENGINE" build \
        --platform linux/amd64 \
        -f "$SCRIPT_DIR/Containerfile.x86_64" \
        -t "$DERIVED" \
        --build-arg BASE_IMAGE="$BASE" \
        --build-arg CMAKE_VERSION="$CMAKE_VERSION" \
        --build-arg NINJA_VERSION="$NINJA_VERSION" \
        --build-arg PYTHON_IN_IMAGE="$PYTHON_IN_IMAGE" \
        --build-arg CLANG_MAJOR_MIN="$CLANG_MAJOR_MIN" \
        --build-arg BUILD_PACKAGES="$BUILD_PACKAGES" \
        --build-arg GN_GIT_REVISION="$GN_GIT_REVISION" \
        --build-arg GN_CIPD_URL="$GN_CIPD_URL" \
        --build-arg GN_ZIP_SHA256="$GN_ZIP_SHA256" \
        --build-arg GN_BIN_SHA256="$GN_BIN_SHA256" \
        "$SCRIPT_DIR"
fi

# The coexistence gate's SkiaSharp natives (read-only mount; never copied into the repository).
SKIASHARP_MOUNT=()
SS_DIR="${SKIASHARP_NATIVES:-}"
if [ -z "$SS_DIR" ]; then
    ss="$HOME/.nuget/packages/skiasharp.nativeassets.linux/$COEXIST_SKIASHARP_VERSION/runtimes/linux-x64/native/libSkiaSharp.so"
    hb="$HOME/.nuget/packages/harfbuzzsharp.nativeassets.linux/$COEXIST_HARFBUZZSHARP_VERSION/runtimes/linux-x64/native/libHarfBuzzSharp.so"
    if [ -f "$ss" ] && [ -f "$hb" ]; then
        SKIASHARP_MOUNT=(-v "$ss":/skiasharp/libSkiaSharp.so:ro -v "$hb":/skiasharp/libHarfBuzzSharp.so:ro)
    else
        echo "note             : SkiaSharp.NativeAssets.Linux $COEXIST_SKIASHARP_VERSION / HarfBuzzSharp.NativeAssets.Linux"
        echo "                   $COEXIST_HARFBUZZSHARP_VERSION are not in ~/.nuget/packages - the coexistence gate will be SKIPPED."
        echo "                   Restore them in any scratch project (or set SKIASHARP_NATIVES) to run it."
    fi
else
    SKIASHARP_MOUNT=(-v "$SS_DIR":/skiasharp:ro)
fi

mkdir -p "$TOOLS_DIR/build-scratch"
echo "network          : DISABLED for the build itself (--network none)"
echo
started="$SECONDS"
"$ENGINE" run --rm \
    --network none \
    --platform linux/amd64 \
    -v "$TOOLS_DIR":/work:Z \
    "${SKIASHARP_MOUNT[@]}" \
    -v "$REPO_DIR/src/CodeBrix.GraphicsCore":/csharp:ro \
    -e DERIVED_IMAGE="$DERIVED" \
    -e BASE_IMAGE_REF="$BASE" \
    -e JOBS="${JOBS:-$(nproc)}" \
    -e NINJA_FLAGS="${NINJA_FLAGS:-}" \
    -e CODEBRIX_WITHOUT_WEBGPU_LAYER="${CODEBRIX_WITHOUT_WEBGPU_LAYER:-0}" \
    -e SKIA_LIB_NAME="$SKIA_LIB_NAME" \
    -e HB_LIB_NAME="$HB_LIB_NAME" \
    -e GLIBC_MAX_X64="$GLIBC_MAX_X64" \
    -e SKIA_ALLOWED_DEPS="$SKIA_ALLOWED_DEPS" \
    -e HB_ALLOWED_DEPS="$HB_ALLOWED_DEPS" \
    -e SKIASHARP_VERSION="$COEXIST_SKIASHARP_VERSION" \
    -e HARFBUZZSHARP_VERSION="$COEXIST_HARFBUZZSHARP_VERSION" \
    "$DERIVED" \
    bash /work/linux/container-build.sh

echo
echo "  linux-x64 finished in $(( SECONDS - started ))s"
echo "=============================================================================="
echo " Outputs are in graphicscore-native-tools/build-scratch/output/linux-x64/"
echo "   $SKIA_LIB_NAME, $HB_LIB_NAME   stripped, the files the package ships"
echo "   BUILD-INFO.txt                 toolchain, pins, gn args, sizes, sha256, gates"
echo "   unstripped/                    pre-strip twins + export lists + gate log; never shipped"
echo " To put them into the LinuxX64 package (with the composed licence files):  ./build.sh adopt"
echo "=============================================================================="
