using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Android.Tests.Scenes;
using CodeBrix.GraphicsCore.HarfBuzz;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>What the HarfBuzz scenes cannot show: handles, the lifetime of callbacks, and threads.</summary>
[Collection(nameof(RunAloneCollection))]
public class HarfBuzzOperationTests
{
    [ThreadStatic]
    private static List<(IntPtr Object, IntPtr FontData, IntPtr Data)> received;

    [Fact]
    public unsafe void a_font_function_gets_the_font_and_both_kinds_of_data()
    {
        //Arrange
        received = new List<(IntPtr, IntPtr, IntPtr)>();
        using Font font = OpenFont();
        using FontFunctions functions = new FontFunctions();
        HarfBuzzApi.hb_font_funcs_set_glyph_h_advance_func(functions.Handle, (delegate* unmanaged[Cdecl]<IntPtr, void*, uint, void*, int>)&Advance, (void*)111, null);
        HarfBuzzApi.hb_font_set_funcs(font.Handle, functions.Handle, (void*)222, null);

        //Act
        int advance = font.GetHorizontalGlyphAdvance(5);

        //Assert
        advance.Should().Be(50);
        received.Should().Equal((font.Handle, (IntPtr)222, (IntPtr)111));
    }

    [Fact]
    public unsafe void a_unicode_function_gets_its_object_and_its_data()
    {
        //Arrange
        received = new List<(IntPtr, IntPtr, IntPtr)>();
        using UnicodeFunctions functions = new UnicodeFunctions(UnicodeFunctions.Default);
        HarfBuzzApi.hb_unicode_funcs_set_mirroring_func(functions.Handle, (delegate* unmanaged[Cdecl]<IntPtr, uint, void*, uint>)&Mirror, (void*)333, null);

        //Act
        int mirrored = functions.GetMirroring('a');

        //Assert
        mirrored.Should().Be('b');
        received.Should().Equal((functions.Handle, IntPtr.Zero, (IntPtr)333));
    }

