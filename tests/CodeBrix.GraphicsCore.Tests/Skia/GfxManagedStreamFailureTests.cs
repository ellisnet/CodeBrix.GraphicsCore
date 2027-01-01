using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skottie;
using SilverAssertions;
using Xunit;
using DelegateProxies = CodeBrix.GraphicsCore.Skia.DelegateProxies;

namespace CodeBrix.GraphicsCore.Tests.Skia;

/// <summary>
/// A stream of the application that throws while native code reads it. No exception may reach the native code: that ends
/// the process, the test process as well. The native code sees a read that failed, and the call that started it fails in
/// its ordinary way.
/// </summary>
public sealed class GfxManagedStreamFailureTests : GfxTest
{
	private const int Width = 120;
	private const int Height = 90;

	private static readonly Dictionary<string, byte[]> pictures = CreatePictures();

	/// <summary>A small encoded picture of each format, for other tests of streams.</summary>
	internal static IReadOnlyDictionary<string, byte[]> Pictures => pictures;

	public static TheoryData<string> Formats => new TheoryData<string>(pictures.Keys);

	/// <summary>What the callbacks answer when they fail, in a stream that fails in every one of them.</summary>
	[Fact]
	public void every_callback_that_throws_answers_with_a_failure()
	{
		//Arrange
		using var stream = new ThrowingManagedStream();
		var buffer = Marshal.AllocHGlobal(16);

		//Act + Assert
		try
		{
			stream.Read(buffer, 16).Should().Be(0);
			stream.Peek(buffer, 16).Should().Be(0);
			stream.Skip(16).Should().Be(0);
			stream.ReadByte(out _).Should().BeFalse();
			stream.ReadInt32(out _).Should().BeFalse();
			stream.IsAtEnd.Should().BeTrue();
			stream.HasPosition.Should().BeFalse();
			stream.HasLength.Should().BeFalse();
			stream.Position.Should().Be(0);
			stream.Length.Should().Be(0);
			stream.Seek(1).Should().BeFalse();
			stream.Move(1).Should().BeFalse();
			stream.Rewind().Should().BeFalse();
			stream.Duplicate().Should().BeNull();
			stream.Fork().Should().BeNull();
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}

		AssertDecodingWorks();
	}

	[Fact]
	public void codec_of_a_stream_that_throws_everywhere_is_null()
	{
		//Arrange
		var stream = new ThrowingManagedStream();
		var handle = stream.Handle;

		//Act
		var codec = GfxCodec.Create(stream, out var result);

		//Assert
		codec.Should().BeNull();
		result.Should().Be(GfxCodecResult.CouldNotRewind);
		GfxHandleDictionaryTestHelpers.AssertDeregistered(handle, stream);
		AssertDecodingWorks();
	}

	[Theory]
	[MemberData(nameof(Formats))]
	public void picture_whose_first_read_throws_is_not_decoded(string format)
	{
		foreach (var notSeekable in new[] { false, true })
		{
			//Arrange
			FailingStream CreateStream() => new FailingStream(pictures[format]) { ReadableBytes = 0, NotSeekable = notSeekable };

			//Act + Assert
			AssertIsNotDecoded(CreateStream, GfxCodecResult.IncompleteInput);
		}
	}

	[Theory]
	[MemberData(nameof(Formats))]
	public void picture_from_a_disposed_stream_is_not_decoded(string format)
	{
		//Arrange
		Stream CreateStream()
		{
			var stream = new MemoryStream(pictures[format]);
			stream.Dispose();
			return stream;
		}

		//Act + Assert
		AssertIsNotDecoded(CreateStream, GfxCodecResult.IncompleteInput);
	}

	[Theory]
	[MemberData(nameof(Formats))]
	public void picture_from_a_stream_that_cannot_go_back_to_its_start_is_not_decoded(string format)
	{
		//Arrange
		FailingStream CreateStream() => new FailingStream(pictures[format]) { ThrowsOnSeek = true };

		//Act + Assert
		AssertIsNotDecoded(CreateStream, GfxCodecResult.CouldNotRewind);
	}

	// Only the WebP decoder asks a stream whether it is at its end, for which GfxManagedStream needs both numbers.
	[Theory]
	[MemberData(nameof(Formats))]
	public void picture_from_a_stream_without_a_length_or_position_is_decoded_unless_the_format_needs_them(string format)
	{
		//Arrange
		Func<Stream>[] streams =
		[
			() => new FailingStream(pictures[format]) { ThrowsOnLength = true },
			() => new FailingStream(pictures[format]) { ThrowsOnPosition = true },
		];

		foreach (var createStream in streams)
		{
			//Act + Assert
			if (format.StartsWith("webp"))
			{
				AssertIsNotDecoded(createStream, GfxCodecResult.IncompleteInput);
				continue;
			}

			using var bitmap = GfxBitmap.Decode(createStream());
			using var expected = GfxBitmap.Decode(pictures[format]);
			bitmap.Bytes.Should().Equal(expected.Bytes);
		}
	}

