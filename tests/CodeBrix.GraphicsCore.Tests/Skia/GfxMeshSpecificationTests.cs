using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxMeshSpecificationTests : GfxTest
{
	private const string SimpleVertexShader = @"
		Varyings main(const Attributes attrs) {
			Varyings v;
			v.position = attrs.position;
			return v;
		}";

	private const string SimpleFragmentShader = @"
		float2 main(const Varyings varyings) {
			return varyings.position;
		}";

	private const string ColorFragmentShader = @"
		float2 main(const Varyings varyings, out half4 color) {
			color = half4(1.0, 0.0, 0.0, 1.0);
			return varyings.position;
		}";

	private static GfxMeshSpecificationAttribute[] SimpleAttributes => new[]
	{
		new GfxMeshSpecificationAttribute(GfxMeshSpecificationAttributeType.Float2, 0, "position"),
	};

	private static GfxMeshSpecificationVarying[] EmptyVaryings => Array.Empty<GfxMeshSpecificationVarying>();

	private static GfxMeshSpecification CreateSimpleSpec(out string errors) =>
		GfxMeshSpecification.Create(
			SimpleAttributes,
			sizeof(float) * 2,
			EmptyVaryings,
			SimpleVertexShader,
			SimpleFragmentShader,
			null,
			GfxAlphaType.Premul,
			out errors);

	[Fact]
	public void can_create_specification()
	{
		//Act
		var spec = CreateSimpleSpec(out var errors);

		//Act + Assert
		errors.Should().BeNull();
		spec.Should().NotBeNull();
		spec.VertexStride.Should().Be(sizeof(float) * 2);

		spec.Dispose();
	}

	[Fact]
	public void specification_with_color_space_succeeds()
	{
		//Arrange
		using var cs = GfxColorSpace.CreateSrgb();

		//Act
		var spec = GfxMeshSpecification.Create(
			SimpleAttributes,
			sizeof(float) * 2,
			EmptyVaryings,
			SimpleVertexShader,
			ColorFragmentShader,
			cs,
			GfxAlphaType.Premul,
			out var errors);

		//Act + Assert
		errors.Should().BeNull();
		spec.Should().NotBeNull();

		spec.Dispose();
	}

	[Fact]
	public void specification_with_invalid_shader_returns_error()
	{
		//Act
		var spec = GfxMeshSpecification.Create(
			SimpleAttributes,
			sizeof(float) * 2,
			EmptyVaryings,
			"invalid shader code",
			SimpleFragmentShader,
			null,
			GfxAlphaType.Premul,
			out var errors);

		//Assert
		spec.Should().BeNull();
		errors.Should().NotBeNull();
	}

	[Fact]
	public void specification_vertex_stride_matches_input()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);

		//Assert
		spec.Should().NotBeNull();
		spec.VertexStride.Should().Be(sizeof(float) * 2);
	}

	[Fact]
	public void specification_requires_attributes()
		=> FluentActions.Invoking(() =>
			GfxMeshSpecification.Create(
				Array.Empty<GfxMeshSpecificationAttribute>(),
				0,
				EmptyVaryings,
				SimpleVertexShader,
				SimpleFragmentShader,
				null,
				GfxAlphaType.Premul,
				out _)).Should().ThrowExactly<ArgumentException>();

	[Fact]
	public void specification_requires_vertex_shader()
		=> FluentActions.Invoking(() =>
			GfxMeshSpecification.Create(
				SimpleAttributes,
				sizeof(float) * 2,
				EmptyVaryings,
				null,
				SimpleFragmentShader,
				null,
				GfxAlphaType.Premul,
				out _)).Should().ThrowExactly<ArgumentNullException>();

	[Fact]
	public void specification_builder_returns_null_and_error_on_invalid_shader()
	{
		//Arrange
		var specBuilder = new GfxMeshSpecificationBuilder("invalid shader code", SimpleFragmentShader);
		specBuilder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);

		//Act
		var spec = specBuilder.Build(out var errors);

		//Assert
		spec.Should().BeNull();
		errors.Should().NotBeNull();
	}

	[Fact]
	public void specification_builder_computes_offsets_and_stride()
	{
		//Arrange
		var specBuilder = GfxMeshSpecification.CreateBuilder(SimpleVertexShader, SimpleFragmentShader);
		specBuilder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);
		specBuilder.AddAttribute("uv", GfxMeshSpecificationAttributeType.Float2);
		//Act
		specBuilder.AddAttribute("color", GfxMeshSpecificationAttributeType.Ubyte4Unorm);

		//Act + Assert
		specBuilder.VertexStride.Should().Be(20);
		specBuilder.Attributes[0].Offset.Should().Be(0);
		specBuilder.Attributes[1].Offset.Should().Be(8);
		specBuilder.Attributes[2].Offset.Should().Be(16);

		using var spec = specBuilder.Build(out var errors);
		errors.Should().BeNull();
		spec.Should().NotBeNull();
		spec.VertexStride.Should().Be(20);
	}

	[Fact]
	public void specification_builder_derives_stride_from_collection_mutations()
	{
		//Arrange
		var specBuilder = new GfxMeshSpecificationBuilder(SimpleVertexShader, SimpleFragmentShader);
		//Act
		specBuilder.Attributes.Add(new GfxMeshSpecificationAttribute(GfxMeshSpecificationAttributeType.Float2, 0, "position"));

		//Act + Assert
		specBuilder.VertexStride.Should().Be(8);
		using var spec = specBuilder.Build(out var errors);
		errors.Should().BeNull();
		spec.Should().NotBeNull();
		spec.VertexStride.Should().Be(8);
	}

	[Fact]
	public void uniforms_and_children_properties()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);

		//Assert
		spec.Should().NotBeNull();
		spec.Uniforms.Should().NotBeNull();
		spec.Children.Should().NotBeNull();
	}

	[Fact]
	public void uniforms_are_enumerated_and_can_be_set_by_name()
	{
		//Arrange
		// Regression: GfxMeshSpecification.Uniforms/Children must lazily enumerate the
		// native uniforms. A non-null field initializer previously defeated the `??=`
		// lazy-init, so Uniforms was always empty and setting a declared uniform by
		// name threw ArgumentOutOfRangeException.
		const string fragmentShaderWithUniform = @"
			uniform float2 uImageSize;
			float2 main(const Varyings varyings) {
				return varyings.position * uImageSize;
			}";

		var specBuilder = new GfxMeshSpecificationBuilder(SimpleVertexShader, fragmentShaderWithUniform);
		specBuilder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);
		//Act
		using var spec = specBuilder.Build(out var errors);

		//Act + Assert
		errors.Should().BeNull();
		spec.Should().NotBeNull();
		spec.UniformSize.Should().Be(8); // float2 == 8 bytes
		spec.Uniforms.Should().ContainSingle();
		spec.Uniforms[0].Should().Be("uImageSize");

		using var builder = new GfxMeshBuilder(spec);
		builder.Uniforms.Names.Should().ContainSingle();

		// Must not throw "Variable was not found".
		builder.Uniforms["uImageSize"] = (ReadOnlySpan<float>)new[] { 512f, 512f };
	}

	[Fact]
	public void mesh_uniforms_start_at_zero_and_reset_to_zero()
	{
		//Arrange
		const string fragmentShaderWithUniform = @"
			uniform float2 uImageSize;
			uniform float4 uTint;
			float2 main(const Varyings varyings) {
				return varyings.position * uImageSize + uTint.xy;
			}";

		var specBuilder = new GfxMeshSpecificationBuilder(SimpleVertexShader, fragmentShaderWithUniform);
		specBuilder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);
		//Act
		using var spec = specBuilder.Build(out var errors);
		//Act + Assert
		errors.Should().BeNull();

		using var builder = new GfxMeshBuilder(spec);
		using var initial = builder.Uniforms.ToData();
		initial.ToArray().Should().AllSatisfy(b => ((int)b).Should().Be(0));

		builder.Uniforms["uImageSize"] = (ReadOnlySpan<float>)new[] { 512f, 512f };
		builder.Uniforms["uTint"] = (ReadOnlySpan<float>)new[] { 1f, 2f, 3f, 4f };
		builder.Uniforms.Reset();
		using var reset = builder.Uniforms.ToData();
		reset.ToArray().Should().AllSatisfy(b => ((int)b).Should().Be(0));
		builder.Uniforms.Size.Should().Be(spec.UniformSize);
	}
}
