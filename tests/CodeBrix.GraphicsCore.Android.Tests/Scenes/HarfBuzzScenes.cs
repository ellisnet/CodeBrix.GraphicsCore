using System;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using CodeBrix.GraphicsCore.HarfBuzz;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Android.Tests.Scenes;

/// <summary>Text shaping without pictures: each scene returns the numbers and names it got, as text.</summary>
/// <remarks>Some call the operations directly, for arguments that the public API never passes.</remarks>
internal static unsafe class HarfBuzzScenes
{
    private const string Static = "content-font.ttf";
    private const string Variable = "Distortable.ttf";
    private const string Inter = "InterVariable.ttf";
    private const string Color = "test_glyphs-COLRv1.ttf";

    private static readonly Direction[] Directions = { Direction.LeftToRight, Direction.RightToLeft, Direction.TopToBottom, Direction.BottomToTop };

    [Scene]
    private static byte[] faces_and_their_tables() => Report(text =>
    {
        uint* tags = stackalloc uint[3];
        foreach (string file in new[] { Static, Variable, Inter, Color, "ReallyBigA.ttf" })
        {
            using Blob blob = Blob.FromFile(Scene.Content("fonts/" + file));
            text.Line(file, blob.Length, blob.FaceCount);
            using Face face = new Face(blob, 0);
            text.Line(face.Index, face.UnitsPerEm, face.GlyphCount, face.IsImmutable, face.HasVariationData, face.HasPalettes, face.HasColorLayers, face.HasColorPng, face.HasColorSvg);
            foreach (Tag tag in face.Tables.Append(Tag.Parse("zzzz")).Append(Tag.None))
            {
                using Blob table = face.ReferenceTable(tag);
                text.Line(tag, table.Length, table.IsImmutable, Convert.ToHexString(SHA256.HashData(table.AsSpan())));
            }

            uint count = 3;
            text.Line(HarfBuzzApi.hb_face_get_table_tags(face.Handle, 2, &count, tags), count, tags[0], tags[1], tags[2]);
            count = 3;
            text.Line(HarfBuzzApi.hb_face_get_table_tags(face.Handle, 1000, &count, tags), count, HarfBuzzApi.hb_face_get_table_tags(face.Handle, 0, null, null));
            face.Index = 1;
            face.UnitsPerEm = 500;
            face.GlyphCount = 7;
            face.MakeImmutable();
            text.Line(face.Index, face.UnitsPerEm, face.GlyphCount, face.IsImmutable);
        }

        text.Line(Face.Empty.GlyphCount, Face.Empty.UnitsPerEm, Face.Empty.IsImmutable, Face.Empty.Tables.Length);
        using Blob none = new Blob(IntPtr.Zero, 0, MemoryMode.ReadOnly);
        text.Line(none.FaceCount);
    });

    [Scene]
    private static byte[] variation_axes_and_instances() => Report(text =>
    {
        OpenTypeVarAxisInfo* infos = stackalloc OpenTypeVarAxisInfo[1];
        foreach (string file in new[] { Static, Variable, Inter })
        {
            using Face face = OpenFace(file);
            text.Line(file, face.VariationAxisCount, face.NamedInstanceCount);
            foreach (OpenTypeVarAxisInfo axis in face.VariationAxisInfos)
            {
                text.Line(axis.AxisIndex, (Tag)axis.Tag, axis.NameId, axis.Flags, axis.MinValue, axis.DefaultValue, axis.MaxValue, face.TryFindVariationAxis(axis.Tag, out OpenTypeVarAxisInfo found), found.Equals(axis));
            }

            text.Line(face.TryFindVariationAxis(Tag.Parse("zzzz"), out OpenTypeVarAxisInfo none), none.Tag);
            uint count = 1;
            text.Line(HarfBuzzApi.hb_ot_var_get_axis_infos(face.Handle, 1, &count, infos), count, count == 0 ? 0 : infos->Tag);
            for (int i = 0; i <= face.NamedInstanceCount; i++)
            {
                text.Line(i, face.GetNamedInstanceSubfamilyNameId(i), face.GetNamedInstancePostScriptNameId(i), face.GetNamedInstanceDesignCoordsCount(i));
                text.Line(face.GetNamedInstanceDesignCoords(i));
            }

            float[] few = new float[1];
            text.Line(face.GetNamedInstanceDesignCoords(0, few), few[0]);
        }
    });

