// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System.IO;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

/// <summary>Provides extension methods for <see cref="CodeBrix.GraphicsCore.Skia.GfxPicture"/> rendering and export.</summary>
public static class GfxPictureExtensions
{
    /// <summary>Draws the picture onto the specified canvas with a background color and scale.</summary>
    /// <param name="skPicture">The picture to draw.</param>
    /// <param name="background">The background color.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <param name="skCanvas">The canvas to draw on.</param>
    public static void Draw(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY, CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas)
    {
        skCanvas.Clear(background);
        skCanvas.Save();
        skCanvas.Scale(scaleX, scaleY);
        skCanvas.DrawPicture(skPicture);
        skCanvas.Restore();
    }

    /// <summary>Converts the picture to a bitmap with the specified settings.</summary>
    /// <param name="skPicture">The picture to convert.</param>
    /// <param name="background">The background color.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <param name="skColorType">The color type for the bitmap.</param>
    /// <param name="skAlphaType">The alpha type for the bitmap.</param>
    /// <param name="skColorSpace">The color space for the bitmap.</param>
    /// <returns>The bitmap, or <c>null</c> if dimensions are invalid.</returns>
    public static CodeBrix.GraphicsCore.Skia.GfxBitmap ToBitmap(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY, CodeBrix.GraphicsCore.Skia.GfxColorType skColorType, CodeBrix.GraphicsCore.Skia.GfxAlphaType skAlphaType, CodeBrix.GraphicsCore.Skia.GfxColorSpace skColorSpace)
    {
        var width = skPicture.CullRect.Width * scaleX;
        var height = skPicture.CullRect.Height * scaleY;
        if (!(width > 0) || !(height > 0))
        {
            return null;
        }
        var skImageInfo = new CodeBrix.GraphicsCore.Skia.GfxImageInfo((int)width, (int)height, skColorType, skAlphaType, skColorSpace);
        var skBitmap = new CodeBrix.GraphicsCore.Skia.GfxBitmap(skImageInfo);
        using var skCanvas = new CodeBrix.GraphicsCore.Skia.GfxCanvas(skBitmap);
        Draw(skPicture, background, scaleX, scaleY, skCanvas);
        return skBitmap;
    }

    /// <summary>Encodes the picture as an image and writes it to a stream.</summary>
    /// <param name="skPicture">The picture to encode.</param>
    /// <param name="stream">The stream to write to.</param>
    /// <param name="background">The background color.</param>
    /// <param name="format">The image encoding format.</param>
    /// <param name="quality">The encoding quality.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <param name="skColorType">The color type.</param>
    /// <param name="skAlphaType">The alpha type.</param>
    /// <param name="skColorSpace">The color space.</param>
    /// <returns><c>true</c> if the image was written successfully; otherwise, <c>false</c>.</returns>
    public static bool ToImage(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, Stream stream, CodeBrix.GraphicsCore.Skia.GfxColor background, CodeBrix.GraphicsCore.Skia.GfxEncodedImageFormat format, int quality, float scaleX, float scaleY, CodeBrix.GraphicsCore.Skia.GfxColorType skColorType, CodeBrix.GraphicsCore.Skia.GfxAlphaType skAlphaType, CodeBrix.GraphicsCore.Skia.GfxColorSpace skColorSpace)
    {
        using var skBitmap = skPicture.ToBitmap(background, scaleX, scaleY, skColorType, skAlphaType, skColorSpace);
        if (skBitmap is null)
        {
            return false;
        }
        using var skImage = CodeBrix.GraphicsCore.Skia.GfxImage.FromBitmap(skBitmap);
        using var skData = skImage.Encode(format, quality);
        if (skData is { })
        {
            skData.SaveTo(stream);
            return true;
        }
        return false;
    }

