using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_data_t = System.IntPtr;
using sk_stream_asset_t = System.IntPtr;
using sk_stream_filestream_t = System.IntPtr;
using sk_stream_memorystream_t = System.IntPtr;
using sk_stream_t = System.IntPtr;
using sk_wstream_dynamicmemorystream_t = System.IntPtr;
using sk_wstream_filestream_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe partial class SkiaApi
{
	#region sk_stream.h

	// void sk_dynamicmemorywstream_copy_to(sk_wstream_dynamicmemorystream_t* cstream, void* data)
	internal static void sk_dynamicmemorywstream_copy_to (sk_wstream_dynamicmemorystream_t cstream, void* data) =>
		Backend.sk_dynamicmemorywstream_copy_to (NativeHandle.Live (cstream, "GfxDynamicMemoryWStream"), data);

	// void sk_dynamicmemorywstream_destroy(sk_wstream_dynamicmemorystream_t* cstream)
	internal static void sk_dynamicmemorywstream_destroy (sk_wstream_dynamicmemorystream_t cstream) =>
		Backend.sk_dynamicmemorywstream_destroy (cstream);

	// sk_data_t* sk_dynamicmemorywstream_detach_as_data(sk_wstream_dynamicmemorystream_t* cstream)
	internal static sk_data_t sk_dynamicmemorywstream_detach_as_data (sk_wstream_dynamicmemorystream_t cstream) =>
		Backend.sk_dynamicmemorywstream_detach_as_data (NativeHandle.Live (cstream, "GfxDynamicMemoryWStream"));

	// sk_stream_asset_t* sk_dynamicmemorywstream_detach_as_stream(sk_wstream_dynamicmemorystream_t* cstream)
	internal static sk_stream_asset_t sk_dynamicmemorywstream_detach_as_stream (sk_wstream_dynamicmemorystream_t cstream) =>
		Backend.sk_dynamicmemorywstream_detach_as_stream (NativeHandle.Live (cstream, "GfxDynamicMemoryWStream"));

	// sk_wstream_dynamicmemorystream_t* sk_dynamicmemorywstream_new()
	internal static sk_wstream_dynamicmemorystream_t sk_dynamicmemorywstream_new () =>
		Backend.sk_dynamicmemorywstream_new ();

	// bool sk_dynamicmemorywstream_write_to_stream(sk_wstream_dynamicmemorystream_t* cstream, sk_wstream_t* dst)
	internal static bool sk_dynamicmemorywstream_write_to_stream (sk_wstream_dynamicmemorystream_t cstream, sk_wstream_t dst) =>
		Backend.sk_dynamicmemorywstream_write_to_stream (NativeHandle.Live (cstream, "GfxDynamicMemoryWStream"), NativeHandle.Live (dst, "GfxWStream"));

	// void sk_filestream_destroy(sk_stream_filestream_t* cstream)
	internal static void sk_filestream_destroy (sk_stream_filestream_t cstream) =>
		Backend.sk_filestream_destroy (cstream);

	// bool sk_filestream_is_valid(sk_stream_filestream_t* cstream)
	internal static bool sk_filestream_is_valid (sk_stream_filestream_t cstream) =>
		Backend.sk_filestream_is_valid (NativeHandle.Live (cstream, "GfxFileStream"));

	// sk_stream_filestream_t* sk_filestream_new(const char* path)
	internal static sk_stream_filestream_t sk_filestream_new (void* path) =>
		Backend.sk_filestream_new (path);

	// void sk_filewstream_destroy(sk_wstream_filestream_t* cstream)
	internal static void sk_filewstream_destroy (sk_wstream_filestream_t cstream) =>
		Backend.sk_filewstream_destroy (cstream);

	// bool sk_filewstream_finish(sk_wstream_filestream_t* cstream, bool close)
	internal static bool sk_filewstream_finish (sk_wstream_filestream_t cstream, bool close) =>
		Backend.sk_filewstream_finish (NativeHandle.Live (cstream, "GfxFileWStream"), close);

	// bool sk_filewstream_is_valid(sk_wstream_filestream_t* cstream)
	internal static bool sk_filewstream_is_valid (sk_wstream_filestream_t cstream) =>
		Backend.sk_filewstream_is_valid (NativeHandle.Live (cstream, "GfxFileWStream"));

	// sk_wstream_filestream_t* sk_filewstream_new(const char* path)
	internal static sk_wstream_filestream_t sk_filewstream_new (void* path) =>
		Backend.sk_filewstream_new (path);

	// void sk_memorystream_destroy(sk_stream_memorystream_t* cstream)
	internal static void sk_memorystream_destroy (sk_stream_memorystream_t cstream) =>
		Backend.sk_memorystream_destroy (cstream);

	// sk_stream_memorystream_t* sk_memorystream_new()
	internal static sk_stream_memorystream_t sk_memorystream_new () =>
		Backend.sk_memorystream_new ();

	// sk_stream_memorystream_t* sk_memorystream_new_with_data(const void* data, size_t length, bool copyData)
	internal static sk_stream_memorystream_t sk_memorystream_new_with_data (void* data, IntPtr length, bool copyData) =>
		Backend.sk_memorystream_new_with_data (data, length, copyData);

	// sk_stream_memorystream_t* sk_memorystream_new_with_length(size_t length)
	internal static sk_stream_memorystream_t sk_memorystream_new_with_length (IntPtr length) =>
		Backend.sk_memorystream_new_with_length (length);

	// sk_stream_memorystream_t* sk_memorystream_new_with_skdata(sk_data_t* data)
	internal static sk_stream_memorystream_t sk_memorystream_new_with_skdata (sk_data_t data) =>
		Backend.sk_memorystream_new_with_skdata (data);

	// void sk_memorystream_set_memory(sk_stream_memorystream_t* cmemorystream, const void* data, size_t length, bool copyData)
	internal static void sk_memorystream_set_memory (sk_stream_memorystream_t cmemorystream, void* data, IntPtr length, bool copyData) =>
		Backend.sk_memorystream_set_memory (NativeHandle.Live (cmemorystream, "GfxMemoryStream"), data, length, copyData);

	// void sk_stream_asset_destroy(sk_stream_asset_t* cstream)
	internal static void sk_stream_asset_destroy (sk_stream_asset_t cstream) =>
		Backend.sk_stream_asset_destroy (cstream);

	// void sk_stream_destroy(sk_stream_t* cstream)
	internal static void sk_stream_destroy (sk_stream_t cstream) =>
		Backend.sk_stream_destroy (cstream);

	// sk_stream_t* sk_stream_duplicate(sk_stream_t* cstream)
	internal static sk_stream_t sk_stream_duplicate (sk_stream_t cstream) =>
		Backend.sk_stream_duplicate (NativeHandle.Live (cstream, "GfxStream"));

	// sk_stream_t* sk_stream_fork(sk_stream_t* cstream)
	internal static sk_stream_t sk_stream_fork (sk_stream_t cstream) =>
		Backend.sk_stream_fork (NativeHandle.Live (cstream, "GfxStream"));

	// sk_data_t* sk_stream_get_data(sk_stream_t* cstream)
	internal static sk_data_t sk_stream_get_data (sk_stream_t cstream) =>
		Backend.sk_stream_get_data (NativeHandle.Live (cstream, "GfxStream"));

	// size_t sk_stream_get_length(sk_stream_t* cstream)
	internal static IntPtr sk_stream_get_length (sk_stream_t cstream) =>
		Backend.sk_stream_get_length (NativeHandle.Live (cstream, "GfxStream"));

	// const void* sk_stream_get_memory_base(sk_stream_t* cstream)
	internal static void* sk_stream_get_memory_base (sk_stream_t cstream) =>
		Backend.sk_stream_get_memory_base (NativeHandle.Live (cstream, "GfxStream"));

	// size_t sk_stream_get_position(sk_stream_t* cstream)
	internal static IntPtr sk_stream_get_position (sk_stream_t cstream) =>
		Backend.sk_stream_get_position (NativeHandle.Live (cstream, "GfxStream"));

	// bool sk_stream_has_length(sk_stream_t* cstream)
	internal static bool sk_stream_has_length (sk_stream_t cstream) =>
		Backend.sk_stream_has_length (NativeHandle.Live (cstream, "GfxStream"));

	// bool sk_stream_has_position(sk_stream_t* cstream)
	internal static bool sk_stream_has_position (sk_stream_t cstream) =>
		Backend.sk_stream_has_position (NativeHandle.Live (cstream, "GfxStream"));

	// bool sk_stream_is_at_end(sk_stream_t* cstream)
	internal static bool sk_stream_is_at_end (sk_stream_t cstream) =>
		Backend.sk_stream_is_at_end (NativeHandle.Live (cstream, "GfxStream"));

	// bool sk_stream_move(sk_stream_t* cstream, int32_t offset)
	internal static bool sk_stream_move (sk_stream_t cstream, Int32 offset) =>
		Backend.sk_stream_move (NativeHandle.Live (cstream, "GfxStream"), offset);

	// size_t sk_stream_peek(sk_stream_t* cstream, void* buffer, size_t size)
	internal static IntPtr sk_stream_peek (sk_stream_t cstream, void* buffer, IntPtr size) =>
		Backend.sk_stream_peek (NativeHandle.Live (cstream, "GfxStream"), buffer, size);

	// size_t sk_stream_read(sk_stream_t* cstream, void* buffer, size_t size)
	internal static IntPtr sk_stream_read (sk_stream_t cstream, void* buffer, IntPtr size) =>
		Backend.sk_stream_read (NativeHandle.Live (cstream, "GfxStream"), buffer, size);

	// bool sk_stream_read_bool(sk_stream_t* cstream, bool* buffer)
	internal static bool sk_stream_read_bool (sk_stream_t cstream, Byte* buffer) =>
		Backend.sk_stream_read_bool (NativeHandle.Live (cstream, "GfxStream"), buffer);

	// bool sk_stream_read_s16(sk_stream_t* cstream, int16_t* buffer)
	internal static bool sk_stream_read_s16 (sk_stream_t cstream, Int16* buffer) =>
		Backend.sk_stream_read_s16 (NativeHandle.Live (cstream, "GfxStream"), buffer);

	// bool sk_stream_read_s32(sk_stream_t* cstream, int32_t* buffer)
	internal static bool sk_stream_read_s32 (sk_stream_t cstream, Int32* buffer) =>
		Backend.sk_stream_read_s32 (NativeHandle.Live (cstream, "GfxStream"), buffer);

	// bool sk_stream_read_s8(sk_stream_t* cstream, int8_t* buffer)
	internal static bool sk_stream_read_s8 (sk_stream_t cstream, SByte* buffer) =>
		Backend.sk_stream_read_s8 (NativeHandle.Live (cstream, "GfxStream"), buffer);

	// bool sk_stream_read_u16(sk_stream_t* cstream, uint16_t* buffer)
	internal static bool sk_stream_read_u16 (sk_stream_t cstream, UInt16* buffer) =>
		Backend.sk_stream_read_u16 (NativeHandle.Live (cstream, "GfxStream"), buffer);

	// bool sk_stream_read_u32(sk_stream_t* cstream, uint32_t* buffer)
	internal static bool sk_stream_read_u32 (sk_stream_t cstream, UInt32* buffer) =>
		Backend.sk_stream_read_u32 (NativeHandle.Live (cstream, "GfxStream"), buffer);

	// bool sk_stream_read_u8(sk_stream_t* cstream, uint8_t* buffer)
	internal static bool sk_stream_read_u8 (sk_stream_t cstream, Byte* buffer) =>
		Backend.sk_stream_read_u8 (NativeHandle.Live (cstream, "GfxStream"), buffer);

	// bool sk_stream_rewind(sk_stream_t* cstream)
	internal static bool sk_stream_rewind (sk_stream_t cstream) =>
		Backend.sk_stream_rewind (NativeHandle.Live (cstream, "GfxStream"));

	// bool sk_stream_seek(sk_stream_t* cstream, size_t position)
	internal static bool sk_stream_seek (sk_stream_t cstream, IntPtr position) =>
		Backend.sk_stream_seek (NativeHandle.Live (cstream, "GfxStream"), position);

	// size_t sk_stream_skip(sk_stream_t* cstream, size_t size)
	internal static IntPtr sk_stream_skip (sk_stream_t cstream, IntPtr size) =>
		Backend.sk_stream_skip (NativeHandle.Live (cstream, "GfxStream"), size);

	// size_t sk_wstream_bytes_written(sk_wstream_t* cstream)
	internal static IntPtr sk_wstream_bytes_written (sk_wstream_t cstream) =>
		Backend.sk_wstream_bytes_written (NativeHandle.Live (cstream, "GfxWStream"));

	// void sk_wstream_flush(sk_wstream_t* cstream)
	internal static void sk_wstream_flush (sk_wstream_t cstream) =>
		Backend.sk_wstream_flush (NativeHandle.Live (cstream, "GfxWStream"));

	// int sk_wstream_get_size_of_packed_uint(size_t value)
	internal static Int32 sk_wstream_get_size_of_packed_uint (IntPtr value) =>
		Backend.sk_wstream_get_size_of_packed_uint (value);

	// bool sk_wstream_newline(sk_wstream_t* cstream)
	internal static bool sk_wstream_newline (sk_wstream_t cstream) =>
		Backend.sk_wstream_newline (NativeHandle.Live (cstream, "GfxWStream"));

	// bool sk_wstream_write(sk_wstream_t* cstream, const void* buffer, size_t size)
	internal static bool sk_wstream_write (sk_wstream_t cstream, void* buffer, IntPtr size) =>
		Backend.sk_wstream_write (NativeHandle.Live (cstream, "GfxWStream"), buffer, size);

	// bool sk_wstream_write_16(sk_wstream_t* cstream, uint16_t value)
	internal static bool sk_wstream_write_16 (sk_wstream_t cstream, UInt16 value) =>
		Backend.sk_wstream_write_16 (NativeHandle.Live (cstream, "GfxWStream"), value);

	// bool sk_wstream_write_32(sk_wstream_t* cstream, uint32_t value)
	internal static bool sk_wstream_write_32 (sk_wstream_t cstream, UInt32 value) =>
		Backend.sk_wstream_write_32 (NativeHandle.Live (cstream, "GfxWStream"), value);

	// bool sk_wstream_write_8(sk_wstream_t* cstream, uint8_t value)
	internal static bool sk_wstream_write_8 (sk_wstream_t cstream, Byte value) =>
		Backend.sk_wstream_write_8 (NativeHandle.Live (cstream, "GfxWStream"), value);

	// bool sk_wstream_write_bigdec_as_text(sk_wstream_t* cstream, int64_t value, int minDigits)
	internal static bool sk_wstream_write_bigdec_as_text (sk_wstream_t cstream, Int64 value, Int32 minDigits) =>
		Backend.sk_wstream_write_bigdec_as_text (NativeHandle.Live (cstream, "GfxWStream"), value, minDigits);

	// bool sk_wstream_write_bool(sk_wstream_t* cstream, bool value)
	internal static bool sk_wstream_write_bool (sk_wstream_t cstream, bool value) =>
		Backend.sk_wstream_write_bool (NativeHandle.Live (cstream, "GfxWStream"), value);

	// bool sk_wstream_write_dec_as_text(sk_wstream_t* cstream, int32_t value)
	internal static bool sk_wstream_write_dec_as_text (sk_wstream_t cstream, Int32 value) =>
		Backend.sk_wstream_write_dec_as_text (NativeHandle.Live (cstream, "GfxWStream"), value);

	// bool sk_wstream_write_hex_as_text(sk_wstream_t* cstream, uint32_t value, int minDigits)
	internal static bool sk_wstream_write_hex_as_text (sk_wstream_t cstream, UInt32 value, Int32 minDigits) =>
		Backend.sk_wstream_write_hex_as_text (NativeHandle.Live (cstream, "GfxWStream"), value, minDigits);

	// bool sk_wstream_write_packed_uint(sk_wstream_t* cstream, size_t value)
	internal static bool sk_wstream_write_packed_uint (sk_wstream_t cstream, IntPtr value) =>
		Backend.sk_wstream_write_packed_uint (NativeHandle.Live (cstream, "GfxWStream"), value);

	// bool sk_wstream_write_scalar(sk_wstream_t* cstream, float value)
	internal static bool sk_wstream_write_scalar (sk_wstream_t cstream, Single value) =>
		Backend.sk_wstream_write_scalar (NativeHandle.Live (cstream, "GfxWStream"), value);

	// bool sk_wstream_write_scalar_as_text(sk_wstream_t* cstream, float value)
	internal static bool sk_wstream_write_scalar_as_text (sk_wstream_t cstream, Single value) =>
		Backend.sk_wstream_write_scalar_as_text (NativeHandle.Live (cstream, "GfxWStream"), value);

	// bool sk_wstream_write_stream(sk_wstream_t* cstream, sk_stream_t* input, size_t length)
	internal static bool sk_wstream_write_stream (sk_wstream_t cstream, sk_stream_t input, IntPtr length) =>
		Backend.sk_wstream_write_stream (NativeHandle.Live (cstream, "GfxWStream"), NativeHandle.Live (input, "GfxStream"), length);

	// bool sk_wstream_write_text(sk_wstream_t* cstream, const char* value)
	internal static bool sk_wstream_write_text (sk_wstream_t cstream, String value) =>
		Backend.sk_wstream_write_text (NativeHandle.Live (cstream, "GfxWStream"), value);

	#endregion

}
