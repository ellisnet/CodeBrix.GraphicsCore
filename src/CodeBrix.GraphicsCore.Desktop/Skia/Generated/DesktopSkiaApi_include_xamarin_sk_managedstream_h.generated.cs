using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_stream_managedstream_t = System.IntPtr;
using sk_wstream_managedstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_xamarin_sk_managedstream_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_managedstream_destroy (sk_stream_managedstream_t s) =>
		Native.sk_managedstream_destroy (s);

	internal override sk_stream_managedstream_t sk_managedstream_new (void* context) =>
		Native.sk_managedstream_new (context);

	internal override void sk_managedstream_set_procs (GfxManagedStreamDelegates procs) =>
		Native.sk_managedstream_set_procs (procs);

	internal override void sk_managedwstream_destroy (sk_wstream_managedstream_t s) =>
		Native.sk_managedwstream_destroy (s);

	internal override sk_wstream_managedstream_t sk_managedwstream_new (void* context) =>
		Native.sk_managedwstream_new (context);

	internal override void sk_managedwstream_set_procs (GfxManagedWStreamDelegates procs) =>
		Native.sk_managedwstream_set_procs (procs);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedstream_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_managedstream_destroy (sk_stream_managedstream_t s);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedstream_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_managedstream_t sk_managedstream_new (void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedstream_set_procs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_managedstream_set_procs (GfxManagedStreamDelegates procs);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedwstream_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_managedwstream_destroy (sk_wstream_managedstream_t s);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedwstream_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_wstream_managedstream_t sk_managedwstream_new (void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedwstream_set_procs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_managedwstream_set_procs (GfxManagedWStreamDelegates procs);
	}
}
