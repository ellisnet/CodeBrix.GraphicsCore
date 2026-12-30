using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_data_t = System.IntPtr;
using sk_stream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_data.h

	// const uint8_t* sk_data_get_bytes(const sk_data_t*)
	internal static Byte* sk_data_get_bytes (sk_data_t param0) =>
		Backend.sk_data_get_bytes (NativeHandle.Live (param0, "GfxData"));

	// const void* sk_data_get_data(const sk_data_t*)
	internal static void* sk_data_get_data (sk_data_t param0) =>
		Backend.sk_data_get_data (NativeHandle.Live (param0, "GfxData"));

	// size_t sk_data_get_size(const sk_data_t*)
	internal static IntPtr sk_data_get_size (sk_data_t param0) =>
		Backend.sk_data_get_size (NativeHandle.Live (param0, "GfxData"));

	// sk_data_t* sk_data_new_empty()
	internal static sk_data_t sk_data_new_empty () =>
		Backend.sk_data_new_empty ();

	// sk_data_t* sk_data_new_from_file(const char* path)
	internal static sk_data_t sk_data_new_from_file (void* path) =>
		Backend.sk_data_new_from_file (path);

	// sk_data_t* sk_data_new_from_stream(sk_stream_t* stream, size_t length)
	internal static sk_data_t sk_data_new_from_stream (sk_stream_t stream, IntPtr length) =>
		Backend.sk_data_new_from_stream (NativeHandle.Live (stream, "GfxStream"), length);

	// sk_data_t* sk_data_new_subset(const sk_data_t* src, size_t offset, size_t length)
	internal static sk_data_t sk_data_new_subset (sk_data_t src, IntPtr offset, IntPtr length) =>
		Backend.sk_data_new_subset (NativeHandle.Live (src, "GfxData"), offset, length);

	// sk_data_t* sk_data_new_uninitialized(size_t size)
	internal static sk_data_t sk_data_new_uninitialized (IntPtr size) =>
		Backend.sk_data_new_uninitialized (size);

	// sk_data_t* sk_data_new_with_copy(const void* src, size_t length)
	internal static sk_data_t sk_data_new_with_copy (void* src, IntPtr length) =>
		Backend.sk_data_new_with_copy (src, length);

	// sk_data_t* sk_data_new_with_proc(const void* ptr, size_t length, sk_data_release_proc proc, void* ctx)
	internal static sk_data_t sk_data_new_with_proc (void* ptr, IntPtr length, void* proc, void* ctx) =>
		Backend.sk_data_new_with_proc (ptr, length, proc, ctx);

	// void sk_data_ref(const sk_data_t*)
	internal static void sk_data_ref (sk_data_t param0) =>
		Backend.sk_data_ref (param0);

	// void sk_data_unref(const sk_data_t*)
	internal static void sk_data_unref (sk_data_t param0) =>
		Backend.sk_data_unref (param0);

	#endregion

}
