using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKDocumentTests : SKTest
{
	[Fact]
	public void pdf_file_is_closed()
	{
		//Act
		var path = Path.Combine(PathToImages, Guid.NewGuid().ToString("D") + ".pdf");

		//Act + Assert
		using (var doc = SKDocument.CreatePdf(path))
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
		using (var doc = SKDocument.CreatePdf(path))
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
		using (new SKAutoCoInitialize())
		using (var doc = SKDocument.CreateXps(path))
		{
			doc.Should().NotBeNull();
			doc.BeginPage(100, 100).Should().NotBeNull();

			doc.EndPage();
			doc.Close();
		}

		File.Delete(path);
	}

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void can_create_pdf()
	{
		using (var stream = new MemoryStream())
		{
			using (var doc = SKDocument.CreatePdf(stream))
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
		var metadata = SKDocumentPdfMetadata.Default;
		//Act
		metadata.Author = "SkiaSharp Team";

		//Assert
		using (var stream = new MemoryStream())
		{
			using (var doc = SKDocument.CreatePdf(stream, metadata))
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

	// The PDF backend first offers a lazy image's encoded bytes to the JPEG
	// decoder, so a PNG makes libjpeg fail through setjmp/longjmp.
	[Fact]
	public void issue_5645_lazy_image_can_be_drawn_on_pdf()
	{
		//Arrange
		using var image = CreateLazyPngImage();
		using var stream = new SKDynamicMemoryWStream();

		//Act
		using (var doc = SKDocument.CreatePdf(stream))
		{
			var canvas = doc.BeginPage(image.Width, image.Height);
			canvas.DrawImage(image, 0, 0, SKSamplingOptions.Default);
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
		using var shader = image.ToShader(SKShaderTileMode.Repeat, SKShaderTileMode.Repeat);
		using var paint = new SKPaint { Shader = shader };
		using var stream = new SKDynamicMemoryWStream();

		//Act
		using (var doc = SKDocument.CreatePdf(stream))
		{
			var canvas = doc.BeginPage(image.Width, image.Height);
			canvas.DrawRect(SKRect.Create(image.Width, image.Height), paint);
			doc.EndPage();
			doc.Close();
		}

		//Assert
		(stream.BytesWritten > 0).Should().BeTrue();
	}

	static SKImage CreateLazyPngImage()
	{
		using var bitmap = new SKBitmap(64, 48);
		bitmap.Erase(SKColors.Red);
		using var source = SKImage.FromBitmap(bitmap);
		using var encoded = source.Encode(SKEncodedImageFormat.Png, 100);

		var image = SKImage.FromEncodedData(encoded);
		image.IsLazyGenerated.Should().BeTrue();
		return image;
	}

	[Fact]
	public void managed_stream_dispose_order()
	{
		using (var stream = new MemoryStream())
		using (var doc = SKDocument.CreatePdf(stream))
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
			using (new SKAutoCoInitialize())
			using (var doc = SKDocument.CreateXps(stream))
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
		var options = new SKDocumentXpsOptions { Dpi = 150, AllowNoPngs = true };

		//Assert
		using (var stream = new MemoryStream())
		{
			using (new SKAutoCoInitialize())
			using (var doc = SKDocument.CreateXps(stream, options))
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
		var options = new SKDocumentXpsOptions { Dpi = 150, AllowNoPngs = true };

		//Assert
		using (var stream = new MemoryStream())
		{
			using (new SKAutoCoInitialize())
			{
				SKDocument.CreateXps(stream).Should().BeNull();
				SKDocument.CreateXps(stream, options).Should().BeNull();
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
		await SKHandleDictionaryTestHelpers.CollectGarbageAndAssertCollectedAsync(handle, weakStream);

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

				SKObject.GetInstance<SKDynamicMemoryWStream>(streamHandle, out _).Should().BeTrue();

				document.Close();
			}

			SKObject.GetInstance<SKDynamicMemoryWStream>(streamHandle, out _).Should().BeTrue();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static SKDocument CreateDocument(out IntPtr streamHandle, out WeakReference streamRef)
		{
			var stream = new SKDynamicMemoryWStream();
			SKHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);

			return SKDocument.CreatePdf(stream, new SKDocumentPdfMetadata());
		}
	}
}
