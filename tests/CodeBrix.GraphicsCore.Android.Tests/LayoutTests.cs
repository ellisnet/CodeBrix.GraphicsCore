using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skottie;
using SilverAssertions;
using Xunit;
using HB = HarfBuzzSharp;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>
/// The operations cast structs and enums between the main library and SkiaSharp or HarfBuzzSharp. These tests fail when a
/// new version of either changes one. Every type that an operation casts has a line here.
/// </summary>
public class LayoutTests
{
    private static readonly Dictionary<string, Func<string>> Structs = new Dictionary<string, Func<string>>
    {
        // Skia
        ["GfxCodecFrameInfo"] = Compare<GfxCodecFrameInfo, S.SKCodecFrameInfo>,
        ["GfxColor"] = Compare<GfxColor, S.SKColor>,
        ["GfxColorF"] = Compare<GfxColorF, S.SKColorF>,
        ["GfxColorSpacePrimaries"] = Compare<GfxColorSpacePrimaries, S.SKColorSpacePrimaries>,
        ["GfxColorSpaceTransferFn"] = Compare<GfxColorSpaceTransferFn, S.SKColorSpaceTransferFn>,
        ["GfxColorSpaceXyz"] = Compare<GfxColorSpaceXyz, S.SKColorSpaceXyz>,
        ["GfxCubicResampler"] = Compare<GfxCubicResampler, S.SKCubicResampler>,
        ["GfxDocumentXpsOptions"] = Compare<GfxDocumentXpsOptions, S.SKDocumentXpsOptions>,
        ["GfxFontMetrics"] = Compare<GfxFontMetrics, S.SKFontMetrics>,
        ["GfxFontPaletteOverride"] = Compare<GfxFontPaletteOverride, S.SKFontPaletteOverride>,
        ["GfxFontVariationAxis"] = Compare<GfxFontVariationAxis, S.SKFontVariationAxis>,
        ["GfxFontVariationPositionCoordinate"] = Compare<GfxFontVariationPositionCoordinate, S.SKFontVariationPositionCoordinate>,
        ["GfxGpuContextOptions"] = Compare<GfxGpuContextOptions, S.SKGraphiteContextOptions>,
        ["GfxGpuSubmitInfo"] = Compare<GfxGpuSubmitInfo, S.SKGraphiteSubmitInfo>,
        ["GfxGpuVkTextureInfo"] = Compare<GfxGpuVkTextureInfo, S.SKGraphiteVkTextureInfo>,
        ["GfxHighContrastConfig"] = Compare<GfxHighContrastConfig, S.SKHighContrastConfig>,
        ["GfxJpegEncoderOptions"] = Compare<GfxJpegEncoderOptions, S.SKJpegEncoderOptions>,
        ["GfxMatrix"] = Compare<GfxMatrix, S.SKMatrix>,
        ["GfxMatrix44"] = Compare<GfxMatrix44, S.SKMatrix44>,
        ["GfxPngEncoderOptions"] = Compare<GfxPngEncoderOptions, S.SKPngEncoderOptions>,
        ["GfxPoint"] = Compare<GfxPoint, S.SKPoint>,
        ["GfxPoint3"] = Compare<GfxPoint3, S.SKPoint3>,
        ["GfxPointI"] = Compare<GfxPointI, S.SKPointI>,
        ["GfxRect"] = Compare<GfxRect, S.SKRect>,
        ["GfxRectI"] = Compare<GfxRectI, S.SKRectI>,
        ["GfxRotationScaleMatrix"] = Compare<GfxRotationScaleMatrix, S.SKRotationScaleMatrix>,
        ["GfxSamplingOptions"] = Compare<GfxSamplingOptions, S.SKSamplingOptions>,
        ["GfxSize"] = Compare<GfxSize, S.SKSize>,
        ["GfxSizeI"] = Compare<GfxSizeI, S.SKSizeI>,
        ["GfxWebpEncoderOptions"] = Compare<GfxWebpEncoderOptions, S.SKWebpEncoderOptions>,

        // Skottie
        ["AnimationBuilderStats"] = Compare<AnimationBuilderStats, S.Skottie.AnimationBuilderStats>,

        // HarfBuzz
        ["Feature"] = Compare<Feature, HB.Feature>,
        ["FontExtents"] = Compare<FontExtents, HB.FontExtents>,
        ["GlyphExtents"] = Compare<GlyphExtents, HB.GlyphExtents>,
        ["GlyphInfo"] = Compare<GlyphInfo, HB.GlyphInfo>,
        ["GlyphPosition"] = Compare<GlyphPosition, HB.GlyphPosition>,
        ["HBColor"] = Compare<HBColor, HB.HBColor>,
        ["OpenTypeVarAxisInfo"] = Compare<OpenTypeVarAxisInfo, HB.OpenTypeVarAxisInfo>,
        ["Variation"] = Compare<Variation, HB.Variation>,
    };

