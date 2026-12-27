using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.GraphicsCore.Skia.SceneGraph;
using sksg_invalidation_controller_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SceneGraphApi_include_c_sksg_invalidation_controller_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSceneGraphApi
{
	internal override void sksg_invalidation_controller_begin (sksg_invalidation_controller_t instance) =>
		Native.sksg_invalidation_controller_begin (instance);

	internal override void sksg_invalidation_controller_delete (sksg_invalidation_controller_t instance) =>
		Native.sksg_invalidation_controller_delete (instance);

	internal override void sksg_invalidation_controller_end (sksg_invalidation_controller_t instance) =>
		Native.sksg_invalidation_controller_end (instance);

	internal override void sksg_invalidation_controller_get_bounds (sksg_invalidation_controller_t instance, GfxRect* bounds) =>
		Native.sksg_invalidation_controller_get_bounds (instance, bounds);

	internal override void sksg_invalidation_controller_inval (sksg_invalidation_controller_t instance, GfxRect* rect, GfxMatrix* matrix) =>
		Native.sksg_invalidation_controller_inval (instance, rect, matrix);

	internal override sksg_invalidation_controller_t sksg_invalidation_controller_new () =>
		Native.sksg_invalidation_controller_new ();

	internal override void sksg_invalidation_controller_reset (sksg_invalidation_controller_t instance) =>
		Native.sksg_invalidation_controller_reset (instance);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_begin")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sksg_invalidation_controller_begin (sksg_invalidation_controller_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sksg_invalidation_controller_delete (sksg_invalidation_controller_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_end")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sksg_invalidation_controller_end (sksg_invalidation_controller_t instance);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_get_bounds")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sksg_invalidation_controller_get_bounds (sksg_invalidation_controller_t instance, GfxRect* bounds);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_inval")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sksg_invalidation_controller_inval (sksg_invalidation_controller_t instance, GfxRect* rect, GfxMatrix* matrix);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sksg_invalidation_controller_t sksg_invalidation_controller_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_reset")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sksg_invalidation_controller_reset (sksg_invalidation_controller_t instance);
	}
}