    [Scene]
    private static byte[] color_palettes() => Report(text =>
    {
        foreach (string file in new[] { Static, Color })
        {
            using Face face = OpenFace(file);
            text.Line(file, face.PaletteCount);
            for (int i = 0; i <= face.PaletteCount; i++)
            {
                text.Line(i, face.GetPaletteFlags(i), face.GetPaletteNameId(i), face.GetPaletteColorNameId(i));
                text.Line(face.GetPaletteColors(i));
            }

            HBColor[] few = new HBColor[2];
            text.Line(face.GetPaletteColors(0, few), few[0], few[1]);
            uint count = 2;
            fixed (HBColor* colors = few) text.Line(HarfBuzzApi.hb_ot_color_palette_get_colors(face.Handle, 0, 3, &count, colors), count, few[0], few[1]);
        }
    });

    [Scene]
    private static byte[] metrics_of_fonts_and_glyphs() => Report(text =>
    {
        foreach (string file in new[] { Static, Variable, Inter })
        {
            using Font font = OpenFont(file);
            font.SetScale(3000, 2000);
            Describe(text, font);
            using Font child = new Font(font);
            child.SetScale(1500, 4000);
            Describe(text, child);
        }

        using Font empty = new Font(Face.Empty);
        Describe(text, empty);
    });

    [Scene]
    private static byte[] variations_of_a_font() => Report(text =>
    {
        foreach (string file in new[] { Variable, Inter })
        {
            using Face face = OpenFace(file);
            OpenTypeVarAxisInfo[] axes = face.VariationAxisInfos;
            foreach (Action<Font> vary in new Action<Font>[]
            {
                _ => { },
                font => font.SetVariations(axes.Select(axis => new Variation { Tag = axis.Tag, Value = (axis.MinValue + axis.MaxValue) / 2 }).ToArray()),
                font => font.SetVariationCoordsDesign(axes.Select(axis => axis.MaxValue).ToArray()),
                font => font.SetVariationCoordsNormalized(axes.Select((_, i) => 5000 - (i * 9000)).ToArray()),
                font => font.SetVariationNamedInstance(1),
                font => font.SetVariationNamedInstance(1000),
                font => font.SetVariations(ReadOnlySpan<Variation>.Empty),
            })
            {
                using Font font = new Font(face);
                vary(font);
                text.Line(font.VariationCoordsNormalized);
                int[] one = new int[1];
                text.Line(font.GetVariationCoordsNormalized(one), one[0], font.GetHorizontalGlyphAdvance(5), font.GetHorizontalGlyphAdvance(40));
                foreach (OpenTypeMetricsTag tag in Enum.GetValues<OpenTypeMetricsTag>())
                {
                    bool found = font.OpenTypeMetrics.TryGetPosition(tag, out int position);
                    text.Line(tag, found, position, font.OpenTypeMetrics.GetVariation(tag), font.OpenTypeMetrics.GetXVariation(tag), font.OpenTypeMetrics.GetYVariation(tag));
                }
            }
        }
    });

