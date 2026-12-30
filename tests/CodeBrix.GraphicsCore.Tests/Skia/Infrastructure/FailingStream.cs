using System;
using System.IO;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>A .NET stream that throws an <see cref="IOException" /> where a test tells it to.</summary>
public sealed class FailingStream : Stream
{
	private readonly MemoryStream inner;

	/// <summary>Creates a stream to read from.</summary>
	/// <param name="content">What it holds.</param>
	public FailingStream(byte[] content) =>
		inner = new MemoryStream(content, writable: false);

	/// <summary>Creates a stream to write to.</summary>
	public FailingStream() =>
		inner = new MemoryStream();

	/// <summary>How many bytes can be read. A read that wants more throws.</summary>
	public long ReadableBytes { get; init; } = long.MaxValue;

	/// <summary>A read that wants more than there is gives what there is; the next one throws.</summary>
	public bool GivesPartOfARead { get; init; }

	/// <summary>The most a read gives, as with a network stream.</summary>
	public int LargestRead { get; init; } = int.MaxValue;

	/// <summary>A read gives nothing where it would throw: what the end of a stream looks like.</summary>
	public bool EndsInsteadOfThrowing { get; init; }

	/// <summary>How many bytes can be written before a write throws.</summary>
	public long WritableBytes { get; init; } = long.MaxValue;

	public bool NotSeekable { get; init; }

	public bool ThrowsOnLength { get; init; }

	public bool ThrowsOnPosition { get; init; }

	public bool ThrowsOnSeek { get; init; }

	public bool ThrowsOnFlush { get; init; }

	public bool ThrowsOnDispose { get; init; }

	/// <summary>Every member works, whatever it was told to do.</summary>
	public bool IsRepaired { get; set; }

	/// <summary>How many exceptions it has thrown.</summary>
	public int Failures { get; private set; }

	public int Disposals { get; private set; }

	public byte[] Written => inner.ToArray();

	public override bool CanRead => true;

	public override bool CanSeek => !NotSeekable;

	public override bool CanWrite => inner.CanWrite;

	public override long Length
	{
		get
		{
			FailIf(ThrowsOnLength);
			return inner.Length;
		}
	}

	public override long Position
	{
		get
		{
			FailIf(ThrowsOnPosition);
			return inner.Position;
		}
		set => Seek(value, SeekOrigin.Begin);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (IsRepaired)
			return inner.Read(buffer, offset, count);

		var left = Math.Max(0, ReadableBytes - inner.Position);
		var wanted = Math.Min(count, inner.Length - inner.Position);
		if (wanted > left)
		{
			if (!GivesPartOfARead || left == 0)
			{
				if (EndsInsteadOfThrowing)
					return 0;
				FailIf(true);
			}
			wanted = left;
		}
		return inner.Read(buffer, offset, (int)Math.Min(wanted, LargestRead));
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		FailIf(inner.Position + count > WritableBytes);
		inner.Write(buffer, offset, count);
	}

	public override void Flush() =>
		FailIf(ThrowsOnFlush);

	public override long Seek(long offset, SeekOrigin origin)
	{
		FailIf(ThrowsOnSeek);
		return inner.Seek(offset, origin);
	}

	public override void SetLength(long value) =>
		throw new NotSupportedException();

	protected override void Dispose(bool disposing)
	{
		Disposals++;
		base.Dispose(disposing);
		FailIf(ThrowsOnDispose);
	}

	private void FailIf(bool condition)
	{
		if (!condition || IsRepaired)
			return;
		Failures++;
		throw new IOException("The stream of the test fails.");
	}
}
