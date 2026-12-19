// The exported wgpu* functions that pass straight through to Dawn's native proc table: every Dawn C entry point
// except the ones wrappers.cpp implements (generated list, see tools/generate_forwarders.py).

#include "layer.h"

using codebrix::webgpu::Procs;

extern "C" {

#include "../generated/dawn_forwarders.inc"

}  // extern "C"
