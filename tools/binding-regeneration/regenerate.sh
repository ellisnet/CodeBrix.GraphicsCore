#!/usr/bin/env bash
# ==============================================================================================
# regenerate.sh - regenerate the WebGPU binding of CodeBrix.GraphicsCore from CodeBrix.WebGpu's
# binding generator and specifications, trimmed to this library's API (Dawn)
# ==============================================================================================
#
#   tools/binding-regeneration/regenerate.sh <CodeBrix.WebGpu repository> [<target repository>]
#
#   <CodeBrix.WebGpu repository>  a checkout (or git URL) of CodeBrix.WebGpu - it holds the binding
#                                 generator (tools/CodeBrix.WebGpu.BindingGenerator) and the
#                                 specifications (wgpu-native-tools/specs/, webgpu-headers' webgpu.yml)
#   <target repository>           where to write (default: this repository). Pass a scratch copy of
#                                 this repository to compare without changing anything.
#
# The CodeBrix.WebGpu checkout is never changed: it is cloned into a scratch folder, and there
#   1. trim_specs.py              removes every spec item for a feature Dawn lacks;
#   2. dawn_docs.py               rewrites the doc text of items that behave differently on Dawn;
#   3. proc-table-notes.txt       replaces the function-table notes (Dawn statuses);
#   4. trim_codebrix_header.py    trims CodeBrix.WebGpu's codebrix_wgpu.h to the same contract (API version 5),
#                                 in the scratch clone only, because the generator checks the header against
#                                 codebrix.yml. This repository's own codebrix_wgpu.h
#                                 (graphicscore-native-tools/codebrix/webgpu/include/) is HAND-WRITTEN, as in
#                                 CodeBrix.WebGpu: keep it in step with codebrix.yml by hand;
#   5. the generator runs (--write);
#   6. port_generated.py          copies the C# into src/CodeBrix.GraphicsCore/WebGpu/Native/Generated/
#                                 (namespace, library name, the MultiDraw export names);
#   7. ../native-layer/native_layer.py  splits the declarations in Functions.g.cs into forwarders, the abstract
#                                 class (NativeFunctions.g.cs) and the desktop library's declarations and overrides
#                                 (src/CodeBrix.GraphicsCore.Desktop/WebGpu/Native/Generated/DesktopFunctions.g.cs);
#      ../native-layer/android_webgpu.py  writes the Android library's overrides
#                                 (src/CodeBrix.GraphicsCore.Android/WebGpu/Generated/);
#   8. port_native_tables.py      writes the layer's include/codebrix_wgpu_procs.h,
#                                 generated/proc_status.inc, generated/struct_layouts.inc and the
#                                 binding part of expected-exports.txt;
#   9. graphicscore-native-tools/codebrix/webgpu/tools/make_expected_exports.py completes the
#      export list.
# Then rebuild the natives (graphicscore-native-tools/linux/build.sh) and run the tests: the WebGpu
# tests check that the C# and the layer's tables agree.
#
# Needs: git, python3, the .NET SDK (the generator's NuGet packages are restored from nuget.org).
# ==============================================================================================
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
webgpu="${1:?usage: regenerate.sh <CodeBrix.WebGpu repository> [<target repository>]}"
target="$(cd "${2:-$here/../..}" && pwd)"
scratch="$(mktemp -d "${TMPDIR:-/tmp}/codebrix-binding-regeneration.XXXXXX")"
trap 'rm -rf "$scratch"' EXIT

echo "=== cloning $webgpu into $scratch/webgpu"
git clone -q "$webgpu" "$scratch/webgpu"
gen="$scratch/webgpu"
specs="$gen/wgpu-native-tools/specs"

echo "=== trimming the specifications"
python3 -I "$here/trim_specs.py" "$specs"
python3 -I "$here/dawn_docs.py" "$specs"
cp "$here/proc-table-notes.txt" "$specs/proc-table-notes.txt"
header="$gen/wgpu-native-tools/codebrix-wgpu/include/codebrix_wgpu.h"
python3 -I "$here/trim_codebrix_header.py" "$header" "$scratch/codebrix_wgpu.h"
cp "$scratch/codebrix_wgpu.h" "$header"

echo "=== running the binding generator"
dotnet run --project "$gen/tools/CodeBrix.WebGpu.BindingGenerator" -c Release -- --write --repo "$gen"

echo "=== porting the output into $target"
python3 -I "$here/port_generated.py" "$gen" "$target"
python3 -I "$here/../native-layer/native_layer.py" split "$target"
python3 -I "$here/../native-layer/android_webgpu.py" split "$target"
python3 -I "$here/port_native_tables.py" "$gen" "$target"
python3 -I "$target/graphicscore-native-tools/codebrix/webgpu/tools/make_expected_exports.py"

echo "=== done; rebuild the natives and run the tests"
