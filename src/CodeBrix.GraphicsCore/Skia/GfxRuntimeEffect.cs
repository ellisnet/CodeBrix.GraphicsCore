using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

/// <summary>Represents a compiled SkSL runtime effect that can be used to create shaders, color filters, or blenders.</summary>
/// <remarks />
public unsafe class GfxRuntimeEffect : GfxObject, IGfxReferenceCounted
{
	private string[] children;
	private string[] uniforms;

	internal GfxRuntimeEffect (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	// Create*

	/// <summary>Compiles SkSL source code into a shader runtime effect.</summary>
	/// <param name="sksl">The SkSL shader source code.</param>
	/// <param name="errors">Returns any compilation errors.</param>
	/// <returns>A new runtime effect, or <see langword="null" /> if compilation failed.</returns>
	/// <remarks />
	public static GfxRuntimeEffect CreateShader (string sksl, out string errors)
	{
		using var s = new GfxString (sksl);
		using var errorString = new GfxString ();
		var effect = GetObject (SkiaApi.sk_runtimeeffect_make_for_shader (s.Handle, errorString.Handle));
		errors = errorString?.ToString ();
		if (errors?.Length == 0)
			errors = null;
		return effect;
	}

	/// <summary>Compiles SkSL source code into a color filter runtime effect.</summary>
	/// <param name="sksl">The SkSL color filter source code.</param>
	/// <param name="errors">Returns any compilation errors.</param>
	/// <returns>A new runtime effect, or <see langword="null" /> if compilation failed.</returns>
	/// <remarks />
	public static GfxRuntimeEffect CreateColorFilter (string sksl, out string errors)
	{
		using var s = new GfxString (sksl);
		using var errorString = new GfxString ();
		var effect = GetObject (SkiaApi.sk_runtimeeffect_make_for_color_filter (s.Handle, errorString.Handle));
		errors = errorString?.ToString ();
		if (errors?.Length == 0)
			errors = null;
		return effect;
	}

	/// <summary>Compiles SkSL source code into a blender runtime effect.</summary>
	/// <param name="sksl">The SkSL blender source code.</param>
	/// <param name="errors">Returns any compilation errors.</param>
	/// <returns>A new runtime effect, or <see langword="null" /> if compilation failed.</returns>
	/// <remarks />
	public static GfxRuntimeEffect CreateBlender (string sksl, out string errors)
	{
		using var s = new GfxString (sksl);
		using var errorString = new GfxString ();
		var effect = GetObject (SkiaApi.sk_runtimeeffect_make_for_blender (s.Handle, errorString.Handle));
		errors = errorString?.ToString ();
		if (errors?.Length == 0)
			errors = null;
		return effect;
	}

	// Build*

	/// <summary>Compiles SkSL source code and returns a shader builder.</summary>
	/// <param name="sksl">The SkSL shader source code.</param>
	/// <returns>A new shader builder.</returns>
	/// <remarks />
	public static GfxRuntimeShaderBuilder BuildShader (string sksl)
	{
		var effect = CreateShader (sksl, out var errors);
		ValidateResult (effect, errors);
		return new GfxRuntimeShaderBuilder (effect);
	}

	/// <summary>Compiles SkSL source code and returns a color filter builder.</summary>
	/// <param name="sksl">The SkSL color filter source code.</param>
	/// <returns>A new color filter builder.</returns>
	/// <remarks />
	public static GfxRuntimeColorFilterBuilder BuildColorFilter (string sksl)
	{
		var effect = CreateColorFilter (sksl, out var errors);
		ValidateResult (effect, errors);
		return new GfxRuntimeColorFilterBuilder (effect);
	}

	/// <summary>Compiles SkSL source code and returns a blender builder.</summary>
	/// <param name="sksl">The SkSL blender source code.</param>
	/// <returns>A new blender builder.</returns>
	/// <remarks />
	public static GfxRuntimeBlenderBuilder BuildBlender (string sksl)
	{
		var effect = CreateBlender (sksl, out var errors);
		ValidateResult (effect, errors);
		return new GfxRuntimeBlenderBuilder (effect);
	}

	private static void ValidateResult (GfxRuntimeEffect effect, string errors)
	{
		if (effect is null) {
			if (string.IsNullOrEmpty (errors))
				throw new GfxRuntimeEffectBuilderException ($"Failed to compile the runtime effect. There was an unknown error.");
			else
				throw new GfxRuntimeEffectBuilderException ($"Failed to compile the runtime effect. There was an error: {errors}");
		}
	}

	// properties

	/// <summary>Gets the total size in bytes required for all uniforms.</summary>
	/// <value>The uniform data size in bytes.</value>
	/// <remarks />
	public int UniformSize {
		get {
			var size = (int)SkiaApi.sk_runtimeeffect_get_uniform_byte_size (Handle);
			GC.KeepAlive (this);
			return size;
		}
	}

	/// <summary>Gets the names of child effects declared in the SkSL source.</summary>
	/// <value>A list of child effect names.</value>
	/// <remarks />
	public IReadOnlyList<string> Children =>
		children ??= GetChildrenNames ().ToArray ();

	/// <summary>Gets the names of uniforms declared in the SkSL source.</summary>
	/// <value>A list of uniform names.</value>
	/// <remarks />
	public IReadOnlyList<string> Uniforms =>
		uniforms ??= GetUniformNames ().ToArray ();

	// Get*Names

	private IEnumerable<string> GetChildrenNames ()
	{
		var count = (int)SkiaApi.sk_runtimeeffect_get_children_size (Handle);
		using var str = new GfxString ();
		for (var i = 0; i < count; i++) {
			SkiaApi.sk_runtimeeffect_get_child_name (Handle, i, str.Handle);
			yield return str.ToString ();
		}
		GC.KeepAlive (this);
	}

	private IEnumerable<string> GetUniformNames ()
	{
		var count = (int)SkiaApi.sk_runtimeeffect_get_uniforms_size (Handle);
		using var str = new GfxString ();
		for (var i = 0; i < count; i++) {
			SkiaApi.sk_runtimeeffect_get_uniform_name (Handle, i, str.Handle);
			yield return str.ToString ();
		}
		GC.KeepAlive (this);
	}

	// ToShader

	/// <summary>Creates a shader from this runtime effect with default uniforms.</summary>
	/// <returns>A new shader.</returns>
	/// <remarks />
	public GfxShader ToShader () =>
		ToShader (null, null, null);

	/// <summary>Creates a shader from this runtime effect with the specified uniforms.</summary>
	/// <param name="uniforms">The uniform values to use.</param>
	/// <returns>A new shader.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxRuntimeEffectUniforms uniforms) =>
		ToShader (uniforms.ToData (), null, null);

	/// <summary>Creates a shader from this runtime effect with the specified uniforms and children.</summary>
	/// <param name="uniforms">The uniform values to use.</param>
	/// <param name="children">The child effects to use.</param>
	/// <returns>A new shader.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxRuntimeEffectUniforms uniforms, GfxRuntimeEffectChildren children) =>
		ToShader (uniforms.ToData (), children.ToArray (), null);

	/// <summary>Creates a shader from this runtime effect with the specified uniforms, children, and local matrix.</summary>
	/// <param name="uniforms">The uniform values to use.</param>
	/// <param name="children">The child effects to use.</param>
	/// <param name="localMatrix">The local transformation matrix to apply.</param>
	/// <returns>A new shader.</returns>
	/// <remarks />
	public GfxShader ToShader (GfxRuntimeEffectUniforms uniforms, GfxRuntimeEffectChildren children, GfxMatrix localMatrix) =>
		ToShader (uniforms.ToData (), children.ToArray (), &localMatrix);

	private GfxShader ToShader (GfxData uniforms, GfxObject[] children, GfxMatrix* localMatrix)
	{
		var uniformsHandle = uniforms?.Handle ?? IntPtr.Zero;
		using var childrenHandles = Utils.RentHandlesArray (children, true);

		fixed (IntPtr* ch = childrenHandles) {
			var shader = GfxShader.GetObject (SkiaApi.sk_runtimeeffect_make_shader (Handle, uniformsHandle, ch, (IntPtr)childrenHandles.Length, localMatrix));
			GC.KeepAlive (uniforms);
			GC.KeepAlive (this);
			return shader;
		}
	}

	// ToColorFilter

	/// <summary>Creates a color filter from this runtime effect with default uniforms.</summary>
	/// <returns>A new color filter.</returns>
	/// <remarks />
	public GfxColorFilter ToColorFilter () =>
		ToColorFilter ((GfxData)null, null);

	/// <summary>Creates a color filter from this runtime effect with the specified uniforms.</summary>
	/// <param name="uniforms">The uniform values to use.</param>
	/// <returns>A new color filter.</returns>
	/// <remarks />
	public GfxColorFilter ToColorFilter (GfxRuntimeEffectUniforms uniforms) =>
		ToColorFilter (uniforms.ToData (), null);

	private GfxColorFilter ToColorFilter (GfxData uniforms) =>
		ToColorFilter (uniforms, null);

	/// <summary>Creates a color filter from this runtime effect with the specified uniforms and children.</summary>
	/// <param name="uniforms">The uniform values to use.</param>
	/// <param name="children">The child effects to use.</param>
	/// <returns>A new color filter.</returns>
	/// <remarks />
	public GfxColorFilter ToColorFilter (GfxRuntimeEffectUniforms uniforms, GfxRuntimeEffectChildren children) =>
		ToColorFilter (uniforms.ToData (), children.ToArray ());

	private GfxColorFilter ToColorFilter (GfxData uniforms, GfxObject[] children)
	{
		var uniformsHandle = uniforms?.Handle ?? IntPtr.Zero;
		using var childrenHandles = Utils.RentHandlesArray (children, true);

		fixed (IntPtr* ch = childrenHandles) {
			var colorFilter = GfxColorFilter.GetObject (SkiaApi.sk_runtimeeffect_make_color_filter (Handle, uniformsHandle, ch, (IntPtr)childrenHandles.Length));
			GC.KeepAlive (uniforms);
			GC.KeepAlive (this);
			return colorFilter;
		}
	}

	// ToBlender

	/// <summary>Creates a blender from this runtime effect with default uniforms.</summary>
	/// <returns>A new blender.</returns>
	/// <remarks />
	public GfxBlender ToBlender () =>
		ToBlender ((GfxData)null, null);

	/// <summary>Creates a blender from this runtime effect with the specified uniforms.</summary>
	/// <param name="uniforms">The uniform values to use.</param>
	/// <returns>A new blender.</returns>
	/// <remarks />
	public GfxBlender ToBlender (GfxRuntimeEffectUniforms uniforms) =>
		ToBlender (uniforms.ToData (), null);

	private GfxBlender ToBlender (GfxData uniforms) =>
		ToBlender (uniforms, null);

	/// <summary>Creates a blender from this runtime effect with the specified uniforms and children.</summary>
	/// <param name="uniforms">The uniform values to use.</param>
	/// <param name="children">The child effects to use.</param>
	/// <returns>A new blender.</returns>
	/// <remarks />
	public GfxBlender ToBlender (GfxRuntimeEffectUniforms uniforms, GfxRuntimeEffectChildren children) =>
		ToBlender (uniforms.ToData (), children.ToArray ());

	private GfxBlender ToBlender (GfxData uniforms, GfxObject[] children)
	{
		var uniformsHandle = uniforms?.Handle ?? IntPtr.Zero;
		using var childrenHandles = Utils.RentHandlesArray (children, true);

		fixed (IntPtr* ch = childrenHandles) {
			var blender = GfxBlender.GetObject (SkiaApi.sk_runtimeeffect_make_blender (Handle, uniformsHandle, ch, (IntPtr)childrenHandles.Length));
			GC.KeepAlive (uniforms);
			GC.KeepAlive (this);
			return blender;
		}
	}

	//

	internal static GfxRuntimeEffect GetObject (IntPtr handle) =>
		GetOrAddObject (handle, (h, o) => new GfxRuntimeEffect (h, o));
}

/// <summary>Represents a collection of uniform values for an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffect" />.</summary>
/// <remarks>This class manages uniform data that is passed to SkSL shaders, color filters, and blenders. Uniforms are identified by name and can hold various data types including floats, integers, colors, and matrices.</remarks>
public unsafe class GfxRuntimeEffectUniforms : IEnumerable<string>, IDisposable
{
	internal readonly struct Variable
	{
		public Variable (int index, string name, GfxRuntimeEffectUniformNative uniform)
		{
			Index = index;
			Name = name;
			Offset = (int)uniform.fOffset;
			Type = uniform.fType;
			Count = uniform.fCount;
			Flags = uniform.fFlags;
		}

		public int Index { get; }

		public string Name { get; }

		public int Offset { get; }

		public GfxRuntimeEffectUniformTypeNative Type { get; }

		public int Count { get; }

		public GfxRuntimeEffectUniformFlagsNative Flags { get; }

		public int ElementSize => Type switch {
			GfxRuntimeEffectUniformTypeNative.Float => sizeof (float),
			GfxRuntimeEffectUniformTypeNative.Float2 => sizeof (float) * 2,
			GfxRuntimeEffectUniformTypeNative.Float3 => sizeof (float) * 3,
			GfxRuntimeEffectUniformTypeNative.Float4 => sizeof (float) * 4,
			GfxRuntimeEffectUniformTypeNative.Float2x2 => sizeof (float) * 2 * 2,
			GfxRuntimeEffectUniformTypeNative.Float3x3 => sizeof (float) * 3 * 3,
			GfxRuntimeEffectUniformTypeNative.Float4x4 => sizeof (float) * 4 * 4,
			GfxRuntimeEffectUniformTypeNative.Int => sizeof (int),
			GfxRuntimeEffectUniformTypeNative.Int2 => sizeof (int) * 2,
			GfxRuntimeEffectUniformTypeNative.Int3 => sizeof (int) * 3,
			GfxRuntimeEffectUniformTypeNative.Int4 => sizeof (int) * 4,
			_ => throw new ArgumentOutOfRangeException (nameof (Type), $"Unknown variable type: '{Type}'"),
		};

		public int Size => ElementSize * Count;
	}

