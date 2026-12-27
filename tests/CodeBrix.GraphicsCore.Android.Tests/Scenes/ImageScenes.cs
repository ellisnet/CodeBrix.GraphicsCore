using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using CodeBrix.GraphicsCore.Skia;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

internal static class ImageScenes
{
    /// <summary>An image of colored squares with a transparent hole.</summary>
    public static GfxImage Checkers(int width, int height)
    {
        using GfxSurface surface = GfxSurface.Create(new GfxImageInfo(width, height));
        surface.Canvas.Clear(GfxColors.Khaki);
        using GfxPaint paint = new GfxPaint { Color = GfxColors.DarkSlateBlue };
        for (int y = 0; y < height; y += 8)
        {
            for (int x = y / 8 % 2 * 8; x < width; x += 16) surface.Canvas.DrawRect(x, y, 8, 8, paint);
        }

        paint.BlendMode = GfxBlendMode.Clear;
        paint.IsAntialias = true;
        surface.Canvas.DrawCircle(width / 2f, height / 2f, height / 5f, paint);
        return surface.Snapshot();
    }

    [Scene]
    private static byte[] a_surface_and_its_snapshots()
    {
        using GfxSurface surface = GfxSurface.Create(new GfxImageInfo(60, 40, GfxColorType.Rgba8888, GfxAlphaType.Premul), new GfxSurfaceProperties(GfxPixelGeometry.RgbHorizontal));
        GfxCanvas canvas = surface.Canvas;
        canvas.Clear(GfxColors.Beige);
        using GfxImage before = surface.Snapshot();
        canvas.DrawCircle(30, 20, 15, new GfxPaint { IsAntialias = true, Color = GfxColors.Crimson });
        using GfxImage after = surface.Snapshot();
        using GfxImage part = surface.Snapshot(new GfxRectI(10, 5, 40, 35));
        using MemoryStream all = new MemoryStream();
        foreach (GfxImage image in new[] { before, after, part })
        {
            using GfxPixmap pixels = image.PeekPixels();
            all.Write(pixels.GetPixelSpan());
        }

        using GfxPixmap direct = surface.PeekPixels();
        all.Write(direct.GetPixelSpan());
        using GfxBitmap converted = new GfxBitmap(new GfxImageInfo(60, 40, GfxColorType.RgbaF16, GfxAlphaType.Unpremul, GfxColorSpace.CreateSrgbLinear()));
        surface.ReadPixels(converted.Info, converted.GetPixels(), converted.RowBytes, 0, 0);
        all.Write(converted.GetPixelSpan());
        all.Write(Encoding.UTF8.GetBytes($"{surface.SurfaceProperties.PixelGeometry} {part.Width}x{part.Height} {before.AlphaType} {before.ColorType} {ReferenceEquals(surface.Canvas, canvas)}"));
        return all.ToArray();
    }

    [Scene]
    private static byte[] encoded_and_decoded()
    {
        using GfxImage image = Checkers(64, 48);
        using MemoryStream all = new MemoryStream();
        using (GfxData png = image.Encode())
        {
            all.Write(png.AsSpan());
            using GfxCodec codec = GfxCodec.Create(png);
            GfxImageInfo info = codec.Info;
            byte[] pixels = codec.Pixels;
            all.Write(Encoding.UTF8.GetBytes($"{info.Width} {info.Height} {info.ColorType} {info.AlphaType} {info.ColorSpace?.IsSrgb}"));
            all.Write(pixels);
        }

        using (GfxPixmap pixels = image.PeekPixels())
        {
            using GfxData smallPng = pixels.Encode(new GfxPngEncoderOptions(GfxPngEncoderFilterFlags.Paeth, 9));
            using GfxData jpeg = pixels.Encode(new GfxJpegEncoderOptions(70, GfxJpegEncoderDownsample.Downsample422, GfxJpegEncoderAlphaOption.BlendOnBlack));
            using GfxData webp = pixels.Encode(new GfxWebpEncoderOptions(GfxWebpEncoderCompression.Lossy, 80));
            foreach (GfxData data in new[] { smallPng, jpeg, webp }) all.Write(data.AsSpan());
            using MemoryStream stream = new MemoryStream();
            pixels.Encode(stream, GfxEncodedImageFormat.Png, 100);
            all.Write(stream.ToArray());
            using GfxImage decoded = GfxImage.FromEncodedData(webp);
            using GfxImage raster = decoded.ToRasterImage(true);
            using GfxPixmap decodedPixels = raster.PeekPixels();
            all.Write(decodedPixels.GetPixelSpan());
            all.Write(Encoding.UTF8.GetBytes($"{decoded.IsLazyGenerated} {raster.IsLazyGenerated} {decoded.EncodedData?.Size}"));
        }

        return all.ToArray();
    }

