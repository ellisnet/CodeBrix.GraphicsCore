#!/usr/bin/env bash
# ==============================================================================================
# container-build.sh - builds AND verifies libCodeBrixSkia.so + libcodebrix_harfbuzz.so INSIDE
#                      the build container
# ==============================================================================================
#
# Do not run this on your workstation. build.sh runs it inside the derived image
# (codebrix-graphicscore-build-<x86_64|aarch64|riscv64>) WITH THE NETWORK DISABLED:
#
#     podman run --network none ... codebrix-graphicscore-build-x86_64 bash /work/linux/container-build.sh
#
# It expects:
#   /work            graphicscore-native-tools/, mounted read-write (only build-scratch/ is written)
#   /skiasharp       (optional, read-only) a folder holding SkiaSharp's own libSkiaSharp.so and
#                    libHarfBuzzSharp.so for the coexistence gate (build.sh mounts them from the
#                    NuGet cache); without it that one gate is reported as SKIPPED
#   the pins         passed through the environment by build.sh, which sources pins.env; TARGET_CPU
#                    (x64 | arm64 | riscv64), RID (linux-<TARGET_CPU>) and GLIBC_MAX say which
#                    architecture this image builds - always the architecture it runs as
#
# Everything it compiles is already in the repository: /work/skia is the vendored source (copied,
# never modified), /work/codebrix our GN root + C++ + tools, /work/patches/codebrix our patches,
# /work/linux/coexistence-check.c the gate's program. There is nothing to download.
#
# Working folders (all under the git-ignored /work/build-scratch/, kept between runs so ninja
# rebuilds incrementally):
#   skia/                 the scratch copy of the Skia tree (codebrix/tools/prepare_source.py)
#   skia/out/<rid>/       the GN/ninja build folder, one per architecture (Dawn's CMake build is
#                         inside it)
#   gen/                  the generated C API rename header, version script and export lists
#                         (architecture-independent)
#   output/<rid>/         the result: stripped libraries + BUILD-INFO.txt + unstripped/ twins
# ==============================================================================================

set -euo pipefail

trap 'rc=$?; echo "ERROR: container-build.sh failed (exit $rc) at line $LINENO: $BASH_COMMAND" >&2' ERR

first_line() { sed -n '1p'; }

TARGET_CPU="${TARGET_CPU:-x64}"
RID="${RID:-linux-$TARGET_CPU}"
GLIBC_MAX="${GLIBC_MAX:?GLIBC_MAX is passed by build.sh}"
case "$TARGET_CPU:$(uname -m)" in
    x64:x86_64|arm64:aarch64|riscv64:riscv64) ;;
    *) echo "ERROR: TARGET_CPU=$TARGET_CPU but this container runs as $(uname -m); build.sh picks the image." >&2; exit 1 ;;
esac

WORK=/work
SCRATCH="$WORK/build-scratch"
SRC="$SCRATCH/skia"
OUTDIR_REL="out/$RID"
BUILD="$SRC/$OUTDIR_REL"
GEN="$SCRATCH/gen"
OUT="$SCRATCH/output/$RID"
STARTED_AT="$(date -u '+%Y-%m-%d %H:%M:%S UTC')"
START_SECONDS="$SECONDS"
JOBS="${JOBS:-$(nproc)}"

echo "=============================================================================="
echo " CodeBrix.GraphicsCore natives - $RID"
echo "=============================================================================="
echo " started   : $STARTED_AT"
echo " container : $(grep PRETTY_NAME /etc/os-release | first_line | cut -d= -f2- | tr -d '"')"
echo " image     : ${DERIVED_IMAGE:-unknown}"
echo " base      : ${BASE_IMAGE_REF:-unknown}"
echo " jobs      : $JOBS"
echo

# ----------------------------------------------------------------------------------------------
# 0. Prove there is no network.
# ----------------------------------------------------------------------------------------------
IFACES="$(ls /sys/class/net 2>/dev/null | tr '\n' ' ' | sed 's/ *$//')"
echo "--- network ---"
echo "  interfaces: ${IFACES:-none}"
if [ "$IFACES" = "lo" ] || [ -z "$IFACES" ]; then
    echo "  [ok] no external network interface - this build cannot reach outside the repository"
    NETWORK_PROOF="none (interfaces: ${IFACES:-none})"
