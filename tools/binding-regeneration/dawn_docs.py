#!/usr/bin/env python3
# Rewrites the doc text of trimmed codebrix.yml / wgpu.yml items whose behaviour differs on Dawn (the
# CodeBrix.GraphicsCore engine). Usage: python3 -I dawn_docs.py <specs folder>  (after trim_specs.py)
import sys

def block(text, indent):
    pad = ' ' * indent
    return ''.join(pad + line + '\n' if line else '\n' for line in text.strip('\n').split('\n'))

def doc_of(s, anchor, indent, new):
    """Replaces the `doc: |` block that follows `anchor` (a unique line) with `new`."""
    i = s.index(anchor)
    d = s.index('doc: |\n', i) + len('doc: |\n')
    pad = ' ' * indent
    e = d
    lines = s[d:].split('\n')
    n = 0
    for line in lines:
        if line.strip() == '' or line.startswith(pad):
            n += len(line) + 1
            continue
        break
    # keep trailing blank lines
    body = s[d:d + n]
    stripped = body.rstrip('\n')
    tail = body[len(stripped):]
    tail = tail[1:] if tail.startswith('\n') else tail
    return s[:d] + block(new, indent) + tail + s[d + n:]

C = {
 ('  - name: codebrix_build_info\n', 6): """What this native library was built from. Every string is static and valid for the life of the
process; never free them. Filled by @ref wgpuCodebrixGetBuildInfo.""",
 ('      - name: wgpu_native_version\n', 10): """The WebGPU implementation compiled in: "Dawn " followed by the Dawn commit.""",
 ('      - name: wgpu_core_version\n', 10): """The renderer it is built with: "Skia m" followed by the Skia milestone and commit.""",
 ('      - name: backends\n', 10): """Comma-separated backends compiled in (e.g. "vulkan" on Linux).""",
 ('      - name: target_triple\n', 10): """The target the library was built for (e.g. "x86_64-unknown-linux-gnu").""",
 ('      - name: profile\n', 10): """The build profile ("release" or "debug").""",
 ('      - name: patches\n', 10): """The native fix set: comma-separated names (file names without `.patch`, in apply order) of the
CodeBrix patches applied to the vendored sources this library was built from; empty when none. Two
libraries with the same contract version and function-table hash but different `patches` behave
differently; compare this string, never the export set, to tell a fixed native from an old one.""",
 ('  - name: codebrix_vulkan_device_info\n', 6): """The Vulkan objects behind a device. All handles are the raw `VkInstance`, `VkPhysicalDevice`,
`VkDevice` and `VkQueue` values; they stay owned by Dawn and are valid while the device is alive.
Filled by @ref wgpuCodebrixDeviceGetVulkanInfo.""",
 ('      - name: queue\n        doc: |\n          `VkQueue` - the queue wgpu submits to.', 10): """`VkQueue` - the queue Dawn submits to.""",
 ('      - name: instance_api_version\n', 10): """The Vulkan API version the instance supports (`vkEnumerateInstanceVersion`, `VK_MAKE_API_VERSION`
packed). Device-level functionality is limited to the lower of this and the physical device's
`apiVersion`.""",
 ('      - name: get_instance_proc_addr\n', 10): """The `vkGetInstanceProcAddr` entry point Dawn loaded Vulkan through, as a plain function pointer.""",
 ('      - name: enabled_instance_extensions\n', 10): """The instance extension names the device's instance enabled. Not reported by this engine: the
count is 0 and the pointer NULL.""",
 ('      - name: enabled_device_extensions\n', 10): """The device extension names the device enabled. Not reported by this engine: the count is 0 and
the pointer NULL.""",
 ('  - name: codebrix_vulkan_texture_info\n', 6): """The Vulkan image behind a texture. Filled by @ref wgpuCodebrixTextureGetVulkanInfo.""",
 ('          `VkImage`. Owned by wgpu; valid while the texture is alive.', None): None,
 ('  - name: codebrix_downlevel_capabilities\n', 6): """What an adapter can do compared with the WebGPU baseline. A Dawn adapter at the core feature level
offers the complete baseline; a compatibility-mode adapter lacks the capabilities compatibility mode
removes. The WebGPU features and limits are NOT repeated here: use `wgpuAdapterGetFeatures`,
`wgpuAdapterHasFeature` and `wgpuAdapterGetLimits` for those. Filled by
@ref wgpuCodebrixAdapterGetDownlevelCapabilities.""",
 ('  - name: codebrix_texture_format_features\n', 6): """What an adapter allows for one texture format: the WebGPU format capability tables, widened by
the optional features the adapter has (for example `float32-filterable`, `rg11b10ufloat-renderable`,
`bgra8unorm-storage` and the texture-formats tiers). Filled by
@ref wgpuCodebrixAdapterGetTextureFormatFeatures.""",
 ('  - name: codebrix_fault_callbacks\n', 6): """One fault listener for @ref wgpuCodebrixDeviceAddFaultListener: the standard webgpu.h callback
types, each with its own two userdata pointers. Either callback may be NULL. `nextInChain` and the
device-lost `mode` are ignored: listeners run where the device's own callbacks run - keep them small
and NEVER call webgpu.h functions on that device (or add/remove listeners) from inside them; defer
GPU work.""",
 ('  - name: codebrix_device_get_backend\n', 6): """The backend the device runs on. The same value `wgpuDeviceGetAdapterInfo` reports, without
needing the adapter info.""",
 ('  - name: codebrix_texture_get_vulkan_info\n', 6): """Fills @ref WGPUCodebrixVulkanTextureInfo for a texture on the Vulkan backend. Needs Dawn's texture
image accessor in the library (see @ref wgpuCodebrixGetProcStatus): without it the call fails.""",
 ('  - name: codebrix_device_create_texture_from_vulkan_image\n', 6): """Would wrap an application-owned `VkImage` as a texture. Dawn imports Vulkan memory only through
shared texture memory (file descriptors), never a bare `VkImage`, so with this engine the call always
fails: it returns NULL. Kept so that code written for the call compiles.""",
 ('  - name: codebrix_device_create_texture_from_d3d12_resource\n', 6): """Would wrap an application-owned `ID3D12Resource` as a texture. Not available with this engine on
any platform it is built for: always returns NULL.""",
 ('  - name: codebrix_device_create_texture_from_metal_texture\n', 6): """Would wrap an application-owned `id<MTLTexture>` as a texture. Not available with this engine on any
platform it is built for: always returns NULL.""",
 ('  - name: codebrix_command_encoder_transition_texture\n', 6): """Declares that the whole texture is to be in `state` from here on. Dawn tracks texture states and
records every layout transition itself, so the call only checks its arguments and records nothing.
Kept so that code written for engines that need explicit transitions runs unchanged.""",
 ('  - name: codebrix_get_proc_status\n', 6): """What this library knows about one exported function: the function at `ordinal` in the function
table (`WGPUCodebrixProcTable`; the ordinal is the entry's index, valid for the
`WGPU_CODEBRIX_PROC_TABLE_SIGNATURE_HASH` of this library). Answered by the LOADED library from a
table built with it, so a module asks the binary it runs on, not the header it was built with.""",
 ('  - name: codebrix_device_poll\n', 6): """Polls or waits for the device's queue WITHOUT ever ending the process. Callbacks of finished work
(buffer maps, submitted-work-done) run during the call, whatever the result: the call ticks the device
and processes the events of its instance. Every failure comes back as a @ref WGPUCodebrixPollResult;
nothing is reported through the device's error callbacks.""",
 ('  - name: codebrix_device_add_fault_listener\n', 6): """Adds a fault listener to a device (the native half of a host-owned fault dispatcher): its
callbacks run AFTER the device's own uncaptured-error / device-lost callbacks, which keep working
unchanged - a listener never replaces or silences them. Only a device created through
`wgpuAdapterRequestDevice` of this library can have listeners. The listener lives until removed or
until the device is lost or destroyed.""",
 ('  - name: codebrix_set_metal_precise_math\n', 6): """Would opt the process in to IEEE floating point for every shader the Metal backend compiles. Dawn has
no such switch: with this engine the call always returns `WGPUStatus_Error` and changes nothing. Kept
so that code written for the call compiles.""",
}

