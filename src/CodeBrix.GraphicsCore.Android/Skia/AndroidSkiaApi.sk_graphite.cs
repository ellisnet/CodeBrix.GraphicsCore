using System;
using CodeBrix.GraphicsCore.Android.GpuSharing;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <remarks>
/// SkiaSharp draws with Graphite on Vulkan. A context made from a WebGPU device runs on that device's Vulkan device and
/// shares its textures (GpuSharing/). It says WebGpu when it is asked for its backend, as on the desktop: that is what the
/// application made it from, and what decides which textures it takes.
/// </remarks>
internal sealed unsafe partial class AndroidSkiaApi
{
	private static GraphiteContext GraphiteContext (IntPtr handle) => HandleTable.Get<GraphiteContext> (handle);

	private static GraphiteRecorder GraphiteRecorder (IntPtr handle) => HandleTable.Get<GraphiteRecorder> (handle);

	private static GraphiteBackendTexture GraphiteTexture (IntPtr handle) => HandleTable.Get<GraphiteBackendTexture> (handle);

	private static S.SKGraphiteTextureInfo GraphiteTextureInfo (IntPtr handle) => HandleTable.Get<S.SKGraphiteTextureInfo> (handle);

	/// <summary>What belongs to a surface or an image of a Graphite context; null for every other one.</summary>
	private static GraphiteBelonging GraphiteBelonging (IntPtr handle) => HandleTable.Companion<GraphiteBelonging> (handle);

	private static GfxGpuBackend Backend (GraphiteContext context) =>
		context.Device != null ? GfxGpuBackend.WebGpu : (GfxGpuBackend)context.Skia.Backend;

	// Context

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void sk_graphite_context_options_init_defaults (GfxGpuContextOptions* @out) =>
		throw NotOnAndroid.Operation ();

	// A WebGPU device is used through its Vulkan device, so both are there when SkiaSharp has the Vulkan renderer.
	internal override bool sk_graphite_backend_is_available (GfxGpuBackend backend) =>
		S.SKGraphiteContext.IsBackendAvailable (backend == GfxGpuBackend.WebGpu ? S.SKGraphiteBackend.Vulkan : (S.SKGraphiteBackend)backend);

	internal override void sk_graphite_context_delete (IntPtr context) =>
		HandleTable.Release (context);

	internal override GfxGpuBackend sk_graphite_context_get_backend (IntPtr context) =>
		Backend (GraphiteContext (context));

	internal override bool sk_graphite_context_is_device_lost (IntPtr context) =>
		GraphiteContext (context).IsDeviceLost;

	internal override int sk_graphite_context_get_max_texture_size (IntPtr context) =>
		GraphiteContext (context).Skia.MaxTextureSize;

	internal override bool sk_graphite_context_supports_protected_content (IntPtr context) =>
		GraphiteContext (context).Skia.SupportsProtectedContent;

	internal override long sk_graphite_context_get_current_budgeted_bytes (IntPtr context) =>
		GraphiteContext (context).Skia.CurrentBudgetedBytes;

	internal override long sk_graphite_context_get_max_budgeted_bytes (IntPtr context) =>
		GraphiteContext (context).Skia.MaxBudgetedBytes;

	internal override void sk_graphite_context_set_max_budgeted_bytes (IntPtr context, long bytes) =>
		GraphiteContext (context).Skia.MaxBudgetedBytes = bytes;

	internal override void sk_graphite_context_free_gpu_resources (IntPtr context) =>
		GraphiteContext (context).Skia.FreeGpuResources ();

	internal override void sk_graphite_context_perform_deferred_cleanup (IntPtr context, long milliseconds) =>
		GraphiteContext (context).Skia.PerformDeferredCleanup (TimeSpan.FromMilliseconds (milliseconds));

	internal override IntPtr sk_graphite_context_make_recorder (IntPtr context, long recorderBudgetBytes, IntPtr imageProvider)
	{
		GraphiteContext owner = GraphiteContext (context);
		GraphiteImageProvider provider = HandleTable.Get<GraphiteImageProvider> (imageProvider);
		GraphiteRecorder recorder = GpuSharing.GraphiteRecorder.Create (owner, () => provider == null
			? owner.Skia.CreateRecorder (recorderBudgetBytes)
			: owner.Skia.CreateRecorder (recorderBudgetBytes, provider.FindOrCreate));
		if (recorder == null) return IntPtr.Zero;

		if (provider != null) provider.Recorder = recorder;
		return HandleTable.Own (recorder);
	}

