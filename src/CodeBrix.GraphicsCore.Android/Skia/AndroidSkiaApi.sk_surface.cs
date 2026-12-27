using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override void sk_surface_async_rescale_and_read_pixels (IntPtr surface, GfxImageInfoNative* dstInfo, GfxRectI* srcRect, GfxImageRescaleGamma rescaleGamma, GfxImageRescaleMode rescaleMode, void* callback, void* context) =>
		Surface (surface).RequestReadPixels (ImageInfo (dstInfo), *(S.SKRectI*)srcRect, (S.SKImageRescaleGamma)rescaleGamma, (S.SKImageRescaleMode)rescaleMode, PixelsRead (callback, context));

	internal override IntPtr sk_surface_new_null (int width, int height) =>
		HandleTable.Own (S.SKSurface.CreateNull (width, height));

	internal override IntPtr sk_surface_new_raster (GfxImageInfoNative* param0, IntPtr rowBytes, IntPtr param2) =>
		HandleTable.Own (S.SKSurface.Create (ImageInfo (param0), Size (rowBytes), SurfaceProperties (param2)));

	internal override IntPtr sk_surface_new_raster_direct (GfxImageInfoNative* param0, void* pixels, IntPtr rowBytes, void* releaseProc, void* context, IntPtr props) =>
		HandleTable.Own (S.SKSurface.Create (ImageInfo (param0), (IntPtr)pixels, Size (rowBytes),
			releaseProc == null ? null : new S.SKSurfaceReleaseDelegate (new NativeRelease (releaseProc, context).Invoke), null, SurfaceProperties (props)));

	internal override IntPtr sk_surface_get_canvas (IntPtr param0) =>
		HandleTable.Lend (Surface (param0).Canvas, param0);

	internal override IntPtr sk_surface_get_props (IntPtr surface) =>
		HandleTable.Lend (Surface (surface).SurfaceProperties, surface);

	internal override void sk_surface_draw (IntPtr surface, IntPtr canvas, float x, float y, IntPtr paint)
	{
		Surface (surface).Draw (Canvas (canvas), x, y, Paint (paint));
		SampledBy (canvas, surface);
	}

	internal override void sk_surface_draw_with_sampling (IntPtr surface, IntPtr canvas, float x, float y, GfxSamplingOptions* sampling, IntPtr paint)
	{
		Surface (surface).Draw (Canvas (canvas), x, y, *(S.SKSamplingOptions*)sampling, Paint (paint));
		SampledBy (canvas, surface);
	}

	internal override IntPtr sk_surface_new_image_snapshot (IntPtr param0) =>
		SnapshotOf (param0, HandleTable.Own (Surface (param0), static surface => surface.Snapshot ()));

	internal override IntPtr sk_surface_new_image_snapshot_with_crop (IntPtr surface, GfxRectI* bounds) =>
		SnapshotOf (surface, HandleTable.Own ((Surface: Surface (surface), Bounds: *(S.SKRectI*)bounds), static of => of.Surface.Snapshot (of.Bounds)));

	internal override bool sk_surface_peek_pixels (IntPtr surface, IntPtr pixmap) =>
		Surface (surface).PeekPixels (Pixmap (pixmap));

	internal override bool sk_surface_read_pixels (IntPtr surface, GfxImageInfoNative* dstInfo, void* dstPixels, IntPtr dstRowBytes, int srcX, int srcY) =>
		Surface (surface).ReadPixels (ImageInfo (dstInfo), (IntPtr)dstPixels, Size (dstRowBytes), srcX, srcY);

	internal override IntPtr sk_surfaceprops_new (uint flags, GfxPixelGeometry geometry) =>
		HandleTable.Own (new S.SKSurfaceProperties (flags, (S.SKPixelGeometry)geometry));

	internal override void sk_surfaceprops_delete (IntPtr props) =>
		HandleTable.Release (props);

	internal override uint sk_surfaceprops_get_flags (IntPtr props) =>
		(uint)SurfaceProperties (props).Flags;

	internal override GfxPixelGeometry sk_surfaceprops_get_pixel_geometry (IntPtr props) =>
		(GfxPixelGeometry)SurfaceProperties (props).PixelGeometry;

	internal override void sk_surface_unref (IntPtr param0) =>
		HandleTable.Release (param0);
}
