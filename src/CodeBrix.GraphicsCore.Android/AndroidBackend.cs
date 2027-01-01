using System;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// The platform library of Android: every operation is carried out by the public C# API of SkiaSharp, HarfBuzzSharp or
/// CodeBrix.WebGpu.Native. CodeBrix.GraphicsCore creates it by name.
/// </summary>
internal sealed unsafe class AndroidBackend : NativeBackend
{
    /// <inheritdoc />
    public override ulong ContractHash => NativeLayerContract.Hash;

    /// <inheritdoc />
    public override string WebGpuLibraryPath => AndroidWebGpu.LibraryPath;

    /// <inheritdoc />
    public override NativeSkiaApi CreateSkiaApi() => new AndroidSkiaApi();

    /// <inheritdoc />
    public override NativeSkottieApi CreateSkottieApi() => new AndroidSkottieApi();

    /// <inheritdoc />
    public override NativeSceneGraphApi CreateSceneGraphApi() => new AndroidSceneGraphApi();

    /// <inheritdoc />
    public override NativeResourcesApi CreateResourcesApi() => new AndroidResourcesApi();

    /// <inheritdoc />
    public override NativeHarfBuzzApi CreateHarfBuzzApi() => new AndroidHarfBuzzApi();

    /// <inheritdoc />
    public override NativeWebGpu CreateWebGpu() => new AndroidWebGpu(new DeviceSharing());

    /// <inheritdoc />
    public override bool CheckSkiaVersion(Version version, bool throwIfIncompatible) => AndroidSkiaApi.CheckVersion(version, throwIfIncompatible);

    /// <inheritdoc />
    public override bool TryLoadLibrary(string libraryName, out string reason)
    {
        try
        {
            // Asking for the version loads the native library that SkiaSharp or HarfBuzzSharp brings along.
            switch (libraryName)
            {
                case GraphicsCoreNativeLibraries.SkiaLibraryName:
                    AndroidSkiaApi.CheckVersion();
                    break;
                case GraphicsCoreNativeLibraries.HarfBuzzLibraryName:
                    AndroidHarfBuzzApi.CheckLibrary();
                    break;
                default:
                    reason = "Android has no library of this name";
                    return false;
            }

            reason = null;
            return true;
        }
        catch (Exception exception) when (exception is DllNotFoundException or TypeInitializationException or InvalidOperationException)
        {
            reason = (exception is TypeInitializationException ? exception.InnerException ?? exception : exception).Message;
            return false;
        }
    }

    /// <inheritdoc />
    public override void EnsureWebGpuLoaded() => AndroidWebGpu.EnsureLoaded();

    /// <inheritdoc />
    public override bool RunOnNativeQueue(Device device, Action action) =>
        SharedGpuDevice.Find(new CodeBrix.WebGpu.Native.Device(device.Handle)) is { } shared ? shared.RunOnQueue(action) : base.RunOnNativeQueue(device, action);

    /// <inheritdoc />
    public override CodebrixTextureFormatFeatureFlags RefusedFormatFeatures(TextureFormat format, Func<FeatureName, bool> hasFeature) =>
        AndroidWebGpu.RefusedFormatFeatures(format, hasFeature);

    /// <inheritdoc />
    public override string ExportName(string symbol) => AndroidWebGpu.ExportName(symbol);

    /// <inheritdoc />
    public override CodebrixProcStatus GetProcStatus(string symbol) => AndroidWebGpu.GetProcStatus(symbol);

    /// <inheritdoc />
    public override CodebrixProcTable* CreateProcTable() => AndroidWebGpu.CreateProcTable();
}