else
    echo "  [warn] this container HAS a network interface ($IFACES); build.sh normally passes --network none."
    NETWORK_PROOF="WARNING: interfaces $IFACES"
fi
echo

# ----------------------------------------------------------------------------------------------
# 1. Toolchain (installed by Containerfile.<arch>; nothing is installed now).
# ----------------------------------------------------------------------------------------------
echo "--- toolchain ---"
for t in clang clang++ ld.lld llvm-ar llvm-objcopy llvm-readelf llvm-strip llvm-nm gn ninja cmake python3 patch readelf objdump; do
    command -v "$t" > /dev/null 2>&1 || { echo "ERROR: $t is missing from this image. Rebuild it: FORCE_IMAGE_REBUILD=1 ./build.sh" >&2; exit 1; }
done
cat /usr/local/share/codebrix-graphicscore-build/toolchain.txt | sed 's/^/  /'
echo

# ----------------------------------------------------------------------------------------------
# 2. The scratch copy of the Skia tree: vendored files + our patches + our codebrix/ overlay.
# ----------------------------------------------------------------------------------------------
echo "--- source ---"
[ -f "$WORK/skia/BUILD.gn" ] && [ -d "$WORK/skia/third_party/externals/dawn" ] || {
    echo "ERROR: the vendored tree $WORK/skia is missing or incomplete; it is part of the repository." >&2; exit 1; }
mkdir -p "$SCRATCH"

WEBGPU_GNI="$WORK/codebrix/webgpu/webgpu_layer.gni"
WEBGPU_EXPECTED="$WORK/codebrix/webgpu/expected-exports.txt"
if [ -f "$WEBGPU_GNI" ] && [ "${CODEBRIX_WITHOUT_WEBGPU_LAYER:-0}" != "1" ]; then
    WITH_LAYER=true
    [ -f "$WEBGPU_EXPECTED" ] || { echo "ERROR: $WEBGPU_GNI exists but $WEBGPU_EXPECTED does not." >&2; exit 1; }
    echo "  WebGPU layer: codebrix/webgpu/webgpu_layer.gni - compiled in; wgpu* exports from expected-exports.txt"
else
    WITH_LAYER=false
    WEBGPU_EXPECTED=""
    echo "  WebGPU layer: NOT present - interim build: Dawn's own dawn_proc wgpu* entry points, pointed"
    echo "                at dawn::native's proc table (codebrix/interim/codebrix_dawn_procs_init.cpp)"
fi

# The scratch tree: vendored files + patches/codebrix/ (+ the WebGPU layer's Dawn patches when the
# layer is built) + the codebrix/ overlay.
EXTRA_PATCHES=()
if [ "$WITH_LAYER" = true ] && [ -d "$WORK/codebrix/webgpu/dawn-patches" ]; then
    EXTRA_PATCHES=("$WORK/codebrix/webgpu/dawn-patches:third_party/externals/dawn")
fi
python3 -I "$WORK/codebrix/tools/prepare_source.py" "$WORK/skia" "$WORK/codebrix" "$WORK/patches/codebrix" "$SRC" "${EXTRA_PATCHES[@]}"
PATCH_NAMES="$(ls "$WORK/patches/skia" "$WORK/patches/codebrix" | grep '\.patch$' | sed 's/\.patch$//' | tr '\n' ',')"
if [ "${#EXTRA_PATCHES[@]}" -gt 0 ]; then
    PATCH_NAMES="$PATCH_NAMES$(ls "$WORK/codebrix/webgpu/dawn-patches" | grep '\.patch$' | sed 's/\.patch$/(dawn)/' | tr '\n' ',')"
fi
PATCH_NAMES="${PATCH_NAMES%,}"

python3 -I "$WORK/codebrix/tools/gen_c_api_exports.py" "$SRC" "$GEN" $WEBGPU_EXPECTED
echo

# ----------------------------------------------------------------------------------------------
# 3. GN + ninja.
# ----------------------------------------------------------------------------------------------
EXTRA_CFLAGS='"-DSKIA_C_DLL", "-DHAVE_SYSCALL_GETRANDOM", "-DXML_DEV_URANDOM", "-DSK_AVOID_SLOW_RASTER_PIPELINE_BLURS", "-DSK_ENABLE_LEGACY_SHADERCONTEXT", "-DSK_USE_SAFE_INSET_FOR_TEXTURE_SAMPLING"'
EXTRA_CFLAGS="$EXTRA_CFLAGS, \"-include\", \"$GEN/codebrix_c_api_rename.h\""
# Spectre v2 mitigation (retpolines), as SkiaSharp's own x64 Linux build compiles its native code - x64 only (an
# x86 feature). Dawn gets the same flag through patches/codebrix/0001 (build_dawn.py).
if [ "$TARGET_CPU" = x64 ]; then
    EXTRA_CFLAGS="$EXTRA_CFLAGS, \"-mretpoline\""