    private static readonly Dictionary<Type, Type> Enums = new Dictionary<Type, Type>
    {
        // Skia
        [typeof(GfxAlphaType)] = typeof(S.SKAlphaType),
        [typeof(GfxBitmapAllocFlags)] = typeof(S.SKBitmapAllocFlags),
        [typeof(GfxBlendMode)] = typeof(S.SKBlendMode),
        [typeof(GfxBlurStyle)] = typeof(S.SKBlurStyle),
        [typeof(GfxCanvasSaveLayerRecFlags)] = typeof(S.SKCanvasSaveLayerRecFlags),
        [typeof(GfxClipOperation)] = typeof(S.SKClipOperation),
        [typeof(GfxCodecAnimationBlend)] = typeof(S.SKCodecAnimationBlend),
        [typeof(GfxCodecAnimationDisposalMethod)] = typeof(S.SKCodecAnimationDisposalMethod),
        [typeof(GfxCodecResult)] = typeof(S.SKCodecResult),
        [typeof(GfxCodecScanlineOrder)] = typeof(S.SKCodecScanlineOrder),
        [typeof(GfxColorChannel)] = typeof(S.SKColorChannel),
        [typeof(GfxColorspacePrimariesCicp)] = typeof(S.SKColorspacePrimariesCicp),
        [typeof(GfxColorspaceTransferFnCicp)] = typeof(S.SKColorspaceTransferFnCicp),
        [typeof(GfxColorType)] = typeof(S.SKColorType),
        [typeof(GfxEncodedImageFormat)] = typeof(S.SKEncodedImageFormat),
        [typeof(GfxEncodedOrigin)] = typeof(S.SKEncodedOrigin),
        [typeof(GfxFilterMode)] = typeof(S.SKFilterMode),
        [typeof(GfxFontEdging)] = typeof(S.SKFontEdging),
        [typeof(GfxFontHinting)] = typeof(S.SKFontHinting),
        [typeof(GfxFontStyleSlant)] = typeof(S.SKFontStyleSlant),
        [typeof(GfxGpuBackend)] = typeof(S.SKGraphiteBackend),
        [typeof(GfxGpuInsertStatus)] = typeof(S.SKGraphiteInsertStatus),
        [typeof(GfxHighContrastConfigInvertStyle)] = typeof(S.SKHighContrastConfigInvertStyle),
        [typeof(GfxImageCachingHint)] = typeof(S.SKImageCachingHint),
        [typeof(GfxImageRescaleGamma)] = typeof(S.SKImageRescaleGamma),
        [typeof(GfxImageRescaleMode)] = typeof(S.SKImageRescaleMode),
        [typeof(GfxJpegEncoderAlphaOption)] = typeof(S.SKJpegEncoderAlphaOption),
        [typeof(GfxJpegEncoderDownsample)] = typeof(S.SKJpegEncoderDownsample),
        [typeof(GfxLatticeRectType)] = typeof(S.SKLatticeRectType),
        [typeof(GfxMeshMode)] = typeof(S.SKMeshMode),
        [typeof(GfxMeshSpecificationAttributeType)] = typeof(S.SKMeshSpecificationAttributeType),
        [typeof(GfxMeshSpecificationVaryingType)] = typeof(S.SKMeshSpecificationVaryingType),
        [typeof(GfxMipmapMode)] = typeof(S.SKMipmapMode),
        [typeof(GfxPaintStyle)] = typeof(S.SKPaintStyle),
        [typeof(GfxPath1DPathEffectStyle)] = typeof(S.SKPath1DPathEffectStyle),
        [typeof(GfxPathAddMode)] = typeof(S.SKPathAddMode),
        [typeof(GfxPathArcSize)] = typeof(S.SKPathArcSize),
        [typeof(GfxPathDirection)] = typeof(S.SKPathDirection),
        [typeof(GfxPathFillType)] = typeof(S.SKPathFillType),
        [typeof(GfxPathMeasureMatrixFlags)] = typeof(S.SKPathMeasureMatrixFlags),
        [typeof(GfxPathOp)] = typeof(S.SKPathOp),
        [typeof(GfxPathSegmentMask)] = typeof(S.SKPathSegmentMask),
        [typeof(GfxPathVerb)] = typeof(S.SKPathVerb),
        [typeof(GfxPixelGeometry)] = typeof(S.SKPixelGeometry),
        [typeof(GfxPngEncoderFilterFlags)] = typeof(S.SKPngEncoderFilterFlags),
        [typeof(GfxPointMode)] = typeof(S.SKPointMode),
        [typeof(GfxRegionOperation)] = typeof(S.SKRegionOperation),
        [typeof(GfxRoundRectCorner)] = typeof(S.SKRoundRectCorner),
        [typeof(GfxRoundRectType)] = typeof(S.SKRoundRectType),
        [typeof(GfxShaderTileMode)] = typeof(S.SKShaderTileMode),
        [typeof(GfxStrokeCap)] = typeof(S.SKStrokeCap),
        [typeof(GfxStrokeJoin)] = typeof(S.SKStrokeJoin),
        [typeof(GfxSurfacePropsFlags)] = typeof(S.SKSurfacePropsFlags),
        [typeof(GfxTextEncoding)] = typeof(S.SKTextEncoding),
        [typeof(GfxTrimPathEffectMode)] = typeof(S.SKTrimPathEffectMode),
        [typeof(GfxVertexMode)] = typeof(S.SKVertexMode),
        [typeof(GfxWebpEncoderCompression)] = typeof(S.SKWebpEncoderCompression),
        [typeof(GfxZeroInitialized)] = typeof(S.SKZeroInitialized),

        // Skottie
        [typeof(AnimationBuilderFlags)] = typeof(S.Skottie.AnimationBuilderFlags),
        [typeof(AnimationRenderFlags)] = typeof(S.Skottie.AnimationRenderFlags),

        // HarfBuzz
        [typeof(BufferFlags)] = typeof(HB.BufferFlags),
        [typeof(ClusterLevel)] = typeof(HB.ClusterLevel),
        [typeof(ContentType)] = typeof(HB.ContentType),
        [typeof(Direction)] = typeof(HB.Direction),
        [typeof(GlyphFlags)] = typeof(HB.GlyphFlags),
        [typeof(MemoryMode)] = typeof(HB.MemoryMode),
        [typeof(OpenTypeColorPaletteFlags)] = typeof(HB.OpenTypeColorPaletteFlags),
        [typeof(OpenTypeMetricsTag)] = typeof(HB.OpenTypeMetricsTag),
        [typeof(OpenTypeNameId)] = typeof(HB.OpenTypeNameId),
        [typeof(OpenTypeVarAxisFlags)] = typeof(HB.OpenTypeVarAxisFlags),
        [typeof(SerializeFlag)] = typeof(HB.SerializeFlag),
        [typeof(SerializeFormat)] = typeof(HB.SerializeFormat),
        [typeof(UnicodeCombiningClass)] = typeof(HB.UnicodeCombiningClass),
        [typeof(UnicodeGeneralCategory)] = typeof(HB.UnicodeGeneralCategory),
    };

