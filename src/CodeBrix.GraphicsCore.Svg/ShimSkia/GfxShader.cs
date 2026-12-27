// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg.ShimSkia; //Was previously: namespace ShimSkiaSharp;

/// <summary>Represents an abstract shader used for filling paint operations with colors, gradients, or patterns.</summary>
public abstract record GfxShader : IDeepCloneable<GfxShader>
{
    /// <summary>Creates a shader that fills with a solid color.</summary>
    /// <param name="color">The color to fill with.</param>
    /// <param name="colorSpace">The color space of the color.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreateColor(GfxColor color, GfxColorSpace colorSpace)
        => new ColorShader(color, colorSpace);

    /// <summary>Creates a linear gradient shader.</summary>
    /// <param name="start">The start point of the gradient.</param>
    /// <param name="end">The end point of the gradient.</param>
    /// <param name="colors">The gradient colors.</param>
    /// <param name="colorSpace">The color space for the gradient colors.</param>
    /// <param name="colorPos">The positions of each color along the gradient, or <c>null</c> for even distribution.</param>
    /// <param name="mode">The tile mode for the gradient.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreateLinearGradient(GfxPoint start, GfxPoint end, GfxColorF[] colors, GfxColorSpace colorSpace, float[] colorPos, GfxShaderTileMode mode)
        => new LinearGradientShader(start, end, colors, colorSpace, colorPos, mode, null);

    /// <summary>Creates a linear gradient shader with a local transformation matrix.</summary>
    /// <param name="start">The start point of the gradient.</param>
    /// <param name="end">The end point of the gradient.</param>
    /// <param name="colors">The gradient colors.</param>
    /// <param name="colorSpace">The color space for the gradient colors.</param>
    /// <param name="colorPos">The positions of each color along the gradient, or <c>null</c> for even distribution.</param>
    /// <param name="mode">The tile mode for the gradient.</param>
    /// <param name="localMatrix">The local transformation matrix.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreateLinearGradient(GfxPoint start, GfxPoint end, GfxColorF[] colors, GfxColorSpace colorSpace, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
        => new LinearGradientShader(start, end, colors, colorSpace, colorPos, mode, localMatrix);

    /// <summary>Creates a Perlin noise fractal noise shader.</summary>
    /// <param name="baseFrequencyX">The base frequency in the X direction.</param>
    /// <param name="baseFrequencyY">The base frequency in the Y direction.</param>
    /// <param name="numOctaves">The number of octaves.</param>
    /// <param name="seed">The random seed value.</param>
    /// <param name="tileSize">The tile size for the noise pattern.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreatePerlinNoiseFractalNoise(float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed, GfxPointI tileSize)
        => new PerlinNoiseFractalNoiseShader(baseFrequencyX, baseFrequencyY, numOctaves, seed, tileSize);

    /// <summary>Creates a Perlin noise turbulence shader.</summary>
    /// <param name="baseFrequencyX">The base frequency in the X direction.</param>
    /// <param name="baseFrequencyY">The base frequency in the Y direction.</param>
    /// <param name="numOctaves">The number of octaves.</param>
    /// <param name="seed">The random seed value.</param>
    /// <param name="tileSize">The tile size for the noise pattern.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreatePerlinNoiseTurbulence(float baseFrequencyX, float baseFrequencyY, int numOctaves, float seed, GfxPointI tileSize)
        => new PerlinNoiseTurbulenceShader(baseFrequencyX, baseFrequencyY, numOctaves, seed, tileSize);

    /// <summary>Creates a shader from a recorded picture.</summary>
    /// <param name="src">The source picture.</param>
    /// <param name="tmx">The tile mode in the X direction.</param>
    /// <param name="tmy">The tile mode in the Y direction.</param>
    /// <param name="localMatrix">The local transformation matrix.</param>
    /// <param name="tile">The tile rectangle.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreatePicture(GfxPicture src, GfxShaderTileMode tmx, GfxShaderTileMode tmy, GfxMatrix localMatrix, GfxRect tile)
        => new PictureShader(src, tmx, tmy, localMatrix, tile);

    /// <summary>Creates a radial gradient shader.</summary>
    /// <param name="center">The center point of the gradient.</param>
    /// <param name="radius">The radius of the gradient.</param>
    /// <param name="colors">The gradient colors.</param>
    /// <param name="colorSpace">The color space for the gradient colors.</param>
    /// <param name="colorPos">The positions of each color along the gradient, or <c>null</c> for even distribution.</param>
    /// <param name="mode">The tile mode for the gradient.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreateRadialGradient(GfxPoint center, float radius, GfxColorF[] colors, GfxColorSpace colorSpace, float[] colorPos, GfxShaderTileMode mode)
        => new RadialGradientShader(center, radius, colors, colorSpace, colorPos, mode, null);