fi

GN_ARGS="target_os=\"linux\" target_cpu=\"$TARGET_CPU\" is_official_build=true is_debug=false
cc=\"clang\" cxx=\"clang++\" ar=\"llvm-ar\"
skia_enable_ganesh=false skia_enable_graphite=true skia_use_dawn=true
skia_use_vulkan=false skia_use_gl=false
dawn_enable_vulkan=true dawn_enable_opengles=false dawn_enable_d3d11=false dawn_enable_d3d12=false dawn_enable_metal=false
skia_use_icu=false skia_use_harfbuzz=false skia_use_partition_alloc=false
skia_use_system_expat=false skia_use_system_freetype2=false skia_use_system_libjpeg_turbo=false
skia_use_system_libpng=false skia_use_system_libwebp=false skia_use_system_zlib=false
skia_enable_skottie=true skia_use_fontconfig=true skia_use_dng_sdk=false skia_use_piex=false skia_enable_tools=false
extra_asmflags=[] extra_cflags=[ $EXTRA_CFLAGS ] extra_ldflags=[]
codebrix_gen_dir=\"$GEN\" codebrix_with_webgpu_layer=$WITH_LAYER codebrix_llvm_objcopy=\"$(command -v llvm-objcopy)\"
codebrix_patch_names=\"$PATCH_NAMES\""

echo "--- gn gen ---"
echo "$GN_ARGS" | sed 's/^/  /'
cd "$SRC"
gn gen "$OUTDIR_REL" --root="$SRC" --dotfile="$SRC/codebrix/dotfile.gn" --args="$(echo "$GN_ARGS" | tr '\n' ' ')"
echo

echo "--- ninja ---"
ninja_started="$SECONDS"
ninja -C "$OUTDIR_REL" -j "$JOBS" ${NINJA_FLAGS:-} codebrix:codebrix
echo "  ninja finished in $(( SECONDS - ninja_started ))s"
echo

# ----------------------------------------------------------------------------------------------
# 4. Collect the outputs: stripped libraries (shipped) + unstripped twins (crash triage only).
# ----------------------------------------------------------------------------------------------
rm -rf "$OUT"
mkdir -p "$OUT/unstripped"
for lib in "$SKIA_LIB_NAME" "$HB_LIB_NAME"; do
    cp "$BUILD/$lib" "$OUT/unstripped/$lib"
    llvm-strip --strip-unneeded -o "$OUT/$lib" "$BUILD/$lib"
done
cp "$GEN/expected-exports-skia.txt" "$OUT/unstripped/expected-exports-skia.txt"
cp "$BUILD/gen/codebrix/expected-exports-harfbuzz.txt" "$OUT/unstripped/expected-exports-harfbuzz.txt"
# Dawn's two GENERATED public headers (the C API this library implements, at this Dawn pin), for the
# native-module headers the main package ships under include/ (build.sh adopt copies them into
# codebrix/webgpu/include-dawn/dawn/).
mkdir -p "$OUT/include/dawn"
cp "$BUILD/gen/third_party/dawn/include/dawn/webgpu.h" "$BUILD/gen/third_party/dawn/include/dawn/dawn_version.h" "$OUT/include/dawn/"

# ----------------------------------------------------------------------------------------------
# 5. Gates.
# ----------------------------------------------------------------------------------------------
GATE_FAIL=0
GATE_LOG="$OUT/unstripped/gates.txt"
: > "$GATE_LOG"
gate() { echo "  [$1] $2" | tee -a "$GATE_LOG"; [ "$1" = ok ] || [ "$1" = SKIPPED ] || GATE_FAIL=1; }

exports_of() {  # defined dynamic symbols, version suffixes and the version-node symbols removed
    llvm-nm -D --defined-only --format=just-symbols "$1" | sed 's/@.*//' | grep -v '^CODEBRIX_' | LC_ALL=C sort -u
}

