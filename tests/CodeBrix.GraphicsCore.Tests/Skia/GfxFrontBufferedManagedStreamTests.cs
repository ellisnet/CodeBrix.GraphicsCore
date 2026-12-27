using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxFrontBufferedManagedStreamTests : GfxTest
{
	// All tests will buffer this string, and compare output to the original.
	// The string is long to ensure that all of our lengths being tested are
	// smaller than the string length.
	private const string gAbcsString = "abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwx";
	private readonly byte[] gAbcs = StringUtilities.GetEncodedText (gAbcsString, GfxTextEncoding.Utf8);

	[Fact]
	public async Task disposed_stream_does_not_retain_borrowed_native_stream ()
	{
		//Act + Assert
		var weakStream = CreateDisposedStreamReference (out var bufferedStream);

		await AssertEx.EventuallyGC (weakStream);
		GC.KeepAlive (bufferedStream);
	}

	[MethodImpl (MethodImplOptions.NoInlining)]
	private static WeakReference CreateDisposedStreamReference (out GfxFrontBufferedManagedStream bufferedStream)
	{
		var stream = new GfxMemoryStream (new byte[] { 1 });
		bufferedStream = new GfxFrontBufferedManagedStream (stream, 1, disposeUnderlyingStream: false);
		bufferedStream.Dispose ();

		return new WeakReference (stream);
	}

	// Test that hasLength() returns the correct value, based on the stream
	// being wrapped. A length can only be known if the wrapped stream has a
	// length and it has a position (so its initial position can be taken into
	// account when computing the length).
	private static void test_hasLength (GfxStream bufferedStream, GfxStream streamBeingBuffered)
	{
		if (streamBeingBuffered.HasLength && streamBeingBuffered.HasPosition)
		{
			bufferedStream.HasLength.Should().BeTrue();
		}
		else
		{
			bufferedStream.HasLength.Should().BeFalse();
		}
	}

	private static void test_rewind (GfxStream bufferedStream, bool shouldSucceed)
	{
		var success = bufferedStream.Rewind ();
		success.Should().Be(shouldSucceed);
	}

	static void test_read (GfxStream bufferedStream, byte[] expectations, int bytesToRead)
	{
		// output for reading bufferedStream.
		var storage = new byte[bytesToRead];

		var bytesRead = bufferedStream.Read (storage, bytesToRead);
		(bytesRead == bytesToRead || bufferedStream.IsAtEnd).Should().BeTrue();
		storage.Take (bytesRead).Should().Equal(expectations.Take (bytesRead));
	}

	[Theory]
	[InlineData (6)]
	[InlineData (15)]
	[InlineData (64)]
	public void skipping_does_not_prevent_reading (int bufferSize)
	{
		//Act + Assert
		var memStream = new GfxMemoryStream (gAbcs);
		var bufferedStream = new GfxFrontBufferedManagedStream (memStream, bufferSize);

		test_hasLength (bufferedStream, memStream);

		// Skip half the buffer.
		bufferedStream.Skip (bufferSize / 2);

		// Rewind, then read part of the buffer, which should have been read.
		test_rewind (bufferedStream, true);
		test_read (bufferedStream, gAbcs, bufferSize / 4);

		// Now skip beyond the buffered piece, but still within the total buffer.
		bufferedStream.Skip (bufferSize / 2);

		// Test that reading will still work.
		test_read (bufferedStream, gAbcs.Skip (memStream.Position).ToArray (), bufferSize / 4);

		test_rewind (bufferedStream, true);
		test_read (bufferedStream, gAbcs, bufferSize);
	}

	[Theory]
	[InlineData (6)]
	[InlineData (15)]
	[InlineData (64)]
	public void incremental_buffering (int bufferSize)
	{
		//Act + Assert
		var memStream = new GfxMemoryStream (gAbcs);
		var bufferedStream = new GfxFrontBufferedManagedStream (memStream, bufferSize);

		test_hasLength (bufferedStream, memStream);

		// First, test reading less than the max buffer size.
		test_read (bufferedStream, gAbcs, bufferSize / 2);

		// Now test rewinding back to the beginning and reading less than what was
		// already buffered.
		test_rewind (bufferedStream, true);
		test_read (bufferedStream, gAbcs, bufferSize / 4);

		// Now test reading part of what was buffered, and buffering new data.
		test_read (bufferedStream, gAbcs.Skip (bufferSize / 4).ToArray (), bufferSize / 2);

		// Now test reading what was buffered, buffering new data, and
		// reading directly from the stream.
		test_rewind (bufferedStream, true);
		test_read (bufferedStream, gAbcs, bufferSize << 1);

		// We have reached the end of the buffer, so rewinding will fail.
		// This test assumes that the stream is larger than the buffer; otherwise the
		// result of rewind should be true.
		test_rewind (bufferedStream, false);
	}

	[Theory]
	[InlineData (6)]
	[InlineData (15)]
	[InlineData (64)]
	public void perfectly_sized_buffer (int bufferSize)
	{
		//Act + Assert
		var memStream = new GfxMemoryStream (gAbcs);
		var bufferedStream = new GfxFrontBufferedManagedStream (memStream, bufferSize);

		test_hasLength (bufferedStream, memStream);

		// Read exactly the amount that fits in the buffer.
		test_read (bufferedStream, gAbcs, bufferSize);

		// Rewinding should succeed.
		test_rewind (bufferedStream, true);

		// Once again reading buffered info should succeed
		test_read (bufferedStream, gAbcs, bufferSize);

		// Read past the size of the buffer. At this point, we cannot return.
		test_read (bufferedStream, gAbcs.Skip (memStream.Position).ToArray (), 1);
		test_rewind (bufferedStream, false);
	}

	[Theory]
	[InlineData (6)]
	[InlineData (15)]
	[InlineData (64)]
	public void initial_offset (int bufferSize)
	{
		//Arrange
		var memStream = new GfxMemoryStream (gAbcs);

		// Skip a few characters into the memStream, so that bufferedStream represents an offset into
		// the stream it wraps.
		var arbitraryOffset = 17;
		memStream.Skip (arbitraryOffset);
		//Act
		var bufferedStream = new GfxFrontBufferedManagedStream (memStream, bufferSize);

		//Act + Assert
		// Since SkMemoryStream has a length, bufferedStream must also.
		bufferedStream.HasLength.Should().BeTrue();

		var amountToRead = 10;
		var bufferedLength = bufferedStream.Length;
		var currentPosition = 0;

		// Read the stream in chunks. After each read, the position must match currentPosition,
		// which sums the amount attempted to read, unless the end of the stream has been reached.
		// Importantly, the end should not have been reached until currentPosition == bufferedLength.
		while (currentPosition < bufferedLength)
		{
			bufferedStream.IsAtEnd.Should().BeFalse();
			test_read (bufferedStream, gAbcs.Skip (arbitraryOffset + currentPosition).ToArray (), amountToRead);
			currentPosition = Math.Min (currentPosition + amountToRead, bufferedLength);
			(memStream.Position - arbitraryOffset).Should().Be(currentPosition);
		}
		bufferedStream.IsAtEnd.Should().BeTrue();
		currentPosition.Should().Be(bufferedLength);
	}

	// Dummy stream that optionally has a length and/or position. Tests that FrontBufferedStream's
	// length depends on the stream it's buffering having a length and position.
	private class LengthOptionalStream : ManagedStream
	{
		private readonly bool fHasLength;
		private readonly bool fHasPosition;

		public LengthOptionalStream (bool hasLength, bool hasPosition)
		{
			fHasLength = hasLength;
			fHasPosition = hasPosition;
		}

		protected internal override bool OnHasLength () => fHasLength;

		protected internal override bool OnHasPosition () => fHasPosition;
	}

	[Theory]
	[InlineData (6)]
	[InlineData (15)]
	[InlineData (64)]
	public void length_combinations (int bufferSize)
	{
		//Act + Assert
		{
			var stream = new LengthOptionalStream (true, true);
			var buffered = new GfxFrontBufferedManagedStream (stream, bufferSize);
			test_hasLength (buffered, stream);
		}
		{
			var stream = new LengthOptionalStream (true, false);
			var buffered = new GfxFrontBufferedManagedStream (stream, bufferSize);
			test_hasLength (buffered, stream);
		}
		{
			var stream = new LengthOptionalStream (false, true);
			var buffered = new GfxFrontBufferedManagedStream (stream, bufferSize);
			test_hasLength (buffered, stream);
		}
		{
			var stream = new LengthOptionalStream (false, false);
			var buffered = new GfxFrontBufferedManagedStream (stream, bufferSize);
			test_hasLength (buffered, stream);
		}
	}

	//// Test that a FrontBufferedStream does not allow reading after the end of a stream.
	// This class is a dummy SkStream which reports that it is at the end on the first
	// read (simulating a failure). Then it tracks whether someone calls read() again.
	private class FailingStream : ManagedStream
	{
		private bool fAtEnd;

		protected internal override bool OnIsAtEnd () => fAtEnd;

		protected internal override IntPtr OnRead (IntPtr buffer, IntPtr size)
		{
			fAtEnd.Should().BeFalse();
			fAtEnd = true;
			return (IntPtr)0;
		}
	}

	[Fact]
	public void stream_peek ()
	{
		//Act + Assert
		var gAbcsString = "abcdefghijklmnopqrstuvwxyz";
		var gAbcs = StringUtilities.GetEncodedText (gAbcsString, GfxTextEncoding.Utf8);

		var memStream = new GfxMemoryStream (gAbcs);

		test_fully_peekable_stream (memStream, memStream.Length);
	}

	[Fact]
	public void stream_peek2 ()
	{
		//Arrange
		var gAbcsString = "abcdefghijklmnopqrstuvwxyz";
		var gAbcs = StringUtilities.GetEncodedText (gAbcsString, GfxTextEncoding.Utf8);

		//Act
		var memStream = new GfxMemoryStream (gAbcs);

		//Assert
		for (var bufferSize = 1; bufferSize < memStream.Length; bufferSize++)
		{
			var bufferedStream = new GfxFrontBufferedManagedStream (memStream, bufferSize);

			var peeked = 0;
			for (var i = 1; !bufferedStream.IsAtEnd; i++)
			{
				var unpeekableBytes = compare_peek_to_read (bufferedStream, i);
				if (unpeekableBytes > 0)
				{
					// This could not have returned a number greater than i.
					(unpeekableBytes <= i).Should().BeTrue();

					// We have reached the end of the buffer. Verify that it was at least
					// bufferSize.
					(peeked + i - unpeekableBytes >= bufferSize).Should().BeTrue();
					// No more peeking is supported.
					break;
				}
				peeked += i;
			}
		}
	}

	[Fact]
	public void stream_peek3 ()
	{
		//Arrange
		var gAbcsString = "abcdefghijklmnopqrstuvwxyz";
		//Act
		var gAbcs = StringUtilities.GetEncodedText (gAbcsString, GfxTextEncoding.Utf8);

		//Assert
		for (var bufferSize = 1; bufferSize < gAbcs.Length; bufferSize++)
		{
			var memStream = new GfxMemoryStream (gAbcs);
			var bufferedStream = new GfxFrontBufferedManagedStream (memStream, bufferSize);

			var bytesToPeek = bufferSize + 1;

			var peekStorage = GfxData.Create (bytesToPeek);
			var readStorage = GfxData.Create (bytesToPeek);

			for (var start = 0; start <= bufferSize; start++)
			{
				// Skip to the starting point
				bufferedStream.Skip (start).Should().Be(start);

				var bytesPeeked = bufferedStream.Peek (peekStorage.Data, bytesToPeek);
				if (0 == bytesPeeked)
				{
					// Peeking should only fail completely if we have read/skipped beyond the buffer.
					(start >= bufferSize).Should().BeTrue();
					break;
				}

				// Only read the amount that was successfully peeked.
				var bytesRead = bufferedStream.Read (readStorage.Data, bytesPeeked);
				bytesRead.Should().Be(bytesPeeked);
				readStorage.ToArray ().Take (bytesPeeked).Should().Equal(peekStorage.ToArray ().Take (bytesPeeked));

				// This should be safe to rewind.
				bufferedStream.Rewind ().Should().BeTrue();
			}
		}
	}

	private void test_fully_peekable_stream (GfxStream stream, int limit)
	{
		for (var i = 1; !stream.IsAtEnd; i++)
		{
			compare_peek_to_read (stream, i).Should().Be(0);
		}
	}

	private int compare_peek_to_read (GfxStream stream, int bytesToPeek)
	{
		(bytesToPeek > 0).Should().BeTrue();

		var peekStorage = GfxData.Create (bytesToPeek);
		var readStorage = GfxData.Create (bytesToPeek);

		var bytesPeeked = stream.Peek (peekStorage.Data, bytesToPeek);
		var bytesRead = stream.Read (readStorage.Data, bytesToPeek);

		// bytesRead should only be less than attempted if the stream is at the
		// end.
		(bytesRead == bytesToPeek || stream.IsAtEnd).Should().BeTrue();

		// peek and read should behave the same, except peek returned to the
		// original position, so they read the same data.
		readStorage.ToArray ().Take (bytesPeeked).Should().Equal(peekStorage.ToArray ().Take (bytesPeeked));

		// A stream should never be able to peek more than it can read.
		(bytesRead >= bytesPeeked).Should().BeTrue();

		return bytesRead - bytesPeeked;
	}
}
