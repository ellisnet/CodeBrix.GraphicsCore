using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxDocumentTests : GfxTest
{
	[Fact]
	public void pdf_file_is_closed()
	{
		//Act
		var path = Path.Combine(PathToImages, Guid.NewGuid().ToString("D") + ".pdf");

		//Act + Assert
		using (var doc = GfxDocument.CreatePdf(path))
		{
			doc.Should().NotBeNull();
			doc.BeginPage(100, 100).Should().NotBeNull();

			doc.EndPage();
			doc.Close();
		}

		File.Delete(path);
	}

	[Fact]
	public void pdf_file_with_non_ascii_path_is_closed()
	{
		//Act
		var path = Path.Combine(PathToImages, Guid.NewGuid().ToString("D") + "上田雅美.pdf");

		//Act + Assert
		using (var doc = GfxDocument.CreatePdf(path))
		{
			doc.Should().NotBeNull();
			doc.BeginPage(100, 100).Should().NotBeNull();

			doc.EndPage();
			doc.Close();
		}

		File.Delete(path);
	}

	[Fact]
	public void xps_file_is_closed()
	{
		//Arrange
		Assert.SkipWhen(!SupportsXps, "XPS is only supported on desktop/server Windows");

		//Act
		var path = Path.Combine(PathToImages, Guid.NewGuid().ToString("D") + ".xps");

		//Act + Assert
		using (new GfxAutoCoInitialize())
		using (var doc = GfxDocument.CreateXps(path))
		{
			doc.Should().NotBeNull();
			doc.BeginPage(100, 100).Should().NotBeNull();

			doc.EndPage();
			doc.Close();
		}

		DeleteOnceClosed(path);
	}

	// Another process, a virus scanner for example, can have a new file open for a moment. A file that this process still
	// has open stays open, and the last attempt throws.
	private static void DeleteOnceClosed(string path)
	{
		for (var attempt = 0; attempt < 20; attempt++)
		{
			try
			{
				File.Delete(path);
				return;
			}
			catch (IOException)
			{
				Thread.Sleep(100);
			}
		}

		File.Delete(path);
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_create_pdf()
	{
		using (var stream = new MemoryStream())
		{
			using (var doc = GfxDocument.CreatePdf(stream))
			{
				doc.Should().NotBeNull();
				doc.BeginPage(100, 100).Should().NotBeNull();

				doc.EndPage();
				doc.Close();
			}

			(stream.Length > 0).Should().BeTrue();
			(stream.Position > 0).Should().BeTrue();
		}
	}

	[Fact]
	public void can_create_pdf_with_metadata()
	{
		//Arrange
		var metadata = GfxDocumentPdfMetadata.Default;
		//Act
		metadata.Author = "SkiaSharp Team";

		//Assert
		using (var stream = new MemoryStream())
		{
			using (var doc = GfxDocument.CreatePdf(stream, metadata))
			{
				doc.Should().NotBeNull();
				doc.BeginPage(100, 100).Should().NotBeNull();

				doc.EndPage();
				doc.Close();
			}

			(stream.Length > 0).Should().BeTrue();
			(stream.Position > 0).Should().BeTrue();

			stream.Position = 0;
			using (var reader = new StreamReader(stream))
			{
				var contents = reader.ReadToEnd();
				contents.Should().Contain("/Author (SkiaSharp Team)");
			}
		}
	}

	[Theory]
	[InlineData(0, 0)]
	[InlineData(-8, 0)]
	[InlineData(9, 0)]
	[InlineData(14, 0)]
	[InlineData(-12, 0)]
	[InlineData(5, 30)]
	[InlineData(5, 45)]
	[InlineData(-3, -30)]
	public void date_has_the_offset_of_its_time_zone_at_every_hour(int hours, int minutes)
	{
		//Arrange
		// With such an offset, local time and UTC are on different days for a part of the day.
		var offset = new TimeSpan(hours, minutes, 0);
		var zone = TimeZoneInfo.CreateCustomTimeZone("Test", offset, "Test", "Test");

		for (var hour = 0; hour < 24; hour++)
		{
			//Act
			var date = GfxTimeDateTimeInternal.Create(new DateTime(2026, 3, 1, hour, 8, 9), zone);

			//Assert
			((int)date.fTimeZoneMinutes).Should().Be(hours * 60 + minutes);
			new DateTime(date.fYear, date.fMonth, date.fDay, date.fHour, date.fMinute, date.fSecond).Should().Be(new DateTime(2026, 3, 1, hour, 8, 9));
		}
	}

	[Fact]
	public void date_in_utc_has_no_offset_in_any_time_zone()
	{
		//Arrange
		var zone = TimeZoneInfo.CreateCustomTimeZone("Test", TimeSpan.FromHours(-8), "Test", "Test");

		//Act
		var date = GfxTimeDateTimeInternal.Create(new DateTime(2026, 3, 1, 2, 8, 9, DateTimeKind.Utc), zone);

		//Assert
		((int)date.fTimeZoneMinutes).Should().Be(0);
		((int)date.fDay).Should().Be(1);
		((int)date.fHour).Should().Be(2);
	}

	[Theory]
	[InlineData(DateTimeKind.Local)]
	[InlineData(DateTimeKind.Unspecified)]
	public void date_has_the_offset_of_this_machine(DateTimeKind kind)
	{
		for (var hour = 0; hour < 24; hour++)
		{
			//Arrange
			var time = new DateTime(2026, 7, 1, hour, 8, 9, kind);

			//Act
			var date = GfxTimeDateTimeInternal.Create(time);

			//Assert
			((int)date.fTimeZoneMinutes).Should().Be((int)new DateTimeOffset(time).Offset.TotalMinutes);
		}
	}

	[Fact]
	public void pdf_metadata_has_the_dates_with_their_offsets()
	{
		AndroidLayer.Skip("the date can be given in another time zone. PdfDateTests checks the moment.");
		//Arrange
		var metadata = GfxDocumentPdfMetadata.Default;
		metadata.Creation = new DateTime(2026, 5, 6, 2, 8, 9, DateTimeKind.Utc);
		metadata.Modified = new DateTime(2026, 5, 7, 23, 8, 9, DateTimeKind.Local);
		var offset = new DateTimeOffset(metadata.Modified.Value).Offset;
		using var stream = new MemoryStream();

		//Act
		using (var doc = GfxDocument.CreatePdf(stream, metadata))
		{
			doc.BeginPage(100, 100);
			doc.EndPage();
			doc.Close();
		}

		//Assert
		var contents = System.Text.Encoding.Latin1.GetString(stream.ToArray());
		contents.Should().Contain("/CreationDate (D:20260506020809+00'00')");
		contents.Should().Contain($"/ModDate (D:20260507230809{(offset < TimeSpan.Zero ? "-" : "+")}{offset:hh\\'mm\\'})");
	}

	// The PDF backend first offers a lazy image's encoded bytes to the JPEG
	// decoder, so a PNG makes libjpeg fail through setjmp/longjmp.
	[Fact]
	public void issue_5645_lazy_image_can_be_drawn_on_pdf()
	{
		//Arrange
		using var image = CreateLazyPngImage();
		using var stream = new GfxDynamicMemoryWStream();

		//Act
		using (var doc = GfxDocument.CreatePdf(stream))
		{
			var canvas = doc.BeginPage(image.Width, image.Height);
			canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default);
			doc.EndPage();
			doc.Close();
		}

		//Assert
		(stream.BytesWritten > 0).Should().BeTrue();
	}

	[Fact]
	public void issue_5645_lazy_image_shader_can_be_drawn_on_pdf()
	{
		//Arrange
		using var image = CreateLazyPngImage();
		using var shader = image.ToShader(GfxShaderTileMode.Repeat, GfxShaderTileMode.Repeat);
		using var paint = new GfxPaint { Shader = shader };
		using var stream = new GfxDynamicMemoryWStream();

		//Act
		using (var doc = GfxDocument.CreatePdf(stream))
		{
			var canvas = doc.BeginPage(image.Width, image.Height);
			canvas.DrawRect(GfxRect.Create(image.Width, image.Height), paint);
			doc.EndPage();
			doc.Close();
		}

		//Assert
		(stream.BytesWritten > 0).Should().BeTrue();
	}

	static GfxImage CreateLazyPngImage()
	{
		using var bitmap = new GfxBitmap(64, 48);
		bitmap.Erase(GfxColors.Red);
		using var source = GfxImage.FromBitmap(bitmap);
		using var encoded = source.Encode(GfxEncodedImageFormat.Png, 100);

		var image = GfxImage.FromEncodedData(encoded);
		image.IsLazyGenerated.Should().BeTrue();
		return image;
	}

	[Fact]
	public void managed_stream_dispose_order()
	{
		using (var stream = new MemoryStream())
		using (var doc = GfxDocument.CreatePdf(stream))
		{
			doc.Should().NotBeNull();
			doc.BeginPage(100, 100).Should().NotBeNull();

			doc.EndPage();
			doc.Close();
			doc.Dispose();

			stream.Flush();

			(stream.Length > 0).Should().BeTrue();
			(stream.Position > 0).Should().BeTrue();
		}
	}

	[Fact]
	public void can_create_xps()
	{
		//Act
		Assert.SkipWhen(!SupportsXps, "XPS is only supported on desktop/server Windows");

		//Assert
		using (var stream = new MemoryStream())
		{
			using (new GfxAutoCoInitialize())
			using (var doc = GfxDocument.CreateXps(stream))
			{
				doc.Should().NotBeNull();
				doc.BeginPage(100, 100).Should().NotBeNull();

				doc.EndPage();
				doc.Close();
			}

			(stream.Length > 0).Should().BeTrue();
			(stream.Position > 0).Should().BeTrue();
		}
	}

	[Fact]
	public void can_create_xps_with_options()
	{
		//Arrange
		Assert.SkipWhen(!SupportsXps, "XPS is only supported on desktop/server Windows");

		//Act
		var options = new GfxDocumentXpsOptions { Dpi = 150, AllowNoPngs = true };

		//Assert
		using (var stream = new MemoryStream())
		{
			using (new GfxAutoCoInitialize())
			using (var doc = GfxDocument.CreateXps(stream, options))
			{
				doc.Should().NotBeNull();
				doc.BeginPage(100, 100).Should().NotBeNull();

				doc.EndPage();
				doc.Close();
			}

			(stream.Length > 0).Should().BeTrue();
			(stream.Position > 0).Should().BeTrue();
		}
	}

	[Fact]
	public void create_xps_returns_null_where_unsupported()
	{
		//Arrange
		Assert.SkipWhen(SupportsXps, "XPS is supported on this platform");

		//Act
		var options = new GfxDocumentXpsOptions { Dpi = 150, AllowNoPngs = true };

		//Assert
		using (var stream = new MemoryStream())
		{
			using (new GfxAutoCoInitialize())
			{
				GfxDocument.CreateXps(stream).Should().BeNull();
				GfxDocument.CreateXps(stream, options).Should().BeNull();
			}

			(stream.Length == 0).Should().BeTrue();
			(stream.Position == 0).Should().BeTrue();
		}
	}


	[Fact]
	public async Task stream_is_not_collected_prematurely()
	{
		//Arrange
		DoWork(out var handle, out var weakStream);

		//Act
		await GfxHandleDictionaryTestHelpers.CollectGarbageAndAssertCollectedAsync(handle, weakStream);

		//Act + Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DoWork(out IntPtr streamHandle, out WeakReference streamRef)
		{
			using (var document = CreateDocument(out streamHandle, out streamRef))
			{
				using (var pageCanvas = document.BeginPage(792, 842))
				{
					document.EndPage();
				}

				CollectGarbage();

				GfxObject.GetInstance<GfxDynamicMemoryWStream>(streamHandle, out _).Should().BeTrue();

				document.Close();
			}

			GfxObject.GetInstance<GfxDynamicMemoryWStream>(streamHandle, out _).Should().BeTrue();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static GfxDocument CreateDocument(out IntPtr streamHandle, out WeakReference streamRef)
		{
			var stream = new GfxDynamicMemoryWStream();
			GfxHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);

			return GfxDocument.CreatePdf(stream, new GfxDocumentPdfMetadata());
		}
	}
}
