using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// Keeps what is written to <see cref="Trace" /> until it is disposed. The trace belongs to the whole process, so a test
/// class that uses it is in the <see cref="RunAloneCollection" />.
/// </summary>
public sealed class TraceRecorder : TraceListener
{
	private readonly List<string> lines = [];

	public TraceRecorder() =>
		Trace.Listeners.Add(this);

	/// <summary>Whether it throws at every line, after it has kept it.</summary>
	public bool Throws { get; init; }

	/// <summary>What this library wrote.</summary>
	public string[] Lines
	{
		get
		{
			lock (lines)
				return lines.Where(line => line.StartsWith("CodeBrix.GraphicsCore: ")).ToArray();
		}
	}

	public override void Write(string message)
	{
	}

	public override void WriteLine(string message)
	{
		lock (lines)
			lines.Add(message);
		if (Throws)
			throw new InvalidOperationException();
	}

	protected override void Dispose(bool disposing)
	{
		Trace.Listeners.Remove(this);
		base.Dispose(disposing);
	}
}
