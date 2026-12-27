using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>
/// Whatever keeps the GPU memory of an image keeps the image's context too. Skia ends the process when such an object goes
/// after its context, for example a forgotten paint in a later garbage collection.
/// </summary>
[Collection(nameof(RunAloneCollection))]
public class GraphiteHoldTests
{
    private static readonly GfxRect Bounds = new GfxRect(0, 0, 32, 32);

    public static TheoryData<string> Holders() => new TheoryData<string>(
        "shader", "shader of a shader", "effect", "effect in a filter", "image filter", "paint", "paint that lost it", "copy of a paint", "shader taken from a paint",
        "picture of an image", "picture of a paint", "picture of a layer", "picture of a picture", "picture of an atlas", "drawable", "image of a picture", "picture still recorded");

    [Theory]
    [MemberData(nameof(Holders))]
    public void a_GPU_image_can_outlive_its_context_in_a(string holder)
    {
        //Arrange
        SharedGpu gpu = new SharedGpu();
        IDisposable last;
        using (GfxBitmap bitmap = new GfxBitmap(new GfxImageInfo(16, 16)))
        using (GfxImage raster = GfxImage.FromBitmap(bitmap))
        using (GfxImage image = raster.ToTextureImage(gpu.Recorder))
        {
            last = Make(holder, image);
            gpu.Insert();
            gpu.Submit(sync: true);
        }

        //Act
        gpu.Dispose();
        Thread.Sleep(50);
        gpu.Shared.Collect();
        bool goneTooEarly = gpu.Shared.IsGone;
        last.Dispose();
        bool gone = SpinWait.SpinUntil(() => gpu.Shared.IsGone, 3000);

        //Assert
        goneTooEarly.Should().BeFalse();
        gone.Should().BeTrue();
    }

    private static IDisposable Make(string holder, GfxImage image)
    {
        using GfxShader shader = image.ToShader();
        using GfxPaint paint = new GfxPaint { Shader = shader };
        using GfxRuntimeEffect effect = GfxRuntimeEffect.CreateShader("uniform shader image; half4 main(float2 p) { return image.eval(p); }", out _);
        GfxShader FromEffect()
        {
            using GfxRuntimeEffectChildren children = new GfxRuntimeEffectChildren(effect) { ["image"] = shader };
            using GfxRuntimeEffectUniforms uniforms = new GfxRuntimeEffectUniforms(effect);
            return effect.ToShader(uniforms, children);
        }

        switch (holder)
        {
            case "shader": return image.ToShader();
            case "shader of a shader": return shader.WithLocalMatrix(GfxMatrix.CreateScale(2, 2));
            case "effect": return FromEffect();
            case "effect in a filter":
                using (GfxShader inner = FromEffect())
                using (GfxImageFilter filter = GfxImageFilter.CreateShader(inner))
                {
                    return GfxImageFilter.CreateBlur(2, 2, filter);
                }

            case "image filter": return GfxImageFilter.CreateImage(image, GfxSamplingOptions.Default);
            case "paint": return new GfxPaint { Shader = shader };
            case "paint that lost it": return new GfxPaint { Shader = shader }.Without();
            case "copy of a paint": return paint.Clone();
            case "shader taken from a paint":
                using (GfxPaint other = new GfxPaint())
                {
                    using (GfxShader once = image.ToShader()) other.Shader = once;
                    return other.Shader;
                }

            case "picture of an image": return Record(canvas => canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default));
            case "picture of a paint": return Record(canvas => canvas.DrawRect(Bounds, paint));
            case "picture of a layer":
                return Record(canvas =>
                {
                    canvas.SaveLayer(new GfxCanvasSaveLayerRec { Paint = paint });
                    canvas.Restore();
                });
            case "picture of a picture":
                using (GfxPicture inner = Record(canvas => canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default))) return Record(canvas => canvas.DrawPicture(inner));
            case "picture of an atlas":
                return Record(canvas => canvas.DrawAtlas(image, new[] { Bounds }, new[] { GfxRotationScaleMatrix.Identity }, GfxSamplingOptions.Default, paint));
            case "drawable":
                using (GfxPictureRecorder recorder = new GfxPictureRecorder())
                {
                    recorder.BeginRecording(Bounds).DrawImage(image, 0, 0, GfxSamplingOptions.Default);
                    return recorder.EndRecordingAsDrawable();
                }

