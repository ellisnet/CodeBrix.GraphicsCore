using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Every function the CodeBrixSkia native library exports, one method per C function,
/// named as the C function without its <c>wgpu</c> prefix. All parameters are blittable and passed
/// exactly as the C declaration passes them; nothing is marshalled.
/// </summary>
public static unsafe partial class WebGpu
{
    /// <summary>
    /// Adds one reference to the <see cref="Adapter" /> (<c>wgpuAdapterAddRef</c>).
    /// </summary>
    /// <param name="adapter">The object.</param>
    public static void AdapterAddRef(Adapter adapter) =>
        Backend.AdapterAddRef(adapter);

    /// <summary>
    /// Get the list of <see cref="FeatureName" /> values supported by the adapter.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="features">The <c>features</c> argument.</param>
    public static void AdapterGetFeatures(Adapter adapter, SupportedFeatures* features) =>
        Backend.AdapterGetFeatures(adapter, features);

    /// <summary>
    /// Calls <c>wgpuAdapterGetInfo</c>.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="info">The <c>info</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    public static Status AdapterGetInfo(Adapter adapter, AdapterInfo* info) =>
        Backend.AdapterGetInfo(adapter, info);

    /// <summary>
    /// Calls <c>wgpuAdapterGetLimits</c>.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="limits">The <c>limits</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    public static Status AdapterGetLimits(Adapter adapter, Limits* limits) =>
        Backend.AdapterGetLimits(adapter, limits);

    /// <summary>
    /// Calls <c>wgpuAdapterHasFeature</c>.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="feature">The <c>feature</c> argument.</param>
    /// <returns>The value <c>wgpuAdapterHasFeature</c> returns.</returns>
    public static uint AdapterHasFeature(Adapter adapter, FeatureName feature) =>
        Backend.AdapterHasFeature(adapter, feature);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="adapterInfo">The struct whose API-allocated members are freed.</param>
    public static void AdapterInfoFreeMembers(AdapterInfo adapterInfo) =>
        Backend.AdapterInfoFreeMembers(adapterInfo);

    /// <summary>
    /// Releases one reference to the <see cref="Adapter" />; the object is destroyed when its last reference is released (<c>wgpuAdapterRelease</c>).
    /// </summary>
    /// <param name="adapter">The object.</param>
    public static void AdapterRelease(Adapter adapter) =>
        Backend.AdapterRelease(adapter);

    /// <summary>
    /// Calls <c>wgpuAdapterRequestDevice</c>.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    public static Future AdapterRequestDevice(Adapter adapter, DeviceDescriptor* descriptor, RequestDeviceCallbackInfo callbackInfo) =>
        Backend.AdapterRequestDevice(adapter, descriptor, callbackInfo);

    /// <summary>
    /// Adds one reference to the <see cref="BindGroup" /> (<c>wgpuBindGroupAddRef</c>).
    /// </summary>
    /// <param name="bindGroup">The object.</param>
    public static void BindGroupAddRef(BindGroup bindGroup) =>
        Backend.BindGroupAddRef(bindGroup);

    /// <summary>
    /// Adds one reference to the <see cref="BindGroupLayout" /> (<c>wgpuBindGroupLayoutAddRef</c>).
    /// </summary>
    /// <param name="bindGroupLayout">The object.</param>
    public static void BindGroupLayoutAddRef(BindGroupLayout bindGroupLayout) =>
        Backend.BindGroupLayoutAddRef(bindGroupLayout);

    /// <summary>
    /// Releases one reference to the <see cref="BindGroupLayout" />; the object is destroyed when its last reference is released (<c>wgpuBindGroupLayoutRelease</c>).
    /// </summary>
    /// <param name="bindGroupLayout">The object.</param>
    public static void BindGroupLayoutRelease(BindGroupLayout bindGroupLayout) =>
        Backend.BindGroupLayoutRelease(bindGroupLayout);

    /// <summary>
    /// Calls <c>wgpuBindGroupLayoutSetLabel</c>.
    /// </summary>
    /// <param name="bindGroupLayout">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void BindGroupLayoutSetLabel(BindGroupLayout bindGroupLayout, StringView label) =>
        Backend.BindGroupLayoutSetLabel(bindGroupLayout, label);

    /// <summary>
    /// Releases one reference to the <see cref="BindGroup" />; the object is destroyed when its last reference is released (<c>wgpuBindGroupRelease</c>).
    /// </summary>
    /// <param name="bindGroup">The object.</param>
    public static void BindGroupRelease(BindGroup bindGroup) =>
        Backend.BindGroupRelease(bindGroup);

    /// <summary>
    /// Calls <c>wgpuBindGroupSetLabel</c>.
    /// </summary>
    /// <param name="bindGroup">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void BindGroupSetLabel(BindGroup bindGroup, StringView label) =>
        Backend.BindGroupSetLabel(bindGroup, label);

    /// <summary>
    /// Adds one reference to the <see cref="Buffer" /> (<c>wgpuBufferAddRef</c>).
    /// </summary>
    /// <param name="buffer">The object.</param>
    public static void BufferAddRef(Buffer buffer) =>
        Backend.BufferAddRef(buffer);

    /// <summary>
    /// Calls <c>wgpuBufferDestroy</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    public static void BufferDestroy(Buffer buffer) =>
        Backend.BufferDestroy(buffer);

    /// <summary>
    /// <para>
    /// Returns a const pointer to beginning of the mapped range.
    /// It must not be written; writing to this range causes undefined behavior.
    /// See MappedRangeBehavior for error conditions and guarantees.
    /// This function is safe to call inside spontaneous callbacks (see CallbackReentrancy).
    /// </para>
    /// <para>
    /// In Wasm, if <c>memcpy</c>ing from this range, prefer using <see cref="WebGpu.BufferReadMappedRange" />
    /// instead for better performance.
    /// </para>
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <param name="offset">Byte offset relative to the beginning of the buffer.</param>
    /// <param name="size">
    /// Byte size of the range to get.
    /// If this is <see cref="Constants.WholeMapSize" />, it defaults to <c>buffer.size - offset</c>.
    /// The returned pointer is valid for exactly this many bytes.
    /// </param>
    /// <returns>The value <c>wgpuBufferGetConstMappedRange</c> returns.</returns>
    public static void* BufferGetConstMappedRange(Buffer buffer, nuint offset, nuint size) =>
        Backend.BufferGetConstMappedRange(buffer, offset, size);

    /// <summary>
    /// Calls <c>wgpuBufferGetMapState</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <returns>The value <c>wgpuBufferGetMapState</c> returns.</returns>
    public static BufferMapState BufferGetMapState(Buffer buffer) =>
        Backend.BufferGetMapState(buffer);

    /// <summary>
    /// <para>
    /// Returns a mutable pointer to beginning of the mapped range.
    /// See MappedRangeBehavior for error conditions and guarantees.
    /// This function is safe to call inside spontaneous callbacks (see CallbackReentrancy).
    /// </para>
    /// <para>
    /// In Wasm, if <c>memcpy</c>ing into this range, prefer using <see cref="WebGpu.BufferWriteMappedRange" />
    /// instead for better performance.
    /// </para>
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <param name="offset">Byte offset relative to the beginning of the buffer.</param>
    /// <param name="size">
    /// Byte size of the range to get.
    /// If this is <see cref="Constants.WholeMapSize" />, it defaults to <c>buffer.size - offset</c>.
    /// The returned pointer is valid for exactly this many bytes.
    /// </param>
    /// <returns>The value <c>wgpuBufferGetMappedRange</c> returns.</returns>
    public static void* BufferGetMappedRange(Buffer buffer, nuint offset, nuint size) =>
        Backend.BufferGetMappedRange(buffer, offset, size);

    /// <summary>
    /// Calls <c>wgpuBufferGetSize</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <returns>The value <c>wgpuBufferGetSize</c> returns.</returns>
    public static ulong BufferGetSize(Buffer buffer) =>
        Backend.BufferGetSize(buffer);

    /// <summary>
    /// Calls <c>wgpuBufferGetUsage</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <returns>The value <c>wgpuBufferGetUsage</c> returns.</returns>
    public static BufferUsage BufferGetUsage(Buffer buffer) =>
        Backend.BufferGetUsage(buffer);

    /// <summary>
    /// Calls <c>wgpuBufferMapAsync</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <param name="mode">The mapping mode (read or write).</param>
    /// <param name="offset">Byte offset relative to beginning of the buffer.</param>
    /// <param name="size">
    /// Byte size of the region to map.
    /// If this is <see cref="Constants.WholeMapSize" />, it defaults to <c>buffer.size - offset</c>.
    /// </param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    public static Future BufferMapAsync(Buffer buffer, MapMode mode, nuint offset, nuint size, BufferMapCallbackInfo callbackInfo) =>
        Backend.BufferMapAsync(buffer, mode, offset, size, callbackInfo);

    /// <summary>
    /// <para>
    /// Copies a range of data from the buffer mapping into the provided destination pointer.
    /// See MappedRangeBehavior for error conditions and guarantees.
    /// This function is safe to call inside spontaneous callbacks (see CallbackReentrancy).
    /// </para>
    /// <para>
    /// In Wasm, this is more efficient than copying from a mapped range into a <c>malloc</c>'d range.
    /// </para>
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <param name="offset">Byte offset relative to the beginning of the buffer.</param>
    /// <param name="data">Destination, to read buffer data into.</param>
    /// <param name="size">
    /// Number of bytes of data to read from the buffer.
    /// (Note <see cref="Constants.WholeMapSize" /> is not accepted here.)
    /// </param>
    /// <returns><see cref="Status.Error" /> if the copy did not occur.</returns>
    public static Status BufferReadMappedRange(Buffer buffer, nuint offset, void* data, nuint size) =>
        Backend.BufferReadMappedRange(buffer, offset, data, size);

    /// <summary>
    /// Releases one reference to the <see cref="Buffer" />; the object is destroyed when its last reference is released (<c>wgpuBufferRelease</c>).
    /// </summary>
    /// <param name="buffer">The object.</param>
    public static void BufferRelease(Buffer buffer) =>
        Backend.BufferRelease(buffer);

    /// <summary>
    /// Calls <c>wgpuBufferSetLabel</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void BufferSetLabel(Buffer buffer, StringView label) =>
        Backend.BufferSetLabel(buffer, label);

    /// <summary>
    /// Calls <c>wgpuBufferUnmap</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    public static void BufferUnmap(Buffer buffer) =>
        Backend.BufferUnmap(buffer);

    /// <summary>
    /// <para>
    /// Copies a range of data from the provided source pointer into the buffer mapping.
    /// See MappedRangeBehavior for error conditions and guarantees.
    /// This function is safe to call inside spontaneous callbacks (see CallbackReentrancy).
    /// </para>
    /// <para>
    /// In Wasm, this is more efficient than copying from a <c>malloc</c>'d range into a mapped range.
    /// </para>
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <param name="offset">Byte offset relative to the beginning of the buffer.</param>
    /// <param name="data">Source, to write buffer data from.</param>
    /// <param name="size">
    /// Number of bytes of data to write to the buffer.
    /// (Note <see cref="Constants.WholeMapSize" /> is not accepted here.)
    /// </param>
    /// <returns><see cref="Status.Error" /> if the copy did not occur.</returns>
    public static Status BufferWriteMappedRange(Buffer buffer, nuint offset, void* data, nuint size) =>
        Backend.BufferWriteMappedRange(buffer, offset, data, size);

