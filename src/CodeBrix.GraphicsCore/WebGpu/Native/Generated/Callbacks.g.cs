using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// The callback-info struct of <c>WGPUBufferMapCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPUBufferMapCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPUBufferMapCallback)(status, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct BufferMapCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<MapAsyncStatus, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPUCompilationInfoCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPUCompilationInfoCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPUCompilationInfoCallback)(status, compilationInfo, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct CompilationInfoCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<CompilationInfoRequestStatus, CompilationInfo*, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPUCreateComputePipelineAsyncCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPUCreateComputePipelineAsyncCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPUCreateComputePipelineAsyncCallback)(status, pipeline, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct CreateComputePipelineAsyncCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<CreatePipelineAsyncStatus, ComputePipeline, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPUCreateRenderPipelineAsyncCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPUCreateRenderPipelineAsyncCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPUCreateRenderPipelineAsyncCallback)(status, pipeline, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct CreateRenderPipelineAsyncCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<CreatePipelineAsyncStatus, RenderPipeline, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPUDeviceLostCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPUDeviceLostCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPUDeviceLostCallback)(device, reason, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct DeviceLostCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<Device*, DeviceLostReason, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPUPopErrorScopeCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPUPopErrorScopeCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPUPopErrorScopeCallback)(status, type, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct PopErrorScopeCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<PopErrorScopeStatus, ErrorType, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPUQueueWorkDoneCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPUQueueWorkDoneCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPUQueueWorkDoneCallback)(status, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct QueueWorkDoneCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<QueueWorkDoneStatus, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPURequestAdapterCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPURequestAdapterCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPURequestAdapterCallback)(status, adapter, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct RequestAdapterCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<RequestAdapterStatus, Adapter, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPURequestDeviceCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPURequestDeviceCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPURequestDeviceCallback)(status, device, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct RequestDeviceCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// Controls when the callback may be called. Has no default.
    /// </summary>
    public CallbackMode Mode;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<RequestDeviceStatus, Device, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}

/// <summary>
/// The callback-info struct of <c>WGPUUncapturedErrorCallback</c>.
/// </summary>
/// <remarks>C type: <c>WGPUUncapturedErrorCallbackInfo</c>. The callback is a Cdecl function: <c>void (*WGPUUncapturedErrorCallback)(device, type, message, userdata1, userdata2)</c>.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct UncapturedErrorCallbackInfo
{
    /// <summary>
    /// Pointer to the first extension struct, or null.
    /// </summary>
    public ChainedStruct* NextInChain;

    /// <summary>
    /// The callback: an <c>UnmanagedCallersOnly</c> Cdecl function.
    /// </summary>
    public delegate* unmanaged[Cdecl]<Device*, ErrorType, StringView, void*, void*, void> Callback;

    /// <summary>
    /// Passed back to the callback as its first user data pointer.
    /// </summary>
    public void* Userdata1;

    /// <summary>
    /// Passed back to the callback as its second user data pointer.
    /// </summary>
    public void* Userdata2;
}