	private readonly string[] names;
	private readonly Dictionary<string, Variable> uniforms;
	private GfxData data;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniforms" /> class for the specified runtime effect.</summary>
	/// <param name="effect">The runtime effect that defines the available uniforms.</param>
	/// <remarks>The constructor initializes the uniform data buffer based on the uniforms declared in the effect's SkSL code.</remarks>
	public GfxRuntimeEffectUniforms (GfxRuntimeEffect effect)
	{
		if (effect == null)
			throw new ArgumentNullException (nameof (effect));

		names = effect.Uniforms.ToArray ();
		uniforms = new Dictionary<string, Variable> (names.Length);
		data = effect.UniformSize is int size && size > 0
			? GfxData.Create (effect.UniformSize)
			: GfxData.Empty;
		data.Span.Clear ();

		for (var i = 0; i < names.Length; i++) {
			var name = names[i];
			GfxRuntimeEffectUniformNative uniform;
			SkiaApi.sk_runtimeeffect_get_uniform_from_index (effect.Handle, i, &uniform);
			uniforms[name] = new Variable (i, name, uniform);
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniforms" /> class for the uniforms declared by a mesh specification.</summary>
	/// <param name="specification">The mesh specification whose uniforms are exposed.</param>
	/// <remarks />
	public GfxRuntimeEffectUniforms (GfxMeshSpecification specification)
	{
		if (specification == null)
			throw new ArgumentNullException (nameof (specification));

		names = specification.Uniforms.ToArray ();
		uniforms = new Dictionary<string, Variable> ();
		data = specification.UniformSize is int size && size > 0
			? GfxData.Create (specification.UniformSize)
			: GfxData.Empty;
		data.Span.Clear ();

		for (var i = 0; i < names.Length; i++) {
			var name = names[i];
			GfxRuntimeEffectUniformNative uniform;
			SkiaApi.sk_meshspecification_get_uniform_from_index (specification.Handle, i, &uniform);
			uniforms[name] = new Variable (i, name, uniform);
		}
		GC.KeepAlive (specification);
	}

	/// <summary>Gets the list of uniform names defined by the runtime effect.</summary>
	/// <value>A read-only list of uniform names.</value>
	/// <remarks />
	public IReadOnlyList<string> Names =>
		names;

	internal IReadOnlyList<Variable> Variables =>
		uniforms.Values.OrderBy (v => v.Index).ToArray ();

	/// <summary>Gets the number of uniforms in this collection.</summary>
	/// <value>The number of uniforms defined by the runtime effect.</value>
	/// <remarks />
	public int Count =>
		names.Length;

	/// <summary>Gets the total size of all uniform data in bytes.</summary>
	/// <value>The total size of the uniform data buffer in bytes.</value>
	/// <remarks />
	public int Size =>
		(int)data.Size;

	/// <summary>Resets all uniform values to their default state (zero).</summary>
	/// <remarks />
	public void Reset ()
	{
		data.Span.Clear ();
	}

	/// <summary>Determines whether a uniform with the specified name exists in this collection.</summary>
	/// <param name="name">The name of the uniform to check for.</param>
	/// <returns><see langword="true" /> if a uniform with the specified name exists; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public bool Contains (string name) =>
		Array.IndexOf (names, name) != -1;

	/// <summary>Sets the value of the uniform with the specified name.</summary>
	/// <param name="name">The name of the uniform as declared in the SkSL code.</param>
	/// <value>The value to assign to the uniform.</value>
	/// <remarks>The value type must be compatible with the uniform type declared in the SkSL code.</remarks>
	public GfxRuntimeEffectUniform this[string name] {
		set => Add (name, value);
	}

	/// <summary>Adds or updates a uniform value by name.</summary>
	/// <param name="name">The name of the uniform as declared in the SkSL code.</param>
	/// <param name="value">The value to assign to the uniform.</param>
	/// <remarks>The value type must be compatible with the uniform type declared in the SkSL code.</remarks>
	public void Add (string name, GfxRuntimeEffectUniform value)
	{
		var index = Array.IndexOf (names, name);

		if (index == -1)
			throw new ArgumentOutOfRangeException (name, $"Variable was not found for name: '{name}'.");

		var uniform = uniforms[name];

		// validate the types first
		if (!ValidateTypes (value.Type, uniform.Type, (uniform.Flags & GfxRuntimeEffectUniformFlagsNative.Array) != 0, uniform.Count))
			throw new ArgumentOutOfRangeException (nameof (value), $"Unable to write a '{value.Type}' value to a '{uniform.Type}' uniform.");

		var slice = data.Span.Slice (uniform.Offset, uniform.Size);

		// validate the sizes and then write
		value.WriteTo (slice);
	}

	/// <summary>Creates a copy of the uniform data as an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> object.</summary>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxData" /> object containing a copy of the uniform data.</returns>
	/// <remarks>The returned data can be passed to methods like <see cref="M:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffect.ToShader(CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniforms)" />.</remarks>
	public GfxData ToData ()
	{
		if (data.Size == 0)
			return GfxData.Empty;

		return GfxData.CreateCopy (data.Data, data.Size);
	}

	internal GfxData RawData => data;

	/// <summary>Returns an enumerator that iterates through the uniform names.</summary>
	/// <returns>An enumerator that can be used to iterate through the uniform names.</returns>
	/// <remarks />
	IEnumerator IEnumerable.GetEnumerator () =>
		GetEnumerator ();

	/// <summary>Returns an enumerator that iterates through the uniform names.</summary>
	/// <returns>An enumerator that can be used to iterate through the uniform names.</returns>
	/// <remarks />
	public IEnumerator<string> GetEnumerator () =>
		((IEnumerable<string>)names).GetEnumerator ();

	/// <summary>Releases all resources used by this object.</summary>
	/// <remarks />
	public void Dispose () =>
		data.Dispose ();

	private bool ValidateTypes (GfxRuntimeEffectUniform.DataType valueType, GfxRuntimeEffectUniformTypeNative uniformType, bool isArray, int arraySize) =>
		valueType switch {
			GfxRuntimeEffectUniform.DataType.Float => uniformType switch {
				GfxRuntimeEffectUniformTypeNative.Float when !isArray => true,
				_ => false,
			},
			GfxRuntimeEffectUniform.DataType.FloatArray => uniformType switch {
				GfxRuntimeEffectUniformTypeNative.Float when isArray => true,
				GfxRuntimeEffectUniformTypeNative.Float2 => true,
				GfxRuntimeEffectUniformTypeNative.Float3 => true,
				GfxRuntimeEffectUniformTypeNative.Float4 => true,
				GfxRuntimeEffectUniformTypeNative.Float2x2 => true,
				GfxRuntimeEffectUniformTypeNative.Float3x3 => true,
				GfxRuntimeEffectUniformTypeNative.Float4x4 => true,
				_ => false,
			},
			GfxRuntimeEffectUniform.DataType.Int32 => uniformType switch {
				GfxRuntimeEffectUniformTypeNative.Int when !isArray => true,
				_ => false,
			},
			GfxRuntimeEffectUniform.DataType.Int32Array => uniformType switch {
				GfxRuntimeEffectUniformTypeNative.Int when isArray => true,
				GfxRuntimeEffectUniformTypeNative.Int2 => true,
				GfxRuntimeEffectUniformTypeNative.Int3 => true,
				GfxRuntimeEffectUniformTypeNative.Int4 => true,
				_ => false,
			},
			GfxRuntimeEffectUniform.DataType.Color => uniformType switch {
				GfxRuntimeEffectUniformTypeNative.Float3 => true,
				GfxRuntimeEffectUniformTypeNative.Float4 => true,
				_ => false,
			},
			_ => false,
		};
}

/// <summary>Represents a collection of child shaders or color filters for use with <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffect" />.</summary>
/// <remarks />
public class GfxRuntimeEffectChildren : IEnumerable<string>, IDisposable
{
	private readonly string[] names;
	private readonly GfxObject[] children;

	/// <summary>Creates a new instance of <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectChildren" /> for the specified effect.</summary>
	/// <param name="effect">The runtime effect that defines the available child slots.</param>
	/// <remarks />
	public GfxRuntimeEffectChildren (GfxRuntimeEffect effect)
	{
		_ = effect ?? throw new ArgumentNullException (nameof (effect));

		names = effect.Children.ToArray ();
		children = new GfxObject[names.Length];
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectChildren" /> class for the child slots declared by a mesh specification.</summary>
	/// <param name="specification">The mesh specification whose child slots are exposed.</param>
	/// <remarks />
	public GfxRuntimeEffectChildren (GfxMeshSpecification specification)
	{
		_ = specification ?? throw new ArgumentNullException (nameof (specification));

		names = specification.Children.ToArray ();
		children = new GfxObject[names.Length];
	}

	/// <summary>Gets the list of child slot names defined by the runtime effect.</summary>
	/// <value>A read-only list of child slot names.</value>
	/// <remarks />
	public IReadOnlyList<string> Names =>
		names;

	/// <summary>Gets the number of child slots defined by the runtime effect.</summary>
	/// <value>The number of child slots.</value>
	/// <remarks />
	public int Count =>
		names.Length;

	/// <summary>Clears all assigned child objects from all slots.</summary>
	/// <remarks />
	public void Reset () =>
		Array.Clear (children, 0, children.Length);

	/// <summary>Determines whether a child slot with the specified name exists.</summary>
	/// <param name="name">The name of the child slot to check.</param>
	/// <returns><see langword="true" /> if a child slot with the name exists; otherwise, <see langword="false" />.</returns>
	/// <remarks />
	public bool Contains (string name) =>
		Array.IndexOf (names, name) != -1;

	/// <summary>Sets the child object for the specified slot.</summary>
	/// <param name="name">The name of the child slot.</param>
	/// <value>The child object assigned to the slot.</value>
	/// <remarks />
	public GfxRuntimeEffectChild? this[string name] {
		set => Add (name, value);
	}

	/// <summary>Adds a child object to the specified child slot.</summary>
	/// <param name="name">The name of the child slot as defined in the SkSL shader.</param>
	/// <param name="value">The shader, color filter, or blender to assign to the child slot.</param>
	/// <remarks />
	public void Add (string name, GfxRuntimeEffectChild? value)
	{
		var index = Array.IndexOf (names, name);

		if (index == -1)
			throw new ArgumentOutOfRangeException (name, $"Variable was not found for name: '{name}'.");

		children[index] = value?.Value;
	}

	/// <summary>Returns all child objects as an array.</summary>
	/// <returns>An array containing all assigned child objects.</returns>
	/// <remarks />
	public GfxObject[] ToArray () =>
		children.ToArray ();

	internal GfxObject[] RawChildren => children;

	/// <summary>Returns an enumerator that iterates through the child slot names.</summary>
	/// <returns>An enumerator for the child slot names.</returns>
	/// <remarks />
	IEnumerator IEnumerable.GetEnumerator () =>
		GetEnumerator ();

	/// <summary>Returns an enumerator that iterates through the child slot names.</summary>
	/// <returns>An enumerator for the child slot names.</returns>
	/// <remarks />
	public IEnumerator<string> GetEnumerator () =>
		((IEnumerable<string>)names).GetEnumerator ();

	/// <summary>Releases all resources used by this instance.</summary>
	/// <remarks />
	public void Dispose ()
	{
	}
}

/// <summary>Represents a uniform value that can be passed to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffect" />.</summary>
/// <remarks>This ref struct wraps various data types (floats, integers, colors, matrices) and provides implicit conversions for convenient assignment to runtime effect uniforms.</remarks>
public unsafe readonly ref struct GfxRuntimeEffectUniform
{
	internal enum DataType
	{
		Empty,

		Float,
		FloatArray,
		Int32,
		Int32Array,
		Color,
	}

	/// <summary>Gets an empty uniform value.</summary>
	/// <value>An empty <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> instance.</value>
	/// <remarks />
	public static GfxRuntimeEffectUniform Empty => default;

	// fields

	private readonly float floatValue;
	private readonly ReadOnlySpan<float> floatArray;

	private readonly int intValue;
	private readonly ReadOnlySpan<int> intArray;

	private readonly GfxColorF colorValue;

	// ctor

	private GfxRuntimeEffectUniform (
		DataType type,
		int size,
		float floatValue = default,
		ReadOnlySpan<float> floatArray = default,
		int intValue = default,
		ReadOnlySpan<int> intArray = default,
		GfxColorF colorValue = default)
	{
		Type = type;
		Size = size;

		this.floatValue = floatValue;
		this.floatArray = floatArray;

		this.intValue = intValue;
		this.intArray = intArray;

		this.colorValue = colorValue;
	}

	// properties

	/// <summary>Gets a value indicating whether this uniform is empty.</summary>
	/// <value><see langword="true" /> if this uniform is empty; otherwise, <see langword="false" />.</value>
	/// <remarks />
	public bool IsEmpty => Type == DataType.Empty;

	/// <summary>Gets the size of the uniform data in bytes.</summary>
	/// <value>The size of the uniform data in bytes.</value>
	/// <remarks />
	public int Size { get; }

	internal DataType Type { get; }

	// converters

	// float

	/// <summary>Converts a <see cref="T:System.Single" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The float value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the float value.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (float value) =>
		new GfxRuntimeEffectUniform (DataType.Float, sizeof (float), floatValue: value);

	/// <summary>Converts an array of <see cref="T:System.Single" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The float array to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the float array.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (float[] value) => (ReadOnlySpan<float>)value;

	/// <summary>Converts a <see cref="T:System.Span`1" /> of <see cref="T:System.Single" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The span of floats to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the float values.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (Span<float> value) => (ReadOnlySpan<float>)value;

	/// <summary>Converts a <see cref="T:System.ReadOnlySpan`1" /> of <see cref="T:System.Single" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The read-only span of floats to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the float values.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (ReadOnlySpan<float> value) =>
		new GfxRuntimeEffectUniform (DataType.FloatArray, sizeof (float) * value.Length, floatArray: value);

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The point value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the point as a float2.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (GfxPoint value) => (ReadOnlySpan<float>)new[] { value.X, value.Y };

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSize" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The size value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the size as a float2.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (GfxSize value) => (ReadOnlySpan<float>)new[] { value.Width, value.Height };

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPoint3" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The 3D point value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the point as a float3.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (GfxPoint3 value) => (ReadOnlySpan<float>)new[] { value.X, value.Y, value.Z };

	// int

	/// <summary>Converts an <see cref="T:System.Int32" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The integer value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the integer value.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (int value) =>
		new GfxRuntimeEffectUniform (DataType.Int32, sizeof (int), intValue: value);

	/// <summary>Converts an array of <see cref="T:System.Int32" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The integer array to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the integer array.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (int[] value) => (ReadOnlySpan<int>)value;

	/// <summary>Converts a <see cref="T:System.Span`1" /> of <see cref="T:System.Int32" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The span of integers to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the integer values.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (Span<int> value) => (ReadOnlySpan<int>)value;

	/// <summary>Converts a <see cref="T:System.ReadOnlySpan`1" /> of <see cref="T:System.Int32" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The read-only span of integers to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the integer values.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (ReadOnlySpan<int> value) =>
		new GfxRuntimeEffectUniform (DataType.Int32Array, sizeof (int) * value.Length, intArray: value);

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxPointI" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The integer point value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the point as an int2.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (GfxPointI value) => (ReadOnlySpan<int>)new[] { value.X, value.Y };

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxSizeI" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The integer size value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the size as an int2.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (GfxSizeI value) => (ReadOnlySpan<int>)new[] { value.Width, value.Height };

	// color

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColor" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The color value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the color value.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (GfxColor value) => (GfxColorF)value;

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxColorF" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The color value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the color value.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (GfxColorF value) =>
		new GfxRuntimeEffectUniform (DataType.Color, sizeof (float) * 4, colorValue: value);

	// float matrix

	/// <summary>Converts a jagged array of <see cref="T:System.Single" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The jagged float array to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the flattened float values.</returns>
	/// <remarks>The jagged array is flattened into a single contiguous array of floats.</remarks>
	public static implicit operator GfxRuntimeEffectUniform (float[][] value)
	{
		var floats = new List<float> ();
		foreach (var array in value) {
			floats.AddRange (array);
		}
		return floats.ToArray ();
	}

	/// <summary>Converts an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxMatrix" /> to an <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" />.</summary>
	/// <param name="value">The matrix value to convert.</param>
	/// <returns>A new <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniform" /> containing the matrix values as a float array.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectUniform (GfxMatrix value) => value.Values;

	// writer

	/// <summary>Writes the uniform data to the specified byte span.</summary>
	/// <param name="data">The destination span to write the uniform data to.</param>
	/// <remarks>The destination span must have sufficient capacity to hold the uniform data.</remarks>
	public void WriteTo (Span<byte> data)
	{
		switch (Type) {
			// float
			case DataType.Float when data.Length == sizeof (float):
				fixed (void* v = &floatValue)
					new ReadOnlySpan<byte> (v, Size).CopyTo (data);
				break;
			case DataType.Float:
				throw new ArgumentOutOfRangeException (nameof (Type), $"Unknown float data type length: {data.Length}");

			// float array
			case DataType.FloatArray when data.Length == sizeof (int) * floatArray.Length:
				fixed (void* v = floatArray)
					new ReadOnlySpan<byte> (v, Size).CopyTo (data);
				break;
			case DataType.FloatArray:
				throw new ArgumentOutOfRangeException (nameof (Type), $"Unknown float array data type length: {data.Length}");

			// int
			case DataType.Int32 when data.Length == sizeof (int):
				fixed (void* v = &intValue)
					new ReadOnlySpan<byte> (v, Size).CopyTo (data);
				break;
			case DataType.Int32:
				throw new ArgumentOutOfRangeException (nameof (Type), $"Unknown int data type length: {data.Length}");

			// int array
			case DataType.Int32Array when data.Length == sizeof (int) * intArray.Length:
				fixed (void* v = intArray)
					new ReadOnlySpan<byte> (v, Size).CopyTo (data);
				break;
			case DataType.Int32Array:
				throw new ArgumentOutOfRangeException (nameof (Type), $"Unknown int array data type length: {data.Length}");

			// colors
			case DataType.Color when data.Length == sizeof (float) * 3:
				void* vc3 = stackalloc[] { colorValue.Red, colorValue.Green, colorValue.Blue };
				new ReadOnlySpan<byte> (vc3, data.Length).CopyTo (data);
				break;
			case DataType.Color when data.Length == sizeof (float) * 4:
				void* vc4 = stackalloc[] { colorValue.Red, colorValue.Green, colorValue.Blue, colorValue.Alpha };
				new ReadOnlySpan<byte> (vc4, data.Length).CopyTo (data);
				break;
			case DataType.Color:
				throw new ArgumentOutOfRangeException (nameof (Type), $"Unknown color data type length: {data.Length}");

			// empty
			case DataType.Empty:
				data.Fill (0);
				break;

			// error
			default:
				throw new ArgumentOutOfRangeException (nameof (Type), $"Unknown data type: '{Type}'");
		}
	}
}

/// <summary>Represents a child effect that can be passed to a runtime effect, wrapping a shader, color filter, or blender.</summary>
/// <remarks />
public unsafe readonly struct GfxRuntimeEffectChild
{
	private readonly GfxObject value;

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectChild" /> struct that wraps a shader.</summary>
	/// <param name="shader">The shader to wrap as a child effect.</param>
	/// <remarks />
	public GfxRuntimeEffectChild (GfxShader shader)
	{
		value = shader;
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectChild" /> struct that wraps a color filter.</summary>
	/// <param name="colorFilter">The color filter to wrap as a child effect.</param>
	/// <remarks />
	public GfxRuntimeEffectChild (GfxColorFilter colorFilter)
	{
		value = colorFilter;
	}

	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectChild" /> struct that wraps a blender.</summary>
	/// <param name="blender">The blender to wrap as a child effect.</param>
	/// <remarks />
	public GfxRuntimeEffectChild (GfxBlender blender)
	{
		value = blender;
	}

	/// <summary>Gets the underlying object wrapped by this child effect.</summary>
	/// <value>The wrapped shader, color filter, or blender.</value>
	/// <remarks />
	public GfxObject Value => value;

	/// <summary>Gets the shader wrapped by this child effect, or <see langword="null" /> if this child wraps a different type.</summary>
	/// <value>The wrapped shader, or <see langword="null" />.</value>
	/// <remarks />
	public GfxShader Shader => value as GfxShader;

	/// <summary>Gets the color filter wrapped by this child effect, or <see langword="null" /> if this child wraps a different type.</summary>
	/// <value>The wrapped color filter, or <see langword="null" />.</value>
	/// <remarks />
	public GfxColorFilter ColorFilter => value as GfxColorFilter;

	/// <summary>Gets the blender wrapped by this child effect, or <see langword="null" /> if this child wraps a different type.</summary>
	/// <value>The wrapped blender, or <see langword="null" />.</value>
	/// <remarks />
	public GfxBlender Blender => value as GfxBlender;

	/// <summary>Implicitly converts a shader to a child effect.</summary>
	/// <param name="shader">The shader to convert.</param>
	/// <returns>A new child effect wrapping the shader.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectChild (GfxShader shader) => new (shader);

	/// <summary>Implicitly converts a color filter to a child effect.</summary>
	/// <param name="colorFilter">The color filter to convert.</param>
	/// <returns>A new child effect wrapping the color filter.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectChild (GfxColorFilter colorFilter) => new (colorFilter);

	/// <summary>Implicitly converts a blender to a child effect.</summary>
	/// <param name="blender">The blender to convert.</param>
	/// <returns>A new child effect wrapping the blender.</returns>
	/// <remarks />
	public static implicit operator GfxRuntimeEffectChild (GfxBlender blender) => new (blender);
}

/// <summary>The exception that is thrown when a runtime effect builder encounters an error.</summary>
/// <remarks />
public class GfxRuntimeEffectBuilderException : ApplicationException
{
	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectBuilderException" /> class with the specified error message.</summary>
	/// <param name="message">The error message that explains the reason for the exception.</param>
	/// <remarks />
	public GfxRuntimeEffectBuilderException (string message)
		: base (message)
	{
	}
}

/// <summary>Base class for building runtime effects with uniforms and child effects.</summary>
/// <remarks />
public class GfxRuntimeEffectBuilder : IDisposable
{
	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectBuilder" /> class for the specified runtime effect.</summary>
	/// <param name="effect">The compiled runtime effect to build upon.</param>
	/// <remarks />
	public GfxRuntimeEffectBuilder (GfxRuntimeEffect effect)
	{
		Effect = effect;

		Uniforms = new GfxRuntimeEffectUniforms (effect);
		Children = new GfxRuntimeEffectChildren (effect);
	}

	/// <summary>Gets the runtime effect this builder is configured for.</summary>
	/// <value>The runtime effect instance.</value>
	/// <remarks />
	public GfxRuntimeEffect Effect { get; }

	/// <summary>Gets the collection of uniform values for this builder.</summary>
	/// <value>The uniforms collection that can be used to set uniform values by name.</value>
	/// <remarks />
	public GfxRuntimeEffectUniforms Uniforms { get; }

	/// <summary>Gets the collection of child effects for this builder.</summary>
	/// <value>The child effects collection that can be used to set shader, color filter, or blender children.</value>
	/// <remarks />
	public GfxRuntimeEffectChildren Children { get; }

	/// <summary>Releases all resources used by this builder.</summary>
	/// <remarks />
	public void Dispose ()
	{
		Uniforms.Dispose ();
		Children.Dispose ();
		Effect.Dispose ();
	}
}

/// <summary>A builder for creating shaders from SkSL runtime effects.</summary>
/// <remarks />
public class GfxRuntimeShaderBuilder : GfxRuntimeEffectBuilder
{
	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeShaderBuilder" /> class for the specified runtime effect.</summary>
	/// <param name="effect">The compiled shader runtime effect.</param>
	/// <remarks />
	public GfxRuntimeShaderBuilder (GfxRuntimeEffect effect)
		: base (effect)
	{
	}

	/// <summary>Builds a shader using the configured uniforms and children.</summary>
	/// <returns>A new shader, or <see langword="null" /> if the build failed.</returns>
	/// <remarks />
	public GfxShader Build () =>
		Effect.ToShader (Uniforms, Children);

	/// <summary>Builds a shader using the configured uniforms and children with a local transformation matrix.</summary>
	/// <param name="localMatrix">The local transformation matrix to apply to the shader.</param>
	/// <returns>A new shader, or <see langword="null" /> if the build failed.</returns>
	/// <remarks />
	public GfxShader Build (GfxMatrix localMatrix) =>
		Effect.ToShader (Uniforms, Children, localMatrix);
}

/// <summary>A builder for creating color filters from SkSL runtime effects.</summary>
/// <remarks />
public class GfxRuntimeColorFilterBuilder : GfxRuntimeEffectBuilder
{
	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeColorFilterBuilder" /> class for the specified runtime effect.</summary>
	/// <param name="effect">The compiled color filter runtime effect.</param>
	/// <remarks />
	public GfxRuntimeColorFilterBuilder (GfxRuntimeEffect effect)
		: base (effect)
	{
	}

	/// <summary>Builds a color filter using the configured uniforms and children.</summary>
	/// <returns>A new color filter, or <see langword="null" /> if the build failed.</returns>
	/// <remarks />
	public GfxColorFilter Build () =>
		Effect.ToColorFilter (Uniforms, Children);
}

/// <summary>A builder for creating blenders from SkSL runtime effects.</summary>
/// <remarks />
public class GfxRuntimeBlenderBuilder : GfxRuntimeEffectBuilder
{
	/// <summary>Initializes a new instance of the <see cref="T:CodeBrix.GraphicsCore.Skia.GfxRuntimeBlenderBuilder" /> class for the specified runtime effect.</summary>
	/// <param name="effect">The compiled blender runtime effect.</param>
	/// <remarks />
	public GfxRuntimeBlenderBuilder (GfxRuntimeEffect effect)
		: base (effect)
	{
	}

	/// <summary>Builds a blender using the configured uniforms and children.</summary>
	/// <returns>A new blender, or <see langword="null" /> if the build failed.</returns>
	/// <remarks />
	public GfxBlender Build () =>
		Effect.ToBlender (Uniforms, Children);
}
