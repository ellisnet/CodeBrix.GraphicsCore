#!/usr/bin/env bash
# ==============================================================================================
# build-common.sh - shared machinery for the macOS builds of the CodeBrix.GraphicsCore natives
#                   (osx-arm64, osx-x64): libCodeBrixSkia.dylib + libcodebrix_harfbuzz.dylib
# ==============================================================================================
#
# Sourced by build-osx-arm64.sh and build-osx-x64.sh; not meant to be run directly. Shape copied
# from CodeBrix.WebGpu's wgpu-native-tools/macos/build-common.sh (/bin/bash 3.2 compatible; the
# `stat -f`, `shasum`, `sysctl` spellings of macOS; strip -> codesign ordering; the deployment
# target CHECKED rather than reported).
#
# WHAT IT DOES, IN ONE PARAGRAPH
#   The same build as ../linux/container-build.sh, on the Mac itself: codebrix/tools/prepare_source.py
#   makes the scratch copy of the vendored Skia tree (../skia/ + ../patches/codebrix/ + the WebGPU
#   layer's Dawn patches + the ../codebrix/ overlay) in ../build-scratch/skia/, gen_c_api_exports.py
#   writes the codebrix_ rename header and the expected export list, gn + ninja build both libraries
#   (Skia with Graphite on Dawn, Dawn's Metal backend through Skia's third_party/dawn/build_dawn.py
#   and CMake, the WebGPU layer, HarfBuzz) for the RID, and the result is stripped, ad-hoc signed,
#   gated and described in ../build-scratch/output/<rid>/BUILD-INFO.txt. `adopt` then copies a
#   build whose gates all passed (or were SKIPPED) into the package. Everything compiled comes from
#   this repository; nothing is downloaded (no git-sync-deps, no fetch-gn, DAWN_FETCH_DEPENDENCIES
#   OFF) - a Mac build cannot be sandboxed the way the Linux container is, so this is by
#   construction, not by a switched-off network.
#
# PREREQUISITES (checked, named, never installed - see README.txt):
#   * Xcode Command Line Tools (or Xcode): clang, ld, libtool, ar, nm, otool, lipo, strip,
#     codesign, xcrun, patch, file, shasum              xcode-select --install
#   * Python 3 (>= 3.9; the Command Line Tools' /usr/bin/python3 is enough)
#   * cmake (>= 3.22) and ninja                          brew install cmake ninja
#   * gn at the revision ../linux/pins.env pins, on PATH, at ../build-scratch/tools/macos/gn, or
#     named by GN=<path> (how to get it: run the script, it prints the steps; pins.txt has the URLs)
# ==============================================================================================

set -euo pipefail

trap 'rc=$?; echo "ERROR: the macOS CodeBrix.GraphicsCore build failed (exit $rc) at line $LINENO: $BASH_COMMAND" >&2' ERR

first_line() { sed -n '1p'; }

TOOLS_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"     # graphicscore-native-tools/
REPO_DIR="$(cd "$TOOLS_DIR/.." && pwd)"

[ -f "$TOOLS_DIR/linux/pins.env" ] || { echo "ERROR: $TOOLS_DIR/linux/pins.env is missing (it is part of the repository)." >&2; exit 1; }
# shellcheck source=../linux/pins.env
. "$TOOLS_DIR/linux/pins.env"
# shellcheck source=pins.txt
. "$TOOLS_DIR/macos/pins.txt"

SCRATCH="$TOOLS_DIR/build-scratch"
SRC="$SCRATCH/skia"
GEN="$SCRATCH/gen-macos"
MACOS_MIN="$MACOS_DEPLOYMENT_TARGET"

require_tool() {
    command -v "$1" > /dev/null 2>&1 || {
        echo "ERROR: $1 is not on PATH." >&2
        echo >&2
        echo "$2" >&2
        echo >&2
        echo "This script installs nothing. See README.txt (PREREQUISITES)." >&2
        exit 1; }
}

version_at_least() {   # $1 have, $2 want (dotted numbers)
    [ "$(printf '%s\n%s\n' "$2" "$1" | sort -t. -k1,1n -k2,2n -k3,3n | first_line)" = "$2" ]
}

