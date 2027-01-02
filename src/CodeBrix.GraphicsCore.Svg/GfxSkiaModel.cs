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
public partial class GfxSkiaModel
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
    public GfxSvgSettings Settings { get; }

    /// <summary>Initializes a new instance of the <see cref="GfxSkiaModel"/> class.</summary>
    /// <param name="settings">The SVG rendering settings.</param>
    public GfxSkiaModel(GfxSvgSettings settings)
    {
        Settings = settings;
        RegisteredFonts = new RegisteredFonts(settings);
    }

    internal RegisteredFonts RegisteredFonts { get; }

    /// <summary>Converts a shim <see cref="GfxPoint"/> to a Skia point.</summary>
    /// <param name="point">The shim point.</param>
    /// <returns>The corresponding Skia point.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPoint ToGfxPoint(GfxPoint point)
    {
        return new(point.X, point.Y);
    }

    /// <summary>Converts a shim <see cref="GfxPoint3"/> to a Skia 3D point.</summary>
    /// <param name="point3">The shim 3D point.</param>
    /// <returns>The corresponding Skia 3D point.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPoint3 ToGfxPoint3(GfxPoint3 point3)
    {
        return new(point3.X, point3.Y, point3.Z);
    }

    /// <summary>Converts a list of shim points to an array of Skia points.</summary>
    /// <param name="points">The shim points.</param>
    /// <returns>An array of corresponding Skia points.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPoint[] ToGfxPoints(IList<GfxPoint> points)
    {
        var skPoints = new CodeBrix.GraphicsCore.Skia.GfxPoint[points.Count];

        for (var i = 0; i < points.Count; i++)
        {
            skPoints[i] = ToGfxPoint(points[i]);
        }

        return skPoints;
    }

    /// <summary>Converts a shim <see cref="GfxPointI"/> to a Skia integer point.</summary>
    /// <param name="pointI">The shim integer point.</param>
    /// <returns>The corresponding Skia integer point.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPointI ToGfxPointI(GfxPointI pointI)
    {
        return new(pointI.X, pointI.Y);
    }

    /// <summary>Converts a shim <see cref="GfxSize"/> to a Skia size.</summary>
    /// <param name="size">The shim size.</param>
    /// <returns>The corresponding Skia size.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxSize ToGfxSize(GfxSize size)
    {
        return new(size.Width, size.Height);
    }

    /// <summary>Converts a shim <see cref="GfxSizeI"/> to a Skia integer size.</summary>
    /// <param name="sizeI">The shim integer size.</param>
    /// <returns>The corresponding Skia integer size.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxSizeI ToGfxSizeI(GfxSizeI sizeI)
    {
        return new(sizeI.Width, sizeI.Height);
    }

    /// <summary>Converts a shim <see cref="GfxRect"/> to a Skia rectangle.</summary>
    /// <param name="rect">The shim rectangle.</param>
    /// <returns>The corresponding Skia rectangle.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxRect ToGfxRect(GfxRect rect)
    {
        return new(rect.Left, rect.Top, rect.Right, rect.Bottom);
    }

    /// <summary>Converts a shim <see cref="GfxMatrix"/> to a Skia matrix.</summary>
    /// <param name="matrix">The shim matrix.</param>
    /// <returns>The corresponding Skia matrix.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxMatrix ToGfxMatrix(GfxMatrix matrix)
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

    /// <summary>Converts a shim <see cref="GfxImage"/> to a Skia image.</summary>
    /// <param name="image">The shim image.</param>
    /// <returns>The corresponding Skia image.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxImage ToGfxImage(GfxImage image)
    {
        return CodeBrix.GraphicsCore.Skia.GfxImage.FromEncodedData(image.Data);
    }

    /// <summary>Converts a shim <see cref="GfxPaintStyle"/> to a Skia paint style.</summary>
    /// <param name="paintStyle">The shim paint style.</param>
    /// <returns>The corresponding Skia paint style.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPaintStyle ToGfxPaintStyle(GfxPaintStyle paintStyle)
    {
        return paintStyle switch
        {
            GfxPaintStyle.Fill => CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Fill,
            GfxPaintStyle.Stroke => CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Stroke,
            GfxPaintStyle.StrokeAndFill => CodeBrix.GraphicsCore.Skia.GfxPaintStyle.StrokeAndFill,
            _ => CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Fill
        };
    }

    /// <summary>Converts a shim <see cref="GfxStrokeCap"/> to a Skia stroke cap.</summary>
    /// <param name="strokeCap">The shim stroke cap.</param>
    /// <returns>The corresponding Skia stroke cap.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxStrokeCap ToGfxStrokeCap(GfxStrokeCap strokeCap)
    {
        return strokeCap switch
        {
            GfxStrokeCap.Butt => CodeBrix.GraphicsCore.Skia.GfxStrokeCap.Butt,
            GfxStrokeCap.Round => CodeBrix.GraphicsCore.Skia.GfxStrokeCap.Round,
            GfxStrokeCap.Square => CodeBrix.GraphicsCore.Skia.GfxStrokeCap.Square,
            _ => CodeBrix.GraphicsCore.Skia.GfxStrokeCap.Butt
        };
    }

    /// <summary>Converts a shim <see cref="GfxStrokeJoin"/> to a Skia stroke join.</summary>
    /// <param name="strokeJoin">The shim stroke join.</param>
    /// <returns>The corresponding Skia stroke join.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxStrokeJoin ToGfxStrokeJoin(GfxStrokeJoin strokeJoin)
    {
        return strokeJoin switch
        {
            GfxStrokeJoin.Miter => CodeBrix.GraphicsCore.Skia.GfxStrokeJoin.Miter,
            GfxStrokeJoin.Round => CodeBrix.GraphicsCore.Skia.GfxStrokeJoin.Round,
            GfxStrokeJoin.Bevel => CodeBrix.GraphicsCore.Skia.GfxStrokeJoin.Bevel,
            _ => CodeBrix.GraphicsCore.Skia.GfxStrokeJoin.Miter
        };
    }

    /// <summary>Converts a shim <see cref="GfxTextAlign"/> to a Skia text alignment.</summary>
    /// <param name="textAlign">The shim text alignment.</param>
    /// <returns>The corresponding Skia text alignment.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxTextAlign ToGfxTextAlign(GfxTextAlign textAlign)
    {
        return textAlign switch
        {
            GfxTextAlign.Left => CodeBrix.GraphicsCore.Skia.GfxTextAlign.Left,
            GfxTextAlign.Center => CodeBrix.GraphicsCore.Skia.GfxTextAlign.Center,
            GfxTextAlign.Right => CodeBrix.GraphicsCore.Skia.GfxTextAlign.Right,
            _ => CodeBrix.GraphicsCore.Skia.GfxTextAlign.Left
        };
    }

    /// <summary>Converts a shim <see cref="GfxTextEncoding"/> to a Skia text encoding.</summary>
    /// <param name="textEncoding">The shim text encoding.</param>
    /// <returns>The corresponding Skia text encoding.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxTextEncoding ToGfxTextEncoding(GfxTextEncoding textEncoding)
    {
        return textEncoding switch
        {
            GfxTextEncoding.Utf8 => CodeBrix.GraphicsCore.Skia.GfxTextEncoding.Utf8,
            GfxTextEncoding.Utf16 => CodeBrix.GraphicsCore.Skia.GfxTextEncoding.Utf16,
            GfxTextEncoding.Utf32 => CodeBrix.GraphicsCore.Skia.GfxTextEncoding.Utf32,
            GfxTextEncoding.GlyphId => CodeBrix.GraphicsCore.Skia.GfxTextEncoding.GlyphId,
            _ => CodeBrix.GraphicsCore.Skia.GfxTextEncoding.Utf8
        };
    }

    /// <summary>Converts a shim <see cref="GfxFontStyleWeight"/> to a Skia font style weight.</summary>
    /// <param name="fontStyleWeight">The shim font style weight.</param>
    /// <returns>The corresponding Skia font style weight.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight ToGfxFontStyleWeight(GfxFontStyleWeight fontStyleWeight)
    {
        return fontStyleWeight switch
        {
            GfxFontStyleWeight.Invisible => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.Invisible,
            GfxFontStyleWeight.Thin => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.Thin,
            GfxFontStyleWeight.ExtraLight => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.ExtraLight,
            GfxFontStyleWeight.Light => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.Light,
            GfxFontStyleWeight.Normal => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.Normal,
            GfxFontStyleWeight.Medium => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.Medium,
            GfxFontStyleWeight.SemiBold => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.SemiBold,
            GfxFontStyleWeight.Bold => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.Bold,
            GfxFontStyleWeight.ExtraBold => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.ExtraBold,
            GfxFontStyleWeight.Black => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.Black,
            GfxFontStyleWeight.ExtraBlack => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.ExtraBlack,
            _ => CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight.Invisible
        };
    }

    /// <summary>Converts a shim <see cref="GfxFontStyleWidth"/> to a Skia font style width.</summary>
    /// <param name="fontStyleWidth">The shim font style width.</param>
    /// <returns>The corresponding Skia font style width.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth ToGfxFontStyleWidth(GfxFontStyleWidth fontStyleWidth)
    {
        return fontStyleWidth switch
        {
            GfxFontStyleWidth.UltraCondensed => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.UltraCondensed,
            GfxFontStyleWidth.ExtraCondensed => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.ExtraCondensed,
            GfxFontStyleWidth.Condensed => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.Condensed,
            GfxFontStyleWidth.SemiCondensed => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.SemiCondensed,
            GfxFontStyleWidth.Normal => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.Normal,
            GfxFontStyleWidth.SemiExpanded => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.SemiExpanded,
            GfxFontStyleWidth.Expanded => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.Expanded,
            GfxFontStyleWidth.ExtraExpanded => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.ExtraExpanded,
            GfxFontStyleWidth.UltraExpanded => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.UltraExpanded,
            _ => CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth.UltraCondensed
        };
    }

    /// <summary>Converts a shim <see cref="GfxFontStyleSlant"/> to a Skia font style slant.</summary>
    /// <param name="fontStyleSlant">The shim font style slant.</param>
    /// <returns>The corresponding Skia font style slant.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant ToGfxFontStyleSlant(GfxFontStyleSlant fontStyleSlant)
    {
        return fontStyleSlant switch
        {
            GfxFontStyleSlant.Upright => CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant.Upright,
            GfxFontStyleSlant.Italic => CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant.Italic,
            GfxFontStyleSlant.Oblique => CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant.Oblique,
            _ => CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant.Upright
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
        var hash = ComputeTypefaceProviderHash(Settings);
        if (!ReferenceEquals(providers, _providerStateList) || hash != _providerStateHash)
        {
            _providerStateList = providers;
            _providerStateHash = hash;
            _typefaceCache.Clear();
            _resolvedTypefaceCache.Clear();
            RegisteredFonts.Clear();
            ClearPositionedTextCache();
        }
    }

    internal static int ComputeTypefaceProviderHash(GfxSvgSettings settings)
    {
        unchecked
        {
            var providers = settings.TypefaceProviders;
            var hash = settings.EnableSystemFonts ? 18 : 17;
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
                    hash = (hash * 397) ^ (custom.FamilyName?.GetHashCode() ?? 0);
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

    private CodeBrix.GraphicsCore.Skia.GfxTypeface ResolveTypeface(string candidate, CodeBrix.GraphicsCore.Skia.GfxFontStyle style)
    {
        if (string.IsNullOrEmpty(candidate))
        {
            return null;
        }

        var cacheKey = new TypefaceKey(
            candidate,
            (CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight)style.Weight,
            (CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth)style.Width,
            (CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant)style.Slant);
        if (_resolvedTypefaceCache.TryGetValue(cacheKey, out var cached))
        {
            if (cached is not null && cached.Handle != IntPtr.Zero)
            {
                return cached;
            }

            _resolvedTypefaceCache.TryRemove(cacheKey, out _);
        }

        var fontManager = CodeBrix.GraphicsCore.Skia.GfxFontManager.Default;
        var resolved = default(CodeBrix.GraphicsCore.Skia.GfxTypeface);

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
            var requested = CodeBrix.GraphicsCore.Skia.GfxTypeface.FromFamilyName(candidate, style.Weight, style.Width, style.Slant);
            if (requested is { } && requested.Handle != IntPtr.Zero &&
                ((IsGenericFontFamilyName(candidate) && !IsDefaultFontInsteadOfGenericFamily(requested)) ||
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

    /// <summary>Converts a shim <see cref="GfxTypeface"/> to a Skia typeface.</summary>
    /// <param name="typeface">The shim typeface.</param>
    /// <returns>The corresponding Skia typeface.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxTypeface ToGfxTypeface(GfxTypeface typeface)
    {
        var fontFamily = typeface?.FamilyName;
        var fontWeight = ToGfxFontStyleWeight(typeface?.FontWeight ?? GfxFontStyleWeight.Normal);
        var fontWidth = ToGfxFontStyleWidth(typeface?.FontWidth ?? GfxFontStyleWidth.Normal);
        var fontStyle = ToGfxFontStyleSlant(typeface?.FontSlant ?? GfxFontStyleSlant.Upright);
        var style = new CodeBrix.GraphicsCore.Skia.GfxFontStyle(fontWeight, fontWidth, fontStyle);
        var exactWeight = (CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight)(typeface?.FontWeight ?? GfxFontStyleWeight.Normal);
        var cacheKey = new TypefaceKey(fontFamily, exactWeight, fontWidth, fontStyle);

        EnsureTypefaceProviderCaches();

        if (_typefaceCache.TryGetValue(cacheKey, out var cached))
        {
            if (cached is not null && cached.Handle != IntPtr.Zero)
            {
                return cached;
            }

            _typefaceCache.TryRemove(cacheKey, out _);
        }

        var hasRegisteredFonts = RegisteredFonts.Any;
        if (RegisteredFonts.AreTheOnlyFonts)
        {
            //was previously: a registered font counted only in exactly the style asked for, and the system had the rest
            var registered = RegisteredFonts.Find(fontFamily, exactWeight, fontWidth, fontStyle);
            _typefaceCache.TryAdd(cacheKey, registered);
            TrimTypefaceCachesIfNeeded();
            return registered;
        }

        const bool browserCompatibleFontFallback = true;
        foreach (var candidate in EnumerateFontFamilyCandidates(fontFamily, browserCompatibleFontFallback))
        {
            if (hasRegisteredFonts && RegisteredFonts.FindInFamily(candidate, exactWeight, fontWidth, fontStyle) is { } registered)
            {
                _typefaceCache.TryAdd(cacheKey, registered);
                TrimTypefaceCachesIfNeeded();
                return registered;
            }

            if (Settings.TypefaceProviders is { } && Settings.TypefaceProviders.Count > 0)
            {
                foreach (var typefaceProvider in Settings.TypefaceProviders)
                {
                    var providerTypeface = typefaceProvider.FromFamilyName(candidate, fontWeight, fontWidth, fontStyle);
                    if (providerTypeface is { } && providerTypeface.Handle != IntPtr.Zero)
                    {
                        providerTypeface = RegisteredFonts.InsteadOf(providerTypeface, exactWeight, fontWidth, fontStyle);
                        _typefaceCache.TryAdd(cacheKey, providerTypeface);
                        TrimTypefaceCachesIfNeeded();
                        return providerTypeface;
                    }
                }
            }

            var resolved = ResolveTypeface(candidate, style);
            if (resolved is { } && resolved.Handle != IntPtr.Zero)
            {
                resolved = RegisteredFonts.InsteadOf(resolved, exactWeight, fontWidth, fontStyle);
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
                            providerTypeface = RegisteredFonts.InsteadOf(providerTypeface, exactWeight, fontWidth, fontStyle);
                            _typefaceCache.TryAdd(cacheKey, providerTypeface);
                            TrimTypefaceCachesIfNeeded();
                            return providerTypeface;
                        }
                    }
                }

                var resolved = ResolveTypeface(candidate, style);
                if (resolved is { } && resolved.Handle != IntPtr.Zero)
                {
                    resolved = RegisteredFonts.InsteadOf(resolved, exactWeight, fontWidth, fontStyle);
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
                var providerTypeface = typefaceProvider.FromFamilyName(CodeBrix.GraphicsCore.Skia.GfxTypeface.Default.FamilyName, fontWeight, fontWidth, fontStyle);
                if (providerTypeface is { } && providerTypeface.Handle != IntPtr.Zero)
                {
                    providerTypeface = RegisteredFonts.InsteadOf(providerTypeface, exactWeight, fontWidth, fontStyle);
                    _typefaceCache.TryAdd(cacheKey, providerTypeface);
                    TrimTypefaceCachesIfNeeded();
                    return providerTypeface;
                }
            }
        }

        var defaultTypeface = CodeBrix.GraphicsCore.Skia.GfxTypeface.FromFamilyName(null, fontWeight, fontWidth, fontStyle);
        if (defaultTypeface is { } && defaultTypeface.Handle == IntPtr.Zero)
        {
            defaultTypeface = null;
        }

        var fallback = RegisteredFonts.InsteadOf(defaultTypeface ?? CodeBrix.GraphicsCore.Skia.GfxTypeface.Default, exactWeight, fontWidth, fontStyle);
        _typefaceCache.TryAdd(cacheKey, fallback);
        TrimTypefaceCachesIfNeeded();
        return fallback;
    }

    // The font managers of Windows and macOS do not know the generic names of CSS and answer with their default font
    // (the font of the user interface on Windows, Helvetica on macOS), which is neither a serif nor a monospace font.
    // The families that stand for the generic name are asked next (EnumerateFontFamilyCandidates), as
    // GfxSkiaSvgAssetLoader.MatchCharacter asks them for the text itself, so that both give the same font. Not on Linux
    // and Android: their font managers know the generic names.
    //was previously: the default font was taken for a generic name, so "serif" was Segoe UI (Helvetica on macOS) here
    // and Times New Roman (Times) for the letters, and a font registered for the one was not found for the other. On
    // macOS, which was left out at first, underlines and baselines were those of Helvetica
    private static bool IsDefaultFontInsteadOfGenericFamily(CodeBrix.GraphicsCore.Skia.GfxTypeface typeface)
    {
        return (OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()) &&
               string.Equals(typeface.FamilyName, CodeBrix.GraphicsCore.Skia.GfxTypeface.Default.FamilyName, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsGenericFontFamilyName(string candidate)
    {
        return candidate.Equals("serif", StringComparison.OrdinalIgnoreCase) ||
               candidate.Equals("sans-serif", StringComparison.OrdinalIgnoreCase) ||
               candidate.Equals("monospace", StringComparison.OrdinalIgnoreCase) ||
               candidate.Equals("cursive", StringComparison.OrdinalIgnoreCase) ||
               candidate.Equals("fantasy", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Converts a shim <see cref="GfxColor"/> to a Skia color.</summary>
    /// <param name="color">The shim color.</param>
    /// <returns>The corresponding Skia color.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxColor ToGfxColor(GfxColor color)
    {
        return new(color.Red, color.Green, color.Blue, color.Alpha);
    }

    /// <summary>Converts an array of shim colors to an array of Skia colors.</summary>
    /// <param name="colors">The shim colors.</param>
    /// <returns>An array of corresponding Skia colors.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxColor[] ToGfxColors(GfxColor[] colors)
    {
        var skColors = new CodeBrix.GraphicsCore.Skia.GfxColor[colors.Length];

        for (var i = 0; i < colors.Length; i++)
        {
            skColors[i] = ToGfxColor(colors[i]);
        }

        return skColors;
    }

    /// <summary>Converts a shim <see cref="GfxColorF"/> to a Skia color.</summary>
    /// <param name="color">The shim floating-point color.</param>
    /// <returns>The corresponding Skia color.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxColorF ToGfxColor(GfxColorF color)
    {
        return new(color.Red, color.Green, color.Blue, color.Alpha);
    }

    /// <summary>Converts an array of shim floating-point colors to an array of Skia colors.</summary>
    /// <param name="colors">The shim floating-point colors.</param>
    /// <returns>An array of corresponding Skia colors.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxColorF[] ToGfxColors(GfxColorF[] colors)
    {
        var skColors = new CodeBrix.GraphicsCore.Skia.GfxColorF[colors.Length];

        for (var i = 0; i < colors.Length; i++)
        {
            skColors[i] = ToGfxColor(colors[i]);
        }

        return skColors;
    }

    /// <summary>Converts a shim <see cref="GfxShaderTileMode"/> to a Skia shader tile mode.</summary>
    /// <param name="shaderTileMode">The shim shader tile mode.</param>
    /// <returns>The corresponding Skia shader tile mode.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxShaderTileMode ToGfxShaderTileMode(GfxShaderTileMode shaderTileMode)
    {
        return shaderTileMode switch
        {
            GfxShaderTileMode.Clamp => CodeBrix.GraphicsCore.Skia.GfxShaderTileMode.Clamp,
            GfxShaderTileMode.Repeat => CodeBrix.GraphicsCore.Skia.GfxShaderTileMode.Repeat,
            GfxShaderTileMode.Mirror => CodeBrix.GraphicsCore.Skia.GfxShaderTileMode.Mirror,
            GfxShaderTileMode.Decal => CodeBrix.GraphicsCore.Skia.GfxShaderTileMode.Decal,
            _ => CodeBrix.GraphicsCore.Skia.GfxShaderTileMode.Clamp
        };
    }

    /// <summary>Converts a shim <see cref="GfxShader"/> to a Skia shader.</summary>
    /// <param name="shader">The shim shader.</param>
    /// <returns>The corresponding Skia shader, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxShader ToGfxShader(GfxShader shader)
    {
        switch (shader)
        {
            case ColorShader colorShader:
                {
                    return CodeBrix.GraphicsCore.Skia.GfxShader.CreateColor(
                        ToGfxColor(colorShader.Color),
                        colorShader.ColorSpace == GfxColorSpace.Srgb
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
                        return CodeBrix.GraphicsCore.Skia.GfxShader.CreateLinearGradient(
                            ToGfxPoint(linearGradientShader.Start),
                            ToGfxPoint(linearGradientShader.End),
                            ToGfxColors(linearGradientShader.Colors),
                            linearGradientShader.ColorSpace == GfxColorSpace.Srgb
                                ? Settings.Srgb
                                : Settings.SrgbLinear,
                            linearGradientShader.ColorPos,
                            ToGfxShaderTileMode(linearGradientShader.Mode),
                            ToGfxMatrix(linearGradientShader.LocalMatrix.Value));
                    }

                    return CodeBrix.GraphicsCore.Skia.GfxShader.CreateLinearGradient(
                        ToGfxPoint(linearGradientShader.Start),
                        ToGfxPoint(linearGradientShader.End),
                        ToGfxColors(linearGradientShader.Colors),
                        linearGradientShader.ColorSpace == GfxColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        linearGradientShader.ColorPos,
                        ToGfxShaderTileMode(linearGradientShader.Mode));
                }
            case RadialGradientShader radialGradientShader:
                {
                    if (radialGradientShader.Colors is null || radialGradientShader.ColorPos is null)
                    {
                        return null;
                    }

                    if (radialGradientShader.LocalMatrix is { })
                    {
                        return CodeBrix.GraphicsCore.Skia.GfxShader.CreateRadialGradient(
                            ToGfxPoint(radialGradientShader.Center),
                            radialGradientShader.Radius,
                            ToGfxColors(radialGradientShader.Colors),
                            radialGradientShader.ColorSpace == GfxColorSpace.Srgb
                                ? Settings.Srgb
                                : Settings.SrgbLinear,
                            radialGradientShader.ColorPos,
                            ToGfxShaderTileMode(radialGradientShader.Mode),
                            ToGfxMatrix(radialGradientShader.LocalMatrix.Value));
                    }

                    return CodeBrix.GraphicsCore.Skia.GfxShader.CreateRadialGradient(
                        ToGfxPoint(radialGradientShader.Center),
                        radialGradientShader.Radius,
                        ToGfxColors(radialGradientShader.Colors),
                        radialGradientShader.ColorSpace == GfxColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        radialGradientShader.ColorPos,
                        ToGfxShaderTileMode(radialGradientShader.Mode));
                }
            case TwoPointConicalGradientShader twoPointConicalGradientShader:
                {
                    if (twoPointConicalGradientShader.Colors is null || twoPointConicalGradientShader.ColorPos is null)
                    {
                        return null;
                    }

                    if (twoPointConicalGradientShader.LocalMatrix is { })
                    {
                        return CodeBrix.GraphicsCore.Skia.GfxShader.CreateTwoPointConicalGradient(
                            ToGfxPoint(twoPointConicalGradientShader.Start),
                            twoPointConicalGradientShader.StartRadius,
                            ToGfxPoint(twoPointConicalGradientShader.End),
                            twoPointConicalGradientShader.EndRadius,
                            ToGfxColors(twoPointConicalGradientShader.Colors),
                            twoPointConicalGradientShader.ColorSpace == GfxColorSpace.Srgb
                                ? Settings.Srgb
                                : Settings.SrgbLinear,
                            twoPointConicalGradientShader.ColorPos,
                            ToGfxShaderTileMode(twoPointConicalGradientShader.Mode),
                            ToGfxMatrix(twoPointConicalGradientShader.LocalMatrix.Value));
                    }

                    return CodeBrix.GraphicsCore.Skia.GfxShader.CreateTwoPointConicalGradient(
                        ToGfxPoint(twoPointConicalGradientShader.Start),
                        twoPointConicalGradientShader.StartRadius,
                        ToGfxPoint(twoPointConicalGradientShader.End),
                        twoPointConicalGradientShader.EndRadius,
                        ToGfxColors(twoPointConicalGradientShader.Colors),
                        twoPointConicalGradientShader.ColorSpace == GfxColorSpace.Srgb
                            ? Settings.Srgb
                            : Settings.SrgbLinear,
                        twoPointConicalGradientShader.ColorPos,
                        ToGfxShaderTileMode(twoPointConicalGradientShader.Mode));
                }
            case PictureShader pictureShader:
                {
                    if (pictureShader.Src is null || ToGfxPicture(pictureShader.Src) is not { } picture)
                    {
                        return null; //was previously: a picture without content went on to Skia, which threw
                    }

                    // Null when Skia can make no shader, for example of a tile of infinite size.
                    //was previously: GfxShader.CreatePicture, which throws then
                    return picture.ToShader(
                        CodeBrix.GraphicsCore.Skia.GfxShaderTileMode.Repeat,
                        CodeBrix.GraphicsCore.Skia.GfxShaderTileMode.Repeat,
                        ToGfxMatrix(pictureShader.LocalMatrix),
                        ToGfxRect(pictureShader.Tile));
                }
            case PerlinNoiseFractalNoiseShader perlinNoiseFractalNoiseShader:
                {
                    return CodeBrix.GraphicsCore.Skia.GfxShader.CreatePerlinNoiseFractalNoise(
                        perlinNoiseFractalNoiseShader.BaseFrequencyX,
                        perlinNoiseFractalNoiseShader.BaseFrequencyY,
                        perlinNoiseFractalNoiseShader.NumOctaves,
                        perlinNoiseFractalNoiseShader.Seed,
                        ToGfxPointI(perlinNoiseFractalNoiseShader.TileSize));
                }
            case PerlinNoiseTurbulenceShader perlinNoiseTurbulenceShader:
                {
                    return CodeBrix.GraphicsCore.Skia.GfxShader.CreatePerlinNoiseTurbulence(
                        perlinNoiseTurbulenceShader.BaseFrequencyX,
                        perlinNoiseTurbulenceShader.BaseFrequencyY,
                        perlinNoiseTurbulenceShader.NumOctaves,
                        perlinNoiseTurbulenceShader.Seed,
                        ToGfxPointI(perlinNoiseTurbulenceShader.TileSize));
                }
            default:
                return null;
        }
    }

    /// <summary>Converts a shim <see cref="GfxColorFilter"/> to a Skia color filter.</summary>
    /// <param name="colorFilter">The shim color filter.</param>
    /// <returns>The corresponding Skia color filter, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxColorFilter ToGfxColorFilter(GfxColorFilter colorFilter)
    {
        switch (colorFilter)
        {
            case BlendModeColorFilter blendModeColorFilter:
                {
                    return CodeBrix.GraphicsCore.Skia.GfxColorFilter.CreateBlendMode(
                        ToGfxColor(blendModeColorFilter.Color),
                        ToGfxBlendMode(blendModeColorFilter.Mode));
                }
            case ColorMatrixColorFilter colorMatrixColorFilter:
                {
                    if (colorMatrixColorFilter.Matrix is null)
                    {
                        return null;
                    }
                    return CodeBrix.GraphicsCore.Skia.GfxColorFilter.CreateColorMatrix(colorMatrixColorFilter.Matrix);
                }
            case LumaColorColorFilter _:
                {
                    return CodeBrix.GraphicsCore.Skia.GfxColorFilter.CreateLumaColor();
                }
            case TableColorFilter tableColorFilter:
                {
                    if (tableColorFilter.TableA is null
                        || tableColorFilter.TableR is null
                        || tableColorFilter.TableG is null
                        || tableColorFilter.TableB is null)
                        return null;
                    {
                        return CodeBrix.GraphicsCore.Skia.GfxColorFilter.CreateTable(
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

    /// <summary>Converts a shim <see cref="GfxColorChannel"/> to a Skia color channel.</summary>
    /// <param name="colorChannel">The shim color channel.</param>
    /// <returns>The corresponding Skia color channel.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxColorChannel ToGfxColorChannel(GfxColorChannel colorChannel)
    {
        return colorChannel switch
        {
            GfxColorChannel.R => CodeBrix.GraphicsCore.Skia.GfxColorChannel.R,
            GfxColorChannel.G => CodeBrix.GraphicsCore.Skia.GfxColorChannel.G,
            GfxColorChannel.B => CodeBrix.GraphicsCore.Skia.GfxColorChannel.B,
            GfxColorChannel.A => CodeBrix.GraphicsCore.Skia.GfxColorChannel.A,
            _ => CodeBrix.GraphicsCore.Skia.GfxColorChannel.R
        };
    }

    private CodeBrix.GraphicsCore.Skia.GfxImageFilter CreatePaint(GfxPaint skPaint, GfxRect? skCropRect = null)
    {
        if (skPaint.Shader is null && skPaint.Color is null)
        {
            return null;
        }

        var skShader = skPaint.Shader is null
            ? CodeBrix.GraphicsCore.Skia.GfxShader.CreateColor(ToGfxColor(skPaint.Color!.Value), CodeBrix.GraphicsCore.Skia.GfxColorSpace.CreateSrgb())
            : ToGfxShader(skPaint.Shader);

        if (skCropRect == null)
        {
            var skImageFilter = CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateShader(skShader, skPaint.IsDither);
            return skImageFilter;
        }
        else
        {
            var skImageFilter = CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateShader(skShader, skPaint.IsDither, ToGfxRect(skCropRect.Value));
            return skImageFilter;
        }
    }

    /// <summary>Converts a shim <see cref="GfxImageFilter"/> to a Skia image filter.</summary>
    /// <param name="imageFilter">The shim image filter.</param>
    /// <returns>The corresponding Skia image filter, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxImageFilter ToGfxImageFilter(GfxImageFilter imageFilter)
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
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateArithmetic(
                            arithmeticImageFilter.K1,
                            arithmeticImageFilter.K2,
                            arithmeticImageFilter.K3,
                            arithmeticImageFilter.K4,
                            arithmeticImageFilter.EforcePMColor,
                            ToGfxImageFilter(arithmeticImageFilter.Background),
                            ToGfxImageFilter(arithmeticImageFilter.Foreground),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateArithmetic(
                            arithmeticImageFilter.K1,
                            arithmeticImageFilter.K2,
                            arithmeticImageFilter.K3,
                            arithmeticImageFilter.K4,
                            arithmeticImageFilter.EforcePMColor,
                            ToGfxImageFilter(arithmeticImageFilter.Background),
                            ToGfxImageFilter(arithmeticImageFilter.Foreground));
                }
            case BlendModeImageFilter blendModeImageFilter:
                {
                    if (blendModeImageFilter.Background is null)
                    {
                        return null;
                    }

                    return blendModeImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateBlendMode(
                            ToGfxBlendMode(blendModeImageFilter.Mode),
                            ToGfxImageFilter(blendModeImageFilter.Background),
                            ToGfxImageFilter(blendModeImageFilter.Foreground),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateBlendMode(
                            ToGfxBlendMode(blendModeImageFilter.Mode),
                            ToGfxImageFilter(blendModeImageFilter.Background),
                            ToGfxImageFilter(blendModeImageFilter.Foreground));
                }
            case BlurImageFilter blurImageFilter:
                {
                    return blurImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateBlur(
                            blurImageFilter.SigmaX,
                            blurImageFilter.SigmaY,
                            ToGfxImageFilter(blurImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateBlur(
                            blurImageFilter.SigmaX,
                            blurImageFilter.SigmaY,
                            ToGfxImageFilter(blurImageFilter.Input));
                }
            case ColorFilterImageFilter colorFilterImageFilter:
                {
                    if (colorFilterImageFilter.ColorFilter is null)
                    {
                        return null;
                    }

                    return colorFilterImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateColorFilter(
                            ToGfxColorFilter(colorFilterImageFilter.ColorFilter),
                            ToGfxImageFilter(colorFilterImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateColorFilter(
                            ToGfxColorFilter(colorFilterImageFilter.ColorFilter),
                            ToGfxImageFilter(colorFilterImageFilter.Input));
                }
            case DilateImageFilter dilateImageFilter:
                {
                    return dilateImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateDilate(
                            dilateImageFilter.RadiusX,
                            dilateImageFilter.RadiusY,
                            ToGfxImageFilter(dilateImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateDilate(
                            dilateImageFilter.RadiusX,
                            dilateImageFilter.RadiusY,
                            ToGfxImageFilter(dilateImageFilter.Input));
                }
            case DisplacementMapEffectImageFilter displacementMapEffectImageFilter:
                {
                    if (displacementMapEffectImageFilter.Displacement is null)
                    {
                        return null;
                    }

                    return displacementMapEffectImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateDisplacementMapEffect(
                            ToGfxColorChannel(displacementMapEffectImageFilter.XChannelSelector),
                            ToGfxColorChannel(displacementMapEffectImageFilter.YChannelSelector),
                            displacementMapEffectImageFilter.Scale,
                            ToGfxImageFilter(displacementMapEffectImageFilter.Displacement),
                            ToGfxImageFilter(displacementMapEffectImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateDisplacementMapEffect(
                            ToGfxColorChannel(displacementMapEffectImageFilter.XChannelSelector),
                            ToGfxColorChannel(displacementMapEffectImageFilter.YChannelSelector),
                            displacementMapEffectImageFilter.Scale,
                            ToGfxImageFilter(displacementMapEffectImageFilter.Displacement),
                            ToGfxImageFilter(displacementMapEffectImageFilter.Input));
                }
            case DistantLitDiffuseImageFilter distantLitDiffuseImageFilter:
                {
                    return distantLitDiffuseImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateDistantLitDiffuse(
                            ToGfxPoint3(distantLitDiffuseImageFilter.Direction),
                            ToGfxColor(distantLitDiffuseImageFilter.LightColor),
                            distantLitDiffuseImageFilter.SurfaceScale,
                            distantLitDiffuseImageFilter.Kd,
                            ToGfxImageFilter(distantLitDiffuseImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateDistantLitDiffuse(
                            ToGfxPoint3(distantLitDiffuseImageFilter.Direction),
                            ToGfxColor(distantLitDiffuseImageFilter.LightColor),
                            distantLitDiffuseImageFilter.SurfaceScale,
                            distantLitDiffuseImageFilter.Kd,
                            ToGfxImageFilter(distantLitDiffuseImageFilter.Input));
                }
            case DistantLitSpecularImageFilter distantLitSpecularImageFilter:
                {
                    return distantLitSpecularImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateDistantLitSpecular(
                            ToGfxPoint3(distantLitSpecularImageFilter.Direction),
                            ToGfxColor(distantLitSpecularImageFilter.LightColor),
                            distantLitSpecularImageFilter.SurfaceScale,
                            distantLitSpecularImageFilter.Ks,
                            distantLitSpecularImageFilter.Shininess,
                            ToGfxImageFilter(distantLitSpecularImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateDistantLitSpecular(
                            ToGfxPoint3(distantLitSpecularImageFilter.Direction),
                            ToGfxColor(distantLitSpecularImageFilter.LightColor),
                            distantLitSpecularImageFilter.SurfaceScale,
                            distantLitSpecularImageFilter.Ks,
                            distantLitSpecularImageFilter.Shininess,
                            ToGfxImageFilter(distantLitSpecularImageFilter.Input));
                }
            case ErodeImageFilter erodeImageFilter:
                {
                    return erodeImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateErode(
                            erodeImageFilter.RadiusX,
                            erodeImageFilter.RadiusY,
                            ToGfxImageFilter(erodeImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateErode(
                            erodeImageFilter.RadiusX,
                            erodeImageFilter.RadiusY,
                            ToGfxImageFilter(erodeImageFilter.Input));
                }
            case ImageImageFilter imageImageFilter:
                {
                    if (imageImageFilter.Image is null)
                    {
                        return null;
                    }

                    return CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateImage(
                        ToGfxImage(imageImageFilter.Image),
                        ToGfxRect(imageImageFilter.Src),
                        ToGfxRect(imageImageFilter.Dst),
                        ToGfxSamplingOptions(imageImageFilter.FilterQuality)); //was previously: always the Mitchell resampler, whatever the filter asked for
                }
            case MatrixConvolutionImageFilter matrixConvolutionImageFilter:
                {
                    if (matrixConvolutionImageFilter.Kernel is null)
                    {
                        return null;
                    }

                    return matrixConvolutionImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateMatrixConvolution(
                            ToGfxSizeI(matrixConvolutionImageFilter.KernelSize),
                            matrixConvolutionImageFilter.Kernel,
                            matrixConvolutionImageFilter.Gain,
                            matrixConvolutionImageFilter.Bias,
                            ToGfxPointI(matrixConvolutionImageFilter.KernelOffset),
                            ToGfxShaderTileMode(matrixConvolutionImageFilter.TileMode),
                            matrixConvolutionImageFilter.ConvolveAlpha,
                            ToGfxImageFilter(matrixConvolutionImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateMatrixConvolution(
                            ToGfxSizeI(matrixConvolutionImageFilter.KernelSize),
                            matrixConvolutionImageFilter.Kernel,
                            matrixConvolutionImageFilter.Gain,
                            matrixConvolutionImageFilter.Bias,
                            ToGfxPointI(matrixConvolutionImageFilter.KernelOffset),
                            ToGfxShaderTileMode(matrixConvolutionImageFilter.TileMode),
                            matrixConvolutionImageFilter.ConvolveAlpha,
                            ToGfxImageFilter(matrixConvolutionImageFilter.Input));
                }
            case MergeImageFilter mergeImageFilter:
                {
                    if (mergeImageFilter.Filters is null)
                    {
                        return null;
                    }

                    return mergeImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateMerge(
                            ToGfxImageFilters(mergeImageFilter.Filters),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateMerge(
                            ToGfxImageFilters(mergeImageFilter.Filters));
                }
            case OffsetImageFilter offsetImageFilter:
                {
                    return offsetImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateOffset(
                            offsetImageFilter.Dx,
                            offsetImageFilter.Dy,
                            ToGfxImageFilter(offsetImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateOffset(
                            offsetImageFilter.Dx,
                            offsetImageFilter.Dy,
                            ToGfxImageFilter(offsetImageFilter.Input));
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
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateShader(
                            ToGfxShader(shaderImageFilter.Shader),
                            shaderImageFilter.Dither,
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateShader(
                            ToGfxShader(shaderImageFilter.Shader),
                            shaderImageFilter.Dither);
                }
            case PictureImageFilter pictureImageFilter:
                {
                    if (pictureImageFilter.Picture is null)
                    {
                        return null;
                    }

                    return CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreatePicture(
                        ToGfxPicture(pictureImageFilter.Picture),
                        ToGfxRect(pictureImageFilter.Clip ?? pictureImageFilter.Picture.CullRect));
                }
            case PointLitDiffuseImageFilter pointLitDiffuseImageFilter:
                {
                    return pointLitDiffuseImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreatePointLitDiffuse(
                            ToGfxPoint3(pointLitDiffuseImageFilter.Location),
                            ToGfxColor(pointLitDiffuseImageFilter.LightColor),
                            pointLitDiffuseImageFilter.SurfaceScale,
                            pointLitDiffuseImageFilter.Kd,
                            ToGfxImageFilter(pointLitDiffuseImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreatePointLitDiffuse(
                            ToGfxPoint3(pointLitDiffuseImageFilter.Location),
                            ToGfxColor(pointLitDiffuseImageFilter.LightColor),
                            pointLitDiffuseImageFilter.SurfaceScale,
                            pointLitDiffuseImageFilter.Kd,
                            ToGfxImageFilter(pointLitDiffuseImageFilter.Input));
                }
            case PointLitSpecularImageFilter pointLitSpecularImageFilter:
                {
                    return pointLitSpecularImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreatePointLitSpecular(
                            ToGfxPoint3(pointLitSpecularImageFilter.Location),
                            ToGfxColor(pointLitSpecularImageFilter.LightColor),
                            pointLitSpecularImageFilter.SurfaceScale,
                            pointLitSpecularImageFilter.Ks,
                            pointLitSpecularImageFilter.Shininess,
                            ToGfxImageFilter(pointLitSpecularImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreatePointLitSpecular(
                            ToGfxPoint3(pointLitSpecularImageFilter.Location),
                            ToGfxColor(pointLitSpecularImageFilter.LightColor),
                            pointLitSpecularImageFilter.SurfaceScale,
                            pointLitSpecularImageFilter.Ks,
                            pointLitSpecularImageFilter.Shininess,
                            ToGfxImageFilter(pointLitSpecularImageFilter.Input));
                }
            case SpotLitDiffuseImageFilter spotLitDiffuseImageFilter:
                {
                    return spotLitDiffuseImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateSpotLitDiffuse(
                            ToGfxPoint3(spotLitDiffuseImageFilter.Location),
                            ToGfxPoint3(spotLitDiffuseImageFilter.Target),
                            spotLitDiffuseImageFilter.SpecularExponent,
                            spotLitDiffuseImageFilter.CutoffAngle,
                            ToGfxColor(spotLitDiffuseImageFilter.LightColor),
                            spotLitDiffuseImageFilter.SurfaceScale,
                            spotLitDiffuseImageFilter.Kd,
                            ToGfxImageFilter(spotLitDiffuseImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateSpotLitDiffuse(
                            ToGfxPoint3(spotLitDiffuseImageFilter.Location),
                            ToGfxPoint3(spotLitDiffuseImageFilter.Target),
                            spotLitDiffuseImageFilter.SpecularExponent,
                            spotLitDiffuseImageFilter.CutoffAngle,
                            ToGfxColor(spotLitDiffuseImageFilter.LightColor),
                            spotLitDiffuseImageFilter.SurfaceScale,
                            spotLitDiffuseImageFilter.Kd,
                            ToGfxImageFilter(spotLitDiffuseImageFilter.Input));
                }
            case SpotLitSpecularImageFilter spotLitSpecularImageFilter:
                {
                    return spotLitSpecularImageFilter.Clip is { } clip
                        ? CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateSpotLitSpecular(
                            ToGfxPoint3(spotLitSpecularImageFilter.Location),
                            ToGfxPoint3(spotLitSpecularImageFilter.Target),
                            spotLitSpecularImageFilter.SpecularExponent, //was previously: spotLitSpecularImageFilter.Shininess
                            spotLitSpecularImageFilter.CutoffAngle,
                            ToGfxColor(spotLitSpecularImageFilter.LightColor),
                            spotLitSpecularImageFilter.SurfaceScale,
                            spotLitSpecularImageFilter.Ks,
                            spotLitSpecularImageFilter.Shininess,
                            ToGfxImageFilter(spotLitSpecularImageFilter.Input),
                            ToGfxRect(clip))
                        : CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateSpotLitSpecular(
                            ToGfxPoint3(spotLitSpecularImageFilter.Location),
                            ToGfxPoint3(spotLitSpecularImageFilter.Target),
                            spotLitSpecularImageFilter.SpecularExponent,
                            spotLitSpecularImageFilter.CutoffAngle,
                            ToGfxColor(spotLitSpecularImageFilter.LightColor),
                            spotLitSpecularImageFilter.SurfaceScale,
                            spotLitSpecularImageFilter.Ks,
                            spotLitSpecularImageFilter.Shininess, //was previously: spotLitSpecularImageFilter.SpecularExponent
                            ToGfxImageFilter(spotLitSpecularImageFilter.Input));
                }
            case TileImageFilter tileImageFilter:
                {
                    return CodeBrix.GraphicsCore.Skia.GfxImageFilter.CreateTile(
                        ToGfxRect(tileImageFilter.Src),
                        ToGfxRect(tileImageFilter.Dst),
                        ToGfxImageFilter(tileImageFilter.Input));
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
    public CodeBrix.GraphicsCore.Skia.GfxImageFilter[] ToGfxImageFilters(GfxImageFilter[] imageFilters)
    {
        if (imageFilters is null)
        {
            return null;
        }

        var skImageFilters = new CodeBrix.GraphicsCore.Skia.GfxImageFilter[imageFilters.Length];

        for (var i = 0; i < imageFilters.Length; i++)
        {
            var imageFilter = imageFilters[i];
            var skImageFilter = ToGfxImageFilter(imageFilter);
            if (skImageFilter is { })
            {
                skImageFilters[i] = skImageFilter;
            }
        }

        return skImageFilters;
    }

    /// <summary>Converts a shim <see cref="GfxPathEffect"/> to a Skia path effect.</summary>
    /// <param name="pathEffect">The shim path effect.</param>
    /// <returns>The corresponding Skia path effect, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPathEffect ToGfxPathEffect(GfxPathEffect pathEffect)
    {
        switch (pathEffect)
        {
            case DashPathEffect dashPathEffect:
                {
                    return CodeBrix.GraphicsCore.Skia.GfxPathEffect.CreateDash(
                        dashPathEffect.Intervals,
                        dashPathEffect.Phase);
                }
            default:
                {
                    return null;
                }
        }
    }

    /// <summary>Converts a shim <see cref="GfxBlendMode"/> to a Skia blend mode.</summary>
    /// <param name="blendMode">The shim blend mode.</param>
    /// <returns>The corresponding Skia blend mode.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxBlendMode ToGfxBlendMode(GfxBlendMode blendMode)
    {
        return blendMode switch
        {
            GfxBlendMode.Clear => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Clear,
            GfxBlendMode.Src => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Src,
            GfxBlendMode.Dst => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Dst,
            GfxBlendMode.SrcOver => CodeBrix.GraphicsCore.Skia.GfxBlendMode.SrcOver,
            GfxBlendMode.DstOver => CodeBrix.GraphicsCore.Skia.GfxBlendMode.DstOver,
            GfxBlendMode.SrcIn => CodeBrix.GraphicsCore.Skia.GfxBlendMode.SrcIn,
            GfxBlendMode.DstIn => CodeBrix.GraphicsCore.Skia.GfxBlendMode.DstIn,
            GfxBlendMode.SrcOut => CodeBrix.GraphicsCore.Skia.GfxBlendMode.SrcOut,
            GfxBlendMode.DstOut => CodeBrix.GraphicsCore.Skia.GfxBlendMode.DstOut,
            GfxBlendMode.SrcATop => CodeBrix.GraphicsCore.Skia.GfxBlendMode.SrcATop,
            GfxBlendMode.DstATop => CodeBrix.GraphicsCore.Skia.GfxBlendMode.DstATop,
            GfxBlendMode.Xor => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Xor,
            GfxBlendMode.Plus => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Plus,
            GfxBlendMode.Modulate => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Modulate,
            GfxBlendMode.Screen => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Screen,
            GfxBlendMode.Overlay => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Overlay,
            GfxBlendMode.Darken => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Darken,
            GfxBlendMode.Lighten => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Lighten,
            GfxBlendMode.ColorDodge => CodeBrix.GraphicsCore.Skia.GfxBlendMode.ColorDodge,
            GfxBlendMode.ColorBurn => CodeBrix.GraphicsCore.Skia.GfxBlendMode.ColorBurn,
            GfxBlendMode.HardLight => CodeBrix.GraphicsCore.Skia.GfxBlendMode.HardLight,
            GfxBlendMode.SoftLight => CodeBrix.GraphicsCore.Skia.GfxBlendMode.SoftLight,
            GfxBlendMode.Difference => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Difference,
            GfxBlendMode.Exclusion => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Exclusion,
            GfxBlendMode.Multiply => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Multiply,
            GfxBlendMode.Hue => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Hue,
            GfxBlendMode.Saturation => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Saturation,
            GfxBlendMode.Color => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Color,
            GfxBlendMode.Luminosity => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Luminosity,
            _ => CodeBrix.GraphicsCore.Skia.GfxBlendMode.Clear
        };
    }

    /// <summary>Converts a shim <see cref="GfxFilterQuality"/> to Skia sampling options.</summary>
    /// <param name="filterQuality">The shim filter quality.</param>
    /// <returns>The corresponding Skia sampling options.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxSamplingOptions ToGfxSamplingOptions(GfxFilterQuality filterQuality)
    {
        return filterQuality switch
        {
            GfxFilterQuality.None => new CodeBrix.GraphicsCore.Skia.GfxSamplingOptions(CodeBrix.GraphicsCore.Skia.GfxFilterMode.Nearest),
            GfxFilterQuality.Low => new CodeBrix.GraphicsCore.Skia.GfxSamplingOptions(CodeBrix.GraphicsCore.Skia.GfxFilterMode.Linear),
            GfxFilterQuality.Medium => new CodeBrix.GraphicsCore.Skia.GfxSamplingOptions(CodeBrix.GraphicsCore.Skia.GfxFilterMode.Linear, CodeBrix.GraphicsCore.Skia.GfxMipmapMode.Linear),
            GfxFilterQuality.High => new CodeBrix.GraphicsCore.Skia.GfxSamplingOptions(CodeBrix.GraphicsCore.Skia.GfxCubicResampler.Mitchell),
            _ => new CodeBrix.GraphicsCore.Skia.GfxSamplingOptions(CodeBrix.GraphicsCore.Skia.GfxFilterMode.Nearest)
        };
    }

    /// <summary>Converts a shim <see cref="GfxPaint"/> to a Skia paint.</summary>
    /// <param name="paint">The shim paint.</param>
    /// <returns>The corresponding Skia paint, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPaint ToGfxPaint(GfxPaint paint)
    {
        if (paint is null)
        {
            return null;
        }

        var style = ToGfxPaintStyle(paint.Style);
        var strokeCap = ToGfxStrokeCap(paint.StrokeCap);
        var strokeJoin = ToGfxStrokeJoin(paint.StrokeJoin);
        var color = paint.Color is null
            ? CodeBrix.GraphicsCore.Skia.GfxColor.Empty :
            ToGfxColor(paint.Color.Value);
        var shader = ToGfxShader(paint.Shader);
        if (shader is null && paint.Shader is not null)
        {
            // Skia makes no shader of this one (an empty pattern): there is nothing to paint with.
            //was previously: the paint was used without it, in its colour, which is black
            color = CodeBrix.GraphicsCore.Skia.GfxColor.Empty;
        }

        var colorFilter = ToGfxColorFilter(paint.ColorFilter);
        var imageFilter = ToGfxImageFilter(paint.ImageFilter);
        var pathEffect = ToGfxPathEffect(paint.PathEffect);
        var blendMode = ToGfxBlendMode(paint.BlendMode);

        return new CodeBrix.GraphicsCore.Skia.GfxPaint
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

    /// <summary>Creates a Skia <see cref="CodeBrix.GraphicsCore.Skia.GfxFont"/> from a shim <see cref="GfxPaint"/>.</summary>
    /// <param name="paint">The shim paint containing text properties.</param>
    /// <returns>The corresponding Skia font, or a default font when <paramref name="paint"/> is <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxFont ToGfxFont(GfxPaint paint)
    {
        if (paint is null)
        {
            return new CodeBrix.GraphicsCore.Skia.GfxFont();
        }

        var typeface = ToGfxTypeface(paint.Typeface);
        var font = new CodeBrix.GraphicsCore.Skia.GfxFont(typeface, paint.TextSize)
        {
            Subpixel = paint.SubpixelText,
            Edging = paint.LcdRenderText
                ? CodeBrix.GraphicsCore.Skia.GfxFontEdging.SubpixelAntialias
                : CodeBrix.GraphicsCore.Skia.GfxFontEdging.Antialias
        };

        ApplyTypefaceAdjustments(paint, font);
        return font;
    }

    private void ApplyTypefaceAdjustments(ShimSkia.GfxPaint sourcePaint, CodeBrix.GraphicsCore.Skia.GfxFont targetFont)
    {
        if (sourcePaint.Typeface is null || targetFont.Typeface is null)
        {
            return;
        }

        var desiredWeight = (int)ToGfxFontStyleWeight(sourcePaint.Typeface.FontWeight);
        if (RegisteredFonts.Any && (desiredWeight < 600 || targetFont.Typeface.FontWeight >= 600))
        {
            // The closest registered face can be a little lighter than asked for. As in browsers, only bold text is made
            // bold, and only of a face that is not.
            return;
        }

        if (targetFont.Typeface.FontWeight < desiredWeight)
        {
            targetFont.Embolden = true;
        }
    }

    private CodeBrix.GraphicsCore.Skia.GfxTextBlob GetCachedPositionedTextBlob(
        DrawTextBlobCanvasCommand command,
        CodeBrix.GraphicsCore.Skia.GfxFont font)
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

            var points = ToGfxPoints(textBlob.Points);
            CodeBrix.GraphicsCore.Skia.GfxTextBlob created;
            if (textBlob.Glyphs is { Length: > 0 })
            {
                using var builder = new CodeBrix.GraphicsCore.Skia.GfxTextBlobBuilder();
                builder.AddPositionedRun(textBlob.Glyphs, font, points);
                created = builder.Build();
            }
            else if (textBlob.Text is not null)
            {
                created = CodeBrix.GraphicsCore.Skia.GfxTextBlob.CreatePositioned(textBlob.Text, font, points);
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
            _positionedTextCacheRefs.Add(new WeakReference<CodeBrix.GraphicsCore.Skia.GfxTextBlob>(created));
            TrimPositionedTextCacheRefsIfNeeded();
            return created;
        }
    }

    /// <summary>Converts a shim <see cref="GfxClipOperation"/> to a Skia clip operation.</summary>
    /// <param name="clipOperation">The shim clip operation.</param>
    /// <returns>The corresponding Skia clip operation.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxClipOperation ToGfxClipOperation(GfxClipOperation clipOperation)
    {
        return clipOperation switch
        {
            GfxClipOperation.Difference => CodeBrix.GraphicsCore.Skia.GfxClipOperation.Difference,
            GfxClipOperation.Intersect => CodeBrix.GraphicsCore.Skia.GfxClipOperation.Intersect,
            _ => CodeBrix.GraphicsCore.Skia.GfxClipOperation.Difference
        };
    }

    /// <summary>Converts a shim <see cref="GfxPathFillType"/> to a Skia path fill type.</summary>
    /// <param name="pathFillType">The shim path fill type.</param>
    /// <returns>The corresponding Skia path fill type.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPathFillType ToGfxPathFillType(GfxPathFillType pathFillType)
    {
        return pathFillType switch
        {
            GfxPathFillType.Winding => CodeBrix.GraphicsCore.Skia.GfxPathFillType.Winding,
            GfxPathFillType.EvenOdd => CodeBrix.GraphicsCore.Skia.GfxPathFillType.EvenOdd,
            _ => CodeBrix.GraphicsCore.Skia.GfxPathFillType.Winding
        };
    }

    /// <summary>Converts a Skia path fill type to a shim <see cref="GfxPathFillType"/>.</summary>
    /// <param name="pathFillType">The Skia path fill type.</param>
    /// <returns>The corresponding shim path fill type.</returns>
    public GfxPathFillType FromGfxPathFillType(CodeBrix.GraphicsCore.Skia.GfxPathFillType pathFillType)
    {
        return pathFillType switch
        {
            CodeBrix.GraphicsCore.Skia.GfxPathFillType.EvenOdd => GfxPathFillType.EvenOdd,
            _ => GfxPathFillType.Winding
        };
    }

    /// <summary>Converts a shim <see cref="GfxPathArcSize"/> to a Skia path arc size.</summary>
    /// <param name="pathArcSize">The shim path arc size.</param>
    /// <returns>The corresponding Skia path arc size.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPathArcSize ToGfxPathArcSize(GfxPathArcSize pathArcSize)
    {
        return pathArcSize switch
        {
            GfxPathArcSize.Small => CodeBrix.GraphicsCore.Skia.GfxPathArcSize.Small,
            GfxPathArcSize.Large => CodeBrix.GraphicsCore.Skia.GfxPathArcSize.Large,
            _ => CodeBrix.GraphicsCore.Skia.GfxPathArcSize.Small
        };
    }

    /// <summary>Converts a shim <see cref="GfxPathDirection"/> to a Skia path direction.</summary>
    /// <param name="pathDirection">The shim path direction.</param>
    /// <returns>The corresponding Skia path direction.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPathDirection ToGfxPathDirection(GfxPathDirection pathDirection)
    {
        return pathDirection switch
        {
            GfxPathDirection.Clockwise => CodeBrix.GraphicsCore.Skia.GfxPathDirection.Clockwise,
            GfxPathDirection.CounterClockwise => CodeBrix.GraphicsCore.Skia.GfxPathDirection.CounterClockwise,
            _ => CodeBrix.GraphicsCore.Skia.GfxPathDirection.Clockwise
        };
    }

    /// <summary>Appends a shim path command to a Skia path.</summary>
    /// <param name="pathCommand">The shim path command.</param>
    /// <param name="skPath">The Skia path to append to.</param>
    public void ToGfxPath(PathCommand pathCommand, CodeBrix.GraphicsCore.Skia.GfxPathBuilder skPath)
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
                    var largeArc = ToGfxPathArcSize(arcToPathCommand.LargeArc);
                    var sweep = ToGfxPathDirection(arcToPathCommand.Sweep);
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
                    var rect = ToGfxRect(addRectPathCommand.Rect);
                    skPath.AddRect(rect);
                    break;
                }
            case AddRoundRectPathCommand addRoundRectPathCommand:
                {
                    var rect = ToGfxRect(addRoundRectPathCommand.Rect);
                    var rx = addRoundRectPathCommand.Rx;
                    var ry = addRoundRectPathCommand.Ry;
                    skPath.AddRoundRect(rect, rx, ry);
                    break;
                }
            case AddOvalPathCommand addOvalPathCommand:
                {
                    var rect = ToGfxRect(addOvalPathCommand.Rect);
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
                        var points = ToGfxPoints(addPolyPathCommand.Points);
                        var close = addPolyPathCommand.Close;
                        skPath.AddPoly(points, close);
                    }
                    break;
                }
        }
    }

    /// <summary>Converts a shim <see cref="GfxPath"/> to a Skia path.</summary>
    /// <param name="path">The shim path.</param>
    /// <returns>The corresponding Skia path.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPath ToGfxPath(GfxPath path)
    {
        using var skPath = new CodeBrix.GraphicsCore.Skia.GfxPathBuilder
        {
            FillType = ToGfxPathFillType(path.FillType)
        };

        if (path.Commands is null)
        {
            return skPath.Snapshot();
        }

        foreach (var pathCommand in path.Commands)
        {
            ToGfxPath(pathCommand, skPath);
        }

        return skPath.Snapshot();
    }

    /// <summary>Converts a Skia path to a shim <see cref="GfxPath"/>.</summary>
    /// <param name="skPath">The Skia path.</param>
    /// <returns>The corresponding shim path.</returns>
    public GfxPath FromGfxPath(CodeBrix.GraphicsCore.Skia.GfxPath skPath)
    {
        var path = new GfxPath
        {
            FillType = FromGfxPathFillType(skPath.FillType)
        };

        using var iter = skPath.CreateRawIterator();
        var pts = new CodeBrix.GraphicsCore.Skia.GfxPoint[4];
        while (true)
        {
            var verb = iter.Next(pts);
            switch (verb)
            {
                case CodeBrix.GraphicsCore.Skia.GfxPathVerb.Move:
                    path.Commands?.Add(new MoveToPathCommand(pts[0].X, pts[0].Y));
                    break;
                case CodeBrix.GraphicsCore.Skia.GfxPathVerb.Line:
                    path.Commands?.Add(new LineToPathCommand(pts[1].X, pts[1].Y));
                    break;
                case CodeBrix.GraphicsCore.Skia.GfxPathVerb.Quad:
                case CodeBrix.GraphicsCore.Skia.GfxPathVerb.Conic:
                    path.Commands?.Add(new QuadToPathCommand(pts[1].X, pts[1].Y, pts[2].X, pts[2].Y));
                    break;
                case CodeBrix.GraphicsCore.Skia.GfxPathVerb.Cubic:
                    path.Commands?.Add(new CubicToPathCommand(pts[1].X, pts[1].Y, pts[2].X, pts[2].Y, pts[3].X, pts[3].Y));
                    break;
                case CodeBrix.GraphicsCore.Skia.GfxPathVerb.Close:
                    path.Commands?.Add(new ClosePathCommand());
                    break;
                case CodeBrix.GraphicsCore.Skia.GfxPathVerb.Done:
                    return path;
            }
        }
    }

    /// <summary>Converts a shim <see cref="ClipPath"/> to a Skia path.</summary>
    /// <param name="clipPath">The shim clip path.</param>
    /// <returns>The corresponding Skia path, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPath ToGfxPath(ClipPath clipPath)
    {
        if (clipPath?.Clips is null)
        {
            return null;
        }

        var skPathResult = default(CodeBrix.GraphicsCore.Skia.GfxPath);

        foreach (var clip in clipPath.Clips)
        {
            if (clip.Path is null)
            {
                return null;
            }

            var skPath = ToGfxPath(clip.Path);
            var skPathClip = ToGfxPath(clip.Clip);
            if (skPathClip is { })
                skPath = skPath.Op(skPathClip, CodeBrix.GraphicsCore.Skia.GfxPathOp.Intersect);

            if (clip.Transform is { })
            {
                var skMatrix = ToGfxMatrix(clip.Transform.Value);
                skPath.Transform(skMatrix);
            }

            if (skPathResult is null)
            {
                skPathResult = skPath;
            }
            else
            {
                var result = skPathResult.Op(skPath, CodeBrix.GraphicsCore.Skia.GfxPathOp.Union);
                skPathResult = result;
            }
        }

        if (skPathResult is { })
        {
            if (clipPath.Clip?.Clips is { })
            {
                var skPathClip = ToGfxPath(clipPath.Clip);
                if (skPathClip is { })
                    skPathResult = skPathResult.Op(skPathClip, CodeBrix.GraphicsCore.Skia.GfxPathOp.Intersect);
            }

            if (clipPath.Transform is { })
            {
                var skMatrix = ToGfxMatrix(clipPath.Transform.Value);
                skPathResult.Transform(skMatrix);
            }
        }

        return skPathResult;
    }

    /// <summary>Converts a shim <see cref="GfxPicture"/> to a Skia picture.</summary>
    /// <param name="picture">The shim picture.</param>
    /// <returns>The corresponding Skia picture, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPicture ToGfxPicture(GfxPicture picture)
    {
        if (picture is null)
        {
            return null;
        }

        var skRect = ToGfxRect(picture.CullRect);
        using var skPictureRecorder = new CodeBrix.GraphicsCore.Skia.GfxPictureRecorder();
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

    /// <summary>Converts a shim <see cref="GfxPicture"/> to a wireframe Skia picture.</summary>
    /// <param name="picture">The shim picture.</param>
    /// <returns>The corresponding wireframe Skia picture, or <c>null</c>.</returns>
    public CodeBrix.GraphicsCore.Skia.GfxPicture ToWireframePicture(GfxPicture picture)
    {
        if (picture is null)
        {
            return null;
        }

        var skRect = ToGfxRect(picture.CullRect);
        using var skPictureRecorder = new CodeBrix.GraphicsCore.Skia.GfxPictureRecorder();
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

    private static void PreserveCullRect(CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas, CodeBrix.GraphicsCore.Skia.GfxRect skRect)
    {
        using var paint = new CodeBrix.GraphicsCore.Skia.GfxPaint
        {
            Color = new CodeBrix.GraphicsCore.Skia.GfxColor(0, 0, 0, 0),
            IsAntialias = false,
            Style = CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Fill
        };

        skCanvas.DrawRect(skRect, paint);
    }

    /// <summary>Draws a canvas command to the specified Skia canvas.</summary>
    /// <param name="canvasCommand">The canvas command to draw.</param>
    /// <param name="skCanvas">The target Skia canvas.</param>
    /// <param name="wireframe">Whether to draw in wireframe mode.</param>
    public void Draw(CanvasCommand canvasCommand, CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas, bool wireframe = false)
    {
        switch (canvasCommand)
        {
            case ClipPathCanvasCommand clipPathCanvasCommand:
                {
                    if (clipPathCanvasCommand.ClipPath is { })
                    {
                        var path = ToGfxPath(clipPathCanvasCommand.ClipPath);
                        var operation = ToGfxClipOperation(clipPathCanvasCommand.Operation);
                        var antialias = clipPathCanvasCommand.Antialias;
                        skCanvas.ClipPath(path, operation, antialias);
                    }
                    break;
                }
            case ClipRectCanvasCommand clipRectCanvasCommand:
                {
                    var rect = ToGfxRect(clipRectCanvasCommand.Rect);
                    var operation = ToGfxClipOperation(clipRectCanvasCommand.Operation);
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
                    var matrix = ToGfxMatrix(setMatrixCanvasCommand.DeltaMatrix);
                    skCanvas.Concat(in matrix);
                    break;
                }
            case SaveLayerCanvasCommand saveLayerCanvasCommand:
                {
                    if (saveLayerCanvasCommand.Paint is { })
                    {
                        var paint = wireframe
                            ? ToWireframePaint(saveLayerCanvasCommand.Paint)
                            : ToGfxPaint(saveLayerCanvasCommand.Paint);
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
                            using var rectPathBuilder = new CodeBrix.GraphicsCore.Skia.GfxPathBuilder();
                            rectPathBuilder.AddRect(ToGfxRect(drawImageCanvasCommand.Dest));
                            using var rectPath = rectPathBuilder.Snapshot();
                            skCanvas.DrawPath(rectPath, ToWireframePaint(null));
                        }
                        else
                        {
                            var image = ToGfxImage(drawImageCanvasCommand.Image);
                            var source = ToGfxRect(drawImageCanvasCommand.Source);
                            var dest = ToGfxRect(drawImageCanvasCommand.Dest);
                            var paint = ToGfxPaint(drawImageCanvasCommand.Paint);
                            var sampling = ToGfxSamplingOptions(drawImageCanvasCommand.Paint?.FilterQuality ?? GfxFilterQuality.None);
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
                        var path = ToGfxPath(drawPathCanvasCommand.Path);
                        var paint = wireframe
                            ? ToWireframePaint(drawPathCanvasCommand.Paint)
                            : ToGfxPaint(drawPathCanvasCommand.Paint);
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
                            : ToGfxPaint(sourcePaint);
                        if (paint is null)
                        {
                            break;
                        }

                        using var font = ToGfxFont(sourcePaint);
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
                            : ToGfxPaint(drawTextCanvasCommand.Paint);
                        if (paint is null)
                        {
                            break;
                        }

                        using var font = ToGfxFont(drawTextCanvasCommand.Paint);
                        var textAlign = ToGfxTextAlign(drawTextCanvasCommand.Paint.TextAlign);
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
                        var path = ToGfxPath(drawTextOnPathCanvasCommand.Path);
                        var hOffset = drawTextOnPathCanvasCommand.HOffset;
                        var vOffset = drawTextOnPathCanvasCommand.VOffset;
                        var paint = wireframe
                            ? ToWireframePaint(drawTextOnPathCanvasCommand.Paint)
                            : ToGfxPaint(drawTextOnPathCanvasCommand.Paint);
                        using var font = ToGfxFont(drawTextOnPathCanvasCommand.Paint);
                        var textAlign = ToGfxTextAlign(drawTextOnPathCanvasCommand.Paint.TextAlign);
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
    public void Draw(GfxPicture picture, CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas, bool wireframe = false)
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

    private CodeBrix.GraphicsCore.Skia.GfxPaint ToWireframePaint(GfxPaint paint)
    {
        var strokeCap = paint is null ? CodeBrix.GraphicsCore.Skia.GfxStrokeCap.Butt : ToGfxStrokeCap(paint.StrokeCap);
        var strokeJoin = paint is null ? CodeBrix.GraphicsCore.Skia.GfxStrokeJoin.Miter : ToGfxStrokeJoin(paint.StrokeJoin);
        var colorFilter = paint is null ? null : ToGfxColorFilter(paint.ColorFilter);
        var imageFilter = paint is null ? null : ToGfxImageFilter(paint.ImageFilter);
        var pathEffect = paint is null ? null : ToGfxPathEffect(paint.PathEffect);
        var blendMode = paint is null ? CodeBrix.GraphicsCore.Skia.GfxBlendMode.SrcOver : ToGfxBlendMode(paint.BlendMode);

        return new CodeBrix.GraphicsCore.Skia.GfxPaint
        {
            Style = CodeBrix.GraphicsCore.Skia.GfxPaintStyle.Stroke,
            IsAntialias = paint?.IsAntialias ?? false,
            StrokeWidth = 0,
            StrokeCap = strokeCap,
            StrokeJoin = strokeJoin,
            StrokeMiter = paint?.StrokeMiter ?? 4,
            Color = new CodeBrix.GraphicsCore.Skia.GfxColor(128, 128, 128, 255),
            ColorFilter = colorFilter,
            ImageFilter = imageFilter,
            PathEffect = pathEffect,
            BlendMode = blendMode
        };
    }

    /// <summary>Draws a shim picture in wireframe mode to the specified Skia canvas.</summary>
    /// <param name="picture">The shim picture to draw.</param>
    /// <param name="skCanvas">The target Skia canvas.</param>
    public void DrawWireframe(GfxPicture picture, CodeBrix.GraphicsCore.Skia.GfxCanvas skCanvas)
    {
        Draw(picture, skCanvas, true);
    }
}