    /// <summary>
    /// Fills <see cref="CodebrixDownlevelCapabilities" /> for an adapter.
    /// </summary>
    /// <param name="adapter">The adapter.</param>
    /// <param name="capabilities">Receives the capabilities.</param>
    /// <returns><c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> for a null adapter or output.</returns>
    public static Status CodebrixAdapterGetDownlevelCapabilities(Adapter adapter, CodebrixDownlevelCapabilities* capabilities) =>
        Backend.CodebrixAdapterGetDownlevelCapabilities(adapter, capabilities);

    /// <summary>
    /// Fills <see cref="CodebrixTextureFormatFeatures" /> for one format on an adapter. Works for every format
    /// the library knows, including ones whose feature (e.g. a compressed family) the adapter lacks - then
    /// the usages are empty.
    /// </summary>
    /// <param name="adapter">The adapter.</param>
    /// <param name="format">The format.</param>
    /// <param name="features">Receives the format's capabilities.</param>
    /// <returns><c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> for a null adapter or output or an unknown format.</returns>
    public static Status CodebrixAdapterGetTextureFormatFeatures(Adapter adapter, TextureFormat format, CodebrixTextureFormatFeatures* features) =>
        Backend.CodebrixAdapterGetTextureFormatFeatures(adapter, format, features);

    /// <summary>
    /// Declares that the whole texture is to be in <c>state</c> from here on. Dawn tracks texture states and
    /// records every layout transition itself, so the call only checks its arguments and records nothing.
    /// Kept so that code written for engines that need explicit transitions runs unchanged.
    /// </summary>
    /// <param name="commandEncoder">The encoder to record into (not inside a pass).</param>
    /// <param name="texture">The texture.</param>
    /// <param name="state">The target state.</param>
    /// <returns><c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> when the texture's usage does not permit <c>state</c>.</returns>
    public static Status CodebrixCommandEncoderTransitionTexture(CommandEncoder commandEncoder, Texture texture, CodebrixTextureState state) =>
        Backend.CodebrixCommandEncoderTransitionTexture(commandEncoder, texture, state);

    /// <summary>
    /// Adds a fault listener to a device (the native half of a host-owned fault dispatcher): its
    /// callbacks run AFTER the device's own uncaptured-error / device-lost callbacks, which keep working
    /// unchanged - a listener never replaces or silences them. Only a device created through
    /// <c>wgpuAdapterRequestDevice</c> of this library can have listeners. The listener lives until removed or
    /// until the device is lost or destroyed.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="callbacks">The callbacks and their userdata (copied).</param>
    /// <returns>
    /// The listener id (never 0), or 0 on failure (null device, both callbacks NULL, or called from
    /// inside a fault callback).
    /// </returns>
    public static ulong CodebrixDeviceAddFaultListener(Device device, CodebrixFaultCallbacks* callbacks) =>
        Backend.CodebrixDeviceAddFaultListener(device, callbacks);

