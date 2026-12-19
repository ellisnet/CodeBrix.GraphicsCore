using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_linker.h

	// void sk_linker_keep_alive()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_linker_keep_alive")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_linker_keep_alive ();

	#endregion

}