    [Scene]
    private static byte[] bitmaps_and_pixmaps()
    {
        using MemoryStream all = new MemoryStream();
        using GfxImage image = Checkers(33, 21);
        using GfxBitmap bitmap = GfxBitmap.FromImage(image);
        foreach (GfxColorType colorType in new[] { GfxColorType.Rgb565, GfxColorType.Bgra8888, GfxColorType.Gray8, GfxColorType.RgbaF16, GfxColorType.Alpha8, GfxColorType.Rgba1010102, GfxColorType.Rg88, GfxColorType.Srgba8888 })
        {
            using GfxBitmap copy = bitmap.Copy(colorType);
            if (copy != null) all.Write(copy.GetPixelSpan());
            all.WriteByte(copy == null ? (byte)0 : (byte)1);
        }

        using GfxBitmap resized = bitmap.Resize(new GfxImageInfo(50, 40), new GfxSamplingOptions(GfxCubicResampler.CatmullRom));
        all.Write(resized.GetPixelSpan());
        using GfxBitmap subset = new GfxBitmap();
        bitmap.ExtractSubset(subset, new GfxRectI(3, 4, 20, 15));
        using GfxBitmap alpha = new GfxBitmap();
        bitmap.ExtractAlpha(alpha);
        subset.Erase(GfxColors.Tomato, new GfxRectI(2, 2, 6, 7));
        all.Write(MemoryMarshal.AsBytes(subset.Pixels.Select(c => (uint)c).ToArray().AsSpan()));
        all.Write(alpha.Bytes);
        all.Write(Encoding.UTF8.GetBytes($"{bitmap.GetPixel(3, 9)} {bitmap.RowBytes} {bitmap.ByteCount} {bitmap.IsImmutable} {subset.RowBytes} {bitmap.ReadyToDraw} {alpha.Info.ColorType}"));
        using GfxPixmap pixmap = bitmap.PeekPixels();
        pixmap.Erase(new GfxColorF(0.1f, 0.5f, 0.9f, 0.5f), new GfxRectI(0, 0, 10, 10));
        all.Write(Encoding.UTF8.GetBytes($"{pixmap.GetPixelColor(4, 4)} {pixmap.GetPixelColorF(4, 4)} {pixmap.GetPixelAlpha(4, 4)} {pixmap.ComputeIsOpaque()} {pixmap.ColorSpace == null}"));
        all.Write(MemoryMarshal.AsBytes(GfxPMColor.PreMultiply(bitmap.Pixels).Select(c => (uint)c).ToArray().AsSpan()));
        return all.ToArray();
    }

    [Scene]
    private static byte[] images_from_memory()
    {
        byte[] pixels = Enumerable.Range(0, 32 * 16 * 4).Select(i => (byte)(i * 7)).ToArray();
        GfxImageInfo info = new GfxImageInfo(32, 16, GfxColorType.Rgba8888, GfxAlphaType.Opaque, GfxColorSpace.CreateSrgb());
        using GfxData data = GfxData.CreateCopy(pixels);
        using GfxImage fromCopy = GfxImage.FromPixelCopy(info, pixels);
        using GfxImage fromData = GfxImage.FromPixels(info, data, 32 * 4);
        using GfxImage subset = fromCopy.Subset(new GfxRectI(2, 3, 20, 10));
        using GfxImage lit = fromData.ApplyImageFilter(GfxImageFilter.CreateBlur(2, 2), new GfxRectI(0, 0, 32, 16), new GfxRectI(0, 0, 40, 20), out GfxRectI outSubset, out GfxPointI outOffset);
        using MemoryStream all = new MemoryStream();
        all.Write(Encoding.UTF8.GetBytes($"{outSubset} {outOffset} {fromCopy.Info.ColorSpace.IsSrgb} {ReferenceEquals(fromCopy.ColorSpace, GfxColorSpace.CreateSrgb())}"));
        foreach (GfxImage image in new[] { fromCopy, fromData, subset, lit })
        {
            using GfxBitmap bitmap = new GfxBitmap(new GfxImageInfo(image.Width, image.Height));
            image.ReadPixels(bitmap.Info, bitmap.GetPixels(), bitmap.RowBytes, 0, 0);
            all.Write(bitmap.GetPixelSpan());
            using GfxBitmap scaled = new GfxBitmap(new GfxImageInfo(20, 20));
            using GfxPixmap target = scaled.PeekPixels();
            image.ScalePixels(target, new GfxSamplingOptions(GfxFilterMode.Linear, GfxMipmapMode.Nearest));
            all.Write(scaled.GetPixelSpan());
        }

        return all.ToArray();
    }
}
