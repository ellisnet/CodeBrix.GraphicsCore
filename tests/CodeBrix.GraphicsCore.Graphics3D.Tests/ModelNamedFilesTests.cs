using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using CodeBrix.GraphicsCore.Graphics3D.Models;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Graphics3D.Tests;

/// <summary>
/// Models that are not in a folder: the .bin and the images come from a function by their names; the picture is the same
/// as from the folder, the names are decoded, textures are shared by a name of the folder, and a file that is not there is
/// named.
/// </summary>
public class ModelNamedFilesTests : IClassFixture<GraphicsGpuFixture>
{
    private const int Size = 96;
    private const string SignFolder = "polyhaven-wet-floor-sign";
    private const string SignFile = SignFolder + "/WetFloorSign_01_2k.gltf";
    private readonly GraphicsGpuFixture gpu;

    public ModelNamedFilesTests(GraphicsGpuFixture fixture)
    {
        gpu = fixture;
    }

    private static string Asset(string relative) => Path.Combine(AppContext.BaseDirectory, "Assets", relative);

    /// <summary>The files of a folder in memory, by the name relative to it.</summary>
    private static Dictionary<string, byte[]> Files(string folder)
    {
        Dictionary<string, byte[]> files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (string path in Directory.GetFiles(Asset(folder), "*", SearchOption.AllDirectories)) files[Path.GetRelativePath(Asset(folder), path).Replace('\\', '/')] = File.ReadAllBytes(path);
        return files;
    }

    private static Stream Open(Dictionary<string, byte[]> files, string name) => files.TryGetValue(name, out byte[] data) ? new MemoryStream(data) : null;

    private byte[] Render(Model model)
    {
        GraphicsContext context = gpu.Context;
        using ModelRenderer renderer = context.CreateModelRenderer();
        using HeadlessRenderTarget target = context.CreateHeadlessTarget(Size, Size, TextureFormat.RGBA8UnormSrgb);
        Vector3 center = (model.BoundsMin + model.BoundsMax) / 2f;
        float size = (model.BoundsMax - model.BoundsMin).Length();
        Camera camera = new Camera { Position = center + (new Vector3(0.6f, 0.4f, 1f) * size), Target = center, NearPlane = size * 0.05f, FarPlane = size * 10f };
        using (GraphicsFrame frame = context.BeginFrame())
        {
            using (RenderPass pass = frame.BeginRenderPass(target.View, Color4.Black))
            {
                renderer.Begin(pass, camera, new SceneLighting());
                renderer.Draw(model.CreateInstance());
                renderer.End();
            }

            frame.Submit();
        }

        context.TakeErrors().Should().BeEmpty();
        byte[] pixels = target.ReadRgba();
        pixels.Where((value, index) => index % 4 == 0 && value > 60).Count().Should().BeGreaterThan(Size, "the model is in the picture");
        return pixels;
    }

    [Theory]
    [InlineData("scene.bin", "scene.bin")]
    [InlineData("textures/wood.png", "textures/wood.png")]
    [InlineData("my%20wood%2Bsteel.png", "my wood+steel.png")]
    [InlineData("h%C3%B6lzer.png", "h\u00F6lzer.png")]
    [InlineData("100%.png", "100%.png")]
    [InlineData("Textures\\Wood.png", "Textures/Wood.png")]
    [InlineData("./a/./wood.png", "a/wood.png")]
    [InlineData("a/b/../../wood.png", "wood.png")]
    [InlineData("a%2F%2E%2E/wood.png", "wood.png")]
    [InlineData("../shared/wood.png", "../shared/wood.png")]
    [InlineData("a/../../shared/../wood.png", "../wood.png")]
    [InlineData("../../wood.png", "../../wood.png")]
    [InlineData("/wood.png", "/wood.png")]
    [InlineData("https://example.org/wood.png", "https://example.org/wood.png")]
    public void FromUri_decodes_the_uri_and_takes_out_dots(string uri, string name)
    {
        //Act / Assert
        ModelFileNames.FromUri(uri).Should().Be(name);
    }

    [Theory]
    [InlineData("kits/forest", "Textures/wood.png", "name:kits/forest/Textures/wood.png")]
    [InlineData("kits/forest/", "Textures/wood.png", "name:kits/forest/Textures/wood.png")]
    [InlineData("kits/forest", "../shared/wood%20a.png", "name:kits/shared/wood a.png")]
    [InlineData("", "wood.png", "name:wood.png")]
    public void CacheKey_joins_the_folders_name_and_the_files(string folder, string uri, string key)
    {
        //Act / Assert
        ModelFileNames.CacheKey(folder, uri).Should().Be(key);
    }

    [Fact]
    public void a_model_loaded_from_memory_has_the_pixels_of_the_one_from_the_folder()
    {
        //Arrange
        gpu.RequireDevice();
        Dictionary<string, byte[]> files = Files(SignFolder);
        List<string> asked = new List<string>();
        List<MemoryStream> opened = new List<MemoryStream>();
        Stream OpenFile(string name)
        {
            asked.Add(name);
            MemoryStream stream = (MemoryStream)Open(files, name);
            opened.Add(stream);
            return stream;
        }

        //Act
        using Model folder = gpu.Context.LoadModel(Asset(SignFile));
        using Model memory = gpu.Context.LoadModel(new MemoryStream(files["WetFloorSign_01_2k.gltf"]), OpenFile);

        //Assert
        asked.Should().Equal("WetFloorSign_01.bin", "textures/WetFloorSign_01_nor_gl_2k.jpg", "textures/WetFloorSign_01_diff_2k.jpg", "textures/WetFloorSign_01_arm_2k.jpg");
        opened.Should().OnlyContain(stream => !stream.CanRead);
        memory.Textures.Count.Should().Be(3);
        memory.Warnings.Should().BeEmpty();
        Render(memory).Should().Equal(Render(folder));
    }

