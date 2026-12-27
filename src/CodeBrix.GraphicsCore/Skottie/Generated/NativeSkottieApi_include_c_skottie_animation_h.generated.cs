using System;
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

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkottieApi_include_c_skottie_animation_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkottieApi
{
	internal virtual void skottie_animation_builder_delete (skottie_animation_builder_t instance) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_delete));

	internal virtual void skottie_animation_builder_get_stats (skottie_animation_builder_t instance, AnimationBuilderStats* stats) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_get_stats));

	internal virtual skottie_animation_t skottie_animation_builder_make_from_data (skottie_animation_builder_t instance, void* data, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_make_from_data));

	internal virtual skottie_animation_t skottie_animation_builder_make_from_file (skottie_animation_builder_t instance, void* path) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_make_from_file));

	internal virtual skottie_animation_t skottie_animation_builder_make_from_stream (skottie_animation_builder_t instance, sk_stream_t stream) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_make_from_stream));

	internal virtual skottie_animation_t skottie_animation_builder_make_from_string (skottie_animation_builder_t instance, void* data, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_make_from_string));

	internal virtual skottie_animation_builder_t skottie_animation_builder_new (AnimationBuilderFlags flags) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_new));

	internal virtual void skottie_animation_builder_set_font_manager (skottie_animation_builder_t instance, sk_fontmgr_t fontManager) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_set_font_manager));

	internal virtual void skottie_animation_builder_set_resource_provider (skottie_animation_builder_t instance, skottie_resource_provider_t resourceProvider) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_builder_set_resource_provider));

	internal virtual void skottie_animation_delete (skottie_animation_t instance) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_delete));

	internal virtual Double skottie_animation_get_duration (skottie_animation_t instance) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_get_duration));

	internal virtual Double skottie_animation_get_fps (skottie_animation_t instance) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_get_fps));

	internal virtual Double skottie_animation_get_in_point (skottie_animation_t instance) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_get_in_point));

	internal virtual Double skottie_animation_get_out_point (skottie_animation_t instance) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_get_out_point));

	internal virtual void skottie_animation_get_size (skottie_animation_t instance, GfxSize* size) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_get_size));

	internal virtual void skottie_animation_get_version (skottie_animation_t instance, sk_string_t version) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_get_version));

	internal virtual skottie_animation_t skottie_animation_make_from_data (void* data, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_make_from_data));

	internal virtual skottie_animation_t skottie_animation_make_from_file (String path) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_make_from_file));

	internal virtual skottie_animation_t skottie_animation_make_from_stream (sk_stream_t stream) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_make_from_stream));

	internal virtual skottie_animation_t skottie_animation_make_from_string (String data, int length) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_make_from_string));

	internal virtual void skottie_animation_ref (skottie_animation_t instance) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_ref));

	internal virtual void skottie_animation_render (skottie_animation_t instance, sk_canvas_t canvas, GfxRect* dst) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_render));

	internal virtual void skottie_animation_render_with_flags (skottie_animation_t instance, sk_canvas_t canvas, GfxRect* dst, AnimationRenderFlags flags) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_render_with_flags));

	internal virtual void skottie_animation_seek (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_seek));

	internal virtual void skottie_animation_seek_frame (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_seek_frame));

	internal virtual void skottie_animation_seek_frame_time (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_seek_frame_time));

	internal virtual void skottie_animation_unref (skottie_animation_t instance) =>
		throw NativeBackend.NotSupported (nameof (skottie_animation_unref));
}
