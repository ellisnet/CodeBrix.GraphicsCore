using System;
using CodeBrix.GraphicsCore.Skia.SceneGraph;
using sksg_invalidation_controller_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SceneGraphApi_include_c_sksg_invalidation_controller_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSceneGraphApi
{
	internal virtual void sksg_invalidation_controller_begin (sksg_invalidation_controller_t instance) =>
		throw NativeBackend.NotSupported (nameof (sksg_invalidation_controller_begin));

	internal virtual void sksg_invalidation_controller_delete (sksg_invalidation_controller_t instance) =>
		throw NativeBackend.NotSupported (nameof (sksg_invalidation_controller_delete));

	internal virtual void sksg_invalidation_controller_end (sksg_invalidation_controller_t instance) =>
		throw NativeBackend.NotSupported (nameof (sksg_invalidation_controller_end));

	internal virtual void sksg_invalidation_controller_get_bounds (sksg_invalidation_controller_t instance, GfxRect* bounds) =>
		throw NativeBackend.NotSupported (nameof (sksg_invalidation_controller_get_bounds));

	internal virtual void sksg_invalidation_controller_inval (sksg_invalidation_controller_t instance, GfxRect* rect, GfxMatrix* matrix) =>
		throw NativeBackend.NotSupported (nameof (sksg_invalidation_controller_inval));

	internal virtual sksg_invalidation_controller_t sksg_invalidation_controller_new () =>
		throw NativeBackend.NotSupported (nameof (sksg_invalidation_controller_new));

	internal virtual void sksg_invalidation_controller_reset (sksg_invalidation_controller_t instance) =>
		throw NativeBackend.NotSupported (nameof (sksg_invalidation_controller_reset));
}
