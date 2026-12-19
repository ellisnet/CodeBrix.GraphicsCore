// Interim only - compiled into libCodeBrixSkia.so while the WebGPU layer
// (graphicscore-native-tools/codebrix/webgpu/, webgpu_layer.gni) does not exist yet.
//
// Without the layer, the exported wgpu* functions are Dawn's own dawn_proc entry points, which
// call through a process-wide proc table that starts out empty. This points that table at
// dawn::native's implementation when the library is loaded, so Skia's Graphite/Dawn backend and
// any wgpu* caller work. Once the layer exists it forwards to dawn::native::GetProcs() itself
// and this file is not compiled.

#include "dawn/dawn_proc.h"
#include "dawn/native/DawnNative.h"

namespace {

struct CodeBrixDawnProcsInit {
    CodeBrixDawnProcsInit() {
        static const DawnProcTable procs = dawn::native::GetProcs();
        dawnProcSetProcs(&procs);
    }
};

CodeBrixDawnProcsInit gCodeBrixDawnProcsInit;

}  // namespace
