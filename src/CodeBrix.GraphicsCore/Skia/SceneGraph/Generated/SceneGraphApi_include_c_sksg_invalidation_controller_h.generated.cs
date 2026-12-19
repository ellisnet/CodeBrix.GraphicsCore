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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_begin")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sksg_invalidation_controller_begin (sksg_invalidation_controller_t instance);

	// void sksg_invalidation_controller_delete(sksg_invalidation_controller_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sksg_invalidation_controller_delete (sksg_invalidation_controller_t instance);

	// void sksg_invalidation_controller_end(sksg_invalidation_controller_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_end")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sksg_invalidation_controller_end (sksg_invalidation_controller_t instance);

	// void sksg_invalidation_controller_get_bounds(sksg_invalidation_controller_t* instance, sk_rect_t* bounds)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_get_bounds")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sksg_invalidation_controller_get_bounds (sksg_invalidation_controller_t instance, SKRect* bounds);

	// void sksg_invalidation_controller_inval(sksg_invalidation_controller_t* instance, sk_rect_t* rect, sk_matrix_t* matrix)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_inval")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sksg_invalidation_controller_inval (sksg_invalidation_controller_t instance, SKRect* rect, SKMatrix* matrix);

	// sksg_invalidation_controller_t* sksg_invalidation_controller_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sksg_invalidation_controller_t sksg_invalidation_controller_new ();

	// void sksg_invalidation_controller_reset(sksg_invalidation_controller_t* instance)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sksg_invalidation_controller_reset")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sksg_invalidation_controller_reset (sksg_invalidation_controller_t instance);

	#endregion

}
