using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skia.Resources;
using CodeBrix.GraphicsCore.Skia.SceneGraph;
using CodeBrix.GraphicsCore.Skottie;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Tests;
using SilverAssertions;
using Xunit;
using Buffer = CodeBrix.GraphicsCore.HarfBuzz.Buffer;

namespace CodeBrix.GraphicsCore.Tests;

/// <summary>
/// Native code reads through the null pointer that a disposed object has in place of its handle, which ends the process. So
/// every public member is called here by reflection, once on a disposed object and once with a disposed object for each
/// argument that takes one. The calls run in a child process, which starts again behind a call that ended it.
/// </summary>
public sealed unsafe class DisposedObjectTests
{
    private const string FirstVariable = "CODEBRIX_GRAPHICSCORE_DISPOSED_FIRST";
    private const string LogVariable = "CODEBRIX_GRAPHICSCORE_DISPOSED_LOG";

    // Members that need no native object, or that say so themselves.
    private static readonly HashSet<string> NotCalled = new HashSet<string> { "Dispose", "GetType", "GetHashCode", "Equals", "ToString", "MemberwiseClone", "Finalize" };

    [Fact]
    public void no_call_with_a_disposed_object_ends_the_process()
    {
        const string Scenario = nameof(no_call_with_a_disposed_object_ends_the_process);
        if (ChildTestProcess.IsChild(Scenario))
        {
            RunCases();
            return;
        }

        //Arrange
        string log = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Environment.SetEnvironmentVariable(LogVariable, log);
        List<string> ended = new List<string>();
        int first = 0;
        int exitCode;

        //Act
        try
        {
            do
            {
                Environment.SetEnvironmentVariable(FirstVariable, first.ToString());
                string output;
                (exitCode, _, output) = ChildTestProcess.RunUnrestricted(typeof(DisposedObjectTests), Scenario, TestContext.Current.CancellationToken);
                string last = File.Exists(log) ? File.ReadLines(log).Last() : string.Empty;
                if (exitCode == 0) break;
                Assert.True(int.TryParse(last.Split('\t')[0], out int index) && index >= first, "no call was made:\n" + output);
                ended.Add(last);
                first = index + 1;
            }
            while (ended.Count < 2000);

            //Assert
            string[] calls = File.ReadAllLines(log);
            string kept = Environment.GetEnvironmentVariable("CODEBRIX_GRAPHICSCORE_DISPOSED_KEEP");
            if (kept != null) File.Copy(log, kept, true);
            ended.Should().BeEmpty();
            calls.Length.Should().BeGreaterThan(1500);
            calls.Where(call => call.Contains("\tno sample: ")).Should().BeEmpty();
            calls.Where(call => call.Split('\t') is [_, "on", _, _, "returned"]).Select(call => call.Split('\t')[2])
                .Where(call => !call.EndsWith(".get_Handle()") && !NeedNoHandle.Contains(call.Substring(0, call.IndexOf('(')))).Should().BeEmpty();
        }
        finally
        {
            Environment.SetEnvironmentVariable(FirstVariable, null);
            Environment.SetEnvironmentVariable(LogVariable, null);
            File.Delete(log);
        }
    }

    [Fact]
    public void every_public_type_with_a_native_handle_has_a_sample()
    {
        //Act
        IEnumerable<string> missing = typeof(GfxCanvas).Assembly.GetExportedTypes()
            .Where(type => !type.IsAbstract && (type.IsSubclassOf(typeof(GfxNativeObject)) || type.IsSubclassOf(typeof(NativeObject))) && !Samples.Has(type))
            .Select(type => type.FullName);

        //Assert
        missing.Should().BeEmpty();
    }

