using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;
using UniformFlags = CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniformFlagsNative;
using UniformType = CodeBrix.GraphicsCore.Skia.GfxRuntimeEffectUniformTypeNative;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// Finds out the type of each uniform of an SkSL program and its place in the uniform data, which the main library asks
/// for by index and SkiaSharp does not tell.
/// </summary>
/// <remarks>
/// <para>
/// SkiaSharp says the names, in order, and writes a value of the right type and size to the right place. So the place and
/// the size are never calculated here: a value is written and looked for in the data.
/// </para>
/// <para>
/// That does not tell apart types that are written alike (<c>float2x2</c>, <c>float2[2]</c> and <c>float[4]</c>), so the
/// type comes from the declaration in the source. The program was compiled before, so the declaration is a valid one, and SkSL
/// has no preprocessor and no way to name a type. Whatever does not fit together is an exception, never a guess.
/// </para>
/// </remarks>
internal static unsafe class UniformLayout
{
    private static readonly Dictionary<string, (UniformType Type, bool Half)> Types = new Dictionary<string, (UniformType Type, bool Half)>
    {
        ["float"] = (UniformType.Float, false),
        ["float2"] = (UniformType.Float2, false),
        ["float3"] = (UniformType.Float3, false),
        ["float4"] = (UniformType.Float4, false),
        ["float2x2"] = (UniformType.Float2x2, false),
        ["float3x3"] = (UniformType.Float3x3, false),
        ["float4x4"] = (UniformType.Float4x4, false),
        ["half"] = (UniformType.Float, true),
        ["half2"] = (UniformType.Float2, true),
        ["half3"] = (UniformType.Float3, true),
        ["half4"] = (UniformType.Float4, true),
        ["half2x2"] = (UniformType.Float2x2, true),
        ["half3x3"] = (UniformType.Float3x3, true),
        ["half4x4"] = (UniformType.Float4x4, true),
        ["int"] = (UniformType.Int, false),
        ["int2"] = (UniformType.Int2, false),
        ["int3"] = (UniformType.Int3, false),
        ["int4"] = (UniformType.Int4, false),

        // The names that GLSL has for them.
        ["vec2"] = (UniformType.Float2, false),
        ["vec3"] = (UniformType.Float3, false),
        ["vec4"] = (UniformType.Float4, false),
        ["mat2"] = (UniformType.Float2x2, false),
        ["mat3"] = (UniformType.Float3x3, false),
        ["mat4"] = (UniformType.Float4x4, false),
        ["mat2x2"] = (UniformType.Float2x2, false),
        ["mat3x3"] = (UniformType.Float3x3, false),
        ["mat4x4"] = (UniformType.Float4x4, false),
        ["ivec2"] = (UniformType.Int2, false),
        ["ivec3"] = (UniformType.Int3, false),
        ["ivec4"] = (UniformType.Int4, false),
    };

    // Words that can stand between "uniform" and the type.
    private static readonly HashSet<string> Qualifiers = new HashSet<string> { "highp", "mediump", "lowp", "const", "in", "out", "inout", "flat", "noperspective" };

    /// <summary>Describes the uniforms of a compiled program.</summary>
    /// <param name="values">SkiaSharp's collection of the program's uniform values. It is changed.</param>
    /// <param name="sources">The SkSL source, or both sources of a mesh specification, each with the flag that its uniforms get.</param>
    /// <param name="operation">Filled in by the compiler.</param>
    /// <returns>One description for each uniform, in the order of the names. The names in it are null: the main library asks for them separately.</returns>
    /// <exception cref="PlatformNotSupportedException">The description cannot be found out with certainty.</exception>
    public static GfxRuntimeEffectUniformNative[] Read(S.SKRuntimeEffectUniforms values, (string Sksl, UniformFlags Flag)[] sources, [CallerMemberName] string operation = null)
    {
        GfxRuntimeEffectUniformNative[] uniforms = new GfxRuntimeEffectUniformNative[values.Count];
        if (uniforms.Length == 0) return uniforms;
        Dictionary<string, Declaration>[] declarations = Array.ConvertAll(sources, static source => Declarations(source.Sksl));
        for (int i = 0; i < uniforms.Length; i++)
        {
            string name = values.Names[i];
            Declaration declaration = null;
            UniformFlags flags = UniformFlags.None;
            for (int j = 0; j < sources.Length; j++)
            {
                // Skia describes a uniform that both sources declare by the first declaration.
                if (!declarations[j].TryGetValue(name, out Declaration found)) continue;
                declaration ??= found;
                flags |= sources[j].Flag;
            }

            if (declaration == null || !TryPlace(values, name, declaration, out int offset, out int count))
                throw NotOnAndroid.With("the uniform '" + name + "', whose type SkiaSharp does not tell and whose declaration in the SkSL source could not be read", operation);
            uniforms[i] = new GfxRuntimeEffectUniformNative { fOffset = offset, fType = declaration.Type, fCount = count, fFlags = declaration.Flags | flags };
        }

        return uniforms;
    }

    private static bool TryPlace(S.SKRuntimeEffectUniforms values, string name, Declaration declaration, out int offset, out int count)
    {
        int words = WordsOf(declaration.Type);
        int last = values.Size / sizeof(int) / words;

        // The size of an array can be a constant or a calculation. Only the right size is accepted, so it can be tried out.
        for (count = declaration.Count ?? 1; count <= last; count++)
        {
            if (TryWrite(values, name, declaration, words * count))
            {
                using S.SKData data = values.ToData();
                ReadOnlySpan<byte> bytes = data.AsSpan();
                offset = bytes.IndexOfAnyExcept((byte)0);
                int size = words * count * sizeof(int);
                return offset >= 0 && offset + size <= bytes.Length && !bytes.Slice(offset, size).Contains((byte)0) && !bytes[(offset + size)..].ContainsAnyExcept((byte)0);
            }

            if (declaration.Count != null) break;
        }

        offset = 0;
        return false;
    }

