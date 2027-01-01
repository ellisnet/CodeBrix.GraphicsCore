using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Engine = CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// The function table for native modules (<see cref="CodeBrixWebGpuNative.GetProcTable" />), and the addresses
/// <see cref="WebGpu.Native.WebGpu.GetProcAddress" /> gives. It is the main library's table: its functions, its order, its
/// contract version, never the longer one of the engine.
/// </summary>
/// <remarks>
/// <para>
/// A function that <see cref="AndroidWebGpu" /> only passes on is the engine's own in the table. Every other one is an entry
/// point in C#, which makes the call as an application would make it. So a native module cannot reach a function of
/// <see cref="SharedGpuCalls" /> past the object that receives those calls. tools/native-layer/android_webgpu.py writes the
/// entry points and decides which functions have one.
/// </para>
/// <para>
/// No exception leaves an entry point, which would end the process: it is reported, and the function returns what the C
/// function returns when it fails. The entry points are static methods for native callers, so nothing has to be kept
/// alive, and a callback is passed on as the function pointer that it is.
/// </para>
/// </remarks>
internal static unsafe partial class NativeModuleCalls
{
    /// <summary>Builds the table, in memory that is never freed. The engine must be loaded.</summary>
    /// <returns>The table.</returns>
    /// <exception cref="WgpuException">The engine lacks a function of its own table.</exception>
    public static CodebrixProcTable* CreateTable()
    {
        Engine.CodebrixProcTable* engine;
        try
        {
            engine = Engine.CodeBrixWebGpuNative.GetProcTable();
        }
        catch (Engine.WgpuException exception)
        {
            throw new WgpuException(exception.Message, exception);
        }

        CodebrixProcTable* table = (CodebrixProcTable*)NativeMemory.AlignedAlloc((nuint)sizeof(CodebrixProcTable), 16);
        NativeMemory.Clear(table, (nuint)sizeof(CodebrixProcTable));
        table->Size = (uint)sizeof(CodebrixProcTable);
        table->ApiVersion = Constants.ApiVersion;
        table->FunctionCount = CodebrixProcTable.EntryCount;
        table->Reserved = 0;
        table->SignatureHash = CodebrixProcTable.ExpectedSignatureHash;
        Fill(table, engine);
        return table;
    }

    /// <summary>The functions of a table, in the order of <see cref="CodebrixProcTable.Symbols" />.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The first of them.</returns>
    public static nint* Entries(CodebrixProcTable* table) => (nint*)((byte*)table + CodebrixProcTable.HeaderSize);

    private static void Report(string function, Exception exception) =>
        UncapturedErrorLog.Write("A native module's call of " + function + " failed: " + exception.Message);

    // What a caller looks at after a failure, besides the value that is returned. The names and parameters are those of the
    // functions; the script has the entry points call these methods.

    // A caller that waits for the callback would wait forever. The engine was not reached: once it is, nothing throws.
    private static void AdapterRequestDeviceFailed(Adapter adapter, DeviceDescriptor* descriptor, RequestDeviceCallbackInfo callbackInfo)
    {
        if (callbackInfo.Callback == null) return;
        ReadOnlySpan<byte> text = "The device request failed. The reason is in the log."u8;
        fixed (byte* message = text) callbackInfo.Callback(RequestDeviceStatus.Error, Device.Null, WgpuString.FromPinned(message, text.Length), callbackInfo.Userdata1, callbackInfo.Userdata2);
    }

    private static void AdapterGetFeaturesFailed(Adapter adapter, SupportedFeatures* features)
    {
        if (features != null) *features = default;
    }

    private static void DeviceGetFeaturesFailed(Device device, SupportedFeatures* features)
    {
        if (features != null) *features = default;
    }

    private static void GetInstanceFeaturesFailed(SupportedInstanceFeatures* features)
    {
        if (features != null) *features = default;
    }

    private static void CodebrixDevicePollFailed(Device device, uint wait, ulong timeoutNs, ulong* submissionIndex, CodebrixPollResult* result)
    {
        if (result != null) *result = CodebrixPollResult.Error;
    }

    private static void SurfaceGetCurrentTextureFailed(Surface surface, SurfaceTexture* surfaceTexture)
    {
        if (surfaceTexture == null) return;
        surfaceTexture->Texture = Texture.Null;
        surfaceTexture->Status = SurfaceGetCurrentTextureStatus.Error;
    }
}
