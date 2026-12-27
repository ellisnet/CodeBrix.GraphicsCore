using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_blender_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_blender_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_blender_t sk_blender_new_arithmetic (Single k1, Single k2, Single k3, Single k4, bool enforcePremul) =>
		Native.sk_blender_new_arithmetic (k1, k2, k3, k4, enforcePremul);

	internal override sk_blender_t sk_blender_new_mode (GfxBlendMode mode) =>
		Native.sk_blender_new_mode (mode);

	internal override void sk_blender_ref (sk_blender_t blender) =>
		Native.sk_blender_ref (blender);

	internal override void sk_blender_unref (sk_blender_t blender) =>
		Native.sk_blender_unref (blender);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_blender_new_arithmetic")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_blender_t sk_blender_new_arithmetic (Single k1, Single k2, Single k3, Single k4, [MarshalAs (UnmanagedType.I1)] bool enforcePremul);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_blender_new_mode")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_blender_t sk_blender_new_mode (GfxBlendMode mode);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_blender_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_blender_ref (sk_blender_t blender);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_blender_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_blender_unref (sk_blender_t blender);
	}
}
