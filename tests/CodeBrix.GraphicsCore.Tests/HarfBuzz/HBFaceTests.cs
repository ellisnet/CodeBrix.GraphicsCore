using System;
using System.IO;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Tests.Skia;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests.HarfBuzz; //was previously: HarfBuzzSharp.Tests;

public class HBFaceTests : HBTests
{
	// Variable font helpers
	private Face CreateVariableFace ()
	{
		using var blob = Blob.FromFile (Path.Combine (PathToFonts, "Distortable.ttf"));
		return new Face (blob, 0);
	}

	// US1: Query Variable Font Axes

	[Fact]
	public void can_get_variation_axis_count ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Assert
		(face.VariationAxisCount > 0).Should().BeTrue();
	}

	[Fact]
	public void can_get_variation_axis_infos ()
	{
		//Arrange
		using var face = CreateVariableFace ();
		//Act
		var axes = face.VariationAxisInfos;
		//Act + Assert
		axes.Should().NotBeEmpty();

		// Distortable.ttf should have at least one axis
		var axis = axes[0];
		axis.Tag.Should().NotBe((uint)0);
		(axis.MinValue <= axis.DefaultValue).Should().BeTrue();
		(axis.DefaultValue <= axis.MaxValue).Should().BeTrue();
	}

	[Fact]
	public void variation_axis_count_is_zero_for_static_font ()
	{
		//Act
		using var face = new Face (Blob, 0);
		//Assert
		face.VariationAxisCount.Should().Be(0);
	}

	[Fact]
	public void try_find_variation_axis_returns_true_for_existing_axis ()
	{
		//Arrange
		using var face = CreateVariableFace ();
		//Act
		var axes = face.VariationAxisInfos;
		//Act + Assert
		axes.Should().NotBeEmpty();

		Tag axisTag = axes[0].Tag;
		var found = face.TryFindVariationAxis (axisTag, out var axisInfo);
		found.Should().BeTrue();
		axisInfo.Tag.Should().Be(axes[0].Tag);
	}

	[Fact]
	public void try_find_variation_axis_returns_false_for_missing_axis ()
	{
		//Arrange
		using var face = CreateVariableFace ();
		//Act
		// Use a tag that is unlikely to exist
		var found = face.TryFindVariationAxis (Tag.Parse ("zzzz"), out _);
		//Assert
		found.Should().BeFalse();
	}

	// US3: Named Instances

	[Fact]
	public void variation_axis_count_matches_array_length ()
	{
		//Arrange
		using var face = CreateVariableFace ();
		//Act
		var axes = face.VariationAxisInfos;
		//Assert
		axes.Length.Should().Be(face.VariationAxisCount);
	}

	[Fact]
	public void span_get_variation_axis_infos_matches_array_version ()
	{
		//Arrange
		using var face = CreateVariableFace ();
		//Act
		var arrayResult = face.VariationAxisInfos;
		//Act + Assert
		arrayResult.Should().NotBeEmpty();

		var spanBuffer = new OpenTypeVarAxisInfo[face.VariationAxisCount];
		var written = face.GetVariationAxisInfos (spanBuffer);
		written.Should().Be(arrayResult.Length);

		for (int i = 0; i < arrayResult.Length; i++) {
			spanBuffer[i].Tag.Should().Be(arrayResult[i].Tag);
			spanBuffer[i].MinValue.Should().Be(arrayResult[i].MinValue);
			spanBuffer[i].DefaultValue.Should().Be(arrayResult[i].DefaultValue);
			spanBuffer[i].MaxValue.Should().Be(arrayResult[i].MaxValue);
		}
	}

	[Fact]
	public void span_get_variation_axis_infos_with_oversized_buffer ()
	{
		//Arrange
		using var face = CreateVariableFace ();
		//Act
		var axisCount = face.VariationAxisCount;
		//Act + Assert
		(axisCount > 0).Should().BeTrue();

		// Pass a buffer larger than needed
		var spanBuffer = new OpenTypeVarAxisInfo[axisCount + 5];
		var written = face.GetVariationAxisInfos (spanBuffer);
		written.Should().Be(axisCount);
	}

	[Fact]
	public void span_get_variation_axis_infos_with_undersized_buffer ()
	{
		//Arrange
		using var face = CreateVariableFace ();
		//Act
		var axisCount = face.VariationAxisCount;
		//Act + Assert
		(axisCount > 0).Should().BeTrue();

		// Pass a buffer smaller than needed — HarfBuzz fills what fits
		var spanBuffer = new OpenTypeVarAxisInfo[1];
		var written = face.GetVariationAxisInfos (spanBuffer);
		written.Should().Be(1);
	}

	[Fact]
	public void span_get_variation_axis_infos_with_empty_buffer ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.VariationAxisCount > 0).Should().BeTrue();

		var spanBuffer = new OpenTypeVarAxisInfo[0];
		var written = face.GetVariationAxisInfos (spanBuffer);
		written.Should().Be(0);
	}

	[Fact]
	public void can_get_named_instance_count ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Assert
		// Distortable.ttf has 3 named instances
		(face.NamedInstanceCount > 0).Should().BeTrue();
	}

	[Fact]
	public void named_instance_design_coords_count_matches_axis_count ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.NamedInstanceCount > 0).Should().BeTrue();

		// Per HarfBuzz docs, design coords count equals the number of axes
		var coordsCount = face.GetNamedInstanceDesignCoordsCount (0);
		coordsCount.Should().Be(face.VariationAxisCount);
	}

	[Fact]
	public void named_instance_design_coords_array_length_matches_count ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.NamedInstanceCount > 0).Should().BeTrue();

		var coordsCount = face.GetNamedInstanceDesignCoordsCount (0);
		var coords = face.GetNamedInstanceDesignCoords (0);
		coords.Length.Should().Be(coordsCount);
		coords.Should().NotBeEmpty();
	}

	[Fact]
	public void span_get_named_instance_design_coords_matches_array_version ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.NamedInstanceCount > 0).Should().BeTrue();

		var arrayResult = face.GetNamedInstanceDesignCoords (0);
		arrayResult.Should().NotBeEmpty();

		var spanBuffer = new float[face.GetNamedInstanceDesignCoordsCount (0)];
		var written = face.GetNamedInstanceDesignCoords (0, spanBuffer);
		written.Should().Be(arrayResult.Length);

		for (int i = 0; i < arrayResult.Length; i++)
			spanBuffer[i].Should().Be(arrayResult[i]);
	}

	[Fact]
	public void span_get_named_instance_design_coords_with_undersized_buffer ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.NamedInstanceCount > 0).Should().BeTrue();

		var totalCoords = face.GetNamedInstanceDesignCoordsCount (0);
		(totalCoords > 0).Should().BeTrue();

		// Pass a buffer with only 1 slot — HarfBuzz fills what fits
		var spanBuffer = new float[1];
		var written = face.GetNamedInstanceDesignCoords (0, spanBuffer);
		written.Should().Be(1);
	}

	[Fact]
	public void span_get_named_instance_design_coords_with_empty_buffer ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.NamedInstanceCount > 0).Should().BeTrue();

		var spanBuffer = new float[0];
		var written = face.GetNamedInstanceDesignCoords (0, spanBuffer);
		written.Should().Be(0);
	}

	[Fact]
	public void span_get_named_instance_design_coords_with_oversized_buffer ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.NamedInstanceCount > 0).Should().BeTrue();

		var totalCoords = face.GetNamedInstanceDesignCoordsCount (0);
		var spanBuffer = new float[totalCoords + 5];
		var written = face.GetNamedInstanceDesignCoords (0, spanBuffer);
		written.Should().Be(totalCoords);
	}

	[Fact]
	public void each_named_instance_has_design_coords ()
	{
		//Arrange
		using var face = CreateVariableFace ();
		//Act
		var instanceCount = face.NamedInstanceCount;
		//Assert
		(instanceCount > 0).Should().BeTrue();

		for (int i = 0; i < instanceCount; i++) {
			var coords = face.GetNamedInstanceDesignCoords (i);
			coords.Should().NotBeEmpty();
			coords.Length.Should().Be(face.VariationAxisCount);
		}
	}

	[Fact]
	public void named_instance_subfamily_name_id_is_valid ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.NamedInstanceCount > 0).Should().BeTrue();

		var nameId = face.GetNamedInstanceSubfamilyNameId (0);
		// Name IDs are unsigned; a valid named instance should have a non-zero subfamily name ID
		((uint)nameId > 0).Should().BeTrue();
	}

	[Fact]
	public void named_instance_post_script_name_id_does_not_throw ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Act + Assert
		(face.NamedInstanceCount > 0).Should().BeTrue();

		// PostScript name ID may be 0xFFFF (invalid) for some fonts, but it should not throw
		var nameId = face.GetNamedInstancePostScriptNameId (0);
		// Just verify it returns without error
	}

	[Fact]
	public void negative_instance_index_throws_for_subfamily_name_id ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Assert
		FluentActions.Invoking(() => face.GetNamedInstanceSubfamilyNameId (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void negative_instance_index_throws_for_post_script_name_id ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Assert
		FluentActions.Invoking(() => face.GetNamedInstancePostScriptNameId (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void negative_instance_index_throws_for_design_coords ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Assert
		FluentActions.Invoking(() => face.GetNamedInstanceDesignCoords (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void negative_instance_index_throws_for_design_coords_count ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Assert
		FluentActions.Invoking(() => face.GetNamedInstanceDesignCoordsCount (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void negative_instance_index_throws_for_design_coords_span ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Assert
		FluentActions.Invoking(() => face.GetNamedInstanceDesignCoords (-1, new float[1])).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void named_instance_count_is_zero_for_static_font ()
	{
		//Act
		using var face = new Face (Blob, 0);
		//Assert
		face.NamedInstanceCount.Should().Be(0);
	}

	[Fact]
	public void has_variation_data_is_true_for_variable_font ()
	{
		//Act
		using var face = CreateVariableFace ();
		//Assert
		face.HasVariationData.Should().BeTrue();
	}

	[Fact]
	public void has_variation_data_is_false_for_static_font ()
	{
		//Act
		using var face = new Face (Blob, 0);
		//Assert
		face.HasVariationData.Should().BeFalse();
	}

	// Color font / palette tests

	private Face CreateColorFace ()
	{
		using var blob = Blob.FromFile (Path.Combine (PathToFonts, "test_glyphs-COLRv1.ttf"));
		return new Face (blob, 0);
	}

	[Fact]
	public void has_palettes_is_true_for_color_font ()
	{
		//Act
		using var face = CreateColorFace ();
		//Assert
		face.HasPalettes.Should().BeTrue();
	}

	[Fact]
	public void has_palettes_is_false_for_static_font ()
	{
		//Act
		using var face = new Face (Blob, 0);
		//Assert
		face.HasPalettes.Should().BeFalse();
	}

	[Fact]
	public void palette_count_is_non_zero_for_color_font ()
	{
		//Act
		using var face = CreateColorFace ();
		//Assert
		// test_glyphs-COLRv1.ttf has 3 palettes
		(face.PaletteCount >= 3).Should().BeTrue();
	}

	[Fact]
	public void palette_count_is_zero_for_static_font ()
	{
		//Act
		using var face = new Face (Blob, 0);
		//Assert
		face.PaletteCount.Should().Be(0);
	}

	[Fact]
	public void can_get_palette_colors ()
	{
		//Act
		using var face = CreateColorFace ();
		//Act + Assert
		(face.PaletteCount > 0).Should().BeTrue();

		var colors = face.GetPaletteColors (0);
		colors.Should().NotBeEmpty();
	}

	[Fact]
	public void span_get_palette_colors_matches_array_version ()
	{
		//Act
		using var face = CreateColorFace ();
		//Act + Assert
		(face.PaletteCount > 0).Should().BeTrue();

		var arrayResult = face.GetPaletteColors (0);
		arrayResult.Should().NotBeEmpty();

		var spanBuffer = new HBColor[arrayResult.Length];
		var written = face.GetPaletteColors (0, spanBuffer);
		written.Should().Be(arrayResult.Length);

		for (int i = 0; i < arrayResult.Length; i++)
			spanBuffer[i].Should().Be(arrayResult[i]);
	}

	[Fact]
	public void span_get_palette_colors_with_undersized_buffer ()
	{
		//Act
		using var face = CreateColorFace ();
		//Act + Assert
		(face.PaletteCount > 0).Should().BeTrue();

		var totalColors = face.GetPaletteColors (0).Length;
		(totalColors > 1).Should().BeTrue($"Need palette with >1 colors, got {totalColors}");

		// HarfBuzz fills what fits
		var spanBuffer = new HBColor[1];
		var written = face.GetPaletteColors (0, spanBuffer);
		written.Should().Be(1);
	}

	[Fact]
	public void span_get_palette_colors_with_oversized_buffer ()
	{
		//Act
		using var face = CreateColorFace ();
		//Act + Assert
		(face.PaletteCount > 0).Should().BeTrue();

		var totalColors = face.GetPaletteColors (0).Length;

		var spanBuffer = new HBColor[totalColors + 5];
		var written = face.GetPaletteColors (0, spanBuffer);
		written.Should().Be(totalColors);
	}

	[Fact]
	public void span_get_palette_colors_with_empty_buffer ()
	{
		//Act
		using var face = CreateColorFace ();
		//Act + Assert
		(face.PaletteCount > 0).Should().BeTrue();

		var spanBuffer = new HBColor[0];
		var written = face.GetPaletteColors (0, spanBuffer);
		written.Should().Be(0);
	}

	[Fact]
	public void different_palettes_have_different_colors ()
	{
		//Act
		using var face = CreateColorFace ();
		//Act + Assert
		(face.PaletteCount >= 2).Should().BeTrue();

		var palette0 = face.GetPaletteColors (0);
		var palette1 = face.GetPaletteColors (1);
		palette1.Length.Should().Be(palette0.Length);

		// At least one color should differ between palettes
		var anyDifferent = false;
		for (int i = 0; i < palette0.Length; i++) {
			if (palette0[i] != palette1[i]) {
				anyDifferent = true;
				break;
			}
		}
		anyDifferent.Should().BeTrue();
	}

	[Fact]
	public void can_get_palette_flags ()
	{
		//Act
		using var face = CreateColorFace ();
		//Act + Assert
		(face.PaletteCount > 0).Should().BeTrue();
		// Should not throw
		var flags = face.GetPaletteFlags (0);
	}

	[Fact]
	public void can_get_palette_name_id ()
	{
		//Act
		using var face = CreateColorFace ();
		//Act + Assert
		(face.PaletteCount > 0).Should().BeTrue();
		// Should not throw
		var nameId = face.GetPaletteNameId (0);
	}

	[Fact]
	public void can_get_palette_color_name_id ()
	{
		//Arrange
		using var face = CreateColorFace ();
		//Act
		var colors = face.GetPaletteColors (0);
		//Act + Assert
		colors.Should().NotBeEmpty();
		// Should not throw
		var nameId = face.GetPaletteColorNameId (0);
	}

	[Fact]
	public void has_color_layers_is_true_for_color_font ()
	{
		//Act
		using var face = CreateColorFace ();
		//Assert
		face.HasColorLayers.Should().BeTrue();
	}

	[Fact]
	public void has_color_layers_is_false_for_static_font ()
	{
		//Act
		using var face = new Face (Blob, 0);
		//Assert
		face.HasColorLayers.Should().BeFalse();
	}

	[Fact]
	public void has_color_png_is_false_for_static_font ()
	{
		//Act
		using var face = new Face (Blob, 0);
		//Assert
		face.HasColorPng.Should().BeFalse();
	}

	[Fact]
	public void has_color_svg_is_false_for_static_font ()
	{
		//Act
		using var face = new Face (Blob, 0);
		//Assert
		face.HasColorSvg.Should().BeFalse();
	}

	[Fact]
	public void negative_index_throws_for_palette_colors ()
	{
		//Act
		using var face = CreateColorFace ();
		//Assert
		FluentActions.Invoking(() => face.GetPaletteColors (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void negative_index_throws_for_palette_flags ()
	{
		//Act
		using var face = CreateColorFace ();
		//Assert
		FluentActions.Invoking(() => face.GetPaletteFlags (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void negative_index_throws_for_palette_name_id ()
	{
		//Act
		using var face = CreateColorFace ();
		//Assert
		FluentActions.Invoking(() => face.GetPaletteNameId (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void negative_index_throws_for_palette_color_name_id ()
	{
		//Act
		using var face = CreateColorFace ();
		//Assert
		FluentActions.Invoking(() => face.GetPaletteColorNameId (-1)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void palette_colors_have_correct_channels ()
	{
		//Arrange
		// GetPaletteColors() returns HBColor[] with correct channel accessors.
		// HBColor properties use the same bit-shift logic as the native
		// hb_color_get_* macros — no P/Invoke needed.
		using var face = CreateColorFace ();
		//Act
		var colors = face.GetPaletteColors (0);
		//Assert
		colors.Should().NotBeEmpty();

		// Verify at least one color has non-zero alpha (palette colors should be opaque)
		colors.Should().Contain(c => c.Alpha > 0);
	}

	[Fact]
	public void should_have_glyph_count()
	{
		using (var face = new Face(Blob, 0))
		{
			face.GlyphCount.Should().Be(1147);
		}
	}

	[Fact]
	public void should_be_immutable()
	{
		using (var face = new Face(Blob, 0))
		{
			face.MakeImmutable();

			face.IsImmutable.Should().BeTrue();
		}
	}

	[Fact]
	public void should_have_index()
	{
		using (var face = new Face(Blob, 0))
		{
			face.Index.Should().Be(0);
		}
	}

	[Fact]
	public void should_have_units_per_em()
	{
		using (var face = new Face(Blob, 0))
		{
			face.UnitsPerEm.Should().Be(2048);
		}
	}

	[Fact]
	public void should_have_table_tags()
	{
		using (var face = new Face(Blob, 0))
		{
			face.Tables.Length.Should().Be(20);
		}
	}

	[Fact]
	public void should_reference_table()
	{
		using (var face = new Face(Blob, 0))
		using (var tableBlob = face.ReferenceTable(Tag.Parse("post")))
		{
			tableBlob.Length.Should().Be(13378);
		}
	}

	[Fact]
	public void should_create_with_table_func()
	{
		//Act
		var tag = Tag.Parse("kern");

		//Assert
		using (var face = new Face((f, t) => Face.ReferenceTable(t)))
		{
			var blob = face.ReferenceTable(tag);

			blob.Handle.Should().Be(Face.ReferenceTable(tag).Handle);
		}
	}

	[Fact]
	public void delegate_based_construction_succeededs()
	{
		//Arrange
		var didReference = 0;
		var didDestroy = 0;

		var tag = Tag.Parse("kern");

		//Act
		Face face = null;
		//Act + Assert
		face = new Face(
			(f, t) =>
			{
				f.Should().Be(face);

				didReference++;
				return Face.ReferenceTable(t);
			},
			() =>
			{
				didDestroy++;
			});

		didReference.Should().Be(0);
		didDestroy.Should().Be(0);

		var blob1 = face.ReferenceTable(tag);

		didReference.Should().Be(1);
		didDestroy.Should().Be(0);
		blob1.Should().NotBeNull();

		var blob2 = face.ReferenceTable(tag);

		didReference.Should().Be(2);
		didDestroy.Should().Be(0);
		blob2.Should().NotBeNull();

		blob2.Handle.Should().Be(blob1.Handle);

		face.Dispose();

		didReference.Should().Be(2);
		didDestroy.Should().Be(1);
	}

	[Fact]
	public void can_dispose_face_before_font_and_still_shape()
	{
		//Arrange
		var didDestroy = 0;

		using var face = new Face(
			(_, tag) => Face.ReferenceTable(tag),
			() => didDestroy++);
		using var font = new Font(face);

		//Act
		face.Dispose();
		//Act + Assert
		didDestroy.Should().Be(0);

		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("Hello");
			buffer.GuessSegmentProperties();
			font.Shape(buffer);
			(buffer.Length > 0).Should().BeTrue();
		}

		font.Dispose();
		didDestroy.Should().Be(1);
	}

	[Fact]
	public unsafe void table_callback_returning_null_or_truncated_blob_does_not_crash()
	{
		//Act + Assert
		using var missingTagsFace = new Face(
			(_, tag) => (((uint)tag) & 1u) == 0 ? null : Face.ReferenceTable(tag));
		using var missingTagsFont = new Font(missingTagsFace);
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("Hello");
			buffer.GuessSegmentProperties();
			missingTagsFont.Shape(buffer);
		}

		using var truncatedFace = new Face(
			(_, tag) =>
			{
				using var source = Face.ReferenceTable(tag);
				var span = source.AsSpan();
				if (span.Length <= 4)
					return Blob.Empty;

				fixed (byte* ptr = span)
					return new Blob((IntPtr)ptr, 4, MemoryMode.Duplicate);
			});
		using var truncatedFont = new Font(truncatedFace);
		using (var buffer = new Buffer())
		{
			buffer.AddUtf8("Hello");
			buffer.GuessSegmentProperties();
			truncatedFont.Shape(buffer);
		}
	}


	[Fact]
	public void empty_faces_are_exactly_the_same_instance()
	{
		//Arrange
		var emptyFace1 = Face.Empty;
		//Act
		var emptyFace2 = Face.Empty;

		//Assert
		emptyFace2.Should().Be(emptyFace1);
		emptyFace2.Handle.Should().Be(emptyFace1.Handle);
		emptyFace2.Should().BeSameAs(emptyFace1);
	}

	[Fact]
	public void empty_faces_are_not_disposed()
	{
		//Arrange
		var emptyFace = Face.Empty;
		//Act
		emptyFace.Dispose();

		//Assert
		emptyFace.IsDisposed().Should().BeFalse();
		emptyFace.Handle.Should().NotBe(IntPtr.Zero);
	}
}