    public static TheoryData<string> StructNames() => new TheoryData<string>(Structs.Keys);

    public static TheoryData<string> EnumNames() => new TheoryData<string>(Enums.Keys.Select(type => type.Name));

    [Theory]
    [MemberData(nameof(StructNames))]
    public void a_struct_has_the_same_layout_in_both_libraries(string name)
        => Structs[name]().Should().BeEmpty();

    [Theory]
    [MemberData(nameof(EnumNames))]
    public void an_enum_has_the_same_values_in_both_libraries(string name)
    {
        //Arrange
        (Type ours, Type theirs) = Enums.Single(pair => pair.Key.Name == name);

        //Act + Assert
        ValuesOf(ours).Should().Equal(ValuesOf(theirs).Select(value => value.Replace("Dawn", "WebGpu")).Order(StringComparer.Ordinal));
        Enum.GetUnderlyingType(ours).Should().Match<Type>(type => Marshal.SizeOf(type) == Marshal.SizeOf(Enum.GetUnderlyingType(theirs)));
    }

    private static string[] ValuesOf(Type type) =>
        Enum.GetNames(type).Select(name => name + " = " + Convert.ToInt64(Enum.Parse(type, name), CultureInfo.InvariantCulture)).Order(StringComparer.Ordinal).ToArray();

