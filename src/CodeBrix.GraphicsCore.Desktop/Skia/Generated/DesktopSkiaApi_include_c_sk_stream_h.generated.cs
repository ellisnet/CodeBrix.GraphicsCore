using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using sk_data_t = System.IntPtr;
using sk_stream_asset_t = System.IntPtr;
using sk_stream_filestream_t = System.IntPtr;
using sk_stream_memorystream_t = System.IntPtr;
using sk_stream_t = System.IntPtr;
using sk_wstream_dynamicmemorystream_t = System.IntPtr;
using sk_wstream_filestream_t = System.IntPtr;
using sk_wstream_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Desktop;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_stream_h.generated.cs; do not edit.
internal sealed unsafe partial class DesktopSkiaApi
{
	internal override void sk_dynamicmemorywstream_copy_to (sk_wstream_dynamicmemorystream_t cstream, void* data) =>
		Native.sk_dynamicmemorywstream_copy_to (cstream, data);

	internal override void sk_dynamicmemorywstream_destroy (sk_wstream_dynamicmemorystream_t cstream) =>
		Native.sk_dynamicmemorywstream_destroy (cstream);

	internal override sk_data_t sk_dynamicmemorywstream_detach_as_data (sk_wstream_dynamicmemorystream_t cstream) =>
		Native.sk_dynamicmemorywstream_detach_as_data (cstream);

	internal override sk_stream_asset_t sk_dynamicmemorywstream_detach_as_stream (sk_wstream_dynamicmemorystream_t cstream) =>
		Native.sk_dynamicmemorywstream_detach_as_stream (cstream);

	internal override sk_wstream_dynamicmemorystream_t sk_dynamicmemorywstream_new () =>
		Native.sk_dynamicmemorywstream_new ();

	internal override bool sk_dynamicmemorywstream_write_to_stream (sk_wstream_dynamicmemorystream_t cstream, sk_wstream_t dst) =>
		Native.sk_dynamicmemorywstream_write_to_stream (cstream, dst);

	internal override void sk_filestream_destroy (sk_stream_filestream_t cstream) =>
		Native.sk_filestream_destroy (cstream);

	internal override bool sk_filestream_is_valid (sk_stream_filestream_t cstream) =>
		Native.sk_filestream_is_valid (cstream);

	internal override sk_stream_filestream_t sk_filestream_new (void* path) =>
		Native.sk_filestream_new (path);

	internal override void sk_filewstream_destroy (sk_wstream_filestream_t cstream) =>
		Native.sk_filewstream_destroy (cstream);

	internal override bool sk_filewstream_finish (sk_wstream_filestream_t cstream, bool close) =>
		Native.sk_filewstream_finish (cstream, close);

	internal override bool sk_filewstream_is_valid (sk_wstream_filestream_t cstream) =>
		Native.sk_filewstream_is_valid (cstream);

	internal override sk_wstream_filestream_t sk_filewstream_new (void* path) =>
		Native.sk_filewstream_new (path);

	internal override void sk_memorystream_destroy (sk_stream_memorystream_t cstream) =>
		Native.sk_memorystream_destroy (cstream);

	internal override sk_stream_memorystream_t sk_memorystream_new () =>
		Native.sk_memorystream_new ();

	internal override sk_stream_memorystream_t sk_memorystream_new_with_data (void* data, IntPtr length, bool copyData) =>
		Native.sk_memorystream_new_with_data (data, length, copyData);

	internal override sk_stream_memorystream_t sk_memorystream_new_with_length (IntPtr length) =>
		Native.sk_memorystream_new_with_length (length);

	internal override sk_stream_memorystream_t sk_memorystream_new_with_skdata (sk_data_t data) =>
		Native.sk_memorystream_new_with_skdata (data);

	internal override void sk_memorystream_set_memory (sk_stream_memorystream_t cmemorystream, void* data, IntPtr length, bool copyData) =>
		Native.sk_memorystream_set_memory (cmemorystream, data, length, copyData);