# gn: GN=<path>, then ../build-scratch/tools/macos/gn, then PATH; its version must name the pinned revision.
find_gn() {
    local short="${GN_GIT_REVISION:0:12}" url sha cand
    if [ "$(uname -m)" = "arm64" ]; then url="$GN_CIPD_URL_MAC_ARM64"; sha="$GN_ZIP_SHA256_MAC_ARM64"
    else url="$GN_CIPD_URL_MAC_AMD64"; sha="$GN_ZIP_SHA256_MAC_AMD64"; fi
    for cand in "${GN:-}" "$SCRATCH/tools/macos/gn" "$(command -v gn 2>/dev/null || true)"; do
        [ -n "$cand" ] && [ -x "$cand" ] || continue
        if "$cand" --version 2>/dev/null | grep -q "($short)"; then
            GN_BIN="$(cd "$(dirname "$cand")" && pwd)/$(basename "$cand")"    # absolute: gn gen runs from the scratch tree
            return 0
        fi
        echo "note: $cand is gn $("$cand" --version 2>/dev/null | first_line), not the pinned revision $short - skipped." >&2
    done
    cat >&2 <<EOF
ERROR: gn at the pinned revision $GN_GIT_REVISION was not found
       (looked at \$GN, $SCRATCH/tools/macos/gn and PATH).

  This script downloads nothing. Get gn from Chrome Infrastructure Package Deployment (CIPD) -
  the binary mono/skia's bin/fetch-gn uses - yourself:

    mkdir -p "$SCRATCH/tools/macos" && cd "$SCRATCH/tools/macos"
    curl -fL -o gn.zip "$url"
    shasum -a 256 gn.zip      # must print $sha
    unzip -o gn.zip gn && chmod 755 gn && rm gn.zip
    ./gn --version            # must print "... ($short)"

  (build-scratch/ is git-ignored.) Or put that gn on PATH, or set GN=<path to it>. Then re-run.
EOF
    exit 1
}

check_prerequisites() {
    require_tool xcrun 'Install the Xcode Command Line Tools:   xcode-select --install'
    for t in clang clang++ ld libtool ar nm otool lipo strip codesign patch file shasum; do
        require_tool "$t" 'Part of the Xcode Command Line Tools:   xcode-select --install'
    done
    xcrun --show-sdk-path > /dev/null 2>&1 || { echo "ERROR: xcrun finds no macOS SDK. Install the Command Line Tools: xcode-select --install" >&2; exit 1; }
    require_tool python3 'Python 3: the Command Line Tools provide /usr/bin/python3 (xcode-select --install), or: brew install python'
    local pyv; pyv="$(python3 -c 'import sys; print("%d.%d" % sys.version_info[:2])')"
    version_at_least "$pyv" "$PYTHON_VERSION_MIN" || { echo "ERROR: python3 is $pyv; $PYTHON_VERSION_MIN or newer is needed (brew install python)." >&2; exit 1; }
    require_tool cmake 'Install cmake:   brew install cmake'
    local cmv; cmv="$(cmake --version | first_line | awk '{print $3}')"
    version_at_least "$cmv" "$CMAKE_VERSION_MIN" || { echo "ERROR: cmake is $cmv; Dawn needs $CMAKE_VERSION_MIN or newer (brew upgrade cmake)." >&2; exit 1; }
    require_tool ninja 'Install ninja:   brew install ninja'
    find_gn
    [ -f "$TOOLS_DIR/skia/BUILD.gn" ] && [ -d "$TOOLS_DIR/skia/third_party/externals/dawn" ] || {
        echo "ERROR: the vendored tree $TOOLS_DIR/skia is missing or incomplete; it is part of the repository." >&2; exit 1; }
    [ -f "$TOOLS_DIR/codebrix/webgpu/webgpu_layer.gni" ] && [ -f "$TOOLS_DIR/codebrix/webgpu/expected-exports.txt" ] || {
        echo "ERROR: the WebGPU layer (codebrix/webgpu/webgpu_layer.gni + expected-exports.txt) is missing; the macOS build needs it." >&2; exit 1; }
}

# ----------------------------------------------------------------------------------------------
# THE GATE helpers
# ----------------------------------------------------------------------------------------------
GATE_FAIL=0
gate() { echo "  [$1] $2" | tee -a "$GATE_LOG"; [ "$1" = ok ] || [ "$1" = SKIPPED ] || GATE_FAIL=1; }

exports_of() {   # exported (external, defined) symbols, Mach-O's leading underscore removed
    nm -gU "$1" | awk 'NF >= 3 {print $NF}' | sed 's/^_//' | LC_ALL=C sort -u
}

minos_of() {     # LC_BUILD_VERSION minos (or LC_VERSION_MIN_MACOSX version) of every object in a file, unique
    otool -l "$1" | awk '/cmd LC_BUILD_VERSION/{b=1; next} /cmd LC_VERSION_MIN_MACOSX/{v=1; next}
                         b && $1 == "minos" {print $2; b=0} v && $1 == "version" {print $2; v=0}' | sort -u | tr '\n' ' ' | sed 's/ *$//'
}