    [Fact]
    public void delegates_for_many_glyphs_are_right_when_a_buffer_is_shaped()
    {
        //Arrange
        using Font font = OpenFont();
        using FontFunctions functions = new FontFunctions();
        functions.SetNominalGlyphsDelegate((_, _, count, characters, glyphs) =>
        {
            characters[..(int)count].CopyTo(glyphs);
            return count;
        });
        functions.SetHorizontalGlyphAdvancesDelegate((_, _, count, glyphs, advances) =>
        {
            for (int i = 0; i < count; i++) advances[i] = (int)glyphs[i] * 10;
        });
        font.SetFontFunctions(functions);

        //Act
        using Buffer buffer = Shape(font, "abcd");

        //Assert
        buffer.GlyphInfos.Select(info => info.Codepoint).Should().Equal(97u, 98u, 99u, 100u);
        buffer.GlyphPositions.Select(position => position.XAdvance).Should().Equal(970, 980, 990, 1000);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void of_functions_for_one_and_for_many_glyphs_the_one_for_one_is_used(bool manyFirst)
    {
        //Arrange
        int releasedOne = 0;
        int releasedMany = 0;
        Font font = OpenFont();
        FontFunctions functions = new FontFunctions();
        if (manyFirst) SetMany();
        functions.SetHorizontalGlyphAdvanceDelegate((_, _, _) => 1, () => releasedOne++);
        functions.SetVerticalGlyphAdvanceDelegate((_, _, _) => 1, () => releasedOne++);
        functions.SetNominalGlyphDelegate((Font _, object _, uint _, out uint glyph) => (glyph = 1) == 1, () => releasedOne++);
        if (!manyFirst) SetMany();
        font.SetFontFunctions(functions);

        //Act
        int[] horizontal = font.GetHorizontalGlyphAdvances(new uint[] { 5, 6 });
        int[] vertical = font.GetVerticalGlyphAdvances(new uint[] { 5, 6 });
        font.TryGetNominalGlyph('a', out uint nominal);
        int releasedBefore = releasedOne;
        functions.Dispose();
        font.Dispose();

        //Assert
        horizontal.Should().Equal(1, 1);
        vertical.Should().Equal(1, 1);
        nominal.Should().Be(1);
        releasedBefore.Should().Be(0);
        releasedOne.Should().Be(3);
        releasedMany.Should().Be(3);

        void SetMany()
        {
            functions.SetHorizontalGlyphAdvancesDelegate((_, _, _, _, advances) => advances.Fill(2), () => releasedMany++);
            functions.SetVerticalGlyphAdvancesDelegate((_, _, _, _, advances) => advances.Fill(2), () => releasedMany++);
            functions.SetNominalGlyphsDelegate((_, _, count, _, glyphs) =>
            {
                glyphs.Fill(2);
                return count;
            }, () => releasedMany++);
        }
    }

    [Fact]
    public void a_font_function_that_is_replaced_is_released_at_once()
    {
        //Arrange
        List<string> released = new List<string>();
        using FontFunctions functions = new FontFunctions();
        functions.SetHorizontalGlyphKerningDelegate((_, _, _, _) => 1, () => released.Add("first"));

        //Act
        functions.SetHorizontalGlyphKerningDelegate((_, _, _, _) => 2, () => released.Add("second"));
        string[] before = released.ToArray();
        functions.Dispose();

        //Assert
        before.Should().Equal("first");
        released.Should().Equal("first", "second");
    }

    [Fact]
    public void callbacks_live_as_long_as_harfbuzz_needs_them_and_no_longer()
    {
        //Arrange
        (Font font, Buffer buffer, WeakReference[] targets) = Create();

        //Act
        Collect();
        bool[] aliveBefore = targets.Select(target => target.IsAlive).ToArray();
        buffer.AddUtf8("abc");
        buffer.GuessSegmentProperties();
        font.Shape(buffer);
        int[] advances = buffer.GlyphPositions.Select(position => position.XAdvance).ToArray();
        Script script = buffer.Script;
        font.Dispose();
        buffer.Dispose();
        Collect();

        //Assert
        aliveBefore.Should().Equal(true, true, true);
        advances.Should().Equal(77, 77, 77);
        script.Should().Be(Script.Greek);
        targets.Select(target => target.IsAlive).Should().Equal(false, false, false);

        [MethodImpl(MethodImplOptions.NoInlining)]
        static (Font, Buffer, WeakReference[]) Create()
        {
            Holder advance = new Holder(77);
            Holder script = new Holder(0);
            Holder tables = new Holder(0);
            Face source = OpenFace();
            using Face face = new Face((_, tag) => tables.Value == 0 ? source.ReferenceTable(tag) : null, () => source.Dispose());
            Font font = new Font(face);
            using FontFunctions functions = new FontFunctions();
            functions.SetHorizontalGlyphAdvanceDelegate((_, _, _) => advance.Value);
            font.SetFontFunctions(functions);
            using UnicodeFunctions unicode = new UnicodeFunctions(UnicodeFunctions.Default);
            unicode.SetScriptDelegate((_, _) => script.Value == 0 ? Script.Greek : Script.Latin);
            Buffer buffer = new Buffer { UnicodeFunctions = unicode };
            return (font, buffer, new[] { new WeakReference(advance), new WeakReference(script), new WeakReference(tables) });
        }
    }

    [Fact]
    public async Task callbacks_work_on_many_threads()
    {
        //Arrange
        int asked = 0;
        using Face source = OpenFace();
        source.MakeImmutable();
        using Face face = new Face((_, tag) =>
        {
            Interlocked.Increment(ref asked);
            return source.ReferenceTable(tag);
        });
        using Font font = new Font(face);
        using FontFunctions functions = new FontFunctions();
        functions.SetNominalGlyphDelegate((Font _, object data, uint character, out uint glyph) =>
        {
            glyph = character + (uint)(int)data;
            return true;
        });
        functions.SetHorizontalGlyphAdvancesDelegate((_, data, count, glyphs, advances) =>
        {
            for (int i = 0; i < count; i++) advances[i] = (int)glyphs[i] * (int)data;
        });
        functions.MakeImmutable();
        font.SetFontFunctions(functions, 3);
        using UnicodeFunctions unicode = new UnicodeFunctions(UnicodeFunctions.Default);
        unicode.SetScriptDelegate((_, _) => Script.Latin);
        unicode.MakeImmutable();
        HashSet<int> threads = new HashSet<int>();

        //Act
        string[] results = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Factory.StartNew(
            () =>
            {
                lock (threads) threads.Add(Environment.CurrentManagedThreadId);
                string last = null;
                for (int i = 0; i < 300; i++)
                {
                    using Buffer buffer = new Buffer { UnicodeFunctions = unicode, Language = new Language("en") };
                    buffer.AddUtf8("abc");
                    buffer.GuessSegmentProperties();
                    font.Shape(buffer);
                    using Blob table = face.ReferenceTable(Tag.Parse("head"));
                    last = string.Join(' ', buffer.GlyphInfos.Select(info => info.Codepoint)) + " / " + string.Join(' ', buffer.GlyphPositions.Select(position => position.XAdvance)) + " / " + table.Length;
                }

                return last;
            },
            TestContext.Current.CancellationToken, TaskCreationOptions.LongRunning, TaskScheduler.Default)));

