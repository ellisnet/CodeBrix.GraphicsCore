using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_maskfilter_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_maskfilter.h

	// sk_maskfilter_t* sk_maskfilter_new_blur(sk_blurstyle_t, float sigma)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_blur")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_maskfilter_t sk_maskfilter_new_blur (SKBlurStyle param0, Single sigma);

	// sk_maskfilter_t* sk_maskfilter_new_blur_with_flags(sk_blurstyle_t, float sigma, bool respectCTM)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_blur_with_flags")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_maskfilter_t sk_maskfilter_new_blur_with_flags (SKBlurStyle param0, Single sigma, [MarshalAs (UnmanagedType.I1)] bool respectCTM);

	// sk_maskfilter_t* sk_maskfilter_new_clip(uint8_t min, uint8_t max)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_clip")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_maskfilter_t sk_maskfilter_new_clip (Byte min, Byte max);

	// sk_maskfilter_t* sk_maskfilter_new_gamma(float gamma)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_gamma")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_maskfilter_t sk_maskfilter_new_gamma (Single gamma);

	// sk_maskfilter_t* sk_maskfilter_new_shader(sk_shader_t* cshader)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_shader")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_maskfilter_t sk_maskfilter_new_shader (sk_shader_t cshader);

	// sk_maskfilter_t* sk_maskfilter_new_table(const uint8_t[256] table = 256)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_table")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_maskfilter_t sk_maskfilter_new_table (Byte* table);

	// void sk_maskfilter_ref(sk_maskfilter_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_ref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_maskfilter_ref (sk_maskfilter_t param0);

	// void sk_maskfilter_unref(sk_maskfilter_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_maskfilter_unref (sk_maskfilter_t param0);

	#endregion

}
