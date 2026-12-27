using System;
using System.Collections.Generic;

namespace CodeBrix.GraphicsCore.Android.GpuSharing;

/// <summary>
/// The hold on a Graphite context of an object that something with GPU memory went into: a shader made of an image, a paint
/// with that shader, a picture recorded with that paint.
/// </summary>
/// <remarks>
/// Skia frees the GPU memory with the last of these objects, and crashes when the context is gone by then. An application may
/// well keep one longer, or forget to dispose it. The hold lasts as long as the object, also when the image has left it again.
/// </remarks>
internal sealed class GraphiteHold : IDisposable
{
    private readonly List<(GraphiteContext Context, IDisposable Token)> holds = new List<(GraphiteContext, IDisposable)>();

    /// <summary>True from the first image or surface of a Graphite context on. Until then nothing has to be passed on.</summary>
    internal static bool IsNeeded { get; set; }

    /// <summary>Passes the holds of one object on to another that it went into.</summary>
    /// <param name="from">The handle of the object, or zero.</param>
    /// <param name="to">The handle of the other object, or zero.</param>
    internal static void Pass(IntPtr from, IntPtr to)
    {
        if (from == IntPtr.Zero || to == IntPtr.Zero || from == to) return;
        IDisposable source = HandleTable.Companion<IDisposable>(from);
        if (source is GraphiteBelonging belonging)
        {
            To(to, belonging.Recorder.Context);
        }
        else if (source is GraphiteHold hold)
        {
            lock (hold.holds) foreach ((GraphiteContext context, _) in hold.holds) To(to, context);
        }
    }

    private static void To(IntPtr handle, GraphiteContext context)
    {
        IDisposable companion = HandleTable.Companion<IDisposable>(handle);

        // An image or a surface of a context cannot have content of another one: Skia leaves it out.
        if (companion is GraphiteBelonging) return;
        if (companion is not GraphiteHold hold) HandleTable.Attach(handle, hold = new GraphiteHold());
        lock (hold.holds)
        {
            if (!hold.holds.Exists(held => held.Context == context)) hold.holds.Add((context, context.KeepAlive()));
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        lock (holds)
        {
            foreach ((_, IDisposable token) in holds) token.Dispose();
            holds.Clear();
        }
    }
}