    [Scene]
    private static byte[] text_in_every_encoding() => Report(text =>
    {
        const string Sample = "Aé😀 שלום ffi";
        using Font font = OpenFont(Static);
        foreach (Action<Buffer> add in new Action<Buffer>[]
        {
            buffer => buffer.AddUtf8(Sample),
            buffer => buffer.AddUtf16(Sample),
            buffer => buffer.AddUtf16(Sample, 1, 5),
            buffer => buffer.AddUtf16("a\ud800b"),
            buffer => buffer.AddUtf32(Sample),
            buffer => buffer.AddUtf32(new uint[] { 'a', 0x110000, 0xD800, 'b' }, 1, 3),
            buffer => buffer.AddCodepoints(new uint[] { 'a', 0x110000, 0xD800, 'b' }),
            buffer => buffer.AddCodepoints(new uint[] { 'a', 'b', 'c', 'd' }, 1, 2),
            buffer =>
            {
                buffer.ContentType = ContentType.Unicode;
                buffer.Add('x', 7);
                buffer.Add('y', 9);
            },
        })
        {
            using Buffer buffer = new Buffer { ReplacementCodepoint = '?' };
            add(buffer);
            Describe(text, buffer);
            if (buffer.ContentType != ContentType.Unicode) continue;
            buffer.GuessSegmentProperties();
            text.Line(buffer.Direction, buffer.Script, buffer.ReplacementCodepoint);
            font.Shape(buffer);
            Describe(text, buffer);
        }
    });

    [Scene]
    private static byte[] properties_and_changes_of_a_buffer() => Report(text =>
    {
        using Font font = OpenFont(Static);
        using Buffer buffer = new Buffer();
        State(buffer);
        buffer.Flags = BufferFlags.BeginningOfText | BufferFlags.PreserveDefaultIgnorables | BufferFlags.ProduceUnsafeToConcat;
        buffer.ClusterLevel = ClusterLevel.Characters;
        buffer.InvisibleGlyph = 5;
        buffer.ReplacementCodepoint = 'R';
        buffer.Script = Script.Arabic;
        buffer.Direction = Direction.RightToLeft;
        buffer.ContentType = ContentType.Unicode;
        buffer.Language = new Language("FA_ir");
        State(buffer);
        text.Line(buffer.Language.Equals(new Language("fa-IR")), buffer.Language.Equals(new Language("en")));
        buffer.AddUtf8("سلام\u200c abc");
        using (Buffer more = new Buffer())
        {
            more.AddUtf8("0123456");
            buffer.Append(more, 2, 5);
            buffer.Append(more);
        }

        Describe(text, buffer);
        buffer.Reverse();
        Describe(text, buffer);
        buffer.ReverseRange(1, 4);
        Describe(text, buffer);
        buffer.ReverseClusters();
        Describe(text, buffer);
        buffer.Length = 6;
        Describe(text, buffer);
        font.Shape(buffer);
        Describe(text, buffer);
        buffer.NormalizeGlyphs();
        Describe(text, buffer);
        text.Line(HarfBuzzApi.hb_buffer_set_length(buffer.Handle, 9), buffer.Length);
        buffer.ClearContents();
        State(buffer);
        buffer.Reset();
        State(buffer);
        HarfBuzzApi.hb_buffer_set_language(buffer.Handle, IntPtr.Zero);
        text.Line(HarfBuzzApi.hb_buffer_get_language(buffer.Handle));

        void State(Buffer of) => text.Line(
            of.Length, of.ContentType, of.Direction, of.Script, of.Flags, of.ClusterLevel, of.InvisibleGlyph, of.ReplacementCodepoint, HarfBuzzApi.hb_buffer_get_language(of.Handle) != IntPtr.Zero);
    });

