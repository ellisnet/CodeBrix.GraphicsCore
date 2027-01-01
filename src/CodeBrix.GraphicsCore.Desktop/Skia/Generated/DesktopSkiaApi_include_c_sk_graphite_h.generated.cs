using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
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

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_graphite_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override bool sk_graphite_backend_is_available (GfxGpuBackend backend) =>
		Native.sk_graphite_backend_is_available (backend);

	internal override void sk_graphite_backend_texture_delete (sk_graphite_backend_texture_t tex) =>
		Native.sk_graphite_backend_texture_delete (tex);

	internal override GfxGpuBackend sk_graphite_backend_texture_get_backend (sk_graphite_backend_texture_t tex) =>
		Native.sk_graphite_backend_texture_get_backend (tex);

	internal override void sk_graphite_backend_texture_get_dimensions (sk_graphite_backend_texture_t tex, Int32* outWidth, Int32* outHeight) =>
		Native.sk_graphite_backend_texture_get_dimensions (tex, outWidth, outHeight);

	internal override bool sk_graphite_backend_texture_is_valid (sk_graphite_backend_texture_t tex) =>
		Native.sk_graphite_backend_texture_is_valid (tex);

	internal override void sk_graphite_context_async_rescale_and_read_pixels_surface (sk_graphite_context_t context, sk_surface_t surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* callbackContext) =>
		Native.sk_graphite_context_async_rescale_and_read_pixels_surface (context, surface, dstInfo, srcRect, rescaleGamma, rescaleMode, callback, callbackContext);

	internal override void sk_graphite_context_check_async_work_completion (sk_graphite_context_t context) =>
		Native.sk_graphite_context_check_async_work_completion (context);

	internal override void sk_graphite_context_delete (sk_graphite_context_t context) =>
		Native.sk_graphite_context_delete (context);

	internal override void sk_graphite_context_delete_backend_texture (sk_graphite_context_t context, sk_graphite_backend_texture_t tex) =>
		Native.sk_graphite_context_delete_backend_texture (context, tex);

	internal override void sk_graphite_context_free_gpu_resources (sk_graphite_context_t context) =>
		Native.sk_graphite_context_free_gpu_resources (context);

	internal override GfxGpuBackend sk_graphite_context_get_backend (sk_graphite_context_t context) =>
		Native.sk_graphite_context_get_backend (context);

	internal override Int64 sk_graphite_context_get_current_budgeted_bytes (sk_graphite_context_t context) =>
		Native.sk_graphite_context_get_current_budgeted_bytes (context);

	internal override Int64 sk_graphite_context_get_max_budgeted_bytes (sk_graphite_context_t context) =>
		Native.sk_graphite_context_get_max_budgeted_bytes (context);

	internal override Int32 sk_graphite_context_get_max_texture_size (sk_graphite_context_t context) =>
		Native.sk_graphite_context_get_max_texture_size (context);

	internal override GfxGpuInsertStatus sk_graphite_context_insert_recording (sk_graphite_context_t context, GfxGpuInsertRecordingInfo* info) =>
		Native.sk_graphite_context_insert_recording (context, info);

	internal override bool sk_graphite_context_is_device_lost (sk_graphite_context_t context) =>
		Native.sk_graphite_context_is_device_lost (context);

	internal override sk_graphite_recorder_t sk_graphite_context_make_recorder (sk_graphite_context_t context, Int64 recorderBudgetBytes, sk_graphite_image_provider_t imageProvider) =>
		Native.sk_graphite_context_make_recorder (context, recorderBudgetBytes, imageProvider);

	internal override void sk_graphite_context_options_init_defaults (GfxGpuContextOptions* @out) =>
		Native.sk_graphite_context_options_init_defaults (@out);

	internal override void sk_graphite_context_perform_deferred_cleanup (sk_graphite_context_t context, Int64 milliseconds) =>
		Native.sk_graphite_context_perform_deferred_cleanup (context, milliseconds);

	internal override void sk_graphite_context_set_max_budgeted_bytes (sk_graphite_context_t context, Int64 bytes) =>
		Native.sk_graphite_context_set_max_budgeted_bytes (context, bytes);

	internal override bool sk_graphite_context_submit (sk_graphite_context_t context, GfxGpuSubmitInfo* info) =>
		Native.sk_graphite_context_submit (context, info);

	internal override bool sk_graphite_context_supports_protected_content (sk_graphite_context_t context) =>
		Native.sk_graphite_context_supports_protected_content (context);

	internal override sk_image_t sk_graphite_image_make_texture (sk_graphite_recorder_t recorder, sk_image_t image, bool mipmapped) =>
		Native.sk_graphite_image_make_texture (recorder, image, mipmapped);

	internal override void sk_graphite_image_provider_delete (sk_graphite_image_provider_t provider) =>
		Native.sk_graphite_image_provider_delete (provider);

	internal override sk_graphite_image_provider_t sk_graphite_image_provider_new (void* proc, void* userData) =>
		Native.sk_graphite_image_provider_new (proc, userData);

	internal override sk_image_t sk_graphite_image_wrap_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, GfxColorTypeNative colorType, GfxAlphaType alphaType, sk_colorspace_t colorSpace, void* releaseProc, void* releaseContext) =>
		Native.sk_graphite_image_wrap_texture (recorder, backendTexture, colorType, alphaType, colorSpace, releaseProc, releaseContext);

	internal override sk_graphite_backend_texture_t sk_graphite_recorder_create_backend_texture (sk_graphite_recorder_t recorder, Int32 width, Int32 height, sk_graphite_texture_info_t info) =>
		Native.sk_graphite_recorder_create_backend_texture (recorder, width, height, info);

	internal override void sk_graphite_recorder_delete (sk_graphite_recorder_t recorder) =>
		Native.sk_graphite_recorder_delete (recorder);

	internal override void sk_graphite_recorder_delete_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t tex) =>
		Native.sk_graphite_recorder_delete_backend_texture (recorder, tex);

	internal override void sk_graphite_recorder_free_gpu_resources (sk_graphite_recorder_t recorder) =>
		Native.sk_graphite_recorder_free_gpu_resources (recorder);

	internal override GfxGpuBackend sk_graphite_recorder_get_backend (sk_graphite_recorder_t recorder) =>
		Native.sk_graphite_recorder_get_backend (recorder);

	internal override Int64 sk_graphite_recorder_get_current_budgeted_bytes (sk_graphite_recorder_t recorder) =>
		Native.sk_graphite_recorder_get_current_budgeted_bytes (recorder);

	internal override Int32 sk_graphite_recorder_get_max_texture_size (sk_graphite_recorder_t recorder) =>
		Native.sk_graphite_recorder_get_max_texture_size (recorder);

	internal override void sk_graphite_recorder_perform_deferred_cleanup (sk_graphite_recorder_t recorder, Int64 milliseconds) =>
		Native.sk_graphite_recorder_perform_deferred_cleanup (recorder, milliseconds);

	internal override sk_graphite_recording_t sk_graphite_recorder_snap (sk_graphite_recorder_t recorder) =>
		Native.sk_graphite_recorder_snap (recorder);

	internal override void sk_graphite_recording_delete (sk_graphite_recording_t recording) =>
		Native.sk_graphite_recording_delete (recording);

	internal override sk_surface_t sk_graphite_surface_make_render_target (sk_graphite_recorder_t recorder, GfxImageInfoNative* info, bool mipmapped, sk_surfaceprops_t props) =>
		Native.sk_graphite_surface_make_render_target (recorder, info, mipmapped, props);

	internal override sk_surface_t sk_graphite_surface_wrap_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, GfxColorTypeNative colorType, sk_colorspace_t colorSpace, sk_surfaceprops_t props, void* releaseProc, void* releaseContext) =>
		Native.sk_graphite_surface_wrap_backend_texture (recorder, backendTexture, colorType, colorSpace, props, releaseProc, releaseContext);

	internal override void sk_graphite_texture_info_delete (sk_graphite_texture_info_t info) =>
		Native.sk_graphite_texture_info_delete (info);

	internal override GfxGpuBackend sk_graphite_texture_info_get_backend (sk_graphite_texture_info_t info) =>
		Native.sk_graphite_texture_info_get_backend (info);

	internal override bool sk_graphite_texture_info_get_mipmapped (sk_graphite_texture_info_t info) =>
		Native.sk_graphite_texture_info_get_mipmapped (info);

	internal override Int32 sk_graphite_texture_info_get_sample_count (sk_graphite_texture_info_t info) =>
		Native.sk_graphite_texture_info_get_sample_count (info);

	internal override bool sk_graphite_texture_info_is_valid (sk_graphite_texture_info_t info) =>
		Native.sk_graphite_texture_info_is_valid (info);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_is_available")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_graphite_backend_is_available (GfxGpuBackend backend);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_texture_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_backend_texture_delete (sk_graphite_backend_texture_t tex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_texture_get_backend")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxGpuBackend sk_graphite_backend_texture_get_backend (sk_graphite_backend_texture_t tex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_texture_get_dimensions")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_backend_texture_get_dimensions (sk_graphite_backend_texture_t tex, Int32* outWidth, Int32* outHeight);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_backend_texture_is_valid")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_graphite_backend_texture_is_valid (sk_graphite_backend_texture_t tex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_async_rescale_and_read_pixels_surface")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_context_async_rescale_and_read_pixels_surface (sk_graphite_context_t context, sk_surface_t surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* callbackContext);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_check_async_work_completion")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_context_check_async_work_completion (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_context_delete (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_delete_backend_texture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_context_delete_backend_texture (sk_graphite_context_t context, sk_graphite_backend_texture_t tex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_free_gpu_resources")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_context_free_gpu_resources (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_get_backend")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxGpuBackend sk_graphite_context_get_backend (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_get_current_budgeted_bytes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int64 sk_graphite_context_get_current_budgeted_bytes (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_get_max_budgeted_bytes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int64 sk_graphite_context_get_max_budgeted_bytes (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_get_max_texture_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_graphite_context_get_max_texture_size (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_insert_recording")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxGpuInsertStatus sk_graphite_context_insert_recording (sk_graphite_context_t context, GfxGpuInsertRecordingInfo* info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_is_device_lost")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_graphite_context_is_device_lost (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_make_recorder")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_recorder_t sk_graphite_context_make_recorder (sk_graphite_context_t context, Int64 recorderBudgetBytes, sk_graphite_image_provider_t imageProvider);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_options_init_defaults")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_context_options_init_defaults (GfxGpuContextOptions* @out);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_perform_deferred_cleanup")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_context_perform_deferred_cleanup (sk_graphite_context_t context, Int64 milliseconds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_set_max_budgeted_bytes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_context_set_max_budgeted_bytes (sk_graphite_context_t context, Int64 bytes);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_submit")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_graphite_context_submit (sk_graphite_context_t context, GfxGpuSubmitInfo* info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_context_supports_protected_content")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_graphite_context_supports_protected_content (sk_graphite_context_t context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_image_make_texture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_graphite_image_make_texture (sk_graphite_recorder_t recorder, sk_image_t image, [MarshalAs (UnmanagedType.I1)] bool mipmapped);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_image_provider_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_image_provider_delete (sk_graphite_image_provider_t provider);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_image_provider_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_image_provider_t sk_graphite_image_provider_new (void* proc, void* userData);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_image_wrap_texture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_image_t sk_graphite_image_wrap_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, GfxColorTypeNative colorType, GfxAlphaType alphaType, sk_colorspace_t colorSpace, void* releaseProc, void* releaseContext);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_create_backend_texture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_backend_texture_t sk_graphite_recorder_create_backend_texture (sk_graphite_recorder_t recorder, Int32 width, Int32 height, sk_graphite_texture_info_t info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_recorder_delete (sk_graphite_recorder_t recorder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_delete_backend_texture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_recorder_delete_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t tex);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_free_gpu_resources")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_recorder_free_gpu_resources (sk_graphite_recorder_t recorder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_get_backend")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxGpuBackend sk_graphite_recorder_get_backend (sk_graphite_recorder_t recorder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_get_current_budgeted_bytes")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int64 sk_graphite_recorder_get_current_budgeted_bytes (sk_graphite_recorder_t recorder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_get_max_texture_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_graphite_recorder_get_max_texture_size (sk_graphite_recorder_t recorder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_perform_deferred_cleanup")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_recorder_perform_deferred_cleanup (sk_graphite_recorder_t recorder, Int64 milliseconds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recorder_snap")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_graphite_recording_t sk_graphite_recorder_snap (sk_graphite_recorder_t recorder);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_recording_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_recording_delete (sk_graphite_recording_t recording);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_surface_make_render_target")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_surface_t sk_graphite_surface_make_render_target (sk_graphite_recorder_t recorder, GfxImageInfoNative* info, [MarshalAs (UnmanagedType.I1)] bool mipmapped, sk_surfaceprops_t props);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_surface_wrap_backend_texture")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_surface_t sk_graphite_surface_wrap_backend_texture (sk_graphite_recorder_t recorder, sk_graphite_backend_texture_t backendTexture, GfxColorTypeNative colorType, sk_colorspace_t colorSpace, sk_surfaceprops_t props, void* releaseProc, void* releaseContext);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_graphite_texture_info_delete (sk_graphite_texture_info_t info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_get_backend")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial GfxGpuBackend sk_graphite_texture_info_get_backend (sk_graphite_texture_info_t info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_get_mipmapped")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_graphite_texture_info_get_mipmapped (sk_graphite_texture_info_t info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_get_sample_count")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_graphite_texture_info_get_sample_count (sk_graphite_texture_info_t info);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_graphite_texture_info_is_valid")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_graphite_texture_info_is_valid (sk_graphite_texture_info_t info);
	}
}
