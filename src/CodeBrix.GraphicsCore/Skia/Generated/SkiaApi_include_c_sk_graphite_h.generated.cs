using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_colorspace_t = System.IntPtr;
using sk_graphite_backend_texture_t = System.IntPtr;
using sk_graphite_context_t = System.IntPtr;
using sk_graphite_image_provider_t = System.IntPtr;
using sk_graphite_recorder_t = System.IntPtr;
using sk_graphite_recording_t = System.IntPtr;
using sk_graphite_texture_info_t = System.IntPtr;
using sk_image_t = System.IntPtr;
using sk_surface_t = System.IntPtr;
using sk_surfaceprops_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_graphite.h

	// bool sk_graphite_backend_is_available(sk_graphite_backend_t backend)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_is_available")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_graphite_backend_is_available (SKGraphiteBackend backend);

	// void sk_graphite_backend_texture_delete(sk_graphite_backend_texture_t* tex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_texture_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_backend_texture_delete (sk_graphite_backend_texture_t tex);

	// sk_graphite_backend_t sk_graphite_backend_texture_get_backend(const sk_graphite_backend_texture_t* tex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_texture_get_backend")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKGraphiteBackend sk_graphite_backend_texture_get_backend (sk_graphite_backend_texture_t tex);

	// void sk_graphite_backend_texture_get_dimensions(const sk_graphite_backend_texture_t* tex, int32_t* outWidth, int32_t* outHeight)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_texture_get_dimensions")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_backend_texture_get_dimensions (sk_graphite_backend_texture_t tex, Int32* outWidth, Int32* outHeight);

	// bool sk_graphite_backend_texture_is_valid(const sk_graphite_backend_texture_t* tex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_texture_is_valid")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_graphite_backend_texture_is_valid (sk_graphite_backend_texture_t tex);

	// void sk_graphite_context_async_rescale_and_read_pixels_surface(sk_graphite_context_t* context, const sk_surface_t* surface, const sk_imageinfo_t* dstInfo, const sk_irect_t* srcRect, sk_image_rescale_gamma_t rescaleGamma, sk_image_rescale_mode_t rescaleMode, sk_image_async_read_pixels_proc callback, void* callbackContext)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_async_rescale_and_read_pixels_surface")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_context_async_rescale_and_read_pixels_surface (sk_graphite_context_t context, sk_surface_t surface, SKImageInfoNative* dstInfo, SKRectI* srcRect, SKImageRescaleGamma rescaleGamma, SKImageRescaleMode rescaleMode, void* callback, void* callbackContext);

	// void sk_graphite_context_check_async_work_completion(sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_check_async_work_completion")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_context_check_async_work_completion (sk_graphite_context_t context);

	// void sk_graphite_context_delete(sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_context_delete (sk_graphite_context_t context);

	// void sk_graphite_context_delete_backend_texture(sk_graphite_context_t* context, const sk_graphite_backend_texture_t* tex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_delete_backend_texture")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_context_delete_backend_texture (sk_graphite_context_t context, sk_graphite_backend_texture_t tex);

	// void sk_graphite_context_free_gpu_resources(sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_free_gpu_resources")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_context_free_gpu_resources (sk_graphite_context_t context);

	// sk_graphite_backend_t sk_graphite_context_get_backend(const sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_get_backend")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKGraphiteBackend sk_graphite_context_get_backend (sk_graphite_context_t context);

	// int64_t sk_graphite_context_get_current_budgeted_bytes(const sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_get_current_budgeted_bytes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int64 sk_graphite_context_get_current_budgeted_bytes (sk_graphite_context_t context);

	// int64_t sk_graphite_context_get_max_budgeted_bytes(const sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_get_max_budgeted_bytes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int64 sk_graphite_context_get_max_budgeted_bytes (sk_graphite_context_t context);

	// int32_t sk_graphite_context_get_max_texture_size(const sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_get_max_texture_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_graphite_context_get_max_texture_size (sk_graphite_context_t context);

	// sk_graphite_insert_status_t sk_graphite_context_insert_recording(sk_graphite_context_t* context, const sk_graphite_insert_recording_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_insert_recording")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKGraphiteInsertStatus sk_graphite_context_insert_recording (sk_graphite_context_t context, SKGraphiteInsertRecordingInfo* info);

	// bool sk_graphite_context_is_device_lost(const sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_is_device_lost")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_graphite_context_is_device_lost (sk_graphite_context_t context);

	// sk_graphite_recorder_t* sk_graphite_context_make_recorder(sk_graphite_context_t* context, int64_t recorderBudgetBytes, sk_graphite_image_provider_t* imageProvider)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_make_recorder")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_recorder_t sk_graphite_context_make_recorder (sk_graphite_context_t context, Int64 recorderBudgetBytes, sk_graphite_image_provider_t imageProvider);

	// void sk_graphite_context_options_init_defaults(sk_graphite_context_options_t* out)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_options_init_defaults")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_context_options_init_defaults (SKGraphiteContextOptions* @out);

	// void sk_graphite_context_perform_deferred_cleanup(sk_graphite_context_t* context, int64_t milliseconds)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_perform_deferred_cleanup")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_context_perform_deferred_cleanup (sk_graphite_context_t context, Int64 milliseconds);

	// void sk_graphite_context_set_max_budgeted_bytes(sk_graphite_context_t* context, int64_t bytes)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_set_max_budgeted_bytes")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_context_set_max_budgeted_bytes (sk_graphite_context_t context, Int64 bytes);

	// bool sk_graphite_context_submit(sk_graphite_context_t* context, const sk_graphite_submit_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_submit")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_graphite_context_submit (sk_graphite_context_t context, SKGraphiteSubmitInfo* info);

	// bool sk_graphite_context_supports_protected_content(const sk_graphite_context_t* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_supports_protected_content")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_graphite_context_supports_protected_content (sk_graphite_context_t context);

	// sk_image_t* sk_graphite_image_make_texture(sk_graphite_recorder_t* recorder, const sk_image_t* image, bool mipmapped)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_image_make_texture")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_graphite_image_make_texture (sk_graphite_recorder_t recorder, sk_image_t image, [MarshalAs (UnmanagedType.I1)] bool mipmapped);

	// void sk_graphite_image_provider_delete(sk_graphite_image_provider_t* provider)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_image_provider_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_image_provider_delete (sk_graphite_image_provider_t provider);

	// sk_graphite_image_provider_t* sk_graphite_image_provider_new(sk_graphite_image_provider_proc proc, void* userData)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_image_provider_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_image_provider_t sk_graphite_image_provider_new (void* proc, void* userData);

	// sk_image_t* sk_graphite_image_wrap_texture(sk_graphite_recorder_t* recorder, const sk_graphite_backend_texture_t* backendTexture, sk_colortype_t colorType, sk_alphatype_t alphaType, sk_colorspace_t* colorSpace, sk_graphite_release_proc releaseProc, void* releaseContext)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_image_wrap_texture")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_image_t sk_graphite_image_wrap_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, SKColorTypeNative colorType, SKAlphaType alphaType, sk_colorspace_t colorSpace, void* releaseProc, void* releaseContext);

	// sk_graphite_backend_texture_t* sk_graphite_recorder_create_backend_texture(sk_graphite_recorder_t* recorder, int32_t width, int32_t height, const sk_graphite_texture_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_create_backend_texture")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_backend_texture_t sk_graphite_recorder_create_backend_texture (sk_graphite_recorder_t recorder, Int32 width, Int32 height, sk_graphite_texture_info_t info);

	// void sk_graphite_recorder_delete(sk_graphite_recorder_t* recorder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_recorder_delete (sk_graphite_recorder_t recorder);

	// void sk_graphite_recorder_delete_backend_texture(sk_graphite_recorder_t* recorder, const sk_graphite_backend_texture_t* tex)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_delete_backend_texture")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_recorder_delete_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t tex);

	// sk_graphite_backend_t sk_graphite_recorder_get_backend(const sk_graphite_recorder_t* recorder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_get_backend")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKGraphiteBackend sk_graphite_recorder_get_backend (sk_graphite_recorder_t recorder);

	// int32_t sk_graphite_recorder_get_max_texture_size(const sk_graphite_recorder_t* recorder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_get_max_texture_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_graphite_recorder_get_max_texture_size (sk_graphite_recorder_t recorder);

	// sk_graphite_recording_t* sk_graphite_recorder_snap(sk_graphite_recorder_t* recorder)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_snap")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_graphite_recording_t sk_graphite_recorder_snap (sk_graphite_recorder_t recorder);

	// void sk_graphite_recording_delete(sk_graphite_recording_t* recording)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recording_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_recording_delete (sk_graphite_recording_t recording);

	// sk_surface_t* sk_graphite_surface_make_render_target(sk_graphite_recorder_t* recorder, const sk_imageinfo_t* info, bool mipmapped, const sk_surfaceprops_t* props)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_surface_make_render_target")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_surface_t sk_graphite_surface_make_render_target (sk_graphite_recorder_t recorder, SKImageInfoNative* info, [MarshalAs (UnmanagedType.I1)] bool mipmapped, sk_surfaceprops_t props);

	// sk_surface_t* sk_graphite_surface_wrap_backend_texture(sk_graphite_recorder_t* recorder, const sk_graphite_backend_texture_t* backendTexture, sk_colortype_t colorType, sk_colorspace_t* colorSpace, const sk_surfaceprops_t* props, sk_graphite_release_proc releaseProc, void* releaseContext)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_surface_wrap_backend_texture")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_surface_t sk_graphite_surface_wrap_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, SKColorTypeNative colorType, sk_colorspace_t colorSpace, sk_surfaceprops_t props, void* releaseProc, void* releaseContext);

	// void sk_graphite_texture_info_delete(sk_graphite_texture_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_graphite_texture_info_delete (sk_graphite_texture_info_t info);

	// sk_graphite_backend_t sk_graphite_texture_info_get_backend(const sk_graphite_texture_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_get_backend")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial SKGraphiteBackend sk_graphite_texture_info_get_backend (sk_graphite_texture_info_t info);

	// bool sk_graphite_texture_info_get_mipmapped(const sk_graphite_texture_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_get_mipmapped")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_graphite_texture_info_get_mipmapped (sk_graphite_texture_info_t info);

	// int32_t sk_graphite_texture_info_get_sample_count(const sk_graphite_texture_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_get_sample_count")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_graphite_texture_info_get_sample_count (sk_graphite_texture_info_t info);

	// bool sk_graphite_texture_info_is_valid(const sk_graphite_texture_info_t* info)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_is_valid")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_graphite_texture_info_is_valid (sk_graphite_texture_info_t info);

	#endregion

}
