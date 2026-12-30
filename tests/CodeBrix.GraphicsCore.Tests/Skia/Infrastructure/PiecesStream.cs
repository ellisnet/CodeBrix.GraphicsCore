using System;
using System.IO;
using System.Threading;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>A .NET stream that gives its content in small pieces, as a network stream does.</summary>
/// <param name="content">What it holds.</param>
/// <param name="piece">The most bytes a read gives, or 0 for another number each time.</param>
/// <param name="seekable">Whether it can seek.</param>
public sealed class PiecesStream(byte[] content, int piece, bool seekable) : Stream
{
	private readonly Random random = new Random(5);
	private readonly ManualResetEventSlim closed = new ManualResetEventSlim();
	private int position;

	/// <summary>After the content a read waits, until the stream is disposed: a connection that stays open.</summary>
	public bool StaysOpen { get; init; }

	public override bool CanRead => true;

	public override bool CanSeek => seekable;

	public override bool CanWrite => false;

	public override long Length => seekable ? content.Length : throw new NotSupportedException();

	public override long Position
	{
		get => seekable ? position : throw new NotSupportedException();
		set => position = seekable ? (int)value : throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		var read = Math.Min(Math.Min(count, piece == 0 ? random.Next(1, 4097) : piece), content.Length - position);
		if (read == 0 && count > 0 && StaysOpen)
			closed.Wait();
		Array.Copy(content, position, buffer, offset, read);
		position += read;
		return read;
	}

	public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

	public override void Flush()
	{
	}

	public override void SetLength(long value) => throw new NotSupportedException();

	public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

	protected override void Dispose(bool disposing)
	{
		closed.Set();
		base.Dispose(disposing);
	}
}
