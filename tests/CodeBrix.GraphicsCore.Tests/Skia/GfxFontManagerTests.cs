using System;
using System.IO;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxFontManagerTests : GfxTest
{
	[Trait(Traits.Category.Key, Traits.Category.Values.MatchCharacter)]
	[Fact]
	public void test_font_manager_match_character()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = GfxFontManager.Default;
		var emoji = "🚀";
		var emojiChar = StringUtilities.GetUnicodeCharacterCode(emoji, GfxTextEncoding.Utf32);
		//Act
		using var typeface = fonts.MatchCharacter(emojiChar);
		//Act + Assert
		typeface.Should().NotBeNull();

		var familyName = typeface.FamilyName;
		if (typeface.FamilyName.EndsWith("##fallback"))
		{
			using var stream = typeface.OpenStream();
			using var temp = GfxTypeface.FromStream(stream);

			familyName = temp.FamilyName;
		}

		UnicodeFontFamilies.Should().Contain(familyName);
	}

	[Fact]
	public void test_create_default()
		=> GfxFontManager.CreateDefault().Should().NotBeNull();

	[Fact]
	[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
	public void test_family_count()
	{
		//Act
		var fonts = GfxFontManager.Default;
		//Act + Assert
		(fonts.FontFamilyCount > 0).Should().BeTrue();

		var families = fonts.GetFontFamilies();
		(families.Length > 0).Should().BeTrue();
		families.Length.Should().Be(fonts.FontFamilyCount);
	}

	[Fact]
	public void test_get_font_styles()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = GfxFontManager.Default;

		//Act
		var set = fonts.GetFontStyles(DefaultFontFamily);
		//Assert
		set.Should().NotBeNull();

		(set.Count > 0).Should().BeTrue();
	}

	[Fact]
	public void test_match_family_style()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = GfxFontManager.Default;

		//Act
		var tf = fonts.MatchFamily(DefaultFontFamily, GfxFontStyle.Bold);
		//Assert
		tf.Should().NotBeNull();

		tf.FontWeight.Should().Be((int)GfxFontStyleWeight.Bold);
	}

	[Fact]
	public void null_with_missing_file()
	{
		//Act
		var fonts = GfxFontManager.Default;

		//Assert
		fonts.CreateTypeface(Path.Combine(PathToFonts, "font that doesn't exist.ttf")).Should().BeNull();
	}

	[Fact]
	public void test_family_name()
	{
		//Act
		var fonts = GfxFontManager.Default;

		//Assert
		using (var typeface = fonts.CreateTypeface(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf")))
		{
			typeface.FamilyName.Should().Be("Roboto2");
		}
	}

	[Fact]
	public void can_read_non_ascii_file()
	{
		//Act
		var fonts = GfxFontManager.Default;

		//Assert
		using (var typeface = fonts.CreateTypeface(Path.Combine(PathToFonts, "上田雅美.ttf")))
		{
			typeface.FamilyName.Should().Be("Roboto2");
		}
	}

	[Fact]
	public void can_read_data()
	{
		//Arrange
		var fonts = GfxFontManager.Default;

		//Act
		var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Distortable.ttf"));
		//Assert
		using (var data = GfxData.CreateCopy(bytes))
		using (var typeface = fonts.CreateTypeface(data))
		{
			typeface.Should().NotBeNull();
		}
	}

	[Fact]
	public void stream_is_accessible_from_native_type()
	{
		//Arrange
		SkipOnMono();

		var paint = CreateFont(out var typefaceHandle, out var weakTypeface);

		CollectGarbage();

		GfxHandleDictionaryTestHelpers.AssertCollected(typefaceHandle, weakTypeface);

		//Act
		var tf = paint.Typeface;

		//Act + Assert
		tf.FamilyName.Should().Be("Roboto2");
		tf.TryGetTableTags(out var tags).Should().BeTrue();
		tags.Should().NotBeEmpty();

		[MethodImpl(MethodImplOptions.NoInlining)]
		GfxFont CreateFont(out IntPtr handle, out WeakReference typefaceRef)
		{
			var bytes = File.ReadAllBytes(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));
			var dotnet = new MemoryStream(bytes);
			var stream = new GfxManagedStream(dotnet, true);

			var typeface = GfxFontManager.Default.CreateTypeface(stream);
			GfxHandleDictionaryTestHelpers.Track(typeface, out handle, out typefaceRef);

			return new GfxFont
			{
				Typeface = typeface
			};
		}
	}

	[Fact]
	public void can_read_non_seekable_stream()
	{
		//Act
		var fonts = GfxFontManager.Default;

		//Assert
		using (var stream = File.OpenRead(Path.Combine(PathToFonts, "Distortable.ttf")))
		using (var nonSeekable = new NonSeekableReadOnlyStream(stream))
		using (var typeface = fonts.CreateTypeface(nonSeekable))
		{
			typeface.Should().NotBeNull();
		}
	}

	[Fact]
	public void can_get_font_styles()
	{
		//Act
		var fonts = GfxFontManager.Default;

		//Assert
		fonts.GetFontStyles(0).Should().NotBeNull();
	}

	[Fact]
	public void can_dispose_default()
	{
		//Act
		// get the fist
		var fonts = GfxFontManager.Default;
		//Act + Assert
		fonts.Should().NotBeNull();

		// dispose and make sure that we didn't kill it
		fonts.Dispose();
		fonts = GfxFontManager.Default;
		fonts.Should().NotBeNull();

		// dispose and make sure that we didn't kill it again
		fonts.Dispose();
		fonts = GfxFontManager.Default;
		fonts.Should().NotBeNull();
	}

	[Fact]
	public unsafe void from_path_returns_different_object()
	{
		//Arrange
		var fonts = GfxFontManager.Default;

		var path = Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf");

		using var tf1 = fonts.CreateTypeface(path);
		//Act
		using var tf2 = fonts.CreateTypeface(path);

		//Assert
		tf2.Should().NotBeSameAs(tf1);
	}

	[Fact]
	public unsafe void from_stream_returns_different_object()
	{
		//Arrange
		var fonts = GfxFontManager.Default;

		using var stream1 = File.OpenRead(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));
		using var tf1 = fonts.CreateTypeface(stream1);

		using var stream2 = File.OpenRead(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));
		//Act
		using var tf2 = fonts.CreateTypeface(stream2);

		//Assert
		tf2.Should().NotBeSameAs(tf1);
	}

	[Fact]
	public unsafe void from_data_returns_different_object()
	{
		//Arrange
		var fonts = GfxFontManager.Default;

		using var data = GfxData.Create(Path.Combine(PathToFonts, "Roboto2-Regular_NoEmbed.ttf"));

		using var tf1 = fonts.CreateTypeface(data);
		//Act
		using var tf2 = fonts.CreateTypeface(data);

		//Assert
		tf2.Should().NotBeSameAs(tf1);
	}

	[Fact]
	public unsafe void from_family_returns_same_object()
	{
		//Arrange
		var fonts = GfxFontManager.Default;

		var tf1 = fonts.MatchFamily(DefaultFontFamily, GfxFontStyle.Normal);
		//Act
		var tf2 = fonts.MatchFamily(DefaultFontFamily, GfxFontStyle.Normal);

		//Assert
		tf2.Should().BeSameAs(tf1);
	}

	[Fact]
	public unsafe void from_family_dispose_does_not_dispose()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = GfxFontManager.Default;

		var tf1 = fonts.MatchFamily(DefaultFontFamily, GfxFontStyle.Normal);
		//Act
		var tf2 = fonts.MatchFamily(DefaultFontFamily, GfxFontStyle.Normal);

		//Act + Assert
		tf2.Should().BeSameAs(tf1);

		tf1.Dispose();

		tf1.Handle.Should().NotBe(IntPtr.Zero);
		tf1.IsDisposed.Should().BeFalse();
	}

	[Fact]
	public unsafe void typeface_and_font_manager_returns_same_object()
	{
		//Arrange
		SkipWhenNoSystemFontManager();

		var fonts = GfxFontManager.Default;

		// Use a font family known to exist on the current platform
		var familyName = DefaultFontFamily;

		var tf1 = fonts.MatchFamily(familyName);
		//Act
		var tf2 = GfxTypeface.FromFamilyName(familyName);

		//Assert
		tf1.Should().NotBeNull();
		tf2.Should().BeSameAs(tf1);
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
		GfxHandleDictionaryTestHelpers.AssertCollected(handle, weakTypeface);

		//Assert
		[MethodImpl(MethodImplOptions.NoInlining)]
		static void DoWork(out IntPtr typefaceHandle, out WeakReference typefaceRef)
		{
			var fonts = GfxFontManager.Default;

			var tf1 = fonts.MatchFamily("Times New Roman", GfxFontStyle.Normal);
			var tf2 = fonts.MatchFamily("Times New Roman", GfxFontStyle.Normal);
			tf2.Should().BeSameAs(tf1);

			var tf3 = fonts.CreateTypeface(@"C:\Windows\Fonts\times.ttf");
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

			GfxHandleDictionaryTestHelpers.Track(tf1, out typefaceHandle, out typefaceRef);
		}
	}

	[Fact]
	public void font_manager_default_has_valid_handle()
		=> GfxFontManager.Default.Handle.Should().NotBe(IntPtr.Zero);
}