    [Scene]
    private static byte[] glyphs_as_text_and_back() => Report(text =>
    {
        using Font font = OpenFont(Static);
        using Buffer buffer = new Buffer();
        buffer.AddUtf8(string.Concat(Enumerable.Repeat("The quick brown fox AVATAR ", 20)));
        buffer.GuessSegmentProperties();
        font.Shape(buffer);
        text.Line(buffer.SerializeGlyphs());
        foreach (SerializeFormat format in new[] { SerializeFormat.Text, SerializeFormat.Json })
        {
            foreach (SerializeFlag flags in Enum.GetValues<SerializeFlag>()) text.Line(buffer.SerializeGlyphs(3, 60, font, format, flags));
            string all = buffer.SerializeGlyphs(font, format, SerializeFlag.Default);
            text.Line(all);
            foreach (string input in new[] { all, "[A=0+100|B=1", "nonsense(" })
            {
                using Buffer back = new Buffer();
                back.DeserializeGlyphs(input, font, format);
                Describe(text, back);
            }
        }

        // Not enough room: as many whole glyphs as fit, and the caller goes on from there.
        byte* memory = stackalloc byte[200];
        foreach (uint size in new uint[] { 0, 1, 5, 20, 60, 61, 62, 63, 64, 65, 66, 67, 200 })
        {
            foreach ((uint start, uint end) in new (uint, uint)[] { (0, 4), (0, 500), (2, 5), (490, 9000), (7, 7), (9000, 9001) })
            {
                uint consumed = 77;
                uint count = HarfBuzzApi.hb_buffer_serialize_glyphs(buffer.Handle, start, end, memory, size, &consumed, font.Handle, SerializeFormat.Text, SerializeFlag.Default);
                text.Line(size, start, end, count, consumed, size == 0 ? "" : Marshal.PtrToStringUTF8((IntPtr)memory));
            }
        }

        text.Line(HarfBuzzApi.hb_buffer_serialize_glyphs(buffer.Handle, 0, 5, memory, 200, null, IntPtr.Zero, SerializeFormat.Invalid, SerializeFlag.Default), memory[0]);
    });

    [Scene]
    private static byte[] unicode_functions() => Report(text =>
    {
        foreach (UnicodeFunctions functions in new[] { UnicodeFunctions.Default, UnicodeFunctions.Empty })
        {
            text.Line(functions.IsImmutable);
            for (uint c = 0; c < 0x3000; c += c < 0x700 ? 1u : 13u)
            {
                bool decomposed = functions.TryDecompose(c, out uint a, out uint b);
                bool composed = functions.TryCompose(a, b, out uint ab);
                text.Line(c, functions.GetCombiningClass(c), functions.GetGeneralCategory(c), functions.GetMirroring(c), functions.GetScript(c), decomposed, a, b, composed, ab);
            }
        }
    });

    [Scene]
    private static byte[] unicode_functions_of_the_application() => Report(text =>
    {
        using Font font = OpenFont(Static);
        int released = 0;
        using (Buffer buffer = new Buffer())
        {
            using (UnicodeFunctions parent = new UnicodeFunctions(UnicodeFunctions.Default))
            {
                parent.SetScriptDelegate((_, c) => c == 'x' ? Script.Hebrew : Script.Latin, () => released++);
                parent.SetMirroringDelegate((_, c) => c == '(' ? 'M' : c, () => released++);
                using UnicodeFunctions child = new UnicodeFunctions(parent);
                using UnicodeFunctions late = new UnicodeFunctions(parent);
                late.SetGeneralCategoryDelegate((_, c) => c == '1' ? UnicodeGeneralCategory.NonSpacingMark : UnicodeGeneralCategory.OtherLetter, () => released++);
                late.SetCombiningClassDelegate((_, c) => c == '1' ? UnicodeCombiningClass.Above : UnicodeCombiningClass.NotReordered);
                late.SetComposeDelegate((UnicodeFunctions _, uint a, uint b, out uint ab) =>
                {
                    ab = a + 1;
                    return b == '1';
                });
                late.SetDecomposeDelegate((UnicodeFunctions _, uint ab, out uint a, out uint b) =>
                {
                    (a, b) = (ab - 1, '1');
                    return ab == 'B';
                });
                foreach (UnicodeFunctions functions in new[] { parent, child, late })
                {
                    foreach (uint c in "x(1B") text.Line(functions.GetScript(c), functions.GetMirroring(c), functions.GetGeneralCategory(c), functions.GetCombiningClass(c));
                    text.Line(functions.TryCompose('A', '1', out uint composed), composed, functions.TryDecompose('B', out uint first, out uint second), first, second);
                }

                late.MakeImmutable();
                text.Line(late.IsImmutable, parent.IsImmutable, released);
                buffer.UnicodeFunctions = late;
                text.Line(buffer.UnicodeFunctions.Handle == late.Handle);
            }

            // The buffer keeps them alive.
            text.Line(released);
            buffer.AddUtf8("xa(b)A1B");
            buffer.GuessSegmentProperties();
            text.Line(buffer.Script, buffer.Direction);
            font.Shape(buffer);
            Describe(text, buffer);
        }

        text.Line(released);
    });

