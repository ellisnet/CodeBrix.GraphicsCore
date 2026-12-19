#!/usr/bin/env bash
# ==============================================================================================
# revendor.sh - re-create skia/ (and every tree under skia/third_party/externals/) from upstream
# ==============================================================================================
#
#   ./revendor.sh            replace skia/ with fresh copies of every tree in vendor-pins.txt
#
# The ONLY script in this folder that uses the network. It fetches each tree at the exact commit
# vendor-pins.txt names (a shallow fetch into a cache repository outside this repository), exports
# it with `git archive`, drops the folders that are not needed to build the native libraries
# (tests, test data, documentation, web/JS/Java bindings, benchmarks), applies patches/skia/ to
# the Skia tree, and removes the upstream .gitignore / .gitattributes files so this repository
# tracks every vendored file byte for byte (the repository's own .gitattributes keeps them
# unconverted).
#
# Options (environment variables):
#   VENDOR_CACHE=<dir>   the cache repository (default: ~/.cache/codebrix-graphicscore-vendor.git)
#
# After running it: rebuild the natives (linux/build.sh), run the gates, and update
# UPSTREAM.txt and THIRD-PARTY-NOTICES.txt for any pin that changed.
# ==============================================================================================
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
pins="$here/vendor-pins.txt"
dest_root="$here/skia"
cache="${VENDOR_CACHE:-${XDG_CACHE_HOME:-$HOME/.cache}/codebrix-graphicscore-vendor.git}"

[ -d "$cache" ] || git init -q --bare "$cache"

# Folders (relative to each tree's root) that are not part of what the native build compiles.
excludes_for() {
    case "$1" in
        .) echo "site docs resources gm bench tests fuzz infra demos.skia.org experimental example \
                 modules/canvaskit platform_tools/android/apps platform_tools/debugging \
                 tools/perf-canvaskit-puppeteer tools/run-wasm-gm-tests tools/skottie-wasm-perf \
                 tools/lottiecap tools/lottie-web-perf tools/skp tools/calmbench specs" ;;
        third_party/externals/dawn) echo "test docs webgpu-cts third_party/gn/webgpu-cts tools/android \
                 src/dawn/node .github" ;;
        third_party/externals/spirv-tools) echo "test kokoro android_test utils/vscode" ;;
        third_party/externals/vulkan-headers) echo "registry tests" ;;
        third_party/externals/vulkan-utility-libraries) echo "tests scripts" ;;
        third_party/externals/harfbuzz) echo "test perf docs" ;;
        third_party/externals/expat) echo "testdata expat/tests expat/fuzz expat/doc .ci .github" ;;
        third_party/externals/brotli) echo "tests research java js csharp go python docs fetch-spec scripts" ;;
        third_party/externals/libjpeg-turbo) echo "testimages java doc fuzz" ;;
        third_party/externals/libpng) echo "contrib/testpngs contrib/pngsuite tests" ;;
        third_party/externals/libwebp) echo "webp_js examples doc tests swig" ;;
        third_party/externals/freetype) echo "docs tests" ;;
        third_party/externals/abseil-cpp) echo "ci" ;;
        *) echo "" ;;
    esac
}

# Files to keep even though their folder is excluded above: licence texts that live in a
# documentation folder and must ship with the binaries (LICENSE-CodeBrixSkia.txt quotes them).
keeps_for() {
    case "$1" in
        third_party/externals/freetype) echo "docs/FTL.TXT" ;;
        *) echo "" ;;
    esac
}

rm -rf "$dest_root"
mkdir -p "$dest_root"

grep -vE '^\s*(#|$)' "$pins" | while read -r dest url commit; do
    echo "=== $dest  @ $commit"
    if ! git -C "$cache" cat-file -e "$commit^{commit}" 2>/dev/null; then
        git -C "$cache" fetch -q --depth 1 "$url" "$commit"
    fi
    target="$dest_root/$dest"
    mkdir -p "$target"
    tar_excludes=()
    for x in $(excludes_for "$dest"); do tar_excludes+=("--exclude=$x"); done
    git -C "$cache" archive --format=tar "$commit" | tar -x -C "$target" --anchored "${tar_excludes[@]}"
    keeps="$(keeps_for "$dest")"
    if [ -n "$keeps" ]; then
        # shellcheck disable=SC2086
        git -C "$cache" archive --format=tar "$commit" $keeps | tar -x -C "$target"
    fi
done

echo "=== applying patches/skia/"
repo_root="$(cd "$here/.." && pwd)"
for p in "$here"/patches/skia/*.patch; do
    # The vendored Skia tree carries no tests/; the parts of each patch under tests/ are skipped.
    git -C "$repo_root" apply -p1 --directory=graphicscore-native-tools/skia \
        --exclude='graphicscore-native-tools/skia/tests/*' --whitespace=nowarn "$p"
    echo "    applied $(basename "$p")"
done

echo "=== removing upstream .gitignore / .gitattributes files"
find "$dest_root" \( -name .gitignore -o -name .gitattributes \) -type f -print -delete | sed 's|^|    |' | head -50

echo "=== done: $(find "$dest_root" -type f | wc -l) files, $(du -sh "$dest_root" | cut -f1)"
