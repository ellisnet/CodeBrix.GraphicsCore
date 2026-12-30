using System;
using System.Runtime.ExceptionServices;

namespace CodeBrix.GraphicsCore.Skia;

/// <summary>
/// Remembers the first failure of a stream while a document or a picture is written to it: the exception of a stream of the
/// application, a write that it answered with false, or a file that could not be written. Native code says nothing about it, so the managed call throws it
/// itself, after the native call has returned.
/// </summary>
/// <remarks>
/// Each writer has a watch of its own, from its start to its end. So a failure belongs to the writer it happened to, and a
/// stream that works again starts anew. A failure that a watch has taken is not written to the trace, because the caller
/// gets it; <see cref="ReportFailure" /> writes it for a caller that cannot get it.
/// </remarks>
internal sealed class WriteFailureWatch
{
	private readonly GfxWStream stream;
	private ExceptionDispatchInfo failure;

	// The method of the application that threw. Null when no exception was thrown: a file, or an answer of false.
	private string callback;

	private WriteFailureWatch (GfxWStream stream) =>
		this.stream = stream;

	/// <summary>
	/// Whether the file is closed with the document. It is when the document opened it: nobody else can write to it, and
	/// some failures show only then.
	/// </summary>
	internal bool ClosesFile { get; set; }

	/// <summary>Begins to watch a stream.</summary>
	/// <param name="stream">The stream.</param>
	/// <returns>The watch, or null for a stream in memory, which does not fail.</returns>
	internal static WriteFailureWatch Start (GfxWStream stream)
	{
		// What failed before is not this writer's.
		if (stream is GfxFileWStream file)
			file.CheckWrites (close: false);
		else if (stream is not GfxAbstractManagedWStream)
			return null;
		var watch = new WriteFailureWatch (stream);
		lock (stream.watches)
			stream.watches.Add (watch);
		return watch;
	}

	/// <summary>Gives a failure to those who watch the stream.</summary>
	/// <param name="stream">The stream.</param>
	/// <param name="member">The method of the application that threw, or null when none did.</param>
	/// <param name="exception">The exception.</param>
	/// <returns>Whether somebody does.</returns>
	internal static bool Take (GfxWStream stream, string member, Exception exception)
	{
		lock (stream.watches) {
			foreach (var watch in stream.watches) {
				if (watch.failure != null)
					continue;
				watch.failure = ExceptionDispatchInfo.Capture (exception);
				watch.callback = member == null ? null : stream.GetType ().Name + "." + member;
			}
			return stream.watches.Count > 0;
		}
	}

	/// <summary>Ends the watch.</summary>
	internal void End ()
	{
		// Not after the stream itself: then it has said already whether it failed.
		if (stream is GfxFileWStream file && file.Handle != IntPtr.Zero)
			file.CheckWrites (ClosesFile);
		lock (stream.watches)
			stream.watches.Remove (this);
	}

	/// <summary>Ends the watch, and throws the exception if there was one. Only once, and never in a callback.</summary>
	internal void ThrowFailure ()
	{
		End ();
		failure?.Throw ();
	}

	/// <summary>Ends the watch, and writes the failure to the trace if there was one.</summary>
	internal void ReportFailure ()
	{
		End ();
		if (failure != null && callback != null)
			CallbackFailures.Report (null, callback, failure.SourceException);
		else if (failure != null)
			CallbackFailures.Write (failure.SourceException.Message);
	}
}
