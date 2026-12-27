using System;
using CodeBrix.GraphicsCore.Skia;
using SkiaSharp.Resources;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidResourcesApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void skresources_resource_provider_delete (IntPtr instance) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skresources_resource_provider_load_audio_asset (IntPtr instance, string path, string name, string id) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skresources_resource_provider_load_image_asset (IntPtr instance, string path, string name, string id) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skresources_resource_provider_load_typeface (IntPtr instance, string name, string url) =>
		throw NotOnAndroid.Operation ();

	internal override void skresources_resource_provider_ref (IntPtr instance) =>
		HandleTable.AddReference (instance);

	internal override void skresources_resource_provider_unref (IntPtr instance) =>
		HandleTable.Release (instance);

	internal override IntPtr skresources_caching_resource_provider_proxy_make (IntPtr rp) =>
		rp == IntPtr.Zero ? IntPtr.Zero : Own (new CachingResourceProvider (Provider (rp)));

	internal override IntPtr skresources_data_uri_resource_provider_proxy_make (IntPtr rp, bool predecode) =>
		Own (new DataUriResourceProvider (Provider (rp), predecode));

	internal override IntPtr skresources_file_resource_provider_make (IntPtr base_dir, bool predecode) =>
		Own (new FileResourceProvider (HandleTable.Get<NativeText> (base_dir).ToString (), predecode));

	internal override IntPtr skresources_resource_provider_load (IntPtr instance, string path, string name) =>
		HandleTable.Own (Provider (instance).Load (path, name));

	// For a folder that does not exist, Skia makes no provider, and SkiaSharp an object without one.
	private static IntPtr Own (ResourceProvider provider) => provider.Handle == IntPtr.Zero ? IntPtr.Zero : HandleTable.Own (provider);

	private static ResourceProvider Provider (IntPtr handle) => HandleTable.Get<ResourceProvider> (handle);
}
