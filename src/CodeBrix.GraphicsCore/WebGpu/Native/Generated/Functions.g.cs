using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Every function the CodeBrixSkia native library exports, one <c>LibraryImport</c> per C function,
/// named as the C function without its <c>wgpu</c> prefix. All parameters are blittable and passed
/// exactly as the C declaration passes them; nothing is marshalled.
/// </summary>
public static unsafe partial class WebGpu
{
    /// <summary>
    /// Adds one reference to the <see cref="Adapter" /> (<c>wgpuAdapterAddRef</c>).
    /// </summary>
    /// <param name="adapter">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterAddRef")]
    public static partial void AdapterAddRef(Adapter adapter);

    /// <summary>
    /// Get the list of <see cref="FeatureName" /> values supported by the adapter.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="features">The <c>features</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterGetFeatures")]
    public static partial void AdapterGetFeatures(Adapter adapter, SupportedFeatures* features);

    /// <summary>
    /// Calls <c>wgpuAdapterGetInfo</c>.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="info">The <c>info</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterGetInfo")]
    public static partial Status AdapterGetInfo(Adapter adapter, AdapterInfo* info);

    /// <summary>
    /// Calls <c>wgpuAdapterGetLimits</c>.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="limits">The <c>limits</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterGetLimits")]
    public static partial Status AdapterGetLimits(Adapter adapter, Limits* limits);

    /// <summary>
    /// Calls <c>wgpuAdapterHasFeature</c>.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="feature">The <c>feature</c> argument.</param>
    /// <returns>The value <c>wgpuAdapterHasFeature</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterHasFeature")]
    public static partial uint AdapterHasFeature(Adapter adapter, FeatureName feature);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="adapterInfo">The struct whose API-allocated members are freed.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterInfoFreeMembers")]
    public static partial void AdapterInfoFreeMembers(AdapterInfo adapterInfo);

    /// <summary>
    /// Releases one reference to the <see cref="Adapter" />; the object is destroyed when its last reference is released (<c>wgpuAdapterRelease</c>).
    /// </summary>
    /// <param name="adapter">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterRelease")]
    public static partial void AdapterRelease(Adapter adapter);

    /// <summary>
    /// Calls <c>wgpuAdapterRequestDevice</c>.
    /// </summary>
    /// <param name="adapter">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuAdapterRequestDevice")]
    public static partial Future AdapterRequestDevice(Adapter adapter, DeviceDescriptor* descriptor, RequestDeviceCallbackInfo callbackInfo);

    /// <summary>
    /// Adds one reference to the <see cref="BindGroup" /> (<c>wgpuBindGroupAddRef</c>).
    /// </summary>
    /// <param name="bindGroup">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupAddRef")]
    public static partial void BindGroupAddRef(BindGroup bindGroup);

    /// <summary>
    /// Adds one reference to the <see cref="BindGroupLayout" /> (<c>wgpuBindGroupLayoutAddRef</c>).
    /// </summary>
    /// <param name="bindGroupLayout">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupLayoutAddRef")]
    public static partial void BindGroupLayoutAddRef(BindGroupLayout bindGroupLayout);

    /// <summary>
    /// Releases one reference to the <see cref="BindGroupLayout" />; the object is destroyed when its last reference is released (<c>wgpuBindGroupLayoutRelease</c>).
    /// </summary>
    /// <param name="bindGroupLayout">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupLayoutRelease")]
    public static partial void BindGroupLayoutRelease(BindGroupLayout bindGroupLayout);

    /// <summary>
    /// Calls <c>wgpuBindGroupLayoutSetLabel</c>.
    /// </summary>
    /// <param name="bindGroupLayout">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupLayoutSetLabel")]
    public static partial void BindGroupLayoutSetLabel(BindGroupLayout bindGroupLayout, StringView label);

    /// <summary>
    /// Releases one reference to the <see cref="BindGroup" />; the object is destroyed when its last reference is released (<c>wgpuBindGroupRelease</c>).
    /// </summary>
    /// <param name="bindGroup">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupRelease")]
    public static partial void BindGroupRelease(BindGroup bindGroup);

    /// <summary>
    /// Calls <c>wgpuBindGroupSetLabel</c>.
    /// </summary>
    /// <param name="bindGroup">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBindGroupSetLabel")]
    public static partial void BindGroupSetLabel(BindGroup bindGroup, StringView label);

    /// <summary>
    /// Adds one reference to the <see cref="Buffer" /> (<c>wgpuBufferAddRef</c>).
    /// </summary>
    /// <param name="buffer">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferAddRef")]
    public static partial void BufferAddRef(Buffer buffer);

    /// <summary>
    /// Calls <c>wgpuBufferDestroy</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferDestroy")]
    public static partial void BufferDestroy(Buffer buffer);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetConstMappedRange")]
    public static partial void* BufferGetConstMappedRange(Buffer buffer, nuint offset, nuint size);

    /// <summary>
    /// Calls <c>wgpuBufferGetMapState</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <returns>The value <c>wgpuBufferGetMapState</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetMapState")]
    public static partial BufferMapState BufferGetMapState(Buffer buffer);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetMappedRange")]
    public static partial void* BufferGetMappedRange(Buffer buffer, nuint offset, nuint size);

    /// <summary>
    /// Calls <c>wgpuBufferGetSize</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <returns>The value <c>wgpuBufferGetSize</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetSize")]
    public static partial ulong BufferGetSize(Buffer buffer);

    /// <summary>
    /// Calls <c>wgpuBufferGetUsage</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <returns>The value <c>wgpuBufferGetUsage</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferGetUsage")]
    public static partial BufferUsage BufferGetUsage(Buffer buffer);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferMapAsync")]
    public static partial Future BufferMapAsync(Buffer buffer, MapMode mode, nuint offset, nuint size, BufferMapCallbackInfo callbackInfo);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferReadMappedRange")]
    public static partial Status BufferReadMappedRange(Buffer buffer, nuint offset, void* data, nuint size);

    /// <summary>
    /// Releases one reference to the <see cref="Buffer" />; the object is destroyed when its last reference is released (<c>wgpuBufferRelease</c>).
    /// </summary>
    /// <param name="buffer">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferRelease")]
    public static partial void BufferRelease(Buffer buffer);

    /// <summary>
    /// Calls <c>wgpuBufferSetLabel</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferSetLabel")]
    public static partial void BufferSetLabel(Buffer buffer, StringView label);

    /// <summary>
    /// Calls <c>wgpuBufferUnmap</c>.
    /// </summary>
    /// <param name="buffer">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferUnmap")]
    public static partial void BufferUnmap(Buffer buffer);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuBufferWriteMappedRange")]
    public static partial Status BufferWriteMappedRange(Buffer buffer, nuint offset, void* data, nuint size);

    /// <summary>
    /// Fills <see cref="CodebrixDownlevelCapabilities" /> for an adapter.
    /// </summary>
    /// <param name="adapter">The adapter.</param>
    /// <param name="capabilities">Receives the capabilities.</param>
    /// <returns><c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> for a null adapter or output.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixAdapterGetDownlevelCapabilities")]
    public static partial Status CodebrixAdapterGetDownlevelCapabilities(Adapter adapter, CodebrixDownlevelCapabilities* capabilities);

    /// <summary>
    /// Fills <see cref="CodebrixTextureFormatFeatures" /> for one format on an adapter. Works for every format
    /// the library knows, including ones whose feature (e.g. a compressed family) the adapter lacks - then
    /// the usages are empty.
    /// </summary>
    /// <param name="adapter">The adapter.</param>
    /// <param name="format">The format.</param>
    /// <param name="features">Receives the format's capabilities.</param>
    /// <returns><c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> for a null adapter or output or an unknown format.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixAdapterGetTextureFormatFeatures")]
    public static partial Status CodebrixAdapterGetTextureFormatFeatures(Adapter adapter, TextureFormat format, CodebrixTextureFormatFeatures* features);

    /// <summary>
    /// Declares that the whole texture is to be in <c>state</c> from here on. Dawn tracks texture states and
    /// records every layout transition itself, so the call only checks its arguments and records nothing.
    /// Kept so that code written for engines that need explicit transitions runs unchanged.
    /// </summary>
    /// <param name="commandEncoder">The encoder to record into (not inside a pass).</param>
    /// <param name="texture">The texture.</param>
    /// <param name="state">The target state.</param>
    /// <returns><c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> when the texture's usage does not permit <c>state</c>.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixCommandEncoderTransitionTexture")]
    public static partial Status CodebrixCommandEncoderTransitionTexture(CommandEncoder commandEncoder, Texture texture, CodebrixTextureState state);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceAddFaultListener")]
    public static partial ulong CodebrixDeviceAddFaultListener(Device device, CodebrixFaultCallbacks* callbacks);

