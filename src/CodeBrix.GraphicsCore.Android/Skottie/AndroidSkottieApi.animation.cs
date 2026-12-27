using System;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skottie;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkottieApi
{
	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skottie_animation_builder_make_from_file (IntPtr instance, void* path) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skottie_animation_builder_make_from_stream (IntPtr instance, IntPtr stream) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skottie_animation_builder_make_from_string (IntPtr instance, void* data, IntPtr length) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skottie_animation_make_from_file (string path) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skottie_animation_make_from_stream (IntPtr stream) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr skottie_animation_make_from_string (string data, int length) =>
		throw NotOnAndroid.Operation ();

	internal override IntPtr skottie_animation_make_from_data (void* data, IntPtr length)
	{
		using S.SKData json = S.SKData.Create ((IntPtr)data, checked ((int)length));
		return HandleTable.Own (S.Skottie.Animation.Create (json));
	}

	internal override void skottie_animation_ref (IntPtr instance) =>
		HandleTable.AddReference (instance);

	internal override void skottie_animation_unref (IntPtr instance) =>
		HandleTable.Release (instance);

	internal override void skottie_animation_delete (IntPtr instance) =>
		HandleTable.Release (instance);

	internal override void skottie_animation_render (IntPtr instance, IntPtr canvas, GfxRect* dst) =>
		Animation (instance).Render (HandleTable.Get<S.SKCanvas> (canvas), *(S.SKRect*)dst);

	internal override void skottie_animation_render_with_flags (IntPtr instance, IntPtr canvas, GfxRect* dst, AnimationRenderFlags flags) =>
		Animation (instance).Render (HandleTable.Get<S.SKCanvas> (canvas), *(S.SKRect*)dst, (S.Skottie.AnimationRenderFlags)flags);

	internal override void skottie_animation_seek (IntPtr instance, float t, IntPtr ic) =>
		Animation (instance).Seek (t, Controller (ic));

	internal override void skottie_animation_seek_frame (IntPtr instance, float t, IntPtr ic) =>
		Animation (instance).SeekFrame (t, Controller (ic));

	internal override void skottie_animation_seek_frame_time (IntPtr instance, float t, IntPtr ic) =>
		Animation (instance).SeekFrameTime ((double)t, Controller (ic));

	// SkiaSharp cuts the seconds to a TimeSpan, and so does the main library. The conversion back must not lose another tick.
	internal override double skottie_animation_get_duration (IntPtr instance)
	{
		TimeSpan duration = Animation (instance).Duration;
		double seconds = duration.TotalSeconds;
		while (TimeSpan.FromSeconds (seconds) < duration) seconds = Math.BitIncrement (seconds);
		return seconds;
	}

	internal override double skottie_animation_get_fps (IntPtr instance) =>
		Animation (instance).Fps;

	internal override double skottie_animation_get_in_point (IntPtr instance) =>
		Animation (instance).InPoint;

	internal override double skottie_animation_get_out_point (IntPtr instance) =>
		Animation (instance).OutPoint;

	internal override void skottie_animation_get_version (IntPtr instance, IntPtr version) =>
		HandleTable.Get<NativeText> (version).Set (Animation (instance).Version);

	internal override void skottie_animation_get_size (IntPtr instance, GfxSize* size) =>
		*(S.SKSize*)size = Animation (instance).Size;

	internal override IntPtr skottie_animation_builder_new (AnimationBuilderFlags flags) =>
		HandleTable.Own (S.Skottie.Animation.CreateBuilder ((S.Skottie.AnimationBuilderFlags)flags));

	internal override void skottie_animation_builder_delete (IntPtr instance) =>
		HandleTable.Release (instance);

	internal override void skottie_animation_builder_set_font_manager (IntPtr instance, IntPtr fontManager) =>
		Builder (instance).SetFontManager (HandleTable.Get<S.SKFontManager> (fontManager));

	internal override void skottie_animation_builder_set_resource_provider (IntPtr instance, IntPtr resourceProvider) =>
		Builder (instance).SetResourceProvider (HandleTable.Get<S.Resources.ResourceProvider> (resourceProvider));

	internal override void skottie_animation_builder_get_stats (IntPtr instance, AnimationBuilderStats* stats) =>
		*(S.Skottie.AnimationBuilderStats*)stats = Builder (instance).Stats;

	internal override IntPtr skottie_animation_builder_make_from_data (IntPtr instance, void* data, IntPtr length)
	{
		using S.SKData json = S.SKData.Create ((IntPtr)data, checked ((int)length));
		return HandleTable.Own (Builder (instance).Build (json));
	}

	private static S.Skottie.Animation Animation (IntPtr handle) => HandleTable.Get<S.Skottie.Animation> (handle);

	private static S.Skottie.AnimationBuilder Builder (IntPtr handle) => HandleTable.Get<S.Skottie.AnimationBuilder> (handle);

	private static S.SceneGraph.InvalidationController Controller (IntPtr handle) => HandleTable.Get<S.SceneGraph.InvalidationController> (handle);
}
