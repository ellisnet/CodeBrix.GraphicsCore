using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_runtimeeffect_get_child_from_index (IntPtr effect, int index, GfxRuntimeEffectChildNative* cchild) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_runtimeeffect_get_child_from_name (IntPtr effect, void* name, IntPtr len, GfxRuntimeEffectChildNative* cchild) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_runtimeeffect_get_uniform_from_name (IntPtr effect, void* name, IntPtr len, GfxRuntimeEffectUniformNative* cuniform) =>
		throw NotOnAndroid.Operation ();

	internal override void sk_runtimeeffect_unref (IntPtr effect) =>
		HandleTable.Release (effect);

	internal override IntPtr sk_runtimeeffect_make_for_shader (IntPtr sksl, IntPtr error) =>
		Compile (sksl, error, S.SKRuntimeEffect.CreateShader);

	internal override IntPtr sk_runtimeeffect_make_for_color_filter (IntPtr sksl, IntPtr error) =>
		Compile (sksl, error, S.SKRuntimeEffect.CreateColorFilter);

	internal override IntPtr sk_runtimeeffect_make_for_blender (IntPtr sksl, IntPtr error) =>
		Compile (sksl, error, S.SKRuntimeEffect.CreateBlender);

	internal override IntPtr sk_runtimeeffect_get_children_size (IntPtr effect) =>
		Effect (effect).Skia.Children.Count;

	internal override void sk_runtimeeffect_get_child_name (IntPtr effect, int index, IntPtr name) =>
		HandleTable.Get<NativeText> (name).Set (Effect (effect).Skia.Children[index]);

	internal override IntPtr sk_runtimeeffect_get_uniform_byte_size (IntPtr effect) =>
		Effect (effect).Skia.UniformSize;

	internal override IntPtr sk_runtimeeffect_get_uniforms_size (IntPtr effect) =>
		Effect (effect).Skia.Uniforms.Count;

	internal override void sk_runtimeeffect_get_uniform_name (IntPtr effect, int index, IntPtr name) =>
		HandleTable.Get<NativeText> (name).Set (Effect (effect).Skia.Uniforms[index]);

	internal override void sk_runtimeeffect_get_uniform_from_index (IntPtr effect, int index, GfxRuntimeEffectUniformNative* cuniform)
	{
		RuntimeEffect of = Effect (effect);
		if (of.Uniforms == null) {
			using S.SKRuntimeEffectUniforms values = new S.SKRuntimeEffectUniforms (of.Skia);
			of.Uniforms = UniformLayout.Read (values, new[] { (of.Sksl, GfxRuntimeEffectUniformFlagsNative.None) });
		}

		*cuniform = of.Uniforms[index];
	}

	internal override IntPtr sk_runtimeeffect_make_shader (IntPtr effect, IntPtr uniforms, IntPtr* children, IntPtr childCount, GfxMatrix* localMatrix)
	{
		using S.SKRuntimeEffectUniforms values = EffectInputs.Uniforms (Bytes (uniforms));
		using S.SKRuntimeEffectChildren inputs = EffectInputs.Children (children, Size (childCount));
		S.SKRuntimeEffect skia = Effect (effect).Skia;
		return Holding (HandleTable.Own (localMatrix == null ? skia.ToShader (values, inputs) : skia.ToShader (values, inputs, *(S.SKMatrix*)localMatrix)), children, Size (childCount));
	}

	internal override IntPtr sk_runtimeeffect_make_color_filter (IntPtr effect, IntPtr uniforms, IntPtr* children, IntPtr childCount)
	{
		using S.SKRuntimeEffectUniforms values = EffectInputs.Uniforms (Bytes (uniforms));
		using S.SKRuntimeEffectChildren inputs = EffectInputs.Children (children, Size (childCount));
		return Holding (HandleTable.Own (Effect (effect).Skia.ToColorFilter (values, inputs)), children, Size (childCount));
	}

	internal override IntPtr sk_runtimeeffect_make_blender (IntPtr effect, IntPtr uniforms, IntPtr* children, IntPtr childCount)
	{
		using S.SKRuntimeEffectUniforms values = EffectInputs.Uniforms (Bytes (uniforms));
		using S.SKRuntimeEffectChildren inputs = EffectInputs.Children (children, Size (childCount));
		return Holding (HandleTable.Own (Effect (effect).Skia.ToBlender (values, inputs)), children, Size (childCount));
	}

	private delegate S.SKRuntimeEffect CompileEffect (string sksl, out string errors);

	private static IntPtr Compile (IntPtr sksl, IntPtr error, CompileEffect compile)
	{
		string source = HandleTable.Get<NativeText> (sksl).ToString ();
		S.SKRuntimeEffect effect = compile (source, out string errors);
		SetError (error, errors);
		return HandleTable.Own (effect == null ? null : new RuntimeEffect (effect, source));
	}

	/// <summary>Skia changes the text only when there is an error. The caller may not want it and pass zero.</summary>
	private static void SetError (IntPtr error, string errors)
	{
		if (!string.IsNullOrEmpty (errors)) HandleTable.Get<NativeText> (error)?.Set (errors);
	}

	private static RuntimeEffect Effect (IntPtr handle) => HandleTable.Get<RuntimeEffect> (handle);

	// No data counts as empty data, as in Skia.
	private static ReadOnlySpan<byte> Bytes (IntPtr data) => data == IntPtr.Zero ? default : Data (data).AsSpan ();

	/// <summary>A runtime effect with its source, which is needed to describe its uniforms.</summary>
	private sealed class RuntimeEffect (S.SKRuntimeEffect skia, string sksl) : IDisposable
	{
		public S.SKRuntimeEffect Skia { get; } = skia;

		public string Sksl { get; } = sksl;

		/// <summary>The uniforms, once somebody asked for them.</summary>
		public GfxRuntimeEffectUniformNative[] Uniforms { get; set; }

		public void Dispose () => Skia.Dispose ();
	}
}
