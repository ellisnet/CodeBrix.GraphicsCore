using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// The uniform data and the children of a runtime effect or a mesh, in the form SkiaSharp takes them. The main library passes
/// bytes and a list; SkiaSharp takes two collections that it fills by name.
/// </summary>
/// <remarks>
/// SkiaSharp passes on the content of the collections and does not look at the program they were made for. So they are made
/// here for a small program with one array of floats of the right size, or with the right number of children. The bytes
/// arrive unchanged, whatever they mean, and Skia itself checks whether they fit the effect.
/// </remarks>
internal static unsafe class EffectInputs
{
    private static readonly ConcurrentDictionary<int, S.SKRuntimeEffect> WithFloats = new ConcurrentDictionary<int, S.SKRuntimeEffect>();
    private static readonly ConcurrentDictionary<int, S.SKRuntimeEffect> WithChildren = new ConcurrentDictionary<int, S.SKRuntimeEffect>();

    /// <summary>A collection whose data are the given bytes.</summary>
    /// <param name="data">The uniform data.</param>
    /// <param name="operation">Filled in by the compiler.</param>
    /// <returns>The collection. The caller disposes it.</returns>
    public static S.SKRuntimeEffectUniforms Uniforms(ReadOnlySpan<byte> data, [CallerMemberName] string operation = null)
    {
        (int count, int rest) = Math.DivRem(data.Length, sizeof(float));
        if (rest != 0) throw NotOnAndroid.With("uniform data of " + data.Length + " bytes, which is not a multiple of four", operation);
        S.SKRuntimeEffectUniforms uniforms = new S.SKRuntimeEffectUniforms(WithFloats.GetOrAdd(count, static count => Compile(count == 0 ? "" : "uniform float u[" + count + "];")));
        if (count != 0)
        {
            fixed (byte* bytes = data) uniforms.Add("u", new ReadOnlySpan<float>(bytes, count));
        }

        return uniforms;
    }

    /// <summary>A collection with the given children.</summary>
    /// <param name="handles">Handles of shaders, color filters and blenders; zero for a child that is not set.</param>
    /// <param name="count">How many.</param>
    /// <returns>The collection. The caller disposes it.</returns>
    public static S.SKRuntimeEffectChildren Children(IntPtr* handles, int count)
    {
        S.SKRuntimeEffectChildren children = new S.SKRuntimeEffectChildren(WithChildren.GetOrAdd(count, static count =>
        {
            StringBuilder declarations = new StringBuilder();
            for (int i = 0; i < count; i++) declarations.Append("uniform shader c").Append(i).Append(';');
            return Compile(declarations.ToString());
        }));
        for (int i = 0; i < count; i++)
        {
            S.SKObject child = HandleTable.Get<S.SKObject>(handles[i]);
            if (child == null) continue;
            children.Add(children.Names[i], child switch
            {
                S.SKShader shader => new S.SKRuntimeEffectChild(shader),
                S.SKColorFilter filter => new S.SKRuntimeEffectChild(filter),
                S.SKBlender blender => new S.SKRuntimeEffectChild(blender),
                _ => throw new ArgumentException("A " + child.GetType().Name + " cannot be the child of a runtime effect."),
            });
        }

        return children;
    }

    private static S.SKRuntimeEffect Compile(string declarations) =>
        S.SKRuntimeEffect.CreateShader(declarations + "half4 main(float2 p) { return half4(0); }", out string errors) ??
        throw new InvalidOperationException("CodeBrix.GraphicsCore.Android: SkiaSharp did not compile a runtime effect: " + errors);
}
