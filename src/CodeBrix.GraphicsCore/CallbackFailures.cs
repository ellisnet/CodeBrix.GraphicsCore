using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CodeBrix.GraphicsCore;

/// <summary>
/// Tells the person debugging about an exception of application code that native code had called. An exception that leaves
/// such a callback ends the process, so the guards of the callbacks (in Skia/DelegateProxies.cs and
/// HarfBuzz/DelegateProxies.cs) catch it and give the native code an answer that means failure.
/// </summary>
internal static class CallbackFailures
{
    private static readonly ConditionalWeakTable<object, object> Reported = new ConditionalWeakTable<object, object>();

    /// <summary>Writes an exception to <see cref="Trace" />.</summary>
    /// <param name="source">
    /// The object or delegate whose code threw. Only its first exception is written, because native code may call it for
    /// every glyph, or in every frame. Null for a callback that is called once: then every exception is written.
    /// </param>
    /// <param name="callback">What native code had called, for the text.</param>
    /// <param name="exception">The exception.</param>
    public static void Report(object source, string callback, Exception exception)
    {
        try
        {
            if (source != null && !Reported.TryAdd(source, null)) return;
            Write(
                "an exception in " + callback + ", which native code had called. The native code goes on as if the call had failed. " +
                (source == null ? "" : "Further exceptions of the same object are not written here. ") + exception);
        }
        catch (Exception)
        {
            // The text of the exception is the application's code as well.
        }
    }

    /// <summary>Writes to <see cref="Trace" /> what no caller hears of.</summary>
    /// <param name="text">The text.</param>
    public static void Write(string text)
    {
        try
        {
            Trace.TraceError("CodeBrix.GraphicsCore: " + text);
        }
        catch (Exception)
        {
            // An exception of a trace listener must not cross into native code either.
        }
    }
}
