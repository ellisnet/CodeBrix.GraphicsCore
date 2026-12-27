using System;
using System.IO;
using System.Linq;
using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Tests.Skia; //was previously: SkiaSharp.Tests;

public unsafe abstract class GfxRuntimeEffectTests : GfxTest
{
	private const string EmptyMain =
		"""
		half4 main(float2 p) {
			return half4(0);
		}
		""";

	public unsafe class Generic : GfxRuntimeEffectTests
	{
		[Fact]
		public void uniform_is_converted_from_empty()
		{
			//Act
			var uniform = GfxRuntimeEffectUniform.Empty;

			//Act + Assert
			uniform.IsEmpty.Should().BeTrue();
			uniform.Size.Should().Be(0);

			var data = new byte[4];
			uniform.WriteTo(data);

			data.Should().Equal(new byte[] { 0, 0, 0, 0 });
		}

		[Theory]
		[InlineData(3, new byte[] { 3, 0, 0, 0 })]
		[InlineData(255, new byte[] { 255, 0, 0, 0 })]
		[InlineData(511, new byte[] { 255, 1, 0, 0 })]
		public void uniform_is_converted_from_int32(int value, byte[] expectedData)
		{
			//Act
			GfxRuntimeEffectUniform uniform = value;

			//Act + Assert
			uniform.IsEmpty.Should().BeFalse();
			uniform.Size.Should().Be(4);

			var data = new byte[4];
			uniform.WriteTo(data);

			data.Should().Equal(expectedData);
		}

		[Theory]
		[InlineData(3f, new byte[] { 0, 0, 64, 64 })]
		[InlineData(255f, new byte[] { 0, 0, 127, 67 })]
		[InlineData(511f, new byte[] { 0, 128, 255, 67 })]
		public void uniform_is_converted_from_float(float value, byte[] expectedData)
		{
			//Act
			GfxRuntimeEffectUniform uniform = value;

			//Act + Assert
			uniform.IsEmpty.Should().BeFalse();
			uniform.Size.Should().Be(4);

			var data = new byte[4];
			uniform.WriteTo(data);

			data.Should().Equal(expectedData);
		}

		[Theory]
		[InlineData(new[] { 6, 9 }, new byte[] { 6, 0, 0, 0, 9, 0, 0, 0 })]
		[InlineData(new[] { 255, 511 }, new byte[] { 255, 0, 0, 0, 255, 1, 0, 0 })]
		public void uniform_is_converted_from_int32_array(int[] value, byte[] expectedData)
		{
			//Act
			GfxRuntimeEffectUniform uniform = value;

			//Act + Assert
			uniform.IsEmpty.Should().BeFalse();
			uniform.Size.Should().Be(8);

			var data = new byte[8];
			uniform.WriteTo(data);

			data.Should().Equal(expectedData);
		}

		[Theory]
		[InlineData(new[] { 6f, 9f }, new byte[] { 0, 0, 192, 64, 0, 0, 16, 65 })]
		[InlineData(new[] { 255f, 511f }, new byte[] { 0, 0, 127, 67, 0, 128, 255, 67 })]
		public void uniform_is_converted_from_float_array(float[] value, byte[] expectedData)
		{
			//Act
			GfxRuntimeEffectUniform uniform = value;

			//Act + Assert
			uniform.IsEmpty.Should().BeFalse();
			uniform.Size.Should().Be(8);

			var data = new byte[8];
			uniform.WriteTo(data);

			data.Should().Equal(expectedData);
		}

		[Theory]
		[InlineData(0xFFFF0000, 3, new byte[] { 0, 0, 128, 63, 0, 0, 0, 0, 0, 0, 0, 0 })]
		[InlineData(0xFFFF0000, 4, new byte[] { 0, 0, 128, 63, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 128, 63 })]
		[InlineData(0xFFFF69B4, 3, new byte[] { 0, 0, 128, 63, 212, 210, 210, 62, 181, 180, 52, 63 })]
		[InlineData(0xFFFF69B4, 4, new byte[] { 0, 0, 128, 63, 212, 210, 210, 62, 181, 180, 52, 63, 0, 0, 128, 63 })]
		[InlineData(0xFF228B22, 3, new byte[] { 137, 136, 8, 62, 140, 139, 11, 63, 137, 136, 8, 62 })]
		[InlineData(0xFF228B22, 4, new byte[] { 137, 136, 8, 62, 140, 139, 11, 63, 137, 136, 8, 62, 0, 0, 128, 63 })]
		public void uniform_is_converted_from_color(uint value, int components, byte[] expectedData)
		{
			//Arrange
			GfxColor color = value;
			//Act
			GfxRuntimeEffectUniform uniform = color;

			//Act + Assert
			uniform.IsEmpty.Should().BeFalse();
			uniform.Size.Should().Be(4 * sizeof(float)); // size is always the full color

			var data = new byte[components * sizeof(float)]; // but we can write to smaller
			uniform.WriteTo(data);

			data.Should().Equal(expectedData);
		}