	/// <summary>
	/// Wherever the failure comes, the decoder does what it does with a stream that ends there: no picture when the
	/// header is not complete, otherwise the part that was read, as before.
	/// </summary>
	[Theory]
	[MemberData(nameof(Formats))]
	public void read_that_throws_gives_what_a_stream_that_ends_there_gives(string format)
	{
		//Arrange
		var bytes = pictures[format];
		int[] positions = [1, 2, 7, 11, 12, 13, 20, 21, 29, 30, 31, 33, 54, 64, 100, 400, 1000, 4096, 5000, bytes.Length / 2, bytes.Length - 1];

		foreach (var notSeekable in new[] { false, true })
		foreach (var givesPart in new[] { false, true })
		foreach (var position in positions)
		{
			//Act
			var failing = new FailingStream(bytes) { ReadableBytes = position, GivesPartOfARead = givesPart, NotSeekable = notSeekable };
			var ending = new FailingStream(bytes) { ReadableBytes = position, GivesPartOfARead = givesPart, NotSeekable = notSeekable, EndsInsteadOfThrowing = true };
			var (failingResult, failingPixels) = DecodePixels(failing);
			var (endingResult, endingPixels) = DecodePixels(ending);

			//Assert
			var where = $"{format} fails after {position} bytes (not seekable: {notSeekable}, part of a read: {givesPart})";
			(givesPart || failing.Failures > 0).Should().BeTrue(where);
			failingResult.Should().Be(endingResult, where);
			(failingResult == "Success Success" && position <= bytes.Length / 2).Should().BeFalse(where);
			failingPixels.AsSpan().SequenceEqual(endingPixels).Should().BeTrue(where);
			failing.Disposals.Should().Be(1, where);
		}

		AssertDecodingWorks();
	}

	[Theory]
	[MemberData(nameof(Formats))]
	public void half_a_picture_is_still_given_as_a_bitmap(string format)
	{
		//Arrange
		var bytes = pictures[format];

		foreach (var notSeekable in new[] { false, true })
		{
			var stream = new FailingStream(bytes) { ReadableBytes = bytes.Length / 2, GivesPartOfARead = format == "webp", NotSeekable = notSeekable };

			//Act
			using var bitmap = GfxBitmap.Decode(stream);

			//Assert
			stream.Failures.Should().BePositive();
			bitmap.Width.Should().Be(Width);
			bitmap.Height.Should().Be(Height);
		}
	}

	[Theory]
	[MemberData(nameof(Formats))]
	public void pixels_are_not_complete_when_the_stream_is_disposed_after_the_codec_was_created(string format)
	{
		//Arrange
		var stream = new MemoryStream(pictures[format]);
		using var codec = GfxCodec.Create(stream);
		stream.Dispose();

		//Act
		var result = codec.GetPixels(out _);
		var again = codec.GetPixels(out _);

		//Assert
		result.Should().BeOneOf(GfxCodecResult.IncompleteInput, GfxCodecResult.InvalidInput, GfxCodecResult.CouldNotRewind);
		again.Should().NotBe(GfxCodecResult.Success);
		AssertDecodingWorks();
	}

	[Theory]
	[InlineData("jpeg")]
	[InlineData("bmp")]
	public void scanlines_end_where_the_stream_throws(string format)
	{
		//Arrange
		var bytes = pictures[format];
		using var codec = GfxCodec.Create(new FailingStream(bytes) { ReadableBytes = bytes.Length / 2 });
		using var bitmap = new GfxBitmap(codec.Info);

		//Act
		var start = codec.StartScanlineDecode(codec.Info);
		var lines = codec.GetScanlines(bitmap.GetPixels(), Height, bitmap.RowBytes);

		//Assert
		start.Should().Be(GfxCodecResult.Success);
		lines.Should().BeInRange(1, Height - 1);
		AssertDecodingWorks();
	}

	[Theory]
	[InlineData("png")]
	[InlineData("gif")]
	public void incremental_decoding_goes_on_when_the_stream_works_again(string format)
	{
		//Arrange
		var bytes = pictures[format];
		var stream = new FailingStream(bytes) { ReadableBytes = bytes.Length / 2 };
		using var codec = GfxCodec.Create(stream);
		using var bitmap = new GfxBitmap(codec.Info);
		using var expected = GfxBitmap.Decode(bytes);

		//Act
		var start = codec.StartIncrementalDecode(codec.Info, bitmap.GetPixels(), bitmap.RowBytes);
		var first = codec.IncrementalDecode(out var rows);
		stream.IsRepaired = true;
		var second = codec.IncrementalDecode();

		//Assert
		start.Should().Be(GfxCodecResult.Success);
		first.Should().Be(GfxCodecResult.IncompleteInput);
		rows.Should().BePositive();
		second.Should().Be(GfxCodecResult.Success);
		bitmap.Bytes.Should().Equal(expected.Bytes);
	}

