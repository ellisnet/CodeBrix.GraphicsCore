using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class SKTypefaceTests : SKTest
{
	static readonly string[] ExpectedTablesSpiderFont = new string[] {
		"FFTM", "GDEF", "OS/2", "cmap", "cvt ", "gasp", "glyf", "head",
		"hhea", "hmtx", "loca", "maxp", "name", "post",
	};

	static readonly int[] ExpectedTableLengthsReallyBigAFont = new int[] {
		28, 30, 96, 330, 4, 8, 236, 54, 36, 20, 12, 32, 13665, 44,
	};

	static readonly byte[] ExpectedTableDataPostReallyBigAFont = new byte[] {
		0x00, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0xFF, 0xF1, 0x00, 0x06, 0x00,
		0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
		0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x05, 0x00, 0x00, 0x00, 0x01, 0x00,
		0x02, 0x00, 0x24, 0x00, 0x44,
	};

	[Fact]
	public void null_with_missing_file()
		=> SKTypeface.FromFile(Path.Combine(PathToFonts, "font that doesn't exist.ttf")).Should().BeNull();

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void test_family_name()
	{
		using (var typeface = SKTypeface.FromFile(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf")))
		{
			typeface.FamilyName.Should().Be("Roboto2");
		}
	}

	[Fact]
	public void test_is_not_fixed_pitch()
	{
		using (var typeface = SKTypeface.FromFile(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf")))
		{
			typeface.IsFixedPitch.Should().BeFalse();
		}
	}

	[Fact]
	public void can_read_non_ascii_file()
	{
		using (var typeface = SKTypeface.FromFile(Path.Combine(PathToFonts, "上田雅美.ttf")))
		{
			typeface.FamilyName.Should().Be("Roboto2");
		}
	}

	private static string GetReadableTag(uint v)
	{
		return
			((char)((v >> 24) & 0xFF)).ToString() +
			((char)((v >> 16) & 0xFF)).ToString() +
			((char)((v >> 08) & 0xFF)).ToString() +
			((char)((v >> 00) & 0xFF)).ToString();
	}

	private static uint GetIntTag(string v)
	{
		return
			(UInt32)(v[0]) << 24 |
			(UInt32)(v[1]) << 16 |
			(UInt32)(v[2]) << 08 |
			(UInt32)(v[3]) << 00;
	}

	[Fact]
	public void test_get_table_tags()
	{
		using (var typeface = SKTypeface.FromFile(Path.Combine(PathToFonts, "SpiderSymbol.ttf")))
		{
			typeface.FamilyName.Should().Be("SpiderSymbol");
			var tables = typeface.GetTableTags();
			tables.Length.Should().Be(ExpectedTablesSpiderFont.Length);

			for (int i = 0; i < tables.Length; i++)
			{
				GetReadableTag(tables[i]).Should().Be(ExpectedTablesSpiderFont[i]);
			}
		}
	}

	[Fact]
	public void test_get_table_data()
	{
		using (var typeface = SKTypeface.FromFile(Path.Combine(PathToFonts, "ReallyBigA.ttf")))
		{
			typeface.FamilyName.Should().Be("ReallyBigA");
			var tables = typeface.GetTableTags();

			for (int i = 0; i < tables.Length; i++)
			{
				byte[] tableData = typeface.GetTableData(tables[i]);
				tableData.Length.Should().Be(ExpectedTableLengthsReallyBigAFont[i]);
			}

			typeface.GetTableData(GetIntTag("post")).Should().Equal(ExpectedTableDataPostReallyBigAFont);

		}
	}

	[Fact]
	public void exception_in_invalid_get_table_data()
	{
		using (var typeface = SKTypeface.FromFile(Path.Combine(PathToFonts, "Distortable.ttf")))
		{
			FluentActions.Invoking(() => typeface.GetTableData(8)).Should().ThrowExactly<Exception>();
		}
	}

	[Fact]
	public void test_try_get_table_data()
	{
		using (var typeface = SKTypeface.FromFile(Path.Combine(PathToFonts, "ReallyBigA.ttf")))
		{
			var tables = typeface.GetTableTags();
			for (int i = 0; i < tables.Length; i++)
			{
				byte[] tableData;
				typeface.TryGetTableData(tables[i], out tableData).Should().BeTrue();
				tableData.Length.Should().Be(ExpectedTableLengthsReallyBigAFont[i]);
			}

			typeface.GetTableData(GetIntTag("post")).Should().Equal(ExpectedTableDataPostReallyBigAFont);

		}
	}

	[Fact]
	public void invalid_try_get_table_data()
	{
		using (var typeface = SKTypeface.FromFile(Path.Combine(PathToFonts, "Distortable.ttf")))
		{
			byte[] tableData;
			typeface.TryGetTableData(8, out tableData).Should().BeFalse();
			tableData.Should().BeNull();
		}
	}

	[Fact]
	public void can_read_data()
	{
		//Act
		var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Distortable.ttf"));
		//Assert
		using (var data = SKData.CreateCopy(bytes))
		using (var typeface = SKTypeface.FromData(data))
		{
			typeface.Should().NotBeNull();
		}
	}

	[Fact]
	public void can_read_non_seekable_stream()
	{
		using (var stream = File.OpenRead(Path.Combine(PathToFonts, "Distortable.ttf")))
		using (var nonSeekable = new NonSeekableReadOnlyStream(stream))
		using (var typeface = SKTypeface.FromStream(nonSeekable))
		{
			typeface.Should().NotBeNull();
		}
	}

	[Fact]
	public void can_dispose_default()
	{
		//Act
		// get the fist
		var typeface = SKTypeface.Default;
		//Act + Assert
		typeface.Should().NotBeNull();

		// dispose and make sure that we didn't kill it
		typeface.Dispose();
		typeface = SKTypeface.Default;
		typeface.Should().NotBeNull();

		// dispose and make sure that we didn't kill it again
		typeface.Dispose();
		typeface = SKTypeface.Default;
		typeface.Should().NotBeNull();
	}

	[Fact]
	[Obsolete ("Tests obsolete SKTypeface.CountGlyphs/GetGlyphs — see SKFontTest for non-obsolete equivalents")]
	public unsafe void unichar_count_returns_correct_count()
	{
		//Arrange
		var text = new uint[] { 79 };
		var count = text.Length;

		//Act
		var typeface = SKTypeface.Default;

		//Assert
		fixed (uint* t = text)
		{
			typeface.CountGlyphs((IntPtr)t, count, SKTextEncoding.Utf32).Should().Be(1);

			var glyphs = typeface.GetGlyphs((IntPtr)t, count, SKTextEncoding.Utf32);
			glyphs.Should().ContainSingle();
		}
	}

	[Fact]
	[Obsolete ("Tests obsolete SKTypeface.CountGlyphs — see SKFontTest for non-obsolete equivalents")]
	public void plain_glyphs_returns_the_correct_number_of_characters()
	{
		//Arrange
		const string text = "Hello World!";

		//Act
		var typeface = SKTypeface.Default;

		//Assert
		(typeface.CountGlyphs(text) > 0).Should().BeTrue();
		(typeface.GetGlyphs(text).Length > 0).Should().BeTrue();
	}

	[Trait(Traits.Category.Key, Traits.Category.Values.MatchCharacter)]
	[Fact]
	[Obsolete ("Tests obsolete SKTypeface.CountGlyphs/GetGlyphs — see SKFontTest for non-obsolete equivalents")]
	public void unicode_glyphs_returns_the_correct_number_of_characters()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		const string text = "🚀";
		var emojiChar = StringUtilities.GetUnicodeCharacterCode(text, SKTextEncoding.Utf32);

		//Act
		var typeface = SKFontManager.Default.MatchCharacter(emojiChar);
		//Act + Assert
		typeface.Should().NotBeNull();

		var count = typeface.CountGlyphs(text);
		var glyphs = typeface.GetGlyphs(text);

		(count > 0).Should().BeTrue();
		(glyphs.Length > 0).Should().BeTrue();
		glyphs.Should().NotContain((ushort)0);
	}

	[Fact]
	[Obsolete ("Tests obsolete SKTypeface.ContainsGlyphs — see SKFontTest for non-obsolete equivalents")]
	public void contains_glyphs_with_byte_span_does_not_stack_overflow ()
	{
		//Arrange
		SkipWhenNoDefaultFont();
		using var typeface = SKTypeface.Default;
		var text = System.Text.Encoding.UTF8.GetBytes ("Hello");
		ReadOnlySpan<byte> span = text;

		//Act
		// This overload had infinite recursion (called itself instead of GetFont())
		// It should throw StackOverflowException if still broken, or work correctly if fixed
		var result = typeface.ContainsGlyphs (span, SKTextEncoding.Utf8);
		//Assert
		result.Should().BeTrue();
	}

	[Fact]
	public unsafe void release_data_was_invoked_only_after_the_typeface_was_finished()
	{
		//Arrange
		SkipOnPlatform(IsMac, "macOS does not release the data when the typeface is disposed");

		var path = Path.Combine(PathToFonts, "Distortable.ttf");
		var bytes = File.ReadAllBytes(path);

		//Act
		var released = false;

		//Assert
		fixed (byte* b = bytes)
		{
			var data = SKData.Create((IntPtr)b, bytes.Length, (addr, ctx) => released = true);

			var typeface = SKTypeface.FromData(data);
			typeface.FamilyName.Should().Be("Distortable");

			data.Dispose();
			released.Should().BeFalse("The SKDataReleaseDelegate was called too soon.");

			typeface.Dispose();
			released.Should().BeTrue("The SKDataReleaseDelegate was not called at all.");
		}
	}

	[Fact]
	public unsafe void release_data_waits_for_last_typeface_clone()
	{
		//Arrange
		SkipOnPlatform(IsMac, "macOS does not release the data when the typeface is disposed");

		var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Distortable.ttf"));
		//Act
		var released = false;

		//Assert
		fixed (byte* b = bytes)
		{
			using var data = SKData.Create((IntPtr)b, bytes.Length, (addr, ctx) => released = true);
			using var typeface = SKTypeface.FromData(data);
			typeface.Should().NotBeNull();
			var axes = typeface.VariationDesignParameters;
			axes.Should().NotBeEmpty();

			using var clone = typeface.Clone(new[] {
				new SKFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = axes[0].Max }
			});
			clone.Should().NotBeNull();
			clone.Should().NotBeSameAs(typeface);

			data.Dispose();
			typeface.Dispose();
			released.Should().BeFalse("The data was released while a typeface clone still needed it.");
			clone.FamilyName.Should().Be("Distortable");
			clone.GetTableTags().Should().NotBeEmpty();

			clone.Dispose();
			released.Should().BeTrue("The data was not released after the last typeface clone.");
		}
	}

	[Fact]
	public unsafe void stream_loses_ownership_and_can_be_disposed_but_is_not_actually()
	{
		//Arrange
		var path = Path.Combine(PathToFonts, "Distortable.ttf");
		var stream = new SKMemoryStream(File.ReadAllBytes(path));
		//Act
		var handle = stream.Handle;

		//Act + Assert
		stream.OwnsHandle.Should().BeTrue();
		stream.IgnorePublicDispose.Should().BeFalse();
		SKObject.GetInstance<SKMemoryStream>(handle, out _).Should().BeTrue();

		var typeface = SKTypeface.FromStream(stream);
		stream.OwnsHandle.Should().BeFalse();
		stream.IgnorePublicDispose.Should().BeTrue();

		stream.Dispose();
		SKObject.GetInstance<SKMemoryStream>(handle, out var inst).Should().BeTrue();
		inst.Should().BeSameAs(stream);

		typeface.GetTableTags().Should().NotBeEmpty();

		typeface.Dispose();
		SKHandleDictionaryTestHelpers.AssertDeregistered(handle, stream);
	}

	[Fact]
	public unsafe void invalid_stream_is_disposed_immediately()
	{
		//Arrange
		var stream = CreateTestSKStream();
		//Act
		var handle = stream.Handle;

		//Act + Assert
		stream.OwnsHandle.Should().BeTrue();
		stream.IgnorePublicDispose.Should().BeFalse();
		SKObject.GetInstance<SKStream>(handle, out _).Should().BeTrue();

		SKTypeface.FromStream(stream).Should().BeNull();

		stream.OwnsHandle.Should().BeFalse();
		// Failed FromStream runs RevokeOwnership(null) -> DisposeInternal(): the wrapper is genuinely
		// disposed (and deregistered, asserted below), NOT dispose-protected. (ff18b0f's blanket
		// IsDisposed->IgnorePublicDispose rename was correct for the success/reparent path but wrong
		// for this failure path, where there is no new owner to protect the wrapper for.)
		stream.IsDisposed.Should().BeTrue();
		SKHandleDictionaryTestHelpers.AssertDeregistered(handle, stream);
	}

	[Fact]
	public void managed_stream_is_accessible_from_native_type()
	{
		//Arrange
		var font = CreateFont();

		CollectGarbage();

		//Act
		var tf = font.Typeface;

		//Act + Assert
		tf.FamilyName.Should().Be("Roboto2");
		tf.TryGetTableTags(out var tags).Should().BeTrue();
		tags.Should().NotBeEmpty();

		SKFont CreateFont()
		{
			var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));
			var dotnet = new MemoryStream(bytes);
			var stream = new SKManagedStream(dotnet, true);

			var typeface = SKTypeface.FromStream(stream);

			return new SKFont
			{
				Typeface = typeface
			};
		}
	}

	[Fact]
	public void stream_is_accessible_from_native_type()
	{
		//Arrange
		SkipOnMono();

		var font = CreateFont(out var typefaceHandle, out var weakTypeface);

		CollectGarbage();

		SKHandleDictionaryTestHelpers.AssertCollected(typefaceHandle, weakTypeface);

		//Act
		var tf = font.Typeface;

		//Act + Assert
		tf.FamilyName.Should().Be("Roboto2");
		tf.TryGetTableTags(out var tags).Should().BeTrue();
		tags.Should().NotBeEmpty();

		[MethodImpl(MethodImplOptions.NoInlining)]
		SKFont CreateFont(out IntPtr handle, out WeakReference typefaceRef)
		{
			var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));
			var dotnet = new MemoryStream(bytes);
			var stream = new SKManagedStream(dotnet, true);

			var typeface = SKTypeface.FromStream(stream);
			SKHandleDictionaryTestHelpers.Track(typeface, out handle, out typefaceRef);

			return new SKFont
			{
				Typeface = typeface
			};
		}
	}

	[Fact]
	public unsafe void managed_stream_is_collected_when_typeface_is_disposed()
	{
		//Arrange
		var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Distortable.ttf"));
		var dotnet = new MemoryStream(bytes);
		var stream = new SKManagedStream(dotnet, true);
		var handle = stream.Handle;

		var typeface = SKTypeface.FromStream(stream);

		typeface.Dispose();

		//Act
		// Address-reuse safe: under xUnit's parallel collections a parallel test can
		// reallocate a fresh wrapper at this freed native pointer, so asserting the
		// address is simply absent is racy. Assert by reference identity instead.
		SKHandleDictionaryTestHelpers.AssertDeregistered<SKManagedStream>(handle, stream);
		//Assert
		FluentActions.Invoking(() => dotnet.Position).Should().ThrowExactly<ObjectDisposedException>();
	}

	[Fact]
	public async Task managed_stream_is_collected_when_collected()
	{
		//Arrange
		var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Distortable.ttf"));
		var dotnet = new MemoryStream(bytes);

		DoWork(dotnet, out var streamH, out var weakStream, out var typefaceH, out var weakTypeface);

		await SKHandleDictionaryTestHelpers.CollectGarbageAndAssertCollectedAsync(streamH, weakStream);
		//Act
		await SKHandleDictionaryTestHelpers.CollectGarbageAndAssertCollectedAsync(typefaceH, weakTypeface);
		//Act + Assert
		FluentActions.Invoking(() => dotnet.Position).Should().ThrowExactly<ObjectDisposedException>();

		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DoWork(Stream dotnetStream, out IntPtr streamHandle, out WeakReference streamRef, out IntPtr typefaceHandle, out WeakReference typefaceRef)
		{
			var typeface = CreateTypeface(dotnetStream, out streamHandle, out streamRef);
			SKHandleDictionaryTestHelpers.Track(typeface, out typefaceHandle, out typefaceRef);

			CollectGarbage();

			typeface.GetTableTags().Should().NotBeEmpty();

			GC.KeepAlive(typeface);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static SKTypeface CreateTypeface(Stream dotnetStream, out IntPtr streamHandle, out WeakReference streamRef)
		{
			var stream = new SKManagedStream(dotnetStream, true);
			SKHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);

			return SKTypeface.FromStream(stream);
		}
	}

	[Fact]
	public unsafe void stream_loses_ownership_and_can_be_garbage_collected()
	{
		//Arrange
		SkipOnMono();

		var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Distortable.ttf"));

		DoWork(out var typefaceH, out var weakTypeface, out var streamH, out var weakStream);

		CollectGarbage();

		SKHandleDictionaryTestHelpers.AssertCollected(streamH, weakStream);
		//Act
		SKHandleDictionaryTestHelpers.AssertCollected(typefaceH, weakTypeface);

		//Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		void DoWork(out IntPtr typefaceHandle, out WeakReference typefaceRef, out IntPtr streamHandle, out WeakReference streamRef)
		{
			var typeface = CreateTypeface(out streamHandle, out streamRef);
			SKHandleDictionaryTestHelpers.Track(typeface, out typefaceHandle, out typefaceRef);

			CollectGarbage();

			typeface.GetTableTags().Should().NotBeEmpty();

			SKObject.GetInstance<SKMemoryStream>(streamHandle, out var stream).Should().BeTrue();
			stream.OwnsHandle.Should().BeFalse();
			stream.IgnorePublicDispose.Should().BeTrue();

			GC.KeepAlive(typeface);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		SKTypeface CreateTypeface(out IntPtr streamHandle, out WeakReference streamRef)
		{
			var stream = new SKMemoryStream(bytes);
			SKHandleDictionaryTestHelpers.Track(stream, out streamHandle, out streamRef);

			stream.OwnsHandle.Should().BeTrue();
			stream.IgnorePublicDispose.Should().BeFalse();
			SKObject.GetInstance<SKMemoryStream>(streamHandle, out _).Should().BeTrue();

			return SKTypeface.FromStream(stream);
		}
	}

	[Fact]
	public unsafe void from_file_returns_different_object()
	{
		//Arrange
		var path = Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf");

		using var tf1 = SKTypeface.FromFile(path);
		//Act
		using var tf2 = SKTypeface.FromFile(path);

		//Assert
		tf2.Should().NotBeSameAs(tf1);
	}

	[Fact]
	public unsafe void from_stream_returns_different_object()
	{
		//Arrange
		using var stream1 = File.OpenRead(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));
		using var tf1 = SKTypeface.FromStream(stream1);

		using var stream2 = File.OpenRead(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));
		//Act
		using var tf2 = SKTypeface.FromStream(stream2);

		//Assert
		tf2.Should().NotBeSameAs(tf1);
	}

	[Fact]
	public unsafe void from_data_returns_different_object()
	{
		//Arrange
		using var data = SKData.Create(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));

		using var tf1 = SKTypeface.FromData(data);
		//Act
		using var tf2 = SKTypeface.FromData(data);

		//Assert
		tf2.Should().NotBeSameAs(tf1);
	}

	[Fact]
	public unsafe void from_family_returns_same_object()
	{
		//Arrange
		var tf1 = SKTypeface.FromFamilyName(DefaultFontFamily);
		//Act
		var tf2 = SKTypeface.FromFamilyName(DefaultFontFamily);

		//Assert
		tf2.Should().BeSameAs(tf1);
	}

	[Fact]
	public unsafe void font_style_is_not_the_same()
	{
		//Arrange
		var tf = SKTypeface.FromFamilyName(DefaultFontFamily);
		
		var fs1 = tf.FontStyle;
		//Act
		var fs2 = tf.FontStyle;

		//Assert
		fs2.Should().NotBeSameAs(fs1);
		fs2.Handle.Should().NotBe(fs1.Handle);
	}

	[Fact]
	public unsafe void from_family_dispose_does_not_dispose()
	{
		//Arrange
		var tf1 = SKTypeface.FromFamilyName(DefaultFontFamily);
		//Act
		var tf2 = SKTypeface.FromFamilyName(DefaultFontFamily);

		//Act + Assert
		tf2.Should().BeSameAs(tf1);

		tf1.Dispose();

		tf1.Handle.Should().NotBe(IntPtr.Zero);
		tf1.IsDisposed.Should().BeFalse();
	}

	[Fact]
	public unsafe void gc_still_collects_typeface()
	{
		//Arrange
		SkipOnNonWindows("Test uses Windows-specific font path");
		SkipWhenNoSystemFontManager("Test resolves the 'Times New Roman' system font");

		DoWork(out var handle, out var weakTypeface);

		CollectGarbage();

		//Act
		SKHandleDictionaryTestHelpers.AssertCollected(handle, weakTypeface);

		//Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DoWork(out IntPtr typefaceHandle, out WeakReference typefaceRef)
		{
			var tf1 = SKTypeface.FromFamilyName("Times New Roman");
			var tf2 = SKTypeface.FromFamilyName("Times New Roman");
			tf2.Should().BeSameAs(tf1);

			var tf3 = SKTypeface.FromFile(@"C:\Windows\Fonts\times.ttf");
			tf3.Should().NotBeSameAs(tf1);

			tf1.Dispose();
			tf2.Dispose();
			tf3.Dispose();

			tf1.Handle.Should().NotBe(IntPtr.Zero);
			tf1.IsDisposed.Should().BeFalse();

			tf2.Handle.Should().NotBe(IntPtr.Zero);
			tf2.IsDisposed.Should().BeFalse();

			tf3.Handle.Should().Be(IntPtr.Zero);
			tf3.IsDisposed.Should().BeTrue();

			SKHandleDictionaryTestHelpers.Track(tf1, out typefaceHandle, out typefaceRef);
		}
	}

	// Empty / IsEmpty

	[Fact]
	public void default_has_valid_native_handle()
		=> SKTypeface.Default.Handle.Should().NotBe(IntPtr.Zero);

	[Fact]
	public void default_family_name_is_not_null_or_empty()
	{
		//Act
		SkipWhenNoDefaultFont();
		//Assert
		SKTypeface.Default.FamilyName.Should().NotBeNull();
		SKTypeface.Default.FamilyName.Should().NotBeEmpty();
	}

	[Fact]
	public void default_is_not_empty()
	{
		//Act
		SkipWhenNoDefaultFont();
		//Assert
		SKTypeface.Default.IsEmpty.Should().BeFalse();
		(SKTypeface.Default.GlyphCount > 0).Should().BeTrue();
	}

	[Fact]
	public void create_default_has_valid_handle()
	{
		//Act
		using var tf = SKTypeface.CreateDefault();
		//Assert
		tf.Should().NotBeNull();
		tf.Handle.Should().NotBe(IntPtr.Zero);
	}

	[Fact]
	public void create_default_and_default_same_family()
	{
		//Act
		using var created = SKTypeface.CreateDefault();
		//Assert
		created.FamilyName.Should().Be(SKTypeface.Default.FamilyName);
	}

	[Fact]
	public void empty_typeface_is_empty()
	{
		//Assert
		SKTypeface.Empty.IsEmpty.Should().BeTrue();
		SKTypeface.Empty.GlyphCount.Should().Be(0);
	}

	[Fact]
	public void empty_typeface_has_empty_family_name()
	{
		//Assert
		SKTypeface.Empty.FamilyName.Should().NotBeNull();
		SKTypeface.Empty.FamilyName.Should().BeEmpty();
	}

	[Fact]
	public void can_dispose_empty()
	{
		//Act
		SKTypeface.Empty.Dispose();
		//Assert
		SKTypeface.Empty.Should().NotBeNull();
		SKTypeface.Empty.Handle.Should().NotBe(IntPtr.Zero);
	}

	// FromFamilyName behavioral changes

	[Fact]
	public void from_family_name_non_existent_returns_non_null()
	{
		//Act
		var tf = SKTypeface.FromFamilyName("NonExistentFontFamilyXYZ12345");
		//Assert
		tf.Should().NotBeNull();
	}

	[Fact]
	public void from_family_name_null_returns_non_null()
	{
		//Act
		var tf = SKTypeface.FromFamilyName(null);
		//Assert
		tf.Should().NotBeNull();
	}

	[Fact]
	public void from_family_name_empty_string_returns_non_null()
	{
		//Act
		var tf = SKTypeface.FromFamilyName("");
		//Assert
		tf.Should().NotBeNull();
	}

	[Fact]
	public void from_family_name_non_existent_returns_fallback()
	{
		//Act
		var tf = SKTypeface.FromFamilyName("NonExistentFontFamilyXYZ12345");
		//Assert
		tf.Should().NotBeNull();
	}

	[Fact]
	public void from_family_name_non_existent_consistent_with_match_family()
	{
		//Arrange
		var fromFamily = SKTypeface.FromFamilyName("NonExistentFontFamilyXYZ12345");
		//Act
		var matched = SKFontManager.Default.MatchFamily("NonExistentFontFamilyXYZ12345");

		//Assert
		// FromFamilyName always returns non-null (falls back to Default)
		fromFamily.Should().NotBeNull();

		// MatchFamily is the strict API — may return null on some platforms
		if (matched != null)
		{
			// If both returned a result, they should be the same cached object
			fromFamily.Should().BeSameAs(matched);
		}
	}

	[Fact]
	public void from_file_null_throws()
		=> FluentActions.Invoking(() => SKTypeface.FromFile(null)).Should().ThrowExactly<ArgumentNullException>();

	// Variable font tests

	[Fact]
	public void can_get_variation_design_parameters ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var axes = typeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		var axis = axes[0];
		axis.Tag.Should().NotBe(default(SKFourByteTag));
		(axis.Min <= axis.Default).Should().BeTrue();
		(axis.Default <= axis.Max).Should().BeTrue();
	}

	[Fact]
	public void variation_design_parameters_empty_for_static_font ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "content-font.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var axes = typeface.VariationDesignParameters;
		axes.Should().BeEmpty();
	}

	[Fact]
	public void can_get_variation_design_position ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var position = typeface.VariationDesignPosition;
		position.Should().NotBeEmpty();
	}

	[Fact]
	public void can_clone ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var axes = typeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		var position = new SKFontVariationPositionCoordinate[] {
			new SKFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = axes[0].Max }
		};

		using var cloned = typeface.Clone (position);
		cloned.Should().NotBeNull();

		// Verify the cloned typeface has the new position
		var clonedPosition = cloned.VariationDesignPosition;
		clonedPosition.Should().NotBeEmpty();
		clonedPosition[0].Value.Should().Be(axes[0].Max);
	}

	[Fact]
	public void clone_on_static_font_returns_typeface ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "content-font.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var position = new SKFontVariationPositionCoordinate[] {
			new SKFontVariationPositionCoordinate { Axis = SKFourByteTag.Parse ("wght"), Value = 400 }
		};

		// Static fonts should handle this gracefully — Skia returns a valid typeface
		using var cloned = typeface.Clone (position);
		cloned.Should().NotBeNull();
	}

	[Fact]
	public void span_get_variation_design_parameters_matches_property ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var arrayResult = typeface.VariationDesignParameters;
		arrayResult.Should().NotBeEmpty();

		var spanBuffer = new SKFontVariationAxis[arrayResult.Length];
		var written = typeface.GetVariationDesignParameters (spanBuffer);
		written.Should().Be(arrayResult.Length);

		for (int i = 0; i < arrayResult.Length; i++) {
			spanBuffer[i].Tag.Should().Be(arrayResult[i].Tag);
			spanBuffer[i].Min.Should().Be(arrayResult[i].Min);
			spanBuffer[i].Default.Should().Be(arrayResult[i].Default);
			spanBuffer[i].Max.Should().Be(arrayResult[i].Max);
		}
	}

	[Fact]
	public void span_get_variation_design_position_matches_property ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var arrayResult = typeface.VariationDesignPosition;
		arrayResult.Should().NotBeEmpty();

		var spanBuffer = new SKFontVariationPositionCoordinate[arrayResult.Length];
		var written = typeface.GetVariationDesignPosition (spanBuffer);
		written.Should().Be(arrayResult.Length);

		for (int i = 0; i < arrayResult.Length; i++) {
			spanBuffer[i].Axis.Should().Be(arrayResult[i].Axis);
			spanBuffer[i].Value.Should().Be(arrayResult[i].Value);
		}
	}

	[Fact]
	public void span_get_variation_design_parameters_with_undersized_buffer ()
	{
		//Act
		// InterVariable has multiple axes (wght, opsz) — tests undersized buffer behavior
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "InterVariable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var total = typeface.VariationDesignParameterCount;
		(total >= 2).Should().BeTrue($"Need a multi-axis font, got {total} axes");

		// span=0: nothing to write, returns 0
		var buf0 = new SKFontVariationAxis[0];
		typeface.GetVariationDesignParameters (buf0).Should().Be(0);

		// span=1 (undersized): should fill 1 and return 1
		var buf1 = new SKFontVariationAxis[1];
		var ret1 = typeface.GetVariationDesignParameters (buf1);
		ret1.Should().Be(1);
		buf1[0].Tag.Should().NotBe(default);

		// span=exact: should fill all and return total
		var bufExact = new SKFontVariationAxis[total];
		typeface.GetVariationDesignParameters (bufExact).Should().Be(total);

		// The partial fill should match the first element of the full fill
		buf1[0].Tag.Should().Be(bufExact[0].Tag);
		buf1[0].Min.Should().Be(bufExact[0].Min);
	}

	[Fact]
	public void span_get_variation_design_position_with_undersized_buffer ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "InterVariable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var total = typeface.VariationDesignPositionCount;
		(total >= 2).Should().BeTrue($"Need a multi-axis font, got {total} axes");

		// span=0: nothing to write, returns 0
		var buf0 = new SKFontVariationPositionCoordinate[0];
		typeface.GetVariationDesignPosition (buf0).Should().Be(0);

		// span=1 (undersized): should fill 1 and return 1
		var buf1 = new SKFontVariationPositionCoordinate[1];
		var ret1 = typeface.GetVariationDesignPosition (buf1);
		ret1.Should().Be(1);
		buf1[0].Axis.Should().NotBe(default);

		// span=exact: should fill all
		var bufExact = new SKFontVariationPositionCoordinate[total];
		typeface.GetVariationDesignPosition (bufExact).Should().Be(total);

		// Partial fill matches first element of full fill
		buf1[0].Axis.Should().Be(bufExact[0].Axis);
		buf1[0].Value.Should().Be(bufExact[0].Value);
	}

	[Fact]
	public void span_variation_design_parameters_empty_for_static_font ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "content-font.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var spanBuffer = new SKFontVariationAxis[4];
		var written = typeface.GetVariationDesignParameters (spanBuffer);
		(written <= 0).Should().BeTrue($"Static font should return 0 or -1, got {written}");
	}

	[Fact]
	public void span_variation_design_position_empty_for_static_font ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "content-font.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var spanBuffer = new SKFontVariationPositionCoordinate[4];
		var written = typeface.GetVariationDesignPosition (spanBuffer);
		(written <= 0).Should().BeTrue($"Static font should return 0 or -1, got {written}");
	}

	[Fact]
	public void span_get_variation_design_parameters_with_oversized_buffer ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var total = typeface.VariationDesignParameterCount;
		(total > 0).Should().BeTrue();

		var spanBuffer = new SKFontVariationAxis[total + 5];
		var written = typeface.GetVariationDesignParameters (spanBuffer);
		written.Should().Be(total);
	}

	[Fact]
	public void span_get_variation_design_position_with_oversized_buffer ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var total = typeface.VariationDesignPositionCount;
		(total > 0).Should().BeTrue();

		var spanBuffer = new SKFontVariationPositionCoordinate[total + 5];
		var written = typeface.GetVariationDesignPosition (spanBuffer);
		written.Should().Be(total);
	}

	[Fact]
	public void clone_with_read_only_span ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var axes = typeface.VariationDesignParameters;
		axes.Should().NotBeEmpty();

		ReadOnlySpan<SKFontVariationPositionCoordinate> position = new[] {
			new SKFontVariationPositionCoordinate { Axis = axes[0].Tag, Value = axes[0].Min }
		};

		using var cloned = typeface.Clone (position);
		cloned.Should().NotBeNull();

		var clonedPosition = cloned.VariationDesignPosition;
		clonedPosition.Should().NotBeEmpty();
		clonedPosition[0].Value.Should().Be(axes[0].Min);
	}

	[Fact]
	public void clone_with_palette_override ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "test_glyphs-COLRv1.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var overrides = new SKFontPaletteOverride[] {
			new SKFontPaletteOverride { Index = 0, Color = 0xFFFF0000 }
		};

		using var cloned = typeface.Clone (new SKFontArguments {
			PaletteOverrides = overrides,
		});
		cloned.Should().NotBeNull();
	}

	[Fact]
	public void clone_with_different_palette_index ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "test_glyphs-COLRv1.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		using var clone0 = typeface.Clone (0);
		using var clone1 = typeface.Clone (1);
		clone0.Should().NotBeNull();
		clone1.Should().NotBeNull();
	}

	[Fact]
	public void clone_with_negative_palette_index_throws ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "test_glyphs-COLRv1.ttf"));
		//Assert
		typeface.Should().NotBeNull();

		FluentActions.Invoking(() => typeface.Clone (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

// Exact axis value tests — verify interop produces correct values

	[Fact]
	public void distortable_font_has_exact_axis_values ()
	{
		//Act
		// Distortable.ttf has 1 axis: wght min=0.5 default=1.0 max=2.0
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var axes = typeface.VariationDesignParameters;
		axes.Should().ContainSingle();

		var axis = axes[0];
		axis.Tag.Should().Be(SKFourByteTag.Parse ("wght"));
		axis.Tag.ToString ().Should().Be("wght");
		axis.Min.Should().Be(0.5f);
		axis.Default.Should().Be(1.0f);
		axis.Max.Should().Be(2.0f);
		axis.IsHidden.Should().BeFalse();
	}

	[Fact]
	public void distortable_font_default_position_matches_axis ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		var position = typeface.VariationDesignPosition;
		position.Should().ContainSingle();
		position[0].Axis.Should().Be(SKFourByteTag.Parse ("wght"));
		position[0].Value.Should().Be(1.0f); // default value
	}

	[Fact]
	public void clone_preserves_exact_design_position ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		// Clone with min value
		var position = new[] {
			new SKFontVariationPositionCoordinate { Axis = SKFourByteTag.Parse ("wght"), Value = 0.5f }
		};
		using var cloned = typeface.Clone (position);
		cloned.Should().NotBeNull();

		var clonedPos = cloned.VariationDesignPosition;
		clonedPos.Should().ContainSingle();
		clonedPos[0].Axis.Should().Be(SKFourByteTag.Parse ("wght"));
		clonedPos[0].Value.Should().Be(0.5f);
	}

	[Fact]
	public void variation_design_parameter_count_matches_array ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Assert
		typeface.Should().NotBeNull();

		typeface.VariationDesignParameterCount.Should().Be(1);
		typeface.VariationDesignParameters.Length.Should().Be(typeface.VariationDesignParameterCount);
	}

	[Fact]
	public void variation_design_position_count_matches_array ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Assert
		typeface.Should().NotBeNull();

		typeface.VariationDesignPositionCount.Should().Be(1);
		typeface.VariationDesignPosition.Length.Should().Be(typeface.VariationDesignPositionCount);
	}

	// Interop safety tests — verify struct layout through native round-trip

	[Fact]
	public void variation_axis_struct_layout_matches_native ()
	{
		//Act
		// Verify that SKFontVariationAxis fields are in the correct order
		// by reading known values from Distortable.ttf
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		// Use Span overload to verify the same data comes through
		var axes = new SKFontVariationAxis[1];
		var count = typeface.GetVariationDesignParameters (axes);
		count.Should().Be(1);

		// All fields must have survived the P/Invoke
		axes[0].Tag.Should().Be(SKFourByteTag.Parse ("wght"));
		axes[0].Min.Should().Be(0.5f);
		axes[0].Default.Should().Be(1.0f);
		axes[0].Max.Should().Be(2.0f);
		axes[0].IsHidden.Should().BeFalse();
	}

	// SKFontArguments tests

	[Fact]
	public void clone_with_font_arguments ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		using var cloned = typeface.Clone (new SKFontArguments {
			VariationDesignPosition = new[] {
				new SKFontVariationPositionCoordinate { Axis = SKFourByteTag.Parse ("wght"), Value = 0.5f }
			}
		});
		cloned.Should().NotBeNull();

		var pos = cloned.VariationDesignPosition;
		pos.Should().ContainSingle();
		pos[0].Value.Should().Be(0.5f);
	}

	[Fact]
	public void clone_with_font_arguments_default_is_no_op ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		// Empty args — should clone with defaults
		using var cloned = typeface.Clone (new SKFontArguments ());
		cloned.Should().NotBeNull();
	}

	[Fact]
	public void clone_with_font_arguments_collection_index ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		using var cloned = typeface.Clone (new SKFontArguments {
			CollectionIndex = 0,
			VariationDesignPosition = new[] {
				new SKFontVariationPositionCoordinate { Axis = SKFourByteTag.Parse ("wght"), Value = 2.0f }
			}
		});
		cloned.Should().NotBeNull();

		var pos = cloned.VariationDesignPosition;
		pos.Should().ContainSingle();
		pos[0].Value.Should().Be(2.0f);
	}

	[Fact]
	public void clone_with_font_arguments_stackalloc ()
	{
		//Act
		using var typeface = SKTypeface.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		//Act + Assert
		typeface.Should().NotBeNull();

		Span<SKFontVariationPositionCoordinate> pos = stackalloc SKFontVariationPositionCoordinate[] {
			new SKFontVariationPositionCoordinate { Axis = SKFourByteTag.Parse ("wght"), Value = 1.5f }
		};

		using var cloned = typeface.Clone (new SKFontArguments {
			VariationDesignPosition = pos
		});
		cloned.Should().NotBeNull();

		var result = cloned.VariationDesignPosition;
		result.Should().ContainSingle();
		result[0].Value.Should().Be(1.5f);
	}

}