W = {
 ('  - name: queue_get_timestamp_period\n', 6): """Returns the number of nanoseconds per timestamp-query tick: always 1.0 with this engine, which
resolves timestamp queries to nanoseconds.""",
 ('  - name: get_version\n', 6): """Returns the Skia milestone this library is built from, packed as wgpu-native packs its version
(one byte per part, most significant first): 0x9F000000 is milestone 159.""",
 ('  - name: device_start_graphics_debugger_capture\n', 6): """Would start a graphics-debugger capture. Not available with this engine: returns false and does
nothing.""",
 ('  - name: device_stop_graphics_debugger_capture\n', 6): """Would stop a graphics-debugger capture. Not available with this engine: does nothing.""",
}

def run(path, table):
    s = open(path, encoding='utf-8').read()
    for (anchor, indent), new in table.items():
        if indent is None:
            continue
        if anchor not in s:
            raise SystemExit('anchor not found in ' + path + ': ' + anchor)
        s = doc_of(s, anchor, indent, new)
    open(path, 'w', encoding='utf-8').write(s)

folder = sys.argv[1]
s = open(folder + '/codebrix.yml', encoding='utf-8').read()
s = s.replace('`VkImage`. Owned by wgpu; valid while the texture is alive.', '`VkImage`. Owned by Dawn; valid while the texture is alive.')
open(folder + '/codebrix.yml', 'w', encoding='utf-8').write(s)
run(folder + '/codebrix.yml', C)
run(folder + '/wgpu.yml', W)
