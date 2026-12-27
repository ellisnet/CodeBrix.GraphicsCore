// Copyright (c) Wiesław Šoltés. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for details.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Svg.ShimSkia;
using CodeBrix.GraphicsCore.Svg.TypefaceProviders;
using CodeBrix.SvgParse;

namespace CodeBrix.GraphicsCore.Svg; //Was previously: namespace Svg.Skia;

public partial class GfxSkiaModel
{
    private const int TypefaceCacheLimit = 512;
    private const int ResolvedTypefaceCacheLimit = 512;
    private const int PositionedTextCacheRefTrimThreshold = 1024;

    private sealed class PictureReferenceEqualityComparer : IEqualityComparer<ShimSkia.GfxPicture>
    {
        public static readonly PictureReferenceEqualityComparer Instance = new();

        public bool Equals(ShimSkia.GfxPicture x, ShimSkia.GfxPicture y) => ReferenceEquals(x, y);

        public int GetHashCode(ShimSkia.GfxPicture obj) => RuntimeHelpers.GetHashCode(obj);
    }

    private readonly struct TypefaceKey : IEquatable<TypefaceKey>
    {
        public TypefaceKey(
            string familyName,
            CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight weight,
            CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth width,
            CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant slant)
        {
            FamilyName = familyName;
            Weight = weight;
            Width = width;
            Slant = slant;
        }

        public string FamilyName { get; }
        public CodeBrix.GraphicsCore.Skia.GfxFontStyleWeight Weight { get; }
        public CodeBrix.GraphicsCore.Skia.GfxFontStyleWidth Width { get; }
        public CodeBrix.GraphicsCore.Skia.GfxFontStyleSlant Slant { get; }

        public bool Equals(TypefaceKey other)
        {
            return string.Equals(FamilyName, other.FamilyName, StringComparison.Ordinal)
                && Weight == other.Weight
                && Width == other.Width
                && Slant == other.Slant;
        }

        public override bool Equals(object obj)
        {
            return obj is TypefaceKey other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = FamilyName?.GetHashCode() ?? 0;
                hash = (hash * 397) ^ (int)Weight;
                hash = (hash * 397) ^ (int)Width;
                hash = (hash * 397) ^ (int)Slant;
                return hash;
            }
        }
    }

    private readonly struct FontSignature : IEquatable<FontSignature>
    {
        public FontSignature(CodeBrix.GraphicsCore.Skia.GfxFont font)
        {
            TypefaceHandle = font.Typeface?.Handle ?? IntPtr.Zero;
            Size = font.Size;
            ScaleX = font.ScaleX;
            SkewX = font.SkewX;
            Edging = font.Edging;
            Subpixel = font.Subpixel;
            Embolden = font.Embolden;
        }

        public IntPtr TypefaceHandle { get; }
        public float Size { get; }
        public float ScaleX { get; }
        public float SkewX { get; }
        public CodeBrix.GraphicsCore.Skia.GfxFontEdging Edging { get; }
        public bool Subpixel { get; }
        public bool Embolden { get; }

        public bool Equals(FontSignature other)
        {
            return TypefaceHandle == other.TypefaceHandle
                && Size.Equals(other.Size)
                && ScaleX.Equals(other.ScaleX)
                && SkewX.Equals(other.SkewX)
                && Edging == other.Edging
                && Subpixel == other.Subpixel
                && Embolden == other.Embolden;
        }

        public override bool Equals(object obj)
        {
            return obj is FontSignature other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = TypefaceHandle.GetHashCode();
                hash = (hash * 397) ^ Size.GetHashCode();
                hash = (hash * 397) ^ ScaleX.GetHashCode();
                hash = (hash * 397) ^ SkewX.GetHashCode();
                hash = (hash * 397) ^ (int)Edging;
                hash = (hash * 397) ^ Subpixel.GetHashCode();
                hash = (hash * 397) ^ Embolden.GetHashCode();
                return hash;
            }
        }
    }

    private sealed class PositionedTextCache
    {
        public PositionedTextCache(FontSignature signature, CodeBrix.GraphicsCore.Skia.GfxTextBlob textBlob)
        {
            Signature = signature;
            TextBlob = textBlob;
        }

        public FontSignature Signature { get; }
        public CodeBrix.GraphicsCore.Skia.GfxTextBlob TextBlob { get; }
    }

    private readonly ConcurrentDictionary<TypefaceKey, CodeBrix.GraphicsCore.Skia.GfxTypeface> _typefaceCache = new();
    private readonly ConcurrentDictionary<TypefaceKey, CodeBrix.GraphicsCore.Skia.GfxTypeface> _resolvedTypefaceCache = new();
    private readonly object _positionedTextCacheLock = new();
    private readonly object _pictureCacheLock = new();
    private ConditionalWeakTable<DrawTextBlobCanvasCommand, PositionedTextCache> _positionedTextCache = new();
    private readonly List<WeakReference<CodeBrix.GraphicsCore.Skia.GfxTextBlob>> _positionedTextCacheRefs = new();
    private readonly Dictionary<ShimSkia.GfxPicture, CodeBrix.GraphicsCore.Skia.GfxPicture> _pictureCache = new(PictureReferenceEqualityComparer.Instance);
    private IList<ITypefaceProvider> _providerStateList;
    private int _providerStateHash;

    internal void RegisterCachedPicture(ShimSkia.GfxPicture picture, CodeBrix.GraphicsCore.Skia.GfxPicture skPicture)
    {
        lock (_pictureCacheLock)
        {
            _pictureCache[picture] = skPicture;
        }
    }

    internal void UnregisterCachedPicture(ShimSkia.GfxPicture picture)
    {
        if (picture is null)
        {
            return;
        }

        lock (_pictureCacheLock)
        {
            _ = _pictureCache.Remove(picture);
        }
    }

    internal bool TryGetCachedPicture(ShimSkia.GfxPicture picture, out CodeBrix.GraphicsCore.Skia.GfxPicture skPicture)
    {
        lock (_pictureCacheLock)
        {
            return _pictureCache.TryGetValue(picture, out skPicture!);
        }
    }

    internal void ClearCachedPictures()
    {
        lock (_pictureCacheLock)
        {
            _pictureCache.Clear();
        }
    }
}
