using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia.Resources;
using CodeBrix.GraphicsCore.Skia.SceneGraph;
using CodeBrix.GraphicsCore.Skottie;
using sk_canvas_t = System.IntPtr;
using sk_fontmgr_t = System.IntPtr;
using sk_stream_t = System.IntPtr;
using sk_string_t = System.IntPtr;
using skottie_animation_builder_t = System.IntPtr;
using skottie_animation_t = System.IntPtr;
using skottie_resource_provider_t = System.IntPtr;
using sksg_invalidation_controller_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkottieApi
{
	#region skottie_animation.h

	// void skottie_animation_builder_delete(skottie_animation_builder_t* instance)
	internal static void skottie_animation_builder_delete (skottie_animation_builder_t instance) =>
		Backend.skottie_animation_builder_delete (instance);

	// void skottie_animation_builder_get_stats(skottie_animation_builder_t* instance, skottie_animation_builder_stats_t* stats)
	internal static void skottie_animation_builder_get_stats (skottie_animation_builder_t instance, AnimationBuilderStats* stats) =>
		Backend.skottie_animation_builder_get_stats (NativeHandle.Live (instance, "AnimationBuilder"), stats);

	// skottie_animation_t* skottie_animation_builder_make_from_data(skottie_animation_builder_t* instance, const char* data, size_t length)
	internal static skottie_animation_t skottie_animation_builder_make_from_data (skottie_animation_builder_t instance, void* data, IntPtr length) =>
		Backend.skottie_animation_builder_make_from_data (NativeHandle.Live (instance, "AnimationBuilder"), data, length);

	// skottie_animation_t* skottie_animation_builder_make_from_file(skottie_animation_builder_t* instance, const char* path)
	internal static skottie_animation_t skottie_animation_builder_make_from_file (skottie_animation_builder_t instance, void* path) =>
		Backend.skottie_animation_builder_make_from_file (NativeHandle.Live (instance, "AnimationBuilder"), path);

	// skottie_animation_t* skottie_animation_builder_make_from_stream(skottie_animation_builder_t* instance, sk_stream_t* stream)
	internal static skottie_animation_t skottie_animation_builder_make_from_stream (skottie_animation_builder_t instance, sk_stream_t stream) =>
		Backend.skottie_animation_builder_make_from_stream (NativeHandle.Live (instance, "AnimationBuilder"), NativeHandle.Live (stream, "GfxStream"));

	// skottie_animation_t* skottie_animation_builder_make_from_string(skottie_animation_builder_t* instance, const char* data, size_t length)
	internal static skottie_animation_t skottie_animation_builder_make_from_string (skottie_animation_builder_t instance, void* data, IntPtr length) =>
		Backend.skottie_animation_builder_make_from_string (NativeHandle.Live (instance, "AnimationBuilder"), data, length);

	// skottie_animation_builder_t* skottie_animation_builder_new(skottie_animation_builder_flags_t flags)
	internal static skottie_animation_builder_t skottie_animation_builder_new (AnimationBuilderFlags flags) =>
		Backend.skottie_animation_builder_new (flags);

	// void skottie_animation_builder_set_font_manager(skottie_animation_builder_t* instance, sk_fontmgr_t* fontManager)
	internal static void skottie_animation_builder_set_font_manager (skottie_animation_builder_t instance, sk_fontmgr_t fontManager) =>
		Backend.skottie_animation_builder_set_font_manager (NativeHandle.Live (instance, "AnimationBuilder"), fontManager);

	// void skottie_animation_builder_set_resource_provider(skottie_animation_builder_t* instance, skottie_resource_provider_t* resourceProvider)
	internal static void skottie_animation_builder_set_resource_provider (skottie_animation_builder_t instance, skottie_resource_provider_t resourceProvider) =>
		Backend.skottie_animation_builder_set_resource_provider (NativeHandle.Live (instance, "AnimationBuilder"), resourceProvider);

	// void skottie_animation_delete(skottie_animation_t* instance)
	internal static void skottie_animation_delete (skottie_animation_t instance) =>
		Backend.skottie_animation_delete (instance);

	// double skottie_animation_get_duration(skottie_animation_t* instance)
	internal static Double skottie_animation_get_duration (skottie_animation_t instance) =>
		Backend.skottie_animation_get_duration (NativeHandle.Live (instance, "Animation"));

	// double skottie_animation_get_fps(skottie_animation_t* instance)
	internal static Double skottie_animation_get_fps (skottie_animation_t instance) =>
		Backend.skottie_animation_get_fps (NativeHandle.Live (instance, "Animation"));

	// double skottie_animation_get_in_point(skottie_animation_t* instance)
	internal static Double skottie_animation_get_in_point (skottie_animation_t instance) =>
		Backend.skottie_animation_get_in_point (NativeHandle.Live (instance, "Animation"));

	// double skottie_animation_get_out_point(skottie_animation_t* instance)
	internal static Double skottie_animation_get_out_point (skottie_animation_t instance) =>
		Backend.skottie_animation_get_out_point (NativeHandle.Live (instance, "Animation"));

	// void skottie_animation_get_size(skottie_animation_t* instance, sk_size_t* size)
	internal static void skottie_animation_get_size (skottie_animation_t instance, GfxSize* size) =>
		Backend.skottie_animation_get_size (NativeHandle.Live (instance, "Animation"), size);

	// void skottie_animation_get_version(skottie_animation_t* instance, sk_string_t* version)
	internal static void skottie_animation_get_version (skottie_animation_t instance, sk_string_t version) =>
		Backend.skottie_animation_get_version (NativeHandle.Live (instance, "Animation"), NativeHandle.Live (version, "GfxString"));

	// skottie_animation_t* skottie_animation_make_from_data(const char* data, size_t length)
	internal static skottie_animation_t skottie_animation_make_from_data (void* data, IntPtr length) =>
		Backend.skottie_animation_make_from_data (data, length);

	// skottie_animation_t* skottie_animation_make_from_file(const char* path)
	internal static skottie_animation_t skottie_animation_make_from_file (String path) =>
		Backend.skottie_animation_make_from_file (path);

	// skottie_animation_t* skottie_animation_make_from_stream(sk_stream_t* stream)
	internal static skottie_animation_t skottie_animation_make_from_stream (sk_stream_t stream) =>
		Backend.skottie_animation_make_from_stream (NativeHandle.Live (stream, "GfxStream"));

	// skottie_animation_t* skottie_animation_make_from_string(const char* data, size_t length)
	internal static skottie_animation_t skottie_animation_make_from_string (String data, int length) =>
		Backend.skottie_animation_make_from_string (data, length);

	// void skottie_animation_ref(skottie_animation_t* instance)
	internal static void skottie_animation_ref (skottie_animation_t instance) =>
		Backend.skottie_animation_ref (instance);

	// void skottie_animation_render(skottie_animation_t* instance, sk_canvas_t* canvas, sk_rect_t* dst)
	internal static void skottie_animation_render (skottie_animation_t instance, sk_canvas_t canvas, GfxRect* dst) =>
		Backend.skottie_animation_render (NativeHandle.Live (instance, "Animation"), NativeHandle.Live (canvas, "GfxCanvas"), dst);

	// void skottie_animation_render_with_flags(skottie_animation_t* instance, sk_canvas_t* canvas, sk_rect_t* dst, skottie_animation_renderflags_t flags)
	internal static void skottie_animation_render_with_flags (skottie_animation_t instance, sk_canvas_t canvas, GfxRect* dst, AnimationRenderFlags flags) =>
		Backend.skottie_animation_render_with_flags (NativeHandle.Live (instance, "Animation"), NativeHandle.Live (canvas, "GfxCanvas"), dst, flags);

	// void skottie_animation_seek(skottie_animation_t* instance, float t, sksg_invalidation_controller_t* ic)
	internal static void skottie_animation_seek (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		Backend.skottie_animation_seek (NativeHandle.Live (instance, "Animation"), t, ic);

	// void skottie_animation_seek_frame(skottie_animation_t* instance, float t, sksg_invalidation_controller_t* ic)
	internal static void skottie_animation_seek_frame (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		Backend.skottie_animation_seek_frame (NativeHandle.Live (instance, "Animation"), t, ic);

	// void skottie_animation_seek_frame_time(skottie_animation_t* instance, float t, sksg_invalidation_controller_t* ic)
	internal static void skottie_animation_seek_frame_time (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		Backend.skottie_animation_seek_frame_time (NativeHandle.Live (instance, "Animation"), t, ic);

	// void skottie_animation_unref(skottie_animation_t* instance)
	internal static void skottie_animation_unref (skottie_animation_t instance) =>
		Backend.skottie_animation_unref (instance);

	#endregion

}
