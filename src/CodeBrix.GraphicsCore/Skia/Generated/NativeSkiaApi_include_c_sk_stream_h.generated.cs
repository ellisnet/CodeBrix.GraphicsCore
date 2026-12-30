using System;
using sk_data_t = System.IntPtr;
using sk_stream_asset_t = System.IntPtr;
using sk_stream_filestream_t = System.IntPtr;
using sk_stream_memorystream_t = System.IntPtr;
using sk_stream_t = System.IntPtr;
using sk_wstream_dynamicmemorystream_t = System.IntPtr;
using sk_wstream_filestream_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_stream_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual void sk_dynamicmemorywstream_copy_to (sk_wstream_dynamicmemorystream_t cstream, void* data) =>
		throw NativeBackend.NotSupported (nameof (sk_dynamicmemorywstream_copy_to));

	internal virtual void sk_dynamicmemorywstream_destroy (sk_wstream_dynamicmemorystream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_dynamicmemorywstream_destroy));

	internal virtual sk_data_t sk_dynamicmemorywstream_detach_as_data (sk_wstream_dynamicmemorystream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_dynamicmemorywstream_detach_as_data));

	internal virtual sk_stream_asset_t sk_dynamicmemorywstream_detach_as_stream (sk_wstream_dynamicmemorystream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_dynamicmemorywstream_detach_as_stream));

	internal virtual sk_wstream_dynamicmemorystream_t sk_dynamicmemorywstream_new () =>
		throw NativeBackend.NotSupported (nameof (sk_dynamicmemorywstream_new));

	internal virtual bool sk_dynamicmemorywstream_write_to_stream (sk_wstream_dynamicmemorystream_t cstream, sk_wstream_t dst) =>
		throw NativeBackend.NotSupported (nameof (sk_dynamicmemorywstream_write_to_stream));

	internal virtual void sk_filestream_destroy (sk_stream_filestream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_filestream_destroy));

	internal virtual bool sk_filestream_is_valid (sk_stream_filestream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_filestream_is_valid));

	internal virtual sk_stream_filestream_t sk_filestream_new (void* path) =>
		throw NativeBackend.NotSupported (nameof (sk_filestream_new));

	internal virtual void sk_filewstream_destroy (sk_wstream_filestream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_filewstream_destroy));

	internal virtual bool sk_filewstream_finish (sk_wstream_filestream_t cstream, bool close) =>
		throw NativeBackend.NotSupported (nameof (sk_filewstream_finish));

	internal virtual bool sk_filewstream_is_valid (sk_wstream_filestream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_filewstream_is_valid));

	internal virtual sk_wstream_filestream_t sk_filewstream_new (void* path) =>
		throw NativeBackend.NotSupported (nameof (sk_filewstream_new));

	internal virtual void sk_memorystream_destroy (sk_stream_memorystream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_memorystream_destroy));

	internal virtual sk_stream_memorystream_t sk_memorystream_new () =>
		throw NativeBackend.NotSupported (nameof (sk_memorystream_new));

	internal virtual sk_stream_memorystream_t sk_memorystream_new_with_data (void* data, IntPtr length, bool copyData) =>
		throw NativeBackend.NotSupported (nameof (sk_memorystream_new_with_data));

	internal virtual sk_stream_memorystream_t sk_memorystream_new_with_length (IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (sk_memorystream_new_with_length));

	internal virtual sk_stream_memorystream_t sk_memorystream_new_with_skdata (sk_data_t data) =>
		throw NativeBackend.NotSupported (nameof (sk_memorystream_new_with_skdata));

	internal virtual void sk_memorystream_set_memory (sk_stream_memorystream_t cmemorystream, void* data, IntPtr length, bool copyData) =>
		throw NativeBackend.NotSupported (nameof (sk_memorystream_set_memory));

	internal virtual void sk_stream_asset_destroy (sk_stream_asset_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_asset_destroy));

	internal virtual void sk_stream_destroy (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_destroy));

	internal virtual sk_stream_t sk_stream_duplicate (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_duplicate));

	internal virtual sk_stream_t sk_stream_fork (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_fork));

	internal virtual sk_data_t sk_stream_get_data (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_get_data));

	internal virtual IntPtr sk_stream_get_length (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_get_length));

	internal virtual void* sk_stream_get_memory_base (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_get_memory_base));

	internal virtual IntPtr sk_stream_get_position (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_get_position));

	internal virtual bool sk_stream_has_length (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_has_length));

	internal virtual bool sk_stream_has_position (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_has_position));

	internal virtual bool sk_stream_is_at_end (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_is_at_end));

	internal virtual bool sk_stream_move (sk_stream_t cstream, Int32 offset) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_move));

	internal virtual IntPtr sk_stream_peek (sk_stream_t cstream, void* buffer, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_peek));

	internal virtual IntPtr sk_stream_read (sk_stream_t cstream, void* buffer, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_read));

	internal virtual bool sk_stream_read_bool (sk_stream_t cstream, Byte* buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_read_bool));

	internal virtual bool sk_stream_read_s16 (sk_stream_t cstream, Int16* buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_read_s16));

	internal virtual bool sk_stream_read_s32 (sk_stream_t cstream, Int32* buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_read_s32));

	internal virtual bool sk_stream_read_s8 (sk_stream_t cstream, SByte* buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_read_s8));

	internal virtual bool sk_stream_read_u16 (sk_stream_t cstream, UInt16* buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_read_u16));

	internal virtual bool sk_stream_read_u32 (sk_stream_t cstream, UInt32* buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_read_u32));

	internal virtual bool sk_stream_read_u8 (sk_stream_t cstream, Byte* buffer) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_read_u8));

	internal virtual bool sk_stream_rewind (sk_stream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_rewind));

	internal virtual bool sk_stream_seek (sk_stream_t cstream, IntPtr position) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_seek));

	internal virtual IntPtr sk_stream_skip (sk_stream_t cstream, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_stream_skip));

	internal virtual IntPtr sk_wstream_bytes_written (sk_wstream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_bytes_written));

	internal virtual void sk_wstream_flush (sk_wstream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_flush));

	internal virtual Int32 sk_wstream_get_size_of_packed_uint (IntPtr value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_get_size_of_packed_uint));

	internal virtual bool sk_wstream_newline (sk_wstream_t cstream) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_newline));

	internal virtual bool sk_wstream_write (sk_wstream_t cstream, void* buffer, IntPtr size) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write));

	internal virtual bool sk_wstream_write_16 (sk_wstream_t cstream, UInt16 value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_16));

	internal virtual bool sk_wstream_write_32 (sk_wstream_t cstream, UInt32 value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_32));

	internal virtual bool sk_wstream_write_8 (sk_wstream_t cstream, Byte value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_8));

	internal virtual bool sk_wstream_write_bigdec_as_text (sk_wstream_t cstream, Int64 value, Int32 minDigits) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_bigdec_as_text));

	internal virtual bool sk_wstream_write_bool (sk_wstream_t cstream, bool value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_bool));

	internal virtual bool sk_wstream_write_dec_as_text (sk_wstream_t cstream, Int32 value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_dec_as_text));

	internal virtual bool sk_wstream_write_hex_as_text (sk_wstream_t cstream, UInt32 value, Int32 minDigits) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_hex_as_text));

	internal virtual bool sk_wstream_write_packed_uint (sk_wstream_t cstream, IntPtr value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_packed_uint));

	internal virtual bool sk_wstream_write_scalar (sk_wstream_t cstream, Single value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_scalar));

	internal virtual bool sk_wstream_write_scalar_as_text (sk_wstream_t cstream, Single value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_scalar_as_text));

	internal virtual bool sk_wstream_write_stream (sk_wstream_t cstream, sk_stream_t input, IntPtr length) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_stream));

	internal virtual bool sk_wstream_write_text (sk_wstream_t cstream, String value) =>
		throw NativeBackend.NotSupported (nameof (sk_wstream_write_text));
}
