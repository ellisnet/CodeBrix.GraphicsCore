#!/usr/bin/env bash
# ==============================================================================================
# build.sh - build libCodeBrixSkia.so + libcodebrix_harfbuzz.so for linux-x64, linux-arm64 and
#            linux-riscv64, from this repository only
# ==============================================================================================
#
#   ./build.sh                build linux-x64
#   ./build.sh x64            the same
#   ./build.sh arm64          build linux-arm64   (manylinux_2_28_aarch64; qemu-user on an x86_64 host)
#   ./build.sh riscv64        build linux-riscv64 (manylinux_2_39_riscv64; qemu-user on an x86_64 host)
#   ./build.sh all            x64, then arm64, then riscv64
#   ./build.sh adopt <arch>   copy the last <arch> build's outputs into its platform package
#                             (src/CodeBrix.GraphicsCore.Linux<Arch>/runtimes/linux-<arch>/native/)
#                             and compose the licence files beside them; <arch> is x64, arm64 or
#                             riscv64 (adopt all = all three)
#
# Options (environment variables):
#   CONTAINER_ENGINE=podman|docker   force an engine (default: podman, then docker)
#   FORCE_IMAGE_REBUILD=1            rebuild the derived build image even if it exists
#   JOBS=<n>                         parallel compile jobs (default: all cores)
#   NINJA_FLAGS=...                  extra ninja flags (e.g. "-k 0" to see every compile error)
#   SKIASHARP_NATIVES=<dir>          folder holding SkiaSharp's libSkiaSharp.so and
#                                    libHarfBuzzSharp.so for the coexistence gate, for the ONE
#                                    architecture being built (default: the linux-<arch> natives of
#                                    the SkiaSharp.NativeAssets.Linux / HarfBuzzSharp.NativeAssets.Linux
#                                    versions named in pins.env, from ~/.nuget/packages)
#   CODEBRIX_WITHOUT_WEBGPU_LAYER=1  build without codebrix/webgpu/ even if it exists (interim)
#
# WHAT THIS DOES, IN ONE PARAGRAPH
#   It makes sure the derived build image exists (base manylinux image + clang/lld/llvm +
#   cmake + ninja + gn + the -devel headers Skia and Dawn need - see Containerfile.<arch>;
#   building it is the one step that uses the network), then runs container-build.sh inside it
#   WITH THE NETWORK DISABLED, mounting graphicscore-native-tools/ as /work. Everything compiled
#   comes from this repository: the vendored Skia tree in skia/ (with Dawn and every dependency
#   under skia/third_party/externals/), our own GN root, C++ and tools in codebrix/, our patches
#   in patches/codebrix/. The build works in build-scratch/ (git-ignored; kept between runs so
#   a rebuild is incremental) and leaves the results in build-scratch/output/linux-<arch>/.
#
# WHY A CONTAINER: glibc symbol versioning is forward-only; the manylinux images fix the floor
# (glibc 2.28 for x64 and arm64, 2.39 for riscv64) so the libraries load on every current Linux
# distribution. arm64 and riscv64 images run under qemu-user emulation on an x86_64 host
# (binfmt_misc - registered on Debian by the qemu-user-binfmt package), natively on their own
# hardware.
#
# THIS SCRIPT NEVER INSTALLS ANYTHING ON YOUR MACHINE. Shape copied from CodeBrix.Sdl3's
# sdl3-native-tools/linux/build.sh.
# ==============================================================================================

set -euo pipefail

trap 'rc=$?; echo "ERROR: build.sh failed (exit $rc) at line $LINENO: $BASH_COMMAND" >&2' ERR

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
TOOLS_DIR="$(cd "$SCRIPT_DIR/.." && pwd)"            # graphicscore-native-tools/
REPO_DIR="$(cd "$TOOLS_DIR/.." && pwd)"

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

