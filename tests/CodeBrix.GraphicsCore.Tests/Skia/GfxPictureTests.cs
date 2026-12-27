using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxPictureTests : GfxTest
{
	private static readonly byte[] MagicBytes = {
		(byte)'s', (byte)'k', (byte)'i', (byte)'a', (byte)'p', (byte)'i', (byte)'c', (byte)'t'
	};

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_serialize_to_data()
	{
		//Arrange
		using var picture = CreateTestPicture();

		//Act
		using var data = picture.Serialize();
		//Act + Assert
		data.Should().NotBeNull();

		var span = data.AsSpan();
		(span.Length > 8).Should().BeTrue();
		span.Slice(0, 8).ToArray().Should().Equal(MagicBytes);
	}

	[Fact]
	public void can_serialize_to_stream()
	{
		//Arrange
		using var picture = CreateTestPicture();

		using var stream = new MemoryStream();
		//Act
		picture.Serialize(stream);

		//Assert
		(stream.Length > 8).Should().BeTrue();
		stream.ToArray().Take(8).Should().Equal(MagicBytes);
	}

	[Fact]
	public void can_deserialize_from_data()
	{
		//Arrange
		using var picture = CreateTestPicture();
		using var data = picture.Serialize();

		using var bmp = new GfxBitmap(40, 40);
		using var cnv = new GfxCanvas(bmp);

		//Act
		using var deserialized = GfxPicture.Deserialize(data);
		//Act + Assert
		deserialized.CullRect.Should().Be(GfxRect.Create(0, 0, 40, 40));
		cnv.DrawPicture(deserialized);

		ValidateTestBitmap(bmp);
	}

	[Fact]
	public void can_deserialize_from_stream()
	{
		//Arrange
		using var picture = CreateTestPicture();
		using var data = picture.Serialize();
		using var stream = new MemoryStream(data.ToArray());

		using var bmp = new GfxBitmap(40, 40);
		using var cnv = new GfxCanvas(bmp);

		//Act
		using var deserialized = GfxPicture.Deserialize(stream);
		//Act + Assert
		deserialized.CullRect.Should().Be(GfxRect.Create(0, 0, 40, 40));
		cnv.DrawPicture(deserialized);

		ValidateTestBitmap(bmp);
	}

	[Fact]
	public void can_deserialize_from_file_stream()
	{
		//Act
		var tempFile = Path.GetTempFileName();
		//Assert
		try
		{
			using (var picture = CreateTestPicture())
			using (var output = File.Create(tempFile))
			{
				picture.Serialize(output);
			}

			using var input = File.OpenRead(tempFile);
			using var deserialized = GfxPicture.Deserialize(input);
			deserialized.Should().NotBeNull();

			using var bmp = new GfxBitmap(40, 40);
			using var cnv = new GfxCanvas(bmp);
			cnv.DrawPicture(deserialized);

			ValidateTestBitmap(bmp);
		}
		finally
		{
			File.Delete(tempFile);
		}
	}

	[Fact]
	public void can_playback()
	{
		//Act + Assert
		using var picture = CreateTestPicture();

		using var bmp = new GfxBitmap(40, 40);
		using var cnv = new GfxCanvas(bmp);

		picture.Playback(cnv);

		ValidateTestBitmap(bmp);
	}

	[Fact]
	public void can_draw_picture()
	{
		//Act + Assert
		using var picture = CreateTestPicture();

		using var bmp = new GfxBitmap(40, 40);
		using var cnv = new GfxCanvas(bmp);

		cnv.DrawPicture(picture);

		ValidateTestBitmap(bmp);
	}

	[Fact]
	public void can_get_approximate_operation_count()
	{
		//Act
		using var picture = CreateTestPicture();

		//Assert
		picture.ApproximateOperationCount.Should().Be(5);
	}

	[Fact]
	public void can_get_approximate_bytes_used()
	{
		//Act
		using var picture = CreateTestPicture();

		//Assert
		(picture.ApproximateBytesUsed > 0).Should().BeTrue();
	}

	[Fact]
	public void encodes_image_into_picture()
	{
		//Act + Assert
		// create an image
		using var sourceBitmap = CreateTestBitmap();

		// create a picture that has an image in it
		using var picRecorder = new GfxPictureRecorder();
		using var picCanvas = picRecorder.BeginRecording(GfxRect.Create(0, 0, 40, 40));
		picCanvas.DrawBitmap(sourceBitmap, 0, 0, GfxSamplingOptions.Default);
		using var picture = picRecorder.EndRecording();

		// serialize and then deserialize the picture
		using var serialized = picture.Serialize();
		using var deserialized = GfxPicture.Deserialize(serialized);

		// draw the picture into a new bitmap
		using var desBitmap = new GfxBitmap(40, 40);
		using var destCanvas = new GfxCanvas(desBitmap);
		destCanvas.DrawPicture(deserialized);

		// make sure the bitmap made it through the serialization
		ValidateTestBitmap(desBitmap);
	}
}