	// A WebP picture that announces Exif data is read by a native loop that ends when the stream says it is at its end, and
	// does not look at how much it got.
	[Fact]
	public void reader_that_waits_for_the_end_of_the_stream_ends()
	{
		//Arrange
		var stream = new FailingStream(CreateWebpWithExif()) { ReadableBytes = 9000 };
		GfxCodec codec = null;

		//Act
		GfxHandleDictionaryTestHelpers.RunWithTimeout(
			() => codec = GfxCodec.Create(stream),
			deadlockMessage: "The native code reads for ever.");

		//Assert
		codec.Should().BeNull();
		stream.Failures.Should().BePositive();
		stream.Disposals.Should().Be(1);
	}

	// The same loop with a stream that does not throw: a file that was cut short after its length was asked for.
	[Fact]
	public void reader_that_waits_for_the_end_of_a_stream_that_is_shorter_than_its_length_ends()
	{
		foreach (var givesPart in new[] { false, true })
		{
			//Arrange
			var stream = new FailingStream(CreateWebpWithExif()) { ReadableBytes = 9000, GivesPartOfARead = givesPart, EndsInsteadOfThrowing = true };
			GfxCodec codec = null;

			//Act
			GfxHandleDictionaryTestHelpers.RunWithTimeout(
				() => codec = GfxCodec.Create(stream),
				deadlockMessage: "The native code reads for ever.");

			//Assert
			codec.Should().BeNull();
			stream.Disposals.Should().Be(1);
		}
	}

	[Theory]
	[MemberData(nameof(Formats))]
	public void picture_from_a_stream_that_is_shorter_than_its_length_ends(string format)
	{
		//Arrange
		var bytes = pictures[format];

		foreach (var readable in new[] { 0, 12, 40, 100, bytes.Length / 2, bytes.Length - 1 })
		{
			//Act
			using GfxBitmap bitmap = Decode(new FailingStream(bytes) { ReadableBytes = readable, GivesPartOfARead = true, EndsInsteadOfThrowing = true });

			//Assert
			(bitmap != null && readable <= 40).Should().BeFalse($"{readable} bytes are not a picture");
		}

		static GfxBitmap Decode(Stream stream)
		{
			GfxBitmap bitmap = null;
			GfxHandleDictionaryTestHelpers.RunWithTimeout(() => bitmap = GfxBitmap.Decode(stream), deadlockMessage: "The native code reads for ever.");
			return bitmap;
		}
	}

	[Fact]
	public void stream_read_to_its_end_is_read_again_after_it_was_moved()
	{
		//Arrange
		var dotnet = new FailingStream([1, 2, 3, 4, 5]) { ReadableBytes = 3, GivesPartOfARead = true, EndsInsteadOfThrowing = true };
		using var stream = new GfxManagedStream(dotnet);
		var buffer = new byte[5];
		Func<bool>[] moves = [stream.Rewind, () => stream.Seek(0), () => stream.Move(-3)];

		foreach (var move in moves)
		{
			//Act + Assert
			stream.Read(buffer, 5).Should().Be(3);
			stream.IsAtEnd.Should().BeFalse("it does not know yet");
			stream.Read(buffer, 5).Should().Be(0);
			stream.IsAtEnd.Should().BeTrue();
			stream.Skip(0).Should().Be(0);
			stream.IsAtEnd.Should().BeTrue("a read of nothing says nothing");
			stream.Peek(Marshal.UnsafeAddrOfPinnedArrayElement(GC.AllocateArray<byte>(4, pinned: true), 0), 4).Should().Be(0);
			move().Should().BeTrue();
			stream.IsAtEnd.Should().BeFalse();
		}

		// a duplicate is a stream of its own
		using var whole = new GfxManagedStream(new MemoryStream([1, 2, 3]));
		whole.Read(buffer, 5);
		whole.Read(buffer, 5).Should().Be(0);
		using var duplicate = whole.Duplicate();
		using var fork = whole.Fork();
		duplicate.IsAtEnd.Should().BeFalse();
		duplicate.Read(buffer, 5).Should().Be(3);
		fork.IsAtEnd.Should().BeTrue();
	}

	[Fact]
	public void front_buffered_stream_at_its_end_is_read_again_after_a_rewind()
	{
		//Arrange
		using var stream = new GfxFrontBufferedManagedStream(new FailingStream([1, 2, 3]) { NotSeekable = true }, 10, true);
		var buffer = new byte[5];

		for (var i = 0; i < 2; i++)
		{
			//Act + Assert
			stream.Read(buffer, 5).Should().Be(3);
			stream.Read(buffer, 5).Should().Be(0);
			stream.IsAtEnd.Should().BeTrue();
			stream.Rewind().Should().BeTrue();
			stream.IsAtEnd.Should().BeFalse();
		}
	}

	// A managed stream always says that it is at its end after such a read. This one is made to deny it, as a stream of
	// another kind might: the native code stops by itself.
	[Fact]
	public unsafe void reader_ends_at_a_read_of_nothing_whatever_the_stream_says()
	{
		//Arrange
		using var ordinary = new GfxManagedStream(new MemoryStream());
		var procs = GfxAbstractManagedStream.CreateDelegates();
		procs.fIsAtEnd = &IsAtEndUnlessDenied;
		SkiaApi.sk_managedstream_set_procs(procs);
		GfxCodec codec = null;

		//Act
		GfxHandleDictionaryTestHelpers.RunWithTimeout(
			() => codec = GfxCodec.Create(new StreamThatDeniesItsEnd(new FailingStream(CreateWebpWithExif()) { ReadableBytes = 9000, EndsInsteadOfThrowing = true })),
			deadlockMessage: "The native code reads for ever.");
		SkiaApi.sk_managedstream_set_procs(GfxAbstractManagedStream.CreateDelegates());

		//Assert
		codec.Should().BeNull();
	}

