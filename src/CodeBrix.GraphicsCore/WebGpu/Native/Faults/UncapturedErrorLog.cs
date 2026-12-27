using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.WebGpu.Native;

/// <summary>
/// Where the errors of a device go whose creator gave no uncaptured-error callback: to the application's log callback
/// (<see cref="WebGpu.SetLogCallback" />) if there is one that takes errors, otherwise to <see cref="Trace" />. No engine
/// logs them itself. The platform libraries use it: they install the callback and tell it about the application's log.
/// </summary>
internal static unsafe class UncapturedErrorLog
{
    private static readonly object Gate = new object();
    private static delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> logCallback;
    private static void* logUserdata;
    private static LogLevel logLevel = LogLevel.Warn;

    /// <summary>Gives a device descriptor the callback when it has none.</summary>
    /// <param name="descriptor">The copy of the application's descriptor that goes to the engine.</param>
    public static void Install(DeviceDescriptor* descriptor)
    {
        if (descriptor->UncapturedErrorCallbackInfo.Callback == null) descriptor->UncapturedErrorCallbackInfo = new UncapturedErrorCallbackInfo { Callback = &OnUncapturedError };
    }

    /// <summary>Notes the application's log callback.</summary>
    /// <param name="callback">The callback, or null.</param>
    /// <param name="userdata">What it gets as its last argument.</param>
    public static void SetLogCallback(delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback, void* userdata)
    {
        lock (Gate)
        {
            logCallback = callback;
            logUserdata = userdata;
        }
    }

    /// <summary>Notes how much the application's log callback takes.</summary>
    /// <param name="level">The level.</param>
    public static void SetLogLevel(LogLevel level)
    {
        lock (Gate) logLevel = level;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void OnUncapturedError(Device* device, ErrorType type, StringView message, void* userdata1, void* userdata2)
    {
        try
        {
            delegate* unmanaged[Cdecl]<LogLevel, StringView, void*, void> callback;
            void* userdata;
            lock (Gate)
            {
                callback = logLevel >= LogLevel.Error ? logCallback : null;
                userdata = logUserdata;
            }

            string text = "WebGPU " + type + " error that no error scope caught, on a device without an uncaptured-error callback: " + WgpuString.ToManaged(message);
            if (callback == null)
            {
                Trace.TraceError("CodeBrix.GraphicsCore: " + text);
                return;
            }

            using WgpuUtf8String utf8 = new WgpuUtf8String(text);
            callback(LogLevel.Error, utf8.View, userdata);
        }
        catch (Exception)
        {
            // An exception, such as one of a trace listener, must never cross into native code.
        }
    }
}