# ----------------------------------------------------------------------------------------------
# THE WHOLE BUILD, for one RID.
#   $1 RID (osx-arm64|osx-x64)   $2 Mach-O arch (arm64|x86_64)   $3 gn target_cpu (arm64|x64)
#   $4 can run this arch here (yes|no)   $5 route text   $6 script name
# ----------------------------------------------------------------------------------------------
run_macos_build() {
    RID="$1"; local arch="$2" gncpu="$3" can_run="$4" route="$5" script_name="$6"
    local out="$SCRATCH/output/$RID" build_rel="out/$RID"
    local build="$SRC/$build_rel"
    local started_at start_seconds="$SECONDS"
    started_at="$(date -u '+%Y-%m-%d %H:%M:%S UTC')"
    local jobs="${JOBS:-$(sysctl -n hw.ncpu)}"

    echo "=============================================================================="
    echo " CodeBrix.GraphicsCore natives - $RID"
    echo "=============================================================================="
    echo " started : $started_at"
    echo " host    : $(uname -m), macOS $(sw_vers -productVersion 2>/dev/null || echo unknown)"
    echo " route   : $route"
    echo " jobs    : $jobs"
    echo

    echo "--- prerequisites ---"
    check_prerequisites
    export MACOSX_DEPLOYMENT_TARGET="$MACOS_MIN"
    export SDKROOT; SDKROOT="$(xcrun --sdk macosx --show-sdk-path)"
    export PYTHONDONTWRITEBYTECODE=1
    # Dawn's dawn_version_generator.py runs `git rev-parse HEAD` in the vendored Dawn folder, which
    # is no git checkout; git would walk up into THIS repository and bake its commit into
    # dawn_version.h (kDawnVersion). Stop git at build-scratch/: no repository is found, the hash is
    # empty (all zero bytes) - what the Linux container and Windows builds produce.
    export GIT_CEILING_DIRECTORIES="$SCRATCH"
    local clang_v sdk_v cmake_v ninja_v gn_v gn_sha py_v xcode_v
    clang_v="$(clang --version | first_line)"
    sdk_v="$(xcrun --sdk macosx --show-sdk-version 2>/dev/null || echo unknown)"
    cmake_v="$(cmake --version | first_line)"
    ninja_v="$(ninja --version)"
    gn_v="$("$GN_BIN" --version | first_line)"
    gn_sha="$(shasum -a 256 "$GN_BIN" | cut -d' ' -f1)"
    py_v="$(python3 --version 2>&1)"
    xcode_v="$(xcode-select -p 2>/dev/null || echo unknown)"
    echo "  clang    : $clang_v"
    echo "  SDK      : macOS $sdk_v ($SDKROOT)"
    echo "  cmake    : $cmake_v"
    echo "  ninja    : $ninja_v"
    echo "  gn       : $gn_v  [$GN_BIN, sha256 $gn_sha]"
    echo "  python3  : $py_v"
    echo "  min macOS: $MACOS_MIN (MACOSX_DEPLOYMENT_TARGET)"
    if [ "$can_run" = yes ]; then echo "  execute  : $arch code runs here - the coexistence gate will run"
    else echo "  execute  : $arch code does NOT run here - the coexistence gate will be SKIPPED"; fi
    echo

    # --- source ---------------------------------------------------------------------------------
    echo "--- source ---"
    mkdir -p "$SCRATCH"
    python3 -I "$TOOLS_DIR/codebrix/tools/prepare_source.py" "$TOOLS_DIR/skia" "$TOOLS_DIR/codebrix" "$TOOLS_DIR/patches/codebrix" "$SRC" \
        "$TOOLS_DIR/codebrix/webgpu/dawn-patches:third_party/externals/dawn"
    local patch_names
    patch_names="$(ls "$TOOLS_DIR/patches/skia" "$TOOLS_DIR/patches/codebrix" | grep '\.patch$' | sed 's/\.patch$//' | tr '\n' ',')"
    patch_names="$patch_names$(ls "$TOOLS_DIR/codebrix/webgpu/dawn-patches" | grep '\.patch$' | sed 's/\.patch$/(dawn)/' | tr '\n' ',')"
    patch_names="${patch_names%,}"
    python3 -I "$TOOLS_DIR/codebrix/tools/gen_c_api_exports.py" "$SRC" "$GEN" "$TOOLS_DIR/codebrix/webgpu/expected-exports.txt"
    echo

    # --- gn -------------------------------------------------------------------------------------
    # The Linux feature set (../linux/container-build.sh GN_ARGS) with the macOS backends: Dawn's
    # Metal backend only, CoreText fonts, SkiaSharp's macOS defines (HAVE_ARC4RANDOM_BUF for expat).
    local extra_cflags='"-DSKIA_C_DLL", "-DHAVE_ARC4RANDOM_BUF", "-DSK_AVOID_SLOW_RASTER_PIPELINE_BLURS", "-DSK_ENABLE_LEGACY_SHADERCONTEXT", "-DSK_USE_SAFE_INSET_FOR_TEXTURE_SAMPLING"'
    extra_cflags="$extra_cflags, \"-include\", \"$GEN/codebrix_c_api_rename.h\""
    GN_ARGS="target_os=\"mac\" target_cpu=\"$gncpu\" is_official_build=true is_debug=false
cc=\"clang\" cxx=\"clang++\"
skia_enable_ganesh=false skia_enable_graphite=true skia_use_dawn=true
skia_use_vulkan=false skia_use_gl=false skia_use_metal=false
dawn_enable_vulkan=false dawn_enable_opengles=false dawn_enable_d3d11=false dawn_enable_d3d12=false dawn_enable_metal=true
skia_use_icu=false skia_use_harfbuzz=false skia_use_partition_alloc=false
skia_use_system_expat=false skia_use_system_libjpeg_turbo=false
skia_use_system_libpng=false skia_use_system_libwebp=false skia_use_system_zlib=false
skia_enable_skottie=true skia_use_fontconfig=false skia_use_freetype=false skia_use_fonthost_mac=true
skia_use_dng_sdk=false skia_use_piex=false skia_enable_tools=false
extra_asmflags=[] extra_cflags=[ $extra_cflags ] extra_ldflags=[]
codebrix_gen_dir=\"$GEN\" codebrix_with_webgpu_layer=true codebrix_nm=\"$(xcrun -f nm)\"
codebrix_patch_names=\"$patch_names\""
    echo "--- gn gen ---"
    printf '%s\n' "$GN_ARGS" | sed 's/^/  /'
    mkdir -p "$build"
    printf '%s\n' "$GN_ARGS" > "$build/args.gn"
    ( cd "$SRC" && "$GN_BIN" gen "$build_rel" --root="$SRC" --dotfile="$SRC/codebrix/dotfile.gn" )
    echo

    # --- ninja ----------------------------------------------------------------------------------
    echo "--- ninja ---"
    local ninja_started="$SECONDS" ninja_log="$SCRATCH/ninja-$RID.log"
    # shellcheck disable=SC2086
    ninja -C "$build" -j "$jobs" ${NINJA_FLAGS:-} codebrix:codebrix 2>&1 | tee "$ninja_log"
    echo "  ninja finished in $(( SECONDS - ninja_started ))s"
    local unguarded
    # the bracket: a warning ends in [-Wunguarded-availability-new]; Dawn's cmake command line names the flag too
    unguarded="$(grep -c '\[-Wunguarded-availability' "$ninja_log" || true)"
    echo

    # --- collect: stripped + ad-hoc signed (shipped), unstripped twins (crash triage only) --------
    echo "--- collecting ---"
    rm -rf "$out"
    mkdir -p "$out/unstripped" "$out/include/dawn"
    GATE_LOG="$out/unstripped/gates.txt"
    : > "$GATE_LOG"
    local lib
    for lib in "$SKIA_DYLIB_NAME" "$HB_DYLIB_NAME"; do
        [ -f "$build/$lib" ] && [ ! -L "$build/$lib" ] || { echo "ERROR: $build/$lib was not produced." >&2; exit 1; }
        cp "$build/$lib" "$out/unstripped/$lib"
        cp "$build/$lib" "$out/$lib"
        chmod 0755 "$out/$lib" "$out/unstripped/$lib"
        strip -x "$out/$lib"                         # strip FIRST: stripping invalidates a signature
        codesign --force --sign - "$out/$lib"
    done
    cp "$GEN/expected-exports-skia.txt" "$out/unstripped/expected-exports-skia.txt"
    cp "$build/gen/codebrix/expected-exports-harfbuzz.txt" "$out/unstripped/expected-exports-harfbuzz.txt"
    cp "$build/gen/third_party/dawn/include/dawn/webgpu.h" "$build/gen/third_party/dawn/include/dawn/dawn_version.h" "$out/include/dawn/"
    cp "$ninja_log" "$out/unstripped/ninja.log"
    echo "  $out"
    echo

    # --- gates ----------------------------------------------------------------------------------
    echo "--- gates ---"
    local skia="$out/$SKIA_DYLIB_NAME" hb="$out/$HB_DYLIB_NAME" u="$out/unstripped" f

    # architecture: thin, the RID's
    for f in "$skia" "$hb"; do
        case "$(lipo -info "$f" 2>&1)" in
            *"Non-fat file"*"is architecture: $arch"*) gate ok "$(basename "$f"): thin Mach-O $arch" ;;
            *) gate FAIL "$(basename "$f"): lipo -info says '$(lipo -info "$f" 2>&1)', expected a non-fat $arch file" ;;
        esac
    done

    # exports == expected lists
    exports_of "$skia" > "$u/exports-skia.txt"
    exports_of "$hb" > "$u/exports-harfbuzz.txt"
    local skia_cb skia_wg hb_count other
    skia_cb="$(grep -c '^codebrix_' "$u/exports-skia.txt" || true)"
    skia_wg="$(grep -c '^wgpu' "$u/exports-skia.txt" || true)"
    hb_count="$(grep -c . "$u/exports-harfbuzz.txt" || true)"
    if diff <(LC_ALL=C sort -u "$u/expected-exports-skia.txt" | grep '^codebrix_') <(grep '^codebrix_' "$u/exports-skia.txt") > "$u/diff-codebrix.txt"; then
        gate ok "$SKIA_DYLIB_NAME codebrix_* exports == expected ($skia_cb = every SK_C_API/SK_X_API function minus gr_*)"
    else
        gate FAIL "$SKIA_DYLIB_NAME codebrix_* exports differ from expected (< missing, > unexpected):"
        sed 's/^/        /' "$u/diff-codebrix.txt" | head -60 | tee -a "$GATE_LOG"
    fi
    if diff <(LC_ALL=C sort -u "$u/expected-exports-skia.txt" | grep -v '^codebrix_' || true) <(grep -v '^codebrix_' "$u/exports-skia.txt" || true) > "$u/diff-wgpu.txt"; then
        gate ok "$SKIA_DYLIB_NAME wgpu* exports == codebrix/webgpu/expected-exports.txt ($skia_wg)"
    else
        gate FAIL "$SKIA_DYLIB_NAME exports other than codebrix_* differ from the WebGPU layer's list (< missing, > unexpected):"
        sed 's/^/        /' "$u/diff-wgpu.txt" | head -60 | tee -a "$GATE_LOG"
    fi
    other="$(grep -v '^codebrix_\|^wgpu' "$u/exports-skia.txt" || true)"
    if [ -n "$other" ]; then gate FAIL "$SKIA_DYLIB_NAME exports names that are neither codebrix_* nor wgpu*: $(printf '%s\n' "$other" | head -20 | tr '\n' ' ')"
    else gate ok "$SKIA_DYLIB_NAME exports nothing but codebrix_* and wgpu*"; fi
    if nm "$u/$SKIA_DYLIB_NAME" 2>/dev/null | grep -q ' _gr_[a-z]'; then gate FAIL "$SKIA_DYLIB_NAME contains Ganesh gr_* C API functions"
    else gate ok "$SKIA_DYLIB_NAME contains no Ganesh gr_* C API function"; fi
    if diff <(LC_ALL=C sort -u "$u/expected-exports-harfbuzz.txt") "$u/exports-harfbuzz.txt" > "$u/diff-hb.txt"; then
        gate ok "$HB_DYLIB_NAME exports == expected ($hb_count codebrix_hb_*, every public hb_* function)"
    else
        gate FAIL "$HB_DYLIB_NAME exports differ from expected:"
        sed 's/^/        /' "$u/diff-hb.txt" | head -40 | tee -a "$GATE_LOG"
    fi
    if grep -qv '^codebrix_hb_' "$u/exports-harfbuzz.txt"; then gate FAIL "$HB_DYLIB_NAME exports names other than codebrix_hb_*"
    else gate ok "$HB_DYLIB_NAME exports nothing but codebrix_hb_*"; fi

    # every C# EntryPoint is exported; none found at all is a failure (the declarations have moved)
    local cs="$REPO_DIR/src/CodeBrix.GraphicsCore.Desktop"
    if [ -d "$cs" ]; then
        (grep -rhoE 'EntryPoint *= *"[A-Za-z0-9_]+"' --include='*.cs' "$cs" || true) | sed -E 's/.*"(.*)"/\1/' | LC_ALL=C sort -u > "$u/csharp-entry-points.txt"
        local cs_hb cs_sk cs_wg
        cs_hb="$(grep -c '^codebrix_hb_' "$u/csharp-entry-points.txt" || true)"
        cs_sk="$(grep '^codebrix_' "$u/csharp-entry-points.txt" | grep -vc '^codebrix_hb_' || true)"
        cs_wg="$(grep -c '^wgpu' "$u/csharp-entry-points.txt" || true)"
        (grep '^codebrix_hb_' "$u/csharp-entry-points.txt" || true) | LC_ALL=C comm -23 - "$u/exports-harfbuzz.txt" > "$u/cs-missing-hb.txt"
        (grep -v '^codebrix_hb_' "$u/csharp-entry-points.txt" || true) | LC_ALL=C comm -23 - "$u/exports-skia.txt" > "$u/cs-missing-sk.txt"
        if [ "$cs_hb" -eq 0 ]; then gate FAIL "no codebrix_hb_* import found in the C# under $cs"
        elif [ -s "$u/cs-missing-hb.txt" ]; then gate FAIL "C# imports $(wc -l < "$u/cs-missing-hb.txt" | tr -d ' ') codebrix_hb_* functions $HB_DYLIB_NAME does not export: $(head -20 "$u/cs-missing-hb.txt" | tr '\n' ' ')"
        else gate ok "every one of the C#'s $cs_hb codebrix_hb_* imports is exported by $HB_DYLIB_NAME"; fi
        if [ "$cs_sk" -eq 0 ] || [ "$cs_wg" -eq 0 ]; then gate FAIL "$cs_sk codebrix_* and $cs_wg wgpu* imports found in the C# under $cs"
        elif [ -s "$u/cs-missing-sk.txt" ]; then gate FAIL "C# imports $(wc -l < "$u/cs-missing-sk.txt" | tr -d ' ') functions $SKIA_DYLIB_NAME does not export: $(head -30 "$u/cs-missing-sk.txt" | tr '\n' ' ')"
        else gate ok "every one of the C#'s $cs_sk codebrix_* + $cs_wg wgpu* imports is exported by $SKIA_DYLIB_NAME"; fi
    else
        gate SKIPPED "C# import check: $cs not found"
    fi

    # dependencies: macOS's own libraries and frameworks only (libc++ is the system's: a static C++
    # runtime is not possible on macOS); nothing from Homebrew (/usr/local, /opt) or @rpath
    local deps_skia="" deps_hb=""
    for f in "$skia" "$hb"; do
        local name deps d bad=""
        name="$(basename "$f")"
        deps="$(otool -L "$f" | tail -n +2 | awk '{print $1}' | grep -v -x "@rpath/$name" || true)"
        for d in $deps; do
            case "$d" in
                /usr/lib/*|/System/Library/Frameworks/*) ;;
                *) bad="$bad $d" ;;
            esac
        done
        if [ -n "$bad" ]; then gate FAIL "$name has non-system dependencies:$bad"
        else gate ok "$name dependencies are macOS's own: $(printf '%s ' $deps)"; fi
        [ "$name" = "$SKIA_DYLIB_NAME" ] && deps_skia="$(printf '%s ' $deps)" || deps_hb="$(printf '%s ' $deps)"
        if [ "$(otool -D "$f" | sed -n '2p')" = "@rpath/$name" ]; then gate ok "$name install name @rpath/$name"
        else gate FAIL "$name install name is '$(otool -D "$f" | sed -n '2p')', expected @rpath/$name"; fi
        if otool -l "$f" | grep -q 'cmd LC_RPATH'; then gate FAIL "$name carries an LC_RPATH"; else gate ok "$name has no LC_RPATH"; fi
        if [ "$(minos_of "$f")" = "$MACOS_MIN" ]; then gate ok "$name minimum macOS $MACOS_MIN"
        else gate FAIL "$name minimum macOS is '$(minos_of "$f")', expected $MACOS_MIN"; fi
        if codesign -v "$f" > /dev/null 2>&1; then gate ok "$name code signature valid (ad-hoc)"
        else gate FAIL "$name: codesign -v fails - Apple Silicon refuses an unsigned or broken-signature arm64 dylib"; fi
    done
    local dawn_minos
    dawn_minos="$(minos_of "$build/libdawn_combined.a")"
    if [ "$dawn_minos" = "$MACOS_MIN" ]; then gate ok "every object of Dawn's archive (libdawn_combined.a) is built for macOS $MACOS_MIN"
    else gate FAIL "Dawn's archive objects are built for macOS '$dawn_minos', expected only $MACOS_MIN (patches/codebrix/0010, MACOSX_DEPLOYMENT_TARGET)"; fi

    # Dawn's CMake configuration: Metal only, no network, the floor, no SPIR-V reader
    local cache="$build/cmake_dawn/CMakeCache.txt" want bad_cfg=""
    for want in DAWN_ENABLE_METAL=ON DAWN_ENABLE_VULKAN=OFF DAWN_ENABLE_D3D11=OFF DAWN_ENABLE_D3D12=OFF DAWN_ENABLE_OPENGLES=OFF \
                DAWN_ENABLE_DESKTOP_GL=OFF DAWN_FETCH_DEPENDENCIES=OFF TINT_BUILD_SPV_READER=OFF \
                "CMAKE_OSX_DEPLOYMENT_TARGET=$MACOS_MIN" "CMAKE_OSX_ARCHITECTURES=$arch"; do
        grep -q "^${want%%=*}:[A-Z]*=${want#*=}\$" "$cache" 2>/dev/null || bad_cfg="$bad_cfg $want"
    done
    if [ -z "$bad_cfg" ]; then gate ok "Dawn configured Metal-only for macOS $MACOS_MIN $arch, no SPIR-V reader, no dependency fetching (cmake_dawn/CMakeCache.txt)"
    else gate FAIL "Dawn's CMakeCache.txt does not have:$bad_cfg"; fi

    # the native-module headers compile as C11 and C++17; Dawn's generated webgpu.h is the committed one
    local hdr; hdr="$(mktemp -d)"
    mkdir -p "$hdr/webgpu" "$hdr/dawn"
    cp "$SRC/third_party/externals/dawn/include/webgpu/webgpu.h" "$hdr/webgpu/"
    cp "$out/include/dawn/webgpu.h" "$out/include/dawn/dawn_version.h" "$hdr/dawn/"
    cp "$TOOLS_DIR/codebrix/webgpu/include/wgpu.h" "$TOOLS_DIR/codebrix/webgpu/include/codebrix_wgpu.h" "$TOOLS_DIR/codebrix/webgpu/include/codebrix_wgpu_procs.h" "$hdr/"
    printf '#include <webgpu/webgpu.h>\n#include "wgpu.h"\n#include "codebrix_wgpu.h"\n#include "codebrix_wgpu_procs.h"\nint codebrix_header_check(void) { return (int)sizeof(WGPUCodebrixProcTable); }\n' > "$hdr/check.c"
    if clang -std=c11 -fsyntax-only -Werror -I"$hdr" "$hdr/check.c" 2> "$u/hdr-c.txt" && \
       clang++ -std=c++17 -x c++ -fsyntax-only -Werror -I"$hdr" "$hdr/check.c" 2> "$u/hdr-cxx.txt"; then
        gate ok "native-module headers (webgpu.h, wgpu.h, codebrix_wgpu.h, codebrix_wgpu_procs.h) compile as C11 and C++17"
    else
        gate FAIL "native-module headers do not compile: $(head -5 "$u/hdr-c.txt" "$u/hdr-cxx.txt" | tr '\n' ' ')"
    fi
    rm -rf "$hdr"
    for f in webgpu.h dawn_version.h; do
        if [ -f "$TOOLS_DIR/codebrix/webgpu/include-dawn/dawn/$f" ]; then
            if cmp -s "$out/include/dawn/$f" "$TOOLS_DIR/codebrix/webgpu/include-dawn/dawn/$f"; then gate ok "Dawn's generated dawn/$f == the committed codebrix/webgpu/include-dawn/dawn/$f"
            else gate FAIL "Dawn's generated dawn/$f differs from the committed codebrix/webgpu/include-dawn/dawn/$f (the same Dawn pin must generate the same header on every platform)"; fi
        fi
    done

    # coexistence with SkiaSharp's own natives in one process (../linux/coexistence-check.c is plain
    # POSIX dlopen/dlsym and compiles unchanged here)
    local ssdir="${SKIASHARP_NATIVES:-}" ss hbs coexist_note=""
    local nuget="${NUGET_PACKAGES:-$HOME/.nuget/packages}"
    if [ -n "$ssdir" ]; then ss="$ssdir/libSkiaSharp.dylib"; hbs="$ssdir/libHarfBuzzSharp.dylib"
    else
        ss="$nuget/skiasharp.nativeassets.macos/$COEXIST_SKIASHARP_VERSION/runtimes/osx/native/libSkiaSharp.dylib"
        hbs="$nuget/harfbuzzsharp.nativeassets.macos/$COEXIST_HARFBUZZSHARP_VERSION/runtimes/osx/native/libHarfBuzzSharp.dylib"
    fi
    COEXIST_OUTPUT="  not run"
    if [ ! -f "$ss" ] || [ ! -f "$hbs" ]; then
        gate SKIPPED "coexistence: SkiaSharp.NativeAssets.macOS $COEXIST_SKIASHARP_VERSION / HarfBuzzSharp.NativeAssets.macOS $COEXIST_HARFBUZZSHARP_VERSION are not in $nuget (restore them in any scratch project, or set SKIASHARP_NATIVES=<folder with libSkiaSharp.dylib + libHarfBuzzSharp.dylib>)"
    elif [ "$can_run" != yes ]; then
        gate SKIPPED "coexistence: this Mac cannot execute $arch code"
    elif ! lipo -archs "$ss" 2>/dev/null | grep -qw "$arch" || ! lipo -archs "$hbs" 2>/dev/null | grep -qw "$arch"; then
        gate SKIPPED "coexistence: SkiaSharp's natives have no $arch slice ($(lipo -archs "$ss" 2>/dev/null))"
    else
        local gatedir; gatedir="$(mktemp -d)"
        clang -arch "$arch" -mmacosx-version-min="$MACOS_MIN" -O1 -o "$gatedir/coexistence-check" "$TOOLS_DIR/linux/coexistence-check.c"
        local rc=0
        COEXIST_OUTPUT="$("$gatedir/coexistence-check" "$ss" "$hbs" "$skia" "$hb" 2>&1)" || rc=$?
        printf '%s\n' "$COEXIST_OUTPUT" | sed 's/^/    /' | tee -a "$GATE_LOG"
        if [ "$rc" -eq 0 ]; then gate ok "coexistence with SkiaSharp $COEXIST_SKIASHARP_VERSION / HarfBuzzSharp $COEXIST_HARFBUZZSHARP_VERSION natives in one process ($arch)"
        else gate FAIL "coexistence with SkiaSharp natives (exit $rc)"; fi
        rm -rf "$gatedir"
    fi
    echo "  [info] Dawn compile warnings about an API newer than macOS $MACOS_MIN used without an availability check (-Wunguarded-availability-new): $unguarded lines in the ninja log" | tee -a "$GATE_LOG"
    echo

    # --- BUILD-INFO.txt -------------------------------------------------------------------------
    {
        echo "CodeBrix.GraphicsCore natives - $RID - BUILD-INFO"
        echo "built      : $started_at ($(( SECONDS - start_seconds ))s)"
        echo "by         : graphicscore-native-tools/macos/$script_name ($route)"
        echo "host       : macOS $(sw_vers -productVersion 2>/dev/null || echo unknown) ($(uname -m))"
        echo "network    : not used - every source is in the repository (no fetch step exists in this build)"
        echo "webgpu     : codebrix/webgpu layer compiled in"
        echo
        echo "toolchain:"
        echo "  $clang_v"
        echo "  developer dir: $xcode_v"
        echo "  macOS SDK $sdk_v ($SDKROOT)"
        echo "  $cmake_v"
        echo "  ninja $ninja_v"
        echo "  gn $gn_v (sha256 of the gn binary: $gn_sha)"
        echo "  $py_v"
        echo "  MACOSX_DEPLOYMENT_TARGET=$MACOS_MIN"
        echo
        echo "sources (vendor-pins.txt):"; grep -vE '^[[:space:]]*(#|$)' "$TOOLS_DIR/vendor-pins.txt" | awk '{printf "  %-48s %s\n", $1, $3}'
        echo "patches/skia:"; ls "$TOOLS_DIR/patches/skia" | sed 's/^/  /'
        echo "patches/codebrix:"; ls "$TOOLS_DIR/patches/codebrix" | grep '\.patch$' | sed 's/^/  /'
        echo "codebrix/webgpu/dawn-patches:"; ls "$TOOLS_DIR/codebrix/webgpu/dawn-patches" | grep '\.patch$' | sed 's/^/  /'
        echo
        echo "gn args:"; printf '%s\n' "$GN_ARGS" | sed 's/^/  /'
        echo
        for lib in "$SKIA_DYLIB_NAME" "$HB_DYLIB_NAME"; do
            echo "$lib: $(stat -f %z "$out/$lib") bytes (stripped + ad-hoc signed), sha256 $(shasum -a 256 "$out/$lib" | cut -d' ' -f1)"
            echo "  unstripped: $(stat -f %z "$out/unstripped/$lib") bytes, sha256 $(shasum -a 256 "$out/unstripped/$lib" | cut -d' ' -f1)"
            echo "  LC_UUID: $(otool -l "$out/$lib" | awk '/cmd LC_UUID/{f=1} f && $1 == "uuid" {print $2; exit}')"
        done
        echo "  $SKIA_DYLIB_NAME dependencies: $deps_skia"
        echo "  $HB_DYLIB_NAME dependencies: $deps_hb"
        echo "  exports: $SKIA_DYLIB_NAME $skia_cb codebrix_* + $skia_wg wgpu*; $HB_DYLIB_NAME $hb_count codebrix_hb_*"
        echo "  unguarded-availability warnings (Dawn, macOS $MACOS_MIN): $unguarded"
        echo
        echo "gates:"; cat "$GATE_LOG"
    } > "$out/BUILD-INFO.txt"

    echo "  outputs in build-scratch/output/$RID/ ($(( SECONDS - start_seconds ))s total)"
    if [ "$GATE_FAIL" != 0 ]; then
        echo "GATES FAILED - see $GATE_LOG" >&2
        exit 1
    fi
    echo "ALL GATES PASSED (a SKIPPED gate is named above)"
    echo
    echo "=============================================================================="
    echo " Outputs are in graphicscore-native-tools/build-scratch/output/$RID/"
    echo "   $SKIA_DYLIB_NAME, $HB_DYLIB_NAME   stripped + ad-hoc signed, the files the package ships"
    echo "   BUILD-INFO.txt                     toolchain, pins, gn args, sizes, sha256, gates"
    echo "   unstripped/                        pre-strip twins + export lists + gate log; never shipped"
    echo " To put them into the package (with the composed licence files):  ./$script_name adopt"
    echo "=============================================================================="
}

# ----------------------------------------------------------------------------------------------
# adopt: copy the last good build of $1 (RID) + the composed licence files + .provenance.txt into
# src/CodeBrix.GraphicsCore.$2/runtimes/$1/native/.   $3 script name
# ----------------------------------------------------------------------------------------------
adopt_macos_build() {
    local rid="$1" pkg="$2" script_name="$3"
    local out="$SCRATCH/output/$rid"
    local dest="$REPO_DIR/src/CodeBrix.GraphicsCore.$pkg/runtimes/$rid/native"
    [ -f "$out/$SKIA_DYLIB_NAME" ] && [ -f "$out/$HB_DYLIB_NAME" ] && [ -f "$out/BUILD-INFO.txt" ] || {
        echo "ERROR: no build output in $out - run ./$script_name first." >&2; exit 1; }
    if grep -q '\[FAIL\]' "$out/BUILD-INFO.txt"; then
        echo "ERROR: the last $rid build failed a gate (see $out/BUILD-INFO.txt); not adopting." >&2; exit 1
    fi
    [ -d "$REPO_DIR/src/CodeBrix.GraphicsCore.$pkg" ] || { echo "ERROR: the package project src/CodeBrix.GraphicsCore.$pkg is missing." >&2; exit 1; }
    mkdir -p "$dest"
    cp "$out/$SKIA_DYLIB_NAME" "$out/$HB_DYLIB_NAME" "$dest/"
    bash "$TOOLS_DIR/licenses/compose-licenses.sh" --platform macos "$dest"
    {
        echo "PROVENANCE of the native libraries in this folder (written by graphicscore-native-tools/macos/$script_name adopt)"
        echo "adopted: $(date -u '+%Y-%m-%d %H:%M:%S UTC')"
        echo
        cat "$out/BUILD-INFO.txt"
    } > "$dest/.provenance.txt"
    if ! codesign -v "$dest/$SKIA_DYLIB_NAME" > /dev/null 2>&1 || ! codesign -v "$dest/$HB_DYLIB_NAME" > /dev/null 2>&1; then
        echo "ERROR: an adopted dylib's code signature does not verify in $dest." >&2; exit 1
    fi
    echo "Adopted into $dest:"
    ls -la "$dest"
}