# Everything that differs per architecture, from one short name (x64 | arm64 | riscv64).
set_arch() {
    ARCH="$1"
    case "$ARCH" in
        x64)     IMAGE_ARCH=x86_64;  PLATFORM=linux/amd64;   PACKAGE=LinuxX64
                 IMAGE="$IMAGE_X64";     IMAGE_DIGEST="$IMAGE_X64_DIGEST";     GLIBC_MAX="$GLIBC_MAX_X64"
                 GN_CIPD_URL="$GN_CIPD_URL_X64";     GN_ZIP_SHA256="$GN_ZIP_SHA256_X64";     GN_BIN_SHA256="$GN_BIN_SHA256_X64" ;;
        arm64)   IMAGE_ARCH=aarch64; PLATFORM=linux/arm64;   PACKAGE=LinuxArm64
                 IMAGE="$IMAGE_ARM64";   IMAGE_DIGEST="$IMAGE_ARM64_DIGEST";   GLIBC_MAX="$GLIBC_MAX_ARM64"
                 GN_CIPD_URL="$GN_CIPD_URL_ARM64";   GN_ZIP_SHA256="$GN_ZIP_SHA256_ARM64";   GN_BIN_SHA256="$GN_BIN_SHA256_ARM64" ;;
        riscv64) IMAGE_ARCH=riscv64; PLATFORM=linux/riscv64; PACKAGE=LinuxRiscv64
                 IMAGE="$IMAGE_RISCV64"; IMAGE_DIGEST="$IMAGE_RISCV64_DIGEST"; GLIBC_MAX="$GLIBC_MAX_RISCV64"
                 GN_CIPD_URL="$GN_CIPD_URL_RISCV64"; GN_ZIP_SHA256="$GN_ZIP_SHA256_RISCV64"; GN_BIN_SHA256="$GN_BIN_SHA256_RISCV64" ;;
        *) echo "ERROR: unknown architecture '$ARCH' (x64, arm64 or riscv64)." >&2; exit 2 ;;
    esac
    RID="linux-$ARCH"
    OUTPUT_DIR="$TOOLS_DIR/build-scratch/output/$RID"
    PACKAGE_NATIVE_DIR="$REPO_DIR/src/CodeBrix.GraphicsCore.$PACKAGE/runtimes/$RID/native"
}

adopt() {
    [ -f "$OUTPUT_DIR/$SKIA_LIB_NAME" ] && [ -f "$OUTPUT_DIR/$HB_LIB_NAME" ] || {
        echo "ERROR: no build output in $OUTPUT_DIR - run ./build.sh $ARCH first." >&2; exit 1; }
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
        echo "PROVENANCE of the native libraries in this folder (written by graphicscore-native-tools/linux/build.sh adopt $ARCH)"
        echo "adopted: $(date -u '+%Y-%m-%d %H:%M:%S UTC')"
        echo
        cat "$OUTPUT_DIR/BUILD-INFO.txt"
    } > "$PACKAGE_NATIVE_DIR/.provenance.txt"
    echo "Adopted into $PACKAGE_NATIVE_DIR:"
    ls -la "$PACKAGE_NATIVE_DIR"
}

# An x86_64 host runs the arm64 / riscv64 images under qemu-user emulation (binfmt_misc); a host
# of the target's own architecture runs its image natively.
check_host_can_run() {
    local want="$1" host
    host="$(uname -m)"
    [ "$host" = "$want" ] && return 0
    if [ "$want" = x86_64 ]; then
        echo "ERROR: linux-x64 is built on an x86_64 host (this host is $host)." >&2; exit 1
    fi
    if [ ! -e "/proc/sys/fs/binfmt_misc/qemu-$want" ]; then
        cat >&2 <<EOF
ERROR: this $host host cannot run $want containers: binfmt_misc has no qemu-$want entry.

  This script does not install anything. On Debian, install the emulators yourself:

    sudo apt install qemu-user-binfmt

  Then re-run. See README.txt (PREREQUISITES).
EOF
        exit 1
    fi
}