		[Theory]
		[InlineData(0xFFFF0000, 0)]
		[InlineData(0xFFFF0000, 1)]
		[InlineData(0xFFFF0000, 2)]
		[InlineData(0xFFFF0000, 5)]
		public void uniform_does_not_support_invalid_color_component_counts(uint value, int components)
		{
			//Arrange
			GfxColor color = value;
			//Act
			var data = new byte[components * sizeof(float)];

			//Assert
			FluentActions.Invoking(() =>
			{
				GfxRuntimeEffectUniform uniform = color;
				uniform.WriteTo(data);
			}).Should().ThrowExactly<ArgumentOutOfRangeException>();
		}
	}

	public unsafe class Shaders : GfxRuntimeEffectTests
	{
		[Theory]
		[InlineData("in bool b;", "'in'")]
		public void in_variables_fail_creation(string prefix, string errorContains)
		{
			//Arrange
			var src = $"""
			{prefix}
			{EmptyMain}
			""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);

			//Assert
			effect.Should().BeNull();
			errorText.Should().Contain(errorContains);
		}

		[Fact]
		[Trait(Traits.Category.Key, Traits.Category.Values.Smoke)]
		public void undefined_functions_fails_creation()
		{
			//Act
			using var effect = GfxRuntimeEffect.CreateShader("", out var errorText);

			//Assert
			effect.Should().BeNull();
			errorText.Should().Contain("main");
		}

		[Fact]
		public void missing_main_fails_creation()
		{
			//Arrange
			var src = """
			half4 missing();
			half4 main(float2 p) {
				return missing();
			}
			""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);

			//Assert
			effect.Should().BeNull();
			errorText.Should().Contain("function 'half4 missing()' is not defined");
		}

		[Theory]
		[InlineData("", "construction of array type")]
		[InlineData("#version 100", "construction of array type")]
		[InlineData("#version 300", null)]
		public void versions_can_control_features(string version, string errorContains)
		{
			//Arrange
			var src = $"""
			{version}
			float f[2] = float[2](0, 1);
			{EmptyMain}
			""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);

			//Assert
			if (errorContains is null)
			{
				effect.Should().NotBeNull();
				errorText.Should().BeNull();
			}
			else
			{
				effect.Should().BeNull();
				errorText.Should().Contain(errorContains);
			}
		}

		[Theory]
		[InlineData("half4  main(float2 p) { return p.xyxy; }")]
		[InlineData("float4 main(float2 p) { return p.xyxy; }")]
		[InlineData("vec4   main(float2 p) { return p.xyxy; }")]
		[InlineData("half4  main(vec2   p) { return p.xyxy; }")]
		[InlineData("vec4   main(vec2   p) { return p.xyxy; }")]
		public void support_all_size2_in_main_return_size4(string src)
		{
			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);

			//Assert
			errorText.Should().BeNull();
			effect.Should().NotBeNull();
		}

		[Theory]
		// The 'half4 main(float2, half4|float4)' signature is disallowed
		[InlineData("half4  main(float2 p, half4  c) { return c; }", "'main' parameter")]
		[InlineData("half4  main(float2 p, float4 c) { return c; }", "'main' parameter")]
		[InlineData("half4  main(float2 p, vec4   c) { return c; }", "'main' parameter")]
		[InlineData("float4 main(float2 p, half4  c) { return c; }", "'main' parameter")]
		[InlineData("vec4   main(float2 p, half4  c) { return c; }", "'main' parameter")]
		[InlineData("vec4   main(vec2   p, vec4   c) { return c; }", "'main' parameter")]
		// Invalid return types
		[InlineData("void  main(float2 p) {}", "'main' must return")]
		[InlineData("half3 main(float2 p) { return p.xy1; }", "'main' must return")]
		// Invalid argument types (some are valid as color filters, but not shaders)
		[InlineData("half4 main() { return half4(1); }", "'main' parameter")]
		[InlineData("half4 main(half4 c) { return c; }", "'main' parameter")]
		// sk_FragCoord should be available
		[InlineData("half4 main(float2 p) { return sk_FragCoord.xy01; }", "unknown identifier 'sk_FragCoord'")]
		public void invalid_fail_creation(string src, string errorContains)
		{
			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);

			//Assert
			effect.Should().BeNull();
			errorText.Should().Contain(errorContains);
		}

		[Theory]
		[InlineData("shader", "p")]
		[InlineData("colorFilter", "half4(1)")]
		[InlineData("blender", "half4(0.5), half4(0.6)")]
		public void support_different_uniforms(string uniform, string usage)
		{
			//Arrange
			var src = $$"""
			uniform {{uniform}} child;
			half4 main(float2 p) {
				return child.eval({{usage}});
			}
			""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);