    [Scene]
    private static byte[] font_functions_of_the_application() => Report(text =>
    {
        int released = 0;
        using (Font font = OpenFont(Static))
        using (Font child = new Font(font))
        {
            using (FontFunctions functions = new FontFunctions())
            {
                functions.SetHorizontalFontExtentsDelegate((Font _, object data, out FontExtents extents) => Extents((int)data, out extents), () => released++);
                functions.SetVerticalFontExtentsDelegate((Font _, object data, out FontExtents extents) => Extents(-(int)data, out extents));
                functions.SetNominalGlyphDelegate((Font _, object _, uint c, out uint glyph) => (glyph = c + 1) != 'b');
                functions.SetVariationGlyphDelegate((Font _, object _, uint c, uint selector, out uint glyph) => (glyph = c + selector) != 'b');
                functions.SetHorizontalGlyphAdvanceDelegate((_, data, glyph) => (int)data * (int)glyph);
                functions.SetVerticalGlyphAdvanceDelegate((_, data, glyph) => -(int)data * (int)glyph);
                functions.SetHorizontalGlyphOriginDelegate((Font _, object _, uint glyph, out int x, out int y) =>
                {
                    (x, y) = ((int)glyph, 3);
                    return true;
                });
                functions.SetVerticalGlyphOriginDelegate((Font _, object _, uint glyph, out int x, out int y) =>
                {
                    (x, y) = ((int)glyph, 4);
                    return true;
                });
                functions.SetHorizontalGlyphKerningDelegate((_, _, first, second) => (int)(first - second));
                functions.SetGlyphExtentsDelegate((Font _, object _, uint glyph, out GlyphExtents extents) =>
                {
                    extents = new GlyphExtents { XBearing = 1, YBearing = (int)glyph, Width = 300, Height = -400 };
                    return true;
                });
                functions.SetGlyphContourPointDelegate((Font _, object _, uint glyph, uint point, out int x, out int y) =>
                {
                    (x, y) = ((int)glyph, (int)point);
                    return point < 2;
                });
                functions.SetGlyphNameDelegate((Font _, object _, uint glyph, out string name) =>
                {
                    name = ((char)glyph).ToString();
                    return glyph < 128;
                });
                functions.SetGlyphFromNameDelegate((Font _, object _, string name, out uint glyph) =>
                {
                    glyph = name[0];
                    return true;
                });
                text.Line(functions.IsImmutable);
                functions.MakeImmutable();
                text.Line(functions.IsImmutable);
                font.SetFontFunctions(functions, 11, () => released += 10);
            }

            // The fonts keep them alive.
            text.Line(released);
            Describe(text, font);
            child.SetScale(4096, 1024);
            Describe(text, child);
            using Buffer buffer = new Buffer();
            buffer.AddUtf8("Functions");
            buffer.GuessSegmentProperties();
            font.Shape(buffer);
            Describe(text, buffer);
        }

        text.Line(released);
        text.Line(FontFunctions.Empty.IsImmutable);

        static bool Extents(int data, out FontExtents extents)
        {
            extents = new FontExtents { Ascender = data * 100, Descender = data * -20, LineGap = data };
            return true;
        }
    });