    /// <summary>Creates a radial gradient shader with a local transformation matrix.</summary>
    /// <param name="center">The center point of the gradient.</param>
    /// <param name="radius">The radius of the gradient.</param>
    /// <param name="colors">The gradient colors.</param>
    /// <param name="colorSpace">The color space for the gradient colors.</param>
    /// <param name="colorPos">The positions of each color along the gradient, or <c>null</c> for even distribution.</param>
    /// <param name="mode">The tile mode for the gradient.</param>
    /// <param name="localMatrix">The local transformation matrix.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreateRadialGradient(GfxPoint center, float radius, GfxColorF[] colors, GfxColorSpace colorSpace, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
        => new RadialGradientShader(center, radius, colors, colorSpace, colorPos, mode, localMatrix);

    /// <summary>Creates a two-point conical gradient shader.</summary>
    /// <param name="start">The start point of the gradient.</param>
    /// <param name="startRadius">The radius at the start point.</param>
    /// <param name="end">The end point of the gradient.</param>
    /// <param name="endRadius">The radius at the end point.</param>
    /// <param name="colors">The gradient colors.</param>
    /// <param name="colorSpace">The color space for the gradient colors.</param>
    /// <param name="colorPos">The positions of each color along the gradient, or <c>null</c> for even distribution.</param>
    /// <param name="mode">The tile mode for the gradient.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreateTwoPointConicalGradient(GfxPoint start, float startRadius, GfxPoint end, float endRadius, GfxColorF[] colors, GfxColorSpace colorSpace, float[] colorPos, GfxShaderTileMode mode)
        => new TwoPointConicalGradientShader(start, startRadius, end, endRadius, colors, colorSpace, colorPos, mode, null);

    /// <summary>Creates a two-point conical gradient shader with a local transformation matrix.</summary>
    /// <param name="start">The start point of the gradient.</param>
    /// <param name="startRadius">The radius at the start point.</param>
    /// <param name="end">The end point of the gradient.</param>
    /// <param name="endRadius">The radius at the end point.</param>
    /// <param name="colors">The gradient colors.</param>
    /// <param name="colorSpace">The color space for the gradient colors.</param>
    /// <param name="colorPos">The positions of each color along the gradient, or <c>null</c> for even distribution.</param>
    /// <param name="mode">The tile mode for the gradient.</param>
    /// <param name="localMatrix">The local transformation matrix.</param>
    /// <returns>A new <see cref="GfxShader"/> instance.</returns>
    public static GfxShader CreateTwoPointConicalGradient(GfxPoint start, float startRadius, GfxPoint end, float endRadius, GfxColorF[] colors, GfxColorSpace colorSpace, float[] colorPos, GfxShaderTileMode mode, GfxMatrix localMatrix)
        => new TwoPointConicalGradientShader(start, startRadius, end, endRadius, colors, colorSpace, colorPos, mode, localMatrix);

    /// <inheritdoc />
    public GfxShader DeepClone() => DeepClone(new CloneContext());

    internal GfxShader DeepClone(CloneContext context)
    {
        if (context.TryGet(this, out GfxShader existing))
        {
            return existing;
        }

        context.Enter(this);
        try
        {
            GfxShader clone = this switch
            {
                ColorShader colorShader => new ColorShader(colorShader.Color, colorShader.ColorSpace),
                LinearGradientShader linearGradientShader => new LinearGradientShader(linearGradientShader.Start, linearGradientShader.End, CloneHelpers.CloneArray(linearGradientShader.Colors, context), linearGradientShader.ColorSpace, CloneHelpers.CloneArray(linearGradientShader.ColorPos, context), linearGradientShader.Mode, linearGradientShader.LocalMatrix),
                PerlinNoiseFractalNoiseShader perlinNoiseFractalNoiseShader => new PerlinNoiseFractalNoiseShader(perlinNoiseFractalNoiseShader.BaseFrequencyX, perlinNoiseFractalNoiseShader.BaseFrequencyY, perlinNoiseFractalNoiseShader.NumOctaves, perlinNoiseFractalNoiseShader.Seed, perlinNoiseFractalNoiseShader.TileSize),
                PerlinNoiseTurbulenceShader perlinNoiseTurbulenceShader => new PerlinNoiseTurbulenceShader(perlinNoiseTurbulenceShader.BaseFrequencyX, perlinNoiseTurbulenceShader.BaseFrequencyY, perlinNoiseTurbulenceShader.NumOctaves, perlinNoiseTurbulenceShader.Seed, perlinNoiseTurbulenceShader.TileSize),
                PictureShader pictureShader => new PictureShader(pictureShader.Src?.DeepClone(context), pictureShader.TmX, pictureShader.TmY, pictureShader.LocalMatrix, pictureShader.Tile),
                RadialGradientShader radialGradientShader => new RadialGradientShader(radialGradientShader.Center, radialGradientShader.Radius, CloneHelpers.CloneArray(radialGradientShader.Colors, context), radialGradientShader.ColorSpace, CloneHelpers.CloneArray(radialGradientShader.ColorPos, context), radialGradientShader.Mode, radialGradientShader.LocalMatrix),
                TwoPointConicalGradientShader twoPointConicalGradientShader => new TwoPointConicalGradientShader(twoPointConicalGradientShader.Start, twoPointConicalGradientShader.StartRadius, twoPointConicalGradientShader.End, twoPointConicalGradientShader.EndRadius, CloneHelpers.CloneArray(twoPointConicalGradientShader.Colors, context), twoPointConicalGradientShader.ColorSpace, CloneHelpers.CloneArray(twoPointConicalGradientShader.ColorPos, context), twoPointConicalGradientShader.Mode, twoPointConicalGradientShader.LocalMatrix),
                _ => throw new NotSupportedException($"Unsupported {nameof(GfxShader)} type: {GetType().Name}.")
            };

            context.Add(this, clone);
            return clone;
        }
        finally
        {
            context.Exit(this);
        }
    }
}