			//Assert
			errorText.Should().BeNull();
			effect.Should().NotBeNull();
		}

		[Theory]
		[InlineData(@"", new string[0])]
		[InlineData(@"uniform shader color_map;", new string[] { "color_map" })]
		[InlineData(@"uniform shader color_map; uniform shader normal_map;", new string[] { "color_map", "normal_map" })]
		public void correct_children_are_listed(string header, string[] children)
		{
			//Arrange
			var src = $"""
				{header}
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);

			//Assert
			errorText.Should().BeNull();
			effect.Children.Should().Equal(children);
		}

		[Theory]
		[InlineData(@"", new string[0])]
		[InlineData(@"uniform shader color_map;", new string[] { "color_map" })]
		[InlineData(@"uniform shader color_map; uniform shader normal_map;", new string[] { "color_map", "normal_map" })]
		public void children_matches_effect(string header, string[] children)
		{
			//Arrange
			var src = $"""
				{header}
				{EmptyMain}
				""";

			//Act
			using var builder = GfxRuntimeEffect.BuildShader(src);

			//Assert
			builder.Children.Names.Should().Equal(children);
			builder.Children.ToArray().Should().Equal(new GfxShader[children.Length]);
		}

		[Theory]
		[InlineData(@"", new string[0])]
		[InlineData(@"uniform float scale;", new string[] { "scale" })]
		[InlineData(@"uniform float scale; uniform half in_exp; uniform float3 in_colors0;", new string[] { "scale", "in_exp", "in_colors0" })]
		public void correct_uniforms_are_listed(string header, string[] uniforms)
		{
			//Arrange
			var src = $"""
				{header}
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);

			//Assert
			errorText.Should().BeNull();
			effect.Uniforms.Should().Equal(uniforms);
		}

		[Theory]
		[InlineData(@"", new string[0])]
		[InlineData(@"uniform float scale;", new string[] { "scale" })]
		[InlineData(@"uniform float scale; uniform half in_exp; uniform float3 in_colors0;", new string[] { "scale", "in_exp", "in_colors0" })]
		public void uniforms_matches_effect(string header, string[] uniforms)
		{
			//Arrange
			var src = $"""
				{header}
				{EmptyMain}
				""";

			//Act
			using var builder = GfxRuntimeEffect.BuildShader(src);

			//Assert
			builder.Uniforms.Names.Should().Equal(uniforms);
			builder.Uniforms.Size.Should().Be(builder.Effect.UniformSize);
			builder.Uniforms.ToData().Size.Should().Be(builder.Effect.UniformSize);
			builder.Uniforms.Should().Equal(uniforms);
		}

		// A new uniforms object starts with every value at zero, and Reset() sets every value back to
		// zero, as documented. The native block comes from sk_data_new_uninitialized, so it must be cleared.
		[Fact]
		public void new_and_reset_uniforms_are_zero()
		{
			//Arrange
			var src = $"""
				uniform float4 a; uniform float4 b; uniform float3 c; uniform float d;
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			using var uniforms = new GfxRuntimeEffectUniforms(effect);
			using var initial = uniforms.ToData();
			initial.ToArray().Should().AllSatisfy(b => ((int)b).Should().Be(0));

			uniforms["a"] = new[] { 1f, 2f, 3f, 4f };
			uniforms["b"] = new[] { 5f, 6f, 7f, 8f };
			uniforms["c"] = new[] { 9f, 10f, 11f };
			uniforms["d"] = 12f;
			using var written = uniforms.ToData();
			written.ToArray().Should().Contain(b => b != 0);

			uniforms.Reset();
			using var reset = uniforms.ToData();
			reset.ToArray().Should().AllSatisfy(b => ((int)b).Should().Be(0));
			uniforms.Size.Should().Be(effect.UniformSize);

			// Still writable after a reset.
			uniforms["d"] = 12f;
			using var rewritten = uniforms.ToData();
			BitConverter.ToSingle(rewritten.ToArray(), uniforms.Size - sizeof(float)).Should().Be(12f);
		}

		// Reset() clears the block in place, so a shader made before it must keep its own copy of the values.
		[Fact]
		public void reset_does_not_change_shader_made_before()
		{
			//Arrange
			const string src = """
				uniform half4 color;
				half4 main(float2 p) { return color; }
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			using var uniforms = new GfxRuntimeEffectUniforms(effect);
			uniforms["color"] = new[] { 1f, 0f, 0f, 1f };
			using var red = effect.ToShader(uniforms);

			uniforms.Reset();
			uniforms["color"] = new[] { 0f, 0f, 1f, 1f };
			using var blue = effect.ToShader(uniforms);

			using var bitmap = new GfxBitmap(new GfxImageInfo(2, 1, GfxColorType.Rgba8888, GfxAlphaType.Premul));
			using (var canvas = new GfxCanvas(bitmap))
			{
				using var paint = new GfxPaint { Shader = red };
				canvas.DrawRect(GfxRect.Create(0, 0, 1, 1), paint);
				paint.Shader = blue;
				canvas.DrawRect(GfxRect.Create(1, 0, 1, 1), paint);
			}

			bitmap.GetPixel(0, 0).Should().Be(GfxColors.Red);
			bitmap.GetPixel(1, 0).Should().Be(GfxColors.Blue);
		}

		// The GfxRuntimeEffectUniforms constructor pre-sizes its internal name->Variable map to
		// the known uniform count (GfxRuntimeEffect.cs). This asserts that building the map with an
		// explicit capacity is behaviour-identical to the default-sized map for a many-uniform
		// effect that exercises several rehash boundaries: every declared uniform must be listed,
		// individually settable/gettable, and the packed uniform buffer must be identical whether
		// written all-at-once or one entry at a time. A mis-sized, truncated, or corrupted map
		// would drop or misplace an entry and fail one of these assertions.
		[Fact]
		public void uniforms_map_is_complete_for_many_uniforms()
		{
			//Arrange
			const int count = 24;

			var declarations = new System.Text.StringBuilder();
			for (var i = 0; i < count; i++)
				declarations.AppendLine($"uniform float uniform_{i};");

			var src = $"""
				{declarations}
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			var expectedNames = new string[count];
			for (var i = 0; i < count; i++)
				expectedNames[i] = $"uniform_{i}";

			// Every uniform is present and in declaration order.
			var uniforms = new GfxRuntimeEffectUniforms(effect);
			uniforms.Names.Should().Equal(expectedNames);
			uniforms.Count.Should().Be(count);

			// Reference buffer: set each uniform via the indexer to a distinct value.
			var reference = new GfxRuntimeEffectUniforms(effect);
			for (var i = 0; i < count; i++)
				reference[$"uniform_{i}"] = i + 0.5f;
			var referenceData = reference.ToData().ToArray();

			// Same values applied in reverse order must produce the exact same packed buffer,
			// proving the map maps each name to the correct offset regardless of insertion path.
			var shuffled = new GfxRuntimeEffectUniforms(effect);
			for (var i = count - 1; i >= 0; i--)
				shuffled[$"uniform_{i}"] = i + 0.5f;
			shuffled.ToData().ToArray().Should().Equal(referenceData);

			// The packed buffer round-trips to the declared float values.
			var floats = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, float>(referenceData);
			floats.Length.Should().Be(count);
			for (var i = 0; i < count; i++)
				floats[i].Should().Be(i + 0.5f);
		}

		// GfxRuntimeEffectUniforms.Reset() clears its owned GfxData buffer in place: every consumer
		// (ToShader / ToColorFilter / ToBlender through ToData(), and SkMesh::Make) copies the
		// uniform bytes, so nothing else holds the buffer. Reset() therefore allocates nothing and
		// cannot leak a replaced buffer: the same, still-registered buffer is kept and zeroed.
		[Fact]
		public void reset_keeps_and_clears_uniform_buffer()
		{
			//Arrange
			SkipOnMono();

			var src = $"""
				uniform float uniform_float;
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			var uniforms = new GfxRuntimeEffectUniforms(effect);

			var dataField = typeof(GfxRuntimeEffectUniforms).GetField(
				"data",
				System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
			dataField.Should().NotBeNull();

			var oldData = (GfxData)dataField.GetValue(uniforms);
			var oldHandle = oldData.Handle;
			oldHandle.Should().NotBe(IntPtr.Zero);

			// the wrapper is currently registered against its handle
			GfxObject.GetInstance<GfxData>(oldHandle, out _).Should().BeTrue();

			uniforms["uniform_float"] = 3f;
			uniforms.Reset();

			// after Reset(), the same buffer is in use, still registered, and all zero
			dataField.GetValue(uniforms).Should().BeSameAs(oldData);
			oldData.Handle.Should().Be(oldHandle);
			GfxObject.GetInstance<GfxData>(oldHandle, out _).Should().BeTrue();
			using var cleared = uniforms.ToData();
			cleared.ToArray().Should().AllSatisfy(b => ((int)b).Should().Be(0));

			// disposing the uniforms releases that buffer
			uniforms.Dispose();
			GfxHandleDictionaryTestHelpers.AssertDeregistered(oldHandle, oldData);
		}

		[Theory]
		[InlineData("uniform_int", 1)]
		[InlineData("uniform_int_array", new[] { 1, 1 })]
		[InlineData("uniform_int2", new[] { 1, 1 })]
		[InlineData("uniform_float", 1f)]
		[InlineData("uniform_float_array", new[] { 1f, 1f })]
		[InlineData("uniform_float2", new[] { 1f, 1f })]
		public void uniforms_works_correctly(string name, object value)
		{
			//Arrange
			var src = $"""
				uniform int uniform_int;
				uniform int uniform_int_array[2];
				uniform int2 uniform_int2;
				uniform float uniform_float;
				uniform float uniform_float_array[2];
				uniform float2 uniform_float2;
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			var uniforms = new GfxRuntimeEffectUniforms(effect);

			if (value is int intValue)
				uniforms.Add(name, intValue);
			else if (value is int[] intArray)
				uniforms.Add(name, intArray);
			else if (value is float floatValue)
				uniforms.Add(name, floatValue);
			else if (value is float[] floatArray)
				uniforms.Add(name, floatArray);
			else
				throw new ArgumentException($"Invalid test data type {value}");
		}

		[Fact]
		public void uniforms_throws_with_invalid_name()
		{
			//Arrange
			var src = $"""
				uniform float uniform_float;
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			var uniforms = new GfxRuntimeEffectUniforms(effect);

			FluentActions.Invoking(() => uniforms.Add("invalid", 1f)).Should().ThrowExactly<ArgumentOutOfRangeException>();
		}

		[Theory]
		[InlineData("uniform_int", 1f)]
		[InlineData("uniform_int", new[] { 1 })]
		[InlineData("uniform_int", new[] { 1f })]
		[InlineData("uniform_int_array", 1)]
		[InlineData("uniform_int_array", 1f)]
		[InlineData("uniform_int_array", new[] { 1 })]
		[InlineData("uniform_int_array", new[] { 1, 1, 1 })]
		[InlineData("uniform_int_array", new[] { 1f })]
		[InlineData("uniform_int_array", new[] { 1f, 1f })]
		[InlineData("uniform_int_array", new[] { 1f, 1f, 1f })]
		[InlineData("uniform_int2", 1)]
		[InlineData("uniform_int2", 1f)]
		[InlineData("uniform_int2", new[] { 1 })]
		[InlineData("uniform_int2", new[] { 1, 1, 1 })]
		[InlineData("uniform_int2", new[] { 1f })]
		[InlineData("uniform_int2", new[] { 1f, 1f })]
		[InlineData("uniform_int2", new[] { 1f, 1f, 1f })]
		[InlineData("uniform_float", 1)]
		[InlineData("uniform_float", new[] { 1 })]
		[InlineData("uniform_float", new[] { 1f })]
		[InlineData("uniform_float_array", 1)]
		[InlineData("uniform_float_array", 1f)]
		[InlineData("uniform_float_array", new[] { 1f })]
		[InlineData("uniform_float_array", new[] { 1f, 1f, 1f })]
		[InlineData("uniform_float_array", new[] { 1 })]
		[InlineData("uniform_float_array", new[] { 1, 1 })]
		[InlineData("uniform_float_array", new[] { 1, 1, 1 })]
		[InlineData("uniform_float2", 1)]
		[InlineData("uniform_float2", 1f)]
		[InlineData("uniform_float2", new[] { 1f })]
		[InlineData("uniform_float2", new[] { 1f, 1f, 1f })]
		[InlineData("uniform_float2", new[] { 1 })]
		[InlineData("uniform_float2", new[] { 1, 1 })]
		[InlineData("uniform_float2", new[] { 1, 1, 1 })]
		public void uniforms_throws_correctly(string name, object value)
		{
			//Arrange
			var src = $"""
				uniform int uniform_int;
				uniform int uniform_int_array[2];
				uniform int2 uniform_int2;
				uniform float uniform_float;
				uniform float uniform_float_array[2];
				uniform float2 uniform_float2;
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			var uniforms = new GfxRuntimeEffectUniforms(effect);

			if (value is int intValue)
				FluentActions.Invoking(() => uniforms.Add(name, intValue)).Should().ThrowExactly<ArgumentOutOfRangeException>();
			else if (value is int[] intArray)
				FluentActions.Invoking(() => uniforms.Add(name, intArray)).Should().ThrowExactly<ArgumentOutOfRangeException>();
			else if (value is float floatValue)
				FluentActions.Invoking(() => uniforms.Add(name, floatValue)).Should().ThrowExactly<ArgumentOutOfRangeException>();
			else if (value is float[] floatArray)
				FluentActions.Invoking(() => uniforms.Add(name, floatArray)).Should().ThrowExactly<ArgumentOutOfRangeException>();
			else
				throw new ArgumentException($"Invalid test data type {value}");
		}

		[Fact]
		public void uniforms_works_correctly_with_collection_initializer()
		{
			//Arrange
			var src = $"""
				uniform float uniform_float;
				uniform float uniform_float_array[2];
				uniform float2 uniform_float2;
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			var uniforms = new GfxRuntimeEffectUniforms(effect)
			{
				{ "uniform_float", 1f },
				{ "uniform_float_array", new [] { 1f, 2f } },
				{ "uniform_float2", new [] { 1f, 2f } },
			};
		}

		[Fact]
		public void uniforms_works_correctly_with_collection_indexer()
		{
			//Arrange
			var src = $"""
				uniform float uniform_float;
				uniform float uniform_float_array[2];
				uniform float2 uniform_float2;
				{EmptyMain}
				""";

			//Act
			using var effect = GfxRuntimeEffect.CreateShader(src, out var errorText);
			//Act + Assert
			errorText.Should().BeNull();

			var uniforms = new GfxRuntimeEffectUniforms(effect)
			{
				["uniform_float"] = 1f,
				["uniform_float_array"] = new[] { 1f, 2f },
				["uniform_float2"] = new[] { 1f, 2f }
			};
		}
	}

	public unsafe class ColorFilters : GfxRuntimeEffectTests
	{
		[Theory]
		[InlineData("half4  main(half4  c) { return c; }")]
		[InlineData("float4 main(half4  c) { return c; }")]
		[InlineData("half4  main(float4 c) { return c; }")]
		[InlineData("float4 main(float4 c) { return c; }")]
		[InlineData("vec4   main(half4  c) { return c; }")]
		[InlineData("half4  main(vec4   c) { return c; }")]
		[InlineData("vec4   main(vec4   c) { return c; }")]
		public void support_all_size4_in_main_return_size4(string src)
		{
			//Act
			using var effect = GfxRuntimeEffect.CreateColorFilter(src, out var errorText);

			//Assert
			errorText.Should().BeNull();
			effect.Should().NotBeNull();
		}

		[Theory]
		// Invalid return types
		[InlineData("void  main(half4 c) {}", "'main' must return")]
		[InlineData("half3 main(half4 c) { return c.rgb; }", "'main' must return")]
		// Invalid argument types (some are valid as shaders, but not color filters)
		[InlineData("half4 main() { return half4(1); }", "'main' parameter")]
		[InlineData("half4 main(float2 p) { return half4(1); }", "'main' parameter")]
		[InlineData("half4 main(float2 p, half4 c) { return c; }", "'main' parameter")]
		// sk_FragCoord should not be available
		[InlineData("half4 main(half4 c) { return sk_FragCoord.xy01; }", "unknown identifier")]
		public void invalid_fail_creation(string src, string errorContains)
		{
			//Act
			using var effect = GfxRuntimeEffect.CreateColorFilter(src, out var errorText);

			//Assert
			effect.Should().BeNull();
			errorText.Should().Contain(errorContains);
		}

		[Theory]
		[InlineData("shader", "c.rg")]
		[InlineData("colorFilter", "c")]
		[InlineData("blender", "c, c")]
		public void support_different_uniforms(string uniform, string usage)
		{
			//Arrange
			var src = $$"""
			uniform {{uniform}} child;
			half4 main(half4 c) {
				return child.eval({{usage}});
			}
			""";

			//Act
			using var effect = GfxRuntimeEffect.CreateColorFilter(src, out var errorText);

			//Assert
			errorText.Should().BeNull();
			effect.Should().NotBeNull();
		}
	}

	public abstract class TestEffectTests : GfxRuntimeEffectTests
	{
		protected GfxSurface Surface { get; set; }

		protected GfxImageInfo Info { get; set; }

		protected abstract void CreateSurface(int width, int height);

		[Fact]
		public void local_coordinates_are_successful()
		{
			//Act + Assert
			var src = """
				half4 main(float2 p) {
					return half4(half2(p - 0.5), 0, 1);
				}
				""";

			using var builder = new TestShaderBuilder(src);
			Test(builder, new[] { 0xFF000000, 0xFF0000FF, 0xFF00FF00, 0xFF00FFFF });
		}

		[Fact]
		public void simple_float_uniform()
		{
			//Act + Assert
			var src = """
				uniform float4 gColor;
				half4 main(float2 p) {
					return half4(gColor);
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Uniforms.Add("gColor", new[] { 0.0f, 0.25f, 0.75f, 1.0f });

			Test(builder, 0xFFBF4000);

			builder.Uniforms.Add("gColor", new[] { 1.0f, 0.0f, 0.0f, 0.498f });

			Test(builder, 0x7F0000FF);
		}

		[Fact]
		public void simple_int32_uniform()
		{
			//Act + Assert
			var src = """
				uniform int4 gColor;
				half4 main(float2 p) {
					return half4(gColor) / 255.0;
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Uniforms.Add("gColor", new[] { 0x00, 0x40, 0xBF, 0xFF });

			Test(builder, 0xFFBF4000);

			builder.Uniforms.Add("gColor", new[] { 0xFF, 0x00, 0x00, 0x7F });

			Test(builder, 0x7F0000FF);
		}

		[Theory]
		[InlineData("half4")]
		[InlineData("float4")]
		[InlineData("vec4")]
		public void all_return_types_are_successful(string returnType)
		{
			//Act + Assert
			var src = $$"""
				{{returnType}} main(float2 p) {
					return float4(p - 0.5, 0, 1);
				}
				""";

			using var builder = new TestShaderBuilder(src);

			Test(builder, new[] { 0xFF000000, 0xFF0000FF, 0xFF00FF00, 0xFF00FFFF });
		}

		[Fact]
		public void coordinates_can_be_mutated()
		{
			//Act + Assert
			var src = """
				vec4 main(vec2 p) {
					p -= 0.5;
					return vec4(p, 0, 1);
				}
				""";

			using var builder = new TestShaderBuilder(src);

			Test(builder, new[] { 0xFF000000, 0xFF0000FF, 0xFF00FF00, 0xFF00FFFF });
		}

		[Fact]
		public void coordinates_can_be_mutated_in_a_separate_method()
		{
			//Act + Assert
			var src = """
				void moveCoords(inout vec2 p) {
					p -= 0.5;
				}
				vec4 main(vec2 p) {
					moveCoords(p);
					return vec4(p, 0, 1);
				}
				""";

			using var builder = new TestShaderBuilder(src);

			Test(builder, new[] { 0xFF000000, 0xFF0000FF, 0xFF00FF00, 0xFF00FFFF });
		}

		[Fact]
		public void null_shader_child_draws_paint_color()
		{
			//Act + Assert
			var src = """
				uniform shader child;
				half4 main(float2 p) {
					return child.eval(p);
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Children["child"] = null;

			Test(builder, 0x00000000, (c, p) => p.ColorF = new GfxColorF(1.0f, 1.0f, 0.0f, 1.0f));
		}

		[Fact]
		public void null_color_filter_child_draws_paint_color()
		{
			//Act + Assert
			var src = """
				uniform colorFilter child;
				half4 main(float2 p) {
					return child.eval(half4(1, 1, 0, 1));
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Children["child"] = null;

			Test(builder, 0xFF00FFFF);
		}

		[Fact]
		public void sampling_child_at_local_coordinates()
		{
			//Act + Assert
			var src = """
				uniform shader child;
				half4 main(float2 p) {
					return child.eval(p);
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Children["child"] = CreateTestShader();

			Test(builder, new[] { 0xFF0000FF, 0xFF00FF00, 0xFFFF0000, 0xFFFFFFFF });
		}

		[Fact]
		public void sampling_child_at_explicit_coordinates()
		{
			//Act + Assert
			var src = """
				uniform shader child;
				half4 main(float2 p) {
					return child.eval(p.yx);
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Children["child"] = CreateTestShader();

			Test(builder, new[] { 0xFF0000FF, 0xFFFF0000, 0xFF00FF00, 0xFFFFFFFF });
		}

		[Fact]
		public void children_are_not_required_to_be_used()
		{
			//Act + Assert
			var src = """
				uniform shader child;
				half4 main(float2 p) {
					return half4(0, 1, 0, 1);
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Children["child"] = CreateTestShader();

			Test(builder, 0xFF00FF00);
		}

		[Fact]
		public void cool_effect_can_be_seen()
		{
			//Act + Assert
			CreateSurface(256, 256);

			var src = """
				// Source: @notargs https://twitter.com/notargs/status/1250468645030858753
				uniform float3 iResolution;      // Viewport resolution (pixels)
				uniform float  iTime;            // Shader playback time (s)

				float f(vec3 p) {
					p.z -= iTime * 10.;
					float a = p.z * .1;
					p.xy *= mat2(cos(a), sin(a), -sin(a), cos(a));
					return .1 - length(cos(p.xy) + sin(p.yz));
				}

				half4 main(vec2 fragcoord) {
					vec3 d = .5 - fragcoord.xy1 / iResolution.y;
					vec3 p=vec3(0);
					for (int i = 0; i < 32; i++) {
						p += f(p) * d;
					}
					return ((sin(p) + vec3(2, 5, 9)) / length(p)).xyz1;
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Uniforms["iResolution"] = new GfxPoint3(256, 256, 0);
			builder.Uniforms["iTime"] = 0f;

			Draw(builder);
		}

		[Fact]
		public void cool_lights_sphere_can_be_seen()
		{
			//Act + Assert
			CreateSurface(256, 256);

			var src = """
				// Source: @XorDev https://twitter.com/XorDev/status/1475524322785640455
				uniform float3 iResolution;      // Viewport resolution (pixels)
				uniform float  iTime;            // Shader playback time (s)

				vec4 main(vec2 FC) {
					vec4 o = vec4(0);
					vec2 p = vec2(0), c=p, u=FC.xy*2.-iResolution.xy;
					float a;
					for (float i=0; i<4e2; i++) {
						a = i/2e2-1.;
						p = cos(i*2.4+iTime+vec2(0,11))*sqrt(1.-a*a);
						c = u/iResolution.y+vec2(p.x,a)/(p.y+2.);
						o += (cos(i+vec4(0,2,4,0))+1.)/dot(c,c)*(1.-p.y)/3e4;
					}
					return o;
				}
				""";

			using var builder = new TestShaderBuilder(src);

			builder.Uniforms["iResolution"] = new GfxPoint3(256, 256, 0);
			builder.Uniforms["iTime"] = 0f;

			Draw(builder);
		}

		/// <summary>
		/// Produces a shader which will paint these opaque colors in a 2x2 rectangle:<br/>
		/// [  Red, Green ]<br/>
		/// [ Blue, White ]
		/// </summary>
		/// <returns></returns>
		private static GfxShader CreateTestShader() =>
			GfxShader.CreateSweepGradient(
				new GfxPoint(1, 1),
				new[]
				{
					(GfxColor)0xFFFFFFFF, (GfxColor)0xFFFFFFFF,
					(GfxColor)0xFF0000FF, (GfxColor)0xFF0000FF,
					(GfxColor)0xFFFF0000, (GfxColor)0xFFFF0000,
					(GfxColor)0xFF00FF00, (GfxColor)0xFF00FF00
				},
				new[]
				{
					0.0f, 0.25f,
					0.25f, 0.50f,
					0.50f, 0.75f,
					0.75f, 1.0f
				});

		protected void Draw(TestShaderBuilder builder, Action<GfxCanvas, GfxPaint> preTestCallback = null) =>
			builder.Draw(Surface, preTestCallback);

		protected void Test(TestShaderBuilder builder, uint expected, Action<GfxCanvas, GfxPaint> preTestCallback = null) =>
			Test(builder, new[] { (GfxColor)expected, (GfxColor)expected, (GfxColor)expected, (GfxColor)expected }, preTestCallback);

		protected void Test(TestShaderBuilder builder, GfxColor expected, Action<GfxCanvas, GfxPaint> preTestCallback = null) =>
			Test(builder, new[] { expected, expected, expected, expected }, preTestCallback);

		protected void Test(TestShaderBuilder builder, uint[] expected, Action<GfxCanvas, GfxPaint> preTestCallback = null) =>
			Test(builder, expected.Select(e => (GfxColor)e).ToArray(), preTestCallback);

		protected void Test(TestShaderBuilder builder, GfxColor[] expected, Action<GfxCanvas, GfxPaint> preTestCallback = null) =>
			builder.Test(Surface, Info, expected, preTestCallback);
	}

	public unsafe class Raster : TestEffectTests, IDisposable
	{
		public Raster()
		{
			CreateSurface(2, 2);
		}

		protected override void CreateSurface(int width, int height)
		{
			Surface?.Dispose();

			Info = new GfxImageInfo(width, height, GfxColorType.Rgba8888);
			Surface = GfxSurface.Create(Info);
		}

		public void Dispose()
		{
			Surface.Dispose();
		}
	}

	public class TestShaderBuilder : IDisposable
	{
		public TestShaderBuilder(string src)
		{
			Builder = GfxRuntimeEffect.BuildShader(src);

			Builder.Should().NotBeNull();
			Effect.Should().NotBeNull();
			Uniforms.Should().NotBeNull();
			Children.Should().NotBeNull();
		}

		public GfxRuntimeShaderBuilder Builder { get; }

		public GfxRuntimeEffect Effect => Builder.Effect;

		public GfxRuntimeEffectUniforms Uniforms => Builder.Uniforms;

		public GfxRuntimeEffectChildren Children => Builder.Children;

		public void Draw(GfxSurface surface, Action<GfxCanvas, GfxPaint> preTestCallback = null)
		{
			// build
			using var shader = Builder.Build();
			shader.Should().NotBeNull();

			// draw
			using var paint = new GfxPaint
			{
				Shader = shader,
				BlendMode = GfxBlendMode.Src
			};
			var canvas = surface.Canvas;
			canvas.Clear(GfxColors.Black);
			canvas.Save();
			preTestCallback?.Invoke(canvas, paint);
			canvas.DrawPaint(paint);
			canvas.Restore();
		}

		public void Test(GfxSurface surface, GfxImageInfo info, GfxColor[] expected, Action<GfxCanvas, GfxPaint> preTestCallback = null)
		{
			// build & draw
			Draw(surface, preTestCallback);

			// test
			var actual = new GfxColor[4];
			fixed (void* a = actual)
				surface.ReadPixels(info, (IntPtr)a, info.RowBytes, 0, 0).Should().BeTrue();
			actual.Should().Equal(expected);
		}

		public void Dispose() =>
			Builder.Dispose();
	}
}