    [Scene]
    private static byte[] native_font_functions() => Report(text =>
    {
        byte* name = stackalloc byte[9];
        int* advances = stackalloc int[9];
        uint* glyphs = stackalloc uint[] { 3, 0, 9, 0, 27, 0 };
        foreach (bool many in new[] { false, true })
        {
            using Font font = OpenFont(Static);
            using FontFunctions functions = new FontFunctions();
            void* data = (void*)1000;
            void* fontData = (void*)7;
            if (many)
            {
                HarfBuzzApi.hb_font_funcs_set_nominal_glyphs_func(functions.Handle, (delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint*, uint, uint*, uint, void*, uint>)&NominalGlyphs, data, null);
                HarfBuzzApi.hb_font_funcs_set_glyph_h_advances_func(functions.Handle, (delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint*, uint, int*, uint, void*, void>)&Advances, data, null);
                HarfBuzzApi.hb_font_funcs_set_glyph_v_advances_func(functions.Handle, (delegate* unmanaged[Cdecl]<IntPtr, void*, uint, uint*, uint, int*, uint, void*, void>)&Advances, data, null);
            }

            HarfBuzzApi.hb_font_funcs_set_glyph_name_func(functions.Handle, (delegate* unmanaged[Cdecl]<IntPtr, void*, uint, byte*, uint, void*, int>)&GlyphName, data, null);
            HarfBuzzApi.hb_font_funcs_set_glyph_from_name_func(functions.Handle, (delegate* unmanaged[Cdecl]<IntPtr, void*, byte*, int, uint*, void*, int>)&GlyphFromName, data, null);
            HarfBuzzApi.hb_font_set_funcs(font.Handle, functions.Handle, fontData, null);
            HarfBuzzApi.hb_font_get_glyph_h_advances(font.Handle, 3, glyphs, 8, advances, 12);
            text.Line(advances[0], advances[1], advances[3], advances[6]);
            HarfBuzzApi.hb_font_get_glyph_v_advances(font.Handle, 3, glyphs, 8, advances, 12);
            text.Line(advances[0], advances[1], advances[3], advances[6]);
            HarfBuzzApi.hb_font_get_glyph_advances_for_direction(font.Handle, Direction.RightToLeft, 3, glyphs, 8, advances, 12);
            text.Line(advances[0], advances[1], advances[3], advances[6]);
            foreach (uint glyph in new uint[] { 0, 7, 12345678 })
            {
                text.Line(HarfBuzzApi.hb_font_get_glyph_name(font.Handle, glyph, name, 9), Marshal.PtrToStringUTF8((IntPtr)name));
                text.Line(font.TryGetGlyphName(glyph, out string whole), whole, font.GlyphToString(glyph));
            }

            uint found = 0;
            foreach (string input in new[] { "g7", "glyph-123", "x" })
            {
                text.Line(font.TryGetGlyphFromName(input, out found), found, font.TryGetGlyphFromString(input, out found), found);
                text.Line(HarfBuzzApi.hb_font_get_glyph_from_name(font.Handle, input, 1, &found), found);
            }

            foreach (Direction direction in Directions)
            {
                using Buffer buffer = new Buffer();
                buffer.AddUtf8("Many glyphs");
                buffer.GuessSegmentProperties();
                buffer.Direction = direction;
                font.Shape(buffer);
                Describe(text, buffer);
            }
        }
    });

    [Scene]
    private static byte[] a_face_whose_tables_come_from_the_application() => Report(text =>
    {
        using Face source = OpenFace(Inter);
        int asked = 0;
        int released = 0;
        using (Face face = new Face((_, tag) =>
        {
            asked++;
            return source.ReferenceTable(tag);
        }, () => released++))
        {
            text.Line(asked, face.Tables.Length, face.UnitsPerEm, face.GlyphCount, face.VariationAxisCount);
            using (Blob table = face.ReferenceTable(Tag.Parse("GSUB"))) text.Line(table.Length, Convert.ToHexString(SHA256.HashData(table.AsSpan())));
            using Font font = new Font(face);
            face.Dispose();
            text.Line(released);
            using Buffer buffer = new Buffer();
            buffer.AddUtf8("AVATAR -> ffi");
            buffer.GuessSegmentProperties();
            font.Shape(buffer, new Feature(Tag.Parse("zero")), Feature.Parse("kern=0"));
            Describe(text, buffer);
        }

        text.Line(released);
    });

