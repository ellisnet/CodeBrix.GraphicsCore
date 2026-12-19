using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_managedtracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_managedtracememorydump.h

	// void sk_managedtracememorydump_delete(sk_managedtracememorydump_t*)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedtracememorydump_delete")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_managedtracememorydump_delete (sk_managedtracememorydump_t param0);

	// sk_managedtracememorydump_t* sk_managedtracememorydump_new(bool detailed, bool dumpWrapped, void* context)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedtracememorydump_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_managedtracememorydump_t sk_managedtracememorydump_new ([MarshalAs (UnmanagedType.I1)] bool detailed, [MarshalAs (UnmanagedType.I1)] bool dumpWrapped, void* context);

	// void sk_managedtracememorydump_set_procs(sk_managedtracememorydump_procs_t procs)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_managedtracememorydump_set_procs")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_managedtracememorydump_set_procs (SKManagedTraceMemoryDumpDelegates procs);

	#endregion

}
