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
	internal static bool sk_graphite_backend_is_available (GfxGpuBackend backend) =>
		Backend.sk_graphite_backend_is_available (backend);

	// void sk_graphite_backend_texture_delete(sk_graphite_backend_texture_t* tex)
	internal static void sk_graphite_backend_texture_delete (sk_graphite_backend_texture_t tex) =>
		Backend.sk_graphite_backend_texture_delete (tex);

	// sk_graphite_backend_t sk_graphite_backend_texture_get_backend(const sk_graphite_backend_texture_t* tex)
	internal static GfxGpuBackend sk_graphite_backend_texture_get_backend (sk_graphite_backend_texture_t tex) =>
		Backend.sk_graphite_backend_texture_get_backend (NativeHandle.Live (tex, "GfxGpuBackendTexture"));

	// void sk_graphite_backend_texture_get_dimensions(const sk_graphite_backend_texture_t* tex, int32_t* outWidth, int32_t* outHeight)
	internal static void sk_graphite_backend_texture_get_dimensions (sk_graphite_backend_texture_t tex, Int32* outWidth, Int32* outHeight) =>
		Backend.sk_graphite_backend_texture_get_dimensions (NativeHandle.Live (tex, "GfxGpuBackendTexture"), outWidth, outHeight);

	// bool sk_graphite_backend_texture_is_valid(const sk_graphite_backend_texture_t* tex)
	internal static bool sk_graphite_backend_texture_is_valid (sk_graphite_backend_texture_t tex) =>
		Backend.sk_graphite_backend_texture_is_valid (NativeHandle.Live (tex, "GfxGpuBackendTexture"));

	// void sk_graphite_context_async_rescale_and_read_pixels_surface(sk_graphite_context_t* context, const sk_surface_t* surface, const sk_imageinfo_t* dstInfo, const sk_irect_t* srcRect, sk_image_rescale_gamma_t rescaleGamma, sk_image_rescale_mode_t rescaleMode, sk_image_async_read_pixels_proc callback, void* callbackContext)
	internal static void sk_graphite_context_async_rescale_and_read_pixels_surface (sk_graphite_context_t context, sk_surface_t surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* callbackContext) =>
		Backend.sk_graphite_context_async_rescale_and_read_pixels_surface (NativeHandle.Live (context, "GfxGpuContext"), NativeHandle.Live (surface, "GfxSurface"), dstInfo, srcRect, rescaleGamma, rescaleMode, callback, callbackContext);

	// void sk_graphite_context_check_async_work_completion(sk_graphite_context_t* context)
	internal static void sk_graphite_context_check_async_work_completion (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_check_async_work_completion (NativeHandle.Live (context, "GfxGpuContext"));

	// void sk_graphite_context_delete(sk_graphite_context_t* context)
	internal static void sk_graphite_context_delete (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_delete (context);

	// void sk_graphite_context_delete_backend_texture(sk_graphite_context_t* context, const sk_graphite_backend_texture_t* tex)
	internal static void sk_graphite_context_delete_backend_texture (sk_graphite_context_t context, sk_graphite_backend_texture_t tex) =>
		Backend.sk_graphite_context_delete_backend_texture (NativeHandle.Live (context, "GfxGpuContext"), NativeHandle.Live (tex, "GfxGpuBackendTexture"));

	// void sk_graphite_context_free_gpu_resources(sk_graphite_context_t* context)
	internal static void sk_graphite_context_free_gpu_resources (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_free_gpu_resources (NativeHandle.Live (context, "GfxGpuContext"));

	// sk_graphite_backend_t sk_graphite_context_get_backend(const sk_graphite_context_t* context)
	internal static GfxGpuBackend sk_graphite_context_get_backend (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_get_backend (NativeHandle.Live (context, "GfxGpuContext"));

	// int64_t sk_graphite_context_get_current_budgeted_bytes(const sk_graphite_context_t* context)
	internal static Int64 sk_graphite_context_get_current_budgeted_bytes (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_get_current_budgeted_bytes (NativeHandle.Live (context, "GfxGpuContext"));

	// int64_t sk_graphite_context_get_max_budgeted_bytes(const sk_graphite_context_t* context)
	internal static Int64 sk_graphite_context_get_max_budgeted_bytes (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_get_max_budgeted_bytes (NativeHandle.Live (context, "GfxGpuContext"));

	// int32_t sk_graphite_context_get_max_texture_size(const sk_graphite_context_t* context)
	internal static Int32 sk_graphite_context_get_max_texture_size (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_get_max_texture_size (NativeHandle.Live (context, "GfxGpuContext"));

	// sk_graphite_insert_status_t sk_graphite_context_insert_recording(sk_graphite_context_t* context, const sk_graphite_insert_recording_info_t* info)
	internal static GfxGpuInsertStatus sk_graphite_context_insert_recording (sk_graphite_context_t context, GfxGpuInsertRecordingInfo* info) =>
		Backend.sk_graphite_context_insert_recording (NativeHandle.Live (context, "GfxGpuContext"), info);

	// bool sk_graphite_context_is_device_lost(const sk_graphite_context_t* context)
	internal static bool sk_graphite_context_is_device_lost (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_is_device_lost (NativeHandle.Live (context, "GfxGpuContext"));

	// sk_graphite_recorder_t* sk_graphite_context_make_recorder(sk_graphite_context_t* context, int64_t recorderBudgetBytes, sk_graphite_image_provider_t* imageProvider)
	internal static sk_graphite_recorder_t sk_graphite_context_make_recorder (sk_graphite_context_t context, Int64 recorderBudgetBytes, sk_graphite_image_provider_t imageProvider) =>
		Backend.sk_graphite_context_make_recorder (NativeHandle.Live (context, "GfxGpuContext"), recorderBudgetBytes, imageProvider);

	// void sk_graphite_context_options_init_defaults(sk_graphite_context_options_t* out)
	internal static void sk_graphite_context_options_init_defaults (GfxGpuContextOptions* @out) =>
		Backend.sk_graphite_context_options_init_defaults (@out);

	// void sk_graphite_context_perform_deferred_cleanup(sk_graphite_context_t* context, int64_t milliseconds)
	internal static void sk_graphite_context_perform_deferred_cleanup (sk_graphite_context_t context, Int64 milliseconds) =>
		Backend.sk_graphite_context_perform_deferred_cleanup (NativeHandle.Live (context, "GfxGpuContext"), milliseconds);

	// void sk_graphite_context_set_max_budgeted_bytes(sk_graphite_context_t* context, int64_t bytes)
	internal static void sk_graphite_context_set_max_budgeted_bytes (sk_graphite_context_t context, Int64 bytes) =>
		Backend.sk_graphite_context_set_max_budgeted_bytes (NativeHandle.Live (context, "GfxGpuContext"), bytes);

	// bool sk_graphite_context_submit(sk_graphite_context_t* context, const sk_graphite_submit_info_t* info)
	internal static bool sk_graphite_context_submit (sk_graphite_context_t context, GfxGpuSubmitInfo* info) =>
		Backend.sk_graphite_context_submit (NativeHandle.Live (context, "GfxGpuContext"), info);

	// bool sk_graphite_context_supports_protected_content(const sk_graphite_context_t* context)
	internal static bool sk_graphite_context_supports_protected_content (sk_graphite_context_t context) =>
		Backend.sk_graphite_context_supports_protected_content (NativeHandle.Live (context, "GfxGpuContext"));

	// sk_image_t* sk_graphite_image_make_texture(sk_graphite_recorder_t* recorder, const sk_image_t* image, bool mipmapped)
	internal static sk_image_t sk_graphite_image_make_texture (sk_graphite_recorder_t recorder, sk_image_t image, bool mipmapped) =>
		Backend.sk_graphite_image_make_texture (recorder, image, mipmapped);

	// void sk_graphite_image_provider_delete(sk_graphite_image_provider_t* provider)
	internal static void sk_graphite_image_provider_delete (sk_graphite_image_provider_t provider) =>
		Backend.sk_graphite_image_provider_delete (provider);

	// sk_graphite_image_provider_t* sk_graphite_image_provider_new(sk_graphite_image_provider_proc proc, void* userData)
	internal static sk_graphite_image_provider_t sk_graphite_image_provider_new (void* proc, void* userData) =>
		Backend.sk_graphite_image_provider_new (proc, userData);

	// sk_image_t* sk_graphite_image_wrap_texture(sk_graphite_recorder_t* recorder, const sk_graphite_backend_texture_t* backendTexture, sk_colortype_t colorType, sk_alphatype_t alphaType, sk_colorspace_t* colorSpace, sk_graphite_release_proc releaseProc, void* releaseContext)
	internal static sk_image_t sk_graphite_image_wrap_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, GfxColorTypeNative colorType, GfxAlphaType alphaType, sk_colorspace_t colorSpace, void* releaseProc, void* releaseContext) =>
		Backend.sk_graphite_image_wrap_texture (recorder, NativeHandle.Live (backendTexture, "GfxGpuBackendTexture"), colorType, alphaType, colorSpace, releaseProc, releaseContext);

	// sk_graphite_backend_texture_t* sk_graphite_recorder_create_backend_texture(sk_graphite_recorder_t* recorder, int32_t width, int32_t height, const sk_graphite_texture_info_t* info)
	internal static sk_graphite_backend_texture_t sk_graphite_recorder_create_backend_texture (sk_graphite_recorder_t recorder, Int32 width, Int32 height, sk_graphite_texture_info_t info) =>
		Backend.sk_graphite_recorder_create_backend_texture (NativeHandle.Live (recorder, "GfxGpuRecorder"), width, height, NativeHandle.Live (info, "GfxGpuTextureInfo"));

	// void sk_graphite_recorder_delete(sk_graphite_recorder_t* recorder)
	internal static void sk_graphite_recorder_delete (sk_graphite_recorder_t recorder) =>
		Backend.sk_graphite_recorder_delete (recorder);

	// void sk_graphite_recorder_delete_backend_texture(sk_graphite_recorder_t* recorder, const sk_graphite_backend_texture_t* tex)
	internal static void sk_graphite_recorder_delete_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t tex) =>
		Backend.sk_graphite_recorder_delete_backend_texture (NativeHandle.Live (recorder, "GfxGpuRecorder"), NativeHandle.Live (tex, "GfxGpuBackendTexture"));

	// void sk_graphite_recorder_free_gpu_resources(sk_graphite_recorder_t* recorder)
	internal static void sk_graphite_recorder_free_gpu_resources (sk_graphite_recorder_t recorder) =>
		Backend.sk_graphite_recorder_free_gpu_resources (NativeHandle.Live (recorder, "GfxGpuRecorder"));

	// sk_graphite_backend_t sk_graphite_recorder_get_backend(const sk_graphite_recorder_t* recorder)
	internal static GfxGpuBackend sk_graphite_recorder_get_backend (sk_graphite_recorder_t recorder) =>
		Backend.sk_graphite_recorder_get_backend (NativeHandle.Live (recorder, "GfxGpuRecorder"));

	// int64_t sk_graphite_recorder_get_current_budgeted_bytes(const sk_graphite_recorder_t* recorder)
	internal static Int64 sk_graphite_recorder_get_current_budgeted_bytes (sk_graphite_recorder_t recorder) =>
		Backend.sk_graphite_recorder_get_current_budgeted_bytes (NativeHandle.Live (recorder, "GfxGpuRecorder"));

	// int32_t sk_graphite_recorder_get_max_texture_size(const sk_graphite_recorder_t* recorder)
	internal static Int32 sk_graphite_recorder_get_max_texture_size (sk_graphite_recorder_t recorder) =>
		Backend.sk_graphite_recorder_get_max_texture_size (NativeHandle.Live (recorder, "GfxGpuRecorder"));

	// void sk_graphite_recorder_perform_deferred_cleanup(sk_graphite_recorder_t* recorder, int64_t milliseconds)
	internal static void sk_graphite_recorder_perform_deferred_cleanup (sk_graphite_recorder_t recorder, Int64 milliseconds) =>
		Backend.sk_graphite_recorder_perform_deferred_cleanup (NativeHandle.Live (recorder, "GfxGpuRecorder"), milliseconds);

	// sk_graphite_recording_t* sk_graphite_recorder_snap(sk_graphite_recorder_t* recorder)
	internal static sk_graphite_recording_t sk_graphite_recorder_snap (sk_graphite_recorder_t recorder) =>
		Backend.sk_graphite_recorder_snap (NativeHandle.Live (recorder, "GfxGpuRecorder"));

	// void sk_graphite_recording_delete(sk_graphite_recording_t* recording)
	internal static void sk_graphite_recording_delete (sk_graphite_recording_t recording) =>
		Backend.sk_graphite_recording_delete (recording);

	// sk_surface_t* sk_graphite_surface_make_render_target(sk_graphite_recorder_t* recorder, const sk_imageinfo_t* info, bool mipmapped, const sk_surfaceprops_t* props)
	internal static sk_surface_t sk_graphite_surface_make_render_target (sk_graphite_recorder_t recorder, GfxImageInfoNative* info, bool mipmapped, sk_surfaceprops_t props) =>
		Backend.sk_graphite_surface_make_render_target (recorder, info, mipmapped, props);

	// sk_surface_t* sk_graphite_surface_wrap_backend_texture(sk_graphite_recorder_t* recorder, const sk_graphite_backend_texture_t* backendTexture, sk_colortype_t colorType, sk_colorspace_t* colorSpace, const sk_surfaceprops_t* props, sk_graphite_release_proc releaseProc, void* releaseContext)
	internal static sk_surface_t sk_graphite_surface_wrap_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, GfxColorTypeNative colorType, sk_colorspace_t colorSpace, sk_surfaceprops_t props, void* releaseProc, void* releaseContext) =>
		Backend.sk_graphite_surface_wrap_backend_texture (recorder, NativeHandle.Live (backendTexture, "GfxGpuBackendTexture"), colorType, colorSpace, props, releaseProc, releaseContext);

	// void sk_graphite_texture_info_delete(sk_graphite_texture_info_t* info)
	internal static void sk_graphite_texture_info_delete (sk_graphite_texture_info_t info) =>
		Backend.sk_graphite_texture_info_delete (info);

	// sk_graphite_backend_t sk_graphite_texture_info_get_backend(const sk_graphite_texture_info_t* info)
	internal static GfxGpuBackend sk_graphite_texture_info_get_backend (sk_graphite_texture_info_t info) =>
		Backend.sk_graphite_texture_info_get_backend (NativeHandle.Live (info, "GfxGpuTextureInfo"));

	// bool sk_graphite_texture_info_get_mipmapped(const sk_graphite_texture_info_t* info)
	internal static bool sk_graphite_texture_info_get_mipmapped (sk_graphite_texture_info_t info) =>
		Backend.sk_graphite_texture_info_get_mipmapped (NativeHandle.Live (info, "GfxGpuTextureInfo"));

	// int32_t sk_graphite_texture_info_get_sample_count(const sk_graphite_texture_info_t* info)
	internal static Int32 sk_graphite_texture_info_get_sample_count (sk_graphite_texture_info_t info) =>
		Backend.sk_graphite_texture_info_get_sample_count (NativeHandle.Live (info, "GfxGpuTextureInfo"));

	// bool sk_graphite_texture_info_is_valid(const sk_graphite_texture_info_t* info)
	internal static bool sk_graphite_texture_info_is_valid (sk_graphite_texture_info_t info) =>
		Backend.sk_graphite_texture_info_is_valid (NativeHandle.Live (info, "GfxGpuTextureInfo"));

	#endregion

}
