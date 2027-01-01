using System;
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

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphite_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual bool sk_graphite_backend_is_available (GfxGpuBackend backend) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_backend_is_available));

	internal virtual void sk_graphite_backend_texture_delete (sk_graphite_backend_texture_t tex) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_backend_texture_delete));

	internal virtual GfxGpuBackend sk_graphite_backend_texture_get_backend (sk_graphite_backend_texture_t tex) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_backend_texture_get_backend));

	internal virtual void sk_graphite_backend_texture_get_dimensions (sk_graphite_backend_texture_t tex, Int32* outWidth, Int32* outHeight) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_backend_texture_get_dimensions));

	internal virtual bool sk_graphite_backend_texture_is_valid (sk_graphite_backend_texture_t tex) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_backend_texture_is_valid));

	internal virtual void sk_graphite_context_async_rescale_and_read_pixels_surface (sk_graphite_context_t context, sk_surface_t surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* callbackContext) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_async_rescale_and_read_pixels_surface));

	internal virtual void sk_graphite_context_check_async_work_completion (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_check_async_work_completion));

	internal virtual void sk_graphite_context_delete (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_delete));

	internal virtual void sk_graphite_context_delete_backend_texture (sk_graphite_context_t context, sk_graphite_backend_texture_t tex) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_delete_backend_texture));

	internal virtual void sk_graphite_context_free_gpu_resources (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_free_gpu_resources));

	internal virtual GfxGpuBackend sk_graphite_context_get_backend (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_get_backend));

	internal virtual Int64 sk_graphite_context_get_current_budgeted_bytes (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_get_current_budgeted_bytes));

	internal virtual Int64 sk_graphite_context_get_max_budgeted_bytes (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_get_max_budgeted_bytes));

	internal virtual Int32 sk_graphite_context_get_max_texture_size (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_get_max_texture_size));

	internal virtual GfxGpuInsertStatus sk_graphite_context_insert_recording (sk_graphite_context_t context, GfxGpuInsertRecordingInfo* info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_insert_recording));

	internal virtual bool sk_graphite_context_is_device_lost (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_is_device_lost));

	internal virtual sk_graphite_recorder_t sk_graphite_context_make_recorder (sk_graphite_context_t context, Int64 recorderBudgetBytes, sk_graphite_image_provider_t imageProvider) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_make_recorder));

	internal virtual void sk_graphite_context_options_init_defaults (GfxGpuContextOptions* @out) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_options_init_defaults));

	internal virtual void sk_graphite_context_perform_deferred_cleanup (sk_graphite_context_t context, Int64 milliseconds) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_perform_deferred_cleanup));

	internal virtual void sk_graphite_context_set_max_budgeted_bytes (sk_graphite_context_t context, Int64 bytes) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_set_max_budgeted_bytes));

	internal virtual bool sk_graphite_context_submit (sk_graphite_context_t context, GfxGpuSubmitInfo* info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_submit));

	internal virtual bool sk_graphite_context_supports_protected_content (sk_graphite_context_t context) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_context_supports_protected_content));

	internal virtual sk_image_t sk_graphite_image_make_texture (sk_graphite_recorder_t recorder, sk_image_t image, bool mipmapped) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_image_make_texture));

	internal virtual void sk_graphite_image_provider_delete (sk_graphite_image_provider_t provider) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_image_provider_delete));

	internal virtual sk_graphite_image_provider_t sk_graphite_image_provider_new (void* proc, void* userData) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_image_provider_new));

	internal virtual sk_image_t sk_graphite_image_wrap_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, GfxColorTypeNative colorType, GfxAlphaType alphaType, sk_colorspace_t colorSpace, void* releaseProc, void* releaseContext) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_image_wrap_texture));

	internal virtual sk_graphite_backend_texture_t sk_graphite_recorder_create_backend_texture (sk_graphite_recorder_t recorder, Int32 width, Int32 height, sk_graphite_texture_info_t info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_create_backend_texture));

	internal virtual void sk_graphite_recorder_delete (sk_graphite_recorder_t recorder) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_delete));

	internal virtual void sk_graphite_recorder_delete_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t tex) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_delete_backend_texture));

	internal virtual void sk_graphite_recorder_free_gpu_resources (sk_graphite_recorder_t recorder) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_free_gpu_resources));

	internal virtual GfxGpuBackend sk_graphite_recorder_get_backend (sk_graphite_recorder_t recorder) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_get_backend));

	internal virtual Int64 sk_graphite_recorder_get_current_budgeted_bytes (sk_graphite_recorder_t recorder) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_get_current_budgeted_bytes));

	internal virtual Int32 sk_graphite_recorder_get_max_texture_size (sk_graphite_recorder_t recorder) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_get_max_texture_size));

	internal virtual void sk_graphite_recorder_perform_deferred_cleanup (sk_graphite_recorder_t recorder, Int64 milliseconds) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_perform_deferred_cleanup));

	internal virtual sk_graphite_recording_t sk_graphite_recorder_snap (sk_graphite_recorder_t recorder) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recorder_snap));

	internal virtual void sk_graphite_recording_delete (sk_graphite_recording_t recording) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_recording_delete));

	internal virtual sk_surface_t sk_graphite_surface_make_render_target (sk_graphite_recorder_t recorder, GfxImageInfoNative* info, bool mipmapped, sk_surfaceprops_t props) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_surface_make_render_target));

	internal virtual sk_surface_t sk_graphite_surface_wrap_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, GfxColorTypeNative colorType, sk_colorspace_t colorSpace, sk_surfaceprops_t props, void* releaseProc, void* releaseContext) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_surface_wrap_backend_texture));

	internal virtual void sk_graphite_texture_info_delete (sk_graphite_texture_info_t info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_texture_info_delete));

	internal virtual GfxGpuBackend sk_graphite_texture_info_get_backend (sk_graphite_texture_info_t info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_texture_info_get_backend));

	internal virtual bool sk_graphite_texture_info_get_mipmapped (sk_graphite_texture_info_t info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_texture_info_get_mipmapped));

	internal virtual Int32 sk_graphite_texture_info_get_sample_count (sk_graphite_texture_info_t info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_texture_info_get_sample_count));

	internal virtual bool sk_graphite_texture_info_is_valid (sk_graphite_texture_info_t info) =>
		throw NativeBackend.NotSupported (nameof (sk_graphite_texture_info_is_valid));
}