	internal override GfxGpuInsertStatus sk_graphite_context_insert_recording (IntPtr context, GfxGpuInsertRecordingInfo* info)
	{
		// The desktop library reads a null pointer here.
		GraphiteRecording recording = HandleTable.Get<GraphiteRecording> (info->Recording);
		if (recording == null) return GfxGpuInsertStatus.InvalidRecording;
		if (!GraphiteContext (context).BeginInsert ()) return GfxGpuInsertStatus.AddCommandsFailed;

		S.SKSurface target = Surface (info->TargetSurface);
		S.SKGraphiteInsertStatus status = recording.InsertInto (GraphiteContext (context).Skia, new S.SKGraphiteInsertRecordingInfo {
			TargetSurface = target?.Handle ?? IntPtr.Zero,
			TargetTranslationX = info->TargetTranslationX,
			TargetTranslationY = info->TargetTranslationY,
			TargetClip = new S.SKRectI (info->TargetClip.Left, info->TargetClip.Top, info->TargetClip.Right, info->TargetClip.Bottom),
		});
		GC.KeepAlive (target);
		return (GfxGpuInsertStatus)status;
	}

	internal override bool sk_graphite_context_submit (IntPtr context, GfxGpuSubmitInfo* info) =>
		GraphiteContext (context).Submit (info == null ? default : *(S.SKGraphiteSubmitInfo*)info);

	internal override void sk_graphite_context_check_async_work_completion (IntPtr context) =>
		GraphiteContext (context).CheckAsyncWorkCompletion ();

	internal override void sk_graphite_context_async_rescale_and_read_pixels_surface (IntPtr context, IntPtr surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* callbackContext)
	{
		// The copy goes to the context itself, not into a recording.
		if (GraphiteContext (context).RequestReadPixels (Surface (surface), ImageInfo (dstInfo), *(S.SKRectI*)srcRect, (S.SKImageRescaleGamma)rescaleGamma, (S.SKImageRescaleMode)rescaleMode, PixelsRead (callback, callbackContext)))
			GraphiteBelonging (surface)?.Texture?.MarkLayoutDisturbed ();
	}

	internal override void sk_graphite_context_delete_backend_texture (IntPtr context, IntPtr tex)
	{
		GraphiteBackendTexture texture = GraphiteTexture (tex);
		if (texture.Skia != null) GraphiteContext (context).Skia.DeleteBackendTexture (texture.Skia);
		else DeleteWebGpuTexture (texture);
	}

	// As the desktop library does: it destroys the texture, whoever made it, and takes the caller's reference.
	private static void DeleteWebGpuTexture (GraphiteBackendTexture texture)
	{
		SharedGpuDevice.TextureDestroy (texture.WebGpu);
		SharedGpuDevice.TextureRelease (texture.WebGpu);
	}

	// Recorder and recording

	internal override void sk_graphite_recorder_delete (IntPtr recorder) =>
		HandleTable.Release (recorder);

	internal override GfxGpuBackend sk_graphite_recorder_get_backend (IntPtr recorder) =>
		Backend (GraphiteRecorder (recorder).Context);

	internal override int sk_graphite_recorder_get_max_texture_size (IntPtr recorder) =>
		GraphiteRecorder (recorder).Skia.MaxTextureSize;

	internal override void sk_graphite_recorder_free_gpu_resources (IntPtr recorder) =>
		GraphiteRecorder (recorder).FreeGpuResources ();