    // What may return on a disposed object, beside the Handle property itself. A member that is not here has to throw.
    private static readonly HashSet<string> NeedNoHandle = new HashSet<string>(
        new[] { "GfxCanvas", "GfxNoDrawCanvas", "GfxNWayCanvas", "GfxOverdrawCanvas" }.SelectMany(type => new[] { type + ".Flush", type + ".Scale", type + ".Skew", type + ".Translate" }).Concat(new[]
        {
            // These give back something the object keeps itself, or have nothing to do for the arguments they get here.
            "Font.get_OpenTypeMetrics", "Font.get_Parent", "Font.get_SupportedShapers", "Language.get_Name", "UnicodeFunctions.get_Parent",
            "GfxBitmap.CanCopyTo", "GfxBitmap.Copy", "GfxBitmap.CopyTo", "GfxPath.Rewind", "GfxPixmap.Encode", "GfxSurface.Flush",
            "GfxManagedStream.CopyTo", "GfxManagedStream.ToMemoryStream",

            // These use a font with this typeface, and a font without one is a valid font.
            "GfxTypeface.ContainsGlyph", "GfxTypeface.ContainsGlyphs", "GfxTypeface.CountGlyphs", "GfxTypeface.GetGlyph", "GfxTypeface.GetGlyphs", "GfxTypeface.ToFont",

            // Here the native function looks for null (NULL_IS_HARMLESS in tools/native-layer/native_layer.py).
            "Blob.get_FaceCount", "GfxColorSpace.get_IsSrgb", "GfxImage.ApplyImageFilter", "GfxImage.ToTextureImage", "GfxMeshIndexBuffer.Copy", "GfxMeshVertexBuffer.Copy",
            "GfxMeshSpecification.ToMesh", "GfxMeshSpecification.ToMeshIndexed", "GfxRegion.Translate", "InvalidationController.Begin", "InvalidationController.End",
        }));

    // Child side. A line for each call: its number, its kind, the member, the argument, and how it ended.
    private static void RunCases()
    {
        int first = int.Parse(Environment.GetEnvironmentVariable(FirstVariable) ?? "0");
        using StreamWriter log = new StreamWriter(Environment.GetEnvironmentVariable(LogVariable), true) { AutoFlush = true };
        if (first > 0) log.WriteLine("ended the process"); // the call before
        int index = 0;
        foreach ((string kind, Type type, MethodBase member, int argument) in Cases())
        {
            if (index++ < first) continue;
            string name = type.Name + "." + member.Name + "(" + string.Join(",", member.GetParameters().Select(parameter => parameter.ParameterType.Name)) + ")";
            log.Write((index - 1) + "\t" + kind + "\t" + name + "\t" + argument + "\t");
            log.WriteLine(Call(type, member, argument));
        }
    }