	internal override void sk_stream_asset_destroy (sk_stream_asset_t cstream) =>
		Native.sk_stream_asset_destroy (cstream);

	internal override void sk_stream_destroy (sk_stream_t cstream) =>
		Native.sk_stream_destroy (cstream);

	internal override sk_stream_t sk_stream_duplicate (sk_stream_t cstream) =>
		Native.sk_stream_duplicate (cstream);

	internal override sk_stream_t sk_stream_fork (sk_stream_t cstream) =>
		Native.sk_stream_fork (cstream);

	internal override sk_data_t sk_stream_get_data (sk_stream_t cstream) =>
		Native.sk_stream_get_data (cstream);

	internal override IntPtr sk_stream_get_length (sk_stream_t cstream) =>
		Native.sk_stream_get_length (cstream);

	internal override void* sk_stream_get_memory_base (sk_stream_t cstream) =>
		Native.sk_stream_get_memory_base (cstream);

	internal override IntPtr sk_stream_get_position (sk_stream_t cstream) =>
		Native.sk_stream_get_position (cstream);

	internal override bool sk_stream_has_length (sk_stream_t cstream) =>
		Native.sk_stream_has_length (cstream);

	internal override bool sk_stream_has_position (sk_stream_t cstream) =>
		Native.sk_stream_has_position (cstream);

	internal override bool sk_stream_is_at_end (sk_stream_t cstream) =>
		Native.sk_stream_is_at_end (cstream);

	internal override bool sk_stream_move (sk_stream_t cstream, Int32 offset) =>
		Native.sk_stream_move (cstream, offset);

	internal override IntPtr sk_stream_peek (sk_stream_t cstream, void* buffer, IntPtr size) =>
		Native.sk_stream_peek (cstream, buffer, size);

	internal override IntPtr sk_stream_read (sk_stream_t cstream, void* buffer, IntPtr size) =>
		Native.sk_stream_read (cstream, buffer, size);

	internal override bool sk_stream_read_bool (sk_stream_t cstream, Byte* buffer) =>
		Native.sk_stream_read_bool (cstream, buffer);

	internal override bool sk_stream_read_s16 (sk_stream_t cstream, Int16* buffer) =>
		Native.sk_stream_read_s16 (cstream, buffer);

	internal override bool sk_stream_read_s32 (sk_stream_t cstream, Int32* buffer) =>
		Native.sk_stream_read_s32 (cstream, buffer);

	internal override bool sk_stream_read_s8 (sk_stream_t cstream, SByte* buffer) =>
		Native.sk_stream_read_s8 (cstream, buffer);

	internal override bool sk_stream_read_u16 (sk_stream_t cstream, UInt16* buffer) =>
		Native.sk_stream_read_u16 (cstream, buffer);

	internal override bool sk_stream_read_u32 (sk_stream_t cstream, UInt32* buffer) =>
		Native.sk_stream_read_u32 (cstream, buffer);

	internal override bool sk_stream_read_u8 (sk_stream_t cstream, Byte* buffer) =>
		Native.sk_stream_read_u8 (cstream, buffer);

	internal override bool sk_stream_rewind (sk_stream_t cstream) =>
		Native.sk_stream_rewind (cstream);

	internal override bool sk_stream_seek (sk_stream_t cstream, IntPtr position) =>
		Native.sk_stream_seek (cstream, position);

	internal override IntPtr sk_stream_skip (sk_stream_t cstream, IntPtr size) =>
		Native.sk_stream_skip (cstream, size);

	internal override IntPtr sk_wstream_bytes_written (sk_wstream_t cstream) =>
		Native.sk_wstream_bytes_written (cstream);

	internal override void sk_wstream_flush (sk_wstream_t cstream) =>
		Native.sk_wstream_flush (cstream);

	internal override Int32 sk_wstream_get_size_of_packed_uint (IntPtr value) =>
		Native.sk_wstream_get_size_of_packed_uint (value);

