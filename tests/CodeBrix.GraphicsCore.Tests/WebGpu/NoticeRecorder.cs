using System.Collections.Generic;
using System.Diagnostics;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>A trace listener that keeps every line written to <see cref="Trace" /> (used inside child processes).</summary>
internal sealed class NoticeRecorder : TraceListener
{
    /// <summary>The lines written so far.</summary>
    public List<string> Lines { get; } = new List<string>();

    /// <summary>Ignores the event header (source, type and id); the message arrives through <see cref="WriteLine(string)" />.</summary>
    /// <param name="message">The header text.</param>
    public override void Write(string message)
    {
    }

    /// <summary>Keeps one line.</summary>
    /// <param name="message">The line.</param>
    public override void WriteLine(string message)
    {
        lock (Lines) Lines.Add(message);
    }
}