	// Other tests go on with their streams meanwhile.
	[UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
	private static unsafe byte IsAtEndUnlessDenied(IntPtr stream, void* context) =>
		DelegateProxies.GetUserData<GfxAbstractManagedStream>((IntPtr)context, out _) is StreamThatDeniesItsEnd
			? (byte)0
			: DelegateProxies.GfxManagedStreamIsAtEndProxy(stream, context);

	private sealed class StreamThatDeniesItsEnd(Stream stream) : GfxManagedStream(stream, true);

	[Fact]
	public void stream_is_at_its_end_after_a_failed_read_until_it_works_again()
	{
		//Arrange
		var dotnet = new FailingStream([1, 2, 3, 4, 5]) { ReadableBytes = 2 };
		using var stream = new GfxManagedStream(dotnet);
		var buffer = new byte[2];

		//Act + Assert
		stream.Read(buffer, 2).Should().Be(2);
		stream.IsAtEnd.Should().BeFalse();
		stream.Read(buffer, 2).Should().Be(0);
		stream.IsAtEnd.Should().BeTrue();
		stream.Position.Should().Be(2);

		stream.Rewind().Should().BeTrue();
		stream.IsAtEnd.Should().BeFalse();
		stream.Seek(2).Should().BeTrue();
		stream.Read(buffer, 2).Should().Be(0);
		stream.IsAtEnd.Should().BeTrue();

		dotnet.IsRepaired = true;
		stream.Read(buffer, 2).Should().Be(2);
		buffer.Should().Equal(3, 4);
		stream.IsAtEnd.Should().BeFalse();
	}

	[Fact]
	public void front_buffered_stream_gives_what_it_read_before_the_failure()
	{
		//Arrange
		var dotnet = new FailingStream([1, 2, 3, 4, 5, 6, 7, 8]) { ReadableBytes = 6, NotSeekable = true };
		using var stream = new GfxFrontBufferedManagedStream(dotnet, 4, true);
		var buffer = new byte[8];

		//Act + Assert
		stream.Read(buffer, 3).Should().Be(3);
		stream.Rewind().Should().BeTrue();
		stream.Read(buffer, 6).Should().Be(6);
		stream.Read(buffer, 2).Should().Be(0);
		stream.IsAtEnd.Should().BeTrue();
		buffer.Should().Equal(1, 2, 3, 4, 5, 6, 0, 0);
		dotnet.Failures.Should().Be(1);
	}

	[Fact]
	public void front_buffered_stream_whose_first_read_throws_is_empty()
	{
		//Arrange
		using var stream = new GfxFrontBufferedManagedStream(new FailingStream(new byte[8]) { ReadableBytes = 0 }, 4, true);

		//Act + Assert
		stream.Peek(Marshal.UnsafeAddrOfPinnedArrayElement(GC.AllocateArray<byte>(4, pinned: true), 0), 4).Should().Be(0);
		stream.Read(new byte[4], 4).Should().Be(0);
		stream.IsAtEnd.Should().BeTrue();
	}

	[Fact]
	public void data_from_a_stream_that_throws_is_null()
	{
		//Arrange
		var bytes = CreateTestData(5000);
		using var first = new GfxManagedStream(new FailingStream(bytes) { ReadableBytes = 0 });
		using var half = new GfxManagedStream(new FailingStream(bytes) { ReadableBytes = 2500 });

		//Act + Assert
		GfxData.Create(new FailingStream(bytes) { ReadableBytes = 0 }).Should().BeNull();
		GfxData.Create(new FailingStream(bytes) { ReadableBytes = 2500 }).Should().BeNull();
		GfxData.Create(new FailingStream(bytes) { ReadableBytes = 2500, NotSeekable = true }, bytes.Length).Should().BeNull();
		GfxData.Create(new FailingStream(bytes) { ThrowsOnLength = true }, (long)bytes.Length).Should().BeNull();
		GfxData.Create(first).Should().BeNull();
		GfxData.Create(half, (ulong)bytes.Length).Should().BeNull();
		AssertDecodingWorks();
	}

	[Fact]
	public void data_from_a_native_stream_without_a_length_is_empty()
	{
		//Arrange
		using var stream = new GfxManagedStream(new FailingStream(CreateTestData()) { ThrowsOnLength = true });

		//Act
		using var data = GfxData.Create(stream);

		//Assert
		data.Size.Should().Be(0);
	}

	// Here managed code reads the stream, so the exception reaches the caller, as before.
	[Fact]
	public void managed_code_that_reads_the_stream_itself_still_throws_to_the_caller()
	{
		//Arrange
		var bytes = CreateTestData();
		using var stream = new GfxManagedStream(new FailingStream(bytes) { ReadableBytes = 0 });
		using var memory = new GfxDynamicMemoryWStream();
		Action[] calls =
		[
			() => GfxData.Create(new FailingStream(bytes) { ReadableBytes = 0, NotSeekable = true }),
			() => GfxData.Create(new FailingStream(bytes) { ThrowsOnLength = true }),
			() => GfxTypeface.FromStream(new FailingStream(bytes) { ReadableBytes = 0 }),
			() => stream.CopyTo(memory),
			() => stream.ToMemoryStream(),
		];

		//Act + Assert
		foreach (var call in calls)
			call.Should().ThrowExactly<IOException>();
	}

	[Theory]
	[MemberData(nameof(Formats))]
	public void image_from_a_stream_that_throws_is_null(string format)
	{
		//Arrange
		var bytes = pictures[format];

		foreach (var readable in new[] { 0, bytes.Length / 2 })
		{
			using var stream = new GfxManagedStream(new FailingStream(bytes) { ReadableBytes = readable });

			//Act + Assert
			GfxImage.FromEncodedData(new FailingStream(bytes) { ReadableBytes = readable }).Should().BeNull();
			GfxImage.FromEncodedData(stream).Should().BeNull();
		}
	}

	[Fact]
	public void pixels_and_animations_from_a_stream_that_throws_or_is_too_short_are_null()
	{
		//Arrange
		var info = new GfxImageInfo(10, 10);
		using var builder = Animation.CreateBuilder();

		foreach (var ends in new[] { false, true })
		{
			FailingStream CreateStream() => new FailingStream(new byte[info.BytesSize]) { ReadableBytes = 100, EndsInsteadOfThrowing = ends };
			using var pixels = new GfxManagedStream(CreateStream());
			using var animation = new GfxManagedStream(CreateStream());
			using var toBuild = new GfxManagedStream(CreateStream());

			//Act + Assert
			GfxImage.FromPixelCopy(info, CreateStream()).Should().BeNull();
			GfxImage.FromPixelCopy(info, pixels).Should().BeNull();
			Animation.Create(CreateStream()).Should().BeNull();
			Animation.Create(animation).Should().BeNull();
			Animation.TryCreate(CreateStream(), out var none).Should().BeFalse();
			none.Should().BeNull();
			builder.Build(CreateStream()).Should().BeNull();
			builder.Build(toBuild).Should().BeNull();
		}
	}

	[Fact]
	public void data_from_a_native_stream_that_cannot_tell_its_length_is_all_it_has()
	{
		//Arrange
		var bytes = CreateTestData(200000);
		using var stream = new GfxManagedStream(new FailingStream(bytes) { NotSeekable = true, LargestRead = 1460 });
		using var picture = new GfxManagedStream(new FailingStream(pictures["png"]) { NotSeekable = true });
		using var failing = new GfxManagedStream(new FailingStream(bytes) { NotSeekable = true, ReadableBytes = 0 });

		//Act
		using var data = GfxData.Create(stream);
		using var image = GfxImage.FromEncodedData(picture);
		using var empty = GfxData.Create(failing);

		//Assert
		data.AsSpan().SequenceEqual(bytes).Should().BeTrue();
		image.Width.Should().Be(Width);
		empty.Size.Should().Be(0);
	}

	[Fact]
	public void typeface_from_a_native_stream_that_throws_is_null()
	{
		AndroidLayer.SkipOnWindows("the library of SkiaSharp ends the process in DirectWrite there.");
		AndroidLayer.SkipOnMacOS("the library of SkiaSharp ends the process there, for a stream that cannot be copied.");
		//Arrange
		var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "content-font.ttf"));

