using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	internal override IntPtr sk_data_new_empty () =>
		HandleTable.OwnShared (static () => S.SKData.Empty);

	internal override IntPtr sk_data_new_from_file (void* path) =>
		HandleTable.Own (S.SKData.Create (Marshal.PtrToStringUTF8 ((IntPtr)path)));

	internal override IntPtr sk_data_new_from_stream (IntPtr stream, IntPtr length) =>
		HandleTable.Own (S.SKData.Create (Stream (stream), (long)length));

	internal override IntPtr sk_data_new_subset (IntPtr src, IntPtr offset, IntPtr length) =>
		HandleTable.Own ((Data: Data (src), Offset: (ulong)offset, Length: (ulong)length), static of => of.Data.Subset (of.Offset, of.Length));

	internal override IntPtr sk_data_new_uninitialized (IntPtr size) =>
		HandleTable.Own (S.SKData.Create ((long)size));

	internal override IntPtr sk_data_new_with_copy (void* src, IntPtr length) =>
		HandleTable.Own (S.SKData.CreateCopy ((IntPtr)src, (long)length));

	internal override IntPtr sk_data_new_with_proc (void* ptr, IntPtr length, void* proc, void* ctx) =>
		HandleTable.Own (S.SKData.Create ((IntPtr)ptr, Size (length), proc == null ? null : new S.SKDataReleaseDelegate (new NativeRelease (proc, ctx).Invoke)));

	internal override void sk_data_ref (IntPtr param0) =>
		HandleTable.AddReference (param0);

	internal override void sk_data_unref (IntPtr param0) =>
		HandleTable.Release (param0);

	internal override void* sk_data_get_data (IntPtr param0) =>
		(void*)Data (param0).Data;

	internal override IntPtr sk_data_get_size (IntPtr param0) =>
		(IntPtr)Data (param0).Size;

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override byte* sk_data_get_bytes (IntPtr param0) =>
		throw NotOnAndroid.Operation ();
}
