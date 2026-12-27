using System.Collections.Generic;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Svg.Tests;

/// <summary>
/// Tests covering the <see cref="GfxSkiaModel.Draw"/> method's handling of
/// canvas commands during rendering.
/// </summary>
public class GfxSkiaModelDrawTests
{
    private static GfxSkiaModel CreateModel()
    {
        return new GfxSkiaModel(new GfxSvgSettings());
    }

    // ---------------------------------------------------------------
    // SetMatrixCanvasCommand applies transformation during Draw
    // ---------------------------------------------------------------
    //
    // This test exercises the code path in GfxSkiaModel.Draw() that handles
    // SetMatrixCanvasCommand. That code converts a shim GfxMatrix to a
    // Skia GfxMatrix via ToGfxMatrix() and then concatenates it onto
    // the Skia canvas via skCanvas.Concat().
    //
    // The test creates a picture that:
    //   1. Sets a translation matrix (shifts content 80px to the right)
    //   2. Draws a small filled rectangle at the origin
    //
    // After rendering, the rectangle should appear at the translated
    // position (~x=80) rather than at the origin (~x=0), proving that
    // the matrix was correctly applied to the canvas.
    // ---------------------------------------------------------------

    [Fact]
    public void draw_set_matrix_command_applies_translation()
    {
        //Arrange
        var model = CreateModel();

        // A small 10×10 filled rectangle at the origin
        var rectPath = new GfxPath();
        rectPath.AddRect(GfxRect.Create(0, 0, 10, 10));

        var paint = new GfxPaint
        {
            Style = GfxPaintStyle.Fill,
            Color = new GfxColor(0xFF, 0x00, 0x00, 0xFF)
        };

        // Translate 80px to the right
        var translateMatrix = GfxMatrix.CreateTranslation(80, 0);

        var commands = new List<CanvasCommand>
        {
            new SetMatrixCanvasCommand(translateMatrix, translateMatrix),
            new DrawPathCanvasCommand(rectPath, paint)
        };
        var picture = new GfxPicture(new GfxRect(0, 0, 200, 50), commands);

        using var bitmap = new CodeBrix.GraphicsCore.Skia.GfxBitmap(200, 50);
        using var canvas = new CodeBrix.GraphicsCore.Skia.GfxCanvas(bitmap);
        canvas.Clear(CodeBrix.GraphicsCore.Skia.GfxColors.White);
        model.Draw(picture, canvas);
        canvas.Flush();

        // The rectangle should NOT appear at the origin (x=0..9)
        var hasPixelsAtOrigin = false;
        //Act + Assert
        for (var y = 0; y < 10; y++)
        {
            for (var x = 0; x < 10; x++)
            {
                if (bitmap.GetPixel(x, y) != CodeBrix.GraphicsCore.Skia.GfxColors.White)
                {
                    hasPixelsAtOrigin = true;
                }
            }
        }

        hasPixelsAtOrigin.Should().BeFalse("No drawn pixels should appear at the origin (0,0)-(10,10) " +
            "because the translation matrix should have shifted them.");

        // The rectangle SHOULD appear at the translated position (x=80..89)
        var hasPixelsAtTranslated = false;
        for (var y = 0; y < 10; y++)
        {
            for (var x = 80; x < 90; x++)
            {
                if (bitmap.GetPixel(x, y) != CodeBrix.GraphicsCore.Skia.GfxColors.White)
                {
                    hasPixelsAtTranslated = true;
                }
            }
        }

        hasPixelsAtTranslated.Should().BeTrue("Drawn pixels should appear at the translated position (80,0)-(90,10) " +
            "after the SetMatrixCanvasCommand applied an 80px horizontal translation.");
    }

    [Fact]
    public void draw_set_matrix_command_applies_scaling()
    {
        //Arrange
        var model = CreateModel();

        // A small 10×10 filled rectangle at (5,5)
        var rectPath = new GfxPath();
        rectPath.AddRect(GfxRect.Create(5, 5, 10, 10));

        var paint = new GfxPaint
        {
            Style = GfxPaintStyle.Fill,
            Color = new GfxColor(0x00, 0x00, 0xFF, 0xFF)
        };

        // Scale 2× in both directions — the rect at (5,5)-(15,15) becomes (10,10)-(30,30)
        var scaleMatrix = GfxMatrix.CreateScale(2, 2);

        var commands = new List<CanvasCommand>
        {
            new SetMatrixCanvasCommand(scaleMatrix, scaleMatrix),
            new DrawPathCanvasCommand(rectPath, paint)
        };
        var picture = new GfxPicture(new GfxRect(0, 0, 100, 100), commands);

        using var bitmap = new CodeBrix.GraphicsCore.Skia.GfxBitmap(100, 100);
        using var canvas = new CodeBrix.GraphicsCore.Skia.GfxCanvas(bitmap);
        canvas.Clear(CodeBrix.GraphicsCore.Skia.GfxColors.White);
        model.Draw(picture, canvas);
        canvas.Flush();

        // After 2× scaling, the center of the original rect (10,10) maps to (20,20).
        // Check that pixels appear in the scaled region.
        var hasPixelsInScaledRegion = false;
        //Act
        for (var y = 15; y < 25; y++)
        {
            for (var x = 15; x < 25; x++)
            {
                if (bitmap.GetPixel(x, y) != CodeBrix.GraphicsCore.Skia.GfxColors.White)
                {
                    hasPixelsInScaledRegion = true;
                }
            }
        }

        //Assert
        hasPixelsInScaledRegion.Should().BeTrue("Drawn pixels should appear in the scaled region after the " +
            "SetMatrixCanvasCommand applied a 2× scale transformation.");
    }
}
