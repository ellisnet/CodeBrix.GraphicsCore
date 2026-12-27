using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public class GfxMeshTests : GfxTest
{
	// Simple SkSL programs for testing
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

	// Mesh creation tests

	[Fact]
	public void can_create_non_indexed_mesh()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);
		//Act + Assert
		spec.Should().NotBeNull();

		var vertices = new float[] { 0, 0, 100, 0, 50, 100 };
		var data = MemoryMarshal.AsBytes(vertices.AsSpan());
		using var vb = GfxMeshVertexBuffer.Create(data);

		var bounds = new GfxRect(0, 0, 100, 100);
		using var mesh = spec.ToMesh(
			GfxMeshMode.Triangles,
			vb,
			3,
			0,
			null,
			null,
			bounds,
			out var errors);

		errors.Should().BeNull();
		mesh.Should().NotBeNull();
		mesh.IsValid.Should().BeTrue();
		mesh.Mode.Should().Be(GfxMeshMode.Triangles);
		mesh.VertexCount.Should().Be(3);
		mesh.VertexOffset.Should().Be(0);
		mesh.IndexCount.Should().Be(0);
		mesh.IndexOffset.Should().Be(0);
		mesh.Bounds.Should().Be(bounds);
	}

	[Fact]
	public void can_create_indexed_mesh()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);
		//Act + Assert
		spec.Should().NotBeNull();

		var vertices = new float[] { 0, 0, 100, 0, 100, 100, 0, 100 };
		var vData = MemoryMarshal.AsBytes(vertices.AsSpan());
		using var vb = GfxMeshVertexBuffer.Create(vData);

		var indices = new ushort[] { 0, 1, 2, 0, 2, 3 };
		var iData = MemoryMarshal.AsBytes(indices.AsSpan());
		using var ib = GfxMeshIndexBuffer.Create(iData);

		var bounds = new GfxRect(0, 0, 100, 100);
		using var mesh = spec.ToMeshIndexed(
			GfxMeshMode.Triangles,
			vb,
			4,
			0,
			ib,
			6,
			0,
			null,
			null,
			bounds,
			out var errors);

		errors.Should().BeNull();
		mesh.Should().NotBeNull();
		mesh.IsValid.Should().BeTrue();
		mesh.Mode.Should().Be(GfxMeshMode.Triangles);
		mesh.VertexCount.Should().Be(4);
		mesh.VertexOffset.Should().Be(0);
		mesh.IndexCount.Should().Be(6);
		mesh.IndexOffset.Should().Be(0);
		mesh.Bounds.Should().Be(bounds);
	}

	[Fact]
	public void to_mesh_without_uniforms_returns_error_when_spec_declares_uniforms()
	{
		//Arrange
		const string fsWithUniform = @"
			uniform float2 uScale;
			float2 main(const Varyings varyings) {
				return varyings.position * uScale;
			}";

		var specBuilder = new GfxMeshSpecificationBuilder(SimpleVertexShader, fsWithUniform);
		specBuilder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);
		//Act
		using var spec = specBuilder.Build(out var specErrors);
		//Act + Assert
		spec.Should().NotBeNull();
		specErrors.Should().BeNull();

		using var vb = GfxMeshVertexBuffer.Create(24);
		using var mesh = spec.ToMesh(
			GfxMeshMode.Triangles,
			vb,
			3,
			0,
			null,
			null,
			new GfxRect(0, 0, 100, 100),
			out var meshErrors);

		mesh.Should().BeNull();
		meshErrors.Should().NotBeNull();
		meshErrors.Should().ContainEquivalentOf("uniform");
	}

	[Fact]
	public void disposing_borrowed_mesh_builder_does_not_dispose_shared_specification()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);
		//Act + Assert
		spec.Should().NotBeNull();

		using var vb = GfxMeshVertexBuffer.Create(MemoryMarshal.AsBytes(new float[] { 0, 0, 100, 0, 50, 100 }.AsSpan()));

		using (var firstBuilder = new GfxMeshBuilder(spec) { Bounds = new GfxRect(0, 0, 100, 100) })
		{
			firstBuilder.SetVertexBuffer(vb);
			using var firstMesh = firstBuilder.Build();
			firstMesh.Should().NotBeNull();
		}

		// Specification is still alive after firstBuilder.Dispose() and can be used by a second builder.
		spec.Handle.Should().NotBe(IntPtr.Zero);
		using var secondBuilder = new GfxMeshBuilder(spec) { Bounds = new GfxRect(0, 0, 100, 100) };
		secondBuilder.SetVertexBuffer(vb);
		using var secondMesh = secondBuilder.Build(out var errors);
		errors.Should().BeNull();
		secondMesh.Should().NotBeNull();
		secondMesh.IsValid.Should().BeTrue();
	}

	[Fact]
	public void specification_and_to_mesh_validate_negative_parameters()
	{
		//Act + Assert
		FluentActions.Invoking(() =>
			GfxMeshSpecification.Create(SimpleAttributes, 0, EmptyVaryings, SimpleVertexShader, SimpleFragmentShader, null, GfxAlphaType.Premul, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() =>
			GfxMeshSpecification.Create(SimpleAttributes, -8, EmptyVaryings, SimpleVertexShader, SimpleFragmentShader, null, GfxAlphaType.Premul, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() =>
			GfxMeshSpecification.Create(
				new[] { new GfxMeshSpecificationAttribute(GfxMeshSpecificationAttributeType.Float2, -4, "position") },
				8,
				EmptyVaryings,
				SimpleVertexShader,
				SimpleFragmentShader,
				null,
				GfxAlphaType.Premul,
				out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();

		using var spec = CreateSimpleSpec(out _);
		using var vb = GfxMeshVertexBuffer.Create(24);
		using var ib = GfxMeshIndexBuffer.Create(6);
		var bounds = new GfxRect(0, 0, 100, 100);

		FluentActions.Invoking(() => spec.ToMesh(GfxMeshMode.Triangles, vb, 0, 0, null, null, bounds, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => spec.ToMesh(GfxMeshMode.Triangles, vb, -1, 0, null, null, bounds, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => spec.ToMesh(GfxMeshMode.Triangles, vb, 3, -8, null, null, bounds, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();

		FluentActions.Invoking(() => spec.ToMeshIndexed(GfxMeshMode.Triangles, vb, 0, 0, ib, 3, 0, null, null, bounds, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => spec.ToMeshIndexed(GfxMeshMode.Triangles, vb, 3, -8, ib, 3, 0, null, null, bounds, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => spec.ToMeshIndexed(GfxMeshMode.Triangles, vb, 3, 0, ib, 0, 0, null, null, bounds, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		FluentActions.Invoking(() => spec.ToMeshIndexed(GfxMeshMode.Triangles, vb, 3, 0, ib, 3, -2, null, null, bounds, out _)).Should().ThrowExactly<ArgumentOutOfRangeException>();
	}

	[Fact]
	public void to_mesh_requires_vertex_buffer()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);

		//Assert
		FluentActions.Invoking(() =>
			spec.ToMesh(GfxMeshMode.Triangles, null, 3, 0, null, null, new GfxRect(0, 0, 100, 100), out _)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void to_mesh_indexed_requires_vertex_buffer()
	{
		//Arrange
		using var spec = CreateSimpleSpec(out _);
		//Act
		using var ib = GfxMeshIndexBuffer.Create(6);

		//Assert
		FluentActions.Invoking(() =>
			spec.ToMeshIndexed(GfxMeshMode.Triangles, null, 3, 0, ib, 3, 0, null, null, new GfxRect(0, 0, 100, 100), out _)).Should().ThrowExactly<ArgumentNullException>();
	}

	// Drawing tests

	[Fact]
	public void can_draw_mesh()
	{
		//Arrange
		using var cs = GfxColorSpace.CreateSrgb();
		var specBuilder = new GfxMeshSpecificationBuilder(SimpleVertexShader, ColorFragmentShader)
		{
			ColorSpace = cs,
			AlphaType = GfxAlphaType.Premul,
		};
		specBuilder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);
		//Act
		using var spec = specBuilder.Build(out _);

		//Act + Assert
		spec.Should().NotBeNull();
		spec.ColorSpace.Should().NotBeNull();

		var vertices = new float[] { 0, 0, 100, 0, 50, 100 };
		var data = MemoryMarshal.AsBytes(vertices.AsSpan());
		using var vb = GfxMeshVertexBuffer.Create(data);

		using var builder = new GfxMeshBuilder(spec) { Bounds = new GfxRect(0, 0, 100, 100) };
		builder.SetVertexBuffer(vb);
		using var mesh = builder.Build();

		mesh.Should().NotBeNull();

		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));
		var canvas = surface.Canvas;
		canvas.Clear(GfxColors.White);

		using var paint = new GfxPaint();
		canvas.DrawMesh(mesh, paint);

		using var image = surface.Snapshot();
		image.Should().NotBeNull();
	}

	[Fact]
	public void draw_mesh_with_blender()
	{
		//Arrange
		using var cs = GfxColorSpace.CreateSrgb();
		var specBuilder = new GfxMeshSpecificationBuilder(SimpleVertexShader, ColorFragmentShader)
		{
			ColorSpace = cs,
			AlphaType = GfxAlphaType.Premul,
		};
		specBuilder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);
		//Act
		using var spec = specBuilder.Build(out _);

		//Act + Assert
		spec.Should().NotBeNull();

		var vertices = new float[] { 0, 0, 100, 0, 50, 100 };
		var data = MemoryMarshal.AsBytes(vertices.AsSpan());
		using var vb = GfxMeshVertexBuffer.Create(data);

		using var builder = new GfxMeshBuilder(spec) { Bounds = new GfxRect(0, 0, 100, 100) };
		builder.SetVertexBuffer(vb);
		using var mesh = builder.Build();

		mesh.Should().NotBeNull();

		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));
		var canvas = surface.Canvas;
		canvas.Clear(GfxColors.White);

		using var paint = new GfxPaint();
		using var blender = GfxBlender.CreateBlendMode(GfxBlendMode.SrcOver);
		canvas.DrawMesh(mesh, blender, paint);

		using var image = surface.Snapshot();
		image.Should().NotBeNull();
	}

	[Fact]
	public void draw_mesh_requires_mesh()
	{
		//Arrange
		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));
		var canvas = surface.Canvas;
		//Act
		using var paint = new GfxPaint();

		//Assert
		FluentActions.Invoking(() => canvas.DrawMesh(null, paint)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void draw_mesh_requires_paint()
	{
		//Arrange
		using var spec = CreateSimpleSpec(out _);

		var vertices = new float[] { 0, 0, 100, 0, 50, 100 };
		var data = MemoryMarshal.AsBytes(vertices.AsSpan());
		using var vb = GfxMeshVertexBuffer.Create(data);

		using var builder = new GfxMeshBuilder(spec) { Bounds = new GfxRect(0, 0, 100, 100) };
		builder.SetVertexBuffer(vb);
		using var mesh = builder.Build();

		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));
		//Act
		var canvas = surface.Canvas;

		//Assert
		FluentActions.Invoking(() => canvas.DrawMesh(mesh, null)).Should().ThrowExactly<ArgumentNullException>();
	}

	[Fact]
	public void triangle_strip_mode_works()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);
		//Act + Assert
		spec.Should().NotBeNull();

		// 4 vertices forming a triangle strip (two triangles)
		var vertices = new float[] { 0, 0, 100, 0, 0, 100, 100, 100 };
		var data = MemoryMarshal.AsBytes(vertices.AsSpan());
		using var vb = GfxMeshVertexBuffer.Create(data);

		using var builder = new GfxMeshBuilder(spec)
		{
			Mode = GfxMeshMode.TriangleStrip,
			Bounds = new GfxRect(0, 0, 100, 100),
		};
		builder.SetVertexBuffer(vb);
		using var mesh = builder.Build(out var errors);

		errors.Should().BeNull();
		mesh.Should().NotBeNull();
		mesh.IsValid.Should().BeTrue();
	}

	[Fact]
	public void mesh_builder_creates_non_indexed_mesh()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);
		//Act + Assert
		spec.Should().NotBeNull();

		var vertices = new float[] { 0, 0, 100, 0, 50, 100 };
		var data = MemoryMarshal.AsBytes(vertices.AsSpan());
		using var vb = GfxMeshVertexBuffer.Create(data);

		using var builder = spec.CreateMeshBuilder();
		builder.Mode = GfxMeshMode.Triangles;
		builder.Bounds = new GfxRect(0, 0, 100, 100);
		builder.SetVertexBuffer(vb);

		builder.VertexStride.Should().Be(spec.VertexStride);
		builder.VertexBuffer.Should().Be(vb);
		builder.VertexCount.Should().Be(3);
		builder.VertexOffset.Should().Be(0);

		using var mesh = builder.Build();

		mesh.Should().NotBeNull();
		mesh.IsValid.Should().BeTrue();
	}

	[Fact]
	public void indexed_mesh_builder_creates_indexed_mesh()
	{
		//Act
		using var spec = CreateSimpleSpec(out _);
		//Act + Assert
		spec.Should().NotBeNull();

		var vertices = new float[] { 0, 0, 100, 0, 100, 100, 0, 100 };
		var vData = MemoryMarshal.AsBytes(vertices.AsSpan());
		using var vb = GfxMeshVertexBuffer.Create(vData);

		var indices = new ushort[] { 0, 1, 2, 0, 2, 3 };
		var iData = MemoryMarshal.AsBytes(indices.AsSpan());
		using var ib = GfxMeshIndexBuffer.Create(iData);

		using var builder = GfxMesh.CreateIndexedBuilder(spec);
		builder.Mode = GfxMeshMode.Triangles;
		builder.Bounds = new GfxRect(0, 0, 100, 100);
		builder.SetVertexBuffer(vb);

		// Building an indexed mesh before setting the index buffer must throw.
		FluentActions.Invoking(() => builder.Build()).Should().ThrowExactly<InvalidOperationException>();

		builder.SetIndexBuffer(ib);

		builder.VertexStride.Should().Be(spec.VertexStride);
		builder.IndexBuffer.Should().Be(ib);
		builder.IndexCount.Should().Be(6);
		builder.IndexOffset.Should().Be(0);

		// Polymorphic Build() through GfxMeshBuilder base reference must call GfxIndexedMeshBuilder.Build()
		GfxMeshBuilder baseBuilder = builder;
		using var mesh = baseBuilder.Build();

		mesh.Should().NotBeNull();
		mesh.IsValid.Should().BeTrue();
		mesh.IndexCount.Should().Be(6);
	}

	// Full-canvas quad (two triangles) covering a 100x100 area.
	private static readonly float[] QuadVertices = { 0, 0, 100, 0, 100, 100, 0, 100 };
	private static readonly ushort[] QuadIndices = { 0, 1, 2, 0, 2, 3 };

	private GfxMesh CreateFullCanvasRedMesh(GfxMeshSpecification spec, GfxIndexedMeshBuilder builder,
		GfxMeshVertexBuffer vb, GfxMeshIndexBuffer ib)
	{
		builder.Bounds = new GfxRect(0, 0, 100, 100);
		builder.SetVertexBuffer(vb);
		builder.SetIndexBuffer(ib);
		return builder.Build();
	}

	[Fact]
	public void draw_mesh_on_raster_surface_is_no_op()
	{
		//Arrange
		// On a CPU/raster surface DrawMesh is a documented no-op (upstream Skia limitation):
		// it must not crash and must not modify the canvas.
		using var cs = GfxColorSpace.CreateSrgb();
		//Act
		using var spec = GfxMeshSpecification.Create(
			SimpleAttributes, sizeof(float) * 2, EmptyVaryings,
			SimpleVertexShader, ColorFragmentShader, cs, GfxAlphaType.Premul, out var errors);
		//Act + Assert
		spec.Should().NotBeNull();
		errors.Should().BeNull();

		using var vb = GfxMeshVertexBuffer.Create(MemoryMarshal.AsBytes(QuadVertices.AsSpan()));
		using var ib = GfxMeshIndexBuffer.Create(MemoryMarshal.AsBytes(QuadIndices.AsSpan()));
		using var builder = spec.CreateIndexedMeshBuilder();
		using var mesh = CreateFullCanvasRedMesh(spec, builder, vb, ib);
		mesh.Should().NotBeNull();
		mesh.IsValid.Should().BeTrue();

		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));
		var canvas = surface.Canvas;
		canvas.Clear(GfxColors.White);

		using var paint = new GfxPaint { Color = GfxColors.White };
		canvas.DrawMesh(mesh, paint);
		canvas.Flush();

		using var img = surface.Snapshot();
		using var bmp = GfxBitmap.FromImage(img);
		bmp.GetPixel(50, 50).Should().Be(GfxColors.White); // unchanged — mesh was not drawn
	}

	[Fact]
	public void mesh_with_varyings_and_paint_shader_does_not_crash()
	{
		//Arrange
		// Verifies varyings + UV shader setup works (creation and draw don't crash)
		// Actual pixel output requires GPU backend (SkBitmapDevice::drawMesh is a no-op)
		const string vs = @"
			Varyings main(const Attributes attrs) {
				Varyings v;
				v.position = attrs.position;
				v.uv = attrs.uv;
				return v;
			}";

		const string fs = @"
			float2 main(const Varyings varyings) {
				return varyings.uv * float2(100.0, 100.0);
			}";

		var specBuilder = new GfxMeshSpecificationBuilder(vs, fs);
		specBuilder.AddAttribute("position", GfxMeshSpecificationAttributeType.Float2);
		specBuilder.AddAttribute("uv", GfxMeshSpecificationAttributeType.Float2);
		specBuilder.AddVarying("uv", GfxMeshSpecificationVaryingType.Float2);
		//Act
		using var spec = specBuilder.Build(out var errors);
		//Act + Assert
		spec.Should().NotBeNull();
		errors.Should().BeNull();

		// Quad covering 0,0 to 100,100 with UV 0-1
		var verts = new float[] {
			0, 0, 0, 0,
			100, 0, 1, 0,
			100, 100, 1, 1,
			0, 100, 0, 1,
		};
		var indices = new ushort[] { 0, 1, 2, 0, 2, 3 };

		using var vb = GfxMeshVertexBuffer.Create(MemoryMarshal.AsBytes(verts.AsSpan()));
		using var ib = GfxMeshIndexBuffer.Create(MemoryMarshal.AsBytes(indices.AsSpan()));

		using var builder = spec.CreateIndexedMeshBuilder();
		builder.Bounds = new GfxRect(0, 0, 100, 100);
		builder.SetVertexBuffer(vb);
		builder.SetIndexBuffer(ib);

		using var mesh = builder.Build();
		mesh.Should().NotBeNull();
		mesh.IsValid.Should().BeTrue();

		// Draw on CPU surface — no pixels expected, must not crash
		using var surface = GfxSurface.Create(new GfxImageInfo(100, 100));
		var canvas = surface.Canvas;
		canvas.Clear(GfxColors.White);

		using var shader = GfxShader.CreateColor(GfxColors.Green);
		using var paint = new GfxPaint { Shader = shader };
		canvas.DrawMesh(mesh, paint);
		canvas.Flush();
	}
}
