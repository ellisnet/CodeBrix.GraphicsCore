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
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_copy_to")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_dynamicmemorywstream_copy_to (sk_wstream_dynamicmemorystream_t cstream, void* data);

	// void sk_dynamicmemorywstream_destroy(sk_wstream_dynamicmemorystream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_dynamicmemorywstream_destroy (sk_wstream_dynamicmemorystream_t cstream);

	// sk_data_t* sk_dynamicmemorywstream_detach_as_data(sk_wstream_dynamicmemorystream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_detach_as_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_dynamicmemorywstream_detach_as_data (sk_wstream_dynamicmemorystream_t cstream);

	// sk_stream_asset_t* sk_dynamicmemorywstream_detach_as_stream(sk_wstream_dynamicmemorystream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_detach_as_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_asset_t sk_dynamicmemorywstream_detach_as_stream (sk_wstream_dynamicmemorystream_t cstream);

	// sk_wstream_dynamicmemorystream_t* sk_dynamicmemorywstream_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_wstream_dynamicmemorystream_t sk_dynamicmemorywstream_new ();

	// bool sk_dynamicmemorywstream_write_to_stream(sk_wstream_dynamicmemorystream_t* cstream, sk_wstream_t* dst)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_write_to_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_dynamicmemorywstream_write_to_stream (sk_wstream_dynamicmemorystream_t cstream, sk_wstream_t dst);

	// void sk_filestream_destroy(sk_stream_filestream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filestream_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_filestream_destroy (sk_stream_filestream_t cstream);

	// bool sk_filestream_is_valid(sk_stream_filestream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filestream_is_valid")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_filestream_is_valid (sk_stream_filestream_t cstream);

	// sk_stream_filestream_t* sk_filestream_new(const char* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filestream_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_filestream_t sk_filestream_new (/* char */ void* path);

	// void sk_filewstream_destroy(sk_wstream_filestream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filewstream_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_filewstream_destroy (sk_wstream_filestream_t cstream);

	// bool sk_filewstream_is_valid(sk_wstream_filestream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filewstream_is_valid")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_filewstream_is_valid (sk_wstream_filestream_t cstream);

	// sk_wstream_filestream_t* sk_filewstream_new(const char* path)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filewstream_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_wstream_filestream_t sk_filewstream_new (/* char */ void* path);

	// void sk_memorystream_destroy(sk_stream_memorystream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_memorystream_destroy (sk_stream_memorystream_t cstream);

	// sk_stream_memorystream_t* sk_memorystream_new()
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_new")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_memorystream_t sk_memorystream_new ();

	// sk_stream_memorystream_t* sk_memorystream_new_with_data(const void* data, size_t length, bool copyData)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_new_with_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_memorystream_t sk_memorystream_new_with_data (void* data, /* size_t */ IntPtr length, [MarshalAs (UnmanagedType.I1)] bool copyData);

	// sk_stream_memorystream_t* sk_memorystream_new_with_length(size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_new_with_length")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_memorystream_t sk_memorystream_new_with_length (/* size_t */ IntPtr length);

	// sk_stream_memorystream_t* sk_memorystream_new_with_skdata(sk_data_t* data)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_new_with_skdata")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_memorystream_t sk_memorystream_new_with_skdata (sk_data_t data);

	// void sk_memorystream_set_memory(sk_stream_memorystream_t* cmemorystream, const void* data, size_t length, bool copyData)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_set_memory")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_memorystream_set_memory (sk_stream_memorystream_t cmemorystream, void* data, /* size_t */ IntPtr length, [MarshalAs (UnmanagedType.I1)] bool copyData);

	// void sk_stream_asset_destroy(sk_stream_asset_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_asset_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_stream_asset_destroy (sk_stream_asset_t cstream);

	// void sk_stream_destroy(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_destroy")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_stream_destroy (sk_stream_t cstream);

	// sk_stream_t* sk_stream_duplicate(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_duplicate")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_t sk_stream_duplicate (sk_stream_t cstream);

	// sk_stream_t* sk_stream_fork(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_fork")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_stream_t sk_stream_fork (sk_stream_t cstream);

	// sk_data_t* sk_stream_get_data(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_get_data")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial sk_data_t sk_stream_get_data (sk_stream_t cstream);

	// size_t sk_stream_get_length(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_get_length")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_stream_get_length (sk_stream_t cstream);

	// const void* sk_stream_get_memory_base(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_get_memory_base")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void* sk_stream_get_memory_base (sk_stream_t cstream);

	// size_t sk_stream_get_position(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_get_position")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_stream_get_position (sk_stream_t cstream);

	// bool sk_stream_has_length(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_has_length")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_has_length (sk_stream_t cstream);

	// bool sk_stream_has_position(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_has_position")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_has_position (sk_stream_t cstream);

	// bool sk_stream_is_at_end(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_is_at_end")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_is_at_end (sk_stream_t cstream);

	// bool sk_stream_move(sk_stream_t* cstream, int32_t offset)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_move")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_move (sk_stream_t cstream, Int32 offset);

	// size_t sk_stream_peek(sk_stream_t* cstream, void* buffer, size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_peek")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_stream_peek (sk_stream_t cstream, void* buffer, /* size_t */ IntPtr size);

	// size_t sk_stream_read(sk_stream_t* cstream, void* buffer, size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_stream_read (sk_stream_t cstream, void* buffer, /* size_t */ IntPtr size);

	// bool sk_stream_read_bool(sk_stream_t* cstream, bool* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_bool")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_read_bool (sk_stream_t cstream, Byte* buffer);

	// bool sk_stream_read_s16(sk_stream_t* cstream, int16_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_s16")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_read_s16 (sk_stream_t cstream, Int16* buffer);

	// bool sk_stream_read_s32(sk_stream_t* cstream, int32_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_s32")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_read_s32 (sk_stream_t cstream, Int32* buffer);

	// bool sk_stream_read_s8(sk_stream_t* cstream, int8_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_s8")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_read_s8 (sk_stream_t cstream, SByte* buffer);

	// bool sk_stream_read_u16(sk_stream_t* cstream, uint16_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_u16")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_read_u16 (sk_stream_t cstream, UInt16* buffer);

	// bool sk_stream_read_u32(sk_stream_t* cstream, uint32_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_u32")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_read_u32 (sk_stream_t cstream, UInt32* buffer);

	// bool sk_stream_read_u8(sk_stream_t* cstream, uint8_t* buffer)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_u8")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_read_u8 (sk_stream_t cstream, Byte* buffer);

	// bool sk_stream_rewind(sk_stream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_rewind")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_rewind (sk_stream_t cstream);

	// bool sk_stream_seek(sk_stream_t* cstream, size_t position)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_seek")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_stream_seek (sk_stream_t cstream, /* size_t */ IntPtr position);

	// size_t sk_stream_skip(sk_stream_t* cstream, size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_skip")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_stream_skip (sk_stream_t cstream, /* size_t */ IntPtr size);

	// size_t sk_wstream_bytes_written(sk_wstream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_bytes_written")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial /* size_t */ IntPtr sk_wstream_bytes_written (sk_wstream_t cstream);

	// void sk_wstream_flush(sk_wstream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_flush")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial void sk_wstream_flush (sk_wstream_t cstream);

	// int sk_wstream_get_size_of_packed_uint(size_t value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_get_size_of_packed_uint")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	internal static partial Int32 sk_wstream_get_size_of_packed_uint (/* size_t */ IntPtr value);

	// bool sk_wstream_newline(sk_wstream_t* cstream)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_newline")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_newline (sk_wstream_t cstream);

	// bool sk_wstream_write(sk_wstream_t* cstream, const void* buffer, size_t size)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write (sk_wstream_t cstream, void* buffer, /* size_t */ IntPtr size);

	// bool sk_wstream_write_16(sk_wstream_t* cstream, uint16_t value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_16")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_16 (sk_wstream_t cstream, UInt16 value);

	// bool sk_wstream_write_32(sk_wstream_t* cstream, uint32_t value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_32")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_32 (sk_wstream_t cstream, UInt32 value);

	// bool sk_wstream_write_8(sk_wstream_t* cstream, uint8_t value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_8")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_8 (sk_wstream_t cstream, Byte value);

	// bool sk_wstream_write_bigdec_as_text(sk_wstream_t* cstream, int64_t value, int minDigits)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_bigdec_as_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_bigdec_as_text (sk_wstream_t cstream, Int64 value, Int32 minDigits);

	// bool sk_wstream_write_bool(sk_wstream_t* cstream, bool value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_bool")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_bool (sk_wstream_t cstream, [MarshalAs (UnmanagedType.I1)] bool value);

	// bool sk_wstream_write_dec_as_text(sk_wstream_t* cstream, int32_t value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_dec_as_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_dec_as_text (sk_wstream_t cstream, Int32 value);

	// bool sk_wstream_write_hex_as_text(sk_wstream_t* cstream, uint32_t value, int minDigits)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_hex_as_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_hex_as_text (sk_wstream_t cstream, UInt32 value, Int32 minDigits);

	// bool sk_wstream_write_packed_uint(sk_wstream_t* cstream, size_t value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_packed_uint")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_packed_uint (sk_wstream_t cstream, /* size_t */ IntPtr value);

	// bool sk_wstream_write_scalar(sk_wstream_t* cstream, float value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_scalar")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_scalar (sk_wstream_t cstream, Single value);

	// bool sk_wstream_write_scalar_as_text(sk_wstream_t* cstream, float value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_scalar_as_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_scalar_as_text (sk_wstream_t cstream, Single value);

	// bool sk_wstream_write_stream(sk_wstream_t* cstream, sk_stream_t* input, size_t length)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_stream")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_stream (sk_wstream_t cstream, sk_stream_t input, /* size_t */ IntPtr length);

	// bool sk_wstream_write_text(sk_wstream_t* cstream, const char* value)
	[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_text")]
	[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
	[return: MarshalAs (UnmanagedType.I1)]
	internal static partial bool sk_wstream_write_text (sk_wstream_t cstream, [MarshalAs (UnmanagedType.LPStr)] String value);

	#endregion

}
