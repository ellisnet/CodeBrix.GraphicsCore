using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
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

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkottieApi_include_c_skottie_animation_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkottieApi
{
	internal override void skottie_animation_builder_delete (skottie_animation_builder_t instance) =>
		Native.skottie_animation_builder_delete (instance);

	internal override void skottie_animation_builder_get_stats (skottie_animation_builder_t instance, AnimationBuilderStats* stats) =>
		Native.skottie_animation_builder_get_stats (instance, stats);

	internal override skottie_animation_t skottie_animation_builder_make_from_data (skottie_animation_builder_t instance, void* data, IntPtr length) =>
		Native.skottie_animation_builder_make_from_data (instance, data, length);

	internal override skottie_animation_t skottie_animation_builder_make_from_file (skottie_animation_builder_t instance, void* path) =>
		Native.skottie_animation_builder_make_from_file (instance, path);

	internal override skottie_animation_t skottie_animation_builder_make_from_stream (skottie_animation_builder_t instance, sk_stream_t stream) =>
		Native.skottie_animation_builder_make_from_stream (instance, stream);

	internal override skottie_animation_t skottie_animation_builder_make_from_string (skottie_animation_builder_t instance, void* data, IntPtr length) =>
		Native.skottie_animation_builder_make_from_string (instance, data, length);

	internal override skottie_animation_builder_t skottie_animation_builder_new (AnimationBuilderFlags flags) =>
		Native.skottie_animation_builder_new (flags);

	internal override void skottie_animation_builder_set_font_manager (skottie_animation_builder_t instance, sk_fontmgr_t fontManager) =>
		Native.skottie_animation_builder_set_font_manager (instance, fontManager);

	internal override void skottie_animation_builder_set_resource_provider (skottie_animation_builder_t instance, skottie_resource_provider_t resourceProvider) =>
		Native.skottie_animation_builder_set_resource_provider (instance, resourceProvider);

	internal override void skottie_animation_delete (skottie_animation_t instance) =>
		Native.skottie_animation_delete (instance);

	internal override Double skottie_animation_get_duration (skottie_animation_t instance) =>
		Native.skottie_animation_get_duration (instance);

	internal override Double skottie_animation_get_fps (skottie_animation_t instance) =>
		Native.skottie_animation_get_fps (instance);

	internal override Double skottie_animation_get_in_point (skottie_animation_t instance) =>
		Native.skottie_animation_get_in_point (instance);

	internal override Double skottie_animation_get_out_point (skottie_animation_t instance) =>
		Native.skottie_animation_get_out_point (instance);

	internal override void skottie_animation_get_size (skottie_animation_t instance, GfxSize* size) =>
		Native.skottie_animation_get_size (instance, size);

	internal override void skottie_animation_get_version (skottie_animation_t instance, sk_string_t version) =>
		Native.skottie_animation_get_version (instance, version);

	internal override skottie_animation_t skottie_animation_make_from_data (void* data, IntPtr length) =>
		Native.skottie_animation_make_from_data (data, length);

	internal override skottie_animation_t skottie_animation_make_from_file (String path) =>
		Native.skottie_animation_make_from_file (path);

	internal override skottie_animation_t skottie_animation_make_from_stream (sk_stream_t stream) =>
		Native.skottie_animation_make_from_stream (stream);

	internal override skottie_animation_t skottie_animation_make_from_string (String data, int length) =>
		Native.skottie_animation_make_from_string (data, length);

	internal override void skottie_animation_ref (skottie_animation_t instance) =>
		Native.skottie_animation_ref (instance);

	internal override void skottie_animation_render (skottie_animation_t instance, sk_canvas_t canvas, GfxRect* dst) =>
		Native.skottie_animation_render (instance, canvas, dst);

	internal override void skottie_animation_render_with_flags (skottie_animation_t instance, sk_canvas_t canvas, GfxRect* dst, AnimationRenderFlags flags) =>
		Native.skottie_animation_render_with_flags (instance, canvas, dst, flags);

	internal override void skottie_animation_seek (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		Native.skottie_animation_seek (instance, t, ic);

	internal override void skottie_animation_seek_frame (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		Native.skottie_animation_seek_frame (instance, t, ic);

	internal override void skottie_animation_seek_frame_time (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic) =>
		Native.skottie_animation_seek_frame_time (instance, t, ic);

	internal override void skottie_animation_unref (skottie_animation_t instance) =>
		Native.skottie_animation_unref (instance);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_builder_delete (skottie_animation_builder_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_get_stats")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_builder_get_stats (skottie_animation_builder_t instance, AnimationBuilderStats* stats);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_make_from_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_t skottie_animation_builder_make_from_data (skottie_animation_builder_t instance, /* char */ void* data, /* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_make_from_file")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_t skottie_animation_builder_make_from_file (skottie_animation_builder_t instance, /* char */ void* path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_make_from_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_t skottie_animation_builder_make_from_stream (skottie_animation_builder_t instance, sk_stream_t stream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_make_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_t skottie_animation_builder_make_from_string (skottie_animation_builder_t instance, /* char */ void* data, /* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_builder_t skottie_animation_builder_new (AnimationBuilderFlags flags);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_set_font_manager")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_builder_set_font_manager (skottie_animation_builder_t instance, sk_fontmgr_t fontManager);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_set_resource_provider")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_builder_set_resource_provider (skottie_animation_builder_t instance, skottie_resource_provider_t resourceProvider);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_delete (skottie_animation_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_duration")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Double skottie_animation_get_duration (skottie_animation_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_fps")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Double skottie_animation_get_fps (skottie_animation_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_in_point")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Double skottie_animation_get_in_point (skottie_animation_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_out_point")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Double skottie_animation_get_out_point (skottie_animation_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_size")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_get_size (skottie_animation_t instance, GfxSize* size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_version")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_get_version (skottie_animation_t instance, sk_string_t version);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_make_from_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_t skottie_animation_make_from_data (/* char */ void* data, /* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_make_from_file")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_t skottie_animation_make_from_file ([MarshalAs (UnmanagedType.LPUTF8Str)] String path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_make_from_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_t skottie_animation_make_from_stream (sk_stream_t stream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_make_from_string")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial skottie_animation_t skottie_animation_make_from_string ([MarshalAs (UnmanagedType.LPUTF8Str)] String data, int length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_ref (skottie_animation_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_render")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_render (skottie_animation_t instance, sk_canvas_t canvas, GfxRect* dst);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_render_with_flags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_render_with_flags (skottie_animation_t instance, sk_canvas_t canvas, GfxRect* dst, AnimationRenderFlags flags);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_seek")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_seek (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_seek_frame")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_seek_frame (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_seek_frame_time")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_seek_frame_time (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic);

		[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void skottie_animation_unref (skottie_animation_t instance);
	}
}
