using System;
using System.IO;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxDataTests : GfxTest
{
	private readonly static byte[] OddData = new byte[] { 1, 3, 5, 7, 9 };

	[Fact]
	public void empty_data_is_not_disposed()
	{
		//Act
		var empty = GfxData.Empty;
		//Act + Assert
		GfxObject.GetInstance<GfxData>(empty.Handle, out _).Should().BeTrue();

		empty.Dispose();
		GfxObject.GetInstance<GfxData>(empty.Handle, out _).Should().BeTrue();
	}

	[Fact]
	public void empty_and_zero_length_same_object()
	{
		//Arrange
		var empty = GfxData.Empty;
		//Act
		var zero = GfxData.Create(0);

		//Assert
		zero.Should().BeSameAs(empty);
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void valid_data_properties()
	{
		//Act
		var data = GfxData.CreateCopy(OddData);

		//Assert
		data.Size.Should().Be(OddData.Length);
		data.ToArray().Should().Equal(OddData);
	}

	[Fact]
	public void create_copy_rejects_length_larger_than_array()
		=> FluentActions.Invoking(() => GfxData.CreateCopy(OddData, (ulong)OddData.Length + 1)).Should().ThrowExactly<ArgumentOutOfRangeException>();

	[Theory]
	[InlineData(null, new byte[] { 0 })]
	[InlineData("", new byte[] { 0 })]
	[InlineData("A", new byte[] { 65, 0 })]
	[InlineData("ABC", new byte[] { 65, 66, 67, 0 })]
	[InlineData("https://example.com/path/to/a/document?query=annotation#destination", null)]
	[InlineData("上田", new byte[] { 63, 63, 0 })]
	[InlineData("a😀b", new byte[] { 97, 63, 63, 98, 0 })]
	[InlineData("embedded\0null", new byte[] { 101, 109, 98, 101, 100, 100, 101, 100, 0, 110, 117, 108, 108, 0 })]
	public void issue5426_from_c_string_includes_null_terminator(string str, byte[] expected)
	{
		//Arrange
		expected ??= System.Text.Encoding.ASCII.GetBytes((str ?? string.Empty) + '\0');

		//Act
		using var data = GfxData.FromCString(str);

		//Assert
		data.Size.Should().Be(expected.Length);
		data.ToArray().Should().Equal(expected);
	}

	[Fact]
	public void as_stream_returns_correct_stream_data()
	{
		//Arrange
		var data = GfxData.CreateCopy(OddData);

		var stream = data.AsStream();

		var buffer = new byte[5];
		//Act
		stream.ReadAtLeast(buffer, 5, throwOnEndOfStream: false);

		//Assert
		buffer.Should().Equal(OddData);
	}

	[Fact]
	public void can_write_to_as_stream()
	{
		//Arrange
		var data = GfxData.Create(5);

		var stream = data.AsStream();
		//Act
		stream.Write(OddData, 0, 5);

		//Assert
		data.ToArray().Should().Equal(OddData);
	}

	[Fact]
	public void can_copy_to_as_stream()
	{
		//Arrange
		var data = GfxData.Create(5);

		var stream = data.AsStream();
		var ms = new MemoryStream(OddData);
		//Act
		ms.CopyTo(stream);

		//Assert
		data.ToArray().Should().Equal(OddData);
	}

	[Theory]
	[InlineData(null, 0, 0, 0)]
	[InlineData("", 0, 0, 0)]
	[InlineData("H", 1, 1, 2)]
	[InlineData("Hello World!", 12, 12, 13)]
	[InlineData("Hello World!!", 13, 13, 14)]
	[InlineData("上田雅美", 4, 12, 13)]
	public void strings_are_converted_with_null_terminator(string str, int length, int byteLength, int terminatedLength)
	{
		//Act + Assert
		(str?.Length ?? 0).Should().Be(length);

		var bytes = StringUtilities.GetEncodedText(str, GfxTextEncoding.Utf8);
		bytes.Length.Should().Be(byteLength);

		bytes = StringUtilities.GetEncodedText(str, GfxTextEncoding.Utf8, true);
		bytes.Length.Should().Be(terminatedLength);
	}

	[Fact]
	public void no_delegate_data_can_be_created()
	{
		//Act
		var memory = Marshal.AllocCoTaskMem(10);

		//Act + Assert
		using (var data = GfxData.Create(memory, 10))
		{
			data.Data.Should().Be(memory);
			data.Size.Should().Be(10);
		}

		Marshal.FreeCoTaskMem(memory);
	}

	[Fact]
	public void release_data_was_invoked()
	{
		//Act
		bool released = false;

		//Act + Assert
		var onRelease = new GfxDataReleaseDelegate((addr, ctx) =>
		{
			Marshal.FreeCoTaskMem(addr);
			released = true;
			ctx.Should().Be("RELEASING!");
		});

		var memory = Marshal.AllocCoTaskMem(10);

		using (var data = GfxData.Create(memory, 10, onRelease, "RELEASING!"))
		{
			data.Data.Should().Be(memory);
			data.Size.Should().Be(10);
		}

		released.Should().BeTrue("The GfxDataReleaseDelegate was not called.");
	}

	[Fact(Skip = "Doesn't work as it relies on memory being overwritten by an external process.")]
	public void data_disposed_returns_invalid_stream()
	{
		//Arrange
		// create data
		var data = GfxData.CreateCopy(OddData);

		// get the stream
		var stream = data.AsStream();

		//Act
		// nuke the data
		data.Dispose();
		//Act + Assert
		data.Handle.Should().Be(IntPtr.Zero);

		// read the stream
		var buffer = new byte[OddData.Length];
		stream.ReadAtLeast(buffer, buffer.Length, throwOnEndOfStream: false);

		// since the data was nuked, they will differ
		buffer.Should().NotEqual(OddData);
	}

	// Reference implementation: the previous (buffered) SaveTo path — copy native memory into a
	// pooled managed buffer with Marshal.Copy, then write that buffer to the stream. Used as the
	// oracle to prove the current (span-based) SaveTo is byte-for-byte identical.
	private static unsafe void SaveToBuffered(GfxData data, Stream target)
	{
		const int CopyBufferSize = 81920;
		var ptr = data.Data;
		var total = data.Size;
		var buffer = new byte[CopyBufferSize];
		for (var left = total; left > 0;)
		{
			var copyCount = (int)Math.Min(CopyBufferSize, left);
			Marshal.Copy(ptr, buffer, 0, copyCount);
			left -= copyCount;
			ptr += copyCount;
			target.Write(buffer, 0, copyCount);
		}
		GC.KeepAlive(data);
	}

	[Theory]
	// Sizes chosen to cross the 81920-byte internal chunk boundary: empty, sub-chunk, exactly one
	// chunk, one chunk + 1, and several chunks + a partial tail.
	[InlineData(0)]
	[InlineData(1)]
	[InlineData(5)]
	[InlineData(81919)]
	[InlineData(81920)]
	[InlineData(81921)]
	[InlineData(200000)]
	public void save_to_matches_buffered_reference(int size)
	{
		//Arrange
		var bytes = new byte[size];
		for (var i = 0; i < size; i++)
			bytes[i] = (byte)(i * 31 + 7);

		using var data = GfxData.CreateCopy(bytes);

		using var actual = new MemoryStream();
		data.SaveTo(actual);

		using var expected = new MemoryStream();
		//Act
		SaveToBuffered(data, expected);

		//Assert
		// The written stream must equal both the buffered-reference output and the source bytes.
		actual.ToArray().Should().Equal(expected.ToArray());
		actual.ToArray().Should().Equal(bytes);
		actual.Length.Should().Be(size);
	}
}