    /// <summary>
    /// Would wrap an application-owned <c>ID3D12Resource</c> as a texture. Not available with this engine on
    /// any platform it is built for: always returns NULL.
    /// </summary>
    /// <param name="device">The device, which must be on Direct3D 12.</param>
    /// <param name="resource"><c>ID3D12Resource*</c>.</param>
    /// <param name="descriptor">Describes the resource.</param>
    /// <param name="initialState">The state the resource is in now.</param>
    /// <returns>The texture, or NULL on failure.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceCreateTextureFromD3d12Resource")]
    public static partial Texture CodebrixDeviceCreateTextureFromD3d12Resource(Device device, void* resource, TextureDescriptor* descriptor, CodebrixTextureState initialState);

    /// <summary>
    /// Would wrap an application-owned <c>id&lt;MTLTexture&gt;</c> as a texture. Not available with this engine on any
    /// platform it is built for: always returns NULL.
    /// </summary>
    /// <param name="device">The device, which must be on Metal.</param>
    /// <param name="texture"><c>id&lt;MTLTexture&gt;</c>.</param>
    /// <param name="descriptor">Describes the texture.</param>
    /// <param name="initialState">Ignored on Metal.</param>
    /// <returns>The texture, or NULL on failure.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceCreateTextureFromMetalTexture")]
    public static partial Texture CodebrixDeviceCreateTextureFromMetalTexture(Device device, void* texture, TextureDescriptor* descriptor, CodebrixTextureState initialState);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceCreateTextureFromVulkanImage")]
    public static partial Texture CodebrixDeviceCreateTextureFromVulkanImage(Device device, void* image, TextureDescriptor* descriptor, CodebrixTextureState initialState);

    /// <summary>
    /// The backend the device runs on. The same value <c>wgpuDeviceGetAdapterInfo</c> reports, without
    /// needing the adapter info.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <returns>The backend, or <c>WGPUBackendType_Undefined</c> for a null device.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceGetBackend")]
    public static partial BackendType CodebrixDeviceGetBackend(Device device);

    /// <summary>
    /// Fills <see cref="CodebrixD3d12DeviceInfo" /> for a device on the Direct3D 12 backend.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="info">Receives the Direct3D 12 objects.</param>
    /// <returns>
    /// <c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> when the device is not on Direct3D 12 or the library
    /// has no Direct3D 12 backend.
    /// </returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceGetD3d12Info")]
    public static partial Status CodebrixDeviceGetD3d12Info(Device device, CodebrixD3d12DeviceInfo* info);