    [Scene]
    private static byte[] features_scripts_and_languages() => Report(text =>
    {
        foreach (string input in new[] { "kern", "-liga", "+aalt=2", "ss01[3:5]", "abcd[7]=3", "a very long feature", "", "smcp off" })
        {
            bool parsed = Feature.TryParse(input, out Feature feature);
            text.Line(input, parsed, feature.Tag, feature.Value, feature.Start, feature.End, feature.ToString());
        }

        Feature value = new Feature(Tag.Parse("kern"), 12345, 1000, 2000);
        byte* memory = stackalloc byte[8];
        HarfBuzzApi.hb_feature_to_string(&value, memory, 8);
        text.Line(Marshal.PtrToStringUTF8((IntPtr)memory), HarfBuzzApi.hb_feature_from_string("liga=0x", 4, &value), value.Tag, value.Value);
        foreach (string input in new[] { "Latn", "arab", "HEBR", "Zzzz", "Qaai", "x", "", null }) text.Line(input, Script.Parse(input), Script.Parse(input).HorizontalDirection);
        text.Line(HarfBuzzApi.hb_script_from_string("Latnxx", 4));
        foreach (string input in new[] { "en", "EN_us", "zh-Hant-HK", "" }) text.Line(input, new Language(input).Name, new Language(input).Equals(new Language(input.ToUpperInvariant())));
        text.Line(new Language(new CultureInfo("de-CH")).Name, HarfBuzzApi.hb_language_from_string("en-US", 2) == HarfBuzzApi.hb_language_from_string("en", -1));
        text.Line(Language.Default.Equals(Language.Default));
        using Font font = OpenFont(Static);
        text.Line(string.Join(' ', font.SupportedShapers));
    });

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static uint NominalGlyphs(IntPtr font, void* fontData, uint count, uint* firstUnicode, uint unicodeStride, uint* firstGlyph, uint glyphStride, void* data)
    {
        for (uint i = 0; i < count; i++)
        {
            uint unicode = *(uint*)((byte*)firstUnicode + (i * unicodeStride));
            if (unicode == 'y') return i;
            *(uint*)((byte*)firstGlyph + (i * glyphStride)) = unicode + (uint)fontData;
        }

        return count;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void Advances(IntPtr font, void* fontData, uint count, uint* firstGlyph, uint glyphStride, int* firstAdvance, uint advanceStride, void* data)
    {
        for (uint i = 0; i < count; i++) *(int*)((byte*)firstAdvance + (i * advanceStride)) = (int)data + ((int)fontData * (int)*(uint*)((byte*)firstGlyph + (i * glyphStride)));
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int GlyphName(IntPtr font, void* fontData, uint glyph, byte* name, uint size, void* data)
    {
        if (glyph == 0) return 0;
        byte[] text = Encoding.UTF8.GetBytes("glyph-" + glyph.ToString(CultureInfo.InvariantCulture) + "\0");
        text.AsSpan(0, Math.Min(text.Length, (int)size)).CopyTo(new Span<byte>(name, (int)size));
        if (text.Length > size) name[size - 1] = 0;
        return 1;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static int GlyphFromName(IntPtr font, void* fontData, byte* name, int length, uint* glyph, void* data)
    {
        *glyph = (uint)length;
        for (int i = 0; i < length; i++) *glyph = (*glyph * 31) + name[i];
        return length > 1 ? 1 : 0;
    }

    private static Face OpenFace(string file)
    {
        using Blob blob = Blob.FromFile(Scene.Content("fonts/" + file));
        return new Face(blob, 0);
    }

    private static Font OpenFont(string file)
    {
        using Face face = OpenFace(file);
        return new Font(face);
    }

    private static void Describe(Lines text, Font font)
    {
        font.GetScale(out int scaleX, out int scaleY);
        text.Line(scaleX, scaleY, font.TryGetHorizontalFontExtents(out FontExtents horizontal), horizontal.Ascender, horizontal.Descender, horizontal.LineGap);
        text.Line(font.TryGetVerticalFontExtents(out FontExtents vertical), vertical.Ascender, vertical.Descender, vertical.LineGap);
        foreach (Direction direction in Directions)
        {
            FontExtents extents = font.GetFontExtentsForDirection(direction);
            text.Line(direction, extents.Ascender, extents.Descender, extents.LineGap);
        }

        foreach (uint c in "Aaé\u4e00")
        {
            text.Line(c, font.TryGetNominalGlyph(c, out uint nominal), nominal, font.TryGetVariationGlyph(c, 0xFE0F, out uint variation), variation, font.TryGetGlyph(c, 0, out uint glyph), glyph, font.TryGetGlyph(c, 0xFE0F, out glyph), glyph);
        }

        uint[] glyphs = { 0, 1, 3, 36, 40, 68, 90, 60000 };
        text.Line(font.GetHorizontalGlyphAdvances(glyphs));
        text.Line(font.GetVerticalGlyphAdvances(glyphs));
        foreach (Direction direction in Directions) text.Line(font.GetGlyphAdvancesForDirection(glyphs, direction));
        foreach (uint glyph in glyphs)
        {
            text.Line(glyph, font.GetHorizontalGlyphAdvance(glyph), font.GetVerticalGlyphAdvance(glyph), font.GetHorizontalGlyphKerning(glyph, 57));
            text.Line(font.TryGetHorizontalGlyphOrigin(glyph, out int x, out int y), x, y, font.TryGetVerticalGlyphOrigin(glyph, out x, out y), x, y);
            text.Line(font.TryGetGlyphExtents(glyph, out GlyphExtents extents), extents.XBearing, extents.YBearing, extents.Width, extents.Height);
            text.Line(font.TryGetGlyphContourPoint(glyph, 1, out x, out y), x, y);
            foreach (Direction direction in Directions)
            {
                font.GetGlyphAdvanceForDirection(glyph, direction, out x, out y);
                text.Line(direction, x, y, font.TryGetGlyphContourPointForOrigin(glyph, 1, direction, out x, out y), x, y);
            }

            bool named = font.TryGetGlyphName(glyph, out string name);
            text.Line(named, name, font.GlyphToString(glyph));
        }

        foreach (string name in new[] { "A", "eacute", "gid7", "uni0041", "no such glyph" })
        {
            text.Line(name, font.TryGetGlyphFromName(name, out uint glyph), glyph, font.TryGetGlyphFromString(name, out glyph), glyph);
        }
    }

    private static void Describe(Lines text, Buffer buffer)
    {
        text.Line(buffer.Length, buffer.ContentType, buffer.Direction);
        text.Line(buffer.GlyphInfos.Select(info => info.Codepoint + "/" + info.Cluster + "/" + (uint)info.GlyphFlags));
        if (buffer.ContentType == ContentType.Glyphs) text.Line(buffer.GlyphPositions.Select(position => $"{position.XAdvance},{position.YAdvance},{position.XOffset},{position.YOffset}"));
    }

    private static byte[] Report(Action<Lines> write)
    {
        Lines text = new Lines();
        write(text);
        return Encoding.UTF8.GetBytes(text.ToString());
    }

    private sealed class Lines
    {
        private readonly StringBuilder text = new StringBuilder();

        public void Line(params object[] values)
        {
            foreach (object value in values) text.Append(Convert.ToString(value, CultureInfo.InvariantCulture)).Append(' ');
            text.Append('\n');
        }

        public void Line<T>(System.Collections.Generic.IEnumerable<T> values) => Line(values.Cast<object>().ToArray());

        public override string ToString() => text.ToString();
    }
}
