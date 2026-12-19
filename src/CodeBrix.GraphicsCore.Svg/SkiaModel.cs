// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.GraphicsCore.Svg.TypefaceProviders;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

/// <summary>Maps ShimSkia intermediate representation types to real Skia types for rendering.</summary>
public partial class SkiaModel
{
    private static readonly char[] s_fontFamilyTrimChars = { '\'', '"' };

    private static readonly Dictionary<string, string[]> s_genericFontFamilyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["sans-serif"] = new[] { "sans-serif", "Helvetica Neue", "Helvetica", "Arial", "Roboto", "Segoe UI", "DejaVu Sans" },
        ["serif"] = new[] { "serif", "Times New Roman", "Times", "Georgia", "Droid Serif", "DejaVu Serif" },
        ["monospace"] = new[] { "monospace", "Courier New", "Courier", "Menlo", "Consolas", "Roboto Mono", "DejaVu Sans Mono" },
        ["cursive"] = new[] { "cursive", "Snell Roundhand", "Comic Sans MS", "Apple Chancery" },
        ["fantasy"] = new[] { "fantasy", "Impact", "Papyrus" }
    };

    private static readonly Dictionary<string, string[]> s_browserCompatibleGenericFontFamilyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["sans-serif"] = new[] { "sans-serif", "Helvetica", "Helvetica Neue", "Arial", "Roboto", "Segoe UI", "DejaVu Sans" },
        ["serif"] = new[] { "serif", "Times", "Times New Roman", "Georgia", "Droid Serif", "DejaVu Serif" },
        ["monospace"] = new[] { "monospace", "Courier New", "Courier", "Menlo", "Consolas", "Roboto Mono", "DejaVu Sans Mono" },
        ["cursive"] = new[] { "cursive", "Snell Roundhand", "Comic Sans MS", "Apple Chancery" },
        ["fantasy"] = new[] { "fantasy", "Impact", "Papyrus" }
    };
    /// <summary>Gets the SVG rendering settings.</summary>
    public SKSvgSettings Settings { get; }

    /// <summary>Initializes a new instance of the <see cref="SkiaModel"/> class.</summary>
    /// <param name="settings">The SVG rendering settings.</param>
    public SkiaModel(SKSvgSettings settings)
    {
        Settings = settings;
    }

    /// <summary>Converts a shim <see cref="SKPoint"/> to a Skia point.</summary>
    /// <param name="point">The shim point.</param>
    /// <returns>The corresponding Skia point.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPoint ToSKPoint(SKPoint point)
    {
        return new(point.X, point.Y);
    }

    /// <summary>Converts a shim <see cref="SKPoint3"/> to a Skia 3D point.</summary>
    /// <param name="point3">The shim 3D point.</param>
    /// <returns>The corresponding Skia 3D point.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPoint3 ToSKPoint3(SKPoint3 point3)
    {
        return new(point3.X, point3.Y, point3.Z);
    }

    /// <summary>Converts a list of shim points to an array of Skia points.</summary>
    /// <param name="points">The shim points.</param>
    /// <returns>An array of corresponding Skia points.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPoint[] ToSKPoints(IList<SKPoint> points)
    {
        var skPoints = new CodeBrix.GraphicsCore.Skia.SKPoint[points.Count];

        for (var i = 0; i < points.Count; i++)
        {
            skPoints[i] = ToSKPoint(points[i]);
        }

        return skPoints;
    }

    /// <summary>Converts a shim <see cref="SKPointI"/> to a Skia integer point.</summary>
    /// <param name="pointI">The shim integer point.</param>
    /// <returns>The corresponding Skia integer point.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPointI ToSKPointI(SKPointI pointI)
    {
        return new(pointI.X, pointI.Y);
    }

    /// <summary>Converts a shim <see cref="SKSize"/> to a Skia size.</summary>
    /// <param name="size">The shim size.</param>
    /// <returns>The corresponding Skia size.</returns>
    public CodeBrix.GraphicsCore.Skia.SKSize ToSKSize(SKSize size)
    {
        return new(size.Width, size.Height);
    }

    /// <summary>Converts a shim <see cref="SKSizeI"/> to a Skia integer size.</summary>
    /// <param name="sizeI">The shim integer size.</param>
    /// <returns>The corresponding Skia integer size.</returns>
    public CodeBrix.GraphicsCore.Skia.SKSizeI ToSKSizeI(SKSizeI sizeI)
    {
        return new(sizeI.Width, sizeI.Height);
    }

    /// <summary>Converts a shim <see cref="SKRect"/> to a Skia rectangle.</summary>
    /// <param name="rect">The shim rectangle.</param>
    /// <returns>The corresponding Skia rectangle.</returns>
    public CodeBrix.GraphicsCore.Skia.SKRect ToSKRect(SKRect rect)
    {
        return new(rect.Left, rect.Top, rect.Right, rect.Bottom);
    }

    /// <summary>Converts a shim <see cref="SKMatrix"/> to a Skia matrix.</summary>
    /// <param name="matrix">The shim matrix.</param>
    /// <returns>The corresponding Skia matrix.</returns>
    public CodeBrix.GraphicsCore.Skia.SKMatrix ToSKMatrix(SKMatrix matrix)
    {
        return new(
            matrix.ScaleX,
            matrix.SkewX,
            matrix.TransX,
            matrix.SkewY,
            matrix.ScaleY,
            matrix.TransY,
            matrix.Persp0,
            matrix.Persp1,
            matrix.Persp2);
    }

    /// <summary>Converts a shim <see cref="SKImage"/> to a Skia image.</summary>
    /// <param name="image">The shim image.</param>
    /// <returns>The corresponding Skia image.</returns>
    public CodeBrix.GraphicsCore.Skia.SKImage ToSKImage(SKImage image)
    {
        return CodeBrix.GraphicsCore.Skia.SKImage.FromEncodedData(image.Data);
    }

    /// <summary>Converts a shim <see cref="SKPaintStyle"/> to a Skia paint style.</summary>
    /// <param name="paintStyle">The shim paint style.</param>
    /// <returns>The corresponding Skia paint style.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPaintStyle ToSKPaintStyle(SKPaintStyle paintStyle)
    {
        return paintStyle switch
        {
            SKPaintStyle.Fill => CodeBrix.GraphicsCore.Skia.SKPaintStyle.Fill,
            SKPaintStyle.Stroke => CodeBrix.GraphicsCore.Skia.SKPaintStyle.Stroke,
            SKPaintStyle.StrokeAndFill => CodeBrix.GraphicsCore.Skia.SKPaintStyle.StrokeAndFill,
            _ => CodeBrix.GraphicsCore.Skia.SKPaintStyle.Fill
        };
    }

    /// <summary>Converts a shim <see cref="SKStrokeCap"/> to a Skia stroke cap.</summary>
    /// <param name="strokeCap">The shim stroke cap.</param>
    /// <returns>The corresponding Skia stroke cap.</returns>
    public CodeBrix.GraphicsCore.Skia.SKStrokeCap ToSKStrokeCap(SKStrokeCap strokeCap)
    {
        return strokeCap switch
        {
            SKStrokeCap.Butt => CodeBrix.GraphicsCore.Skia.SKStrokeCap.Butt,
            SKStrokeCap.Round => CodeBrix.GraphicsCore.Skia.SKStrokeCap.Round,
            SKStrokeCap.Square => CodeBrix.GraphicsCore.Skia.SKStrokeCap.Square,
            _ => CodeBrix.GraphicsCore.Skia.SKStrokeCap.Butt
        };
    }

    /// <summary>Converts a shim <see cref="SKStrokeJoin"/> to a Skia stroke join.</summary>
    /// <param name="strokeJoin">The shim stroke join.</param>
    /// <returns>The corresponding Skia stroke join.</returns>
    public CodeBrix.GraphicsCore.Skia.SKStrokeJoin ToSKStrokeJoin(SKStrokeJoin strokeJoin)
    {
        return strokeJoin switch
        {
            SKStrokeJoin.Miter => CodeBrix.GraphicsCore.Skia.SKStrokeJoin.Miter,
            SKStrokeJoin.Round => CodeBrix.GraphicsCore.Skia.SKStrokeJoin.Round,
            SKStrokeJoin.Bevel => CodeBrix.GraphicsCore.Skia.SKStrokeJoin.Bevel,
            _ => CodeBrix.GraphicsCore.Skia.SKStrokeJoin.Miter
        };
    }

    /// <summary>Converts a shim <see cref="SKTextAlign"/> to a Skia text alignment.</summary>
    /// <param name="textAlign">The shim text alignment.</param>
    /// <returns>The corresponding Skia text alignment.</returns>
    public CodeBrix.GraphicsCore.Skia.SKTextAlign ToSKTextAlign(SKTextAlign textAlign)
    {
        return textAlign switch
        {
            SKTextAlign.Left => CodeBrix.GraphicsCore.Skia.SKTextAlign.Left,
            SKTextAlign.Center => CodeBrix.GraphicsCore.Skia.SKTextAlign.Center,
            SKTextAlign.Right => CodeBrix.GraphicsCore.Skia.SKTextAlign.Right,
            _ => CodeBrix.GraphicsCore.Skia.SKTextAlign.Left
        };
    }

    /// <summary>Converts a shim <see cref="SKTextEncoding"/> to a Skia text encoding.</summary>
    /// <param name="textEncoding">The shim text encoding.</param>
    /// <returns>The corresponding Skia text encoding.</returns>
    public CodeBrix.GraphicsCore.Skia.SKTextEncoding ToSKTextEncoding(SKTextEncoding textEncoding)
    {
        return textEncoding switch
        {
            SKTextEncoding.Utf8 => CodeBrix.GraphicsCore.Skia.SKTextEncoding.Utf8,
            SKTextEncoding.Utf16 => CodeBrix.GraphicsCore.Skia.SKTextEncoding.Utf16,
            SKTextEncoding.Utf32 => CodeBrix.GraphicsCore.Skia.SKTextEncoding.Utf32,
            SKTextEncoding.GlyphId => CodeBrix.GraphicsCore.Skia.SKTextEncoding.GlyphId,
            _ => CodeBrix.GraphicsCore.Skia.SKTextEncoding.Utf8
        };
    }

    /// <summary>Converts a shim <see cref="SKFontStyleWeight"/> to a Skia font style weight.</summary>
    /// <param name="fontStyleWeight">The shim font style weight.</param>
    /// <returns>The corresponding Skia font style weight.</returns>
    public CodeBrix.GraphicsCore.Skia.SKFontStyleWeight ToSKFontStyleWeight(SKFontStyleWeight fontStyleWeight)
    {
        return fontStyleWeight switch
        {
            SKFontStyleWeight.Invisible => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.Invisible,
            SKFontStyleWeight.Thin => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.Thin,
            SKFontStyleWeight.ExtraLight => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.ExtraLight,
            SKFontStyleWeight.Light => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.Light,
            SKFontStyleWeight.Normal => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.Normal,
            SKFontStyleWeight.Medium => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.Medium,
            SKFontStyleWeight.SemiBold => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.SemiBold,
            SKFontStyleWeight.Bold => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.Bold,
            SKFontStyleWeight.ExtraBold => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.ExtraBold,
            SKFontStyleWeight.Black => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.Black,
            SKFontStyleWeight.ExtraBlack => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.ExtraBlack,
            _ => CodeBrix.GraphicsCore.Skia.SKFontStyleWeight.Invisible
        };
    }

    /// <summary>Converts a shim <see cref="SKFontStyleWidth"/> to a Skia font style width.</summary>
    /// <param name="fontStyleWidth">The shim font style width.</param>
    /// <returns>The corresponding Skia font style width.</returns>
    public CodeBrix.GraphicsCore.Skia.SKFontStyleWidth ToSKFontStyleWidth(SKFontStyleWidth fontStyleWidth)
    {
        return fontStyleWidth switch
        {
            SKFontStyleWidth.UltraCondensed => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.UltraCondensed,
            SKFontStyleWidth.ExtraCondensed => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.ExtraCondensed,
            SKFontStyleWidth.Condensed => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.Condensed,
            SKFontStyleWidth.SemiCondensed => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.SemiCondensed,
            SKFontStyleWidth.Normal => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.Normal,
            SKFontStyleWidth.SemiExpanded => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.SemiExpanded,
            SKFontStyleWidth.Expanded => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.Expanded,
            SKFontStyleWidth.ExtraExpanded => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.ExtraExpanded,
            SKFontStyleWidth.UltraExpanded => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.UltraExpanded,
            _ => CodeBrix.GraphicsCore.Skia.SKFontStyleWidth.UltraCondensed
        };
    }

    /// <summary>Converts a shim <see cref="SKFontStyleSlant"/> to a Skia font style slant.</summary>
    /// <param name="fontStyleSlant">The shim font style slant.</param>
    /// <returns>The corresponding Skia font style slant.</returns>
    public CodeBrix.GraphicsCore.Skia.SKFontStyleSlant ToSKFontStyleSlant(SKFontStyleSlant fontStyleSlant)
    {
        return fontStyleSlant switch
        {
            SKFontStyleSlant.Upright => CodeBrix.GraphicsCore.Skia.SKFontStyleSlant.Upright,
            SKFontStyleSlant.Italic => CodeBrix.GraphicsCore.Skia.SKFontStyleSlant.Italic,
            SKFontStyleSlant.Oblique => CodeBrix.GraphicsCore.Skia.SKFontStyleSlant.Oblique,
            _ => CodeBrix.GraphicsCore.Skia.SKFontStyleSlant.Upright
        };
    }

    internal static IEnumerable<string> EnumerateFontFamilyCandidates(string fontFamily, bool browserCompatible = false)
    {
        var genericFontFamilyMap = browserCompatible
            ? s_browserCompatibleGenericFontFamilyMap
            : s_genericFontFamilyMap;
        var yielded = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(fontFamily))
        {
            foreach (var rawFamily in fontFamily!.Split(','))
            {
                var candidate = rawFamily.Trim();
                if (candidate.Length == 0)
                {
                    continue;
                }

                candidate = candidate.Trim(s_fontFamilyTrimChars);
                if (candidate.Length == 0 || !yielded.Add(candidate))
                {
                    continue;
                }

                yield return candidate;

                if (genericFontFamilyMap.TryGetValue(candidate, out var mappedFamilies))
                {
                    foreach (var mapped in mappedFamilies)
                    {
                        if (yielded.Add(mapped))
                        {
                            yield return mapped;
                        }
                    }
                }
            }
        }

        if (yielded.Count == 0 && genericFontFamilyMap.TryGetValue("sans-serif", out var fallbackFamilies))
        {
            foreach (var mapped in fallbackFamilies)
            {
                if (yielded.Add(mapped))
                {
                    yield return mapped;
                }
            }
        }
    }

    private void EnsureTypefaceProviderCaches()
    {
        var providers = Settings.TypefaceProviders;
        var hash = ComputeTypefaceProviderHash(providers);
        if (!ReferenceEquals(providers, _providerStateList) || hash != _providerStateHash)
        {
            _providerStateList = providers;
            _providerStateHash = hash;
            _typefaceCache.Clear();
            _resolvedTypefaceCache.Clear();
            ClearPositionedTextCache();
        }
    }

    private static int ComputeTypefaceProviderHash(IList<ITypefaceProvider> providers)
    {
        unchecked
        {
            var hash = 17;
            if (providers is null)
            {
                return hash;
            }

            hash = (hash * 397) ^ providers.Count;
            for (var i = 0; i < providers.Count; i++)
            {
                var provider = providers[i];
                if (provider is null)
                {
                    continue;
                }

                hash = (hash * 397) ^ RuntimeHelpers.GetHashCode(provider);
                hash = (hash * 397) ^ provider.GetHashCode();
                if (provider is CustomTypefaceProvider custom)
                {
                    hash = (hash * 397) ^ (custom.Typeface?.Handle.GetHashCode() ?? 0);
                }
                else if (provider is FontManagerTypefaceProvider fontManagerProvider)
                {
                    hash = (hash * 397) ^ (fontManagerProvider.FontManager?.Handle.GetHashCode() ?? 0);
                }
            }

            return hash;
        }
    }

    private void ClearPositionedTextCache()
    {
        lock (_positionedTextCacheLock)
        {
            foreach (var weak in _positionedTextCacheRefs)
            {
                if (weak.TryGetTarget(out var textBlob) && textBlob.Handle != IntPtr.Zero)
                {
                    textBlob.Dispose();
                }
            }

            _positionedTextCacheRefs.Clear();
            _positionedTextCache = new ConditionalWeakTable<DrawTextBlobCanvasCommand, PositionedTextCache>();
        }
    }

    private void TrimPositionedTextCacheRefsIfNeeded()
    {
        if (_positionedTextCacheRefs.Count <= PositionedTextCacheRefTrimThreshold)
        {
            return;
        }

        for (var i = _positionedTextCacheRefs.Count - 1; i >= 0; i--)
        {
            var weak = _positionedTextCacheRefs[i];
            if (!weak.TryGetTarget(out var textBlob) || textBlob.Handle == IntPtr.Zero)
            {
                _positionedTextCacheRefs.RemoveAt(i);
            }
        }
    }

    private void TrimTypefaceCachesIfNeeded()
    {
        if (_typefaceCache.Count > TypefaceCacheLimit)
        {
            _typefaceCache.Clear();
        }

        if (_resolvedTypefaceCache.Count > ResolvedTypefaceCacheLimit)
        {
            _resolvedTypefaceCache.Clear();
        }
    }

    private CodeBrix.GraphicsCore.Skia.SKTypeface ResolveTypeface(string candidate, CodeBrix.GraphicsCore.Skia.SKFontStyle style)
    {
        if (string.IsNullOrEmpty(candidate))
        {
            return null;
        }

        var cacheKey = new TypefaceKey(
            candidate,
            (CodeBrix.GraphicsCore.Skia.SKFontStyleWeight)style.Weight,
            (CodeBrix.GraphicsCore.Skia.SKFontStyleWidth)style.Width,
            (CodeBrix.GraphicsCore.Skia.SKFontStyleSlant)style.Slant);
        if (_resolvedTypefaceCache.TryGetValue(cacheKey, out var cached))
        {
            if (cached is not null && cached.Handle != IntPtr.Zero)
            {
                return cached;
            }

            _resolvedTypefaceCache.TryRemove(cacheKey, out _);
        }

        var fontManager = CodeBrix.GraphicsCore.Skia.SKFontManager.Default;
        var resolved = default(CodeBrix.GraphicsCore.Skia.SKTypeface);

        var matched = fontManager.MatchFamily(candidate, style);
        if (matched is { } && matched.Handle != IntPtr.Zero)
        {
            if (IsGenericFontFamilyName(candidate) ||
                string.Equals(matched.FamilyName, candidate, StringComparison.OrdinalIgnoreCase))
            {
                resolved = matched;
            }
            else
            {
                matched.Dispose();
            }
        }

        if (resolved is null)
        {
            var requested = CodeBrix.GraphicsCore.Skia.SKTypeface.FromFamilyName(candidate, style.Weight, style.Width, style.Slant);
            if (requested is { } && requested.Handle != IntPtr.Zero &&
                (IsGenericFontFamilyName(candidate) ||
                  string.Equals(requested.FamilyName, candidate, StringComparison.OrdinalIgnoreCase)))
            {
                resolved = requested;
            }
            else
            {
                requested?.Dispose();
            }
        }

        if (resolved is not null)
        {
            _resolvedTypefaceCache.TryAdd(cacheKey, resolved);
            TrimTypefaceCachesIfNeeded();
        }
        return resolved;
    }

    /// <summary>Converts a shim <see cref="SKTypeface"/> to a Skia typeface.</summary>
    /// <param name="typeface">The shim typeface.</param>
    /// <returns>The corresponding Skia typeface.</returns>
    public CodeBrix.GraphicsCore.Skia.SKTypeface ToSKTypeface(SKTypeface typeface)
    {
        var fontFamily = typeface?.FamilyName;
        var fontWeight = ToSKFontStyleWeight(typeface?.FontWeight ?? SKFontStyleWeight.Normal);
        var fontWidth = ToSKFontStyleWidth(typeface?.FontWidth ?? SKFontStyleWidth.Normal);
        var fontStyle = ToSKFontStyleSlant(typeface?.FontSlant ?? SKFontStyleSlant.Upright);
        var style = new CodeBrix.GraphicsCore.Skia.SKFontStyle(fontWeight, fontWidth, fontStyle);
        var cacheKey = new TypefaceKey(fontFamily, fontWeight, fontWidth, fontStyle);

        EnsureTypefaceProviderCaches();

        if (_typefaceCache.TryGetValue(cacheKey, out var cached))
        {
            if (cached is not null && cached.Handle != IntPtr.Zero)
            {
                return cached;
            }

            _typefaceCache.TryRemove(cacheKey, out _);
        }

        const bool browserCompatibleFontFallback = true;
        foreach (var candidate in EnumerateFontFamilyCandidates(fontFamily, browserCompatibleFontFallback))
        {
            if (Settings.TypefaceProviders is { } && Settings.TypefaceProviders.Count > 0)
            {
                foreach (var typefaceProvider in Settings.TypefaceProviders)
                {
                    var providerTypeface = typefaceProvider.FromFamilyName(candidate, fontWeight, fontWidth, fontStyle);
                    if (providerTypeface is { } && providerTypeface.Handle != IntPtr.Zero)
                    {
                        _typefaceCache.TryAdd(cacheKey, providerTypeface);
                        TrimTypefaceCachesIfNeeded();
                        return providerTypeface;
                    }
                }
            }

            var resolved = ResolveTypeface(candidate, style);
            if (resolved is { } && resolved.Handle != IntPtr.Zero)
            {
                _typefaceCache.TryAdd(cacheKey, resolved);
                TrimTypefaceCachesIfNeeded();
                return resolved;
            }
        }

        if (!string.IsNullOrWhiteSpace(fontFamily))
        {
            foreach (var candidate in EnumerateFontFamilyCandidates("serif", browserCompatibleFontFallback))
            {
                if (Settings.TypefaceProviders is { } && Settings.TypefaceProviders.Count > 0)
                {
                    foreach (var typefaceProvider in Settings.TypefaceProviders)
                    {
                        var providerTypeface = typefaceProvider.FromFamilyName(candidate, fontWeight, fontWidth, fontStyle);
                        if (providerTypeface is { } && providerTypeface.Handle != IntPtr.Zero)
                        {
                            _typefaceCache.TryAdd(cacheKey, providerTypeface);
                            TrimTypefaceCachesIfNeeded();
                            return providerTypeface;
                        }
                    }
                }

                var resolved = ResolveTypeface(candidate, style);
                if (resolved is { } && resolved.Handle != IntPtr.Zero)
                {
                    _typefaceCache.TryAdd(cacheKey, resolved);
                    TrimTypefaceCachesIfNeeded();
                    return resolved;
                }
            }
        }

        if (Settings.TypefaceProviders is { } && Settings.TypefaceProviders.Count > 0)
        {
            foreach (var typefaceProvider in Settings.TypefaceProviders)
            {
                var providerTypeface = typefaceProvider.FromFamilyName(CodeBrix.GraphicsCore.Skia.SKTypeface.Default.FamilyName, fontWeight, fontWidth, fontStyle);
                if (providerTypeface is { } && providerTypeface.Handle != IntPtr.Zero)
                {
                    _typefaceCache.TryAdd(cacheKey, providerTypeface);
                    TrimTypefaceCachesIfNeeded();
                    return providerTypeface;
                }
            }
        }

        var defaultTypeface = CodeBrix.GraphicsCore.Skia.SKTypeface.FromFamilyName(null, fontWeight, fontWidth, fontStyle);
        if (defaultTypeface is { } && defaultTypeface.Handle == IntPtr.Zero)
        {
            defaultTypeface = null;
        }

        var fallback = defaultTypeface ?? CodeBrix.GraphicsCore.Skia.SKTypeface.Default;
        _typefaceCache.TryAdd(cacheKey, fallback);
        TrimTypefaceCachesIfNeeded();
        return fallback;
    }

    private static bool IsGenericFontFamilyName(string candidate)
    {
        return candidate.Equals("serif", StringComparison.OrdinalIgnoreCase) ||
               candidate.Equals("sans-serif", StringComparison.OrdinalIgnoreCase) ||
               candidate.Equals("monospace", StringComparison.OrdinalIgnoreCase) ||
               candidate.Equals("cursive", StringComparison.OrdinalIgnoreCase) ||
               candidate.Equals("fantasy", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Converts a shim <see cref="SKColor"/> to a Skia color.</summary>
    /// <param name="color">The shim color.</param>
    /// <returns>The corresponding Skia color.</returns>
    public CodeBrix.GraphicsCore.Skia.SKColor ToSKColor(SKColor color)
    {
        return new(color.Red, color.Green, color.Blue, color.Alpha);
    }

    /// <summary>Converts an array of shim colors to an array of Skia colors.</summary>
    /// <param name="colors">The shim colors.</param>
    /// <returns>An array of corresponding Skia colors.</returns>
    public CodeBrix.GraphicsCore.Skia.SKColor[] ToSKColors(SKColor[] colors)
    {
        var skColors = new CodeBrix.GraphicsCore.Skia.SKColor[colors.Length];

        for (var i = 0; i < colors.Length; i++)
        {
            skColors[i] = ToSKColor(colors[i]);
        }

        return skColors;
    }

    /// <summary>Converts a shim <see cref="SKColorF"/> to a Skia color.</summary>
    /// <param name="color">The shim floating-point color.</param>
    /// <returns>The corresponding Skia color.</returns>
    public CodeBrix.GraphicsCore.Skia.SKColorF ToSKColor(SKColorF color)
    {
        return new(color.Red, color.Green, color.Blue, color.Alpha);
    }

    /// <summary>Converts an array of shim floating-point colors to an array of Skia colors.</summary>
    /// <param name="colors">The shim floating-point colors.</param>
    /// <returns>An array of corresponding Skia colors.</returns>
    public CodeBrix.GraphicsCore.Skia.SKColorF[] ToSKColors(SKColorF[] colors)
    {
        var skColors = new CodeBrix.GraphicsCore.Skia.SKColorF[colors.Length];

        for (var i = 0; i < colors.Length; i++)
        {
            skColors[i] = ToSKColor(colors[i]);
        }

        return skColors;
    }

    /// <summary>Converts a shim <see cref="SKShaderTileMode"/> to a Skia shader tile mode.</summary>
    /// <param name="shaderTileMode">The shim shader tile mode.</param>
    /// <returns>The corresponding Skia shader tile mode.</returns>
    public CodeBrix.GraphicsCore.Skia.SKShaderTileMode ToSKShaderTileMode(SKShaderTileMode shaderTileMode)
    {
        return shaderTileMode switch
        {
            SKShaderTileMode.Clamp => CodeBrix.GraphicsCore.Skia.SKShaderTileMode.Clamp,
            SKShaderTileMode.Repeat => CodeBrix.GraphicsCore.Skia.SKShaderTileMode.Repeat,
            SKShaderTileMode.Mirror => CodeBrix.GraphicsCore.Skia.SKShaderTileMode.Mirror,
            SKShaderTileMode.Decal => CodeBrix.GraphicsCore.Skia.SKShaderTileMode.Decal,
            _ => CodeBrix.GraphicsCore.Skia.SKShaderTileMode.Clamp
        };
    }

    /// <summary>Converts a shim <see cref="SKShader"/> to a Skia shader.</summary>
    /// <param name="shader">The shim shader.</param>
    /// <returns>The corresponding Skia shader, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKShader ToSKShader(SKShader shader)
    {
        switch (shader)
        {
            case ColorShader colorShader:
                {
                    return CodeBrix.GraphicsCore.Skia.SKShader.CreateColor(
                        ToSKColor(colorShader.Color),
                        colorShader.ColorSpace == SKColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear);
                }
            case LinearGradientShader linearGradientShader:
                {
                    if (linearGradientShader.Colors is null || linearGradientShader.ColorPos is null)
                    {
                        return null;
                    }

                    if (linearGradientShader.LocalMatrix is { })
                    {
                        return CodeBrix.GraphicsCore.Skia.SKShader.CreateLinearGradient(
                            ToSKPoint(linearGradientShader.Start),
                            ToSKPoint(linearGradientShader.End),
                            ToSKColors(linearGradientShader.Colors),
                            linearGradientShader.ColorSpace == SKColorSpace.Srgb
                                ? Settings.Srgb
                                : Settings.SrgbLinear,
                            linearGradientShader.ColorPos,
                            ToSKShaderTileMode(linearGradientShader.Mode),
                            ToSKMatrix(linearGradientShader.LocalMatrix.Value));
                    }

                    return CodeBrix.GraphicsCore.Skia.SKShader.CreateLinearGradient(
                        ToSKPoint(linearGradientShader.Start),
                        ToSKPoint(linearGradientShader.End),
                        ToSKColors(linearGradientShader.Colors),
                        linearGradientShader.ColorSpace == SKColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        linearGradientShader.ColorPos,
                        ToSKShaderTileMode(linearGradientShader.Mode));
                }
            case RadialGradientShader radialGradientShader:
                {
                    if (radialGradientShader.Colors is null || radialGradientShader.ColorPos is null)
                    {
                        return null;
                    }

                    if (radialGradientShader.LocalMatrix is { })
                    {
                        return CodeBrix.GraphicsCore.Skia.SKShader.CreateRadialGradient(
                            ToSKPoint(radialGradientShader.Center),
                            radialGradientShader.Radius,
                            ToSKColors(radialGradientShader.Colors),
                            radialGradientShader.ColorSpace == SKColorSpace.Srgb
                                ? Settings.Srgb
                                : Settings.SrgbLinear,
                            radialGradientShader.ColorPos,
                            ToSKShaderTileMode(radialGradientShader.Mode),
                            ToSKMatrix(radialGradientShader.LocalMatrix.Value));
                    }

                    return CodeBrix.GraphicsCore.Skia.SKShader.CreateRadialGradient(
                        ToSKPoint(radialGradientShader.Center),
                        radialGradientShader.Radius,
                        ToSKColors(radialGradientShader.Colors),
                        radialGradientShader.ColorSpace == SKColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        radialGradientShader.ColorPos,
                        ToSKShaderTileMode(radialGradientShader.Mode));
                }
            case TwoPointConicalGradientShader twoPointConicalGradientShader:
                {
                    if (twoPointConicalGradientShader.Colors is null || twoPointConicalGradientShader.ColorPos is null)
                    {
                        return null;
                    }

                    if (twoPointConicalGradientShader.LocalMatrix is { })
                    {
                        return CodeBrix.GraphicsCore.Skia.SKShader.CreateTwoPointConicalGradient(
                            ToSKPoint(twoPointConicalGradientShader.Start),
                            twoPointConicalGradientShader.StartRadius,
                            ToSKPoint(twoPointConicalGradientShader.End),
                            twoPointConicalGradientShader.EndRadius,
                            ToSKColors(twoPointConicalGradientShader.Colors),
                            twoPointConicalGradientShader.ColorSpace == SKColorSpace.Srgb
                                ? Settings.Srgb
                                : Settings.SrgbLinear,
                            twoPointConicalGradientShader.ColorPos,
                            ToSKShaderTileMode(twoPointConicalGradientShader.Mode),
                            ToSKMatrix(twoPointConicalGradientShader.LocalMatrix.Value));
                    }

                    return CodeBrix.GraphicsCore.Skia.SKShader.CreateTwoPointConicalGradient(
                        ToSKPoint(twoPointConicalGradientShader.Start),
                        twoPointConicalGradientShader.StartRadius,
                        ToSKPoint(twoPointConicalGradientShader.End),
                        twoPointConicalGradientShader.EndRadius,
                        ToSKColors(twoPointConicalGradientShader.Colors),
                        twoPointConicalGradientShader.ColorSpace == SKColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        twoPointConicalGradientShader.ColorPos,
                        ToSKShaderTileMode(twoPointConicalGradientShader.Mode));
                }
            case PictureShader pictureShader:
                {
                    if (pictureShader.Src is null)
                    {
                        return null;
                    }

                    return CodeBrix.GraphicsCore.Skia.SKShader.CreatePicture(
                        ToSKPicture(pictureShader.Src),
                        CodeBrix.GraphicsCore.Skia.SKShaderTileMode.Repeat,
                        CodeBrix.GraphicsCore.Skia.SKShaderTileMode.Repeat,
                        ToSKMatrix(pictureShader.LocalMatrix),
                        ToSKRect(pictureShader.Tile));
                }
            case PerlinNoiseFractalNoiseShader perlinNoiseFractalNoiseShader:
                {
                    return CodeBrix.GraphicsCore.Skia.SKShader.CreatePerlinNoiseFractalNoise(
                        perlinNoiseFractalNoiseShader.BaseFrequencyX,
                        perlinNoiseFractalNoiseShader.BaseFrequencyY,
                        perlinNoiseFractalNoiseShader.NumOctaves,
                        perlinNoiseFractalNoiseShader.Seed,
                        ToSKPointI(perlinNoiseFractalNoiseShader.TileSize));
                }
            case PerlinNoiseTurbulenceShader perlinNoiseTurbulenceShader:
                {
                    return CodeBrix.GraphicsCore.Skia.SKShader.CreatePerlinNoiseTurbulence(
                        perlinNoiseTurbulenceShader.BaseFrequencyX,
                        perlinNoiseTurbulenceShader.BaseFrequencyY,
                        perlinNoiseTurbulenceShader.NumOctaves,
                        perlinNoiseTurbulenceShader.Seed,
                        ToSKPointI(perlinNoiseTurbulenceShader.TileSize));
                }
            default:
                return null;
        }
    }

    /// <summary>Converts a shim <see cref="SKColorFilter"/> to a Skia color filter.</summary>
    /// <param name="colorFilter">The shim color filter.</param>
    /// <returns>The corresponding Skia color filter, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKColorFilter ToSKColorFilter(SKColorFilter colorFilter)
    {
        switch (colorFilter)
        {
            case BlendModeColorFilter blendModeColorFilter:
                {
                    return CodeBrix.GraphicsCore.Skia.SKColorFilter.CreateBlendMode(
                        ToSKColor(blendModeColorFilter.Color),
                        ToSKBlendMode(blendModeColorFilter.Mode));
                }
            case ColorMatrixColorFilter colorMatrixColorFilter:
                {
                    if (colorMatrixColorFilter.Matrix is null)
                    {
                        return null;
                    }
                    return CodeBrix.GraphicsCore.Skia.SKColorFilter.CreateColorMatrix(colorMatrixColorFilter.Matrix);
                }
            case LumaColorColorFilter _:
                {
                    return CodeBrix.GraphicsCore.Skia.SKColorFilter.CreateLumaColor();
                }
            case TableColorFilter tableColorFilter:
                {
                    if (tableColorFilter.TableA is null
                        || tableColorFilter.TableR is null
                        || tableColorFilter.TableG is null
                        || tableColorFilter.TableB is null)
                        return null;
                    {
                        return CodeBrix.GraphicsCore.Skia.SKColorFilter.CreateTable(
                            tableColorFilter.TableA,
                            tableColorFilter.TableR,
                            tableColorFilter.TableG,
                            tableColorFilter.TableB);
                    }
                }
            default:
                {
                    return null;
                }
        }
    }

    /// <summary>Converts a shim <see cref="SKColorChannel"/> to a Skia color channel.</summary>
    /// <param name="colorChannel">The shim color channel.</param>
    /// <returns>The corresponding Skia color channel.</returns>
    public CodeBrix.GraphicsCore.Skia.SKColorChannel ToSKColorChannel(SKColorChannel colorChannel)
    {
        return colorChannel switch
        {
            SKColorChannel.R => CodeBrix.GraphicsCore.Skia.SKColorChannel.R,
            SKColorChannel.G => CodeBrix.GraphicsCore.Skia.SKColorChannel.G,
            SKColorChannel.B => CodeBrix.GraphicsCore.Skia.SKColorChannel.B,
            SKColorChannel.A => CodeBrix.GraphicsCore.Skia.SKColorChannel.A,
            _ => CodeBrix.GraphicsCore.Skia.SKColorChannel.R
        };
    }

    private CodeBrix.GraphicsCore.Skia.SKImageFilter CreatePaint(SKPaint skPaint, SKRect? skCropRect = null)
    {
        if (skPaint.Shader is null && skPaint.Color is null)
        {
            return null;
        }

        var skShader = skPaint.Shader is null
            ? CodeBrix.GraphicsCore.Skia.SKShader.CreateColor(ToSKColor(skPaint.Color!.Value), CodeBrix.GraphicsCore.Skia.SKColorSpace.CreateSrgb())
            : ToSKShader(skPaint.Shader);

        if (skCropRect == null)
        {
            var skImageFilter = CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateShader(skShader, skPaint.IsDither);
            return skImageFilter;
        }
        else
        {
            var skImageFilter = CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateShader(skShader, skPaint.IsDither, ToSKRect(skCropRect.Value));
            return skImageFilter;
        }
    }

    /// <summary>Converts a shim <see cref="SKImageFilter"/> to a Skia image filter.</summary>
    /// <param name="imageFilter">The shim image filter.</param>
    /// <returns>The corresponding Skia image filter, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKImageFilter ToSKImageFilter(SKImageFilter imageFilter)
    {
        switch (imageFilter)
        {
            case ArithmeticImageFilter arithmeticImageFilter:
                {
                    if (arithmeticImageFilter.Background is null)
                    {
                        return null;
                    }

                    return arithmeticImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateArithmetic(
                            arithmeticImageFilter.K1,
                            arithmeticImageFilter.K2,
                            arithmeticImageFilter.K3,
                            arithmeticImageFilter.K4,
                            arithmeticImageFilter.EforcePMColor,
                            ToSKImageFilter(arithmeticImageFilter.Background),
                            ToSKImageFilter(arithmeticImageFilter.Foreground),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateArithmetic(
                            arithmeticImageFilter.K1,
                            arithmeticImageFilter.K2,
                            arithmeticImageFilter.K3,
                            arithmeticImageFilter.K4,
                            arithmeticImageFilter.EforcePMColor,
                            ToSKImageFilter(arithmeticImageFilter.Background),
                            ToSKImageFilter(arithmeticImageFilter.Foreground));
                }
            case BlendModeImageFilter blendModeImageFilter:
                {
                    if (blendModeImageFilter.Background is null)
                    {
                        return null;
                    }

                    return blendModeImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateBlendMode(
                            ToSKBlendMode(blendModeImageFilter.Mode),
                            ToSKImageFilter(blendModeImageFilter.Background),
                            ToSKImageFilter(blendModeImageFilter.Foreground),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateBlendMode(
                            ToSKBlendMode(blendModeImageFilter.Mode),
                            ToSKImageFilter(blendModeImageFilter.Background),
                            ToSKImageFilter(blendModeImageFilter.Foreground));
                }
            case BlurImageFilter blurImageFilter:
                {
                    return blurImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateBlur(
                            blurImageFilter.SigmaX,
                            blurImageFilter.SigmaY,
                            ToSKImageFilter(blurImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateBlur(
                            blurImageFilter.SigmaX,
                            blurImageFilter.SigmaY,
                            ToSKImageFilter(blurImageFilter.Input));
                }
            case ColorFilterImageFilter colorFilterImageFilter:
                {
                    if (colorFilterImageFilter.ColorFilter is null)
                    {
                        return null;
                    }

                    return colorFilterImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateColorFilter(
                            ToSKColorFilter(colorFilterImageFilter.ColorFilter),
                            ToSKImageFilter(colorFilterImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateColorFilter(
                            ToSKColorFilter(colorFilterImageFilter.ColorFilter),
                            ToSKImageFilter(colorFilterImageFilter.Input));
                }
            case DilateImageFilter dilateImageFilter:
                {
                    return dilateImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateDilate(
                            dilateImageFilter.RadiusX,
                            dilateImageFilter.RadiusY,
                            ToSKImageFilter(dilateImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateDilate(
                            dilateImageFilter.RadiusX,
                            dilateImageFilter.RadiusY,
                            ToSKImageFilter(dilateImageFilter.Input));
                }
            case DisplacementMapEffectImageFilter displacementMapEffectImageFilter:
                {
                    if (displacementMapEffectImageFilter.Displacement is null)
                    {
                        return null;
                    }

                    return displacementMapEffectImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateDisplacementMapEffect(
                            ToSKColorChannel(displacementMapEffectImageFilter.XChannelSelector),
                            ToSKColorChannel(displacementMapEffectImageFilter.YChannelSelector),
                            displacementMapEffectImageFilter.Scale,
                            ToSKImageFilter(displacementMapEffectImageFilter.Displacement),
                            ToSKImageFilter(displacementMapEffectImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateDisplacementMapEffect(
                            ToSKColorChannel(displacementMapEffectImageFilter.XChannelSelector),
                            ToSKColorChannel(displacementMapEffectImageFilter.YChannelSelector),
                            displacementMapEffectImageFilter.Scale,
                            ToSKImageFilter(displacementMapEffectImageFilter.Displacement),
                            ToSKImageFilter(displacementMapEffectImageFilter.Input));
                }
            case DistantLitDiffuseImageFilter distantLitDiffuseImageFilter:
                {
                    return distantLitDiffuseImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateDistantLitDiffuse(
                            ToSKPoint3(distantLitDiffuseImageFilter.Direction),
                            ToSKColor(distantLitDiffuseImageFilter.LightColor),
                            distantLitDiffuseImageFilter.SurfaceScale,
                            distantLitDiffuseImageFilter.Kd,
                            ToSKImageFilter(distantLitDiffuseImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateDistantLitDiffuse(
                            ToSKPoint3(distantLitDiffuseImageFilter.Direction),
                            ToSKColor(distantLitDiffuseImageFilter.LightColor),
                            distantLitDiffuseImageFilter.SurfaceScale,
                            distantLitDiffuseImageFilter.Kd,
                            ToSKImageFilter(distantLitDiffuseImageFilter.Input));
                }
            case DistantLitSpecularImageFilter distantLitSpecularImageFilter:
                {
                    return distantLitSpecularImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateDistantLitSpecular(
                            ToSKPoint3(distantLitSpecularImageFilter.Direction),
                            ToSKColor(distantLitSpecularImageFilter.LightColor),
                            distantLitSpecularImageFilter.SurfaceScale,
                            distantLitSpecularImageFilter.Ks,
                            distantLitSpecularImageFilter.Shininess,
                            ToSKImageFilter(distantLitSpecularImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateDistantLitSpecular(
                            ToSKPoint3(distantLitSpecularImageFilter.Direction),
                            ToSKColor(distantLitSpecularImageFilter.LightColor),
                            distantLitSpecularImageFilter.SurfaceScale,
                            distantLitSpecularImageFilter.Ks,
                            distantLitSpecularImageFilter.Shininess,
                            ToSKImageFilter(distantLitSpecularImageFilter.Input));
                }
            case ErodeImageFilter erodeImageFilter:
                {
                    return erodeImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateErode(
                            erodeImageFilter.RadiusX,
                            erodeImageFilter.RadiusY,
                            ToSKImageFilter(erodeImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateErode(
                            erodeImageFilter.RadiusX,
                            erodeImageFilter.RadiusY,
                            ToSKImageFilter(erodeImageFilter.Input));
                }
            case ImageImageFilter imageImageFilter:
                {
                    if (imageImageFilter.Image is null)
                    {
                        return null;
                    }

                    return CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateImage(
                        ToSKImage(imageImageFilter.Image),
                        ToSKRect(imageImageFilter.Src),
                        ToSKRect(imageImageFilter.Dst),
                        new CodeBrix.GraphicsCore.Skia.SKSamplingOptions(CodeBrix.GraphicsCore.Skia.SKCubicResampler.Mitchell));
                }
            case MatrixConvolutionImageFilter matrixConvolutionImageFilter:
                {
                    if (matrixConvolutionImageFilter.Kernel is null)
                    {
                        return null;
                    }

                    return matrixConvolutionImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateMatrixConvolution(
                            ToSKSizeI(matrixConvolutionImageFilter.KernelSize),
                            matrixConvolutionImageFilter.Kernel,
                            matrixConvolutionImageFilter.Gain,
                            matrixConvolutionImageFilter.Bias,
                            ToSKPointI(matrixConvolutionImageFilter.KernelOffset),
                            ToSKShaderTileMode(matrixConvolutionImageFilter.TileMode),
                            matrixConvolutionImageFilter.ConvolveAlpha,
                            ToSKImageFilter(matrixConvolutionImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateMatrixConvolution(
                            ToSKSizeI(matrixConvolutionImageFilter.KernelSize),
                            matrixConvolutionImageFilter.Kernel,
                            matrixConvolutionImageFilter.Gain,
                            matrixConvolutionImageFilter.Bias,
                            ToSKPointI(matrixConvolutionImageFilter.KernelOffset),
                            ToSKShaderTileMode(matrixConvolutionImageFilter.TileMode),
                            matrixConvolutionImageFilter.ConvolveAlpha,
                            ToSKImageFilter(matrixConvolutionImageFilter.Input));
                }
            case MergeImageFilter mergeImageFilter:
                {
                    if (mergeImageFilter.Filters is null)
                    {
                        return null;
                    }

                    return mergeImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateMerge(
                            ToSKImageFilters(mergeImageFilter.Filters),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateMerge(
                            ToSKImageFilters(mergeImageFilter.Filters));
                }
            case OffsetImageFilter offsetImageFilter:
                {
                    return offsetImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateOffset(
                            offsetImageFilter.Dx,
                            offsetImageFilter.Dy,
                            ToSKImageFilter(offsetImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateOffset(
                            offsetImageFilter.Dx,
                            offsetImageFilter.Dy,
                            ToSKImageFilter(offsetImageFilter.Input));
                }
            case PaintImageFilter paintImageFilter:
                {
                    if (paintImageFilter.Paint is null)
                    {
                        return null;
                    }

                    return paintImageFilter.Clip is { } clip
                        ? CreatePaint(paintImageFilter.Paint, clip)
                        : CreatePaint(paintImageFilter.Paint);
                }
            case ShaderImageFilter shaderImageFilter:
                {
                    if (shaderImageFilter.Shader is null)
                    {
                        return null;
                    }

                    return shaderImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateShader(
                            ToSKShader(shaderImageFilter.Shader),
                            shaderImageFilter.Dither,
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateShader(
                            ToSKShader(shaderImageFilter.Shader),
                            shaderImageFilter.Dither);
                }
            case PictureImageFilter pictureImageFilter:
                {
                    if (pictureImageFilter.Picture is null)
                    {
                        return null;
                    }

                    return CodeBrix.GraphicsCore.Skia.SKImageFilter.CreatePicture(
                        ToSKPicture(pictureImageFilter.Picture),
                        ToSKRect(pictureImageFilter.Clip ?? pictureImageFilter.Picture.CullRect));
                }
            case PointLitDiffuseImageFilter pointLitDiffuseImageFilter:
                {
                    return pointLitDiffuseImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreatePointLitDiffuse(
                            ToSKPoint3(pointLitDiffuseImageFilter.Location),
                            ToSKColor(pointLitDiffuseImageFilter.LightColor),
                            pointLitDiffuseImageFilter.SurfaceScale,
                            pointLitDiffuseImageFilter.Kd,
                            ToSKImageFilter(pointLitDiffuseImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreatePointLitDiffuse(
                            ToSKPoint3(pointLitDiffuseImageFilter.Location),
                            ToSKColor(pointLitDiffuseImageFilter.LightColor),
                            pointLitDiffuseImageFilter.SurfaceScale,
                            pointLitDiffuseImageFilter.Kd,
                            ToSKImageFilter(pointLitDiffuseImageFilter.Input));
                }
            case PointLitSpecularImageFilter pointLitSpecularImageFilter:
                {
                    return pointLitSpecularImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreatePointLitSpecular(
                            ToSKPoint3(pointLitSpecularImageFilter.Location),
                            ToSKColor(pointLitSpecularImageFilter.LightColor),
                            pointLitSpecularImageFilter.SurfaceScale,
                            pointLitSpecularImageFilter.Ks,
                            pointLitSpecularImageFilter.Shininess,
                            ToSKImageFilter(pointLitSpecularImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreatePointLitSpecular(
                            ToSKPoint3(pointLitSpecularImageFilter.Location),
                            ToSKColor(pointLitSpecularImageFilter.LightColor),
                            pointLitSpecularImageFilter.SurfaceScale,
                            pointLitSpecularImageFilter.Ks,
                            pointLitSpecularImageFilter.Shininess,
                            ToSKImageFilter(pointLitSpecularImageFilter.Input));
                }
            case SpotLitDiffuseImageFilter spotLitDiffuseImageFilter:
                {
                    return spotLitDiffuseImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateSpotLitDiffuse(
                            ToSKPoint3(spotLitDiffuseImageFilter.Location),
                            ToSKPoint3(spotLitDiffuseImageFilter.Target),
                            spotLitDiffuseImageFilter.SpecularExponent,
                            spotLitDiffuseImageFilter.CutoffAngle,
                            ToSKColor(spotLitDiffuseImageFilter.LightColor),
                            spotLitDiffuseImageFilter.SurfaceScale,
                            spotLitDiffuseImageFilter.Kd,
                            ToSKImageFilter(spotLitDiffuseImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateSpotLitDiffuse(
                            ToSKPoint3(spotLitDiffuseImageFilter.Location),
                            ToSKPoint3(spotLitDiffuseImageFilter.Target),
                            spotLitDiffuseImageFilter.SpecularExponent,
                            spotLitDiffuseImageFilter.CutoffAngle,
                            ToSKColor(spotLitDiffuseImageFilter.LightColor),
                            spotLitDiffuseImageFilter.SurfaceScale,
                            spotLitDiffuseImageFilter.Kd,
                            ToSKImageFilter(spotLitDiffuseImageFilter.Input));
                }
            case SpotLitSpecularImageFilter spotLitSpecularImageFilter:
                {
                    return spotLitSpecularImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateSpotLitSpecular(
                            ToSKPoint3(spotLitSpecularImageFilter.Location),
                            ToSKPoint3(spotLitSpecularImageFilter.Target),
                            spotLitSpecularImageFilter.Shininess,
                            spotLitSpecularImageFilter.CutoffAngle,
                            ToSKColor(spotLitSpecularImageFilter.LightColor),
                            spotLitSpecularImageFilter.SurfaceScale,
                            spotLitSpecularImageFilter.Ks,
                            spotLitSpecularImageFilter.Shininess,
                            ToSKImageFilter(spotLitSpecularImageFilter.Input),
                            ToSKRect(clip))
                        : CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateSpotLitSpecular(
                            ToSKPoint3(spotLitSpecularImageFilter.Location),
                            ToSKPoint3(spotLitSpecularImageFilter.Target),
                            spotLitSpecularImageFilter.SpecularExponent,
                            spotLitSpecularImageFilter.CutoffAngle,
                            ToSKColor(spotLitSpecularImageFilter.LightColor),
                            spotLitSpecularImageFilter.SurfaceScale,
                            spotLitSpecularImageFilter.Ks,
                            spotLitSpecularImageFilter.SpecularExponent,
                            ToSKImageFilter(spotLitSpecularImageFilter.Input));
                }
            case TileImageFilter tileImageFilter:
                {
                    return CodeBrix.GraphicsCore.Skia.SKImageFilter.CreateTile(
                        ToSKRect(tileImageFilter.Src),
                        ToSKRect(tileImageFilter.Dst),
                        ToSKImageFilter(tileImageFilter.Input));
                }
            default:
                {
                    return null;
                }
        }
    }

    /// <summary>Converts an array of shim image filters to an array of Skia image filters.</summary>
    /// <param name="imageFilters">The shim image filters.</param>
    /// <returns>An array of corresponding Skia image filters, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKImageFilter[] ToSKImageFilters(SKImageFilter[] imageFilters)
    {
        if (imageFilters is null)
        {
            return null;
        }

        var skImageFilters = new CodeBrix.GraphicsCore.Skia.SKImageFilter[imageFilters.Length];

        for (var i = 0; i < imageFilters.Length; i++)
        {
            var imageFilter = imageFilters[i];
            var skImageFilter = ToSKImageFilter(imageFilter);
            if (skImageFilter is { })
            {
                skImageFilters[i] = skImageFilter;
            }
        }

        return skImageFilters;
    }

    /// <summary>Converts a shim <see cref="SKPathEffect"/> to a Skia path effect.</summary>
    /// <param name="pathEffect">The shim path effect.</param>
    /// <returns>The corresponding Skia path effect, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPathEffect ToSKPathEffect(SKPathEffect pathEffect)
    {
        switch (pathEffect)
        {
            case DashPathEffect dashPathEffect:
                {
                    return CodeBrix.GraphicsCore.Skia.SKPathEffect.CreateDash(
                        dashPathEffect.Intervals,
                        dashPathEffect.Phase);
                }
            default:
                {
                    return null;
                }
        }
    }

    /// <summary>Converts a shim <see cref="SKBlendMode"/> to a Skia blend mode.</summary>
    /// <param name="blendMode">The shim blend mode.</param>
    /// <returns>The corresponding Skia blend mode.</returns>
    public CodeBrix.GraphicsCore.Skia.SKBlendMode ToSKBlendMode(SKBlendMode blendMode)
    {
        return blendMode switch
        {
            SKBlendMode.Clear => CodeBrix.GraphicsCore.Skia.SKBlendMode.Clear,
            SKBlendMode.Src => CodeBrix.GraphicsCore.Skia.SKBlendMode.Src,
            SKBlendMode.Dst => CodeBrix.GraphicsCore.Skia.SKBlendMode.Dst,
            SKBlendMode.SrcOver => CodeBrix.GraphicsCore.Skia.SKBlendMode.SrcOver,
            SKBlendMode.DstOver => CodeBrix.GraphicsCore.Skia.SKBlendMode.DstOver,
            SKBlendMode.SrcIn => CodeBrix.GraphicsCore.Skia.SKBlendMode.SrcIn,
            SKBlendMode.DstIn => CodeBrix.GraphicsCore.Skia.SKBlendMode.DstIn,
            SKBlendMode.SrcOut => CodeBrix.GraphicsCore.Skia.SKBlendMode.SrcOut,
            SKBlendMode.DstOut => CodeBrix.GraphicsCore.Skia.SKBlendMode.DstOut,
            SKBlendMode.SrcATop => CodeBrix.GraphicsCore.Skia.SKBlendMode.SrcATop,
            SKBlendMode.DstATop => CodeBrix.GraphicsCore.Skia.SKBlendMode.DstATop,
            SKBlendMode.Xor => CodeBrix.GraphicsCore.Skia.SKBlendMode.Xor,
            SKBlendMode.Plus => CodeBrix.GraphicsCore.Skia.SKBlendMode.Plus,
            SKBlendMode.Modulate => CodeBrix.GraphicsCore.Skia.SKBlendMode.Modulate,
            SKBlendMode.Screen => CodeBrix.GraphicsCore.Skia.SKBlendMode.Screen,
            SKBlendMode.Overlay => CodeBrix.GraphicsCore.Skia.SKBlendMode.Overlay,
            SKBlendMode.Darken => CodeBrix.GraphicsCore.Skia.SKBlendMode.Darken,
            SKBlendMode.Lighten => CodeBrix.GraphicsCore.Skia.SKBlendMode.Lighten,
            SKBlendMode.ColorDodge => CodeBrix.GraphicsCore.Skia.SKBlendMode.ColorDodge,
            SKBlendMode.ColorBurn => CodeBrix.GraphicsCore.Skia.SKBlendMode.ColorBurn,
            SKBlendMode.HardLight => CodeBrix.GraphicsCore.Skia.SKBlendMode.HardLight,
            SKBlendMode.SoftLight => CodeBrix.GraphicsCore.Skia.SKBlendMode.SoftLight,
            SKBlendMode.Difference => CodeBrix.GraphicsCore.Skia.SKBlendMode.Difference,
            SKBlendMode.Exclusion => CodeBrix.GraphicsCore.Skia.SKBlendMode.Exclusion,
            SKBlendMode.Multiply => CodeBrix.GraphicsCore.Skia.SKBlendMode.Multiply,
            SKBlendMode.Hue => CodeBrix.GraphicsCore.Skia.SKBlendMode.Hue,
            SKBlendMode.Saturation => CodeBrix.GraphicsCore.Skia.SKBlendMode.Saturation,
            SKBlendMode.Color => CodeBrix.GraphicsCore.Skia.SKBlendMode.Color,
            SKBlendMode.Luminosity => CodeBrix.GraphicsCore.Skia.SKBlendMode.Luminosity,
            _ => CodeBrix.GraphicsCore.Skia.SKBlendMode.Clear
        };
    }

    /// <summary>Converts a shim <see cref="SKFilterQuality"/> to Skia sampling options.</summary>
    /// <param name="filterQuality">The shim filter quality.</param>
    /// <returns>The corresponding Skia sampling options.</returns>
    public CodeBrix.GraphicsCore.Skia.SKSamplingOptions ToSKSamplingOptions(SKFilterQuality filterQuality)
    {
        return filterQuality switch
        {
            SKFilterQuality.None => new CodeBrix.GraphicsCore.Skia.SKSamplingOptions(CodeBrix.GraphicsCore.Skia.SKFilterMode.Nearest),
            SKFilterQuality.Low => new CodeBrix.GraphicsCore.Skia.SKSamplingOptions(CodeBrix.GraphicsCore.Skia.SKFilterMode.Linear),
            SKFilterQuality.Medium => new CodeBrix.GraphicsCore.Skia.SKSamplingOptions(CodeBrix.GraphicsCore.Skia.SKFilterMode.Linear, CodeBrix.GraphicsCore.Skia.SKMipmapMode.Linear),
            SKFilterQuality.High => new CodeBrix.GraphicsCore.Skia.SKSamplingOptions(CodeBrix.GraphicsCore.Skia.SKCubicResampler.Mitchell),
            _ => new CodeBrix.GraphicsCore.Skia.SKSamplingOptions(CodeBrix.GraphicsCore.Skia.SKFilterMode.Nearest)
        };
    }

    /// <summary>Converts a shim <see cref="SKPaint"/> to a Skia paint.</summary>
    /// <param name="paint">The shim paint.</param>
    /// <returns>The corresponding Skia paint, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPaint ToSKPaint(SKPaint paint)
    {
        if (paint is null)
        {
            return null;
        }

        var style = ToSKPaintStyle(paint.Style);
        var strokeCap = ToSKStrokeCap(paint.StrokeCap);
        var strokeJoin = ToSKStrokeJoin(paint.StrokeJoin);
        var color = paint.Color is null
            ? CodeBrix.GraphicsCore.Skia.SKColor.Empty :
            ToSKColor(paint.Color.Value);
        var shader = ToSKShader(paint.Shader);
        var colorFilter = ToSKColorFilter(paint.ColorFilter);
        var imageFilter = ToSKImageFilter(paint.ImageFilter);
        var pathEffect = ToSKPathEffect(paint.PathEffect);
        var blendMode = ToSKBlendMode(paint.BlendMode);

        return new CodeBrix.GraphicsCore.Skia.SKPaint
        {
            Style = style,
            IsAntialias = paint.IsAntialias,
            StrokeWidth = paint.StrokeWidth,
            StrokeCap = strokeCap,
            StrokeJoin = strokeJoin,
            StrokeMiter = paint.StrokeMiter,
            Color = color,
            Shader = shader,
            ColorFilter = colorFilter,
            ImageFilter = imageFilter,
            PathEffect = pathEffect,
            BlendMode = blendMode
        };
    }

    /// <summary>Creates a Skia <see cref="CodeBrix.GraphicsCore.Skia.SKFont"/> from a shim <see cref="SKPaint"/>.</summary>
    /// <param name="paint">The shim paint containing text properties.</param>
    /// <returns>The corresponding Skia font, or a default font when <paramref name="paint"/> is <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKFont ToSKFont(SKPaint paint)
    {
        if (paint is null)
        {
            return new CodeBrix.GraphicsCore.Skia.SKFont();
        }

        var typeface = ToSKTypeface(paint.Typeface);
        var font = new CodeBrix.GraphicsCore.Skia.SKFont(typeface, paint.TextSize)
        {
            Subpixel = paint.SubpixelText,
            Edging = paint.LcdRenderText
                ? CodeBrix.GraphicsCore.Skia.SKFontEdging.SubpixelAntialias
                : CodeBrix.GraphicsCore.Skia.SKFontEdging.Antialias
        };

        ApplyTypefaceAdjustments(paint, font);
        return font;
    }

    private void ApplyTypefaceAdjustments(ShimSkia.SKPaint sourcePaint, CodeBrix.GraphicsCore.Skia.SKFont targetFont)
    {
        if (sourcePaint.Typeface is null || targetFont.Typeface is null)
        {
            return;
        }

        var desiredWeight = (int)ToSKFontStyleWeight(sourcePaint.Typeface.FontWeight);
        if (targetFont.Typeface.FontWeight < desiredWeight)
        {
            targetFont.Embolden = true;
        }
    }

    private CodeBrix.GraphicsCore.Skia.SKTextBlob GetCachedPositionedTextBlob(
        DrawTextBlobCanvasCommand command,
        CodeBrix.GraphicsCore.Skia.SKFont font)
    {
        var textBlob = command.TextBlob;
        if (textBlob?.Points is null)
        {
            return null;
        }

        var signature = new FontSignature(font);
        lock (_positionedTextCacheLock)
        {
            PositionedTextCache cached = null;
            if (_positionedTextCache.TryGetValue(command, out var existing))
            {
                if (existing.Signature.Equals(signature))
                {
                    if (existing.TextBlob.Handle != IntPtr.Zero)
                    {
                        return existing.TextBlob;
                    }

                    cached = existing;
                }
                else
                {
                    cached = existing;
                }

                _positionedTextCache.Remove(command);
            }

            var points = ToSKPoints(textBlob.Points);
            CodeBrix.GraphicsCore.Skia.SKTextBlob created;
            if (textBlob.Glyphs is { Length: > 0 })
            {
                using var builder = new CodeBrix.GraphicsCore.Skia.SKTextBlobBuilder();
                builder.AddPositionedRun(textBlob.Glyphs, font, points);
                created = builder.Build();
            }
            else if (textBlob.Text is not null)
            {
                created = CodeBrix.GraphicsCore.Skia.SKTextBlob.CreatePositioned(textBlob.Text, font, points);
            }
            else
            {
                return null;
            }

            if (created is null)
            {
                return null;
            }

            if (cached is not null && cached.TextBlob.Handle != IntPtr.Zero)
            {
                cached.TextBlob.Dispose();
            }

            _positionedTextCache.Add(command, new PositionedTextCache(signature, created));
            _positionedTextCacheRefs.Add(new WeakReference<CodeBrix.GraphicsCore.Skia.SKTextBlob>(created));
            TrimPositionedTextCacheRefsIfNeeded();
            return created;
        }
    }

    /// <summary>Converts a shim <see cref="SKClipOperation"/> to a Skia clip operation.</summary>
    /// <param name="clipOperation">The shim clip operation.</param>
    /// <returns>The corresponding Skia clip operation.</returns>
    public CodeBrix.GraphicsCore.Skia.SKClipOperation ToSKClipOperation(SKClipOperation clipOperation)
    {
        return clipOperation switch
        {
            SKClipOperation.Difference => CodeBrix.GraphicsCore.Skia.SKClipOperation.Difference,
            SKClipOperation.Intersect => CodeBrix.GraphicsCore.Skia.SKClipOperation.Intersect,
            _ => CodeBrix.GraphicsCore.Skia.SKClipOperation.Difference
        };
    }

    /// <summary>Converts a shim <see cref="SKPathFillType"/> to a Skia path fill type.</summary>
    /// <param name="pathFillType">The shim path fill type.</param>
    /// <returns>The corresponding Skia path fill type.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPathFillType ToSKPathFillType(SKPathFillType pathFillType)
    {
        return pathFillType switch
        {
            SKPathFillType.Winding => CodeBrix.GraphicsCore.Skia.SKPathFillType.Winding,
            SKPathFillType.EvenOdd => CodeBrix.GraphicsCore.Skia.SKPathFillType.EvenOdd,
            _ => CodeBrix.GraphicsCore.Skia.SKPathFillType.Winding
        };
    }

    /// <summary>Converts a Skia path fill type to a shim <see cref="SKPathFillType"/>.</summary>
    /// <param name="pathFillType">The Skia path fill type.</param>
    /// <returns>The corresponding shim path fill type.</returns>
    public SKPathFillType FromSKPathFillType(CodeBrix.GraphicsCore.Skia.SKPathFillType pathFillType)
    {
        return pathFillType switch
        {
            CodeBrix.GraphicsCore.Skia.SKPathFillType.EvenOdd => SKPathFillType.EvenOdd,
            _ => SKPathFillType.Winding
        };
    }

    /// <summary>Converts a shim <see cref="SKPathArcSize"/> to a Skia path arc size.</summary>
    /// <param name="pathArcSize">The shim path arc size.</param>
    /// <returns>The corresponding Skia path arc size.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPathArcSize ToSKPathArcSize(SKPathArcSize pathArcSize)
    {
        return pathArcSize switch
        {
            SKPathArcSize.Small => CodeBrix.GraphicsCore.Skia.SKPathArcSize.Small,
            SKPathArcSize.Large => CodeBrix.GraphicsCore.Skia.SKPathArcSize.Large,
            _ => CodeBrix.GraphicsCore.Skia.SKPathArcSize.Small
        };
    }

    /// <summary>Converts a shim <see cref="SKPathDirection"/> to a Skia path direction.</summary>
    /// <param name="pathDirection">The shim path direction.</param>
    /// <returns>The corresponding Skia path direction.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPathDirection ToSKPathDirection(SKPathDirection pathDirection)
    {
        return pathDirection switch
        {
            SKPathDirection.Clockwise => CodeBrix.GraphicsCore.Skia.SKPathDirection.Clockwise,
            SKPathDirection.CounterClockwise => CodeBrix.GraphicsCore.Skia.SKPathDirection.CounterClockwise,
            _ => CodeBrix.GraphicsCore.Skia.SKPathDirection.Clockwise
        };
    }

    /// <summary>Appends a shim path command to a Skia path.</summary>
    /// <param name="pathCommand">The shim path command.</param>
    /// <param name="skPath">The Skia path to append to.</param>
    public void ToSKPath(PathCommand pathCommand, CodeBrix.GraphicsCore.Skia.SKPathBuilder skPath)
    {
        switch (pathCommand)
        {
            case MoveToPathCommand moveToPathCommand:
                {
                    var x = moveToPathCommand.X;
                    var y = moveToPathCommand.Y;
                    skPath.MoveTo(x, y);
                    break;
                }
            case LineToPathCommand lineToPathCommand:
                {
                    var x = lineToPathCommand.X;
                    var y = lineToPathCommand.Y;
                    skPath.LineTo(x, y);
                    break;
                }
            case ArcToPathCommand arcToPathCommand:
                {
                    var rx = arcToPathCommand.Rx;
                    var ry = arcToPathCommand.Ry;
                    var xAxisRotate = arcToPathCommand.XAxisRotate;
                    var largeArc = ToSKPathArcSize(arcToPathCommand.LargeArc);
                    var sweep = ToSKPathDirection(arcToPathCommand.Sweep);
                    var x = arcToPathCommand.X;
                    var y = arcToPathCommand.Y;
                    skPath.ArcTo(rx, ry, xAxisRotate, largeArc, sweep, x, y);
                    break;
                }
            case QuadToPathCommand quadToPathCommand:
                {
                    var x0 = quadToPathCommand.X0;
                    var y0 = quadToPathCommand.Y0;
                    var x1 = quadToPathCommand.X1;
                    var y1 = quadToPathCommand.Y1;
                    skPath.QuadTo(x0, y0, x1, y1);
                    break;
                }
            case CubicToPathCommand cubicToPathCommand:
                {
                    var x0 = cubicToPathCommand.X0;
                    var y0 = cubicToPathCommand.Y0;
                    var x1 = cubicToPathCommand.X1;
                    var y1 = cubicToPathCommand.Y1;
                    var x2 = cubicToPathCommand.X2;
                    var y2 = cubicToPathCommand.Y2;
                    skPath.CubicTo(x0, y0, x1, y1, x2, y2);
                    break;
                }
            case ClosePathCommand _:
                {
                    skPath.Close();
                    break;
                }
            case AddRectPathCommand addRectPathCommand:
                {
                    var rect = ToSKRect(addRectPathCommand.Rect);
                    skPath.AddRect(rect);
                    break;
                }
            case AddRoundRectPathCommand addRoundRectPathCommand:
                {
                    var rect = ToSKRect(addRoundRectPathCommand.Rect);
                    var rx = addRoundRectPathCommand.Rx;
                    var ry = addRoundRectPathCommand.Ry;
                    skPath.AddRoundRect(rect, rx, ry);
                    break;
                }
            case AddOvalPathCommand addOvalPathCommand:
                {
                    var rect = ToSKRect(addOvalPathCommand.Rect);
                    skPath.AddOval(rect);
                    break;
                }
            case AddCirclePathCommand addCirclePathCommand:
                {
                    var x = addCirclePathCommand.X;
                    var y = addCirclePathCommand.Y;
                    var radius = addCirclePathCommand.Radius;
                    skPath.AddCircle(x, y, radius);
                    break;
                }
            case AddPolyPathCommand addPolyPathCommand:
                {
                    if (addPolyPathCommand.Points is { })
                    {
                        var points = ToSKPoints(addPolyPathCommand.Points);
                        var close = addPolyPathCommand.Close;
                        skPath.AddPoly(points, close);
                    }
                    break;
                }
        }
    }

    /// <summary>Converts a shim <see cref="SKPath"/> to a Skia path.</summary>
    /// <param name="path">The shim path.</param>
    /// <returns>The corresponding Skia path.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPath ToSKPath(SKPath path)
    {
        using var skPath = new CodeBrix.GraphicsCore.Skia.SKPathBuilder
        {
            FillType = ToSKPathFillType(path.FillType)
        };

        if (path.Commands is null)
        {
            return skPath.Snapshot();
        }

        foreach (var pathCommand in path.Commands)
        {
            ToSKPath(pathCommand, skPath);
        }

        return skPath.Snapshot();
    }

    /// <summary>Converts a Skia path to a shim <see cref="SKPath"/>.</summary>
    /// <param name="skPath">The Skia path.</param>
    /// <returns>The corresponding shim path.</returns>
    public SKPath FromSKPath(CodeBrix.GraphicsCore.Skia.SKPath skPath)
    {
        var path = new SKPath
        {
            FillType = FromSKPathFillType(skPath.FillType)
        };

        using var iter = skPath.CreateRawIterator();
        var pts = new CodeBrix.GraphicsCore.Skia.SKPoint[4];
        while (true)
        {
            var verb = iter.Next(pts);
            switch (verb)
            {
                case CodeBrix.GraphicsCore.Skia.SKPathVerb.Move:
                    path.Commands?.Add(new MoveToPathCommand(pts[0].X, pts[0].Y));
                    break;
                case CodeBrix.GraphicsCore.Skia.SKPathVerb.Line:
                    path.Commands?.Add(new LineToPathCommand(pts[1].X, pts[1].Y));
                    break;
                case CodeBrix.GraphicsCore.Skia.SKPathVerb.Quad:
                case CodeBrix.GraphicsCore.Skia.SKPathVerb.Conic:
                    path.Commands?.Add(new QuadToPathCommand(pts[1].X, pts[1].Y, pts[2].X, pts[2].Y));
                    break;
                case CodeBrix.GraphicsCore.Skia.SKPathVerb.Cubic:
                    path.Commands?.Add(new CubicToPathCommand(pts[1].X, pts[1].Y, pts[2].X, pts[2].Y, pts[3].X, pts[3].Y));
                    break;
                case CodeBrix.GraphicsCore.Skia.SKPathVerb.Close:
                    path.Commands?.Add(new ClosePathCommand());
                    break;
                case CodeBrix.GraphicsCore.Skia.SKPathVerb.Done:
                    return path;
            }
        }
    }

    /// <summary>Converts a shim <see cref="ClipPath"/> to a Skia path.</summary>
    /// <param name="clipPath">The shim clip path.</param>
    /// <returns>The corresponding Skia path, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPath ToSKPath(ClipPath clipPath)
    {
        if (clipPath?.Clips is null)
        {
            return null;
        }

        var skPathResult = default(CodeBrix.GraphicsCore.Skia.SKPath);

        foreach (var clip in clipPath.Clips)
        {
            if (clip.Path is null)
            {
                return null;
            }

            var skPath = ToSKPath(clip.Path);
            var skPathClip = ToSKPath(clip.Clip);
            if (skPathClip is { })
                skPath = skPath.Op(skPathClip, CodeBrix.GraphicsCore.Skia.SKPathOp.Intersect);

            if (clip.Transform is { })
            {
                var skMatrix = ToSKMatrix(clip.Transform.Value);
                skPath.Transform(skMatrix);
            }

            if (skPathResult is null)
            {
                skPathResult = skPath;
            }
            else
            {
                var result = skPathResult.Op(skPath, CodeBrix.GraphicsCore.Skia.SKPathOp.Union);
                skPathResult = result;
            }
        }

        if (skPathResult is { })
        {
            if (clipPath.Clip?.Clips is { })
            {
                var skPathClip = ToSKPath(clipPath.Clip);
                if (skPathClip is { })
                    skPathResult = skPathResult.Op(skPathClip, CodeBrix.GraphicsCore.Skia.SKPathOp.Intersect);
            }

            if (clipPath.Transform is { })
            {
                var skMatrix = ToSKMatrix(clipPath.Transform.Value);
                skPathResult.Transform(skMatrix);
            }
        }

        return skPathResult;
    }

    /// <summary>Converts a shim <see cref="SKPicture"/> to a Skia picture.</summary>
    /// <param name="picture">The shim picture.</param>
    /// <returns>The corresponding Skia picture, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPicture ToSKPicture(SKPicture picture)
    {
        if (picture is null)
        {
            return null;
        }

        var skRect = ToSKRect(picture.CullRect);
        using var skPictureRecorder = new CodeBrix.GraphicsCore.Skia.SKPictureRecorder();
        using var skCanvas = skPictureRecorder.BeginRecording(skRect);

        if (picture.Commands is { Count: > 0 })
        {
            Draw(picture, skCanvas);
        }
        else
        {
            PreserveCullRect(skCanvas, skRect);
        }

        return skPictureRecorder.EndRecording();
    }

    /// <summary>Converts a shim <see cref="SKPicture"/> to a wireframe Skia picture.</summary>
    /// <param name="picture">The shim picture.</param>
    /// <returns>The corresponding wireframe Skia picture, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.SKPicture ToWireframePicture(SKPicture picture)
    {
        if (picture is null)
        {
            return null;
        }

        var skRect = ToSKRect(picture.CullRect);
        using var skPictureRecorder = new CodeBrix.GraphicsCore.Skia.SKPictureRecorder();
        using var skCanvas = skPictureRecorder.BeginRecording(skRect);

        if (picture.Commands is { Count: > 0 })
        {
            Draw(picture, skCanvas, true);
        }
        else
        {
            PreserveCullRect(skCanvas, skRect);
        }

        return skPictureRecorder.EndRecording();
    }

    private static void PreserveCullRect(CodeBrix.GraphicsCore.Skia.SKCanvas skCanvas, CodeBrix.GraphicsCore.Skia.SKRect skRect)
    {
        using var paint = new CodeBrix.GraphicsCore.Skia.SKPaint
        {
            Color = new CodeBrix.GraphicsCore.Skia.SKColor(0, 0, 0, 0),
            IsAntialias = false,
            Style = CodeBrix.GraphicsCore.Skia.SKPaintStyle.Fill
        };

        skCanvas.DrawRect(skRect, paint);
    }

    /// <summary>Draws a canvas command to the specified Skia canvas.</summary>
    /// <param name="canvasCommand">The canvas command to draw.</param>
    /// <param name="skCanvas">The target Skia canvas.</param>
    /// <param name="wireframe">Whether to draw in wireframe mode.</param>
    public void Draw(CanvasCommand canvasCommand, CodeBrix.GraphicsCore.Skia.SKCanvas skCanvas, bool wireframe = false)
    {
        switch (canvasCommand)
        {
            case ClipPathCanvasCommand clipPathCanvasCommand:
                {
                    if (clipPathCanvasCommand.ClipPath is { })
                    {
                        var path = ToSKPath(clipPathCanvasCommand.ClipPath);
                        var operation = ToSKClipOperation(clipPathCanvasCommand.Operation);
                        var antialias = clipPathCanvasCommand.Antialias;
                        skCanvas.ClipPath(path, operation, antialias);
                    }
                    break;
                }
            case ClipRectCanvasCommand clipRectCanvasCommand:
                {
                    var rect = ToSKRect(clipRectCanvasCommand.Rect);
                    var operation = ToSKClipOperation(clipRectCanvasCommand.Operation);
                    var antialias = clipRectCanvasCommand.Antialias;
                    skCanvas.ClipRect(rect, operation, antialias);
                    break;
                }
            case SaveCanvasCommand _:
                {
                    skCanvas.Save();
                    break;
                }
            case RestoreCanvasCommand _:
                {
                    skCanvas.Restore();
                    break;
                }
            case SetMatrixCanvasCommand setMatrixCanvasCommand:
                {
                    var matrix = ToSKMatrix(setMatrixCanvasCommand.DeltaMatrix);
                    skCanvas.Concat(in matrix);
                    break;
                }
            case SaveLayerCanvasCommand saveLayerCanvasCommand:
                {
                    if (saveLayerCanvasCommand.Paint is { })
                    {
                        var paint = wireframe
                            ? ToWireframePaint(saveLayerCanvasCommand.Paint)
                            : ToSKPaint(saveLayerCanvasCommand.Paint);
                        skCanvas.SaveLayer(paint);
                    }
                    else
                    {
                        skCanvas.SaveLayer();
                    }
                    break;
                }
            case DrawImageCanvasCommand drawImageCanvasCommand:
                {
                    if (drawImageCanvasCommand.Image is { })
                    {
                        if (wireframe)
                        {
                            using var rectPathBuilder = new CodeBrix.GraphicsCore.Skia.SKPathBuilder();
                            rectPathBuilder.AddRect(ToSKRect(drawImageCanvasCommand.Dest));
                            using var rectPath = rectPathBuilder.Snapshot();
                            skCanvas.DrawPath(rectPath, ToWireframePaint(null));
                        }
                        else
                        {
                            var image = ToSKImage(drawImageCanvasCommand.Image);
                            var source = ToSKRect(drawImageCanvasCommand.Source);
                            var dest = ToSKRect(drawImageCanvasCommand.Dest);
                            var paint = ToSKPaint(drawImageCanvasCommand.Paint);
                            var sampling = ToSKSamplingOptions(drawImageCanvasCommand.Paint?.FilterQuality ?? SKFilterQuality.None);
                            skCanvas.DrawImage(image, source, dest, sampling, paint);
                        }
                    }
                    break;
                }
            case DrawPictureCanvasCommand drawPictureCanvasCommand:
                {
                    if (drawPictureCanvasCommand.Picture is { } picture)
                    {
                        if (!wireframe && TryGetCachedPicture(picture, out var cachedPicture))
                        {
                            skCanvas.DrawPicture(cachedPicture);
                        }
                        else
                        {
                            Draw(picture, skCanvas, wireframe);
                        }
                    }
                    break;
                }
            case DrawPathCanvasCommand drawPathCanvasCommand:
                {
                    if (drawPathCanvasCommand.Path is { } && drawPathCanvasCommand.Paint is { })
                    {
                        var path = ToSKPath(drawPathCanvasCommand.Path);
                        var paint = wireframe
                            ? ToWireframePaint(drawPathCanvasCommand.Paint)
                            : ToSKPaint(drawPathCanvasCommand.Paint);
                        skCanvas.DrawPath(path, paint);
                    }
                    break;
                }
            case DrawTextBlobCanvasCommand drawPositionedTextCanvasCommand:
                {
                    if (drawPositionedTextCanvasCommand.TextBlob?.Points is { } && drawPositionedTextCanvasCommand.Paint is { })
                    {
                        var sourcePaint = drawPositionedTextCanvasCommand.Paint;
                        var paint = wireframe
                            ? ToWireframePaint(sourcePaint)
                            : ToSKPaint(sourcePaint);
                        if (paint is null)
                        {
                            break;
                        }

                        using var font = ToSKFont(sourcePaint);
                        var textBlob = GetCachedPositionedTextBlob(drawPositionedTextCanvasCommand, font);
                        if (textBlob is not null)
                        {
                            skCanvas.DrawText(textBlob, 0, 0, paint);
                        }
                    }
                    break;
                }
            case DrawTextCanvasCommand drawTextCanvasCommand:
                {
                    if (drawTextCanvasCommand.Paint is { })
                    {
                        var text = drawTextCanvasCommand.Text;
                        var x = drawTextCanvasCommand.X;
                        var y = drawTextCanvasCommand.Y;
                        var paint = wireframe
                            ? ToWireframePaint(drawTextCanvasCommand.Paint)
                            : ToSKPaint(drawTextCanvasCommand.Paint);
                        if (paint is null)
                        {
                            break;
                        }

                        using var font = ToSKFont(drawTextCanvasCommand.Paint);
                        var textAlign = ToSKTextAlign(drawTextCanvasCommand.Paint.TextAlign);
                        if (!TryDrawShapedText(skCanvas, text, x, y, paint, font, textAlign))
                        {
                            skCanvas.DrawText(text, x, y, textAlign, font, paint);
                        }
                    }
                    break;
                }
            case DrawTextOnPathCanvasCommand drawTextOnPathCanvasCommand:
                {
                    if (drawTextOnPathCanvasCommand.Path is { } && drawTextOnPathCanvasCommand.Paint is { })
                    {
                        var text = drawTextOnPathCanvasCommand.Text;
                        var path = ToSKPath(drawTextOnPathCanvasCommand.Path);
                        var hOffset = drawTextOnPathCanvasCommand.HOffset;
                        var vOffset = drawTextOnPathCanvasCommand.VOffset;
                        var paint = wireframe
                            ? ToWireframePaint(drawTextOnPathCanvasCommand.Paint)
                            : ToSKPaint(drawTextOnPathCanvasCommand.Paint);
                        using var font = ToSKFont(drawTextOnPathCanvasCommand.Paint);
                        var textAlign = ToSKTextAlign(drawTextOnPathCanvasCommand.Paint.TextAlign);
                        skCanvas.DrawTextOnPath(text, path, hOffset, vOffset, textAlign, font, paint);
                    }
                    break;
                }
        }
    }

    /// <summary>Draws a shim picture to the specified Skia canvas.</summary>
    /// <param name="picture">The shim picture to draw.</param>
    /// <param name="skCanvas">The target Skia canvas.</param>
    /// <param name="wireframe">Whether to draw in wireframe mode.</param>
    public void Draw(SKPicture picture, CodeBrix.GraphicsCore.Skia.SKCanvas skCanvas, bool wireframe = false)
    {
        if (picture.Commands is null)
        {
            return;
        }

        foreach (var canvasCommand in picture.Commands)
        {
            Draw(canvasCommand, skCanvas, wireframe);
        }
    }

    private CodeBrix.GraphicsCore.Skia.SKPaint ToWireframePaint(SKPaint paint)
    {
        var strokeCap = paint is null ? CodeBrix.GraphicsCore.Skia.SKStrokeCap.Butt : ToSKStrokeCap(paint.StrokeCap);
        var strokeJoin = paint is null ? CodeBrix.GraphicsCore.Skia.SKStrokeJoin.Miter : ToSKStrokeJoin(paint.StrokeJoin);
        var colorFilter = paint is null ? null : ToSKColorFilter(paint.ColorFilter);
        var imageFilter = paint is null ? null : ToSKImageFilter(paint.ImageFilter);
        var pathEffect = paint is null ? null : ToSKPathEffect(paint.PathEffect);
        var blendMode = paint is null ? CodeBrix.GraphicsCore.Skia.SKBlendMode.SrcOver : ToSKBlendMode(paint.BlendMode);

        return new CodeBrix.GraphicsCore.Skia.SKPaint
        {
            Style = CodeBrix.GraphicsCore.Skia.SKPaintStyle.Stroke,
            IsAntialias = paint?.IsAntialias ?? false,
            StrokeWidth = 0,
            StrokeCap = strokeCap,
            StrokeJoin = strokeJoin,
            StrokeMiter = paint?.StrokeMiter ?? 4,
            Color = new CodeBrix.GraphicsCore.Skia.SKColor(128, 128, 128, 255),
            ColorFilter = colorFilter,
            ImageFilter = imageFilter,
            PathEffect = pathEffect,
            BlendMode = blendMode
        };
    }

    /// <summary>Draws a shim picture in wireframe mode to the specified Skia canvas.</summary>
    /// <param name="picture">The shim picture to draw.</param>
    /// <param name="skCanvas">The target Skia canvas.</param>
    public void DrawWireframe(SKPicture picture, CodeBrix.GraphicsCore.Skia.SKCanvas skCanvas)
    {
        Draw(picture, skCanvas, true);
    }
}