    [Fact]
    public void encoded_names_and_dots_reach_the_function_as_plain_names()
    {
        //Arrange
        gpu.RequireDevice();
        Dictionary<string, byte[]> files = Files(SignFolder);
        string json = Encoding.UTF8.GetString(files["WetFloorSign_01_2k.gltf"])
            .Replace("\"WetFloorSign_01.bin\"", "\"./data/../Wet%20Floor.bin\"", StringComparison.Ordinal)
            .Replace("textures/WetFloorSign_01_diff_2k.jpg", "textures\\\\color%231.jpg", StringComparison.Ordinal)
            .Replace("textures/WetFloorSign_01_arm_2k.jpg", "../shared/arm.jpg", StringComparison.Ordinal);
        files["Wet Floor.bin"] = files["WetFloorSign_01.bin"];
        files["textures/color#1.jpg"] = files["textures/WetFloorSign_01_diff_2k.jpg"];
        files["../shared/arm.jpg"] = files["textures/WetFloorSign_01_arm_2k.jpg"];
        files.Remove("WetFloorSign_01.bin");

        //Act
        using Model folder = gpu.Context.LoadModel(Asset(SignFile));
        using Model memory = gpu.Context.LoadModel(new MemoryStream(Encoding.UTF8.GetBytes(json)), name => Open(files, name));

        //Assert
        memory.Warnings.Should().BeEmpty();
        Render(memory).Should().Equal(Render(folder));
    }

    [Fact]
    public void two_models_share_an_images_texture_when_their_folder_has_a_name()
    {
        //Arrange
        gpu.RequireDevice();
        Dictionary<string, byte[]> files = Files("kenney-mini-forest");
        using ModelTextureCache cache = new ModelTextureCache();
        Model Load(string file, string folder) => gpu.Context.LoadModel(new MemoryStream(files[file]), name => Open(files, name), new ModelLoadOptions { TextureCache = cache, TextureCacheFolder = folder });

        //Act
        Model tree = Load("tree.glb", "kits/forest");
        using Model archer = Load("character-archer.glb", "kits/forest/");
        using Model elsewhere = Load("tree.glb", "kits/city");
        int cached = cache.Count;
        using Model unnamed = Load("tree.glb", null);
        GpuTexture shared = tree.Textures[0];
        GpuTexture own = unnamed.Textures[0];
        tree.Dispose();
        unnamed.Dispose();

        //Assert
        archer.Textures[0].Should().BeSameAs(shared);
        shared.IsDisposed.Should().BeFalse();
        elsewhere.Textures[0].Should().NotBeSameAs(shared);
        cached.Should().Be(2);
        cache.Count.Should().Be(2);
        own.IsDisposed.Should().BeTrue();
    }

    [Theory]
    [InlineData("WetFloorSign_01.bin")]
    [InlineData("textures/WetFloorSign_01_arm_2k.jpg")]
    public void a_missing_file_says_its_name(string file)
    {
        //Arrange
        gpu.RequireDevice();
        Dictionary<string, byte[]> files = Files(SignFolder);
        byte[] gltf = files["WetFloorSign_01_2k.gltf"];
        files.Remove(file);
        Action gaveNull = () => gpu.Context.LoadModel(new MemoryStream(gltf), name => Open(files, name));
        Action threw = () => gpu.Context.LoadModel(new MemoryStream(gltf), name => files.ContainsKey(name) ? Open(files, name) : throw new KeyNotFoundException("no entry"));

        //Act / Assert
        InvalidDataException missing = gaveNull.Should().Throw<InvalidDataException>().Which;
        missing.Message.Should().Contain("'" + file + "'");
        missing.InnerException.Should().BeOfType<FileNotFoundException>().Which.FileName.Should().Be(file);
        InvalidDataException failed = threw.Should().Throw<InvalidDataException>().Which;
        failed.Message.Should().Contain("'" + file + "'").And.Contain("no entry");
        failed.InnerException.Should().BeOfType<IOException>().Which.InnerException.Should().BeOfType<KeyNotFoundException>();
    }

    [Fact]
    public void LoadModel_needs_a_function_and_null_still_means_no_folder()
    {
        //Arrange
        gpu.RequireDevice();
        byte[] gltf = File.ReadAllBytes(Asset(SignFile));
        Func<string, Stream> none = null;
        Action noFunction = () => gpu.Context.LoadModel(new MemoryStream(gltf), none);
        Action noFolder = () => gpu.Context.LoadModel(new MemoryStream(gltf), null);

        //Act / Assert
        noFunction.Should().Throw<ArgumentNullException>();
        noFolder.Should().Throw<InvalidDataException>().WithMessage("*no base directory was given*");
    }
}
