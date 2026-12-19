using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_manageddrawable_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_manageddrawable.h

	// sk_manageddrawable_t* sk_manageddrawable_new(void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_manageddrawable_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_manageddrawable_t sk_manageddrawable_new (void* context);

	// void sk_manageddrawable_set_procs(sk_manageddrawable_procs_t procs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_manageddrawable_set_procs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_manageddrawable_set_procs (SKManagedDrawableDelegates procs);

	// void sk_manageddrawable_unref(sk_manageddrawable_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_manageddrawable_unref")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_manageddrawable_unref (sk_manageddrawable_t param0);

	#endregion

}
