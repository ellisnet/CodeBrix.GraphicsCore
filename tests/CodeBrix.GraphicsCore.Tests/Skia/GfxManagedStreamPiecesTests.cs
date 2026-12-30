using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// A .NET stream may give less than it is asked for although more is to come. Native code takes a short read for the end,
/// so the managed stream reads on until the request is filled, the stream has ended or it has failed.
/// </summary>
public sealed class GfxManagedStreamPiecesTests : GfxTest
{
	private static readonly int[] pieces = [1, 7, 1460, 0];

	public static TheoryData<string> Formats => GfxManagedStreamFailureTests.Formats;

	// WebP is not here: its decoder reads to the end of the stream, whatever the picture needs.
	public static TheoryData<string> FormatsThatKnowTheirEnd => ["png", "jpeg", "gif", "bmp"];

	[Theory]
	[MemberData(nameof(Formats))]
	public void picture_that_arrives_in_small_pieces_is_the_whole_picture(string format)
	{
		//Arrange
		var bytes = GfxManagedStreamFailureTests.Pictures[format];
		using var expected = GfxBitmap.Decode(bytes);
		using var expectedImage = GfxImage.FromEncodedData(bytes);

		foreach (var seekable in new[] { true, false })
		foreach (var piece in pieces)
		{
			var where = $"{format} in pieces of {piece} (seekable: {seekable})";
			PiecesStream CreateStream() => new PiecesStream(bytes, piece, seekable);

			//Act
			using var codec = GfxCodec.Create(CreateStream(), out var created);
			var decoded = codec?.GetPixels(out _);
			using var bitmap = GfxBitmap.Decode(CreateStream());
			using var image = GfxImage.FromEncodedData(CreateStream());
			using var native = new GfxManagedStream(CreateStream());
			using var imageOfNative = GfxImage.FromEncodedData(native);

			//Assert
			created.Should().Be(GfxCodecResult.Success, where);
			decoded.Should().Be(GfxCodecResult.Success, where);
			bitmap.Bytes.AsSpan().SequenceEqual(expected.Bytes).Should().BeTrue(where);
			PixelsOf(image).AsSpan().SequenceEqual(PixelsOf(expectedImage)).Should().BeTrue(where);
			PixelsOf(imageOfNative).AsSpan().SequenceEqual(PixelsOf(expectedImage)).Should().BeTrue(where);
		}
	}

	// The first look tells the stream which format it is. The next one got a single byte.
	[Theory]
	[MemberData(nameof(Formats))]
	public void looking_at_the_first_bytes_does_not_change_the_picture(string format)
	{
		//Arrange
		var bytes = GfxManagedStreamFailureTests.Pictures[format];
		var stream = new GfxManagedStream(new PiecesStream(bytes, 1, seekable: true), true);
		var buffer = new byte[GfxCodec.MinBufferedBytesNeeded];

		//Act
		stream.Read(buffer, buffer.Length);
		stream.Rewind();
		using var codec = GfxCodec.Create(stream, out var result);

		//Assert
		result.Should().Be(GfxCodecResult.Success);
		codec.GetPixels(out var pixels);
		pixels.Should().NotBeEmpty();
	}

	[Fact]
	public void data_that_arrives_in_small_pieces_is_all_of_it()
	{
		//Arrange
		var bytes = CreateTestData(10000);

		foreach (var seekable in new[] { true, false })
		foreach (var piece in pieces)
		{
			using var native = new GfxManagedStream(new PiecesStream(bytes, piece, seekable));

			//Act
			using var data = GfxData.Create(new PiecesStream(bytes, piece, seekable));
			using var withLength = GfxData.Create(new PiecesStream(bytes, piece, seekable), bytes.Length);
			using var ofNative = GfxData.Create(native);

			//Assert
			foreach (var one in new[] { data, withLength, ofNative })
				one.AsSpan().SequenceEqual(bytes).Should().BeTrue($"pieces of {piece} (seekable: {seekable})");
		}
	}

	[Fact]
	public void recorded_picture_that_arrives_in_small_pieces_is_read()
	{
		//Arrange
		using var picture = CreateTestPicture();
		using var data = picture.Serialize();

		foreach (var piece in pieces)
		{
			//Act
			using var copy = GfxPicture.Deserialize(new PiecesStream(data.ToArray(), piece, seekable: false));

			//Assert
			copy.CullRect.Should().Be(picture.CullRect);
			copy.ApproximateOperationCount.Should().Be(picture.ApproximateOperationCount);
		}
	}

	// The picture is there; the rest of a buffer full never comes.
	[Theory]
	[MemberData(nameof(FormatsThatKnowTheirEnd))]
	public void picture_from_a_connection_that_stays_open_does_not_wait(string format)
	{
		//Arrange
		var bytes = GfxManagedStreamFailureTests.Pictures[format];
		using var expected = GfxBitmap.Decode(bytes);

		foreach (var piece in pieces.Append(bytes.Length))
		{
			using var stream = new PiecesStream(bytes, piece, seekable: false) { StaysOpen = true };
			GfxBitmap bitmap = null;

			//Act
			GfxHandleDictionaryTestHelpers.RunWithTimeout(
				() => bitmap = GfxBitmap.Decode(stream),
				deadlockMessage: $"{format} in pieces of {piece} waits for bytes that never come.");

			//Assert
			bitmap.Bytes.AsSpan().SequenceEqual(expected.Bytes).Should().BeTrue($"{format} in pieces of {piece}");
			bitmap.Dispose();
		}
	}

	[Fact]
	public void stream_that_cannot_seek_is_at_its_end_only_when_it_has_nothing_more()
	{
		//Arrange
		using var stream = new GfxManagedStream(new PiecesStream([1, 2, 3, 4, 5], 2, seekable: false));
		var buffer = new byte[8];

		//Act + Assert
		stream.Read(buffer, 3).Should().Be(3);
		stream.IsAtEnd.Should().BeFalse();
		stream.Skip(1).Should().Be(1);
		stream.IsAtEnd.Should().BeFalse();
		stream.Read(buffer, 8).Should().Be(1);
		stream.IsAtEnd.Should().BeTrue();
	}

	private static byte[] PixelsOf(GfxImage image)
	{
		using var bitmap = GfxBitmap.FromImage(image);
		return bitmap.Bytes;
	}
}
