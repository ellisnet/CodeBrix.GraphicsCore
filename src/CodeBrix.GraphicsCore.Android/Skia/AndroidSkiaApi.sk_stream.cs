using System;
using System.IO;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_stream_get_data (IntPtr cstream) =>
		HandleTable.Own (Stream (cstream).GetData ());

	internal override IntPtr sk_stream_get_position (IntPtr cstream) =>
		Stream (cstream).Position;

	internal override bool sk_stream_has_length (IntPtr cstream) =>
		Stream (cstream).HasLength;

	internal override bool sk_stream_has_position (IntPtr cstream) =>
		Stream (cstream).HasPosition;

	internal override bool sk_stream_is_at_end (IntPtr cstream) =>
		Stream (cstream).IsAtEnd;

	internal override bool sk_stream_move (IntPtr cstream, int offset) =>
		Stream (cstream).Move (offset);

	internal override IntPtr sk_stream_peek (IntPtr cstream, void* buffer, IntPtr size) =>
		Stream (cstream).Peek ((IntPtr)buffer, Size (size));

	internal override IntPtr sk_stream_read (IntPtr cstream, void* buffer, IntPtr size) =>
		Stream (cstream).Read ((IntPtr)buffer, Size (size));

	internal override bool sk_stream_rewind (IntPtr cstream) =>
		Stream (cstream).Rewind ();

	internal override bool sk_stream_seek (IntPtr cstream, IntPtr position) =>
		Stream (cstream).Seek (Size (position));

	internal override IntPtr sk_stream_skip (IntPtr cstream, IntPtr size) =>
		Stream (cstream).Skip (Size (size));

	internal override bool sk_stream_read_s16 (IntPtr cstream, short* buffer) =>
		Stream (cstream).ReadInt16 (out *buffer);

	internal override bool sk_stream_read_s32 (IntPtr cstream, int* buffer) =>
		Stream (cstream).ReadInt32 (out *buffer);

	internal override bool sk_stream_read_s8 (IntPtr cstream, sbyte* buffer) =>
		Stream (cstream).ReadSByte (out *buffer);

	internal override bool sk_stream_read_u16 (IntPtr cstream, ushort* buffer) =>
		Stream (cstream).ReadUInt16 (out *buffer);

	internal override bool sk_stream_read_u32 (IntPtr cstream, uint* buffer) =>
		Stream (cstream).ReadUInt32 (out *buffer);

	internal override bool sk_stream_read_u8 (IntPtr cstream, byte* buffer) =>
		Stream (cstream).ReadByte (out *buffer);

	internal override bool sk_stream_read_bool (IntPtr cstream, byte* buffer)
	{
		bool read = Stream (cstream).ReadBool (out bool value);
		*buffer = value ? (byte)1 : (byte)0;
		return read;
	}

	internal override IntPtr sk_wstream_bytes_written (IntPtr cstream) =>
		WStream (cstream).BytesWritten;

	internal override void sk_wstream_flush (IntPtr cstream) =>
		WStream (cstream).Flush ();

	internal override bool sk_wstream_newline (IntPtr cstream) =>
		WStream (cstream).NewLine ();

	internal override bool sk_wstream_write_16 (IntPtr cstream, ushort value) =>
		WStream (cstream).Write16 (value);

	internal override bool sk_wstream_write_32 (IntPtr cstream, uint value) =>
		WStream (cstream).Write32 (value);

	internal override bool sk_wstream_write_8 (IntPtr cstream, byte value) =>
		WStream (cstream).Write8 (value);

	internal override bool sk_wstream_write_bigdec_as_text (IntPtr cstream, long value, int minDigits) =>
		WStream (cstream).WriteBigDecimalAsText (value, minDigits);

	internal override bool sk_wstream_write_bool (IntPtr cstream, bool value) =>
		WStream (cstream).WriteBool (value);

	internal override bool sk_wstream_write_dec_as_text (IntPtr cstream, int value) =>
		WStream (cstream).WriteDecimalAsTest (value);

	internal override bool sk_wstream_write_hex_as_text (IntPtr cstream, uint value, int minDigits) =>
		WStream (cstream).WriteHexAsText (value, minDigits);

	internal override bool sk_wstream_write_packed_uint (IntPtr cstream, IntPtr value) =>
		WStream (cstream).WritePackedUInt32 (checked ((uint)value));

	internal override bool sk_wstream_write_scalar (IntPtr cstream, float value) =>
		WStream (cstream).WriteScalar (value);

	internal override bool sk_wstream_write_scalar_as_text (IntPtr cstream, float value) =>
		WStream (cstream).WriteScalarAsText (value);

	internal override bool sk_wstream_write_stream (IntPtr cstream, IntPtr input, IntPtr length) =>
		WStream (cstream).WriteStream (Stream (input), Size (length));

	internal override bool sk_wstream_write_text (IntPtr cstream, string value) =>
		WStream (cstream).WriteText (value);

	internal override int sk_wstream_get_size_of_packed_uint (IntPtr value) =>
		S.SKWStream.GetSizeOfPackedUInt32 (checked ((uint)value));

	internal override bool sk_wstream_write (IntPtr cstream, void* buffer, IntPtr size)
	{
		// SkiaSharp takes an array only.
		byte[] bytes = Array<byte> (buffer, Size (size)) ?? [];
		return WStream (cstream).Write (bytes, bytes.Length);
	}

	internal override void sk_dynamicmemorywstream_copy_to (IntPtr cstream, void* data) =>
		((S.SKDynamicMemoryWStream)WStream (cstream)).CopyTo ((IntPtr)data);

	internal override bool sk_dynamicmemorywstream_write_to_stream (IntPtr cstream, IntPtr dst) =>
		((S.SKDynamicMemoryWStream)WStream (cstream)).CopyTo (WStream (dst));

	internal override IntPtr sk_filestream_new (void* path) =>
		HandleTable.Own (new S.SKFileStream (Marshal.PtrToStringUTF8 ((IntPtr)path)));

	internal override void sk_filestream_destroy (IntPtr cstream) =>
		HandleTable.Release (cstream);

	internal override bool sk_filestream_is_valid (IntPtr cstream) =>
		((S.SKFileStream)Stream (cstream)).IsValid;

	internal override IntPtr sk_filewstream_new (void* path) =>
		HandleTable.Own (new FileWStream (Marshal.PtrToStringUTF8 ((IntPtr)path)));

	internal override bool sk_filewstream_finish (IntPtr cstream, bool close) =>
		((FileWStream)WStream (cstream)).Finish (close);

	/// <summary>
	/// A file that is written by .NET. SkiaSharp's own SKFileWStream does not say whether the file is complete, and when a
	/// PDF document goes on after a write that failed, for example on a full disk, it ends the process.
	/// </summary>
	private sealed class FileWStream : S.SKAbstractManagedWStream
	{
		private readonly string path;

		// Not the FileStream's own buffer: that keeps bytes it could not write and fails with them again and again.
		private readonly byte[] buffer = new byte[16384];
		private int buffered;

		private FileStream file;
		private bool failed;
		private long written;
		private long complete;

		public FileWStream (string path)
		{
			this.path = path;
			try {
				file = new FileStream (path, FileMode.Create, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete, bufferSize: 0);
			} catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) {
				// The stream has no file, which IsValid tells.
			}
		}

		/// <summary>Whether there is a file. Not after a write that failed.</summary>
		public bool IsValid => file != null;

		/// <summary>Writes what is still in the buffer, and closes the file when asked to.</summary>
		/// <returns>False when a write, a flush or the closing failed since the last call.</returns>
		public bool Finish (bool close)
		{
			OnFlush ();
			bool whole = IsWhole ();
			if (close) Close ();
			whole &= !failed;
			failed = false;
			return whole;
		}

		protected override bool OnWrite (IntPtr data, IntPtr size)
		{
			ReadOnlySpan<byte> bytes = new ReadOnlySpan<byte> ((void*)data, Size (size));
			if (file == null) {
				failed = true;
				return false;
			}
			if (bytes.Length > buffer.Length - buffered && !(WriteBuffer () && (bytes.Length <= buffer.Length || TryWrite (bytes)))) {
				Close ();
				return false;
			}
			if (bytes.Length <= buffer.Length) {
				bytes.CopyTo (buffer.AsSpan (buffered));
				buffered += bytes.Length;
			}
			written += bytes.Length;
			return true;
		}

		protected override void OnFlush () =>
			WriteBuffer ();

		protected override IntPtr OnBytesWritten () => (IntPtr)written;

		protected override void Dispose (bool disposing)
		{
			base.Dispose (disposing);
			Close ();
		}

		private void Close ()
		{
			if (file == null) return;
			WriteBuffer ();
			file.Dispose ();
			file = null;
		}

		private bool WriteBuffer ()
		{
			int count = buffered;
			buffered = 0;
			return count == 0 || TryWrite (buffer.AsSpan (0, count));
		}

		// Skia calls the methods above, and an exception must not run into its code: Finish tells.
		private bool TryWrite (ReadOnlySpan<byte> bytes)
		{
			try {
				file.Write (bytes);
				return true;
			} catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) {
				failed = true;
				return false;
			}
		}

		// Whether the file is as long as what was written to it.
		private bool IsWhole ()
		{
			// Asked before, and nothing was written since: what became of the file is the application's business.
			if (file == null || written == complete)
				return true;
			complete = written;
			// Devices and pipes have no length to compare.
			if (path.StartsWith ("/dev/", StringComparison.Ordinal) || path.StartsWith ("/proc/", StringComparison.Ordinal))
				return true;
			try {
				FileInfo info = new FileInfo (path);
				info = (FileInfo)info.ResolveLinkTarget (true) ?? info;
				return !info.Exists || info.Length >= written;
			} catch (Exception exception) when (exception is IOException or UnauthorizedAccessException) {
				return true; // it cannot be told
			}
		}
	}

	internal override void sk_filewstream_destroy (IntPtr cstream) =>
		HandleTable.Release (cstream);

	internal override bool sk_filewstream_is_valid (IntPtr cstream) =>
		((FileWStream)WStream (cstream)).IsValid;

	internal override IntPtr sk_memorystream_new () =>
		HandleTable.Own (new S.SKMemoryStream ());

	internal override IntPtr sk_memorystream_new_with_length (IntPtr length) =>
		HandleTable.Own (new S.SKMemoryStream ((ulong)length));

	internal override IntPtr sk_memorystream_new_with_skdata (IntPtr data) =>
		HandleTable.Own (new S.SKMemoryStream (Data (data)));

	internal override IntPtr sk_memorystream_new_with_data (void* data, IntPtr length, bool copyData) =>
		HandleTable.Own (MemoryStream (data, length, copyData));

	internal override void sk_memorystream_destroy (IntPtr cstream) =>
		HandleTable.Release (cstream);

	internal override void sk_memorystream_set_memory (IntPtr cmemorystream, void* data, IntPtr length, bool copyData) =>
		HandleTable.Replace (cmemorystream, MemoryStream (data, length, copyData));

	private static S.SKMemoryStream MemoryStream (void* data, IntPtr length, bool copyData)
	{
		using S.SKData bytes = copyData ? S.SKData.CreateCopy ((IntPtr)data, (long)length) : S.SKData.Create ((IntPtr)data, Size (length));
		return new S.SKMemoryStream (bytes);
	}

	// SkiaSharp's public API makes no second reader of a stream. A managed stream is asked itself, and one in memory gives its data.
	internal override IntPtr sk_stream_duplicate (IntPtr cstream)
	{
		if (Stream (cstream) is ManagedStream managed) return managed.Duplicate ();
		using S.SKData data = Stream (cstream).GetData () ?? throw NotOnAndroid.With ("a stream that is neither managed nor in memory");
		return HandleTable.Own (new S.SKMemoryStream (data));
	}

	internal override IntPtr sk_stream_fork (IntPtr cstream)
	{
		if (Stream (cstream) is ManagedStream managed) return managed.Fork ();
		using S.SKData data = Stream (cstream).GetData () ?? throw NotOnAndroid.With ("a stream that is neither managed nor in memory");
		S.SKMemoryStream fork = new S.SKMemoryStream (data);
		fork.Seek (Stream (cstream).Position);
		return HandleTable.Own (fork);
	}

	internal override IntPtr sk_dynamicmemorywstream_new () =>
		HandleTable.Own (new S.SKDynamicMemoryWStream ());

	internal override void sk_dynamicmemorywstream_destroy (IntPtr cstream) =>
		HandleTable.Release (cstream);

	internal override IntPtr sk_dynamicmemorywstream_detach_as_data (IntPtr cstream) =>
		HandleTable.Own (((S.SKDynamicMemoryWStream)WStream (cstream)).DetachAsData ());

	internal override IntPtr sk_dynamicmemorywstream_detach_as_stream (IntPtr cstream) =>
		HandleTable.Own (((S.SKDynamicMemoryWStream)WStream (cstream)).DetachAsStream ());

	internal override void sk_stream_asset_destroy (IntPtr cstream) =>
		HandleTable.Release (cstream);

	internal override void sk_stream_destroy (IntPtr cstream) =>
		HandleTable.Release (cstream);

	internal override IntPtr sk_stream_get_length (IntPtr cstream) =>
		Stream (cstream).Length;

	internal override void* sk_stream_get_memory_base (IntPtr cstream) =>
		(void*)Stream (cstream).GetMemoryBase ();
}
