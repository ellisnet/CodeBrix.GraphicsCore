using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skia.Resources;
using sk_data_t = System.IntPtr;
using sk_string_t = System.IntPtr;
using sk_typeface_t = System.IntPtr;
using skresources_external_track_asset_t = System.IntPtr;
using skresources_image_asset_t = System.IntPtr;
using skresources_resource_provider_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from ResourcesApi_include_c_skresources_resource_provider_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopResourcesApi
{
	internal override skresources_resource_provider_t skresources_caching_resource_provider_proxy_make (skresources_resource_provider_t rp) =>
		Native.skresources_caching_resource_provider_proxy_make (rp);

	internal override skresources_resource_provider_t skresources_data_uri_resource_provider_proxy_make (skresources_resource_provider_t rp, bool predecode) =>
		Native.skresources_data_uri_resource_provider_proxy_make (rp, predecode);

	internal override skresources_resource_provider_t skresources_file_resource_provider_make (sk_string_t base_dir, bool predecode) =>
		Native.skresources_file_resource_provider_make (base_dir, predecode);

	internal override void skresources_resource_provider_delete (skresources_resource_provider_t instance) =>
		Native.skresources_resource_provider_delete (instance);

	internal override sk_data_t skresources_resource_provider_load (skresources_resource_provider_t instance, String path, String name) =>
		Native.skresources_resource_provider_load (instance, path, name);

	internal override skresources_external_track_asset_t skresources_resource_provider_load_audio_asset (skresources_resource_provider_t instance, String path, String name, String id) =>
		Native.skresources_resource_provider_load_audio_asset (instance, path, name, id);

	internal override skresources_image_asset_t skresources_resource_provider_load_image_asset (skresources_resource_provider_t instance, String path, String name, String id) =>
		Native.skresources_resource_provider_load_image_asset (instance, path, name, id);

	internal override sk_typeface_t skresources_resource_provider_load_typeface (skresources_resource_provider_t instance, String name, String url) =>
		Native.skresources_resource_provider_load_typeface (instance, name, url);

	internal override void skresources_resource_provider_ref (skresources_resource_provider_t instance) =>
		Native.skresources_resource_provider_ref (instance);

	internal override void skresources_resource_provider_unref (skresources_resource_provider_t instance) =>
		Native.skresources_resource_provider_unref (instance);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_caching_resource_provider_proxy_make")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skresources_resource_provider_t skresources_caching_resource_provider_proxy_make (skresources_resource_provider_t rp);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_data_uri_resource_provider_proxy_make")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skresources_resource_provider_t skresources_data_uri_resource_provider_proxy_make (skresources_resource_provider_t rp, [MarshalAs (UnmanagedType.I1)] bool predecode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_file_resource_provider_make")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skresources_resource_provider_t skresources_file_resource_provider_make (sk_string_t base_dir, [MarshalAs (UnmanagedType.I1)] bool predecode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skresources_resource_provider_delete (skresources_resource_provider_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_load")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t skresources_resource_provider_load (skresources_resource_provider_t instance, [MarshalAs (UnmanagedType.LPUTF8Str)] String path, [MarshalAs (UnmanagedType.LPUTF8Str)] String name);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_load_audio_asset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skresources_external_track_asset_t skresources_resource_provider_load_audio_asset (skresources_resource_provider_t instance, [MarshalAs (UnmanagedType.LPUTF8Str)] String path, [MarshalAs (UnmanagedType.LPUTF8Str)] String name, [MarshalAs (UnmanagedType.LPUTF8Str)] String id);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_load_image_asset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skresources_image_asset_t skresources_resource_provider_load_image_asset (skresources_resource_provider_t instance, [MarshalAs (UnmanagedType.LPUTF8Str)] String path, [MarshalAs (UnmanagedType.LPUTF8Str)] String name, [MarshalAs (UnmanagedType.LPUTF8Str)] String id);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_load_typeface")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_typeface_t skresources_resource_provider_load_typeface (skresources_resource_provider_t instance, [MarshalAs (UnmanagedType.LPUTF8Str)] String name, [MarshalAs (UnmanagedType.LPUTF8Str)] String url);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skresources_resource_provider_ref (skresources_resource_provider_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skresources_resource_provider_unref (skresources_resource_provider_t instance);
	}
}
