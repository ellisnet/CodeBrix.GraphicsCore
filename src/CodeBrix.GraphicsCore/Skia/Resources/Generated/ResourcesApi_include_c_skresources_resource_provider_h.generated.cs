using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia.Resources;
using sk_data_t = System.IntPtr;
using sk_string_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;
using skresources_external_track_asset_t = System.IntPtr;
using skresources_image_asset_t = System.IntPtr;
using skresources_resource_provider_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class ResourcesApi
{
	#region skresources_resource_provider.h

	// skresources_resource_provider_t* skresources_caching_resource_provider_proxy_make(skresources_resource_provider_t* rp)
	internal static skresources_resource_provider_t skresources_caching_resource_provider_proxy_make (skresources_resource_provider_t rp) =>
		Backend.skresources_caching_resource_provider_proxy_make (rp);

	// skresources_resource_provider_t* skresources_data_uri_resource_provider_proxy_make(skresources_resource_provider_t* rp, bool predecode)
	internal static skresources_resource_provider_t skresources_data_uri_resource_provider_proxy_make (skresources_resource_provider_t rp, bool predecode) =>
		Backend.skresources_data_uri_resource_provider_proxy_make (rp, predecode);

	// skresources_resource_provider_t* skresources_file_resource_provider_make(sk_string_t* base_dir, bool predecode)
	internal static skresources_resource_provider_t skresources_file_resource_provider_make (sk_string_t base_dir, bool predecode) =>
		Backend.skresources_file_resource_provider_make (NativeHandle.Live (base_dir, "GfxString"), predecode);

	// void skresources_resource_provider_delete(skresources_resource_provider_t* instance)
	internal static void skresources_resource_provider_delete (skresources_resource_provider_t instance) =>
		Backend.skresources_resource_provider_delete (instance);

	// sk_data_t* skresources_resource_provider_load(skresources_resource_provider_t* instance, const char* path, const char* name)
	internal static sk_data_t skresources_resource_provider_load (skresources_resource_provider_t instance, String path, String name) =>
		Backend.skresources_resource_provider_load (NativeHandle.Live (instance, "ResourceProvider"), path, name);

	// skresources_external_track_asset_t* skresources_resource_provider_load_audio_asset(skresources_resource_provider_t* instance, const char* path, const char* name, const char* id)
	internal static skresources_external_track_asset_t skresources_resource_provider_load_audio_asset (skresources_resource_provider_t instance, String path, String name, String id) =>
		Backend.skresources_resource_provider_load_audio_asset (NativeHandle.Live (instance, "ResourceProvider"), path, name, id);

	// skresources_image_asset_t* skresources_resource_provider_load_image_asset(skresources_resource_provider_t* instance, const char* path, const char* name, const char* id)
	internal static skresources_image_asset_t skresources_resource_provider_load_image_asset (skresources_resource_provider_t instance, String path, String name, String id) =>
		Backend.skresources_resource_provider_load_image_asset (NativeHandle.Live (instance, "ResourceProvider"), path, name, id);

	// sk_typeface_t* skresources_resource_provider_load_typeface(skresources_resource_provider_t* instance, const char* name, const char* url)
	internal static sk_typeface_t skresources_resource_provider_load_typeface (skresources_resource_provider_t instance, String name, String url) =>
		Backend.skresources_resource_provider_load_typeface (NativeHandle.Live (instance, "ResourceProvider"), name, url);

	// void skresources_resource_provider_ref(skresources_resource_provider_t* instance)
	internal static void skresources_resource_provider_ref (skresources_resource_provider_t instance) =>
		Backend.skresources_resource_provider_ref (instance);

	// void skresources_resource_provider_unref(skresources_resource_provider_t* instance)
	internal static void skresources_resource_provider_unref (skresources_resource_provider_t instance) =>
		Backend.skresources_resource_provider_unref (instance);

	#endregion

}
