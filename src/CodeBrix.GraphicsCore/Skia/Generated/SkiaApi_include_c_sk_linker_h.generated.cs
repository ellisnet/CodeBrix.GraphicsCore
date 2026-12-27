using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_linker.h

	// void sk_linker_keep_alive()
	internal static void sk_linker_keep_alive () =>
		Backend.sk_linker_keep_alive ();

	#endregion

}