    /// <summary>
    /// Would wrap an application-owned <c>ID3D12Resource</c> as a texture. Not available with this engine on
    /// any platform it is built for: always returns NULL.
    /// </summary>
    /// <param name="device">The device, which must be on Direct3D 12.</param>
    /// <param name="resource"><c>ID3D12Resource*</c>.</param>
    /// <param name="descriptor">Describes the resource.</param>
    /// <param name="initialState">The state the resource is in now.</param>
    /// <returns>The texture, or NULL on failure.</returns>
    public static Texture CodebrixDeviceCreateTextureFromD3d12Resource(Device device, void* resource, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Backend.CodebrixDeviceCreateTextureFromD3d12Resource(device, resource, descriptor, initialState);

    /// <summary>
    /// Would wrap an application-owned <c>id&lt;MTLTexture&gt;</c> as a texture. Not available with this engine on any
    /// platform it is built for: always returns NULL.
    /// </summary>
    /// <param name="device">The device, which must be on Metal.</param>
    /// <param name="texture"><c>id&lt;MTLTexture&gt;</c>.</param>
    /// <param name="descriptor">Describes the texture.</param>
    /// <param name="initialState">Ignored on Metal.</param>
    /// <returns>The texture, or NULL on failure.</returns>
    public static Texture CodebrixDeviceCreateTextureFromMetalTexture(Device device, void* texture, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Backend.CodebrixDeviceCreateTextureFromMetalTexture(device, texture, descriptor, initialState);

    /// <summary>
    /// Would wrap an application-owned <c>VkImage</c> as a texture. Dawn imports Vulkan memory only through
    /// shared texture memory (file descriptors), never a bare <c>VkImage</c>, so with this engine the call always
    /// fails: it returns NULL. Kept so that code written for the call compiles.
    /// </summary>
    /// <param name="device">The device, which must be on Vulkan.</param>
    /// <param name="image"><c>VkImage</c>.</param>
    /// <param name="descriptor">Describes the image.</param>
    /// <param name="initialState">The state the image is in now.</param>
    /// <returns>The texture, or NULL on failure (not Vulkan, or a descriptor that does not match the image).</returns>
    public static Texture CodebrixDeviceCreateTextureFromVulkanImage(Device device, void* image, TextureDescriptor* descriptor, CodebrixTextureState initialState) =>
        Backend.CodebrixDeviceCreateTextureFromVulkanImage(device, image, descriptor, initialState);

    /// <summary>
    /// The backend the device runs on. The same value <c>wgpuDeviceGetAdapterInfo</c> reports, without
    /// needing the adapter info.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <returns>The backend, or <c>WGPUBackendType_Undefined</c> for a null device.</returns>
    public static BackendType CodebrixDeviceGetBackend(Device device) =>
        Backend.CodebrixDeviceGetBackend(device);

    /// <summary>
    /// Fills <see cref="CodebrixD3d12DeviceInfo" /> for a device on the Direct3D 12 backend.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="info">Receives the Direct3D 12 objects.</param>
    /// <returns>
    /// <c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> when the device is not on Direct3D 12 or the library
    /// has no Direct3D 12 backend.
    /// </returns>
    public static Status CodebrixDeviceGetD3d12Info(Device device, CodebrixD3d12DeviceInfo* info) =>
        Backend.CodebrixDeviceGetD3d12Info(device, info);

    /// <summary>
    /// Fills <see cref="CodebrixVulkanDeviceInfo" /> for a device on the Vulkan backend.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="info">Receives the Vulkan objects.</param>
    /// <returns>
    /// <c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> when the device is not on Vulkan or the library has
    /// no Vulkan backend.
    /// </returns>
    public static Status CodebrixDeviceGetVulkanInfo(Device device, CodebrixVulkanDeviceInfo* info) =>
        Backend.CodebrixDeviceGetVulkanInfo(device, info);

    /// <summary>
    /// Polls or waits for the device's queue WITHOUT ever ending the process. Callbacks of finished work
    /// (buffer maps, submitted-work-done) run during the call, whatever the result: the call ticks the device
    /// and processes the events of its instance. Every failure comes back as a <see cref="CodebrixPollResult" />;
    /// nothing is reported through the device's error callbacks.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="wait">
    /// True to block until the submission (or, without <c>submissionIndex</c>, the most recent one)
    /// finished or the timeout passed; false for one non-blocking poll.
    /// </param>
    /// <param name="timeoutNs">The longest wait in nanoseconds; 0 waits without limit. Ignored when <c>wait</c> is false.</param>
    /// <param name="submissionIndex">
    /// The submission to wait for (from <see cref="WebGpu.QueueSubmitForIndex" /> on this device), or NULL for the
    /// most recent one. Ignored when <c>wait</c> is false. (A <c>WGPUSubmissionIndex</c> of wgpu.h, spelled
    /// <c>uint64_t</c> so that this header needs only webgpu.h.)
    /// </param>
    /// <param name="result">Receives the outcome (may be NULL when only the status matters).</param>
    /// <returns>
    /// <c>WGPUStatus_Success</c> when <c>result</c> is <c>QueueEmpty</c>, <c>WaitSucceeded</c> or <c>Poll</c>; <c>WGPUStatus_Error</c>
    /// otherwise (also for a null device, with <c>result</c> = <c>Error</c>).
    /// </returns>
    public static Status CodebrixDevicePoll(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result) =>
        Backend.CodebrixDevicePoll(device, wait, timeoutNs, submissionIndex, result);

    /// <summary>
    /// Removes a fault listener. When it returns, the listener's callbacks are not running and will not
    /// be called again.
    /// </summary>
    /// <param name="device">The device the listener was added to.</param>
    /// <param name="listenerId">The id <see cref="WebGpu.CodebrixDeviceAddFaultListener" /> returned.</param>
    /// <returns>
    /// <c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> when the device has no listener with that id (or when
    /// called from inside a fault callback).
    /// </returns>
    public static Status CodebrixDeviceRemoveFaultListener(Device device, ulong listenerId) =>
        Backend.CodebrixDeviceRemoveFaultListener(device, listenerId);

    /// <summary>
    /// Returns the <c>api_version</c> constant this library was built from. Call it before anything else and
    /// refuse the library if it is not the value this binding was generated from.
    /// </summary>
    /// <returns>CODEBRIX_API_VERSION.</returns>
    public static uint CodebrixGetApiVersion() =>
        Backend.CodebrixGetApiVersion();

    /// <summary>
    /// Fills <see cref="CodebrixBuildInfo" />. Never fails.
    /// </summary>
    /// <param name="info">Receives the build information.</param>
    public static void CodebrixGetBuildInfo(CodebrixBuildInfo* info) =>
        Backend.CodebrixGetBuildInfo(info);

    /// <summary>
    /// What this library knows about one exported function: the function at <c>ordinal</c> in the function
    /// table (<c>WGPUCodebrixProcTable</c>; the ordinal is the entry's index, valid for the
    /// <c>WGPU_CODEBRIX_PROC_TABLE_SIGNATURE_HASH</c> of this library). Answered by the LOADED library from a
    /// table built with it, so a module asks the binary it runs on, not the header it was built with.
    /// </summary>
    /// <param name="ordinal">The function-table index.</param>
    /// <returns>The status; <c>WGPUCodebrixProcStatus_Unknown</c> for an ordinal outside the table.</returns>
    public static CodebrixProcStatus CodebrixGetProcStatus(uint ordinal) =>
        Backend.CodebrixGetProcStatus(ordinal);

    /// <summary>
    /// Reports the native <c>sizeof</c> and <c>alignof</c> of a struct declared in webgpu.yml, wgpu.yml or this
    /// file, by its C type name (e.g. "WGPUTextureDescriptor"). The managed binding checks every
    /// generated struct against this at load time; a mismatch means the binding and the native disagree
    /// and nothing else may be called.
    /// </summary>
    /// <param name="structName">The C type name.</param>
    /// <param name="size">Receives <c>sizeof</c>.</param>
    /// <param name="alignment">Receives <c>alignof</c>.</param>
    /// <returns><c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> when the name is unknown.</returns>
    public static Status CodebrixGetStructLayout(StringView structName, nuint* size, nuint* alignment) =>
        Backend.CodebrixGetStructLayout(structName, size, alignment);

    /// <summary>
    /// Would opt the process in to IEEE floating point for every shader the Metal backend compiles. Dawn has
    /// no such switch: with this engine the call always returns <c>WGPUStatus_Error</c> and changes nothing. Kept
    /// so that code written for the call compiles.
    /// </summary>
    /// <param name="enabled">True for IEEE floating point; false for Metal's default fast math.</param>
    /// <returns><c>WGPUStatus_Success</c> on a build with the Metal backend (macOS); <c>WGPUStatus_Error</c> elsewhere.</returns>
    public static Status CodebrixSetMetalPreciseMath(uint enabled) =>
        Backend.CodebrixSetMetalPreciseMath(enabled);

    /// <summary>
    /// Fills <see cref="CodebrixD3d12TextureInfo" /> for a texture on the Direct3D 12 backend.
    /// </summary>
    /// <param name="texture">The texture.</param>
    /// <param name="info">Receives the Direct3D 12 resource.</param>
    /// <returns><c>WGPUStatus_Success</c> or <c>WGPUStatus_Error</c>.</returns>
    public static Status CodebrixTextureGetD3d12Info(Texture texture, CodebrixD3d12TextureInfo* info) =>
        Backend.CodebrixTextureGetD3d12Info(texture, info);

    /// <summary>
    /// Fills <see cref="CodebrixVulkanTextureInfo" /> for a texture on the Vulkan backend. Needs Dawn's texture
    /// image accessor in the library (see <see cref="WebGpu.CodebrixGetProcStatus" />): without it the call fails.
    /// </summary>
    /// <param name="texture">The texture.</param>
    /// <param name="info">Receives the Vulkan image.</param>
    /// <returns><c>WGPUStatus_Success</c> or <c>WGPUStatus_Error</c>.</returns>
    public static Status CodebrixTextureGetVulkanInfo(Texture texture, CodebrixVulkanTextureInfo* info) =>
        Backend.CodebrixTextureGetVulkanInfo(texture, info);

    /// <summary>
    /// Adds one reference to the <see cref="CommandBuffer" /> (<c>wgpuCommandBufferAddRef</c>).
    /// </summary>
    /// <param name="commandBuffer">The object.</param>
    public static void CommandBufferAddRef(CommandBuffer commandBuffer) =>
        Backend.CommandBufferAddRef(commandBuffer);

    /// <summary>
    /// Releases one reference to the <see cref="CommandBuffer" />; the object is destroyed when its last reference is released (<c>wgpuCommandBufferRelease</c>).
    /// </summary>
    /// <param name="commandBuffer">The object.</param>
    public static void CommandBufferRelease(CommandBuffer commandBuffer) =>
        Backend.CommandBufferRelease(commandBuffer);

    /// <summary>
    /// Calls <c>wgpuCommandBufferSetLabel</c>.
    /// </summary>
    /// <param name="commandBuffer">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void CommandBufferSetLabel(CommandBuffer commandBuffer, StringView label) =>
        Backend.CommandBufferSetLabel(commandBuffer, label);

    /// <summary>
    /// Adds one reference to the <see cref="CommandEncoder" /> (<c>wgpuCommandEncoderAddRef</c>).
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    public static void CommandEncoderAddRef(CommandEncoder commandEncoder) =>
        Backend.CommandEncoderAddRef(commandEncoder);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderBeginComputePass</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuCommandEncoderBeginComputePass</c> returns.</returns>
    public static ComputePassEncoder CommandEncoderBeginComputePass(CommandEncoder commandEncoder, ComputePassDescriptor* descriptor) =>
        Backend.CommandEncoderBeginComputePass(commandEncoder, descriptor);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderBeginRenderPass</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuCommandEncoderBeginRenderPass</c> returns.</returns>
    public static RenderPassEncoder CommandEncoderBeginRenderPass(CommandEncoder commandEncoder, RenderPassDescriptor* descriptor) =>
        Backend.CommandEncoderBeginRenderPass(commandEncoder, descriptor);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderClearBuffer</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void CommandEncoderClearBuffer(CommandEncoder commandEncoder, Buffer buffer, ulong offset, ulong size) =>
        Backend.CommandEncoderClearBuffer(commandEncoder, buffer, offset, size);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderCopyBufferToBuffer</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="source">The <c>source</c> argument.</param>
    /// <param name="sourceOffset">The <c>sourceOffset</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="destinationOffset">The <c>destinationOffset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void CommandEncoderCopyBufferToBuffer(CommandEncoder commandEncoder, Buffer source, ulong sourceOffset, Buffer destination, ulong destinationOffset, ulong size) =>
        Backend.CommandEncoderCopyBufferToBuffer(commandEncoder, source, sourceOffset, destination, destinationOffset, size);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderCopyBufferToTexture</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="source">The <c>source</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="copySize">The <c>copySize</c> argument.</param>
    public static void CommandEncoderCopyBufferToTexture(CommandEncoder commandEncoder, TexelCopyBufferInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize) =>
        Backend.CommandEncoderCopyBufferToTexture(commandEncoder, source, destination, copySize);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderCopyTextureToBuffer</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="source">The <c>source</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="copySize">The <c>copySize</c> argument.</param>
    public static void CommandEncoderCopyTextureToBuffer(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyBufferInfo* destination, Extent3D* copySize) =>
        Backend.CommandEncoderCopyTextureToBuffer(commandEncoder, source, destination, copySize);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderCopyTextureToTexture</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="source">The <c>source</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="copySize">The <c>copySize</c> argument.</param>
    public static void CommandEncoderCopyTextureToTexture(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize) =>
        Backend.CommandEncoderCopyTextureToTexture(commandEncoder, source, destination, copySize);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderFinish</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuCommandEncoderFinish</c> returns.</returns>
    public static CommandBuffer CommandEncoderFinish(CommandEncoder commandEncoder, CommandBufferDescriptor* descriptor) =>
        Backend.CommandEncoderFinish(commandEncoder, descriptor);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderInsertDebugMarker</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="markerLabel">The <c>markerLabel</c> argument.</param>
    public static void CommandEncoderInsertDebugMarker(CommandEncoder commandEncoder, StringView markerLabel) =>
        Backend.CommandEncoderInsertDebugMarker(commandEncoder, markerLabel);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderPopDebugGroup</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    public static void CommandEncoderPopDebugGroup(CommandEncoder commandEncoder) =>
        Backend.CommandEncoderPopDebugGroup(commandEncoder);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderPushDebugGroup</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="groupLabel">The <c>groupLabel</c> argument.</param>
    public static void CommandEncoderPushDebugGroup(CommandEncoder commandEncoder, StringView groupLabel) =>
        Backend.CommandEncoderPushDebugGroup(commandEncoder, groupLabel);

    /// <summary>
    /// Releases one reference to the <see cref="CommandEncoder" />; the object is destroyed when its last reference is released (<c>wgpuCommandEncoderRelease</c>).
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    public static void CommandEncoderRelease(CommandEncoder commandEncoder) =>
        Backend.CommandEncoderRelease(commandEncoder);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderResolveQuerySet</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="querySet">The <c>querySet</c> argument.</param>
    /// <param name="firstQuery">The <c>firstQuery</c> argument.</param>
    /// <param name="queryCount">The <c>queryCount</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="destinationOffset">The <c>destinationOffset</c> argument.</param>
    public static void CommandEncoderResolveQuerySet(CommandEncoder commandEncoder, QuerySet querySet, uint firstQuery, uint queryCount, Buffer destination, ulong destinationOffset) =>
        Backend.CommandEncoderResolveQuerySet(commandEncoder, querySet, firstQuery, queryCount, destination, destinationOffset);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderSetLabel</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void CommandEncoderSetLabel(CommandEncoder commandEncoder, StringView label) =>
        Backend.CommandEncoderSetLabel(commandEncoder, label);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderWriteTimestamp</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="querySet">The <c>querySet</c> argument.</param>
    /// <param name="queryIndex">The <c>queryIndex</c> argument.</param>
    public static void CommandEncoderWriteTimestamp(CommandEncoder commandEncoder, QuerySet querySet, uint queryIndex) =>
        Backend.CommandEncoderWriteTimestamp(commandEncoder, querySet, queryIndex);

    /// <summary>
    /// Adds one reference to the <see cref="ComputePassEncoder" /> (<c>wgpuComputePassEncoderAddRef</c>).
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    public static void ComputePassEncoderAddRef(ComputePassEncoder computePassEncoder) =>
        Backend.ComputePassEncoderAddRef(computePassEncoder);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderDispatchWorkgroups</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="workgroupCountX">The <c>workgroupCountX</c> argument.</param>
    /// <param name="workgroupCountY">The <c>workgroupCountY</c> argument.</param>
    /// <param name="workgroupCountZ">The <c>workgroupCountZ</c> argument.</param>
    public static void ComputePassEncoderDispatchWorkgroups(ComputePassEncoder computePassEncoder, uint workgroupCountX, uint workgroupCountY, uint workgroupCountZ) =>
        Backend.ComputePassEncoderDispatchWorkgroups(computePassEncoder, workgroupCountX, workgroupCountY, workgroupCountZ);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderDispatchWorkgroupsIndirect</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    public static void ComputePassEncoderDispatchWorkgroupsIndirect(ComputePassEncoder computePassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Backend.ComputePassEncoderDispatchWorkgroupsIndirect(computePassEncoder, indirectBuffer, indirectOffset);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderEnd</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    public static void ComputePassEncoderEnd(ComputePassEncoder computePassEncoder) =>
        Backend.ComputePassEncoderEnd(computePassEncoder);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderInsertDebugMarker</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="markerLabel">The <c>markerLabel</c> argument.</param>
    public static void ComputePassEncoderInsertDebugMarker(ComputePassEncoder computePassEncoder, StringView markerLabel) =>
        Backend.ComputePassEncoderInsertDebugMarker(computePassEncoder, markerLabel);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderPopDebugGroup</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    public static void ComputePassEncoderPopDebugGroup(ComputePassEncoder computePassEncoder) =>
        Backend.ComputePassEncoderPopDebugGroup(computePassEncoder);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderPushDebugGroup</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="groupLabel">The <c>groupLabel</c> argument.</param>
    public static void ComputePassEncoderPushDebugGroup(ComputePassEncoder computePassEncoder, StringView groupLabel) =>
        Backend.ComputePassEncoderPushDebugGroup(computePassEncoder, groupLabel);

    /// <summary>
    /// Releases one reference to the <see cref="ComputePassEncoder" />; the object is destroyed when its last reference is released (<c>wgpuComputePassEncoderRelease</c>).
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    public static void ComputePassEncoderRelease(ComputePassEncoder computePassEncoder) =>
        Backend.ComputePassEncoderRelease(computePassEncoder);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderSetBindGroup</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <param name="group">The <c>group</c> argument.</param>
    /// <param name="dynamicOffsetCount">The number of elements in <c>dynamicOffsets</c>.</param>
    /// <param name="dynamicOffsets">The <c>dynamicOffsets</c> argument.</param>
    public static void ComputePassEncoderSetBindGroup(ComputePassEncoder computePassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Backend.ComputePassEncoderSetBindGroup(computePassEncoder, groupIndex, group, dynamicOffsetCount, dynamicOffsets);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderSetImmediates</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void ComputePassEncoderSetImmediates(ComputePassEncoder computePassEncoder, uint offset, void* data, nuint size) =>
        Backend.ComputePassEncoderSetImmediates(computePassEncoder, offset, data, size);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderSetLabel</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void ComputePassEncoderSetLabel(ComputePassEncoder computePassEncoder, StringView label) =>
        Backend.ComputePassEncoderSetLabel(computePassEncoder, label);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderSetPipeline</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="pipeline">The <c>pipeline</c> argument.</param>
    public static void ComputePassEncoderSetPipeline(ComputePassEncoder computePassEncoder, ComputePipeline pipeline) =>
        Backend.ComputePassEncoderSetPipeline(computePassEncoder, pipeline);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderWriteTimestamp</c>.
    /// </summary>
    /// <param name="computePassEncoder">The <c>computePassEncoder</c> argument.</param>
    /// <param name="querySet">The <c>querySet</c> argument.</param>
    /// <param name="queryIndex">The <c>queryIndex</c> argument.</param>
    public static void ComputePassEncoderWriteTimestamp(ComputePassEncoder computePassEncoder, QuerySet querySet, uint queryIndex) =>
        Backend.ComputePassEncoderWriteTimestamp(computePassEncoder, querySet, queryIndex);

    /// <summary>
    /// Adds one reference to the <see cref="ComputePipeline" /> (<c>wgpuComputePipelineAddRef</c>).
    /// </summary>
    /// <param name="computePipeline">The object.</param>
    public static void ComputePipelineAddRef(ComputePipeline computePipeline) =>
        Backend.ComputePipelineAddRef(computePipeline);

    /// <summary>
    /// Calls <c>wgpuComputePipelineGetBindGroupLayout</c>.
    /// </summary>
    /// <param name="computePipeline">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <returns>The value <c>wgpuComputePipelineGetBindGroupLayout</c> returns.</returns>
    public static BindGroupLayout ComputePipelineGetBindGroupLayout(ComputePipeline computePipeline, uint groupIndex) =>
        Backend.ComputePipelineGetBindGroupLayout(computePipeline, groupIndex);

    /// <summary>
    /// Releases one reference to the <see cref="ComputePipeline" />; the object is destroyed when its last reference is released (<c>wgpuComputePipelineRelease</c>).
    /// </summary>
    /// <param name="computePipeline">The object.</param>
    public static void ComputePipelineRelease(ComputePipeline computePipeline) =>
        Backend.ComputePipelineRelease(computePipeline);

    /// <summary>
    /// Calls <c>wgpuComputePipelineSetLabel</c>.
    /// </summary>
    /// <param name="computePipeline">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void ComputePipelineSetLabel(ComputePipeline computePipeline, StringView label) =>
        Backend.ComputePipelineSetLabel(computePipeline, label);

    /// <summary>
    /// Create a WGPUInstance
    /// </summary>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuCreateInstance</c> returns.</returns>
    public static Instance CreateInstance(InstanceDescriptor* descriptor) =>
        Backend.CreateInstance(descriptor);

    /// <summary>
    /// Adds one reference to the <see cref="Device" /> (<c>wgpuDeviceAddRef</c>).
    /// </summary>
    /// <param name="device">The object.</param>
    public static void DeviceAddRef(Device device) =>
        Backend.DeviceAddRef(device);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateBindGroup</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateBindGroup</c> returns.</returns>
    public static BindGroup DeviceCreateBindGroup(Device device, BindGroupDescriptor* descriptor) =>
        Backend.DeviceCreateBindGroup(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateBindGroupLayout</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateBindGroupLayout</c> returns.</returns>
    public static BindGroupLayout DeviceCreateBindGroupLayout(Device device, BindGroupLayoutDescriptor* descriptor) =>
        Backend.DeviceCreateBindGroupLayout(device, descriptor);

    /// <summary>
    /// <para>
    /// Creates a <see cref="Buffer" />.
    /// </para>
    /// <para>
    /// If <see cref="BufferDescriptor.MappedAtCreation" /> is <c>true</c> and the mapping allocation fails,
    /// returns <c>NULL</c>.
    /// </para>
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateBuffer</c> returns.</returns>
    public static Buffer DeviceCreateBuffer(Device device, BufferDescriptor* descriptor) =>
        Backend.DeviceCreateBuffer(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateCommandEncoder</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateCommandEncoder</c> returns.</returns>
    public static CommandEncoder DeviceCreateCommandEncoder(Device device, CommandEncoderDescriptor* descriptor) =>
        Backend.DeviceCreateCommandEncoder(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateComputePipeline</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateComputePipeline</c> returns.</returns>
    public static ComputePipeline DeviceCreateComputePipeline(Device device, ComputePipelineDescriptor* descriptor) =>
        Backend.DeviceCreateComputePipeline(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateComputePipelineAsync</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    public static Future DeviceCreateComputePipelineAsync(Device device, ComputePipelineDescriptor* descriptor, CreateComputePipelineAsyncCallbackInfo callbackInfo) =>
        Backend.DeviceCreateComputePipelineAsync(device, descriptor, callbackInfo);

    /// <summary>
    /// Calls <c>wgpuDeviceCreatePipelineLayout</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreatePipelineLayout</c> returns.</returns>
    public static PipelineLayout DeviceCreatePipelineLayout(Device device, PipelineLayoutDescriptor* descriptor) =>
        Backend.DeviceCreatePipelineLayout(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateQuerySet</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateQuerySet</c> returns.</returns>
    public static QuerySet DeviceCreateQuerySet(Device device, QuerySetDescriptor* descriptor) =>
        Backend.DeviceCreateQuerySet(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateRenderBundleEncoder</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateRenderBundleEncoder</c> returns.</returns>
    public static RenderBundleEncoder DeviceCreateRenderBundleEncoder(Device device, RenderBundleEncoderDescriptor* descriptor) =>
        Backend.DeviceCreateRenderBundleEncoder(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateRenderPipeline</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateRenderPipeline</c> returns.</returns>
    public static RenderPipeline DeviceCreateRenderPipeline(Device device, RenderPipelineDescriptor* descriptor) =>
        Backend.DeviceCreateRenderPipeline(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateRenderPipelineAsync</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    public static Future DeviceCreateRenderPipelineAsync(Device device, RenderPipelineDescriptor* descriptor, CreateRenderPipelineAsyncCallbackInfo callbackInfo) =>
        Backend.DeviceCreateRenderPipelineAsync(device, descriptor, callbackInfo);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateSampler</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateSampler</c> returns.</returns>
    public static Sampler DeviceCreateSampler(Device device, SamplerDescriptor* descriptor) =>
        Backend.DeviceCreateSampler(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateShaderModule</c>.
    /// </summary>
    /// <remarks>
    /// It takes WGSL (<see cref="ShaderSourceWGSL" />). A descriptor with SPIR-V in its chain is refused like a shader that
    /// does not compile: the module is in error, and the device gets a validation error that says what to do.
    /// </remarks>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateShaderModule</c> returns.</returns>
    public static ShaderModule DeviceCreateShaderModule(Device device, ShaderModuleDescriptor* descriptor) =>
        Backend.DeviceCreateShaderModule(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateShaderModuleSpirV</c>, which refuses every module: this library does not accept SPIR-V.
    /// The module it returns is in error, and the device gets a validation error. Translate the shader to WGSL
    /// (<c>ShaderTranslator.Translate</c> of the package CodeBrix.GraphicsCore.Shader.ApacheLicenseForever) and pass the WGSL
    /// to <see cref="DeviceCreateShaderModule" />.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateShaderModuleSpirV</c> returns.</returns>
    public static ShaderModule DeviceCreateShaderModuleSpirV(Device device, ShaderModuleDescriptorSpirV* descriptor) =>
        Backend.DeviceCreateShaderModuleSpirV(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateShaderModuleTrusted</c>.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <param name="runtimeChecks">The <c>runtimeChecks</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateShaderModuleTrusted</c> returns.</returns>
    public static ShaderModule DeviceCreateShaderModuleTrusted(Device device, ShaderModuleDescriptor* descriptor, ShaderRuntimeChecks runtimeChecks) =>
        Backend.DeviceCreateShaderModuleTrusted(device, descriptor, runtimeChecks);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateTexture</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateTexture</c> returns.</returns>
    public static Texture DeviceCreateTexture(Device device, TextureDescriptor* descriptor) =>
        Backend.DeviceCreateTexture(device, descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceDestroy</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    public static void DeviceDestroy(Device device) =>
        Backend.DeviceDestroy(device);

    /// <summary>
    /// Calls <c>wgpuDeviceGetAdapterInfo</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="adapterInfo">The <c>adapterInfo</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    public static Status DeviceGetAdapterInfo(Device device, AdapterInfo* adapterInfo) =>
        Backend.DeviceGetAdapterInfo(device, adapterInfo);

    /// <summary>
    /// Get the list of <see cref="FeatureName" /> values supported by the device.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="features">The <c>features</c> argument.</param>
    public static void DeviceGetFeatures(Device device, SupportedFeatures* features) =>
        Backend.DeviceGetFeatures(device, features);

    /// <summary>
    /// Calls <c>wgpuDeviceGetLimits</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="limits">The <c>limits</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    public static Status DeviceGetLimits(Device device, Limits* limits) =>
        Backend.DeviceGetLimits(device, limits);

    /// <summary>
    /// Calls <c>wgpuDeviceGetLostFuture</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <returns>The <see cref="Future" /> for the device-lost event of the device.</returns>
    public static Future DeviceGetLostFuture(Device device) =>
        Backend.DeviceGetLostFuture(device);

    /// <summary>
    /// <para>
    /// Returns the backend-native <c>id&lt;MTLDevice&gt;</c> as an opaque pointer.
    /// </para>
    /// <para>
    /// The returned pointer is borrowed and remains valid only while <c>device</c> is alive.
    /// Ownership is retained by the library; callers must not release or destroy it.
    /// Returns NULL when the active backend is not Metal or when the handle is unavailable.
    /// </para>
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceGetNativeMetalDevice</c> returns.</returns>
    public static void* DeviceGetNativeMetalDevice(Device device) =>
        Backend.DeviceGetNativeMetalDevice(device);

    /// <summary>
    /// Calls <c>wgpuDeviceGetQueue</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <returns>The value <c>wgpuDeviceGetQueue</c> returns.</returns>
    public static Queue DeviceGetQueue(Device device) =>
        Backend.DeviceGetQueue(device);

    /// <summary>
    /// Calls <c>wgpuDeviceHasFeature</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="feature">The <c>feature</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceHasFeature</c> returns.</returns>
    public static uint DeviceHasFeature(Device device, FeatureName feature) =>
        Backend.DeviceHasFeature(device, feature);

    /// <summary>
    /// Returns true if the queue is empty, or false if there are more queue submissions still in flight.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <param name="wait">The <c>wait</c> argument.</param>
    /// <param name="submissionIndex">The <c>submissionIndex</c> argument.</param>
    /// <returns>The value <c>wgpuDevicePoll</c> returns.</returns>
    public static uint DevicePoll(Device device, uint wait, ulong* submissionIndex) =>
        Backend.DevicePoll(device, wait, submissionIndex);

    /// <summary>
    /// Pops an error scope to the current thread's error scope stack,
    /// asynchronously returning the result. See ErrorScopes.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    public static Future DevicePopErrorScope(Device device, PopErrorScopeCallbackInfo callbackInfo) =>
        Backend.DevicePopErrorScope(device, callbackInfo);

    /// <summary>
    /// Pushes an error scope to the current thread's error scope stack.
    /// See ErrorScopes.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="filter">The <c>filter</c> argument.</param>
    public static void DevicePushErrorScope(Device device, ErrorFilter filter) =>
        Backend.DevicePushErrorScope(device, filter);

    /// <summary>
    /// Releases one reference to the <see cref="Device" />; the object is destroyed when its last reference is released (<c>wgpuDeviceRelease</c>).
    /// </summary>
    /// <param name="device">The object.</param>
    public static void DeviceRelease(Device device) =>
        Backend.DeviceRelease(device);

    /// <summary>
    /// Calls <c>wgpuDeviceSetLabel</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void DeviceSetLabel(Device device, StringView label) =>
        Backend.DeviceSetLabel(device, label);

    /// <summary>
    /// Would start a graphics-debugger capture. Not available with this engine: returns false and does
    /// nothing.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceStartGraphicsDebuggerCapture</c> returns.</returns>
    public static uint DeviceStartGraphicsDebuggerCapture(Device device) =>
        Backend.DeviceStartGraphicsDebuggerCapture(device);

    /// <summary>
    /// Would stop a graphics-debugger capture. Not available with this engine: does nothing.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    public static void DeviceStopGraphicsDebuggerCapture(Device device) =>
        Backend.DeviceStopGraphicsDebuggerCapture(device);

    /// <summary>
    /// Adds one reference to the <see cref="ExternalTexture" /> (<c>wgpuExternalTextureAddRef</c>).
    /// </summary>
    /// <param name="externalTexture">The object.</param>
    public static void ExternalTextureAddRef(ExternalTexture externalTexture) =>
        Backend.ExternalTextureAddRef(externalTexture);

    /// <summary>
    /// Releases one reference to the <see cref="ExternalTexture" />; the object is destroyed when its last reference is released (<c>wgpuExternalTextureRelease</c>).
    /// </summary>
    /// <param name="externalTexture">The object.</param>
    public static void ExternalTextureRelease(ExternalTexture externalTexture) =>
        Backend.ExternalTextureRelease(externalTexture);

    /// <summary>
    /// Calls <c>wgpuExternalTextureSetLabel</c>.
    /// </summary>
    /// <param name="externalTexture">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void ExternalTextureSetLabel(ExternalTexture externalTexture, StringView label) =>
        Backend.ExternalTextureSetLabel(externalTexture, label);

    /// <summary>
    /// Get the list of <see cref="InstanceFeatureName" /> values supported by the instance.
    /// </summary>
    /// <param name="features">The <c>features</c> argument.</param>
    public static void GetInstanceFeatures(SupportedInstanceFeatures* features) =>
        Backend.GetInstanceFeatures(features);

    /// <summary>
    /// Get the limits supported by the instance.
    /// </summary>
    /// <param name="limits">The <c>limits</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    public static Status GetInstanceLimits(InstanceLimits* limits) =>
        Backend.GetInstanceLimits(limits);

    /// <summary>
    /// Returns the "procedure address" (function pointer) of the named function.
    /// </summary>
    /// <param name="procName">The C name of the function, for example <c>wgpuCreateInstance</c>.</param>
    /// <returns>The function pointer, or null when the name is unknown. Cast it to the function's real signature.</returns>
    public static delegate* unmanaged[Cdecl]<void> GetProcAddress(StringView procName) =>
        Backend.GetProcAddress(procName);

    /// <summary>
    /// Returns the Skia milestone this library is built from, packed as wgpu-native packs its version
    /// (one byte per part, most significant first): 0x9F000000 is milestone 159.
    /// </summary>
    /// <returns>The value <c>wgpuGetVersion</c> returns.</returns>
    public static uint GetVersion() =>
        Backend.GetVersion();

    /// <summary>
    /// Check whether a particular <see cref="InstanceFeatureName" /> is supported by the instance.
    /// </summary>
    /// <param name="feature">The <c>feature</c> argument.</param>
    /// <returns>The value <c>wgpuHasInstanceFeature</c> returns.</returns>
    public static uint HasInstanceFeature(InstanceFeatureName feature) =>
        Backend.HasInstanceFeature(feature);

    /// <summary>
    /// Adds one reference to the <see cref="Instance" /> (<c>wgpuInstanceAddRef</c>).
    /// </summary>
    /// <param name="instance">The object.</param>
    public static void InstanceAddRef(Instance instance) =>
        Backend.InstanceAddRef(instance);

    /// <summary>
    /// Creates a <see cref="Surface" />, see Surface Creation for more details.
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="descriptor">The description of the <see cref="Surface" /> to create.</param>
    /// <returns>A new <see cref="Surface" /> for this descriptor (or an error <see cref="Surface" />).</returns>
    public static Surface InstanceCreateSurface(Instance instance, SurfaceDescriptor* descriptor) =>
        Backend.InstanceCreateSurface(instance, descriptor);

    /// <summary>
    /// Calls <c>wgpuInstanceEnumerateAdapters</c>.
    /// </summary>
    /// <param name="instance">The <c>instance</c> argument.</param>
    /// <param name="options">The <c>options</c> argument.</param>
    /// <param name="adapters">The <c>adapters</c> argument.</param>
    /// <returns>The value <c>wgpuInstanceEnumerateAdapters</c> returns.</returns>
    public static nuint InstanceEnumerateAdapters(Instance instance, InstanceEnumerateAdapterOptions* options, Adapter* adapters) =>
        Backend.InstanceEnumerateAdapters(instance, options, adapters);

    /// <summary>
    /// Get the list of <see cref="WGSLLanguageFeatureName" /> values supported by the instance.
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="features">The <c>features</c> argument.</param>
    public static void InstanceGetWGSLLanguageFeatures(Instance instance, SupportedWGSLLanguageFeatures* features) =>
        Backend.InstanceGetWGSLLanguageFeatures(instance, features);

    /// <summary>
    /// Calls <c>wgpuInstanceHasWGSLLanguageFeature</c>.
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="feature">The <c>feature</c> argument.</param>
    /// <returns>The value <c>wgpuInstanceHasWGSLLanguageFeature</c> returns.</returns>
    public static uint InstanceHasWGSLLanguageFeature(Instance instance, WGSLLanguageFeatureName feature) =>
        Backend.InstanceHasWGSLLanguageFeature(instance, feature);

    /// <summary>
    /// <para>
    /// Processes asynchronous events on this <c>WGPUInstance</c>, calling any callbacks for asynchronous operations created with <see cref="CallbackMode.AllowProcessEvents" />.
    /// </para>
    /// <para>
    /// See Process Events for more information.
    /// </para>
    /// </summary>
    /// <param name="instance">The object.</param>
    public static void InstanceProcessEvents(Instance instance) =>
        Backend.InstanceProcessEvents(instance);

    /// <summary>
    /// Releases one reference to the <see cref="Instance" />; the object is destroyed when its last reference is released (<c>wgpuInstanceRelease</c>).
    /// </summary>
    /// <param name="instance">The object.</param>
    public static void InstanceRelease(Instance instance) =>
        Backend.InstanceRelease(instance);

    /// <summary>
    /// Calls <c>wgpuInstanceRequestAdapter</c>.
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="options">The <c>options</c> argument.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    public static Future InstanceRequestAdapter(Instance instance, RequestAdapterOptions* options, RequestAdapterCallbackInfo callbackInfo) =>
        Backend.InstanceRequestAdapter(instance, options, callbackInfo);

    /// <summary>
    /// <para>
    /// Wait for at least one WGPUFuture in <c>futures</c> to complete, and call callbacks of the respective completed asynchronous operations.
    /// </para>
    /// <para>
    /// See Wait Any for more information.
    /// </para>
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="futureCount">The <c>futureCount</c> argument.</param>
    /// <param name="futures">The <c>futures</c> argument.</param>
    /// <param name="timeoutNS">The <c>timeoutNS</c> argument.</param>
    /// <returns>The value <c>wgpuInstanceWaitAny</c> returns.</returns>
    public static WaitStatus InstanceWaitAny(Instance instance, nuint futureCount, FutureWaitInfo* futures, ulong timeoutNS) =>
        Backend.InstanceWaitAny(instance, futureCount, futures, timeoutNS);

    /// <summary>
    /// Adds one reference to the <see cref="PipelineLayout" /> (<c>wgpuPipelineLayoutAddRef</c>).
    /// </summary>
    /// <param name="pipelineLayout">The object.</param>
    public static void PipelineLayoutAddRef(PipelineLayout pipelineLayout) =>
        Backend.PipelineLayoutAddRef(pipelineLayout);

    /// <summary>
    /// Releases one reference to the <see cref="PipelineLayout" />; the object is destroyed when its last reference is released (<c>wgpuPipelineLayoutRelease</c>).
    /// </summary>
    /// <param name="pipelineLayout">The object.</param>
    public static void PipelineLayoutRelease(PipelineLayout pipelineLayout) =>
        Backend.PipelineLayoutRelease(pipelineLayout);

    /// <summary>
    /// Calls <c>wgpuPipelineLayoutSetLabel</c>.
    /// </summary>
    /// <param name="pipelineLayout">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void PipelineLayoutSetLabel(PipelineLayout pipelineLayout, StringView label) =>
        Backend.PipelineLayoutSetLabel(pipelineLayout, label);

    /// <summary>
    /// Adds one reference to the <see cref="QuerySet" /> (<c>wgpuQuerySetAddRef</c>).
    /// </summary>
    /// <param name="querySet">The object.</param>
    public static void QuerySetAddRef(QuerySet querySet) =>
        Backend.QuerySetAddRef(querySet);

    /// <summary>
    /// Calls <c>wgpuQuerySetDestroy</c>.
    /// </summary>
    /// <param name="querySet">The object.</param>
    public static void QuerySetDestroy(QuerySet querySet) =>
        Backend.QuerySetDestroy(querySet);

    /// <summary>
    /// Calls <c>wgpuQuerySetGetCount</c>.
    /// </summary>
    /// <param name="querySet">The object.</param>
    /// <returns>The value <c>wgpuQuerySetGetCount</c> returns.</returns>
    public static uint QuerySetGetCount(QuerySet querySet) =>
        Backend.QuerySetGetCount(querySet);

    /// <summary>
    /// Calls <c>wgpuQuerySetGetType</c>.
    /// </summary>
    /// <param name="querySet">The object.</param>
    /// <returns>The value <c>wgpuQuerySetGetType</c> returns.</returns>
    public static QueryType QuerySetGetType(QuerySet querySet) =>
        Backend.QuerySetGetType(querySet);

    /// <summary>
    /// Releases one reference to the <see cref="QuerySet" />; the object is destroyed when its last reference is released (<c>wgpuQuerySetRelease</c>).
    /// </summary>
    /// <param name="querySet">The object.</param>
    public static void QuerySetRelease(QuerySet querySet) =>
        Backend.QuerySetRelease(querySet);

    /// <summary>
    /// Calls <c>wgpuQuerySetSetLabel</c>.
    /// </summary>
    /// <param name="querySet">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void QuerySetSetLabel(QuerySet querySet, StringView label) =>
        Backend.QuerySetSetLabel(querySet, label);

    /// <summary>
    /// Adds one reference to the <see cref="Queue" /> (<c>wgpuQueueAddRef</c>).
    /// </summary>
    /// <param name="queue">The object.</param>
    public static void QueueAddRef(Queue queue) =>
        Backend.QueueAddRef(queue);

    /// <summary>
    /// <para>
    /// Returns the backend-native <c>id&lt;MTLCommandQueue&gt;</c> as an opaque pointer.
    /// </para>
    /// <para>
    /// The returned pointer is borrowed and remains valid only while <c>queue</c> is alive.
    /// Ownership is retained by the library; callers must not release or destroy it.
    /// Returns NULL when the active backend is not Metal or when the handle is unavailable.
    /// </para>
    /// </summary>
    /// <param name="queue">The <c>queue</c> argument.</param>
    /// <returns>The value <c>wgpuQueueGetNativeMetalCommandQueue</c> returns.</returns>
    public static void* QueueGetNativeMetalCommandQueue(Queue queue) =>
        Backend.QueueGetNativeMetalCommandQueue(queue);

    /// <summary>
    /// Returns the number of nanoseconds per timestamp-query tick: always 1.0 with this engine, which
    /// resolves timestamp queries to nanoseconds.
    /// </summary>
    /// <param name="queue">The <c>queue</c> argument.</param>
    /// <returns>The value <c>wgpuQueueGetTimestampPeriod</c> returns.</returns>
    public static float QueueGetTimestampPeriod(Queue queue) =>
        Backend.QueueGetTimestampPeriod(queue);

    /// <summary>
    /// Calls <c>wgpuQueueOnSubmittedWorkDone</c>.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    public static Future QueueOnSubmittedWorkDone(Queue queue, QueueWorkDoneCallbackInfo callbackInfo) =>
        Backend.QueueOnSubmittedWorkDone(queue, callbackInfo);

    /// <summary>
    /// Releases one reference to the <see cref="Queue" />; the object is destroyed when its last reference is released (<c>wgpuQueueRelease</c>).
    /// </summary>
    /// <param name="queue">The object.</param>
    public static void QueueRelease(Queue queue) =>
        Backend.QueueRelease(queue);

    /// <summary>
    /// Calls <c>wgpuQueueSetLabel</c>.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void QueueSetLabel(Queue queue, StringView label) =>
        Backend.QueueSetLabel(queue, label);

    /// <summary>
    /// Calls <c>wgpuQueueSubmit</c>.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="commandCount">The number of elements in <c>commands</c>.</param>
    /// <param name="commands">The <c>commands</c> argument.</param>
    public static void QueueSubmit(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        Backend.QueueSubmit(queue, commandCount, commands);

    /// <summary>
    /// Identifies a particular call to queue_submit_for_index and can be used with device_poll.
    /// </summary>
    /// <param name="queue">The <c>queue</c> argument.</param>
    /// <param name="commandCount">The number of elements in <c>commands</c>.</param>
    /// <param name="commands">The <c>commands</c> argument.</param>
    /// <returns>The value <c>wgpuQueueSubmitForIndex</c> returns.</returns>
    public static ulong QueueSubmitForIndex(Queue queue, nuint commandCount, CommandBuffer* commands) =>
        Backend.QueueSubmitForIndex(queue, commandCount, commands);

    /// <summary>
    /// Produces a DeviceError both content-timeline (<c>size</c> alignment) and device-timeline
    /// errors defined by the WebGPU specification.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="bufferOffset">The <c>bufferOffset</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void QueueWriteBuffer(Queue queue, Buffer buffer, ulong bufferOffset, void* data, nuint size) =>
        Backend.QueueWriteBuffer(queue, buffer, bufferOffset, data, size);

    /// <summary>
    /// Calls <c>wgpuQueueWriteTexture</c>.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="dataSize">The <c>dataSize</c> argument.</param>
    /// <param name="dataLayout">The <c>dataLayout</c> argument.</param>
    /// <param name="writeSize">The <c>writeSize</c> argument.</param>
    public static void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* dataLayout, Extent3D* writeSize) =>
        Backend.QueueWriteTexture(queue, destination, data, dataSize, dataLayout, writeSize);

    /// <summary>
    /// Adds one reference to the <see cref="RenderBundle" /> (<c>wgpuRenderBundleAddRef</c>).
    /// </summary>
    /// <param name="renderBundle">The object.</param>
    public static void RenderBundleAddRef(RenderBundle renderBundle) =>
        Backend.RenderBundleAddRef(renderBundle);

    /// <summary>
    /// Adds one reference to the <see cref="RenderBundleEncoder" /> (<c>wgpuRenderBundleEncoderAddRef</c>).
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    public static void RenderBundleEncoderAddRef(RenderBundleEncoder renderBundleEncoder) =>
        Backend.RenderBundleEncoderAddRef(renderBundleEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderDraw</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="vertexCount">The <c>vertexCount</c> argument.</param>
    /// <param name="instanceCount">The <c>instanceCount</c> argument.</param>
    /// <param name="firstVertex">The <c>firstVertex</c> argument.</param>
    /// <param name="firstInstance">The <c>firstInstance</c> argument.</param>
    public static void RenderBundleEncoderDraw(RenderBundleEncoder renderBundleEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance) =>
        Backend.RenderBundleEncoderDraw(renderBundleEncoder, vertexCount, instanceCount, firstVertex, firstInstance);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderDrawIndexed</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="indexCount">The <c>indexCount</c> argument.</param>
    /// <param name="instanceCount">The <c>instanceCount</c> argument.</param>
    /// <param name="firstIndex">The <c>firstIndex</c> argument.</param>
    /// <param name="baseVertex">The <c>baseVertex</c> argument.</param>
    /// <param name="firstInstance">The <c>firstInstance</c> argument.</param>
    public static void RenderBundleEncoderDrawIndexed(RenderBundleEncoder renderBundleEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance) =>
        Backend.RenderBundleEncoderDrawIndexed(renderBundleEncoder, indexCount, instanceCount, firstIndex, baseVertex, firstInstance);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderDrawIndexedIndirect</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    public static void RenderBundleEncoderDrawIndexedIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Backend.RenderBundleEncoderDrawIndexedIndirect(renderBundleEncoder, indirectBuffer, indirectOffset);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderDrawIndirect</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    public static void RenderBundleEncoderDrawIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Backend.RenderBundleEncoderDrawIndirect(renderBundleEncoder, indirectBuffer, indirectOffset);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderFinish</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuRenderBundleEncoderFinish</c> returns.</returns>
    public static RenderBundle RenderBundleEncoderFinish(RenderBundleEncoder renderBundleEncoder, RenderBundleDescriptor* descriptor) =>
        Backend.RenderBundleEncoderFinish(renderBundleEncoder, descriptor);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderInsertDebugMarker</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="markerLabel">The <c>markerLabel</c> argument.</param>
    public static void RenderBundleEncoderInsertDebugMarker(RenderBundleEncoder renderBundleEncoder, StringView markerLabel) =>
        Backend.RenderBundleEncoderInsertDebugMarker(renderBundleEncoder, markerLabel);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderPopDebugGroup</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    public static void RenderBundleEncoderPopDebugGroup(RenderBundleEncoder renderBundleEncoder) =>
        Backend.RenderBundleEncoderPopDebugGroup(renderBundleEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderPushDebugGroup</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="groupLabel">The <c>groupLabel</c> argument.</param>
    public static void RenderBundleEncoderPushDebugGroup(RenderBundleEncoder renderBundleEncoder, StringView groupLabel) =>
        Backend.RenderBundleEncoderPushDebugGroup(renderBundleEncoder, groupLabel);

    /// <summary>
    /// Releases one reference to the <see cref="RenderBundleEncoder" />; the object is destroyed when its last reference is released (<c>wgpuRenderBundleEncoderRelease</c>).
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    public static void RenderBundleEncoderRelease(RenderBundleEncoder renderBundleEncoder) =>
        Backend.RenderBundleEncoderRelease(renderBundleEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetBindGroup</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <param name="group">The <c>group</c> argument.</param>
    /// <param name="dynamicOffsetCount">The number of elements in <c>dynamicOffsets</c>.</param>
    /// <param name="dynamicOffsets">The <c>dynamicOffsets</c> argument.</param>
    public static void RenderBundleEncoderSetBindGroup(RenderBundleEncoder renderBundleEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Backend.RenderBundleEncoderSetBindGroup(renderBundleEncoder, groupIndex, group, dynamicOffsetCount, dynamicOffsets);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetImmediates</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void RenderBundleEncoderSetImmediates(RenderBundleEncoder renderBundleEncoder, uint offset, void* data, nuint size) =>
        Backend.RenderBundleEncoderSetImmediates(renderBundleEncoder, offset, data, size);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetIndexBuffer</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="format">The <c>format</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void RenderBundleEncoderSetIndexBuffer(RenderBundleEncoder renderBundleEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size) =>
        Backend.RenderBundleEncoderSetIndexBuffer(renderBundleEncoder, buffer, format, offset, size);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetLabel</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void RenderBundleEncoderSetLabel(RenderBundleEncoder renderBundleEncoder, StringView label) =>
        Backend.RenderBundleEncoderSetLabel(renderBundleEncoder, label);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetPipeline</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="pipeline">The <c>pipeline</c> argument.</param>
    public static void RenderBundleEncoderSetPipeline(RenderBundleEncoder renderBundleEncoder, RenderPipeline pipeline) =>
        Backend.RenderBundleEncoderSetPipeline(renderBundleEncoder, pipeline);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetVertexBuffer</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="slot">The <c>slot</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void RenderBundleEncoderSetVertexBuffer(RenderBundleEncoder renderBundleEncoder, uint slot, Buffer buffer, ulong offset, ulong size) =>
        Backend.RenderBundleEncoderSetVertexBuffer(renderBundleEncoder, slot, buffer, offset, size);

    /// <summary>
    /// Releases one reference to the <see cref="RenderBundle" />; the object is destroyed when its last reference is released (<c>wgpuRenderBundleRelease</c>).
    /// </summary>
    /// <param name="renderBundle">The object.</param>
    public static void RenderBundleRelease(RenderBundle renderBundle) =>
        Backend.RenderBundleRelease(renderBundle);

    /// <summary>
    /// Calls <c>wgpuRenderBundleSetLabel</c>.
    /// </summary>
    /// <param name="renderBundle">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void RenderBundleSetLabel(RenderBundle renderBundle, StringView label) =>
        Backend.RenderBundleSetLabel(renderBundle, label);

    /// <summary>
    /// Adds one reference to the <see cref="RenderPassEncoder" /> (<c>wgpuRenderPassEncoderAddRef</c>).
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    public static void RenderPassEncoderAddRef(RenderPassEncoder renderPassEncoder) =>
        Backend.RenderPassEncoderAddRef(renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderBeginOcclusionQuery</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="queryIndex">The <c>queryIndex</c> argument.</param>
    public static void RenderPassEncoderBeginOcclusionQuery(RenderPassEncoder renderPassEncoder, uint queryIndex) =>
        Backend.RenderPassEncoderBeginOcclusionQuery(renderPassEncoder, queryIndex);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderDraw</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="vertexCount">The <c>vertexCount</c> argument.</param>
    /// <param name="instanceCount">The <c>instanceCount</c> argument.</param>
    /// <param name="firstVertex">The <c>firstVertex</c> argument.</param>
    /// <param name="firstInstance">The <c>firstInstance</c> argument.</param>
    public static void RenderPassEncoderDraw(RenderPassEncoder renderPassEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance) =>
        Backend.RenderPassEncoderDraw(renderPassEncoder, vertexCount, instanceCount, firstVertex, firstInstance);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderDrawIndexed</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="indexCount">The <c>indexCount</c> argument.</param>
    /// <param name="instanceCount">The <c>instanceCount</c> argument.</param>
    /// <param name="firstIndex">The <c>firstIndex</c> argument.</param>
    /// <param name="baseVertex">The <c>baseVertex</c> argument.</param>
    /// <param name="firstInstance">The <c>firstInstance</c> argument.</param>
    public static void RenderPassEncoderDrawIndexed(RenderPassEncoder renderPassEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance) =>
        Backend.RenderPassEncoderDrawIndexed(renderPassEncoder, indexCount, instanceCount, firstIndex, baseVertex, firstInstance);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderDrawIndexedIndirect</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    public static void RenderPassEncoderDrawIndexedIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Backend.RenderPassEncoderDrawIndexedIndirect(renderPassEncoder, indirectBuffer, indirectOffset);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderDrawIndirect</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    public static void RenderPassEncoderDrawIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset) =>
        Backend.RenderPassEncoderDrawIndirect(renderPassEncoder, indirectBuffer, indirectOffset);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderEnd</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    public static void RenderPassEncoderEnd(RenderPassEncoder renderPassEncoder) =>
        Backend.RenderPassEncoderEnd(renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderEndOcclusionQuery</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    public static void RenderPassEncoderEndOcclusionQuery(RenderPassEncoder renderPassEncoder) =>
        Backend.RenderPassEncoderEndOcclusionQuery(renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderExecuteBundles</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="bundleCount">The number of elements in <c>bundles</c>.</param>
    /// <param name="bundles">The <c>bundles</c> argument.</param>
    public static void RenderPassEncoderExecuteBundles(RenderPassEncoder renderPassEncoder, nuint bundleCount, RenderBundle* bundles) =>
        Backend.RenderPassEncoderExecuteBundles(renderPassEncoder, bundleCount, bundles);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderInsertDebugMarker</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="markerLabel">The <c>markerLabel</c> argument.</param>
    public static void RenderPassEncoderInsertDebugMarker(RenderPassEncoder renderPassEncoder, StringView markerLabel) =>
        Backend.RenderPassEncoderInsertDebugMarker(renderPassEncoder, markerLabel);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderMultiDrawIndexedIndirect</c>.
    /// </summary>
    /// <param name="encoder">The <c>encoder</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="count">The <c>count</c> argument.</param>
    public static void RenderPassEncoderMultiDrawIndexedIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count) =>
        Backend.RenderPassEncoderMultiDrawIndexedIndirect(encoder, buffer, offset, count);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderMultiDrawIndexedIndirectCount</c>.
    /// </summary>
    /// <param name="encoder">The <c>encoder</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="countBuffer">The <c>countBuffer</c> argument.</param>
    /// <param name="countBufferOffset">The <c>countBufferOffset</c> argument.</param>
    /// <param name="maxCount">The <c>maxCount</c> argument.</param>
    public static void RenderPassEncoderMultiDrawIndexedIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount) =>
        Backend.RenderPassEncoderMultiDrawIndexedIndirectCount(encoder, buffer, offset, countBuffer, countBufferOffset, maxCount);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderMultiDrawIndirect</c>.
    /// </summary>
    /// <param name="encoder">The <c>encoder</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="count">The <c>count</c> argument.</param>
    public static void RenderPassEncoderMultiDrawIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count) =>
        Backend.RenderPassEncoderMultiDrawIndirect(encoder, buffer, offset, count);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderMultiDrawIndirectCount</c>.
    /// </summary>
    /// <param name="encoder">The <c>encoder</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="countBuffer">The <c>countBuffer</c> argument.</param>
    /// <param name="countBufferOffset">The <c>countBufferOffset</c> argument.</param>
    /// <param name="maxCount">The <c>maxCount</c> argument.</param>
    public static void RenderPassEncoderMultiDrawIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount) =>
        Backend.RenderPassEncoderMultiDrawIndirectCount(encoder, buffer, offset, countBuffer, countBufferOffset, maxCount);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderPopDebugGroup</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    public static void RenderPassEncoderPopDebugGroup(RenderPassEncoder renderPassEncoder) =>
        Backend.RenderPassEncoderPopDebugGroup(renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderPushDebugGroup</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="groupLabel">The <c>groupLabel</c> argument.</param>
    public static void RenderPassEncoderPushDebugGroup(RenderPassEncoder renderPassEncoder, StringView groupLabel) =>
        Backend.RenderPassEncoderPushDebugGroup(renderPassEncoder, groupLabel);

    /// <summary>
    /// Releases one reference to the <see cref="RenderPassEncoder" />; the object is destroyed when its last reference is released (<c>wgpuRenderPassEncoderRelease</c>).
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    public static void RenderPassEncoderRelease(RenderPassEncoder renderPassEncoder) =>
        Backend.RenderPassEncoderRelease(renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetBindGroup</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <param name="group">The <c>group</c> argument.</param>
    /// <param name="dynamicOffsetCount">The number of elements in <c>dynamicOffsets</c>.</param>
    /// <param name="dynamicOffsets">The <c>dynamicOffsets</c> argument.</param>
    public static void RenderPassEncoderSetBindGroup(RenderPassEncoder renderPassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets) =>
        Backend.RenderPassEncoderSetBindGroup(renderPassEncoder, groupIndex, group, dynamicOffsetCount, dynamicOffsets);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetBlendConstant</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="color">The RGBA blend constant. Represents an <c>f32</c> color using DoubleAsSupertype.</param>
    public static void RenderPassEncoderSetBlendConstant(RenderPassEncoder renderPassEncoder, Color* color) =>
        Backend.RenderPassEncoderSetBlendConstant(renderPassEncoder, color);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetImmediates</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void RenderPassEncoderSetImmediates(RenderPassEncoder renderPassEncoder, uint offset, void* data, nuint size) =>
        Backend.RenderPassEncoderSetImmediates(renderPassEncoder, offset, data, size);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetIndexBuffer</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="format">The <c>format</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void RenderPassEncoderSetIndexBuffer(RenderPassEncoder renderPassEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size) =>
        Backend.RenderPassEncoderSetIndexBuffer(renderPassEncoder, buffer, format, offset, size);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetLabel</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void RenderPassEncoderSetLabel(RenderPassEncoder renderPassEncoder, StringView label) =>
        Backend.RenderPassEncoderSetLabel(renderPassEncoder, label);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetPipeline</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="pipeline">The <c>pipeline</c> argument.</param>
    public static void RenderPassEncoderSetPipeline(RenderPassEncoder renderPassEncoder, RenderPipeline pipeline) =>
        Backend.RenderPassEncoderSetPipeline(renderPassEncoder, pipeline);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetScissorRect</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="x">The <c>x</c> argument.</param>
    /// <param name="y">The <c>y</c> argument.</param>
    /// <param name="width">The <c>width</c> argument.</param>
    /// <param name="height">The <c>height</c> argument.</param>
    public static void RenderPassEncoderSetScissorRect(RenderPassEncoder renderPassEncoder, uint x, uint y, uint width, uint height) =>
        Backend.RenderPassEncoderSetScissorRect(renderPassEncoder, x, y, width, height);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetStencilReference</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="reference">The <c>reference</c> argument.</param>
    public static void RenderPassEncoderSetStencilReference(RenderPassEncoder renderPassEncoder, uint reference) =>
        Backend.RenderPassEncoderSetStencilReference(renderPassEncoder, reference);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetVertexBuffer</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="slot">The <c>slot</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    public static void RenderPassEncoderSetVertexBuffer(RenderPassEncoder renderPassEncoder, uint slot, Buffer buffer, ulong offset, ulong size) =>
        Backend.RenderPassEncoderSetVertexBuffer(renderPassEncoder, slot, buffer, offset, size);

    /// <summary>
    /// <para>
    /// Sets the viewport of the draws that follow: the rectangle of the attachments, in pixels, that they fill, and the range
    /// that their depths are mapped to.
    /// </para>
    /// <para>
    /// If any argument is non-finite, produces a NonFiniteFloatValueError.
    /// </para>
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="x">The <c>x</c> argument.</param>
    /// <param name="y">The <c>y</c> argument.</param>
    /// <param name="width">The <c>width</c> argument.</param>
    /// <param name="height">The <c>height</c> argument.</param>
    /// <param name="minDepth">The <c>minDepth</c> argument.</param>
    /// <param name="maxDepth">The <c>maxDepth</c> argument.</param>
    public static void RenderPassEncoderSetViewport(RenderPassEncoder renderPassEncoder, float x, float y, float width, float height, float minDepth, float maxDepth) =>
        Backend.RenderPassEncoderSetViewport(renderPassEncoder, x, y, width, height, minDepth, maxDepth);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderWriteTimestamp</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The <c>renderPassEncoder</c> argument.</param>
    /// <param name="querySet">The <c>querySet</c> argument.</param>
    /// <param name="queryIndex">The <c>queryIndex</c> argument.</param>
    public static void RenderPassEncoderWriteTimestamp(RenderPassEncoder renderPassEncoder, QuerySet querySet, uint queryIndex) =>
        Backend.RenderPassEncoderWriteTimestamp(renderPassEncoder, querySet, queryIndex);

    /// <summary>
    /// Adds one reference to the <see cref="RenderPipeline" /> (<c>wgpuRenderPipelineAddRef</c>).
    /// </summary>
    /// <param name="renderPipeline">The object.</param>
    public static void RenderPipelineAddRef(RenderPipeline renderPipeline) =>
        Backend.RenderPipelineAddRef(renderPipeline);

    /// <summary>
    /// Calls <c>wgpuRenderPipelineGetBindGroupLayout</c>.
    /// </summary>
    /// <param name="renderPipeline">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <returns>The value <c>wgpuRenderPipelineGetBindGroupLayout</c> returns.</returns>
    public static BindGroupLayout RenderPipelineGetBindGroupLayout(RenderPipeline renderPipeline, uint groupIndex) =>
        Backend.RenderPipelineGetBindGroupLayout(renderPipeline, groupIndex);

    /// <summary>
    /// Releases one reference to the <see cref="RenderPipeline" />; the object is destroyed when its last reference is released (<c>wgpuRenderPipelineRelease</c>).
    /// </summary>
    /// <param name="renderPipeline">The object.</param>
    public static void RenderPipelineRelease(RenderPipeline renderPipeline) =>
        Backend.RenderPipelineRelease(renderPipeline);

    /// <summary>
    /// Calls <c>wgpuRenderPipelineSetLabel</c>.
    /// </summary>
    /// <param name="renderPipeline">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void RenderPipelineSetLabel(RenderPipeline renderPipeline, StringView label) =>
        Backend.RenderPipelineSetLabel(renderPipeline, label);

    /// <summary>
    /// Adds one reference to the <see cref="Sampler" /> (<c>wgpuSamplerAddRef</c>).
    /// </summary>
    /// <param name="sampler">The object.</param>
    public static void SamplerAddRef(Sampler sampler) =>
        Backend.SamplerAddRef(sampler);

    /// <summary>
    /// Releases one reference to the <see cref="Sampler" />; the object is destroyed when its last reference is released (<c>wgpuSamplerRelease</c>).
    /// </summary>
    /// <param name="sampler">The object.</param>
    public static void SamplerRelease(Sampler sampler) =>
        Backend.SamplerRelease(sampler);

    /// <summary>
    /// Calls <c>wgpuSamplerSetLabel</c>.
    /// </summary>
    /// <param name="sampler">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void SamplerSetLabel(Sampler sampler, StringView label) =>
        Backend.SamplerSetLabel(sampler, label);

    /// <summary>
    /// Calls <c>wgpuSetLogCallback</c>.
    /// </summary>
    /// <param name="callback">The <c>callback</c> argument.</param>
    /// <param name="userdata">The <c>userdata</c> argument.</param>
    public static void SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback, void* userdata) =>
        Backend.SetLogCallback(callback, userdata);

    /// <summary>
    /// Calls <c>wgpuSetLogLevel</c>.
    /// </summary>
    /// <param name="level">The <c>level</c> argument.</param>
    public static void SetLogLevel(LogLevel level) =>
        Backend.SetLogLevel(level);

    /// <summary>
    /// Adds one reference to the <see cref="ShaderModule" /> (<c>wgpuShaderModuleAddRef</c>).
    /// </summary>
    /// <param name="shaderModule">The object.</param>
    public static void ShaderModuleAddRef(ShaderModule shaderModule) =>
        Backend.ShaderModuleAddRef(shaderModule);

    /// <summary>
    /// Calls <c>wgpuShaderModuleGetCompilationInfo</c>.
    /// </summary>
    /// <param name="shaderModule">The object.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    public static Future ShaderModuleGetCompilationInfo(ShaderModule shaderModule, CompilationInfoCallbackInfo callbackInfo) =>
        Backend.ShaderModuleGetCompilationInfo(shaderModule, callbackInfo);

    /// <summary>
    /// Releases one reference to the <see cref="ShaderModule" />; the object is destroyed when its last reference is released (<c>wgpuShaderModuleRelease</c>).
    /// </summary>
    /// <param name="shaderModule">The object.</param>
    public static void ShaderModuleRelease(ShaderModule shaderModule) =>
        Backend.ShaderModuleRelease(shaderModule);

    /// <summary>
    /// Calls <c>wgpuShaderModuleSetLabel</c>.
    /// </summary>
    /// <param name="shaderModule">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void ShaderModuleSetLabel(ShaderModule shaderModule, StringView label) =>
        Backend.ShaderModuleSetLabel(shaderModule, label);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="supportedFeatures">The struct whose API-allocated members are freed.</param>
    public static void SupportedFeaturesFreeMembers(SupportedFeatures supportedFeatures) =>
        Backend.SupportedFeaturesFreeMembers(supportedFeatures);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="supportedInstanceFeatures">The struct whose API-allocated members are freed.</param>
    public static void SupportedInstanceFeaturesFreeMembers(SupportedInstanceFeatures supportedInstanceFeatures) =>
        Backend.SupportedInstanceFeaturesFreeMembers(supportedInstanceFeatures);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="supportedWGSLLanguageFeatures">The struct whose API-allocated members are freed.</param>
    public static void SupportedWGSLLanguageFeaturesFreeMembers(SupportedWGSLLanguageFeatures supportedWGSLLanguageFeatures) =>
        Backend.SupportedWGSLLanguageFeaturesFreeMembers(supportedWGSLLanguageFeatures);

    /// <summary>
    /// Adds one reference to the <see cref="Surface" /> (<c>wgpuSurfaceAddRef</c>).
    /// </summary>
    /// <param name="surface">The object.</param>
    public static void SurfaceAddRef(Surface surface) =>
        Backend.SurfaceAddRef(surface);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="surfaceCapabilities">The struct whose API-allocated members are freed.</param>
    public static void SurfaceCapabilitiesFreeMembers(SurfaceCapabilities surfaceCapabilities) =>
        Backend.SurfaceCapabilitiesFreeMembers(surfaceCapabilities);

    /// <summary>
    /// <para>
    /// Configures parameters for rendering to <c>surface</c>.
    /// Produces a DeviceError for all content-timeline errors defined by the WebGPU specification.
    /// </para>
    /// <para>
    /// See Surface Configuration for more details.
    /// </para>
    /// </summary>
    /// <param name="surface">The object.</param>
    /// <param name="config">The new configuration to use.</param>
    public static void SurfaceConfigure(Surface surface, SurfaceConfiguration* config) =>
        Backend.SurfaceConfigure(surface, config);

    /// <summary>
    /// Provides information on how <c>adapter</c> is able to use <c>surface</c>.
    /// See Surface Capabilities for more details.
    /// </summary>
    /// <param name="surface">The object.</param>
    /// <param name="adapter">The <see cref="Adapter" /> to get capabilities for presenting to this <see cref="Surface" />.</param>
    /// <param name="capabilities">
    /// The structure to fill capabilities in.
    /// It may contain memory allocations so <see cref="WebGpu.SurfaceCapabilitiesFreeMembers" /> must be called to avoid memory leaks.
    /// </param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    public static Status SurfaceGetCapabilities(Surface surface, Adapter adapter, SurfaceCapabilities* capabilities) =>
        Backend.SurfaceGetCapabilities(surface, adapter, capabilities);

    /// <summary>
    /// <para>
    /// Returns the <see cref="Texture" /> to render to <c>surface</c> this frame along with metadata on the frame.
    /// Returns <c>NULL</c> and <see cref="SurfaceGetCurrentTextureStatus.Error" /> if the surface is not configured.
    /// </para>
    /// <para>
    /// Waits until the window system has an image for the window. While it holds them back, the call gives up after a time
    /// limit (a second on Linux and macOS) with <see cref="SurfaceGetCurrentTextureStatus.Timeout" /> and no texture.
    /// </para>
    /// <para>
    /// See Surface Presenting for more details.
    /// </para>
    /// </summary>
    /// <param name="surface">The object.</param>
    /// <param name="surfaceTexture">The structure to fill the <see cref="Texture" /> and metadata in.</param>
    public static void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* surfaceTexture) =>
        Backend.SurfaceGetCurrentTexture(surface, surfaceTexture);

    /// <summary>
    /// Shows <c>surface</c>'s current texture to the user.
    /// See Surface Presenting for more details.
    /// </summary>
    /// <param name="surface">The object.</param>
    /// <returns>Returns <see cref="Status.Error" /> if the surface doesn't have a current texture.</returns>
    public static Status SurfacePresent(Surface surface) =>
        Backend.SurfacePresent(surface);

    /// <summary>
    /// Releases one reference to the <see cref="Surface" />; the object is destroyed when its last reference is released (<c>wgpuSurfaceRelease</c>).
    /// </summary>
    /// <param name="surface">The object.</param>
    public static void SurfaceRelease(Surface surface) =>
        Backend.SurfaceRelease(surface);

    /// <summary>
    /// Modifies the label used to refer to <c>surface</c>.
    /// </summary>
    /// <param name="surface">The object.</param>
    /// <param name="label">The new label.</param>
    public static void SurfaceSetLabel(Surface surface, StringView label) =>
        Backend.SurfaceSetLabel(surface, label);

    /// <summary>
    /// Removes the configuration for <c>surface</c>.
    /// See Surface Configuration for more details.
    /// </summary>
    /// <param name="surface">The object.</param>
    public static void SurfaceUnconfigure(Surface surface) =>
        Backend.SurfaceUnconfigure(surface);

    /// <summary>
    /// Adds one reference to the <see cref="Texture" /> (<c>wgpuTextureAddRef</c>).
    /// </summary>
    /// <param name="texture">The object.</param>
    public static void TextureAddRef(Texture texture) =>
        Backend.TextureAddRef(texture);

    /// <summary>
    /// Calls <c>wgpuTextureCreateView</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuTextureCreateView</c> returns.</returns>
    public static TextureView TextureCreateView(Texture texture, TextureViewDescriptor* descriptor) =>
        Backend.TextureCreateView(texture, descriptor);

    /// <summary>
    /// Calls <c>wgpuTextureDestroy</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    public static void TextureDestroy(Texture texture) =>
        Backend.TextureDestroy(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetDepthOrArrayLayers</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetDepthOrArrayLayers</c> returns.</returns>
    public static uint TextureGetDepthOrArrayLayers(Texture texture) =>
        Backend.TextureGetDepthOrArrayLayers(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetDimension</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetDimension</c> returns.</returns>
    public static TextureDimension TextureGetDimension(Texture texture) =>
        Backend.TextureGetDimension(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetFormat</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetFormat</c> returns.</returns>
    public static TextureFormat TextureGetFormat(Texture texture) =>
        Backend.TextureGetFormat(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetHeight</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetHeight</c> returns.</returns>
    public static uint TextureGetHeight(Texture texture) =>
        Backend.TextureGetHeight(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetMipLevelCount</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetMipLevelCount</c> returns.</returns>
    public static uint TextureGetMipLevelCount(Texture texture) =>
        Backend.TextureGetMipLevelCount(texture);

    /// <summary>
    /// <para>
    /// Returns the backend-native <c>id&lt;MTLTexture&gt;</c> as an opaque pointer.
    /// </para>
    /// <para>
    /// The returned pointer is borrowed and remains valid only while <c>texture</c> is alive.
    /// Ownership is retained by the library; callers must not release or destroy it.
    /// Returns NULL when the active backend is not Metal or when the handle is unavailable.
    /// </para>
    /// </summary>
    /// <param name="texture">The <c>texture</c> argument.</param>
    /// <returns>The value <c>wgpuTextureGetNativeMetalTexture</c> returns.</returns>
    public static void* TextureGetNativeMetalTexture(Texture texture) =>
        Backend.TextureGetNativeMetalTexture(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetSampleCount</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetSampleCount</c> returns.</returns>
    public static uint TextureGetSampleCount(Texture texture) =>
        Backend.TextureGetSampleCount(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetTextureBindingViewDimension</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetTextureBindingViewDimension</c> returns.</returns>
    public static TextureViewDimension TextureGetTextureBindingViewDimension(Texture texture) =>
        Backend.TextureGetTextureBindingViewDimension(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetUsage</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetUsage</c> returns.</returns>
    public static TextureUsage TextureGetUsage(Texture texture) =>
        Backend.TextureGetUsage(texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetWidth</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetWidth</c> returns.</returns>
    public static uint TextureGetWidth(Texture texture) =>
        Backend.TextureGetWidth(texture);

    /// <summary>
    /// Releases one reference to the <see cref="Texture" />; the object is destroyed when its last reference is released (<c>wgpuTextureRelease</c>).
    /// </summary>
    /// <param name="texture">The object.</param>
    public static void TextureRelease(Texture texture) =>
        Backend.TextureRelease(texture);

    /// <summary>
    /// Calls <c>wgpuTextureSetLabel</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void TextureSetLabel(Texture texture, StringView label) =>
        Backend.TextureSetLabel(texture, label);

    /// <summary>
    /// Adds one reference to the <see cref="TextureView" /> (<c>wgpuTextureViewAddRef</c>).
    /// </summary>
    /// <param name="textureView">The object.</param>
    public static void TextureViewAddRef(TextureView textureView) =>
        Backend.TextureViewAddRef(textureView);

    /// <summary>
    /// Releases one reference to the <see cref="TextureView" />; the object is destroyed when its last reference is released (<c>wgpuTextureViewRelease</c>).
    /// </summary>
    /// <param name="textureView">The object.</param>
    public static void TextureViewRelease(TextureView textureView) =>
        Backend.TextureViewRelease(textureView);

    /// <summary>
    /// Calls <c>wgpuTextureViewSetLabel</c>.
    /// </summary>
    /// <param name="textureView">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    public static void TextureViewSetLabel(TextureView textureView, StringView label) =>
        Backend.TextureViewSetLabel(textureView, label);
}
