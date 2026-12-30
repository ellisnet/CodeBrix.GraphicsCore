using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_string_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_string.h

	// void sk_string_destructor(const sk_string_t*)
	internal static void sk_string_destructor (sk_string_t param0) =>
		Backend.sk_string_destructor (param0);

	// const char* sk_string_get_c_str(const sk_string_t*)
	internal static void* sk_string_get_c_str (sk_string_t param0) =>
		Backend.sk_string_get_c_str (NativeHandle.Live (param0, "GfxString"));

	// size_t sk_string_get_size(const sk_string_t*)
	internal static IntPtr sk_string_get_size (sk_string_t param0) =>
		Backend.sk_string_get_size (NativeHandle.Live (param0, "GfxString"));

	// sk_string_t* sk_string_new_empty()
	internal static sk_string_t sk_string_new_empty () =>
		Backend.sk_string_new_empty ();

	// sk_string_t* sk_string_new_with_copy(const char* src, size_t length)
	internal static sk_string_t sk_string_new_with_copy (void* src, IntPtr length) =>
		Backend.sk_string_new_with_copy (src, length);

	#endregion

}
