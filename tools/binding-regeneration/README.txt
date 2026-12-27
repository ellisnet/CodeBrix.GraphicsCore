tools/binding-regeneration/ - regenerating the WebGPU binding
=============================================================

The generated parts of the WebGPU binding come from CodeBrix.WebGpu's binding
generator and specifications, trimmed to this library's API (the features
Dawn lacks are removed). These scripts reproduce them; nothing here ships.

  regenerate.sh <CodeBrix.WebGpu checkout or git URL> [<target repository>]

It clones CodeBrix.WebGpu into a temporary folder (the checkout itself is
never changed), trims the specifications there, runs the generator, and
writes into the target repository (default: this one):

  src/CodeBrix.GraphicsCore/WebGpu/Native/Generated/*.g.cs
  src/CodeBrix.GraphicsCore.Desktop/WebGpu/Native/Generated/DesktopFunctions.g.cs
  src/CodeBrix.GraphicsCore.Android/WebGpu/Generated/*.g.cs
  graphicscore-native-tools/codebrix/webgpu/include/codebrix_wgpu_procs.h
  graphicscore-native-tools/codebrix/webgpu/generated/proc_status.inc,
      struct_layouts.inc, binding-exports.txt
  graphicscore-native-tools/codebrix/webgpu/expected-exports.txt

Pass a scratch copy of this repository as the target to compare without
changing anything: on an unchanged API the output is identical to the
committed files.

The scripts, in the order regenerate.sh runs them:

  trim_specs.py            removes every wgpu.yml / codebrix.yml item for a
                           feature Dawn lacks; sets the contract version (5)
  dawn_docs.py             rewrites the doc text of items that behave
                           differently on Dawn
  proc-table-notes.txt     the function-table notes (Dawn statuses), copied
                           over the generator's own
  trim_codebrix_header.py  trims CodeBrix.WebGpu's codebrix_wgpu.h to the
                           same contract, in the temporary clone only (the
                           generator checks the header against codebrix.yml)
  port_generated.py        copies the generated C# in: namespace, library
                           name, the two multi-draw export names, doc fixes
  ../native-layer/native_layer.py
                           splits the native declarations of Functions.g.cs
                           into three parts: forwarders (Functions.g.cs), the
                           abstract class of operations (NativeFunctions.g.cs)
                           and the declarations with their overrides
                           (DesktopFunctions.g.cs in CodeBrix.GraphicsCore.
                           Desktop). MAINTAINER-README.txt, THE PLATFORM
                           LAYER, describes the form
  ../native-layer/android_webgpu.py
                           writes the Android library's overrides from them;
                           MAINTAINER-README, THE ANDROID LIBRARY
  port_native_tables.py    writes the native layer's tables and header

This repository's graphicscore-native-tools/codebrix/webgpu/include/
codebrix_wgpu.h is HAND-WRITTEN (as in CodeBrix.WebGpu): keep it in step with
codebrix.yml by hand.

After a regeneration: rebuild the natives (graphicscore-native-tools/linux/
build.sh, then build.sh adopt) and run the tests - the WebGpu tests check that
the C# and the native layer's tables agree, and NativeBackendTests that every
operation has its desktop override and its export.

Needs git, python3 and the .NET SDK (the generator restores its NuGet packages
from nuget.org).