build_arch() {
set_arch "$1"
ENGINE="$(pick_engine)"
check_host_can_run "$IMAGE_ARCH"
[ -f "$TOOLS_DIR/skia/BUILD.gn" ] || { echo "ERROR: the vendored tree $TOOLS_DIR/skia is missing; it is part of the repository." >&2; exit 1; }

DERIVED="$DERIVED_IMAGE_PREFIX-$IMAGE_ARCH"
BASE="${IMAGE%%:*}@$IMAGE_DIGEST"

echo "target           : $RID"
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
        --platform "$PLATFORM" \
        -f "$SCRIPT_DIR/Containerfile.$IMAGE_ARCH" \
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
    ss="$HOME/.nuget/packages/skiasharp.nativeassets.linux/$COEXIST_SKIASHARP_VERSION/runtimes/$RID/native/libSkiaSharp.so"
    hb="$HOME/.nuget/packages/harfbuzzsharp.nativeassets.linux/$COEXIST_HARFBUZZSHARP_VERSION/runtimes/$RID/native/libHarfBuzzSharp.so"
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
    --platform "$PLATFORM" \
    -v "$TOOLS_DIR":/work:Z \
    "${SKIASHARP_MOUNT[@]}" \
    -v "$REPO_DIR/src/CodeBrix.GraphicsCore.Desktop":/csharp:ro \
    -e DERIVED_IMAGE="$DERIVED" \
    -e BASE_IMAGE_REF="$BASE" \
    -e JOBS="${JOBS:-$(nproc)}" \
    -e NINJA_FLAGS="${NINJA_FLAGS:-}" \
    -e CODEBRIX_WITHOUT_WEBGPU_LAYER="${CODEBRIX_WITHOUT_WEBGPU_LAYER:-0}" \
    -e SKIA_LIB_NAME="$SKIA_LIB_NAME" \
    -e HB_LIB_NAME="$HB_LIB_NAME" \
    -e TARGET_CPU="$ARCH" \
    -e RID="$RID" \
    -e GLIBC_MAX="$GLIBC_MAX" \
    -e SKIA_ALLOWED_DEPS="$SKIA_ALLOWED_DEPS" \
    -e HB_ALLOWED_DEPS="$HB_ALLOWED_DEPS" \
    -e SKIASHARP_VERSION="$COEXIST_SKIASHARP_VERSION" \
    -e HARFBUZZSHARP_VERSION="$COEXIST_HARFBUZZSHARP_VERSION" \
    "$DERIVED" \
    bash /work/linux/container-build.sh

echo
echo "  $RID finished in $(( SECONDS - started ))s"
echo "=============================================================================="
echo " Outputs are in graphicscore-native-tools/build-scratch/output/$RID/"
echo "   $SKIA_LIB_NAME, $HB_LIB_NAME   stripped, the files the package ships"
echo "   BUILD-INFO.txt                 toolchain, pins, gn args, sizes, sha256, gates"
echo "   unstripped/                    pre-strip twins + export lists + gate log; never shipped"
echo " To put them into the $PACKAGE package (with the composed licence files):  ./build.sh adopt $ARCH"
echo "=============================================================================="
}

case "${1:-x64}" in
    x64|arm64|riscv64) build_arch "${1:-x64}" ;;
    all) for a in x64 arm64 riscv64; do build_arch "$a"; done ;;
    adopt)
        case "${2:-}" in
            x64|arm64|riscv64) set_arch "$2"; adopt ;;
            all) for a in x64 arm64 riscv64; do set_arch "$a"; adopt; done ;;
            *) echo "usage: $0 adopt <x64|arm64|riscv64|all>" >&2; exit 2 ;;
        esac ;;
    *) echo "usage: $0 [x64|arm64|riscv64|all]   |   $0 adopt <x64|arm64|riscv64|all>" >&2; exit 2 ;;
esac
