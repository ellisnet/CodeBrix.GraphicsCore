using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_manageddrawable_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_xamarin_sk_manageddrawable_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override sk_manageddrawable_t sk_manageddrawable_new (void* context) =>
		Native.sk_manageddrawable_new (context);

	internal override void sk_manageddrawable_set_procs (GfxManagedDrawableDelegates procs) =>
		Native.sk_manageddrawable_set_procs (procs);

	internal override void sk_manageddrawable_unref (sk_manageddrawable_t param0) =>
		Native.sk_manageddrawable_unref (param0);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_manageddrawable_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_manageddrawable_t sk_manageddrawable_new (void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_manageddrawable_set_procs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_manageddrawable_set_procs (GfxManagedDrawableDelegates procs);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_manageddrawable_unref")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_manageddrawable_unref (sk_manageddrawable_t param0);
	}
}
