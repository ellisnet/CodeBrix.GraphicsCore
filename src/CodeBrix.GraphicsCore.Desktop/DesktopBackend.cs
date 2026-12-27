using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Desktop;

/// <summary>
/// The platform library of the desktop systems (Linux, macOS, Windows): every operation is a call into the native
/// libraries of the platform packages. CodeBrix.GraphicsCore creates it by name.
/// </summary>
internal sealed unsafe class DesktopBackend : NativeBackend
{
    /// <inheritdoc />
    public override ulong ContractHash => NativeLayerContract.Hash;

    /// <inheritdoc />
    public override string WebGpuLibraryPath => WgpuLibrary.LoadedPath;

    /// <inheritdoc />
    public override NativeSkiaApi CreateSkiaApi() => new DesktopSkiaApi();

    /// <inheritdoc />
    public override NativeSkottieApi CreateSkottieApi() => new DesktopSkottieApi();

    /// <inheritdoc />
    public override NativeSceneGraphApi CreateSceneGraphApi() => new DesktopSceneGraphApi();

    /// <inheritdoc />
    public override NativeResourcesApi CreateResourcesApi() => new DesktopResourcesApi();

    /// <inheritdoc />
    public override NativeHarfBuzzApi CreateHarfBuzzApi() => new DesktopHarfBuzzApi();

    /// <inheritdoc />
    public override NativeWebGpu CreateWebGpu() => new DesktopWebGpu();

    /// <inheritdoc />
    public override bool TryLoadLibrary(string libraryName, out string reason)
    {
        try
        {
            // The same probing the import resolver uses (runtimes/<rid>/native/ folders first), so this check
            // agrees with what the first native call will find; then the default search.
            IntPtr handle = WgpuLibrary.ResolveForCheck(libraryName);
            if (handle != IntPtr.Zero || (NativeLibrary.TryLoad(libraryName, typeof(DesktopBackend).Assembly, null, out handle) && handle != IntPtr.Zero))
            {
                reason = null;
                return true;
            }

            reason = "the library was not found in the application's output or on the native library search path";
        }
        catch (BadImageFormatException exception)
        {
            reason = "the library was found but could not be loaded: " + exception.Message;
        }

        return false;
    }

    /// <inheritdoc />
    public override void EnsureWebGpuLoaded() => WgpuLibrary.EnsureLoaded();

    /// <inheritdoc />
    public override CodebrixTextureFormatFeatureFlags RefusedFormatFeatures(TextureFormat format, Func<FeatureName, bool> hasFeature) =>
        DesktopWebGpu.RefusedFormatFeatures(format, hasFeature);

    /// <inheritdoc />
    public override string ExportName(string symbol) => symbol switch
    {
        // Dawn uses these two names for functions with another signature.
        "wgpuRenderPassEncoderMultiDrawIndirect" => "wgpuCodebrixRenderPassEncoderMultiDrawIndirect",
        "wgpuRenderPassEncoderMultiDrawIndexedIndirect" => "wgpuCodebrixRenderPassEncoderMultiDrawIndexedIndirect",
        _ => symbol,
    };

    /// <inheritdoc />
    public override CodebrixProcStatus GetProcStatus(string symbol)
    {
        // The native library knows its functions by their position in the table.
        int ordinal = CodeBrixWebGpuNative.ProcOrdinal(symbol);
        return ordinal < 0 ? CodebrixProcStatus.Unknown : DesktopWebGpu.Native.CodebrixGetProcStatus((uint)ordinal);
    }

    /// <inheritdoc />
    public override CodebrixProcTable* CreateProcTable()
    {
        IntPtr library = WgpuLibrary.Handle;
        IReadOnlyList<string> symbols = CodebrixProcTable.Symbols;
        CodebrixProcTable* table = (CodebrixProcTable*)NativeMemory.AlignedAlloc((nuint)sizeof(CodebrixProcTable), 16);
        NativeMemory.Clear(table, (nuint)sizeof(CodebrixProcTable));
        nint* entries = (nint*)((byte*)table + CodebrixProcTable.HeaderSize);
        List<string> missing = null;
        for (int index = 0; index < symbols.Count; index++)
        {
            if (NativeLibrary.TryGetExport(library, ExportName(symbols[index]), out IntPtr address)) entries[index] = address;
            else (missing ??= new List<string>()).Add(symbols[index]);
        }

        if (missing != null)
        {
            NativeMemory.AlignedFree(table);
            throw new WgpuException(
                "The native CodeBrixSkia library at '" + WgpuLibrary.LoadedPath + "' does not export " + missing.Count
                + " function(s) the function table needs: " + string.Join(", ", missing));
        }

        table->Size = (uint)sizeof(CodebrixProcTable);
        table->ApiVersion = DesktopWebGpu.Native.CodebrixGetApiVersion();
        table->FunctionCount = CodebrixProcTable.EntryCount;
        table->Reserved = 0;
        table->SignatureHash = CodebrixProcTable.ExpectedSignatureHash;
        return table;
    }
}