    private static IEnumerable<(string Kind, Type Type, MethodBase Member, int Argument)> Cases()
    {
        const BindingFlags Public = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (Type type in Samples.Types)
        {
            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance).Where(CanBeCalled)) yield return ("on", type, method, -1);
        }

        foreach (Type type in typeof(GfxCanvas).Assembly.GetExportedTypes().Where(type => !type.ContainsGenericParameters && !type.IsSubclassOf(typeof(Delegate)) && type.Namespace != typeof(Device).Namespace))
        {
            foreach (MethodBase member in type.GetMethods(Public).Cast<MethodBase>().Concat(type.IsAbstract ? Array.Empty<ConstructorInfo>() : type.GetConstructors()).Where(CanBeCalled))
            {
                if (!member.IsStatic && member is MethodInfo && !type.IsValueType && !Samples.Has(type)) continue;
                ParameterInfo[] parameters = member.GetParameters();
                for (int argument = 0; argument < parameters.Length; argument++)
                {
                    if (Samples.Has(parameters[argument].ParameterType)) yield return ("with", type, member, argument);
                }
            }
        }
    }

    private static bool CanBeCalled(MethodBase member) =>
        !NotCalled.Contains(member.Name) && !member.ContainsGenericParameters && member.GetParameters().All(parameter => !parameter.ParameterType.IsByRefLike && !(parameter.ParameterType.IsByRef && parameter.ParameterType.GetElementType().IsByRefLike));

    private static string Call(Type type, MethodBase member, int disposed)
    {
        List<object> made = new List<object>();
        try
        {
            object target = null;
            object[] arguments;
            try
            {
                if (!member.IsStatic && member is MethodInfo) target = Samples.Make(type, made);
                arguments = member.GetParameters().Select(parameter => Samples.Make(parameter.ParameterType, made)).ToArray();
                ((IDisposable)(disposed < 0 ? target : arguments[disposed])).Dispose();
            }
            catch (Exception exception)
            {
                return "no sample: " + exception.GetType().Name + " " + exception.Message.Split('\n')[0];
            }

            object result = member is ConstructorInfo constructor ? constructor.Invoke(arguments) : member.Invoke(target, arguments);
            if (result is IDisposable) made.Add(result);
            if (result is System.Collections.IEnumerable sequence and not string) foreach (object _ in sequence) break;
            return "returned";
        }
        catch (TargetInvocationException exception)
        {
            return exception.InnerException.GetType().Name;
        }
        catch (Exception exception)
        {
            return exception.GetType().Name;
        }
        finally
        {
            made.Reverse();
            foreach (IDisposable value in made.OfType<IDisposable>())
            {
                try
                {
                    value.Dispose();
                }
                catch (Exception)
                {
                    // Not what is tested here.
                }
            }
        }
    }

    /// <summary>An object of every public type with a native handle, and arguments of other types.</summary>
    private static class Samples
    {
        private static readonly byte[] Png = MakePng();
        private static readonly Lazy<WebGpuDevice> Gpu = new Lazy<WebGpuDevice>(() => WebGpuDevice.TryCreate(null, out WebGpuDevice device, out _) ? device : null);
        private static readonly void* Memory = NativeMemory.AllocZeroed(1 << 20);

        private static readonly Dictionary<Type, Func<List<object>, object>> Makers = new Dictionary<Type, Func<List<object>, object>>
        {
            [typeof(GfxBitmap)] = _ => new GfxBitmap(8, 8),
            [typeof(GfxBlender)] = _ => GfxBlender.CreateBlendMode(GfxBlendMode.SrcOver),
            [typeof(GfxCanvas)] = made => new GfxCanvas(Make<GfxBitmap>(made)),
            [typeof(GfxNoDrawCanvas)] = _ => new GfxNoDrawCanvas(8, 8),
            [typeof(GfxNWayCanvas)] = _ => new GfxNWayCanvas(8, 8),
            [typeof(GfxOverdrawCanvas)] = made => new GfxOverdrawCanvas(Make<GfxCanvas>(made)),
            [typeof(GfxCodec)] = _ => GfxCodec.Create(new MemoryStream(Png)),
            [typeof(GfxColorFilter)] = _ => GfxColorFilter.CreateLumaColor(),
            [typeof(GfxColorSpace)] = _ => GfxColorSpace.CreateRgb(GfxColorSpaceTransferFn.TwoDotTwo, GfxColorSpaceXyz.AdobeRgb),
            [typeof(GfxColorSpaceIccProfile)] = made => Make<GfxColorSpace>(made).ToProfile(),
            [typeof(GfxData)] = _ => GfxData.CreateCopy(Png),
            [typeof(GfxDocument)] = _ => GfxDocument.CreatePdf(new MemoryStream()),
            [typeof(GfxDrawable)] = _ => new Drawable(),
            [typeof(GfxFont)] = _ => new GfxFont(),
            [typeof(GfxFontManager)] = _ => GfxFontManager.CreateDefault(),
            [typeof(GfxFontStyle)] = _ => new GfxFontStyle(),
            [typeof(GfxFontStyleSet)] = _ => GfxFontManager.Default.GetFontStyles(0),
            [typeof(GfxImage)] = _ => GfxImage.FromEncodedData(Png),
            [typeof(GfxImageFilter)] = _ => GfxImageFilter.CreateBlur(1, 1),
            [typeof(GfxMaskFilter)] = _ => GfxMaskFilter.CreateBlur(GfxBlurStyle.Normal, 1),
            [typeof(GfxMemoryStream)] = _ => new GfxMemoryStream(Png),
            [typeof(GfxManagedStream)] = _ => new GfxManagedStream(new MemoryStream(Png)),
            [typeof(GfxFrontBufferedManagedStream)] = _ => new GfxFrontBufferedManagedStream(new MemoryStream(Png), 64),
            [typeof(GfxFileStream)] = _ => new GfxFileStream(typeof(DisposedObjectTests).Assembly.Location),
            [typeof(GfxDynamicMemoryWStream)] = _ => new GfxDynamicMemoryWStream(),
            [typeof(GfxManagedWStream)] = _ => new GfxManagedWStream(new MemoryStream()),
            [typeof(GfxFileWStream)] = _ => new GfxFileWStream(OperatingSystem.IsWindows() ? "NUL" : "/dev/null"),
            [typeof(GfxMesh)] = made => MakeMesh(made),
            [typeof(GfxMeshIndexBuffer)] = _ => GfxMeshIndexBuffer.Create(12),
            [typeof(GfxMeshSpecification)] = _ => MakeMeshSpecification(),
            [typeof(GfxMeshVertexBuffer)] = _ => GfxMeshVertexBuffer.Create(24),
            [typeof(GfxPaint)] = _ => new GfxPaint(),
            [typeof(GfxPath)] = _ => GfxPath.ParseSvgPathData("M0 0L10 0L10 10Z"),
            [typeof(GfxPathBuilder)] = _ => new GfxPathBuilder(),
            [typeof(GfxPathEffect)] = _ => GfxPathEffect.CreateCorner(1),
            [typeof(GfxPathMeasure)] = made => new GfxPathMeasure(Make<GfxPath>(made)),
            [typeof(GfxPath.Iterator)] = made => Make<GfxPath>(made).CreateIterator(false),
            [typeof(GfxPath.RawIterator)] = made => Make<GfxPath>(made).CreateRawIterator(),
            [typeof(GfxPath.OpBuilder)] = _ => new GfxPath.OpBuilder(),
            [typeof(GfxPicture)] = _ => MakePicture(),
            [typeof(GfxPictureRecorder)] = _ => new GfxPictureRecorder(),
            [typeof(GfxPixmap)] = _ => new GfxPixmap(new GfxImageInfo(8, 8), (IntPtr)Memory),
            [typeof(GfxRegion)] = _ => new GfxRegion(new GfxRectI(0, 0, 8, 8)),
            [typeof(GfxRegion.RectIterator)] = made => Make<GfxRegion>(made).CreateRectIterator(),
            [typeof(GfxRegion.ClipIterator)] = made => Make<GfxRegion>(made).CreateClipIterator(new GfxRectI(0, 0, 4, 4)),
            [typeof(GfxRegion.SpanIterator)] = made => Make<GfxRegion>(made).CreateSpanIterator(1, 0, 4),
            [typeof(GfxRoundRect)] = _ => new GfxRoundRect(new GfxRect(0, 0, 8, 8), 2),
            [typeof(GfxRuntimeEffect)] = _ => GfxRuntimeEffect.CreateShader("half4 main(float2 p) { return half4(1); }", out string _),
            [typeof(GfxShader)] = _ => GfxShader.CreateColor(GfxColors.Red),
            [typeof(GfxSurface)] = _ => GfxSurface.Create(new GfxImageInfo(8, 8)),
            [typeof(GfxSurfaceProperties)] = _ => new GfxSurfaceProperties(GfxPixelGeometry.RgbHorizontal),
            [typeof(GfxTextBlob)] = made => GfxTextBlob.Create("a", Make<GfxFont>(made)),
            [typeof(GfxTextBlobBuilder)] = _ => new GfxTextBlobBuilder(),
            [typeof(GfxTraceMemoryDump)] = _ => new Dump(),
            [typeof(GfxTypeface)] = _ => GfxTypeface.FromData(GfxData.CreateCopy(File.ReadAllBytes(FontFile))),
            [typeof(GfxVertices)] = _ => GfxVertices.CreateCopy(GfxVertexMode.Triangles, new GfxPoint[3], new GfxColor[3]),
            [typeof(GfxGpuContext)] = _ => GfxGpuContext.CreateWebGpu(new GfxWebGpuBackendContext { Instance = Gpu.Value.Instance.Handle, Device = Gpu.Value.Device.Handle, Queue = Gpu.Value.Queue.Handle }),
            [typeof(GfxGpuRecorder)] = made => Make<GfxGpuContext>(made).CreateRecorder(),
            [typeof(GfxGpuRecording)] = made => Make<GfxGpuRecorder>(made).Snap(),
            [typeof(GfxGpuBackendTexture)] = made => MakeTexture(made),
            [typeof(GfxGpuTextureInfo)] = _ => new GfxGpuTextureInfo((IntPtr)Memory, false), // Vulkan only: the desktop libraries make none
            [typeof(Animation)] = _ => Animation.Parse("""{"v":"5.0.0","fr":10,"ip":0,"op":10,"w":10,"h":10,"layers":[]}"""),
            [typeof(AnimationBuilder)] = _ => Animation.CreateBuilder(),
            [typeof(InvalidationController)] = _ => new InvalidationController(),
            [typeof(CachingResourceProvider)] = _ => new CachingResourceProvider(new DataUriResourceProvider()),
            [typeof(DataUriResourceProvider)] = _ => new DataUriResourceProvider(),
            [typeof(FileResourceProvider)] = _ => new FileResourceProvider(Path.GetTempPath()),
            [typeof(Blob)] = _ => Blob.FromFile(FontFile),
            [typeof(Buffer)] = _ => MakeBuffer(),
            [typeof(Face)] = made => new Face(Make<Blob>(made), 0),
            [typeof(Font)] = made => new Font(Make<Face>(made)),
            [typeof(FontFunctions)] = _ => new FontFunctions(),
            [typeof(UnicodeFunctions)] = _ => new UnicodeFunctions(UnicodeFunctions.Default),
            [typeof(Language)] = _ => new Language("en"),
        };

        // What to give for a type that has no objects of its own.
        private static readonly Dictionary<Type, Type> InPlaceOf = new Dictionary<Type, Type>
        {
            [typeof(GfxStream)] = typeof(GfxMemoryStream),
            [typeof(GfxStreamRewindable)] = typeof(GfxMemoryStream),
            [typeof(GfxStreamSeekable)] = typeof(GfxMemoryStream),
            [typeof(GfxStreamAsset)] = typeof(GfxMemoryStream),
            [typeof(GfxStreamMemory)] = typeof(GfxMemoryStream),
            [typeof(GfxAbstractManagedStream)] = typeof(GfxManagedStream),
            [typeof(GfxAbstractManagedWStream)] = typeof(GfxManagedWStream),
            [typeof(GfxWStream)] = typeof(GfxDynamicMemoryWStream),
            [typeof(ResourceProvider)] = typeof(DataUriResourceProvider),
        };

        private static string FontFile => Path.Combine(AppContext.BaseDirectory, "Content", "fonts", "Roboto2-Regular_NoEmbed.ttf");

        public static IEnumerable<Type> Types => Makers.Keys;

        public static bool Has(Type type) => Makers.ContainsKey(type) || InPlaceOf.ContainsKey(type);

        public static object Make(Type type, List<object> made)
        {
            if (InPlaceOf.TryGetValue(type, out Type other)) type = other;
            if (Makers.TryGetValue(type, out Func<List<object>, object> maker))
            {
                object value = maker(made) ?? throw new InvalidOperationException("no " + type.Name);
                made.Add(value);
                return value;
            }

            if (type.IsByRef) type = type.GetElementType();
            if (type == typeof(string)) return "a";
            if (type == typeof(IntPtr)) return (IntPtr)Memory;
            if (type.IsPointer) return Pointer.Box(Memory, type);
            if (type == typeof(Stream)) return new MemoryStream(Png);
            if (type == typeof(GfxImageInfo)) return new GfxImageInfo(4, 4);
            if (type == typeof(GfxRect)) return new GfxRect(0, 0, 4, 4);
            if (type == typeof(GfxRectI)) return new GfxRectI(0, 0, 4, 4);
            if (type == typeof(GfxSizeI)) return new GfxSizeI(4, 4);
            if (type == typeof(GfxMatrix)) return GfxMatrix.Identity;
            if (type == typeof(GfxMatrix44)) return GfxMatrix44.Identity;
            if (type == typeof(Tag)) return Tag.Parse("cmap");
            if (type.IsPrimitive && type != typeof(bool)) return Convert.ChangeType(1, type);
            if (type.IsArray)
            {
                Array array = Array.CreateInstance(type.GetElementType(), 4);
                for (int index = 0; index < array.Length; index++) array.SetValue(Make(type.GetElementType(), made), index);
                return array;
            }

            return type.IsValueType && Nullable.GetUnderlyingType(type) == null ? Activator.CreateInstance(type) : null;
        }

        private static T Make<T>(List<object> made) => (T)Make(typeof(T), made);

        private static byte[] MakePng()
        {
            using GfxBitmap bitmap = new GfxBitmap(4, 4);
            using GfxImage image = GfxImage.FromBitmap(bitmap);
            return image.Encode(GfxEncodedImageFormat.Png, 100).ToArray();
        }

        private static GfxPicture MakePicture()
        {
            using GfxPictureRecorder recorder = new GfxPictureRecorder();
            recorder.BeginRecording(new GfxRect(0, 0, 4, 4)).Clear(GfxColors.Red);
            return recorder.EndRecording();
        }

        private static GfxMeshSpecification MakeMeshSpecification() => GfxMeshSpecification.Create(
            new[] { new GfxMeshSpecificationAttribute(GfxMeshSpecificationAttributeType.Float2, 0, "position") }, sizeof(float) * 2, Array.Empty<GfxMeshSpecificationVarying>(),
            "Varyings main(const Attributes attrs) { Varyings v; v.position = attrs.position; return v; }",
            "float2 main(const Varyings varyings) { return varyings.position; }", null, GfxAlphaType.Premul, out _);

        private static GfxMesh MakeMesh(List<object> made) =>
            Make<GfxMeshSpecification>(made).ToMesh(GfxMeshMode.Triangles, Make<GfxMeshVertexBuffer>(made), 3, 0, default, default, new GfxRect(0, 0, 4, 4), out _);

        private static Buffer MakeBuffer()
        {
            Buffer buffer = new Buffer();
            buffer.AddUtf8("a");
            buffer.GuessSegmentProperties();
            return buffer;
        }

        private static GfxGpuBackendTexture MakeTexture(List<object> made)
        {
            TextureDescriptor descriptor = new TextureDescriptor
            {
                Usage = TextureUsage.RenderAttachment | TextureUsage.CopySrc | TextureUsage.TextureBinding, Dimension = TextureDimension.Dimension2D,
                Size = new Extent3D { Width = 4, Height = 4, DepthOrArrayLayers = 1 }, Format = TextureFormat.RGBA8Unorm, MipLevelCount = 1, SampleCount = 1,
            };
            return GfxGpuBackendTexture.CreateWebGpu(WebGpu.Native.WebGpu.DeviceCreateTexture(Gpu.Value.Device, &descriptor).Handle);
        }

        private sealed class Drawable : GfxDrawable
        {
        }

        private sealed class Dump : GfxTraceMemoryDump
        {
            public Dump()
                : base(true, true)
            {
            }
        }
    }
}
