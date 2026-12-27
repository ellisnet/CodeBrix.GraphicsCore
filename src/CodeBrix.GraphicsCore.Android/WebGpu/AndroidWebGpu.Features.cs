using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Engine = CodeBrix.WebGpu.Native;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>Optional features. Some take more, or something else, of this engine than of the desktop's to work the same.</summary>
internal sealed unsafe partial class AndroidWebGpu
{
    // The 16-bit normalised formats: TextureFormat16bitNorm adds them, for sampling and as storage textures. Everything
    // else an adapter can do with them, such as drawing into them, takes TextureAdapterSpecificFormatFeatures.
    private static readonly FeatureName[] Norm16 = { (FeatureName)NativeFeature.TextureFormat16bitNorm, (FeatureName)NativeFeature.TextureAdapterSpecificFormatFeatures };

    // What the engine must have, or be asked for, to give a feature of the main library. A feature that is not here is itself.
    private static readonly (FeatureName Feature, FeatureName[] Needs)[] Translated =
    {
        (WebGpuExtendedFeatures.Unorm16TextureFormats, Norm16),
        (WebGpuExtendedFeatures.Unorm16Filterable, Norm16),
        ((FeatureName)NativeFeature.TextureFormat16bitNorm, Norm16),
        ((FeatureName)NativeFeature.TimestampQueryInsideEncoders, new[] { (FeatureName)NativeFeature.TimestampQueryInsideEncoders, FeatureName.TimestampQuery }),
        ((FeatureName)NativeFeature.TimestampQueryInsidePasses, new[] { (FeatureName)NativeFeature.TimestampQueryInsidePasses, (FeatureName)NativeFeature.TimestampQueryInsideEncoders, FeatureName.TimestampQuery }),
    };

    private delegate uint HasFeature(Engine.FeatureName feature);

    /// <inheritdoc cref="NativeBackend.RefusedFormatFeatures" />
    /// <remarks>The engine's answer is right for a device with the features the main library says to request.</remarks>
    public static CodebrixTextureFormatFeatureFlags RefusedFormatFeatures(TextureFormat format, Func<FeatureName, bool> hasFeature) => CodebrixTextureFormatFeatureFlags.None;

    internal override uint AdapterHasFeature(Adapter adapter, FeatureName feature) =>
        Has(feature, value => Engine.WebGpu.AdapterHasFeature(new Engine.Adapter(adapter.Handle), value));

    internal override uint DeviceHasFeature(Device device, FeatureName feature) =>
        Has(feature, value => Engine.WebGpu.DeviceHasFeature(new Engine.Device(device.Handle), value));

    internal override void AdapterGetFeatures(Adapter adapter, SupportedFeatures* features)
    {
        Engine.SupportedFeatures found = default;
        Engine.WebGpu.AdapterGetFeatures(new Engine.Adapter(adapter.Handle), &found);
        *features = Translate(found);
    }

    internal override void DeviceGetFeatures(Device device, SupportedFeatures* features)
    {
        Engine.SupportedFeatures found = default;
        Engine.WebGpu.DeviceGetFeatures(new Engine.Device(device.Handle), &found);
        *features = Translate(found);
    }

    // The arrays are the ones Translate allocates.
    internal override void SupportedFeaturesFreeMembers(SupportedFeatures supportedFeatures) => NativeMemory.Free(supportedFeatures.Features);

    private static uint Has(FeatureName feature, HasFeature ask)
    {
        foreach (FeatureName needed in Needs(feature))
        {
            if (ask((Engine.FeatureName)needed) == 0) return 0;
        }

        return 1;
    }

    private static FeatureName[] Needs(FeatureName feature)
    {
        foreach ((FeatureName translated, FeatureName[] needs) in Translated)
        {
            if (translated == feature) return needs;
        }

        return new[] { feature };
    }

    // The engine also lists features the main library has no names for. They are left out, as the desktop library does with
    // its engine's: some cannot be requested, and a device request with everything on the list has to work.
    private static SupportedFeatures Translate(Engine.SupportedFeatures found)
    {
        HashSet<FeatureName> listed = new HashSet<FeatureName>();
        for (nuint index = 0; index < found.FeatureCount; index++) listed.Add((FeatureName)found.Features[index]);
        Engine.WebGpu.SupportedFeaturesFreeMembers(found);

        List<FeatureName> known = new List<FeatureName>();
        foreach (FeatureName feature in listed)
        {
            if ((Enum.IsDefined(feature) || Enum.IsDefined((NativeFeature)feature)) && Array.TrueForAll(Needs(feature), listed.Contains)) known.Add(feature);
        }

        FeatureName* copy = (FeatureName*)NativeMemory.Alloc((nuint)Math.Max(known.Count, 1), sizeof(FeatureName));
        known.CopyTo(new Span<FeatureName>(copy, known.Count));
        return new SupportedFeatures { FeatureCount = (nuint)known.Count, Features = copy };
    }
}