    /// <summary>Exports the picture as SVG to the specified file path.</summary>
    /// <param name="skPicture">The picture to export.</param>
    /// <param name="path">The file path to write to.</param>
    /// <param name="background">The background color.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <returns><c>true</c> if the SVG was written successfully; otherwise, <c>false</c>.</returns>
    public static bool ToSvg(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, string path, CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    {
        var width = skPicture.CullRect.Width * scaleX;
        var height = skPicture.CullRect.Height * scaleY;
        if (width <= 0 || height <= 0)
        {
            return false;
        }
        using var skFileWStream = new CodeBrix.GraphicsCore.Skia.GfxFileWStream(path);
        using var skCanvas = CodeBrix.GraphicsCore.Skia.GfxSvgCanvas.Create(CodeBrix.GraphicsCore.Skia.GfxRect.Create(0, 0, width, height), skFileWStream);
        Draw(skPicture, background, scaleX, scaleY, skCanvas);
        return true;
    }

    /// <summary>Exports the picture as SVG to the specified stream.</summary>
    /// <param name="skPicture">The picture to export.</param>
    /// <param name="stream">The stream to write to.</param>
    /// <param name="background">The background color.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <returns><c>true</c> if the SVG was written successfully; otherwise, <c>false</c>.</returns>
    public static bool ToSvg(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, Stream stream, CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    {
        var width = skPicture.CullRect.Width * scaleX;
        var height = skPicture.CullRect.Height * scaleY;
        if (width <= 0 || height <= 0)
        {
            return false;
        }
        using var skCanvas = CodeBrix.GraphicsCore.Skia.GfxSvgCanvas.Create(CodeBrix.GraphicsCore.Skia.GfxRect.Create(0, 0, width, height), stream);
        Draw(skPicture, background, scaleX, scaleY, skCanvas);
        return true;
    }

    /// <summary>Exports the picture as PDF to the specified file path.</summary>
    /// <param name="skPicture">The picture to export.</param>
    /// <param name="path">The file path to write to.</param>
    /// <param name="background">The background color.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <returns><c>true</c> if the PDF was written successfully; otherwise, <c>false</c>.</returns>
    public static bool ToPdf(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, string path, CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    {
        var width = skPicture.CullRect.Width * scaleX;
        var height = skPicture.CullRect.Height * scaleY;
        if (width <= 0 || height <= 0)
        {
            return false;
        }
        using var skFileWStream = new CodeBrix.GraphicsCore.Skia.GfxFileWStream(path);
        using var skDocument = CodeBrix.GraphicsCore.Skia.GfxDocument.CreatePdf(skFileWStream, CodeBrix.GraphicsCore.Skia.GfxDocument.DefaultRasterDpi);
        using var skCanvas = skDocument.BeginPage(width, height);
        Draw(skPicture, background, scaleX, scaleY, skCanvas);
        skDocument.Close();
        return true;
    }

    /// <summary>Exports the picture as PDF to the specified stream.</summary>
    /// <param name="skPicture">The picture to export.</param>
    /// <param name="stream">The stream to write to.</param>
    /// <param name="background">The background color.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <returns><c>true</c> if the PDF was written successfully; otherwise, <c>false</c>.</returns>
    public static bool ToPdf(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, Stream stream, CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    {
        var width = skPicture.CullRect.Width * scaleX;
        var height = skPicture.CullRect.Height * scaleY;
        if (width <= 0 || height <= 0)
        {
            return false;
        }
        using var skDocument = CodeBrix.GraphicsCore.Skia.GfxDocument.CreatePdf(stream, CodeBrix.GraphicsCore.Skia.GfxDocument.DefaultRasterDpi);
        using var skCanvas = skDocument.BeginPage(width, height);
        Draw(skPicture, background, scaleX, scaleY, skCanvas);
        skDocument.Close();
        return true;
    }

    /// <summary>Exports the picture as XPS to the specified file path.</summary>
    /// <param name="skPicture">The picture to export.</param>
    /// <param name="path">The file path to write to.</param>
    /// <param name="background">The background color.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <returns><c>true</c> if the XPS was written successfully; otherwise (also where Skia has no XPS backend - every platform but Windows), <c>false</c>.</returns>
    public static bool ToXps(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, string path, CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    {
        var width = skPicture.CullRect.Width * scaleX;
        var height = skPicture.CullRect.Height * scaleY;
        if (width <= 0 || height <= 0)
        {
            return false;
        }
        // Written in memory first: Skia has an XPS backend on Windows only, and where it has none no file is created.
        //was previously: the document was written straight into an SKFileWStream on the path, so where Skia has no XPS backend the file was created empty and the null document threw
        using var memory = new MemoryStream();
        if (!ToXps(skPicture, memory, background, scaleX, scaleY))
        {
            return false;
        }
        File.WriteAllBytes(path, memory.ToArray());
        return true;
    }

    /// <summary>Exports the picture as XPS to the specified stream.</summary>
    /// <param name="skPicture">The picture to export.</param>
    /// <param name="stream">The stream to write to.</param>
    /// <param name="background">The background color.</param>
    /// <param name="scaleX">The horizontal scale factor.</param>
    /// <param name="scaleY">The vertical scale factor.</param>
    /// <returns><c>true</c> if the XPS was written successfully; otherwise (also where Skia has no XPS backend - every platform but Windows), <c>false</c>.</returns>
    public static bool ToXps(this CodeBrix.GraphicsCore.Skia.GfxPicture skPicture, Stream stream, CodeBrix.GraphicsCore.Skia.GfxColor background, float scaleX, float scaleY)
    {
        var width = skPicture.CullRect.Width * scaleX;
        var height = skPicture.CullRect.Height * scaleY;
        if (width <= 0 || height <= 0)
        {
            return false;
        }
        using var skDocument = CodeBrix.GraphicsCore.Skia.GfxDocument.CreateXps(stream, CodeBrix.GraphicsCore.Skia.GfxDocument.DefaultRasterDpi);
        if (skDocument is null) //was previously: no check - SKDocument.CreateXps returns null where Skia has no XPS backend (everywhere but Windows), and BeginPage then threw
        {
            return false;
        }
        using var skCanvas = skDocument.BeginPage(width, height);
        Draw(skPicture, background, scaleX, scaleY, skCanvas);
        skDocument.Close();
        return true;
    }
}