    // Fills the same bytes into both and reads them back through the public properties and fields that both have.
    private static string Compare<TOurs, TTheirs>()
        where TOurs : unmanaged
        where TTheirs : unmanaged
    {
        if (Unsafe.SizeOf<TOurs>() != Unsafe.SizeOf<TTheirs>()) return $"{Unsafe.SizeOf<TOurs>()} bytes, {Unsafe.SizeOf<TTheirs>()} bytes there";
        List<string> differences = new List<string>();
        int compared = 0;
        foreach (Func<int, int> word in new Func<int, int>[] { i => i + 1, i => BitConverter.SingleToInt32Bits((i * 1.25f) + 0.5f), i => i % 2, _ => 0 })
        {
            int[] words = Enumerable.Range(0, (Unsafe.SizeOf<TOurs>() + 3) / 4).Select(word).ToArray();
            ReadOnlySpan<byte> bytes = MemoryMarshal.AsBytes(words.AsSpan());
            compared += CompareMembers(MemoryMarshal.Read<TOurs>(bytes), MemoryMarshal.Read<TTheirs>(bytes), typeof(TOurs).Name, differences);
        }

        return compared == 0 ? "nothing to compare" : string.Join("; ", differences);
    }

    private static int CompareMembers(object ours, object theirs, string path, List<string> differences)
    {
        int compared = 0;
        foreach ((string name, Func<object, object> read) in MembersOf(ours.GetType()))
        {
            // A rectangle has another rectangle as a property, without end.
            if (read(ours)?.GetType() == ours.GetType()) continue;
            Func<object, object> readTheirs = MembersOf(theirs.GetType()).SingleOrDefault(member => member.Name == name).Read;
            if (readTheirs == null)
            {
                differences.Add($"{path}.{name} is missing there");
                continue;
            }

            object one = read(ours);
            object other = readTheirs(theirs);
            if (one != null && other != null && one.GetType().Namespace != "System" && !one.GetType().IsEnum) compared += CompareMembers(one, other, path + "." + name, differences);
            else if (Text(one) == Text(other)) compared++;
            else differences.Add($"{path}.{name} is {Text(one)}, {Text(other)} there");
        }

        return compared;
    }

    private static string Text(object value) => value switch
    {
        null => "null",
        Enum => Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
        float number => BitConverter.SingleToInt32Bits(number).ToString(CultureInfo.InvariantCulture),
        IEnumerable items and not string => string.Join(' ', items.Cast<object>().Select(Text)),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture),
    };

    private static IEnumerable<(string Name, Func<object, object> Read)> MembersOf(Type type) =>
        type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(property => property.CanRead && property.GetIndexParameters().Length == 0)
            .Select(property => (property.Name, (Func<object, object>)property.GetValue))
            .Concat(type.GetFields(BindingFlags.Public | BindingFlags.Instance).Select(field => (field.Name, (Func<object, object>)field.GetValue)));
}
