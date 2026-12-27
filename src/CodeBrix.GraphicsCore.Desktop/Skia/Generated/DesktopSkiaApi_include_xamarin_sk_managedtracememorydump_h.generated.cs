using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_managedtracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_xamarin_sk_managedtracememorydump_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_managedtracememorydump_delete (sk_managedtracememorydump_t param0) =>
		Native.sk_managedtracememorydump_delete (param0);

	internal override sk_managedtracememorydump_t sk_managedtracememorydump_new (bool detailed, bool dumpWrapped, void* context) =>
		Native.sk_managedtracememorydump_new (detailed, dumpWrapped, context);

	internal override void sk_managedtracememorydump_set_procs (GfxManagedTraceMemoryDumpDelegates procs) =>
		Native.sk_managedtracememorydump_set_procs (procs);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedtracememorydump_delete")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_managedtracememorydump_delete (sk_managedtracememorydump_t param0);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedtracememorydump_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_managedtracememorydump_t sk_managedtracememorydump_new ([MarshalAs (UnmanagedType.I1)] bool detailed, [MarshalAs (UnmanagedType.I1)] bool dumpWrapped, void* context);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedtracememorydump_set_procs")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_managedtracememorydump_set_procs (GfxManagedTraceMemoryDumpDelegates procs);
	}
}
