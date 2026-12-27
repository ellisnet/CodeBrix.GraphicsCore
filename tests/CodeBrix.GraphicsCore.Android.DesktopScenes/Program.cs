using System;
using System.IO;
using CodeBrix.GraphicsCore.Android.Tests.Scenes;
using CodeBrix.GraphicsCore.WebGpu.Native;

// Usage: CodeBrix.GraphicsCore.Android.DesktopScenes <folder>. Writes one file for each scene, and a second one, .gpu.bin,
// with its pictures drawn by the GPU, when this machine has one.
bool hasGpu = WebGpuDevice.TryCreate(null, out WebGpuDevice gpu, out _);
gpu?.Dispose();
foreach (Scene scene in Scene.All)
{
    File.WriteAllBytes(Path.Combine(args[0], scene.Name + ".bin"), scene.Draw());
    byte[] pictures = hasGpu ? scene.DrawOnTheGpu() : Array.Empty<byte>();
    if (pictures.Length != 0) File.WriteAllBytes(Path.Combine(args[0], scene.Name + ".gpu.bin"), pictures);
    Console.WriteLine(scene.Name);
}
