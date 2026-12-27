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
	internal static void sk_managedstream_destroy (sk_stream_managedstream_t s) =>
		Backend.sk_managedstream_destroy (s);

	// sk_stream_managedstream_t* sk_managedstream_new(void* context)
	internal static sk_stream_managedstream_t sk_managedstream_new (void* context) =>
		Backend.sk_managedstream_new (context);

	// void sk_managedstream_set_procs(sk_managedstream_procs_t procs)
	internal static void sk_managedstream_set_procs (GfxManagedStreamDelegates procs) =>
		Backend.sk_managedstream_set_procs (procs);

	// void sk_managedwstream_destroy(sk_wstream_managedstream_t* s)
	internal static void sk_managedwstream_destroy (sk_wstream_managedstream_t s) =>
		Backend.sk_managedwstream_destroy (s);

	// sk_wstream_managedstream_t* sk_managedwstream_new(void* context)
	internal static sk_wstream_managedstream_t sk_managedwstream_new (void* context) =>
		Backend.sk_managedwstream_new (context);

	// void sk_managedwstream_set_procs(sk_managedwstream_procs_t procs)
	internal static void sk_managedwstream_set_procs (GfxManagedWStreamDelegates procs) =>
		Backend.sk_managedwstream_set_procs (procs);

	#endregion

}