echo "--- gates ---"
# 5a. exported-symbol lists
exports_of "$OUT/$SKIA_LIB_NAME" > "$OUT/unstripped/exports-skia.txt"
exports_of "$OUT/$HB_LIB_NAME" > "$OUT/unstripped/exports-harfbuzz.txt"
SKIA_CODEBRIX_COUNT="$(grep -c '^codebrix_' "$OUT/unstripped/exports-skia.txt" || true)"
SKIA_WGPU_COUNT="$(grep -c '^wgpu' "$OUT/unstripped/exports-skia.txt" || true)"
SKIA_OTHER="$(grep -v '^codebrix_\|^wgpu' "$OUT/unstripped/exports-skia.txt" || true)"
HB_COUNT="$(wc -l < "$OUT/unstripped/exports-harfbuzz.txt")"

LC_ALL=C sort -u "$GEN/expected-exports-skia.txt" | grep '^codebrix_' > /tmp/exp-codebrix.txt
grep '^codebrix_' "$OUT/unstripped/exports-skia.txt" > /tmp/act-codebrix.txt || true
if diff /tmp/exp-codebrix.txt /tmp/act-codebrix.txt > /tmp/diff-codebrix.txt; then
    gate ok "libCodeBrixSkia codebrix_* exports == expected ($SKIA_CODEBRIX_COUNT = every SK_C_API/SK_X_API function minus gr_*)"
else
    gate FAIL "libCodeBrixSkia codebrix_* exports differ from expected (< missing, > unexpected):"
    sed 's/^/        /' /tmp/diff-codebrix.txt | head -60 | tee -a "$GATE_LOG"
fi
if [ -n "$SKIA_OTHER" ]; then
    gate FAIL "libCodeBrixSkia exports names that are neither codebrix_* nor wgpu*: $(echo "$SKIA_OTHER" | head -20 | tr '\n' ' ')"
else
    gate ok "libCodeBrixSkia exports nothing but codebrix_* and wgpu*"
fi
if [ "$WITH_LAYER" = true ]; then
    LC_ALL=C sort -u "$GEN/expected-exports-skia.txt" | grep -v '^codebrix_' > /tmp/exp-wgpu.txt || true
    grep -v '^codebrix_' "$OUT/unstripped/exports-skia.txt" > /tmp/act-wgpu.txt || true
    if diff /tmp/exp-wgpu.txt /tmp/act-wgpu.txt > /tmp/diff-wgpu.txt; then
        gate ok "libCodeBrixSkia wgpu* exports == codebrix/webgpu/expected-exports.txt ($SKIA_WGPU_COUNT)"
    else
        gate FAIL "libCodeBrixSkia wgpu* exports differ from codebrix/webgpu/expected-exports.txt (< missing, > unexpected):"
        sed 's/^/        /' /tmp/diff-wgpu.txt | head -60 | tee -a "$GATE_LOG"
    fi
else
    gate ok "libCodeBrixSkia wgpu* exports: $SKIA_WGPU_COUNT (interim: Dawn's dawn_proc entry points, no expected list)"
fi
if llvm-nm "$OUT/unstripped/$SKIA_LIB_NAME" 2>/dev/null | grep -q ' gr_'; then
    gate FAIL "libCodeBrixSkia contains Ganesh gr_* C API functions"
else
    gate ok "libCodeBrixSkia contains no Ganesh gr_* C API function"
fi
if diff <(LC_ALL=C sort -u "$OUT/unstripped/expected-exports-harfbuzz.txt") "$OUT/unstripped/exports-harfbuzz.txt" > /tmp/diff-hb.txt; then
    gate ok "libcodebrix_harfbuzz exports == expected ($HB_COUNT codebrix_hb_*, every public hb_* function renamed)"
else
    gate FAIL "libcodebrix_harfbuzz exports differ from expected:"
    sed 's/^/        /' /tmp/diff-hb.txt | head -40 | tee -a "$GATE_LOG"
fi
if grep -qv '^codebrix_hb_' "$OUT/unstripped/exports-harfbuzz.txt"; then
    gate FAIL "libcodebrix_harfbuzz exports names other than codebrix_hb_*"
else
    gate ok "libcodebrix_harfbuzz exports nothing but codebrix_hb_*"
fi