    /// <summary>
    /// Fills <see cref="CodebrixVulkanDeviceInfo" /> for a device on the Vulkan backend.
    /// </summary>
    /// <param name="device">The device.</param>
    /// <param name="info">Receives the Vulkan objects.</param>
    /// <returns>
    /// <c>WGPUStatus_Success</c>, or <c>WGPUStatus_Error</c> when the device is not on Vulkan or the library has
    /// no Vulkan backend.
    /// </returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceGetVulkanInfo")]
    public static partial Status CodebrixDeviceGetVulkanInfo(Device device, CodebrixVulkanDeviceInfo* info);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDevicePoll")]
    public static partial Status CodebrixDevicePoll(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixDeviceRemoveFaultListener")]
    public static partial Status CodebrixDeviceRemoveFaultListener(Device device, ulong listenerId);

    /// <summary>
    /// Returns the <c>api_version</c> constant this library was built from. Call it before anything else and
    /// refuse the library if it is not the value this binding was generated from.
    /// </summary>
    /// <returns>CODEBRIX_API_VERSION.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixGetApiVersion")]
    public static partial uint CodebrixGetApiVersion();

    /// <summary>
    /// Fills <see cref="CodebrixBuildInfo" />. Never fails.
    /// </summary>
    /// <param name="info">Receives the build information.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixGetBuildInfo")]
    public static partial void CodebrixGetBuildInfo(CodebrixBuildInfo* info);

    /// <summary>
    /// What this library knows about one exported function: the function at <c>ordinal</c> in the function
    /// table (<c>WGPUCodebrixProcTable</c>; the ordinal is the entry's index, valid for the
    /// <c>WGPU_CODEBRIX_PROC_TABLE_SIGNATURE_HASH</c> of this library). Answered by the LOADED library from a
    /// table built with it, so a module asks the binary it runs on, not the header it was built with.
    /// </summary>
    /// <param name="ordinal">The function-table index.</param>
    /// <returns>The status; <c>WGPUCodebrixProcStatus_Unknown</c> for an ordinal outside the table.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixGetProcStatus")]
    public static partial CodebrixProcStatus CodebrixGetProcStatus(uint ordinal);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixGetStructLayout")]
    public static partial Status CodebrixGetStructLayout(StringView structName, nuint* size, nuint* alignment);

    /// <summary>
    /// Would opt the process in to IEEE floating point for every shader the Metal backend compiles. Dawn has
    /// no such switch: with this engine the call always returns <c>WGPUStatus_Error</c> and changes nothing. Kept
    /// so that code written for the call compiles.
    /// </summary>
    /// <param name="enabled">True for IEEE floating point; false for Metal's default fast math.</param>
    /// <returns><c>WGPUStatus_Success</c> on a build with the Metal backend (macOS); <c>WGPUStatus_Error</c> elsewhere.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixSetMetalPreciseMath")]
    public static partial Status CodebrixSetMetalPreciseMath(uint enabled);

    /// <summary>
    /// Fills <see cref="CodebrixD3d12TextureInfo" /> for a texture on the Direct3D 12 backend.
    /// </summary>
    /// <param name="texture">The texture.</param>
    /// <param name="info">Receives the Direct3D 12 resource.</param>
    /// <returns><c>WGPUStatus_Success</c> or <c>WGPUStatus_Error</c>.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixTextureGetD3d12Info")]
    public static partial Status CodebrixTextureGetD3d12Info(Texture texture, CodebrixD3d12TextureInfo* info);

    /// <summary>
    /// Fills <see cref="CodebrixVulkanTextureInfo" /> for a texture on the Vulkan backend. Needs Dawn's texture
    /// image accessor in the library (see <see cref="WebGpu.CodebrixGetProcStatus" />): without it the call fails.
    /// </summary>
    /// <param name="texture">The texture.</param>
    /// <param name="info">Receives the Vulkan image.</param>
    /// <returns><c>WGPUStatus_Success</c> or <c>WGPUStatus_Error</c>.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixTextureGetVulkanInfo")]
    public static partial Status CodebrixTextureGetVulkanInfo(Texture texture, CodebrixVulkanTextureInfo* info);

    /// <summary>
    /// Adds one reference to the <see cref="CommandBuffer" /> (<c>wgpuCommandBufferAddRef</c>).
    /// </summary>
    /// <param name="commandBuffer">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandBufferAddRef")]
    public static partial void CommandBufferAddRef(CommandBuffer commandBuffer);

    /// <summary>
    /// Releases one reference to the <see cref="CommandBuffer" />; the object is destroyed when its last reference is released (<c>wgpuCommandBufferRelease</c>).
    /// </summary>
    /// <param name="commandBuffer">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandBufferRelease")]
    public static partial void CommandBufferRelease(CommandBuffer commandBuffer);

    /// <summary>
    /// Calls <c>wgpuCommandBufferSetLabel</c>.
    /// </summary>
    /// <param name="commandBuffer">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandBufferSetLabel")]
    public static partial void CommandBufferSetLabel(CommandBuffer commandBuffer, StringView label);

    /// <summary>
    /// Adds one reference to the <see cref="CommandEncoder" /> (<c>wgpuCommandEncoderAddRef</c>).
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderAddRef")]
    public static partial void CommandEncoderAddRef(CommandEncoder commandEncoder);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderBeginComputePass</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuCommandEncoderBeginComputePass</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderBeginComputePass")]
    public static partial ComputePassEncoder CommandEncoderBeginComputePass(CommandEncoder commandEncoder, ComputePassDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderBeginRenderPass</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuCommandEncoderBeginRenderPass</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderBeginRenderPass")]
    public static partial RenderPassEncoder CommandEncoderBeginRenderPass(CommandEncoder commandEncoder, RenderPassDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderClearBuffer</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderClearBuffer")]
    public static partial void CommandEncoderClearBuffer(CommandEncoder commandEncoder, Buffer buffer, ulong offset, ulong size);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderCopyBufferToBuffer</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="source">The <c>source</c> argument.</param>
    /// <param name="sourceOffset">The <c>sourceOffset</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="destinationOffset">The <c>destinationOffset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderCopyBufferToBuffer")]
    public static partial void CommandEncoderCopyBufferToBuffer(CommandEncoder commandEncoder, Buffer source, ulong sourceOffset, Buffer destination, ulong destinationOffset, ulong size);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderCopyBufferToTexture</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="source">The <c>source</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="copySize">The <c>copySize</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderCopyBufferToTexture")]
    public static partial void CommandEncoderCopyBufferToTexture(CommandEncoder commandEncoder, TexelCopyBufferInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderCopyTextureToBuffer</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="source">The <c>source</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="copySize">The <c>copySize</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderCopyTextureToBuffer")]
    public static partial void CommandEncoderCopyTextureToBuffer(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyBufferInfo* destination, Extent3D* copySize);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderCopyTextureToTexture</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="source">The <c>source</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="copySize">The <c>copySize</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderCopyTextureToTexture")]
    public static partial void CommandEncoderCopyTextureToTexture(CommandEncoder commandEncoder, TexelCopyTextureInfo* source, TexelCopyTextureInfo* destination, Extent3D* copySize);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderFinish</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuCommandEncoderFinish</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderFinish")]
    public static partial CommandBuffer CommandEncoderFinish(CommandEncoder commandEncoder, CommandBufferDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderInsertDebugMarker</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="markerLabel">The <c>markerLabel</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderInsertDebugMarker")]
    public static partial void CommandEncoderInsertDebugMarker(CommandEncoder commandEncoder, StringView markerLabel);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderPopDebugGroup</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderPopDebugGroup")]
    public static partial void CommandEncoderPopDebugGroup(CommandEncoder commandEncoder);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderPushDebugGroup</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="groupLabel">The <c>groupLabel</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderPushDebugGroup")]
    public static partial void CommandEncoderPushDebugGroup(CommandEncoder commandEncoder, StringView groupLabel);

    /// <summary>
    /// Releases one reference to the <see cref="CommandEncoder" />; the object is destroyed when its last reference is released (<c>wgpuCommandEncoderRelease</c>).
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderRelease")]
    public static partial void CommandEncoderRelease(CommandEncoder commandEncoder);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderResolveQuerySet</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="querySet">The <c>querySet</c> argument.</param>
    /// <param name="firstQuery">The <c>firstQuery</c> argument.</param>
    /// <param name="queryCount">The <c>queryCount</c> argument.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="destinationOffset">The <c>destinationOffset</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderResolveQuerySet")]
    public static partial void CommandEncoderResolveQuerySet(CommandEncoder commandEncoder, QuerySet querySet, uint firstQuery, uint queryCount, Buffer destination, ulong destinationOffset);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderSetLabel</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderSetLabel")]
    public static partial void CommandEncoderSetLabel(CommandEncoder commandEncoder, StringView label);

    /// <summary>
    /// Calls <c>wgpuCommandEncoderWriteTimestamp</c>.
    /// </summary>
    /// <param name="commandEncoder">The object.</param>
    /// <param name="querySet">The <c>querySet</c> argument.</param>
    /// <param name="queryIndex">The <c>queryIndex</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCommandEncoderWriteTimestamp")]
    public static partial void CommandEncoderWriteTimestamp(CommandEncoder commandEncoder, QuerySet querySet, uint queryIndex);

    /// <summary>
    /// Adds one reference to the <see cref="ComputePassEncoder" /> (<c>wgpuComputePassEncoderAddRef</c>).
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderAddRef")]
    public static partial void ComputePassEncoderAddRef(ComputePassEncoder computePassEncoder);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderDispatchWorkgroups</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="workgroupCountX">The <c>workgroupCountX</c> argument.</param>
    /// <param name="workgroupCountY">The <c>workgroupCountY</c> argument.</param>
    /// <param name="workgroupCountZ">The <c>workgroupCountZ</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderDispatchWorkgroups")]
    public static partial void ComputePassEncoderDispatchWorkgroups(ComputePassEncoder computePassEncoder, uint workgroupCountX, uint workgroupCountY, uint workgroupCountZ);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderDispatchWorkgroupsIndirect</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderDispatchWorkgroupsIndirect")]
    public static partial void ComputePassEncoderDispatchWorkgroupsIndirect(ComputePassEncoder computePassEncoder, Buffer indirectBuffer, ulong indirectOffset);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderEnd</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderEnd")]
    public static partial void ComputePassEncoderEnd(ComputePassEncoder computePassEncoder);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderInsertDebugMarker</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="markerLabel">The <c>markerLabel</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderInsertDebugMarker")]
    public static partial void ComputePassEncoderInsertDebugMarker(ComputePassEncoder computePassEncoder, StringView markerLabel);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderPopDebugGroup</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderPopDebugGroup")]
    public static partial void ComputePassEncoderPopDebugGroup(ComputePassEncoder computePassEncoder);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderPushDebugGroup</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="groupLabel">The <c>groupLabel</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderPushDebugGroup")]
    public static partial void ComputePassEncoderPushDebugGroup(ComputePassEncoder computePassEncoder, StringView groupLabel);

    /// <summary>
    /// Releases one reference to the <see cref="ComputePassEncoder" />; the object is destroyed when its last reference is released (<c>wgpuComputePassEncoderRelease</c>).
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderRelease")]
    public static partial void ComputePassEncoderRelease(ComputePassEncoder computePassEncoder);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderSetBindGroup</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <param name="group">The <c>group</c> argument.</param>
    /// <param name="dynamicOffsetCount">The number of elements in <c>dynamicOffsets</c>.</param>
    /// <param name="dynamicOffsets">The <c>dynamicOffsets</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderSetBindGroup")]
    public static partial void ComputePassEncoderSetBindGroup(ComputePassEncoder computePassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderSetImmediates</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderSetImmediates")]
    public static partial void ComputePassEncoderSetImmediates(ComputePassEncoder computePassEncoder, uint offset, void* data, nuint size);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderSetLabel</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderSetLabel")]
    public static partial void ComputePassEncoderSetLabel(ComputePassEncoder computePassEncoder, StringView label);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderSetPipeline</c>.
    /// </summary>
    /// <param name="computePassEncoder">The object.</param>
    /// <param name="pipeline">The <c>pipeline</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderSetPipeline")]
    public static partial void ComputePassEncoderSetPipeline(ComputePassEncoder computePassEncoder, ComputePipeline pipeline);

    /// <summary>
    /// Calls <c>wgpuComputePassEncoderWriteTimestamp</c>.
    /// </summary>
    /// <param name="computePassEncoder">The <c>computePassEncoder</c> argument.</param>
    /// <param name="querySet">The <c>querySet</c> argument.</param>
    /// <param name="queryIndex">The <c>queryIndex</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePassEncoderWriteTimestamp")]
    public static partial void ComputePassEncoderWriteTimestamp(ComputePassEncoder computePassEncoder, QuerySet querySet, uint queryIndex);

    /// <summary>
    /// Adds one reference to the <see cref="ComputePipeline" /> (<c>wgpuComputePipelineAddRef</c>).
    /// </summary>
    /// <param name="computePipeline">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePipelineAddRef")]
    public static partial void ComputePipelineAddRef(ComputePipeline computePipeline);

    /// <summary>
    /// Calls <c>wgpuComputePipelineGetBindGroupLayout</c>.
    /// </summary>
    /// <param name="computePipeline">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <returns>The value <c>wgpuComputePipelineGetBindGroupLayout</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePipelineGetBindGroupLayout")]
    public static partial BindGroupLayout ComputePipelineGetBindGroupLayout(ComputePipeline computePipeline, uint groupIndex);

    /// <summary>
    /// Releases one reference to the <see cref="ComputePipeline" />; the object is destroyed when its last reference is released (<c>wgpuComputePipelineRelease</c>).
    /// </summary>
    /// <param name="computePipeline">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePipelineRelease")]
    public static partial void ComputePipelineRelease(ComputePipeline computePipeline);

    /// <summary>
    /// Calls <c>wgpuComputePipelineSetLabel</c>.
    /// </summary>
    /// <param name="computePipeline">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuComputePipelineSetLabel")]
    public static partial void ComputePipelineSetLabel(ComputePipeline computePipeline, StringView label);

    /// <summary>
    /// Create a WGPUInstance
    /// </summary>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuCreateInstance</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCreateInstance")]
    public static partial Instance CreateInstance(InstanceDescriptor* descriptor);

    /// <summary>
    /// Adds one reference to the <see cref="Device" /> (<c>wgpuDeviceAddRef</c>).
    /// </summary>
    /// <param name="device">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceAddRef")]
    public static partial void DeviceAddRef(Device device);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateBindGroup</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateBindGroup</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateBindGroup")]
    public static partial BindGroup DeviceCreateBindGroup(Device device, BindGroupDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateBindGroupLayout</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateBindGroupLayout</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateBindGroupLayout")]
    public static partial BindGroupLayout DeviceCreateBindGroupLayout(Device device, BindGroupLayoutDescriptor* descriptor);

    /// <summary>
    /// <para>
    /// TODO
    /// </para>
    /// <para>
    /// If <see cref="BufferDescriptor.MappedAtCreation" /> is <c>true</c> and the mapping allocation fails,
    /// returns <c>NULL</c>.
    /// </para>
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateBuffer</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateBuffer")]
    public static partial Buffer DeviceCreateBuffer(Device device, BufferDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateCommandEncoder</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateCommandEncoder</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateCommandEncoder")]
    public static partial CommandEncoder DeviceCreateCommandEncoder(Device device, CommandEncoderDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateComputePipeline</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateComputePipeline</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateComputePipeline")]
    public static partial ComputePipeline DeviceCreateComputePipeline(Device device, ComputePipelineDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateComputePipelineAsync</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateComputePipelineAsync")]
    public static partial Future DeviceCreateComputePipelineAsync(Device device, ComputePipelineDescriptor* descriptor, CreateComputePipelineAsyncCallbackInfo callbackInfo);

    /// <summary>
    /// Calls <c>wgpuDeviceCreatePipelineLayout</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreatePipelineLayout</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreatePipelineLayout")]
    public static partial PipelineLayout DeviceCreatePipelineLayout(Device device, PipelineLayoutDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateQuerySet</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateQuerySet</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateQuerySet")]
    public static partial QuerySet DeviceCreateQuerySet(Device device, QuerySetDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateRenderBundleEncoder</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateRenderBundleEncoder</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateRenderBundleEncoder")]
    public static partial RenderBundleEncoder DeviceCreateRenderBundleEncoder(Device device, RenderBundleEncoderDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateRenderPipeline</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateRenderPipeline</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateRenderPipeline")]
    public static partial RenderPipeline DeviceCreateRenderPipeline(Device device, RenderPipelineDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateRenderPipelineAsync</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateRenderPipelineAsync")]
    public static partial Future DeviceCreateRenderPipelineAsync(Device device, RenderPipelineDescriptor* descriptor, CreateRenderPipelineAsyncCallbackInfo callbackInfo);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateSampler</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateSampler</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateSampler")]
    public static partial Sampler DeviceCreateSampler(Device device, SamplerDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateShaderModule</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateShaderModule</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateShaderModule")]
    public static partial ShaderModule DeviceCreateShaderModule(Device device, ShaderModuleDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateShaderModuleSpirV</c>.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateShaderModuleSpirV</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateShaderModuleSpirV")]
    public static partial ShaderModule DeviceCreateShaderModuleSpirV(Device device, ShaderModuleDescriptorSpirV* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateShaderModuleTrusted</c>.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <param name="runtimeChecks">The <c>runtimeChecks</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateShaderModuleTrusted</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateShaderModuleTrusted")]
    public static partial ShaderModule DeviceCreateShaderModuleTrusted(Device device, ShaderModuleDescriptor* descriptor, ShaderRuntimeChecks runtimeChecks);

    /// <summary>
    /// Calls <c>wgpuDeviceCreateTexture</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceCreateTexture</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceCreateTexture")]
    public static partial Texture DeviceCreateTexture(Device device, TextureDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuDeviceDestroy</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceDestroy")]
    public static partial void DeviceDestroy(Device device);

    /// <summary>
    /// Calls <c>wgpuDeviceGetAdapterInfo</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="adapterInfo">The <c>adapterInfo</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetAdapterInfo")]
    public static partial Status DeviceGetAdapterInfo(Device device, AdapterInfo* adapterInfo);

    /// <summary>
    /// Get the list of <see cref="FeatureName" /> values supported by the device.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="features">The <c>features</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetFeatures")]
    public static partial void DeviceGetFeatures(Device device, SupportedFeatures* features);

    /// <summary>
    /// Calls <c>wgpuDeviceGetLimits</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="limits">The <c>limits</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetLimits")]
    public static partial Status DeviceGetLimits(Device device, Limits* limits);

    /// <summary>
    /// Calls <c>wgpuDeviceGetLostFuture</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <returns>The <see cref="Future" /> for the device-lost event of the device.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetLostFuture")]
    public static partial Future DeviceGetLostFuture(Device device);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetNativeMetalDevice")]
    public static partial void* DeviceGetNativeMetalDevice(Device device);

    /// <summary>
    /// Calls <c>wgpuDeviceGetQueue</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <returns>The value <c>wgpuDeviceGetQueue</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceGetQueue")]
    public static partial Queue DeviceGetQueue(Device device);

    /// <summary>
    /// Calls <c>wgpuDeviceHasFeature</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="feature">The <c>feature</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceHasFeature</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceHasFeature")]
    public static partial uint DeviceHasFeature(Device device, FeatureName feature);

    /// <summary>
    /// Returns true if the queue is empty, or false if there are more queue submissions still in flight.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <param name="wait">The <c>wait</c> argument.</param>
    /// <param name="submissionIndex">The <c>submissionIndex</c> argument.</param>
    /// <returns>The value <c>wgpuDevicePoll</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDevicePoll")]
    public static partial uint DevicePoll(Device device, uint wait, ulong* submissionIndex);

    /// <summary>
    /// Pops an error scope to the current thread's error scope stack,
    /// asynchronously returning the result. See ErrorScopes.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDevicePopErrorScope")]
    public static partial Future DevicePopErrorScope(Device device, PopErrorScopeCallbackInfo callbackInfo);

    /// <summary>
    /// Pushes an error scope to the current thread's error scope stack.
    /// See ErrorScopes.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="filter">The <c>filter</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDevicePushErrorScope")]
    public static partial void DevicePushErrorScope(Device device, ErrorFilter filter);

    /// <summary>
    /// Releases one reference to the <see cref="Device" />; the object is destroyed when its last reference is released (<c>wgpuDeviceRelease</c>).
    /// </summary>
    /// <param name="device">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceRelease")]
    public static partial void DeviceRelease(Device device);

    /// <summary>
    /// Calls <c>wgpuDeviceSetLabel</c>.
    /// </summary>
    /// <param name="device">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceSetLabel")]
    public static partial void DeviceSetLabel(Device device, StringView label);

    /// <summary>
    /// Would start a graphics-debugger capture. Not available with this engine: returns false and does
    /// nothing.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    /// <returns>The value <c>wgpuDeviceStartGraphicsDebuggerCapture</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceStartGraphicsDebuggerCapture")]
    public static partial uint DeviceStartGraphicsDebuggerCapture(Device device);

    /// <summary>
    /// Would stop a graphics-debugger capture. Not available with this engine: does nothing.
    /// </summary>
    /// <param name="device">The <c>device</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuDeviceStopGraphicsDebuggerCapture")]
    public static partial void DeviceStopGraphicsDebuggerCapture(Device device);

    /// <summary>
    /// Adds one reference to the <see cref="ExternalTexture" /> (<c>wgpuExternalTextureAddRef</c>).
    /// </summary>
    /// <param name="externalTexture">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuExternalTextureAddRef")]
    public static partial void ExternalTextureAddRef(ExternalTexture externalTexture);

    /// <summary>
    /// Releases one reference to the <see cref="ExternalTexture" />; the object is destroyed when its last reference is released (<c>wgpuExternalTextureRelease</c>).
    /// </summary>
    /// <param name="externalTexture">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuExternalTextureRelease")]
    public static partial void ExternalTextureRelease(ExternalTexture externalTexture);

    /// <summary>
    /// Calls <c>wgpuExternalTextureSetLabel</c>.
    /// </summary>
    /// <param name="externalTexture">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuExternalTextureSetLabel")]
    public static partial void ExternalTextureSetLabel(ExternalTexture externalTexture, StringView label);

    /// <summary>
    /// Get the list of <see cref="InstanceFeatureName" /> values supported by the instance.
    /// </summary>
    /// <param name="features">The <c>features</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuGetInstanceFeatures")]
    public static partial void GetInstanceFeatures(SupportedInstanceFeatures* features);

    /// <summary>
    /// Get the limits supported by the instance.
    /// </summary>
    /// <param name="limits">The <c>limits</c> argument.</param>
    /// <returns>Indicates if there was an OutStructChainError.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuGetInstanceLimits")]
    public static partial Status GetInstanceLimits(InstanceLimits* limits);

    /// <summary>
    /// Returns the "procedure address" (function pointer) of the named function.
    /// </summary>
    /// <param name="procName">The C name of the function, for example <c>wgpuCreateInstance</c>.</param>
    /// <returns>The function pointer, or null when the name is unknown. Cast it to the function's real signature.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuGetProcAddress")]
    public static partial delegate* unmanaged[Cdecl]<void> GetProcAddress(StringView procName);

    /// <summary>
    /// Returns the Skia milestone this library is built from, packed as wgpu-native packs its version
    /// (one byte per part, most significant first): 0x9F000000 is milestone 159.
    /// </summary>
    /// <returns>The value <c>wgpuGetVersion</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuGetVersion")]
    public static partial uint GetVersion();

    /// <summary>
    /// Check whether a particular <see cref="InstanceFeatureName" /> is supported by the instance.
    /// </summary>
    /// <param name="feature">The <c>feature</c> argument.</param>
    /// <returns>The value <c>wgpuHasInstanceFeature</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuHasInstanceFeature")]
    public static partial uint HasInstanceFeature(InstanceFeatureName feature);

    /// <summary>
    /// Adds one reference to the <see cref="Instance" /> (<c>wgpuInstanceAddRef</c>).
    /// </summary>
    /// <param name="instance">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceAddRef")]
    public static partial void InstanceAddRef(Instance instance);

    /// <summary>
    /// Creates a <see cref="Surface" />, see Surface Creation for more details.
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="descriptor">The description of the <see cref="Surface" /> to create.</param>
    /// <returns>A new <see cref="Surface" /> for this descriptor (or an error <see cref="Surface" />).</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceCreateSurface")]
    public static partial Surface InstanceCreateSurface(Instance instance, SurfaceDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuInstanceEnumerateAdapters</c>.
    /// </summary>
    /// <param name="instance">The <c>instance</c> argument.</param>
    /// <param name="options">The <c>options</c> argument.</param>
    /// <param name="adapters">The <c>adapters</c> argument.</param>
    /// <returns>The value <c>wgpuInstanceEnumerateAdapters</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceEnumerateAdapters")]
    public static partial nuint InstanceEnumerateAdapters(Instance instance, InstanceEnumerateAdapterOptions* options, Adapter* adapters);

    /// <summary>
    /// Get the list of <see cref="WGSLLanguageFeatureName" /> values supported by the instance.
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="features">The <c>features</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceGetWGSLLanguageFeatures")]
    public static partial void InstanceGetWGSLLanguageFeatures(Instance instance, SupportedWGSLLanguageFeatures* features);

    /// <summary>
    /// Calls <c>wgpuInstanceHasWGSLLanguageFeature</c>.
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="feature">The <c>feature</c> argument.</param>
    /// <returns>The value <c>wgpuInstanceHasWGSLLanguageFeature</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceHasWGSLLanguageFeature")]
    public static partial uint InstanceHasWGSLLanguageFeature(Instance instance, WGSLLanguageFeatureName feature);

    /// <summary>
    /// <para>
    /// Processes asynchronous events on this <c>WGPUInstance</c>, calling any callbacks for asynchronous operations created with <see cref="CallbackMode.AllowProcessEvents" />.
    /// </para>
    /// <para>
    /// See Process Events for more information.
    /// </para>
    /// </summary>
    /// <param name="instance">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceProcessEvents")]
    public static partial void InstanceProcessEvents(Instance instance);

    /// <summary>
    /// Releases one reference to the <see cref="Instance" />; the object is destroyed when its last reference is released (<c>wgpuInstanceRelease</c>).
    /// </summary>
    /// <param name="instance">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceRelease")]
    public static partial void InstanceRelease(Instance instance);

    /// <summary>
    /// Calls <c>wgpuInstanceRequestAdapter</c>.
    /// </summary>
    /// <param name="instance">The object.</param>
    /// <param name="options">The <c>options</c> argument.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceRequestAdapter")]
    public static partial Future InstanceRequestAdapter(Instance instance, RequestAdapterOptions* options, RequestAdapterCallbackInfo callbackInfo);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuInstanceWaitAny")]
    public static partial WaitStatus InstanceWaitAny(Instance instance, nuint futureCount, FutureWaitInfo* futures, ulong timeoutNS);

    /// <summary>
    /// Adds one reference to the <see cref="PipelineLayout" /> (<c>wgpuPipelineLayoutAddRef</c>).
    /// </summary>
    /// <param name="pipelineLayout">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuPipelineLayoutAddRef")]
    public static partial void PipelineLayoutAddRef(PipelineLayout pipelineLayout);

    /// <summary>
    /// Releases one reference to the <see cref="PipelineLayout" />; the object is destroyed when its last reference is released (<c>wgpuPipelineLayoutRelease</c>).
    /// </summary>
    /// <param name="pipelineLayout">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuPipelineLayoutRelease")]
    public static partial void PipelineLayoutRelease(PipelineLayout pipelineLayout);

    /// <summary>
    /// Calls <c>wgpuPipelineLayoutSetLabel</c>.
    /// </summary>
    /// <param name="pipelineLayout">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuPipelineLayoutSetLabel")]
    public static partial void PipelineLayoutSetLabel(PipelineLayout pipelineLayout, StringView label);

    /// <summary>
    /// Adds one reference to the <see cref="QuerySet" /> (<c>wgpuQuerySetAddRef</c>).
    /// </summary>
    /// <param name="querySet">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetAddRef")]
    public static partial void QuerySetAddRef(QuerySet querySet);

    /// <summary>
    /// Calls <c>wgpuQuerySetDestroy</c>.
    /// </summary>
    /// <param name="querySet">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetDestroy")]
    public static partial void QuerySetDestroy(QuerySet querySet);

    /// <summary>
    /// Calls <c>wgpuQuerySetGetCount</c>.
    /// </summary>
    /// <param name="querySet">The object.</param>
    /// <returns>The value <c>wgpuQuerySetGetCount</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetGetCount")]
    public static partial uint QuerySetGetCount(QuerySet querySet);

    /// <summary>
    /// Calls <c>wgpuQuerySetGetType</c>.
    /// </summary>
    /// <param name="querySet">The object.</param>
    /// <returns>The value <c>wgpuQuerySetGetType</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetGetType")]
    public static partial QueryType QuerySetGetType(QuerySet querySet);

    /// <summary>
    /// Releases one reference to the <see cref="QuerySet" />; the object is destroyed when its last reference is released (<c>wgpuQuerySetRelease</c>).
    /// </summary>
    /// <param name="querySet">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetRelease")]
    public static partial void QuerySetRelease(QuerySet querySet);

    /// <summary>
    /// Calls <c>wgpuQuerySetSetLabel</c>.
    /// </summary>
    /// <param name="querySet">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQuerySetSetLabel")]
    public static partial void QuerySetSetLabel(QuerySet querySet, StringView label);

    /// <summary>
    /// Adds one reference to the <see cref="Queue" /> (<c>wgpuQueueAddRef</c>).
    /// </summary>
    /// <param name="queue">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueAddRef")]
    public static partial void QueueAddRef(Queue queue);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueGetNativeMetalCommandQueue")]
    public static partial void* QueueGetNativeMetalCommandQueue(Queue queue);

    /// <summary>
    /// Returns the number of nanoseconds per timestamp-query tick: always 1.0 with this engine, which
    /// resolves timestamp queries to nanoseconds.
    /// </summary>
    /// <param name="queue">The <c>queue</c> argument.</param>
    /// <returns>The value <c>wgpuQueueGetTimestampPeriod</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueGetTimestampPeriod")]
    public static partial float QueueGetTimestampPeriod(Queue queue);

    /// <summary>
    /// Calls <c>wgpuQueueOnSubmittedWorkDone</c>.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueOnSubmittedWorkDone")]
    public static partial Future QueueOnSubmittedWorkDone(Queue queue, QueueWorkDoneCallbackInfo callbackInfo);

    /// <summary>
    /// Releases one reference to the <see cref="Queue" />; the object is destroyed when its last reference is released (<c>wgpuQueueRelease</c>).
    /// </summary>
    /// <param name="queue">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueRelease")]
    public static partial void QueueRelease(Queue queue);

    /// <summary>
    /// Calls <c>wgpuQueueSetLabel</c>.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueSetLabel")]
    public static partial void QueueSetLabel(Queue queue, StringView label);

    /// <summary>
    /// Calls <c>wgpuQueueSubmit</c>.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="commandCount">The number of elements in <c>commands</c>.</param>
    /// <param name="commands">The <c>commands</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueSubmit")]
    public static partial void QueueSubmit(Queue queue, nuint commandCount, CommandBuffer* commands);

    /// <summary>
    /// Identifies a particular call to queue_submit_for_index and can be used with device_poll.
    /// </summary>
    /// <param name="queue">The <c>queue</c> argument.</param>
    /// <param name="commandCount">The number of elements in <c>commands</c>.</param>
    /// <param name="commands">The <c>commands</c> argument.</param>
    /// <returns>The value <c>wgpuQueueSubmitForIndex</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueSubmitForIndex")]
    public static partial ulong QueueSubmitForIndex(Queue queue, nuint commandCount, CommandBuffer* commands);

    /// <summary>
    /// Produces a DeviceError both content-timeline (<c>size</c> alignment) and device-timeline
    /// errors defined by the WebGPU specification.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="bufferOffset">The <c>bufferOffset</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueWriteBuffer")]
    public static partial void QueueWriteBuffer(Queue queue, Buffer buffer, ulong bufferOffset, void* data, nuint size);

    /// <summary>
    /// Calls <c>wgpuQueueWriteTexture</c>.
    /// </summary>
    /// <param name="queue">The object.</param>
    /// <param name="destination">The <c>destination</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="dataSize">The <c>dataSize</c> argument.</param>
    /// <param name="dataLayout">The <c>dataLayout</c> argument.</param>
    /// <param name="writeSize">The <c>writeSize</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuQueueWriteTexture")]
    public static partial void QueueWriteTexture(Queue queue, TexelCopyTextureInfo* destination, void* data, nuint dataSize, TexelCopyBufferLayout* dataLayout, Extent3D* writeSize);

    /// <summary>
    /// Adds one reference to the <see cref="RenderBundle" /> (<c>wgpuRenderBundleAddRef</c>).
    /// </summary>
    /// <param name="renderBundle">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleAddRef")]
    public static partial void RenderBundleAddRef(RenderBundle renderBundle);

    /// <summary>
    /// Adds one reference to the <see cref="RenderBundleEncoder" /> (<c>wgpuRenderBundleEncoderAddRef</c>).
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderAddRef")]
    public static partial void RenderBundleEncoderAddRef(RenderBundleEncoder renderBundleEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderDraw</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="vertexCount">The <c>vertexCount</c> argument.</param>
    /// <param name="instanceCount">The <c>instanceCount</c> argument.</param>
    /// <param name="firstVertex">The <c>firstVertex</c> argument.</param>
    /// <param name="firstInstance">The <c>firstInstance</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderDraw")]
    public static partial void RenderBundleEncoderDraw(RenderBundleEncoder renderBundleEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderDrawIndexed</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="indexCount">The <c>indexCount</c> argument.</param>
    /// <param name="instanceCount">The <c>instanceCount</c> argument.</param>
    /// <param name="firstIndex">The <c>firstIndex</c> argument.</param>
    /// <param name="baseVertex">The <c>baseVertex</c> argument.</param>
    /// <param name="firstInstance">The <c>firstInstance</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderDrawIndexed")]
    public static partial void RenderBundleEncoderDrawIndexed(RenderBundleEncoder renderBundleEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderDrawIndexedIndirect</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderDrawIndexedIndirect")]
    public static partial void RenderBundleEncoderDrawIndexedIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderDrawIndirect</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderDrawIndirect")]
    public static partial void RenderBundleEncoderDrawIndirect(RenderBundleEncoder renderBundleEncoder, Buffer indirectBuffer, ulong indirectOffset);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderFinish</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuRenderBundleEncoderFinish</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderFinish")]
    public static partial RenderBundle RenderBundleEncoderFinish(RenderBundleEncoder renderBundleEncoder, RenderBundleDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderInsertDebugMarker</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="markerLabel">The <c>markerLabel</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderInsertDebugMarker")]
    public static partial void RenderBundleEncoderInsertDebugMarker(RenderBundleEncoder renderBundleEncoder, StringView markerLabel);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderPopDebugGroup</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderPopDebugGroup")]
    public static partial void RenderBundleEncoderPopDebugGroup(RenderBundleEncoder renderBundleEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderPushDebugGroup</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="groupLabel">The <c>groupLabel</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderPushDebugGroup")]
    public static partial void RenderBundleEncoderPushDebugGroup(RenderBundleEncoder renderBundleEncoder, StringView groupLabel);

    /// <summary>
    /// Releases one reference to the <see cref="RenderBundleEncoder" />; the object is destroyed when its last reference is released (<c>wgpuRenderBundleEncoderRelease</c>).
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderRelease")]
    public static partial void RenderBundleEncoderRelease(RenderBundleEncoder renderBundleEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetBindGroup</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <param name="group">The <c>group</c> argument.</param>
    /// <param name="dynamicOffsetCount">The number of elements in <c>dynamicOffsets</c>.</param>
    /// <param name="dynamicOffsets">The <c>dynamicOffsets</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetBindGroup")]
    public static partial void RenderBundleEncoderSetBindGroup(RenderBundleEncoder renderBundleEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetImmediates</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetImmediates")]
    public static partial void RenderBundleEncoderSetImmediates(RenderBundleEncoder renderBundleEncoder, uint offset, void* data, nuint size);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetIndexBuffer</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="format">The <c>format</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetIndexBuffer")]
    public static partial void RenderBundleEncoderSetIndexBuffer(RenderBundleEncoder renderBundleEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetLabel</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetLabel")]
    public static partial void RenderBundleEncoderSetLabel(RenderBundleEncoder renderBundleEncoder, StringView label);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetPipeline</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="pipeline">The <c>pipeline</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetPipeline")]
    public static partial void RenderBundleEncoderSetPipeline(RenderBundleEncoder renderBundleEncoder, RenderPipeline pipeline);

    /// <summary>
    /// Calls <c>wgpuRenderBundleEncoderSetVertexBuffer</c>.
    /// </summary>
    /// <param name="renderBundleEncoder">The object.</param>
    /// <param name="slot">The <c>slot</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleEncoderSetVertexBuffer")]
    public static partial void RenderBundleEncoderSetVertexBuffer(RenderBundleEncoder renderBundleEncoder, uint slot, Buffer buffer, ulong offset, ulong size);

    /// <summary>
    /// Releases one reference to the <see cref="RenderBundle" />; the object is destroyed when its last reference is released (<c>wgpuRenderBundleRelease</c>).
    /// </summary>
    /// <param name="renderBundle">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleRelease")]
    public static partial void RenderBundleRelease(RenderBundle renderBundle);

    /// <summary>
    /// Calls <c>wgpuRenderBundleSetLabel</c>.
    /// </summary>
    /// <param name="renderBundle">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderBundleSetLabel")]
    public static partial void RenderBundleSetLabel(RenderBundle renderBundle, StringView label);

    /// <summary>
    /// Adds one reference to the <see cref="RenderPassEncoder" /> (<c>wgpuRenderPassEncoderAddRef</c>).
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderAddRef")]
    public static partial void RenderPassEncoderAddRef(RenderPassEncoder renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderBeginOcclusionQuery</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="queryIndex">The <c>queryIndex</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderBeginOcclusionQuery")]
    public static partial void RenderPassEncoderBeginOcclusionQuery(RenderPassEncoder renderPassEncoder, uint queryIndex);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderDraw</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="vertexCount">The <c>vertexCount</c> argument.</param>
    /// <param name="instanceCount">The <c>instanceCount</c> argument.</param>
    /// <param name="firstVertex">The <c>firstVertex</c> argument.</param>
    /// <param name="firstInstance">The <c>firstInstance</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderDraw")]
    public static partial void RenderPassEncoderDraw(RenderPassEncoder renderPassEncoder, uint vertexCount, uint instanceCount, uint firstVertex, uint firstInstance);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderDrawIndexed</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="indexCount">The <c>indexCount</c> argument.</param>
    /// <param name="instanceCount">The <c>instanceCount</c> argument.</param>
    /// <param name="firstIndex">The <c>firstIndex</c> argument.</param>
    /// <param name="baseVertex">The <c>baseVertex</c> argument.</param>
    /// <param name="firstInstance">The <c>firstInstance</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderDrawIndexed")]
    public static partial void RenderPassEncoderDrawIndexed(RenderPassEncoder renderPassEncoder, uint indexCount, uint instanceCount, uint firstIndex, int baseVertex, uint firstInstance);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderDrawIndexedIndirect</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderDrawIndexedIndirect")]
    public static partial void RenderPassEncoderDrawIndexedIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderDrawIndirect</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="indirectBuffer">The <c>indirectBuffer</c> argument.</param>
    /// <param name="indirectOffset">The <c>indirectOffset</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderDrawIndirect")]
    public static partial void RenderPassEncoderDrawIndirect(RenderPassEncoder renderPassEncoder, Buffer indirectBuffer, ulong indirectOffset);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderEnd</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderEnd")]
    public static partial void RenderPassEncoderEnd(RenderPassEncoder renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderEndOcclusionQuery</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderEndOcclusionQuery")]
    public static partial void RenderPassEncoderEndOcclusionQuery(RenderPassEncoder renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderExecuteBundles</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="bundleCount">The number of elements in <c>bundles</c>.</param>
    /// <param name="bundles">The <c>bundles</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderExecuteBundles")]
    public static partial void RenderPassEncoderExecuteBundles(RenderPassEncoder renderPassEncoder, nuint bundleCount, RenderBundle* bundles);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderInsertDebugMarker</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="markerLabel">The <c>markerLabel</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderInsertDebugMarker")]
    public static partial void RenderPassEncoderInsertDebugMarker(RenderPassEncoder renderPassEncoder, StringView markerLabel);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderMultiDrawIndexedIndirect</c>.
    /// </summary>
    /// <param name="encoder">The <c>encoder</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="count">The <c>count</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect")]
    public static partial void RenderPassEncoderMultiDrawIndexedIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderMultiDrawIndexedIndirectCount</c>.
    /// </summary>
    /// <param name="encoder">The <c>encoder</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="countBuffer">The <c>countBuffer</c> argument.</param>
    /// <param name="countBufferOffset">The <c>countBufferOffset</c> argument.</param>
    /// <param name="maxCount">The <c>maxCount</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderMultiDrawIndexedIndirectCount")]
    public static partial void RenderPassEncoderMultiDrawIndexedIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderMultiDrawIndirect</c>.
    /// </summary>
    /// <param name="encoder">The <c>encoder</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="count">The <c>count</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuCodebrixRenderPassEncoderMultiDrawIndirect")]
    public static partial void RenderPassEncoderMultiDrawIndirect(RenderPassEncoder encoder, Buffer buffer, ulong offset, uint count);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderMultiDrawIndirectCount</c>.
    /// </summary>
    /// <param name="encoder">The <c>encoder</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="countBuffer">The <c>countBuffer</c> argument.</param>
    /// <param name="countBufferOffset">The <c>countBufferOffset</c> argument.</param>
    /// <param name="maxCount">The <c>maxCount</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderMultiDrawIndirectCount")]
    public static partial void RenderPassEncoderMultiDrawIndirectCount(RenderPassEncoder encoder, Buffer buffer, ulong offset, Buffer countBuffer, ulong countBufferOffset, uint maxCount);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderPopDebugGroup</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderPopDebugGroup")]
    public static partial void RenderPassEncoderPopDebugGroup(RenderPassEncoder renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderPushDebugGroup</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="groupLabel">The <c>groupLabel</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderPushDebugGroup")]
    public static partial void RenderPassEncoderPushDebugGroup(RenderPassEncoder renderPassEncoder, StringView groupLabel);

    /// <summary>
    /// Releases one reference to the <see cref="RenderPassEncoder" />; the object is destroyed when its last reference is released (<c>wgpuRenderPassEncoderRelease</c>).
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderRelease")]
    public static partial void RenderPassEncoderRelease(RenderPassEncoder renderPassEncoder);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetBindGroup</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <param name="group">The <c>group</c> argument.</param>
    /// <param name="dynamicOffsetCount">The number of elements in <c>dynamicOffsets</c>.</param>
    /// <param name="dynamicOffsets">The <c>dynamicOffsets</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetBindGroup")]
    public static partial void RenderPassEncoderSetBindGroup(RenderPassEncoder renderPassEncoder, uint groupIndex, BindGroup group, nuint dynamicOffsetCount, uint* dynamicOffsets);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetBlendConstant</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="color">The RGBA blend constant. Represents an <c>f32</c> color using DoubleAsSupertype.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetBlendConstant")]
    public static partial void RenderPassEncoderSetBlendConstant(RenderPassEncoder renderPassEncoder, Color* color);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetImmediates</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="data">The <c>data</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetImmediates")]
    public static partial void RenderPassEncoderSetImmediates(RenderPassEncoder renderPassEncoder, uint offset, void* data, nuint size);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetIndexBuffer</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="format">The <c>format</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetIndexBuffer")]
    public static partial void RenderPassEncoderSetIndexBuffer(RenderPassEncoder renderPassEncoder, Buffer buffer, IndexFormat format, ulong offset, ulong size);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetLabel</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetLabel")]
    public static partial void RenderPassEncoderSetLabel(RenderPassEncoder renderPassEncoder, StringView label);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetPipeline</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="pipeline">The <c>pipeline</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetPipeline")]
    public static partial void RenderPassEncoderSetPipeline(RenderPassEncoder renderPassEncoder, RenderPipeline pipeline);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetScissorRect</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="x">The <c>x</c> argument.</param>
    /// <param name="y">The <c>y</c> argument.</param>
    /// <param name="width">The <c>width</c> argument.</param>
    /// <param name="height">The <c>height</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetScissorRect")]
    public static partial void RenderPassEncoderSetScissorRect(RenderPassEncoder renderPassEncoder, uint x, uint y, uint width, uint height);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetStencilReference</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="reference">The <c>reference</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetStencilReference")]
    public static partial void RenderPassEncoderSetStencilReference(RenderPassEncoder renderPassEncoder, uint reference);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderSetVertexBuffer</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The object.</param>
    /// <param name="slot">The <c>slot</c> argument.</param>
    /// <param name="buffer">The <c>buffer</c> argument.</param>
    /// <param name="offset">The <c>offset</c> argument.</param>
    /// <param name="size">The <c>size</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetVertexBuffer")]
    public static partial void RenderPassEncoderSetVertexBuffer(RenderPassEncoder renderPassEncoder, uint slot, Buffer buffer, ulong offset, ulong size);

    /// <summary>
    /// <para>
    /// TODO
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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderSetViewport")]
    public static partial void RenderPassEncoderSetViewport(RenderPassEncoder renderPassEncoder, float x, float y, float width, float height, float minDepth, float maxDepth);

    /// <summary>
    /// Calls <c>wgpuRenderPassEncoderWriteTimestamp</c>.
    /// </summary>
    /// <param name="renderPassEncoder">The <c>renderPassEncoder</c> argument.</param>
    /// <param name="querySet">The <c>querySet</c> argument.</param>
    /// <param name="queryIndex">The <c>queryIndex</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPassEncoderWriteTimestamp")]
    public static partial void RenderPassEncoderWriteTimestamp(RenderPassEncoder renderPassEncoder, QuerySet querySet, uint queryIndex);

    /// <summary>
    /// Adds one reference to the <see cref="RenderPipeline" /> (<c>wgpuRenderPipelineAddRef</c>).
    /// </summary>
    /// <param name="renderPipeline">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPipelineAddRef")]
    public static partial void RenderPipelineAddRef(RenderPipeline renderPipeline);

    /// <summary>
    /// Calls <c>wgpuRenderPipelineGetBindGroupLayout</c>.
    /// </summary>
    /// <param name="renderPipeline">The object.</param>
    /// <param name="groupIndex">The <c>groupIndex</c> argument.</param>
    /// <returns>The value <c>wgpuRenderPipelineGetBindGroupLayout</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPipelineGetBindGroupLayout")]
    public static partial BindGroupLayout RenderPipelineGetBindGroupLayout(RenderPipeline renderPipeline, uint groupIndex);

    /// <summary>
    /// Releases one reference to the <see cref="RenderPipeline" />; the object is destroyed when its last reference is released (<c>wgpuRenderPipelineRelease</c>).
    /// </summary>
    /// <param name="renderPipeline">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPipelineRelease")]
    public static partial void RenderPipelineRelease(RenderPipeline renderPipeline);

    /// <summary>
    /// Calls <c>wgpuRenderPipelineSetLabel</c>.
    /// </summary>
    /// <param name="renderPipeline">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuRenderPipelineSetLabel")]
    public static partial void RenderPipelineSetLabel(RenderPipeline renderPipeline, StringView label);

    /// <summary>
    /// Adds one reference to the <see cref="Sampler" /> (<c>wgpuSamplerAddRef</c>).
    /// </summary>
    /// <param name="sampler">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSamplerAddRef")]
    public static partial void SamplerAddRef(Sampler sampler);

    /// <summary>
    /// Releases one reference to the <see cref="Sampler" />; the object is destroyed when its last reference is released (<c>wgpuSamplerRelease</c>).
    /// </summary>
    /// <param name="sampler">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSamplerRelease")]
    public static partial void SamplerRelease(Sampler sampler);

    /// <summary>
    /// Calls <c>wgpuSamplerSetLabel</c>.
    /// </summary>
    /// <param name="sampler">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSamplerSetLabel")]
    public static partial void SamplerSetLabel(Sampler sampler, StringView label);

    /// <summary>
    /// Calls <c>wgpuSetLogCallback</c>.
    /// </summary>
    /// <param name="callback">The <c>callback</c> argument.</param>
    /// <param name="userdata">The <c>userdata</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSetLogCallback")]
    public static partial void SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback, void* userdata);

    /// <summary>
    /// Calls <c>wgpuSetLogLevel</c>.
    /// </summary>
    /// <param name="level">The <c>level</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSetLogLevel")]
    public static partial void SetLogLevel(LogLevel level);

    /// <summary>
    /// Adds one reference to the <see cref="ShaderModule" /> (<c>wgpuShaderModuleAddRef</c>).
    /// </summary>
    /// <param name="shaderModule">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuShaderModuleAddRef")]
    public static partial void ShaderModuleAddRef(ShaderModule shaderModule);

    /// <summary>
    /// Calls <c>wgpuShaderModuleGetCompilationInfo</c>.
    /// </summary>
    /// <param name="shaderModule">The object.</param>
    /// <param name="callbackInfo">How and when the result is delivered.</param>
    /// <returns>The future that completes when the callback has been called.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuShaderModuleGetCompilationInfo")]
    public static partial Future ShaderModuleGetCompilationInfo(ShaderModule shaderModule, CompilationInfoCallbackInfo callbackInfo);

    /// <summary>
    /// Releases one reference to the <see cref="ShaderModule" />; the object is destroyed when its last reference is released (<c>wgpuShaderModuleRelease</c>).
    /// </summary>
    /// <param name="shaderModule">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuShaderModuleRelease")]
    public static partial void ShaderModuleRelease(ShaderModule shaderModule);

    /// <summary>
    /// Calls <c>wgpuShaderModuleSetLabel</c>.
    /// </summary>
    /// <param name="shaderModule">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuShaderModuleSetLabel")]
    public static partial void ShaderModuleSetLabel(ShaderModule shaderModule, StringView label);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="supportedFeatures">The struct whose API-allocated members are freed.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSupportedFeaturesFreeMembers")]
    public static partial void SupportedFeaturesFreeMembers(SupportedFeatures supportedFeatures);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="supportedInstanceFeatures">The struct whose API-allocated members are freed.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSupportedInstanceFeaturesFreeMembers")]
    public static partial void SupportedInstanceFeaturesFreeMembers(SupportedInstanceFeatures supportedInstanceFeatures);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="supportedWGSLLanguageFeatures">The struct whose API-allocated members are freed.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSupportedWGSLLanguageFeaturesFreeMembers")]
    public static partial void SupportedWGSLLanguageFeaturesFreeMembers(SupportedWGSLLanguageFeatures supportedWGSLLanguageFeatures);

    /// <summary>
    /// Adds one reference to the <see cref="Surface" /> (<c>wgpuSurfaceAddRef</c>).
    /// </summary>
    /// <param name="surface">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceAddRef")]
    public static partial void SurfaceAddRef(Surface surface);

    /// <summary>
    /// Frees members which were allocated by the API.
    /// </summary>
    /// <param name="surfaceCapabilities">The struct whose API-allocated members are freed.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceCapabilitiesFreeMembers")]
    public static partial void SurfaceCapabilitiesFreeMembers(SurfaceCapabilities surfaceCapabilities);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceConfigure")]
    public static partial void SurfaceConfigure(Surface surface, SurfaceConfiguration* config);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceGetCapabilities")]
    public static partial Status SurfaceGetCapabilities(Surface surface, Adapter adapter, SurfaceCapabilities* capabilities);

    /// <summary>
    /// <para>
    /// Returns the <see cref="Texture" /> to render to <c>surface</c> this frame along with metadata on the frame.
    /// Returns <c>NULL</c> and <see cref="SurfaceGetCurrentTextureStatus.Error" /> if the surface is not configured.
    /// </para>
    /// <para>
    /// See Surface Presenting for more details.
    /// </para>
    /// </summary>
    /// <param name="surface">The object.</param>
    /// <param name="surfaceTexture">The structure to fill the <see cref="Texture" /> and metadata in.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceGetCurrentTexture")]
    public static partial void SurfaceGetCurrentTexture(Surface surface, SurfaceTexture* surfaceTexture);

    /// <summary>
    /// Shows <c>surface</c>'s current texture to the user.
    /// See Surface Presenting for more details.
    /// </summary>
    /// <param name="surface">The object.</param>
    /// <returns>Returns <see cref="Status.Error" /> if the surface doesn't have a current texture.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfacePresent")]
    public static partial Status SurfacePresent(Surface surface);

    /// <summary>
    /// Releases one reference to the <see cref="Surface" />; the object is destroyed when its last reference is released (<c>wgpuSurfaceRelease</c>).
    /// </summary>
    /// <param name="surface">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceRelease")]
    public static partial void SurfaceRelease(Surface surface);

    /// <summary>
    /// Modifies the label used to refer to <c>surface</c>.
    /// </summary>
    /// <param name="surface">The object.</param>
    /// <param name="label">The new label.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceSetLabel")]
    public static partial void SurfaceSetLabel(Surface surface, StringView label);

    /// <summary>
    /// Removes the configuration for <c>surface</c>.
    /// See Surface Configuration for more details.
    /// </summary>
    /// <param name="surface">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuSurfaceUnconfigure")]
    public static partial void SurfaceUnconfigure(Surface surface);

    /// <summary>
    /// Adds one reference to the <see cref="Texture" /> (<c>wgpuTextureAddRef</c>).
    /// </summary>
    /// <param name="texture">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureAddRef")]
    public static partial void TextureAddRef(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureCreateView</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <param name="descriptor">The <c>descriptor</c> argument.</param>
    /// <returns>The value <c>wgpuTextureCreateView</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureCreateView")]
    public static partial TextureView TextureCreateView(Texture texture, TextureViewDescriptor* descriptor);

    /// <summary>
    /// Calls <c>wgpuTextureDestroy</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureDestroy")]
    public static partial void TextureDestroy(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetDepthOrArrayLayers</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetDepthOrArrayLayers</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetDepthOrArrayLayers")]
    public static partial uint TextureGetDepthOrArrayLayers(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetDimension</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetDimension</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetDimension")]
    public static partial TextureDimension TextureGetDimension(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetFormat</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetFormat</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetFormat")]
    public static partial TextureFormat TextureGetFormat(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetHeight</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetHeight</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetHeight")]
    public static partial uint TextureGetHeight(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetMipLevelCount</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetMipLevelCount</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetMipLevelCount")]
    public static partial uint TextureGetMipLevelCount(Texture texture);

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
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetNativeMetalTexture")]
    public static partial void* TextureGetNativeMetalTexture(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetSampleCount</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetSampleCount</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetSampleCount")]
    public static partial uint TextureGetSampleCount(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetTextureBindingViewDimension</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetTextureBindingViewDimension</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetTextureBindingViewDimension")]
    public static partial TextureViewDimension TextureGetTextureBindingViewDimension(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetUsage</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetUsage</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetUsage")]
    public static partial TextureUsage TextureGetUsage(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureGetWidth</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <returns>The value <c>wgpuTextureGetWidth</c> returns.</returns>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureGetWidth")]
    public static partial uint TextureGetWidth(Texture texture);

    /// <summary>
    /// Releases one reference to the <see cref="Texture" />; the object is destroyed when its last reference is released (<c>wgpuTextureRelease</c>).
    /// </summary>
    /// <param name="texture">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureRelease")]
    public static partial void TextureRelease(Texture texture);

    /// <summary>
    /// Calls <c>wgpuTextureSetLabel</c>.
    /// </summary>
    /// <param name="texture">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureSetLabel")]
    public static partial void TextureSetLabel(Texture texture, StringView label);

    /// <summary>
    /// Adds one reference to the <see cref="TextureView" /> (<c>wgpuTextureViewAddRef</c>).
    /// </summary>
    /// <param name="textureView">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureViewAddRef")]
    public static partial void TextureViewAddRef(TextureView textureView);

    /// <summary>
    /// Releases one reference to the <see cref="TextureView" />; the object is destroyed when its last reference is released (<c>wgpuTextureViewRelease</c>).
    /// </summary>
    /// <param name="textureView">The object.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureViewRelease")]
    public static partial void TextureViewRelease(TextureView textureView);

    /// <summary>
    /// Calls <c>wgpuTextureViewSetLabel</c>.
    /// </summary>
    /// <param name="textureView">The object.</param>
    /// <param name="label">The <c>label</c> argument.</param>
    [LibraryImport("CodeBrixSkia", EntryPoint = "wgpuTextureViewSetLabel")]
    public static partial void TextureViewSetLabel(TextureView textureView, StringView label);
}