    // Writes a value without a zero byte. False when SkiaSharp says that the type or the size is wrong.
    private static bool TryWrite(S.SKRuntimeEffectUniforms values, string name, Declaration declaration, int words)
    {
        const int Pattern = 0x3F3F3F3F;
        bool isInt = declaration.Type >= UniformType.Int;
        bool isScalar = declaration.Type is UniformType.Float or UniformType.Int && (declaration.Flags & UniformFlags.Array) == 0;
        values.Reset();
        try
        {
            if (isInt && isScalar)
            {
                values.Add(name, Pattern);
            }
            else if (isInt)
            {
                int[] items = new int[words];
                Array.Fill(items, Pattern);
                values.Add(name, items);
            }
            else if (isScalar)
            {
                values.Add(name, BitConverter.Int32BitsToSingle(Pattern));
            }
            else
            {
                float[] items = new float[words];
                Array.Fill(items, BitConverter.Int32BitsToSingle(Pattern));
                values.Add(name, items);
            }

            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            return false;
        }
    }

    private static int WordsOf(UniformType type) => type switch
    {
        UniformType.Float or UniformType.Int => 1,
        UniformType.Float2 or UniformType.Int2 => 2,
        UniformType.Float3 or UniformType.Int3 => 3,
        UniformType.Float4 or UniformType.Int4 or UniformType.Float2x2 => 4,
        UniformType.Float3x3 => 9,
        UniformType.Float4x4 => 16,
        _ => throw new ArgumentOutOfRangeException(nameof(type)),
    };

    /// <summary>Reads the uniform declarations of a valid SkSL source. Shaders, color filters and blenders are left out.</summary>
    private static Dictionary<string, Declaration> Declarations(string sksl)
    {
        Dictionary<string, Declaration> declarations = new Dictionary<string, Declaration>();
        List<string> tokens = Tokens(sksl);
        int depth = 0;
        int start = 0;
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i] == "{") depth++;
            else if (tokens[i] == "}") depth--;
            if (depth > 0 || tokens[i] is not (";" or "}")) continue;
            ReadStatement(tokens.GetRange(start, i + 1 - start), declarations);
            start = i + 1;
        }

        return declarations;
    }

    // layout(...)? qualifier* uniform qualifier* type [size]? name [size]? (, name [size]?)* ;
    private static void ReadStatement(List<string> tokens, Dictionary<string, Declaration> declarations)
    {
        int i = tokens.IndexOf("uniform") + 1;
        if (i == 0) return;
        while (Qualifiers.Contains(tokens[i])) i++;
        if (!Types.TryGetValue(tokens[i], out (UniformType Type, bool Half) type)) return;
        List<string> modifiers = tokens.GetRange(0, i++);
        UniformFlags flags = UniformFlags.None;
        if (modifiers.Contains("color")) flags |= UniformFlags.Color;
        if (type.Half || (type.Type < UniformType.Int && (modifiers.Contains("mediump") || modifiers.Contains("lowp")))) flags |= UniformFlags.HalfPrecision;

        bool isArrayType = TryReadSize(tokens, ref i, out int? typeSize);
        do
        {
            string name = tokens[i++];
            bool isArray = TryReadSize(tokens, ref i, out int? size) || isArrayType;
            declarations[name] = new Declaration(type.Type, isArray ? flags | UniformFlags.Array : flags, isArray ? size ?? typeSize : 1);
        }
        while (tokens[i++] == ",");
    }

    // False when there is no size. The size is null when it is not a plain number.
    private static bool TryReadSize(List<string> tokens, ref int i, out int? size)
    {
        size = null;
        if (tokens[i] != "[") return false;
        int end = tokens.IndexOf("]", i);
        if (end == i + 2 && !tokens[i + 1].StartsWith('0') && int.TryParse(tokens[i + 1], NumberStyles.None, CultureInfo.InvariantCulture, out int number)) size = number;
        i = end + 1;
        return true;
    }

    // Words and single characters, without spaces, comments and directives (#version, #extension; each takes a line).
    private static List<string> Tokens(string sksl)
    {
        List<string> tokens = new List<string>();
        for (int i = 0; i < sksl.Length;)
        {
            int start = i;
            if (sksl[i] == '#' || sksl.AsSpan(i).StartsWith("//"))
            {
                while (i < sksl.Length && sksl[i] != '\n') i++;
            }
            else if (sksl.AsSpan(i).StartsWith("/*"))
            {
                // Skia takes a star and the character after it together, unless that ends the comment: "**/" does not.
                i += 2;
                while (i + 1 < sksl.Length && !(sksl[i] == '*' && sksl[i + 1] == '/')) i += sksl[i] == '*' ? 2 : 1;
                i += 2;
            }
            else if (IsWord(sksl[i]))
            {
                while (i < sksl.Length && IsWord(sksl[i])) i++;
                tokens.Add(sksl[start..i]);
            }
            else
            {
                if (!char.IsWhiteSpace(sksl[i])) tokens.Add(sksl[i].ToString());
                i++;
            }
        }

        return tokens;
    }

    private static bool IsWord(char character) => char.IsAsciiLetterOrDigit(character) || character == '_';

    /// <summary>A declared uniform. The count is 1 without an array, and null when only a constant or a calculation says it.</summary>
    private sealed record Declaration(UniformType Type, UniformFlags Flags, int? Count);
}
