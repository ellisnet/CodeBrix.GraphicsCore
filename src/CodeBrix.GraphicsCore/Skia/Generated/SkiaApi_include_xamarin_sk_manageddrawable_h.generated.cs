using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_manageddrawable_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_manageddrawable.h

	// sk_manageddrawable_t* sk_manageddrawable_new(void* context)
	internal static sk_manageddrawable_t sk_manageddrawable_new (void* context) =>
		Backend.sk_manageddrawable_new (context);

	// void sk_manageddrawable_set_procs(sk_manageddrawable_procs_t procs)
	internal static void sk_manageddrawable_set_procs (GfxManagedDrawableDelegates procs) =>
		Backend.sk_manageddrawable_set_procs (procs);

	// void sk_manageddrawable_unref(sk_manageddrawable_t*)
	internal static void sk_manageddrawable_unref (sk_manageddrawable_t param0) =>
		Backend.sk_manageddrawable_unref (param0);

	#endregion

}