		foreach (var readable in new[] { 0, 4, bytes.Length / 2 })
		{
			var dotnet = new FailingStream(bytes) { ReadableBytes = readable };
			var stream = new GfxFrontBufferedManagedStream(dotnet, 64, true);

			//Act + Assert
			GfxTypeface.FromStream(stream).Should().BeNull();
			dotnet.Disposals.Should().Be(1);
		}

		GfxTypeface.FromStream(new ThrowingManagedStream()).Should().BeNull();
		using var typeface = GfxTypeface.FromStream(new MemoryStream(bytes));
		typeface.Should().NotBeNull();
	}

	[Fact]
	public void recorded_picture_from_a_stream_that_throws_is_null()
	{
		//Arrange
		using var picture = CreateTestPicture();
		using var data = picture.Serialize();
		var bytes = data.ToArray();

		//Act + Assert
		for (var readable = 0; readable < bytes.Length; readable += 3)
		{
			GfxPicture.Deserialize(new FailingStream(bytes) { ReadableBytes = readable }).Should().BeNull();
			GfxPicture.Deserialize(new FailingStream(bytes) { ReadableBytes = readable, NotSeekable = true }).Should().BeNull();
		}

		using var again = GfxPicture.Deserialize(new FailingStream(bytes));
		again.Should().NotBeNull();
	}

	[Fact]
	public void harfbuzz_blob_has_only_what_the_stream_gave()
	{
		//Arrange
		var bytes = CreateTestData(5000);

		//Act
		using var half = new GfxManagedStream(new FailingStream(bytes) { ReadableBytes = 2500, GivesPartOfARead = true }, true).ToHarfBuzzBlob();
		using var nothing = new GfxManagedStream(new FailingStream(bytes) { ReadableBytes = 0 }, true).ToHarfBuzzBlob();

		//Assert
		half.Length.Should().Be(2500);
		half.AsSpan().SequenceEqual(bytes.AsSpan(0, 2500)).Should().BeTrue();
		nothing.Length.Should().Be(0);
	}

	[Fact]
	public void duplicate_and_fork_of_a_stream_that_throws_are_null()
	{
		//Arrange
		FailingStream[] streams =
		[
			new FailingStream(new byte[100]) { ReadableBytes = 50 },
			new FailingStream(new byte[100]) { ThrowsOnLength = true },
			new FailingStream(new byte[100]) { ThrowsOnPosition = true },
			new FailingStream(new byte[100]) { ThrowsOnSeek = true },
		];

		foreach (var dotnet in streams)
		{
			using var stream = new GfxManagedStream(dotnet);

			//Act + Assert
			stream.Duplicate().Should().BeNull();
			stream.Fork().Should().BeNull();
		}
	}

	[Fact]
	public void stream_that_cannot_be_copied_has_no_duplicate_and_no_fork()
	{
		//Arrange
		using var stream = new GfxFrontBufferedManagedStream(new MemoryStream(new byte[10]), 5);

		//Act + Assert
		stream.Duplicate().Should().BeNull();
		stream.Fork().Should().BeNull();
	}

	// The exception reaches the caller of Dispose, as before. The Debug run also checks at its end that nothing is left.
	[Fact]
	public void codec_whose_stream_throws_when_it_is_disposed_is_released()
	{
		//Arrange
		var dotnet = new FailingStream(pictures["png"]) { ThrowsOnDispose = true };
		var stream = new GfxManagedStream(dotnet, true);
		var handle = stream.Handle;
		var codec = GfxCodec.Create(stream);

		//Act
		Action dispose = () => codec.Dispose();

		//Assert
		dispose.Should().ThrowExactly<IOException>();
		dotnet.Disposals.Should().Be(1);
		codec.Handle.Should().Be(IntPtr.Zero);
		stream.fromNative.Should().Be(1, "the native codec deleted it");
		GfxHandleDictionaryTestHelpers.AssertDeregistered(handle, stream);
		AssertDecodingWorks();
	}

	// The native code deletes the stream when it cannot make a codec of it, and that disposes the .NET stream.
	[Fact]
	public void stream_whose_dispose_throws_is_still_released()
	{
		//Arrange
		var dotnet = new FailingStream(CreateTestData()) { ThrowsOnDispose = true };
		var stream = new GfxManagedStream(dotnet, true);
		var handle = stream.Handle;

		//Act
		var codec = GfxCodec.Create(stream);

		//Assert
		codec.Should().BeNull();
		dotnet.Disposals.Should().Be(1);
		GfxHandleDictionaryTestHelpers.AssertDeregistered(handle, stream);
		AssertDecodingWorks();
	}

	[Fact]
	public void front_buffered_stream_whose_dispose_throws_is_still_released()
	{
		//Arrange
		var dotnet = new FailingStream(CreateTestData()) { ThrowsOnDispose = true, NotSeekable = true };
		var inner = new GfxManagedStream(dotnet, true);
		var stream = new GfxFrontBufferedManagedStream(inner, GfxCodec.MinBufferedBytesNeeded, true);
		var (handle, innerHandle) = (stream.Handle, inner.Handle);

		//Act
		var codec = GfxCodec.Create(stream);

		//Assert
		codec.Should().BeNull();
		dotnet.Disposals.Should().Be(1);
		GfxHandleDictionaryTestHelpers.AssertDeregistered(handle, stream);
		GfxHandleDictionaryTestHelpers.AssertDeregistered(innerHandle, inner);
	}

	private static void AssertIsNotDecoded(Func<Stream> createStream, GfxCodecResult expected)
	{
		using var codec = GfxCodec.Create(createStream(), out var result);
		codec.Should().BeNull();
		result.Should().Be(expected);

		using var codecOfNative = GfxCodec.Create(new GfxManagedStream(createStream(), true), out result);
		codecOfNative.Should().BeNull();
		result.Should().NotBe(GfxCodecResult.Success);

		GfxBitmap.Decode(createStream()).Should().BeNull();
		GfxBitmap.Decode(new GfxManagedStream(createStream(), true)).Should().BeNull();
		GfxBitmap.DecodeBounds(createStream()).IsEmpty.Should().BeTrue();
		AssertDecodingWorks();
	}

	/// <summary>An ordinary picture is decoded on the thread that has just seen the failure.</summary>
	private static void AssertDecodingWorks()
	{
		foreach (var (format, bytes) in pictures)
		{
			using var bitmap = GfxBitmap.Decode(new MemoryStream(bytes));
			bitmap.Should().NotBeNull(format);
			bitmap.Width.Should().Be(Width, format);
		}
	}

	private static (string Result, byte[] Pixels) DecodePixels(Stream stream)
	{
		using var codec = GfxCodec.Create(stream, out var created);
		if (codec == null)
			return ($"{created}", []);

		using var bitmap = new GfxBitmap(codec.Info);
		bitmap.Erase(GfxColors.Transparent);
		var decoded = codec.GetPixels(codec.Info, bitmap.GetPixels());
		return ($"{created} {decoded}", bitmap.Bytes);
	}

	private static Dictionary<string, byte[]> CreatePictures()
	{
		using var noise = new GfxBitmap(new GfxImageInfo(Width, Height, GfxColorType.Rgba8888, GfxAlphaType.Opaque));
		noise.Pixels = CreateNoise(Width * Height);

		return new Dictionary<string, byte[]>
		{
			["png"] = Encode(GfxEncodedImageFormat.Png, 100),
			["jpeg"] = Encode(GfxEncodedImageFormat.Jpeg, 90),
			["webp"] = Encode(GfxEncodedImageFormat.Webp, 80),
			["webp-lossless"] = Encode(GfxEncodedImageFormat.Webp, 100),
			["webp-alpha"] = EncodeWithAlpha(),
			["webp-animated"] = EncodeAnimated(),
			["gif"] = CreateGif(),
			["bmp"] = CreateBmp(),
		};

		byte[] Encode(GfxEncodedImageFormat format, int quality)
		{
			using var data = noise.Encode(format, quality);
			return data.ToArray();
		}

		// The extended format, with a chunk for the alpha.
		byte[] EncodeWithAlpha()
		{
			using var bitmap = new GfxBitmap(new GfxImageInfo(Width, Height, GfxColorType.Rgba8888, GfxAlphaType.Unpremul));
			bitmap.Pixels = noise.Pixels.Select((color, i) => color.WithAlpha((byte)i)).ToArray();
			using var data = bitmap.Encode(GfxEncodedImageFormat.Webp, 80);
			return data.ToArray();
		}

		byte[] EncodeAnimated()
		{
			var frame = new GfxWebpEncoderFrame(noise, TimeSpan.FromMilliseconds(100));
			using var data = GfxWebpEncoder.EncodeAnimated([frame, frame], GfxWebpEncoderOptions.Default);
			return data.ToArray();
		}
	}

	private static GfxColor[] CreateNoise(int count)
	{
		var random = new Random(1);
		return Enumerable.Range(0, count)
			.Select(_ => new GfxColor((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256)))
			.ToArray();
	}

	private static byte[] CreateGif()
	{
		// 128 colors in 8 bits a pixel; a clear code (128) after every 100 pixels keeps the codes at 8 bits.
		var random = new Random(2);
		var codes = Enumerable.Range(0, Width * Height)
			.SelectMany(i => i % 100 == 0 ? new[] { (byte)128, (byte)random.Next(128) } : [(byte)random.Next(128)])
			.Append((byte)129)
			.ToArray();

		var gif = new MemoryStream();
		gif.Write(Encoding.ASCII.GetBytes("GIF89a"));
		gif.Write([Width, 0, Height, 0, 0xF6, 0, 0]);
		for (var i = 0; i < 128; i++)
			gif.Write([(byte)(i * 2), (byte)(255 - i), (byte)i]);
		gif.Write([0x2C, 0, 0, 0, 0, Width, 0, Height, 0, 0, 7]);
		foreach (var block in codes.Chunk(255))
		{
			gif.WriteByte((byte)block.Length);
			gif.Write(block);
		}
		gif.Write([0, 0x3B]);
		return gif.ToArray();
	}

	// Only the head: it announces Exif data, which come at the end of a file.
	// Skia copies an icon with the length its stream claims, and used the copy it did not get, which ended the process.
	[Theory]
	[InlineData(1, false, false)]
	[InlineData(1, true, false)]
	[InlineData(1, false, true)]
	[InlineData(2, false, false)]
	[InlineData(2, true, true)]
	public void icon_that_is_shorter_than_its_length_is_no_picture(byte kind, bool throws, bool notSeekable)
	{
		//Arrange
		var icon = CreateIcon(kind);
		FailingStream Cut() => new FailingStream(icon) { ReadableBytes = icon.Length - 100, GivesPartOfARead = true, EndsInsteadOfThrowing = !throws, NotSeekable = notSeekable };

		//Act
		using var whole = GfxBitmap.Decode(new MemoryStream(icon));
		using var codec = GfxCodec.Create(Cut(), out var result);
		using var bitmap = GfxBitmap.Decode(Cut());
		using var image = notSeekable ? null : GfxImage.FromEncodedData(Cut()); // managed code reads the others itself

		//Assert
		whole.GetPixel(3, 3).Should().Be(GfxColors.Red);
		codec.Should().BeNull();
		result.Should().NotBe(GfxCodecResult.Success);
		bitmap.Should().BeNull();
		image.Should().BeNull();
	}

	// As above, without the copy that GfxCodec.Create makes.
	[Theory]
	[InlineData(1)]
	[InlineData(2)]
	public void native_library_refuses_an_icon_that_is_shorter_than_its_length(byte kind)
	{
		//Arrange
		AndroidLayer.Skip("SkiaSharp's library has the fault.");
		var icon = CreateIcon(kind);
		using var cut = new GfxManagedStream(new FailingStream(icon) { ReadableBytes = icon.Length - 100, GivesPartOfARead = true, EndsInsteadOfThrowing = true }, true);

		//Act
		var codec = NewCodec(cut, out var result);

		//Assert
		codec.Should().Be(IntPtr.Zero);
		result.Should().Be(GfxCodecResult.IncompleteInput);

		static unsafe IntPtr NewCodec(GfxStream stream, out GfxCodecResult result)
		{
			fixed (GfxCodecResult* r = &result)
			{
				var codec = SkiaApi.sk_codec_new_from_stream(stream.Handle, r);
				stream.RevokeOwnership(null);
				return codec;
			}
		}
	}

	[Fact]
	public void icon_file_that_is_cut_after_it_was_opened_is_no_picture()
	{
		//Arrange
		var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
		var icon = CreateIcon(1);
		File.WriteAllBytes(path, icon);
		try
		{
			using var whole = GfxCodec.Create(path);
			using var stream = new GfxFileStream(path);
			try
			{
				using var cut = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
				cut.SetLength(icon.Length - 100);
			}
			catch (IOException) when (OperatingSystem.IsWindows())
			{
				Assert.Skip("Windows does not cut a file that is open.");
			}

			//Act
			using var codec = GfxCodec.Create(stream);

			//Assert
			whole.Info.Width.Should().Be(Width);
			codec.Should().BeNull();
		}
		finally
		{
			File.Delete(path);
		}
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void icon_in_the_middle_of_a_stream_is_read(bool notSeekable)
	{
		//Arrange
		var content = new byte[1000].Concat(CreateIcon(1)).ToArray();
		var stream = new FailingStream(content) { NotSeekable = notSeekable };
		stream.ReadExactly(new byte[1000]);

		//Act
		using var codec = GfxCodec.Create(stream, out var result);

		//Assert
		result.Should().Be(GfxCodecResult.Success);
		codec.Info.Width.Should().Be(Width);
		codec.Info.Height.Should().Be(Height);
	}

	// One entry: a bitmap of 32 bits without its file header, and a mask.
	private static byte[] CreateIcon(byte kind)
	{
		var mask = (Width + 31) / 32 * 4 * Height;
		var icon = new byte[22 + 40 + Width * Height * 4 + mask];
		icon[2] = kind;
		icon[4] = 1;
		icon[6] = (byte)Width;
		icon[7] = (byte)Height;
		icon[12] = 32;
		BitConverter.TryWriteBytes(icon.AsSpan(14), icon.Length - 22);
		icon[18] = 22;
		icon[22] = 40;
		icon[26] = (byte)Width;
		icon[30] = (byte)(Height * 2);
		icon[34] = 1;
		icon[36] = 32;
		for (var i = 0; i < Width * Height; i++)
			new byte[] { 0, 0, 255, 255 }.CopyTo(icon, 62 + i * 4);
		return icon;
	}

	private static byte[] CreateWebpWithExif()
	{
		var webp = new byte[20000];
		Encoding.ASCII.GetBytes("RIFF????WEBPVP8X").CopyTo(webp, 0);
		webp[16] = 10;
		webp[20] = 0x08;
		return webp;
	}

	private static byte[] CreateBmp()
	{
		var bmp = new byte[54 + Width * Height * 4];
		new Random(3).NextBytes(bmp.AsSpan(54));
		Encoding.ASCII.GetBytes("BM").CopyTo(bmp, 0);
		BitConverter.TryWriteBytes(bmp.AsSpan(2), bmp.Length);
		bmp[10] = 54;
		bmp[14] = 40;
		bmp[18] = Width;
		bmp[22] = Height;
		bmp[26] = 1;
		bmp[28] = 32;
		return bmp;
	}

	/// <summary>A stream class of an application, all of whose methods throw.</summary>
	private sealed class ThrowingManagedStream : GfxAbstractManagedStream
	{
		protected internal override IntPtr OnRead(IntPtr buffer, IntPtr size) => throw new InvalidOperationException();

		protected internal override IntPtr OnPeek(IntPtr buffer, IntPtr size) => throw new InvalidOperationException();

		protected internal override bool OnIsAtEnd() => throw new InvalidOperationException();

		protected internal override bool OnHasPosition() => throw new InvalidOperationException();

		protected internal override bool OnHasLength() => throw new InvalidOperationException();

		protected internal override bool OnRewind() => throw new InvalidOperationException();

		protected internal override IntPtr OnGetPosition() => throw new InvalidOperationException();

		protected internal override IntPtr OnGetLength() => throw new InvalidOperationException();

		protected internal override bool OnSeek(IntPtr position) => throw new InvalidOperationException();

		protected internal override bool OnMove(int offset) => throw new InvalidOperationException();

		protected internal override IntPtr OnCreateNew() => throw new InvalidOperationException();
	}
}
