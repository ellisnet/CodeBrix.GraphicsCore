using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Android.Tests.Scenes;
using CodeBrix.GraphicsCore.WebGpu.Native;
using SilverAssertions;
using Xunit;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>Draws every scene here with the Android library, and in another process with the desktop library, and compares the results byte for byte.</summary>
public class SceneTests : IClassFixture<SceneTests.DesktopScenes>
{
    private readonly DesktopScenes desktop;

    public SceneTests(DesktopScenes desktop) => this.desktop = desktop;

    public static TheoryData<string> Names() => new TheoryData<string>(Scene.All.Select(scene => scene.Name));

    [Fact]
    public void the_main_library_runs_on_the_android_library()
        => NativeBackend.Current.Should().BeOfType<AndroidBackend>();

    [Theory]
    [MemberData(nameof(Names))]
    public void a_scene_is_the_same_as_with_the_desktop_library(string name)
    {
        //Arrange
        byte[] expected = desktop.Read(name);

        //Act
        byte[] actual = Scene.All.Single(scene => scene.Name == name).Draw();

        //Assert
        Describe(expected, actual, name).Should().BeNull();
    }

    // Skia runs on another graphics API here than on the desktop, so another compiler turns its shaders into those of the GPU. Rotated
    // images with linear filtering round some coordinates the other way: 68 of 270,000 pixels, by 1, on an Intel GPU.
    private static readonly Dictionary<string, (int Pixels, int By)> Accepted = new Dictionary<string, (int Pixels, int By)>
    {
        ["PaintScenes.shaders"] = (200, 1),
    };

    // On Windows the desktop library draws with Direct3D 12, and this one with Vulkan: other shader compilers and other rounding in
    // the GPU. Colors differ by up to this much anywhere.
    private const int RoundingOnDirect3D12 = 3;

    // Pixels that may differ by more there: where the edge of an image, a triangle or a step of a shader falls on the next pixel.
    private static readonly Dictionary<string, int> EdgePixelsOnDirect3D12 = new Dictionary<string, int>
    {
        ["CanvasScenes.images_on_a_canvas"] = 100,
        ["EffectScenes.shaders_with_children"] = 120,
        ["MeshScenes.meshes_with_every_kind_of_input"] = 40,
        ["PaintScenes.shaders"] = 10,
    };

    [Fact]
    public void the_pictures_drawn_by_the_GPU_are_the_same_as_with_the_desktop_library()
    {
        //Arrange
        Assert.SkipUnless(desktop.HasGpuPictures, "This machine has no usable adapter.");
        using (WebGpuDevice gpu = WebGpuDevice.Create(new WebGpuDeviceOptions())) Assert.SkipUnless(gpu.Backend == BackendType.Vulkan, "The device is not on Vulkan.");
        List<string> compared = new List<string>();
        List<string> different = new List<string>();

        //Act
        foreach (Scene scene in Scene.All)
        {
            byte[] expected = desktop.ReadGpuPictures(scene.Name);
            if (expected == null) continue;
            compared.Add(scene.Name);
            byte[] actual = scene.DrawOnTheGpu();
            string difference = Describe(expected, actual, scene.Name + ".gpu");
            if (difference == null || (Accepted.TryGetValue(scene.Name, out (int Pixels, int By) accepted) && IsWithin(expected, actual, accepted))) continue;
            if (OperatingSystem.IsWindows() && IsRoundingOfDirect3D12(expected, actual, scene.Name)) continue;
            different.Add(scene.Name + ": " + difference);
        }

        //Assert
        TestContext.Current.SendDiagnosticMessage("{0} scenes drawn by the GPU: {1}", compared.Count, string.Join(", ", compared));
        compared.Should().Contain("MeshScenes.meshes_with_every_kind_of_input");
        different.Should().BeEmpty();
    }

    private static bool IsWithin(byte[] expected, byte[] actual, (int Pixels, int By) accepted)
    {
        if (expected.Length != actual.Length) return false;
        int[] differences = PixelDifferences(expected, actual).Where(by => by != 0).ToArray();
        return differences.Length <= accepted.Pixels && differences.Max() <= accepted.By;
    }

    private static bool IsRoundingOfDirect3D12(byte[] expected, byte[] actual, string name)
        => expected.Length == actual.Length
            && PixelDifferences(expected, actual).Count(by => by > RoundingOnDirect3D12) <= EdgePixelsOnDirect3D12.GetValueOrDefault(name);

    // For each pixel, the largest difference of its four bytes.
    private static IEnumerable<int> PixelDifferences(byte[] expected, byte[] actual)
        => Enumerable.Range(0, expected.Length / 4).Select(pixel => Enumerable.Range(pixel * 4, 4).Max(index => Math.Abs(expected[index] - actual[index])));

    // Null when they are equal. Otherwise what differs; the bytes drawn here are written beside the desktop's for a closer look.
    private string Describe(byte[] expected, byte[] actual, string name)
    {
        if (expected.AsSpan().SequenceEqual(actual)) return null;
        File.WriteAllBytes(Path.Combine(desktop.Folder, name + ".android.bin"), actual);
        if (expected.Length != actual.Length) return $"{actual.Length} bytes instead of {expected.Length}; see {desktop.Folder}";
        int[] differences = expected.Zip(actual, (one, other) => Math.Abs(one - other)).ToArray();
        return $"{differences.Count(difference => difference != 0)} of {expected.Length} bytes differ, by up to {differences.Max()}, the first at {Array.FindIndex(differences, difference => difference != 0)}; see {desktop.Folder}";
    }

    /// <summary>Runs the program that draws with the desktop library, once.</summary>
    public sealed class DesktopScenes : IAsyncLifetime
    {
        private string output;

        public string Folder { get; } = Path.Combine(AppContext.BaseDirectory, "DesktopScenes");

        public byte[] Read(string name)
        {
            string file = Path.Combine(Folder, name + ".bin");
            return File.Exists(file) ? File.ReadAllBytes(file) : throw new FileNotFoundException("The desktop library did not draw this scene. The program said:\n" + output);
        }

        public bool HasGpuPictures => Directory.EnumerateFiles(Folder, "*.gpu.bin").Any();

        // Null for a scene without a picture.
        public byte[] ReadGpuPictures(string name)
        {
            string file = Path.Combine(Folder, name + ".gpu.bin");
            return File.Exists(file) ? File.ReadAllBytes(file) : null;
        }

        public async ValueTask InitializeAsync()
        {
            if (Directory.Exists(Folder)) Directory.Delete(Folder, recursive: true);
            Directory.CreateDirectory(Folder);
            string program = typeof(SceneTests).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(data => data.Key == "DesktopScenes").Value;
            using Process process = Process.Start(new ProcessStartInfo("dotnet", new List<string> { program, Folder }) { RedirectStandardOutput = true, RedirectStandardError = true });
            Task<string> errors = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
            output = await process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken) + await errors;
            await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
