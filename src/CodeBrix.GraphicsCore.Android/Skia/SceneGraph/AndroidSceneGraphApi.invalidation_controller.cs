using System;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSceneGraphApi
{
	internal override IntPtr sksg_invalidation_controller_new () =>
		HandleTable.Own (new S.SceneGraph.InvalidationController ());

	internal override void sksg_invalidation_controller_delete (IntPtr instance) =>
		HandleTable.Release (instance);

	internal override void sksg_invalidation_controller_begin (IntPtr instance) =>
		Controller (instance).Begin ();

	internal override void sksg_invalidation_controller_end (IntPtr instance) =>
		Controller (instance).End ();

	internal override void sksg_invalidation_controller_reset (IntPtr instance) =>
		Controller (instance).Reset ();

	internal override void sksg_invalidation_controller_inval (IntPtr instance, GfxRect* rect, GfxMatrix* matrix) =>
		Controller (instance).Invalidate (*(S.SKRect*)rect, *(S.SKMatrix*)matrix);

	internal override void sksg_invalidation_controller_get_bounds (IntPtr instance, GfxRect* bounds) =>
		*(S.SKRect*)bounds = Controller (instance).Bounds;

	private static S.SceneGraph.InvalidationController Controller (IntPtr handle) => HandleTable.Get<S.SceneGraph.InvalidationController> (handle);
}
