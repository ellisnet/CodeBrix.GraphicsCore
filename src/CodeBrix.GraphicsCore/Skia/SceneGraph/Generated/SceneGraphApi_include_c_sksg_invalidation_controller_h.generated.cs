using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia.SceneGraph;
using sksg_invalidation_controller_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SceneGraphApi
{
	#region sksg_invalidation_controller.h

	// void sksg_invalidation_controller_begin(sksg_invalidation_controller_t* instance)
	internal static void sksg_invalidation_controller_begin (sksg_invalidation_controller_t instance) =>
		Backend.sksg_invalidation_controller_begin (instance);

	// void sksg_invalidation_controller_delete(sksg_invalidation_controller_t* instance)
	internal static void sksg_invalidation_controller_delete (sksg_invalidation_controller_t instance) =>
		Backend.sksg_invalidation_controller_delete (instance);

	// void sksg_invalidation_controller_end(sksg_invalidation_controller_t* instance)
	internal static void sksg_invalidation_controller_end (sksg_invalidation_controller_t instance) =>
		Backend.sksg_invalidation_controller_end (instance);

	// void sksg_invalidation_controller_get_bounds(sksg_invalidation_controller_t* instance, sk_rect_t* bounds)
	internal static void sksg_invalidation_controller_get_bounds (sksg_invalidation_controller_t instance, GfxRect* bounds) =>
		Backend.sksg_invalidation_controller_get_bounds (NativeHandle.Live (instance, "InvalidationController"), bounds);

	// void sksg_invalidation_controller_inval(sksg_invalidation_controller_t* instance, sk_rect_t* rect, sk_matrix_t* matrix)
	internal static void sksg_invalidation_controller_inval (sksg_invalidation_controller_t instance, GfxRect* rect, GfxMatrix* matrix) =>
		Backend.sksg_invalidation_controller_inval (NativeHandle.Live (instance, "InvalidationController"), rect, matrix);

	// sksg_invalidation_controller_t* sksg_invalidation_controller_new()
	internal static sksg_invalidation_controller_t sksg_invalidation_controller_new () =>
		Backend.sksg_invalidation_controller_new ();

	// void sksg_invalidation_controller_reset(sksg_invalidation_controller_t* instance)
	internal static void sksg_invalidation_controller_reset (sksg_invalidation_controller_t instance) =>
		Backend.sksg_invalidation_controller_reset (NativeHandle.Live (instance, "InvalidationController"));

	#endregion

}