# 5b. NEEDED + glibc floor + no C++ runtime symbol versions
check_deps() {
    local lib="$1" allowed="$2" needed bad="" maxglibc cxx
    needed="$(readelf -d "$OUT/$lib" | sed -n 's/.*(NEEDED).*\[\(.*\)\].*/\1/p' | tr '\n' ' ' | sed 's/ *$//')"
    for n in $needed; do
        case " $allowed " in *" $n "*) ;; *) bad="$bad $n" ;; esac
    done
    if [ -z "$bad" ]; then gate ok "$lib NEEDED: $needed"; else gate FAIL "$lib has unexpected NEEDED:$bad (all: $needed)"; fi
    maxglibc="$(objdump -T "$OUT/$lib" | grep -o 'GLIBC_[0-9.]*' | sed 's/GLIBC_//' | sort -uV | tail -n 1)"
    if [ "$(printf '%s\n%s\n' "$maxglibc" "$GLIBC_MAX" | sort -V | tail -n 1)" = "$GLIBC_MAX" ]; then
        gate ok "$lib max GLIBC_$maxglibc (floor $GLIBC_MAX)"
    else
        gate FAIL "$lib needs GLIBC_$maxglibc > $GLIBC_MAX"
    fi
    cxx="$(objdump -T "$OUT/$lib" | { grep -o 'GLIBCXX_[0-9.]*\|CXXABI_[0-9.]*\|GCC_[0-9.]*' || true; } | sort -u | tr '\n' ' ')"
    if [ -z "$cxx" ]; then gate ok "$lib needs no libstdc++/libgcc_s symbol versions (static C++ runtime)"; else gate FAIL "$lib needs C++ runtime versions: $cxx"; fi
    eval "${3}_NEEDED=\"\$needed\"; ${3}_MAXGLIBC=\"\$maxglibc\""
}
check_deps "$SKIA_LIB_NAME" "$SKIA_ALLOWED_DEPS" SKIA
check_deps "$HB_LIB_NAME" "$HB_ALLOWED_DEPS" HB
# The native-module headers (as the package ships them under include/) compile as C and C++.
HDR_ROOT="$(mktemp -d)"
mkdir -p "$HDR_ROOT/webgpu" "$HDR_ROOT/dawn"
cp "$SRC/third_party/externals/dawn/include/webgpu/webgpu.h" "$HDR_ROOT/webgpu/"
cp "$OUT/include/dawn/webgpu.h" "$OUT/include/dawn/dawn_version.h" "$HDR_ROOT/dawn/"
cp "$WORK/codebrix/webgpu/include/wgpu.h" "$WORK/codebrix/webgpu/include/codebrix_wgpu.h" "$WORK/codebrix/webgpu/include/codebrix_wgpu_procs.h" "$HDR_ROOT/"
printf '#include <webgpu/webgpu.h>\n#include "wgpu.h"\n#include "codebrix_wgpu.h"\n#include "codebrix_wgpu_procs.h"\nint codebrix_header_check(void) { return (int)sizeof(WGPUCodebrixProcTable); }\n' > "$HDR_ROOT/check.c"
if clang -std=c11 -fsyntax-only -Werror -I"$HDR_ROOT" "$HDR_ROOT/check.c" 2>/tmp/hdr-c.txt && \
   clang++ -std=c++17 -x c++ -fsyntax-only -Werror -I"$HDR_ROOT" "$HDR_ROOT/check.c" 2>/tmp/hdr-cxx.txt; then
    gate ok "native-module headers (webgpu.h, wgpu.h, codebrix_wgpu.h, codebrix_wgpu_procs.h) compile as C11 and C++17"
else
    gate FAIL "native-module headers do not compile: $(head -5 /tmp/hdr-c.txt /tmp/hdr-cxx.txt | tr '\n' ' ')"
fi
rm -rf "$HDR_ROOT"

if grep -q '^TINT_BUILD_SPV_READER:[A-Z]*=OFF$' "$BUILD/cmake_dawn/CMakeCache.txt" 2>/dev/null; then gate ok "Dawn configured without the SPIR-V reader (cmake_dawn/CMakeCache.txt)"; else gate FAIL "Dawn's CMakeCache.txt does not have TINT_BUILD_SPV_READER=OFF (patches/codebrix/0016)"; fi
if readelf -d "$OUT/$SKIA_LIB_NAME" | grep -q 'libvulkan'; then gate FAIL "libCodeBrixSkia links libvulkan"; else gate ok "libCodeBrixSkia does not link libvulkan (Dawn loads it at run time)"; fi
if readelf -d "$OUT/$SKIA_LIB_NAME" | grep -q 'SYMBOLIC'; then gate ok "libCodeBrixSkia is linked -Bsymbolic"; else gate FAIL "libCodeBrixSkia lacks DT_SYMBOLIC / -Bsymbolic"; fi

