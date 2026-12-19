using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_blender_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_blender.h

	// sk_blender_t* sk_blender_new_arithmetic(float k1, float k2, float k3, float k4, bool enforcePremul)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_blender_new_arithmetic")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_blender_t sk_blender_new_arithmetic (Single k1, Single k2, Single k3, Single k4, [MarshalAs (UnmanagedType.I1)] bool enforcePremul);

	// sk_blender_t* sk_blender_new_mode(sk_blendmode_t mode)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_blender_new_mode")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_blender_t sk_blender_new_mode (SKBlendMode mode);

	// void sk_blender_ref(sk_blender_t* blender)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_blender_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_blender_ref (sk_blender_t blender);

	// void sk_blender_unref(sk_blender_t* blender)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_blender_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_blender_unref (sk_blender_t blender);

	#endregion

}