            case "image of a picture":
                using (GfxPicture picture = Record(canvas => canvas.DrawImage(image, 0, 0, GfxSamplingOptions.Default))) return GfxImage.FromPicture(picture, new GfxSizeI(32, 32));
            default:
                GfxPictureRecorder open = new GfxPictureRecorder();
                open.BeginRecording(Bounds).DrawImage(image, 0, 0, GfxSamplingOptions.Default);
                return open;
        }
    }

    private static GfxPicture Record(Action<GfxCanvas> draw)
    {
        using GfxPictureRecorder recorder = new GfxPictureRecorder();
        draw(recorder.BeginRecording(Bounds));
        return recorder.EndRecording();
    }

    // Parameters that can have GPU memory in them, by the names the C API gives them.
    private static readonly HashSet<string> Contents = new HashSet<string>
    {
        "atlas", "background", "blender", "cdrawable", "cf", "cimage", "color", "cpaint", "cpicture", "cshader", "displacement", "drawable", "dst", "filter", "filter0", "filter1", "first", "foreground",
        "image", "inner", "input", "mesh", "outer", "paint", "picture", "second", "shader", "src",
    };

    // They read something, or draw at once, or make something that does not keep what it was made of.
    private static readonly HashSet<string> KeepNothing = new HashSet<string>
    {
        "sk_canvas_new_from_bitmap", "sk_compatpaint_get_font", "sk_compatpaint_make_font", "sk_data_new_subset", "sk_image_make_non_texture_image", "sk_image_make_raster_image", "sk_image_make_subset_raster",
        "sk_image_make_with_filter_raster", "sk_image_ref_encoded", "sk_image_get_colorspace", "sk_font_break_text", "sk_mesh_get_vertex_count", "sk_mesh_get_vertex_offset", "sk_mesh_get_index_count",
        "sk_mesh_get_index_offset", "sk_paint_get_path_effect", "sk_path_effect_create_compose", "sk_path_effect_create_sum", "sk_picture_serialize_to_data", "sk_picture_approximate_bytes_used",
        "sk_graphite_image_make_texture",
    };

    [Fact]
    public void every_operation_that_makes_something_of_such_an_object_passes_the_hold_on()
    {
        //Arrange
        const BindingFlags declared = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        MethodInfo[] operations = typeof(AndroidSkiaApi).GetMethods(declared).Where(method => method.IsVirtual && method.GetCustomAttribute<NotOnAndroidAttribute>() == null).ToArray();

        //Act
        string[] forgotten = operations.Where(IsConcerned).Where(method => !Calls(method, "Holding") && !Calls(method, "Canvas", 4) && !Calls(method, "Paint", 2)).Select(method => method.Name).ToArray();

        //Assert
        operations.Count(IsConcerned).Should().BeGreaterThan(60);
        string.Join(" ", forgotten).Should().BeEmpty();

        static bool IsConcerned(MethodInfo method)
        {
            ParameterInfo[] parameters = method.GetParameters();
            bool hasContent = parameters.Any(parameter => parameter.ParameterType == typeof(IntPtr) && Contents.Contains(parameter.Name)) || parameters.Any(parameter => parameter.Name == "children");
            bool draws = parameters.Length > 1 && parameters[0].Name == "ccanvas";
            return hasContent && (method.ReturnType == typeof(IntPtr) || draws) && !KeepNothing.Contains(method.Name);
        }
    }

    // Looks for the call instructions byte by byte: it can find something that is no call in other data, but never misses one.
    private static bool Calls(MethodInfo method, string helper, int parameters = 0)
    {
        byte[] body = method.GetMethodBody()?.GetILAsByteArray() ?? Array.Empty<byte>();
        for (int index = 0; index + 4 < body.Length; index++)
        {
            if (body[index] != OpCodes.Call.Value) continue;
            try
            {
                MethodBase callee = method.Module.ResolveMethod(BitConverter.ToInt32(body, index + 1));
                if (callee.Name == helper && callee.DeclaringType == typeof(AndroidSkiaApi) && (parameters == 0 || callee.GetParameters().Length == parameters)) return true;
            }
            catch (ArgumentException)
            {
                // Not a call after all.
            }
        }

        return false;
    }
}

/// <summary>For <see cref="GraphiteHoldTests" />.</summary>
internal static class PaintExtensions
{
    /// <summary>Takes the shader out of a paint.</summary>
    /// <param name="paint">The paint.</param>
    /// <returns>The paint.</returns>
    internal static GfxPaint Without(this GfxPaint paint)
    {
        paint.Shader = null;
        return paint;
    }
}