# 5c. every native function the C# imports (EntryPoint = "..." in
#     src/CodeBrix.GraphicsCore.Desktop, mounted read-only at /csharp by build.sh) is exported by the
#     library it is imported from - a missing one would be an EntryPointNotFoundException at run time.
#     No import found at all is a failure: the declarations have moved, and nothing was checked.
if [ -d /csharp ]; then
    (grep -rhoE 'EntryPoint *= *"[A-Za-z0-9_]+"' --include='*.cs' /csharp || true) | sed -E 's/.*"(.*)"/\1/' | LC_ALL=C sort -u > "$OUT/unstripped/csharp-entry-points.txt"
    CS_HB="$(grep -c '^codebrix_hb_' "$OUT/unstripped/csharp-entry-points.txt" || true)"
    CS_SK="$(grep '^codebrix_' "$OUT/unstripped/csharp-entry-points.txt" | grep -vc '^codebrix_hb_' || true)"
    CS_WG="$(grep -c '^wgpu' "$OUT/unstripped/csharp-entry-points.txt" || true)"
    grep '^codebrix_hb_' "$OUT/unstripped/csharp-entry-points.txt" | LC_ALL=C comm -23 - "$OUT/unstripped/exports-harfbuzz.txt" > /tmp/cs-missing-hb.txt || true
    grep -v '^codebrix_hb_' "$OUT/unstripped/csharp-entry-points.txt" | LC_ALL=C comm -23 - "$OUT/unstripped/exports-skia.txt" > /tmp/cs-missing-sk.txt || true
    if [ "$CS_HB" -eq 0 ]; then
        gate FAIL "no codebrix_hb_* import found in the C# mounted at /csharp (see build.sh)"
    elif [ -s /tmp/cs-missing-hb.txt ]; then
        gate FAIL "C# imports $(wc -l < /tmp/cs-missing-hb.txt) codebrix_hb_* functions libcodebrix_harfbuzz does not export: $(head -20 /tmp/cs-missing-hb.txt | tr '\n' ' ')"
    else
        gate ok "every one of the C#'s $CS_HB codebrix_hb_* imports is exported by libcodebrix_harfbuzz"
    fi
    if [ "$CS_SK" -eq 0 ] || [ "$CS_WG" -eq 0 ]; then
        gate FAIL "$CS_SK codebrix_* and $CS_WG wgpu* imports found in the C# mounted at /csharp (see build.sh)"
    elif [ -s /tmp/cs-missing-sk.txt ]; then
        if [ "$WITH_LAYER" != true ] && ! grep -qv '^wgpu' /tmp/cs-missing-sk.txt; then
            gate ok "every one of the C#'s $CS_SK codebrix_* imports is exported by libCodeBrixSkia ($(wc -l < /tmp/cs-missing-sk.txt) of $CS_WG wgpu* imports missing - interim build without the WebGPU layer)"
        else
            gate FAIL "C# imports $(wc -l < /tmp/cs-missing-sk.txt) functions libCodeBrixSkia does not export: $(head -30 /tmp/cs-missing-sk.txt | tr '\n' ' ')"
        fi
    else
        gate ok "every one of the C#'s $CS_SK codebrix_* + $CS_WG wgpu* imports is exported by libCodeBrixSkia"
    fi
    # Exported but not imported (informational: the C API surface the C# does not use).
    UNUSED_SK="$(grep '^codebrix_' "$OUT/unstripped/exports-skia.txt" | LC_ALL=C comm -23 - "$OUT/unstripped/csharp-entry-points.txt" | wc -l)"
    UNUSED_HB="$(LC_ALL=C comm -23 "$OUT/unstripped/exports-harfbuzz.txt" "$OUT/unstripped/csharp-entry-points.txt" | wc -l)"
    echo "  [info] exported but not imported by the C#: $UNUSED_SK codebrix_* (libCodeBrixSkia), $UNUSED_HB codebrix_hb_* (libcodebrix_harfbuzz)" | tee -a "$GATE_LOG"
