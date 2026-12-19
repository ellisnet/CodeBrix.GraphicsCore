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
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_builder_delete (skottie_animation_builder_t instance);

	// void skottie_animation_builder_get_stats(skottie_animation_builder_t* instance, skottie_animation_builder_stats_t* stats)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_get_stats")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_builder_get_stats (skottie_animation_builder_t instance, AnimationBuilderStats* stats);

	// skottie_animation_t* skottie_animation_builder_make_from_data(skottie_animation_builder_t* instance, const char* data, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_make_from_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_t skottie_animation_builder_make_from_data (skottie_animation_builder_t instance, /* char */ void* data, /* size_t */ IntPtr length);

	// skottie_animation_t* skottie_animation_builder_make_from_file(skottie_animation_builder_t* instance, const char* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_make_from_file")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_t skottie_animation_builder_make_from_file (skottie_animation_builder_t instance, /* char */ void* path);

	// skottie_animation_t* skottie_animation_builder_make_from_stream(skottie_animation_builder_t* instance, sk_stream_t* stream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_make_from_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_t skottie_animation_builder_make_from_stream (skottie_animation_builder_t instance, sk_stream_t stream);

	// skottie_animation_t* skottie_animation_builder_make_from_string(skottie_animation_builder_t* instance, const char* data, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_make_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_t skottie_animation_builder_make_from_string (skottie_animation_builder_t instance, /* char */ void* data, /* size_t */ IntPtr length);

	// skottie_animation_builder_t* skottie_animation_builder_new(skottie_animation_builder_flags_t flags)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_builder_t skottie_animation_builder_new (AnimationBuilderFlags flags);

	// void skottie_animation_builder_set_font_manager(skottie_animation_builder_t* instance, sk_fontmgr_t* fontManager)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_set_font_manager")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_builder_set_font_manager (skottie_animation_builder_t instance, sk_fontmgr_t fontManager);

	// void skottie_animation_builder_set_resource_provider(skottie_animation_builder_t* instance, skottie_resource_provider_t* resourceProvider)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_builder_set_resource_provider")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_builder_set_resource_provider (skottie_animation_builder_t instance, skottie_resource_provider_t resourceProvider);

	// void skottie_animation_delete(skottie_animation_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_delete (skottie_animation_t instance);

	// double skottie_animation_get_duration(skottie_animation_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_duration")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Double skottie_animation_get_duration (skottie_animation_t instance);

	// double skottie_animation_get_fps(skottie_animation_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_fps")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Double skottie_animation_get_fps (skottie_animation_t instance);

	// double skottie_animation_get_in_point(skottie_animation_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_in_point")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Double skottie_animation_get_in_point (skottie_animation_t instance);

	// double skottie_animation_get_out_point(skottie_animation_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_out_point")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Double skottie_animation_get_out_point (skottie_animation_t instance);

	// void skottie_animation_get_size(skottie_animation_t* instance, sk_size_t* size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_size")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_get_size (skottie_animation_t instance, SKSize* size);

	// void skottie_animation_get_version(skottie_animation_t* instance, sk_string_t* version)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_get_version")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_get_version (skottie_animation_t instance, sk_string_t version);

	// skottie_animation_t* skottie_animation_make_from_data(const char* data, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_make_from_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_t skottie_animation_make_from_data (/* char */ void* data, /* size_t */ IntPtr length);

	// skottie_animation_t* skottie_animation_make_from_file(const char* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_make_from_file")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_t skottie_animation_make_from_file ([MarshalAs (UnmanagedType.LPStr)] String path);

	// skottie_animation_t* skottie_animation_make_from_stream(sk_stream_t* stream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_make_from_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_t skottie_animation_make_from_stream (sk_stream_t stream);

	// skottie_animation_t* skottie_animation_make_from_string(const char* data, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_make_from_string")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial skottie_animation_t skottie_animation_make_from_string ([MarshalAs (UnmanagedType.LPStr)] String data, int length);

	// void skottie_animation_ref(skottie_animation_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_ref (skottie_animation_t instance);

	// void skottie_animation_render(skottie_animation_t* instance, sk_canvas_t* canvas, sk_rect_t* dst)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_render")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_render (skottie_animation_t instance, sk_canvas_t canvas, SKRect* dst);

	// void skottie_animation_render_with_flags(skottie_animation_t* instance, sk_canvas_t* canvas, sk_rect_t* dst, skottie_animation_renderflags_t flags)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_render_with_flags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_render_with_flags (skottie_animation_t instance, sk_canvas_t canvas, SKRect* dst, AnimationRenderFlags flags);

	// void skottie_animation_seek(skottie_animation_t* instance, float t, sksg_invalidation_controller_t* ic)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_seek")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_seek (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic);

	// void skottie_animation_seek_frame(skottie_animation_t* instance, float t, sksg_invalidation_controller_t* ic)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_seek_frame")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_seek_frame (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic);

	// void skottie_animation_seek_frame_time(skottie_animation_t* instance, float t, sksg_invalidation_controller_t* ic)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_seek_frame_time")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_seek_frame_time (skottie_animation_t instance, Single t, sksg_invalidation_controller_t ic);

	// void skottie_animation_unref(skottie_animation_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_skottie_animation_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void skottie_animation_unref (skottie_animation_t instance);

	#endregion

}