	internal override bool sk_wstream_newline (sk_wstream_t cstream) =>
		Native.sk_wstream_newline (cstream);

	internal override bool sk_wstream_write (sk_wstream_t cstream, void* buffer, IntPtr size) =>
		Native.sk_wstream_write (cstream, buffer, size);

	internal override bool sk_wstream_write_16 (sk_wstream_t cstream, UInt16 value) =>
		Native.sk_wstream_write_16 (cstream, value);

	internal override bool sk_wstream_write_32 (sk_wstream_t cstream, UInt32 value) =>
		Native.sk_wstream_write_32 (cstream, value);

	internal override bool sk_wstream_write_8 (sk_wstream_t cstream, Byte value) =>
		Native.sk_wstream_write_8 (cstream, value);

	internal override bool sk_wstream_write_bigdec_as_text (sk_wstream_t cstream, Int64 value, Int32 minDigits) =>
		Native.sk_wstream_write_bigdec_as_text (cstream, value, minDigits);

	internal override bool sk_wstream_write_bool (sk_wstream_t cstream, bool value) =>
		Native.sk_wstream_write_bool (cstream, value);

	internal override bool sk_wstream_write_dec_as_text (sk_wstream_t cstream, Int32 value) =>
		Native.sk_wstream_write_dec_as_text (cstream, value);

	internal override bool sk_wstream_write_hex_as_text (sk_wstream_t cstream, UInt32 value, Int32 minDigits) =>
		Native.sk_wstream_write_hex_as_text (cstream, value, minDigits);

	internal override bool sk_wstream_write_packed_uint (sk_wstream_t cstream, IntPtr value) =>
		Native.sk_wstream_write_packed_uint (cstream, value);

	internal override bool sk_wstream_write_scalar (sk_wstream_t cstream, Single value) =>
		Native.sk_wstream_write_scalar (cstream, value);

	internal override bool sk_wstream_write_scalar_as_text (sk_wstream_t cstream, Single value) =>
		Native.sk_wstream_write_scalar_as_text (cstream, value);

	internal override bool sk_wstream_write_stream (sk_wstream_t cstream, sk_stream_t input, IntPtr length) =>
		Native.sk_wstream_write_stream (cstream, input, length);

	internal override bool sk_wstream_write_text (sk_wstream_t cstream, String value) =>
		Native.sk_wstream_write_text (cstream, value);