else
    gate SKIPPED "C# import check: src/CodeBrix.GraphicsCore.Desktop not mounted at /csharp (see build.sh)"
fi

# 5d. coexistence with the real SkiaSharp natives in one process
if [ -f /skiasharp/libSkiaSharp.so ] && [ -f /skiasharp/libHarfBuzzSharp.so ]; then
    clang -O1 -o /tmp/coexistence-check "$WORK/linux/coexistence-check.c" -ldl
    if /tmp/coexistence-check /skiasharp/libSkiaSharp.so /skiasharp/libHarfBuzzSharp.so "$OUT/$SKIA_LIB_NAME" "$OUT/$HB_LIB_NAME" > /tmp/coexist.txt 2>&1; then
        sed 's/^/    /' /tmp/coexist.txt | tee -a "$GATE_LOG"
        gate ok "coexistence with SkiaSharp ${SKIASHARP_VERSION:-?} / HarfBuzzSharp ${HARFBUZZSHARP_VERSION:-?} natives in one process"
    else
        sed 's/^/    /' /tmp/coexist.txt | tee -a "$GATE_LOG"
        gate FAIL "coexistence with SkiaSharp natives"
    fi
else
    gate SKIPPED "coexistence: no SkiaSharp natives mounted at /skiasharp (see build.sh)"
fi
echo

# ----------------------------------------------------------------------------------------------
# 6. BUILD-INFO.txt
# ----------------------------------------------------------------------------------------------
{
    echo "CodeBrix.GraphicsCore natives - $RID - BUILD-INFO"
    echo "built      : $STARTED_AT ($(( SECONDS - START_SECONDS ))s)"
    echo "image      : ${DERIVED_IMAGE:-unknown}"
    echo "base       : ${BASE_IMAGE_REF:-unknown}"
    echo "network    : $NETWORK_PROOF"
    echo "webgpu     : $( [ "$WITH_LAYER" = true ] && echo "codebrix/webgpu layer compiled in" || echo "INTERIM - no WebGPU layer; Dawn dawn_proc entry points" )"
    echo
    echo "toolchain:"; sed 's/^/  /' /usr/local/share/codebrix-graphicscore-build/toolchain.txt
    echo "packages:"; sed 's/^/  /' /usr/local/share/codebrix-graphicscore-build/packages.txt
    echo
    echo "sources (vendor-pins.txt):"; grep -vE '^\s*(#|$)' "$WORK/vendor-pins.txt" | awk '{printf "  %-48s %s\n", $1, $3}'
    echo "patches/skia:"; ls "$WORK/patches/skia" | sed 's/^/  /'
    echo "patches/codebrix:"; ls "$WORK/patches/codebrix" | grep '\.patch$' | sed 's/^/  /'
    echo
    echo "gn args:"; echo "$GN_ARGS" | sed 's/^/  /'
    echo
    for lib in "$SKIA_LIB_NAME" "$HB_LIB_NAME"; do
        echo "$lib: $(stat -c %s "$OUT/$lib") bytes, sha256 $(sha256sum "$OUT/$lib" | cut -d' ' -f1)"
        echo "  unstripped: $(stat -c %s "$OUT/unstripped/$lib") bytes, sha256 $(sha256sum "$OUT/unstripped/$lib" | cut -d' ' -f1)"
        echo "  soname: $(readelf -d "$OUT/$lib" | sed -n 's/.*(SONAME).*\[\(.*\)\].*/\1/p')"
    done
    echo "  libCodeBrixSkia NEEDED: $SKIA_NEEDED ; max GLIBC_$SKIA_MAXGLIBC"
    echo "  libcodebrix_harfbuzz NEEDED: $HB_NEEDED ; max GLIBC_$HB_MAXGLIBC"
    echo "  exports: libCodeBrixSkia $SKIA_CODEBRIX_COUNT codebrix_* + $SKIA_WGPU_COUNT wgpu*; libcodebrix_harfbuzz $HB_COUNT codebrix_hb_*"
    echo
    echo "gates:"; cat "$GATE_LOG"
} > "$OUT/BUILD-INFO.txt"

echo "  outputs in build-scratch/output/$RID/ ($(( SECONDS - START_SECONDS ))s total)"
if [ "$GATE_FAIL" != 0 ]; then
    echo "GATES FAILED - see $OUT/unstripped/gates.txt" >&2
    exit 1
fi
echo "ALL GATES PASSED"
