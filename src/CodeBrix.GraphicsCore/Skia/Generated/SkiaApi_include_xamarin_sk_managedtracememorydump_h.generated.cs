using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_managedtracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_managedtracememorydump.h

	// void sk_managedtracememorydump_delete(sk_managedtracememorydump_t*)
	internal static void sk_managedtracememorydump_delete (sk_managedtracememorydump_t param0) =>
		Backend.sk_managedtracememorydump_delete (param0);

	// sk_managedtracememorydump_t* sk_managedtracememorydump_new(bool detailed, bool dumpWrapped, void* context)
	internal static sk_managedtracememorydump_t sk_managedtracememorydump_new (bool detailed, bool dumpWrapped, void* context) =>
		Backend.sk_managedtracememorydump_new (detailed, dumpWrapped, context);

	// void sk_managedtracememorydump_set_procs(sk_managedtracememorydump_procs_t procs)
	internal static void sk_managedtracememorydump_set_procs (GfxManagedTraceMemoryDumpDelegates procs) =>
		Backend.sk_managedtracememorydump_set_procs (procs);

	#endregion

}