	internal static unsafe partial class Native
	{
		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_copy_to")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_dynamicmemorywstream_copy_to (sk_wstream_dynamicmemorystream_t cstream, void* data);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_dynamicmemorywstream_destroy (sk_wstream_dynamicmemorystream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_detach_as_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_dynamicmemorywstream_detach_as_data (sk_wstream_dynamicmemorystream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_detach_as_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_asset_t sk_dynamicmemorywstream_detach_as_stream (sk_wstream_dynamicmemorystream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_wstream_dynamicmemorystream_t sk_dynamicmemorywstream_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_dynamicmemorywstream_write_to_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_dynamicmemorywstream_write_to_stream (sk_wstream_dynamicmemorystream_t cstream, sk_wstream_t dst);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filestream_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_filestream_destroy (sk_stream_filestream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filestream_is_valid")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_filestream_is_valid (sk_stream_filestream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filestream_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_filestream_t sk_filestream_new (/* char */ void* path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filewstream_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_filewstream_destroy (sk_wstream_filestream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filewstream_finish")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_filewstream_finish (sk_wstream_filestream_t cstream, [MarshalAs (UnmanagedType.I1)] bool close);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filewstream_is_valid")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_filewstream_is_valid (sk_wstream_filestream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_filewstream_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_wstream_filestream_t sk_filewstream_new (/* char */ void* path);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_memorystream_destroy (sk_stream_memorystream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_new")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_memorystream_t sk_memorystream_new ();

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_new_with_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_memorystream_t sk_memorystream_new_with_data (void* data, /* size_t */ IntPtr length, [MarshalAs (UnmanagedType.I1)] bool copyData);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_new_with_length")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_memorystream_t sk_memorystream_new_with_length (/* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_new_with_skdata")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_memorystream_t sk_memorystream_new_with_skdata (sk_data_t data);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_memorystream_set_memory")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_memorystream_set_memory (sk_stream_memorystream_t cmemorystream, void* data, /* size_t */ IntPtr length, [MarshalAs (UnmanagedType.I1)] bool copyData);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_asset_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_stream_asset_destroy (sk_stream_asset_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_destroy")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_stream_destroy (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_duplicate")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_t sk_stream_duplicate (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_fork")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_stream_t sk_stream_fork (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_get_data")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial sk_data_t sk_stream_get_data (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_get_length")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_stream_get_length (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_get_memory_base")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void* sk_stream_get_memory_base (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_get_position")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_stream_get_position (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_has_length")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_has_length (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_has_position")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_has_position (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_is_at_end")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_is_at_end (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_move")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_move (sk_stream_t cstream, Int32 offset);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_peek")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_stream_peek (sk_stream_t cstream, void* buffer, /* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_stream_read (sk_stream_t cstream, void* buffer, /* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_bool")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_read_bool (sk_stream_t cstream, Byte* buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_s16")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_read_s16 (sk_stream_t cstream, Int16* buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_s32")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_read_s32 (sk_stream_t cstream, Int32* buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_s8")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_read_s8 (sk_stream_t cstream, SByte* buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_u16")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_read_u16 (sk_stream_t cstream, UInt16* buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_u32")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_read_u32 (sk_stream_t cstream, UInt32* buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_read_u8")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_read_u8 (sk_stream_t cstream, Byte* buffer);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_rewind")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_rewind (sk_stream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_seek")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_stream_seek (sk_stream_t cstream, /* size_t */ IntPtr position);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_stream_skip")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_stream_skip (sk_stream_t cstream, /* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_bytes_written")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial /* size_t */ IntPtr sk_wstream_bytes_written (sk_wstream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_flush")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial void sk_wstream_flush (sk_wstream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_get_size_of_packed_uint")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		internal static partial Int32 sk_wstream_get_size_of_packed_uint (/* size_t */ IntPtr value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_newline")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_newline (sk_wstream_t cstream);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write (sk_wstream_t cstream, void* buffer, /* size_t */ IntPtr size);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_16")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_16 (sk_wstream_t cstream, UInt16 value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_32")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_32 (sk_wstream_t cstream, UInt32 value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_8")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_8 (sk_wstream_t cstream, Byte value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_bigdec_as_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_bigdec_as_text (sk_wstream_t cstream, Int64 value, Int32 minDigits);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_bool")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_bool (sk_wstream_t cstream, [MarshalAs (UnmanagedType.I1)] bool value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_dec_as_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_dec_as_text (sk_wstream_t cstream, Int32 value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_hex_as_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_hex_as_text (sk_wstream_t cstream, UInt32 value, Int32 minDigits);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_packed_uint")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_packed_uint (sk_wstream_t cstream, /* size_t */ IntPtr value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_scalar")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_scalar (sk_wstream_t cstream, Single value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_scalar_as_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_scalar_as_text (sk_wstream_t cstream, Single value);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_stream")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_stream (sk_wstream_t cstream, sk_stream_t input, /* size_t */ IntPtr length);

		[LibraryImport (SKIA, EntryPoint = "codebrix_sk_wstream_write_text")]
		[UnmanagedCallConv (CallConvs = new[] { typeof (CallConvCdecl) })]
		[return: MarshalAs (UnmanagedType.I1)]
		internal static partial bool sk_wstream_write_text (sk_wstream_t cstream, [MarshalAs (UnmanagedType.LPUTF8Str)] String value);
	}
}
