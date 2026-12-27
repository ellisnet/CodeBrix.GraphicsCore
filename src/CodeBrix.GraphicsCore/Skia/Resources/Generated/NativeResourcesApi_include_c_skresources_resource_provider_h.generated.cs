using System;
using CodeBrix.GraphicsCore.Skia.Resources;
using sk_data_t = System.IntPtr;
using sk_string_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;
using skresources_external_track_asset_t = System.IntPtr;
using skresources_image_asset_t = System.IntPtr;
using skresources_resource_provider_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from ResourcesApi_include_c_skresources_resource_provider_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeResourcesApi
{
	internal virtual skresources_resource_provider_t skresources_caching_resource_provider_proxy_make (skresources_resource_provider_t rp) =>
		throw NativeBackend.NotSupported (nameof (skresources_caching_resource_provider_proxy_make));

	internal virtual skresources_resource_provider_t skresources_data_uri_resource_provider_proxy_make (skresources_resource_provider_t rp, bool predecode) =>
		throw NativeBackend.NotSupported (nameof (skresources_data_uri_resource_provider_proxy_make));

	internal virtual skresources_resource_provider_t skresources_file_resource_provider_make (sk_string_t base_dir, bool predecode) =>
		throw NativeBackend.NotSupported (nameof (skresources_file_resource_provider_make));

	internal virtual void skresources_resource_provider_delete (skresources_resource_provider_t instance) =>
		throw NativeBackend.NotSupported (nameof (skresources_resource_provider_delete));

	internal virtual sk_data_t skresources_resource_provider_load (skresources_resource_provider_t instance, String path, String name) =>
		throw NativeBackend.NotSupported (nameof (skresources_resource_provider_load));

	internal virtual skresources_external_track_asset_t skresources_resource_provider_load_audio_asset (skresources_resource_provider_t instance, String path, String name, String id) =>
		throw NativeBackend.NotSupported (nameof (skresources_resource_provider_load_audio_asset));

	internal virtual skresources_image_asset_t skresources_resource_provider_load_image_asset (skresources_resource_provider_t instance, String path, String name, String id) =>
		throw NativeBackend.NotSupported (nameof (skresources_resource_provider_load_image_asset));

	internal virtual sk_typeface_t skresources_resource_provider_load_typeface (skresources_resource_provider_t instance, String name, String url) =>
		throw NativeBackend.NotSupported (nameof (skresources_resource_provider_load_typeface));

	internal virtual void skresources_resource_provider_ref (skresources_resource_provider_t instance) =>
		throw NativeBackend.NotSupported (nameof (skresources_resource_provider_ref));

	internal virtual void skresources_resource_provider_unref (skresources_resource_provider_t instance) =>
		throw NativeBackend.NotSupported (nameof (skresources_resource_provider_unref));
}
