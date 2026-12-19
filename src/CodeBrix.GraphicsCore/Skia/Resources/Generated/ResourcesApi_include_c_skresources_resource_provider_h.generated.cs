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
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_caching_resource_provider_proxy_make")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skresources_resource_provider_t skresources_caching_resource_provider_proxy_make (skresources_resource_provider_t rp);

	// skresources_resource_provider_t* skresources_data_uri_resource_provider_proxy_make(skresources_resource_provider_t* rp, bool predecode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_data_uri_resource_provider_proxy_make")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skresources_resource_provider_t skresources_data_uri_resource_provider_proxy_make (skresources_resource_provider_t rp, [MarshalAs (UnmanagedType.I1)] bool predecode);

	// skresources_resource_provider_t* skresources_file_resource_provider_make(sk_string_t* base_dir, bool predecode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_file_resource_provider_make")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skresources_resource_provider_t skresources_file_resource_provider_make (sk_string_t base_dir, [MarshalAs (UnmanagedType.I1)] bool predecode);

	// void skresources_resource_provider_delete(skresources_resource_provider_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skresources_resource_provider_delete (skresources_resource_provider_t instance);

	// sk_data_t* skresources_resource_provider_load(skresources_resource_provider_t* instance, const char* path, const char* name)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_load")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t skresources_resource_provider_load (skresources_resource_provider_t instance, [MarshalAs (UnmanagedType.LPStr)] String path, [MarshalAs (UnmanagedType.LPStr)] String name);

	// skresources_external_track_asset_t* skresources_resource_provider_load_audio_asset(skresources_resource_provider_t* instance, const char* path, const char* name, const char* id)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_load_audio_asset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skresources_external_track_asset_t skresources_resource_provider_load_audio_asset (skresources_resource_provider_t instance, [MarshalAs (UnmanagedType.LPStr)] String path, [MarshalAs (UnmanagedType.LPStr)] String name, [MarshalAs (UnmanagedType.LPStr)] String id);

	// skresources_image_asset_t* skresources_resource_provider_load_image_asset(skresources_resource_provider_t* instance, const char* path, const char* name, const char* id)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_load_image_asset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skresources_image_asset_t skresources_resource_provider_load_image_asset (skresources_resource_provider_t instance, [MarshalAs (UnmanagedType.LPStr)] String path, [MarshalAs (UnmanagedType.LPStr)] String name, [MarshalAs (UnmanagedType.LPStr)] String id);

	// sk_typeface_t* skresources_resource_provider_load_typeface(skresources_resource_provider_t* instance, const char* name, const char* url)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_load_typeface")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_typeface_t skresources_resource_provider_load_typeface (skresources_resource_provider_t instance, [MarshalAs (UnmanagedType.LPStr)] String name, [MarshalAs (UnmanagedType.LPStr)] String url);

	// void skresources_resource_provider_ref(skresources_resource_provider_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skresources_resource_provider_ref (skresources_resource_provider_t instance);

	// void skresources_resource_provider_unref(skresources_resource_provider_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skresources_resource_provider_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skresources_resource_provider_unref (skresources_resource_provider_t instance);

	#endregion

}
