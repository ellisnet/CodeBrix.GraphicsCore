using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_stream_managedstream_t = System.IntPtr;
using sk_wstream_managedstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_managedstream.h

	// void sk_managedstream_destroy(sk_stream_managedstream_t* s)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedstream_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_managedstream_destroy (sk_stream_managedstream_t s);

	// sk_stream_managedstream_t* sk_managedstream_new(void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedstream_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_managedstream_t sk_managedstream_new (void* context);

	// void sk_managedstream_set_procs(sk_managedstream_procs_t procs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedstream_set_procs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_managedstream_set_procs (SKManagedStreamDelegates procs);

	// void sk_managedwstream_destroy(sk_wstream_managedstream_t* s)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedwstream_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_managedwstream_destroy (sk_wstream_managedstream_t s);

	// sk_wstream_managedstream_t* sk_managedwstream_new(void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedwstream_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_wstream_managedstream_t sk_managedwstream_new (void* context);

	// void sk_managedwstream_set_procs(sk_managedwstream_procs_t procs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedwstream_set_procs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_managedwstream_set_procs (SKManagedWStreamDelegates procs);

	#endregion

}
