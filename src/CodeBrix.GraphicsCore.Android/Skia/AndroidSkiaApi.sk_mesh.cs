using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_meshspecification_get_child_from_index (IntPtr spec, int index, GfxRuntimeEffectChildNative* cchild) =>
		throw NotOnAndroid.Operation ();

	internal override IntPtr sk_meshspecification_make (GfxMeshSpecificationAttributeNative* attributes, IntPtr attributeCount, IntPtr vertexStride, GfxMeshSpecificationVaryingNative* varyings, IntPtr varyingCount, IntPtr vs, IntPtr fs, IntPtr cs, GfxAlphaType at, IntPtr error)
	{
		S.SKMeshSpecificationAttribute[] inputs = new S.SKMeshSpecificationAttribute[Size (attributeCount)];
		for (int i = 0; i < inputs.Length; i++)
			inputs[i] = new S.SKMeshSpecificationAttribute ((S.SKMeshSpecificationAttributeType)attributes[i].fType, Size (attributes[i].fOffset), Marshal.PtrToStringUTF8 ((IntPtr)attributes[i].fName));
		S.SKMeshSpecificationVarying[] outputs = new S.SKMeshSpecificationVarying[Size (varyingCount)];
		for (int i = 0; i < outputs.Length; i++)
			outputs[i] = new S.SKMeshSpecificationVarying ((S.SKMeshSpecificationVaryingType)varyings[i].fType, Marshal.PtrToStringUTF8 ((IntPtr)varyings[i].fName));
		string vertexShader = HandleTable.Get<NativeText> (vs).ToString ();
		string fragmentShader = HandleTable.Get<NativeText> (fs).ToString ();
		S.SKMeshSpecification specification = S.SKMeshSpecification.Create (inputs, Size (vertexStride), outputs, vertexShader, fragmentShader, ColorSpace (cs), (S.SKAlphaType)at, out string errors);
		SetError (error, errors);
		return HandleTable.Own (specification == null ? null : new MeshSpecification (specification, vertexShader, fragmentShader));
	}

	internal override void sk_meshspecification_ref (IntPtr spec) =>
		HandleTable.AddReference (spec);

	internal override void sk_meshspecification_unref (IntPtr spec) =>
		HandleTable.Release (spec);

	internal override IntPtr sk_meshspecification_get_stride (IntPtr spec) =>
		Specification (spec).Skia.VertexStride;

	internal override IntPtr sk_meshspecification_get_colorspace (IntPtr spec) =>
		HandleTable.Own (Specification (spec).Skia, static skia => skia.ColorSpace);

	internal override IntPtr sk_meshspecification_get_children_size (IntPtr spec) =>
		Specification (spec).Skia.Children.Count;

	internal override void sk_meshspecification_get_child_name (IntPtr spec, int index, IntPtr name) =>
		HandleTable.Get<NativeText> (name).Set (Specification (spec).Skia.Children[index]);

	internal override IntPtr sk_meshspecification_get_uniform_byte_size (IntPtr spec) =>
		Specification (spec).Skia.UniformSize;

	internal override IntPtr sk_meshspecification_get_uniforms_size (IntPtr spec) =>
		Specification (spec).Skia.Uniforms.Count;

	internal override void sk_meshspecification_get_uniform_name (IntPtr spec, int index, IntPtr name) =>
		HandleTable.Get<NativeText> (name).Set (Specification (spec).Skia.Uniforms[index]);

	internal override void sk_meshspecification_get_uniform_from_index (IntPtr spec, int index, GfxRuntimeEffectUniformNative* cuniform)
	{
		MeshSpecification of = Specification (spec);
		if (of.Uniforms == null) {
			using S.SKRuntimeEffectUniforms values = new S.SKRuntimeEffectUniforms (of.Skia);
			of.Uniforms = UniformLayout.Read (values, new[] { (of.VertexShader, GfxRuntimeEffectUniformFlagsNative.Vertex), (of.FragmentShader, GfxRuntimeEffectUniformFlagsNative.Fragment) });
		}

		*cuniform = of.Uniforms[index];
	}

	// Skia makes no buffer without a size.
	internal override IntPtr sk_mesh_vertex_buffer_make (void* data, IntPtr size) =>
		size == IntPtr.Zero ? IntPtr.Zero : HandleTable.Own (data == null ? S.SKMeshVertexBuffer.Create (Size (size)) : S.SKMeshVertexBuffer.Create ((IntPtr)data, Size (size)));

	internal override IntPtr sk_mesh_vertex_buffer_copy (IntPtr buffer) =>
		HandleTable.Own (VertexBuffer (buffer).Copy ());

	internal override IntPtr sk_mesh_vertex_buffer_get_size (IntPtr buffer) =>
		VertexBuffer (buffer).Size;

	// The context is one of Ganesh, which the main library does not have.
	internal override bool sk_mesh_vertex_buffer_update (IntPtr buffer, IntPtr context, void* data, IntPtr offset, IntPtr size) =>
		context == IntPtr.Zero ? VertexBuffer (buffer).Update ((IntPtr)data, Size (offset), Size (size)) : throw NotOnAndroid.With ("a context");

	internal override IntPtr sk_mesh_index_buffer_make (void* data, IntPtr size) =>
		size == IntPtr.Zero ? IntPtr.Zero : HandleTable.Own (data == null ? S.SKMeshIndexBuffer.Create (Size (size)) : S.SKMeshIndexBuffer.Create ((IntPtr)data, Size (size)));

	internal override IntPtr sk_mesh_index_buffer_copy (IntPtr buffer) =>
		HandleTable.Own (IndexBuffer (buffer).Copy ());

	internal override IntPtr sk_mesh_index_buffer_get_size (IntPtr buffer) =>
		IndexBuffer (buffer).Size;

	internal override bool sk_mesh_index_buffer_update (IntPtr buffer, IntPtr context, void* data, IntPtr offset, IntPtr size) =>
		context == IntPtr.Zero ? IndexBuffer (buffer).Update ((IntPtr)data, Size (offset), Size (size)) : throw NotOnAndroid.With ("a context");

	internal override IntPtr sk_mesh_make (IntPtr spec, GfxMeshMakeArgsNative* args, IntPtr error)
	{
		using S.SKRuntimeEffectUniforms uniforms = EffectInputs.Uniforms (new ReadOnlySpan<byte> (args->fUniformData, Size (args->fUniformSize)));
		using S.SKRuntimeEffectChildren children = EffectInputs.Children (args->fChildren, Size (args->fChildCount));
		S.SKMesh mesh = Specification (spec).Skia.ToMesh (
			(S.SKMeshMode)args->fMode, VertexBuffer (args->fVB), Size (args->fVCount), Size (args->fVOffset), uniforms, children, *(S.SKRect*)&args->fBounds, out string errors);
		SetError (error, errors);
		return Holding (HandleTable.Own (mesh), args->fChildren, Size (args->fChildCount));
	}

	internal override IntPtr sk_mesh_make_indexed (IntPtr spec, GfxMeshMakeIndexedArgsNative* args, IntPtr error)
	{
		using S.SKRuntimeEffectUniforms uniforms = EffectInputs.Uniforms (new ReadOnlySpan<byte> (args->fUniformData, Size (args->fUniformSize)));
		using S.SKRuntimeEffectChildren children = EffectInputs.Children (args->fChildren, Size (args->fChildCount));
		S.SKMesh mesh = Specification (spec).Skia.ToMeshIndexed (
			(S.SKMeshMode)args->fMode, VertexBuffer (args->fVB), Size (args->fVCount), Size (args->fVOffset), IndexBuffer (args->fIB), Size (args->fICount), Size (args->fIOffset), uniforms, children, *(S.SKRect*)&args->fBounds, out string errors);
		SetError (error, errors);
		return Holding (HandleTable.Own (mesh), args->fChildren, Size (args->fChildCount));
	}

	internal override void sk_mesh_delete (IntPtr mesh) =>
		HandleTable.Release (mesh);

	internal override bool sk_mesh_get_is_valid (IntPtr mesh) =>
		Mesh (mesh).IsValid;

	internal override GfxMeshMode sk_mesh_get_mode (IntPtr mesh) =>
		(GfxMeshMode)Mesh (mesh).Mode;

	internal override IntPtr sk_mesh_get_vertex_count (IntPtr mesh) =>
		Mesh (mesh).VertexCount;

	internal override IntPtr sk_mesh_get_vertex_offset (IntPtr mesh) =>
		Mesh (mesh).VertexOffset;

	internal override IntPtr sk_mesh_get_index_count (IntPtr mesh) =>
		Mesh (mesh).IndexCount;

	internal override IntPtr sk_mesh_get_index_offset (IntPtr mesh) =>
		Mesh (mesh).IndexOffset;

	internal override void sk_mesh_get_bounds (IntPtr mesh, GfxRect* bounds) =>
		*(S.SKRect*)bounds = Mesh (mesh).Bounds;

	private static S.SKMesh Mesh (IntPtr handle) => HandleTable.Get<S.SKMesh> (handle);

	private static S.SKMeshVertexBuffer VertexBuffer (IntPtr handle) => HandleTable.Get<S.SKMeshVertexBuffer> (handle);

	private static S.SKMeshIndexBuffer IndexBuffer (IntPtr handle) => HandleTable.Get<S.SKMeshIndexBuffer> (handle);

	private static MeshSpecification Specification (IntPtr handle) => HandleTable.Get<MeshSpecification> (handle);

	/// <summary>A mesh specification with its sources, which are needed to describe its uniforms.</summary>
	private sealed class MeshSpecification (S.SKMeshSpecification skia, string vertexShader, string fragmentShader) : IDisposable
	{
		public S.SKMeshSpecification Skia { get; } = skia;

		public string VertexShader { get; } = vertexShader;

		public string FragmentShader { get; } = fragmentShader;

		/// <summary>The uniforms, once somebody asked for them.</summary>
		public GfxRuntimeEffectUniformNative[] Uniforms { get; set; }

		public void Dispose () => Skia.Dispose ();
	}
}