	[NotOnAndroid ("SkiaSharp has no function for it. GfxGpuRecorder.FreeGpuResources is there.")]
	internal override void sk_graphite_recorder_perform_deferred_cleanup (IntPtr recorder, long milliseconds) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid ("SkiaSharp has no function for it.")]
	internal override long sk_graphite_recorder_get_current_budgeted_bytes (IntPtr recorder) =>
		throw NotOnAndroid.Operation ();

	internal override IntPtr sk_graphite_recorder_snap (IntPtr recorder) =>
		HandleTable.Own (GraphiteRecorder (recorder).Snap ());

	internal override void sk_graphite_recording_delete (IntPtr recording) =>
		HandleTable.Release (recording);

	internal override IntPtr sk_graphite_recorder_create_backend_texture (IntPtr recorder, int width, int height, IntPtr info)
	{
		S.SKGraphiteBackendTexture texture = GraphiteRecorder (recorder).Skia.CreateBackendTexture (width, height, GraphiteTextureInfo (info));
		return texture == null ? IntPtr.Zero : HandleTable.Own (new GraphiteBackendTexture (texture));
	}

	internal override void sk_graphite_recorder_delete_backend_texture (IntPtr recorder, IntPtr tex)
	{
		GraphiteBackendTexture texture = GraphiteTexture (tex);
		if (texture.Skia != null) GraphiteRecorder (recorder).Skia.DeleteBackendTexture (texture.Skia);
		else DeleteWebGpuTexture (texture);
	}

	internal override IntPtr sk_graphite_image_provider_new (void* proc, void* userData) =>
		HandleTable.Own (new GraphiteImageProvider (proc, userData));

	internal override void sk_graphite_image_provider_delete (IntPtr provider) =>
		HandleTable.Release (provider);

	// Surfaces and images

	internal override IntPtr sk_graphite_surface_make_render_target (IntPtr recorder, GfxImageInfoNative* info, bool mipmapped, IntPtr props)
	{
		GraphiteRecorder owner = GraphiteRecorder (recorder);
		return OwnBelonging (S.SKSurface.Create (owner.Skia, ImageInfo (info), mipmapped, SurfaceProperties (props)), owner, null);
	}

	internal override IntPtr sk_graphite_surface_wrap_backend_texture (IntPtr recorder, IntPtr backendTexture, GfxColorTypeNative colorType, IntPtr colorSpace, IntPtr props, void* releaseProc, void* releaseContext)
	{
		GraphiteRecorder owner = GraphiteRecorder (recorder);
		GraphiteBackendTexture texture = GraphiteTexture (backendTexture);
		S.SKGraphiteReleaseDelegate released = Released (releaseProc, releaseContext);
		if (texture.Skia != null)
			return OwnBelonging (S.SKSurface.Create (owner.Skia, texture.Skia, ColorType (colorType), ColorSpace (colorSpace), SurfaceProperties (props), released), owner, null);

		CheckSharing (owner, "draw into", released);
		SharedTexture shared = SharedGpuDevice.FindToDraw (texture.WebGpu);
		if (shared == null || shared.Device != owner.Context.Device) {
			released?.Invoke ();
			throw new PlatformNotSupportedException (
				"CodeBrix.GraphicsCore: on Android, Skia cannot draw into this WebGPU texture (" + Describe (texture.WebGpu) + "). It can draw into a texture that was "
				+ SharedGpuDevice.SharedTextureRules + ", on the device of the GfxGpuContext. For any other texture, such as that of a WebGPU surface, draw into one like that and copy it with WebGPU.");
		}

		return OwnBelonging (shared.WrapSurface (owner.Context, owner.Skia, ColorType (colorType), ColorSpace (colorSpace), SurfaceProperties (props), released), owner, shared);
	}

	internal override IntPtr sk_graphite_image_wrap_texture (IntPtr recorder, IntPtr backendTexture, GfxColorTypeNative colorType, GfxAlphaType alphaType, IntPtr colorSpace, void* releaseProc, void* releaseContext)
	{
		GraphiteRecorder owner = GraphiteRecorder (recorder);
		GraphiteBackendTexture texture = GraphiteTexture (backendTexture);
		S.SKGraphiteReleaseDelegate released = Released (releaseProc, releaseContext);
		if (texture.Skia != null)
			return OwnBelonging (S.SKImage.FromTexture (owner.Skia, texture.Skia, ColorType (colorType), (S.SKAlphaType)alphaType, ColorSpace (colorSpace), released), owner, null);

		CheckSharing (owner, "sample", released);
		SharedTexture shared = owner.Context.Device.FindToSample (texture.WebGpu, out string problem);
		if (shared != null && shared.Device != owner.Context.Device) problem = "it is on another device than the GfxGpuContext";
		if (problem != null) {
			released?.Invoke ();
			throw new PlatformNotSupportedException (
				"CodeBrix.GraphicsCore: on Android, Skia cannot sample this WebGPU texture (" + Describe (texture.WebGpu) + "): " + problem
				+ ". It can sample a two-dimensional texture with one layer, one mip level, one sample and the usage TextureBinding. Create the texture like that, or copy it with WebGPU into one.");
		}

		return OwnBelonging (shared.WrapImage (owner.Context, owner.Skia, ColorType (colorType), (S.SKAlphaType)alphaType, ColorSpace (colorSpace), released), owner, shared);
	}

	private static void CheckSharing (GraphiteRecorder recorder, string use, S.SKGraphiteReleaseDelegate released)
	{
		if (recorder.Context.Device != null) return;
		released?.Invoke ();
		throw new PlatformNotSupportedException (
			"CodeBrix.GraphicsCore: a GfxGpuContext made with CreateVulkan cannot " + use + " a WebGPU texture. Make the context with GfxGpuContext.CreateWebGpu from the texture's device.");
	}

	private static string Describe (CodeBrix.WebGpu.Native.Texture texture) =>
		CodeBrix.WebGpu.Native.WebGpu.TextureGetWidth (texture) + " x " + CodeBrix.WebGpu.Native.WebGpu.TextureGetHeight (texture)
		+ " x " + CodeBrix.WebGpu.Native.WebGpu.TextureGetDepthOrArrayLayers (texture) + ", " + CodeBrix.WebGpu.Native.WebGpu.TextureGetFormat (texture)
		+ ", " + CodeBrix.WebGpu.Native.WebGpu.TextureGetMipLevelCount (texture) + " mip levels, " + CodeBrix.WebGpu.Native.WebGpu.TextureGetSampleCount (texture)
		+ " samples, usage " + SharedGpuDevice.TextureGetUsage (texture);

	private static S.SKGraphiteReleaseDelegate Released (void* releaseProc, void* releaseContext) =>
		releaseProc == null ? null : new NativeRelease (releaseProc, releaseContext).Invoke;

	internal override IntPtr sk_graphite_image_make_texture (IntPtr recorder, IntPtr image, bool mipmapped)
	{
		GraphiteRecorder owner = GraphiteRecorder (recorder);
		S.SKImage source = Image (image);
		owner.Disturb (GraphiteBelonging (image)?.Texture);

		// An image that is on the GPU already can come back as it is; it then has what belongs to it.
		S.SKGraphiteImageCache cache = new S.SKGraphiteImageCache ();
		IntPtr handle = HandleTable.Own (cache.FindOrCreate (owner.Skia, source, mipmapped));
		if (handle == IntPtr.Zero || GraphiteBelonging (handle) != null) cache.Dispose ();
		else HandleTable.Attach (handle, new GraphiteUpload (owner, cache, source, mipmapped));
		return handle;
	}

	/// <summary>A handle to a surface or an image made just now, with its hold on the context.</summary>
	private static IntPtr OwnBelonging (S.SKObject made, GraphiteRecorder recorder, SharedTexture texture)
	{
		IntPtr handle = HandleTable.Own (made);
		if (handle != IntPtr.Zero) HandleTable.Attach (handle, new GraphiteBelonging (recorder, texture, made is S.SKSurface));
		return handle;
	}

	/// <summary>For an image that a surface made of itself, with one more reference: if the surface is Graphite's, so is the image.</summary>
	private static IntPtr SnapshotOf (IntPtr surface, IntPtr image)
	{
		GraphiteBelonging belonging = GraphiteBelonging (surface);
		if (belonging == null || image == IntPtr.Zero) return image;
		belonging.Recorder.Disturb (belonging.Texture);
		if (GraphiteBelonging (image) == null) HandleTable.Attach (image, new GraphiteBelonging (belonging.Recorder, null));
		return image;
	}

	/// <summary>A surface is drawn on a canvas, which samples its texture.</summary>
	private static void SampledBy (IntPtr canvas, IntPtr surface)
	{
		SharedTexture texture = GraphiteBelonging (surface)?.Texture;
		if (texture == null) return;
		(GraphiteBelonging (HandleTable.Owner (canvas)) ?? GraphiteBelonging (surface)).Recorder.Disturb (texture);
	}

	/// <summary>
	/// A new object for an image whose object the image provider gave to Skia. See <see cref="GraphiteUpload" />.
	/// </summary>
	private static S.SKImage Revive (IntPtr handle)
	{
		S.SKImage image = HandleTable.Companion<GraphiteUpload> (handle)?.Object (null) ?? throw new PlatformNotSupportedException (
			"CodeBrix.GraphicsCore: on Android, an image that an image provider returned to Skia can be used directly only while the image it was uploaded from is alive. Upload it again.");
		HandleTable.Replace (handle, image);
		return image;
	}

	// Backend textures and texture infos

	internal override void sk_graphite_backend_texture_delete (IntPtr tex) =>
		HandleTable.Release (tex);

	internal override bool sk_graphite_backend_texture_is_valid (IntPtr tex) =>
		GraphiteTexture (tex).Skia?.IsValid ?? true;

	internal override GfxGpuBackend sk_graphite_backend_texture_get_backend (IntPtr tex) =>
		GraphiteTexture (tex).Skia is { } texture ? (GfxGpuBackend)texture.Backend : GfxGpuBackend.WebGpu;

	internal override void sk_graphite_backend_texture_get_dimensions (IntPtr tex, int* outWidth, int* outHeight)
	{
		S.SKSizeI size = GraphiteTexture (tex).Dimensions;
		*outWidth = size.Width;
		*outHeight = size.Height;
	}

	internal override void sk_graphite_texture_info_delete (IntPtr info) =>
		HandleTable.Release (info);

	internal override bool sk_graphite_texture_info_is_valid (IntPtr info) =>
		GraphiteTextureInfo (info).IsValid;

	internal override GfxGpuBackend sk_graphite_texture_info_get_backend (IntPtr info) =>
		(GfxGpuBackend)GraphiteTextureInfo (info).Backend;

	internal override int sk_graphite_texture_info_get_sample_count (IntPtr info) =>
		GraphiteTextureInfo (info).SampleCount;

	internal override bool sk_graphite_texture_info_get_mipmapped (IntPtr info) =>
		GraphiteTextureInfo (info).Mipmapped;
}
