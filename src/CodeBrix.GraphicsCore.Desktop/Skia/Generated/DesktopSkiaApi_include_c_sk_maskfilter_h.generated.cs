using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_maskfilter_t = System.IntPtr;
using sk_shader_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_maskfilter_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_maskfilter_t sk_maskfilter_new_blur (GfxBlurStyle param0, Single sigma) =>
		Native.sk_maskfilter_new_blur (param0, sigma);

	internal override sk_maskfilter_t sk_maskfilter_new_blur_with_flags (GfxBlurStyle param0, Single sigma, bool respectCTM) =>
		Native.sk_maskfilter_new_blur_with_flags (param0, sigma, respectCTM);

	internal override sk_maskfilter_t sk_maskfilter_new_clip (Byte min, Byte max) =>
		Native.sk_maskfilter_new_clip (min, max);

	internal override sk_maskfilter_t sk_maskfilter_new_gamma (Single gamma) =>
		Native.sk_maskfilter_new_gamma (gamma);

	internal override sk_maskfilter_t sk_maskfilter_new_shader (sk_shader_t cshader) =>
		Native.sk_maskfilter_new_shader (cshader);

	internal override sk_maskfilter_t sk_maskfilter_new_table (Byte* table) =>
		Native.sk_maskfilter_new_table (table);

	internal override void sk_maskfilter_ref (sk_maskfilter_t param0) =>
		Native.sk_maskfilter_ref (param0);

	internal override void sk_maskfilter_unref (sk_maskfilter_t param0) =>
		Native.sk_maskfilter_unref (param0);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_blur")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_maskfilter_t sk_maskfilter_new_blur (GfxBlurStyle param0, Single sigma);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_blur_with_flags")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_maskfilter_t sk_maskfilter_new_blur_with_flags (GfxBlurStyle param0, Single sigma, [MarshalAs (UnmanagedType.I1)] bool respectCTM);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_clip")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_maskfilter_t sk_maskfilter_new_clip (Byte min, Byte max);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_gamma")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_maskfilter_t sk_maskfilter_new_gamma (Single gamma);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_shader")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_maskfilter_t sk_maskfilter_new_shader (sk_shader_t cshader);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_new_table")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_maskfilter_t sk_maskfilter_new_table (Byte* table);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_ref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_maskfilter_ref (sk_maskfilter_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_maskfilter_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_maskfilter_unref (sk_maskfilter_t param0);
	}
}