/// <summary>A shader that fills with a solid color.</summary>
/// <param name="Color">The fill color.</param>
/// <param name="ColorSpace">The color space of the color.</param>
public record ColorShader(GfxColor Color, GfxColorSpace ColorSpace) : GfxShader;

/// <summary>A shader that applies a linear gradient between two points.</summary>
/// <param name="Start">The start point of the gradient.</param>
/// <param name="End">The end point of the gradient.</param>
/// <param name="Colors">The gradient colors.</param>
/// <param name="ColorSpace">The color space for the gradient colors.</param>
/// <param name="ColorPos">The positions of each color along the gradient.</param>
/// <param name="Mode">The tile mode for the gradient.</param>
/// <param name="LocalMatrix">An optional local transformation matrix.</param>
public record LinearGradientShader(GfxPoint Start, GfxPoint End, GfxColorF[] Colors, GfxColorSpace ColorSpace, float[] ColorPos, GfxShaderTileMode Mode, GfxMatrix? LocalMatrix) : GfxShader;

/// <summary>A shader that generates Perlin fractal noise.</summary>
/// <param name="BaseFrequencyX">The base frequency in the X direction.</param>
/// <param name="BaseFrequencyY">The base frequency in the Y direction.</param>
/// <param name="NumOctaves">The number of octaves.</param>
/// <param name="Seed">The random seed value.</param>
/// <param name="TileSize">The tile size for the noise pattern.</param>
public record PerlinNoiseFractalNoiseShader(float BaseFrequencyX, float BaseFrequencyY, int NumOctaves, float Seed, GfxPointI TileSize) : GfxShader;

/// <summary>A shader that generates Perlin turbulence noise.</summary>
/// <param name="BaseFrequencyX">The base frequency in the X direction.</param>
/// <param name="BaseFrequencyY">The base frequency in the Y direction.</param>
/// <param name="NumOctaves">The number of octaves.</param>
/// <param name="Seed">The random seed value.</param>
/// <param name="TileSize">The tile size for the noise pattern.</param>
public record PerlinNoiseTurbulenceShader(float BaseFrequencyX, float BaseFrequencyY, int NumOctaves, float Seed, GfxPointI TileSize) : GfxShader;

/// <summary>A shader created from a recorded picture.</summary>
/// <param name="Src">The source picture.</param>
/// <param name="TmX">The tile mode in the X direction.</param>
/// <param name="TmY">The tile mode in the Y direction.</param>
/// <param name="LocalMatrix">The local transformation matrix.</param>
/// <param name="Tile">The tile rectangle.</param>
public record PictureShader(GfxPicture Src, GfxShaderTileMode TmX, GfxShaderTileMode TmY, GfxMatrix LocalMatrix, GfxRect Tile) : GfxShader;

/// <summary>A shader that applies a radial gradient.</summary>
/// <param name="Center">The center point of the gradient.</param>
/// <param name="Radius">The radius of the gradient.</param>
/// <param name="Colors">The gradient colors.</param>
/// <param name="ColorSpace">The color space for the gradient colors.</param>
/// <param name="ColorPos">The positions of each color along the gradient.</param>
/// <param name="Mode">The tile mode for the gradient.</param>
/// <param name="LocalMatrix">An optional local transformation matrix.</param>
public record RadialGradientShader(GfxPoint Center, float Radius, GfxColorF[] Colors, GfxColorSpace ColorSpace, float[] ColorPos, GfxShaderTileMode Mode, GfxMatrix? LocalMatrix) : GfxShader;

/// <summary>A shader that applies a two-point conical gradient.</summary>
/// <param name="Start">The start point of the gradient.</param>
/// <param name="StartRadius">The radius at the start point.</param>
/// <param name="End">The end point of the gradient.</param>
/// <param name="EndRadius">The radius at the end point.</param>
/// <param name="Colors">The gradient colors.</param>
/// <param name="ColorSpace">The color space for the gradient colors.</param>
/// <param name="ColorPos">The positions of each color along the gradient.</param>
/// <param name="Mode">The tile mode for the gradient.</param>
/// <param name="LocalMatrix">An optional local transformation matrix.</param>
public record TwoPointConicalGradientShader(GfxPoint Start, float StartRadius, GfxPoint End, float EndRadius, GfxColorF[] Colors, GfxColorSpace ColorSpace, float[] ColorPos, GfxShaderTileMode Mode, GfxMatrix? LocalMatrix) : GfxShader;