        //Assert
        results.Should().AllBe("100 101 102 / 300 303 306 / 54");
        threads.Should().HaveCount(8);
        asked.Should().BeGreaterThan(2400);
    }

    [Fact]
    public unsafe void a_table_of_a_face_is_the_blob_the_application_returned()
    {
        //Arrange
        int released = 0;
        byte[] bytes = { 1, 2, 3 };
        List<IntPtr> returned = new List<IntPtr>();
        Face face = new Face((_, tag) =>
        {
            if (tag != Tag.Parse("abcd")) return null;
            fixed (byte* data = bytes)
            {
                Blob blob = new Blob((IntPtr)data, 3, MemoryMode.Duplicate, () => released++);
                returned.Add(blob.Handle);
                return blob;
            }
        });

        //Act
        Blob first = face.ReferenceTable(Tag.Parse("abcd"));
        Blob second = face.ReferenceTable(Tag.Parse("abcd"));
        Blob missing = face.ReferenceTable(Tag.Parse("none"));
        IntPtr[] handles = { first.Handle, second.Handle };
        face.Dispose();
        byte[] read = first.AsSpan().ToArray();
        int references = HandleTable.ReferenceCount(first.Handle);
        first.Dispose();
        second.Dispose();
        Action use = () => HandleTable.Get<HarfBuzzSharp.Blob>(handles[0]);

        //Assert
        handles.Should().Equal(returned);
        read.Should().Equal(bytes);
        references.Should().Be(1);
        missing.Handle.Should().Be(Blob.Empty.Handle);
        use.Should().Throw<ObjectDisposedException>();
        released.Should().Be(2);
    }

    [Fact]
    public void a_buffer_returns_the_unicode_functions_it_was_given()
    {
        //Arrange
        Buffer buffer = new Buffer();
        IntPtr initial = buffer.UnicodeFunctions.Handle;
        UnicodeFunctions functions = new UnicodeFunctions(UnicodeFunctions.Default);
        IntPtr handle = functions.Handle;

        //Act
        buffer.UnicodeFunctions = functions;
        functions.Dispose();
        IntPtr given = buffer.UnicodeFunctions.Handle;
        int references = HandleTable.ReferenceCount(handle);
        buffer.Reset();
        IntPtr afterReset = buffer.UnicodeFunctions.Handle;
        buffer.UnicodeFunctions = UnicodeFunctions.Empty;
        IntPtr empty = buffer.UnicodeFunctions.Handle;
        buffer.Dispose();
        Action use = () => HandleTable.Get<object>(handle);

        //Assert
        initial.Should().Be(UnicodeFunctions.Default.Handle);
        given.Should().Be(handle);
        references.Should().Be(1);
        afterReset.Should().Be(initial);
        empty.Should().Be(UnicodeFunctions.Empty.Handle);
        use.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public unsafe void a_language_has_one_handle_wherever_it_comes_from()
    {
        //Arrange
        using Buffer buffer = new Buffer();
        buffer.AddUtf8("abc");
        buffer.GuessSegmentProperties();

        //Act
        IntPtr guessed = buffer.Language.Handle;
        buffer.Language = new Language("zh-hant");
        IntPtr set = buffer.Language.Handle;
        void* name = HarfBuzzApi.hb_language_to_string(set);

        //Assert
        guessed.Should().Be(Language.Default.Handle);
        set.Should().Be(new Language("zh_Hant").Handle);
        Marshal.PtrToStringUTF8((IntPtr)name).Should().Be("zh-hant");
        ((IntPtr)HarfBuzzApi.hb_language_to_string(new Language("zh-hant").Handle)).Should().Be((IntPtr)name);
        HarfBuzzApi.hb_language_from_string("", -1).Should().Be(IntPtr.Zero);
        ((IntPtr)HarfBuzzApi.hb_language_to_string(IntPtr.Zero)).Should().Be(IntPtr.Zero);
    }

    [Fact]
    public unsafe void the_coordinates_of_a_font_stay_where_they_are_until_they_change()
    {
        //Arrange
        using Blob blob = Blob.FromFile(Scene.Content("fonts/Distortable.ttf"));
        using Face face = new Face(blob, 0);
        using Font font = new Font(face);
        font.SetVariationCoordsNormalized(new[] { 1234 });
        uint length;

        //Act
        int* first = HarfBuzzApi.hb_font_get_var_coords_normalized(font.Handle, &length);
        Collect();
        int* second = HarfBuzzApi.hb_font_get_var_coords_normalized(font.Handle, &length);
        int before = *first;
        font.SetVariationCoordsNormalized(new[] { 5000 });
        int after = *HarfBuzzApi.hb_font_get_var_coords_normalized(font.Handle, null);

        //Assert
        ((IntPtr)second).Should().Be((IntPtr)first);
        length.Should().Be(1);
        before.Should().Be(1234);
        after.Should().Be(5000);
    }

    [Fact]
    public void the_end_of_the_text_that_glyphs_are_read_from_is_not_supported()
    {
        //Arrange
        using Buffer buffer = new Buffer();

        //Act
        Action act = () => Deserialize(buffer);

        //Assert
        act.Should().Throw<PlatformNotSupportedException>().WithMessage("*hb_buffer_deserialize_glyphs*");
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static unsafe int Advance(IntPtr font, void* fontData, uint glyph, void* data)
    {
        received.Add((font, (IntPtr)fontData, (IntPtr)data));
        return (int)glyph * 10;
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static unsafe uint Mirror(IntPtr functions, uint character, void* data)
    {
        received.Add((functions, IntPtr.Zero, (IntPtr)data));
        return character + 1;
    }

    private static unsafe void Deserialize(Buffer buffer)
    {
        void* end = null;
        HarfBuzzApi.hb_buffer_deserialize_glyphs(buffer.Handle, "[1=0]", -1, &end, IntPtr.Zero, SerializeFormat.Text);
    }

    private static Face OpenFace()
    {
        using Blob blob = Blob.FromFile(Scene.Content("fonts/content-font.ttf"));
        return new Face(blob, 0);
    }

    private static Font OpenFont()
    {
        using Face face = OpenFace();
        return new Font(face);
    }

    private static Buffer Shape(Font font, string text)
    {
        Buffer buffer = new Buffer();
        buffer.AddUtf8(text);
        buffer.GuessSegmentProperties();
        font.Shape(buffer);
        return buffer;
    }

    private static void Collect()
    {
        for (int i = 0; i < 3; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }
    }

    private sealed class Holder(int value)
    {
        public int Value { get; } = value;
    }
}
