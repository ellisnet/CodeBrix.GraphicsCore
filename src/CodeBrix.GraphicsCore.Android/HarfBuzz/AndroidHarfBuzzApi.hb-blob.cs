using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.HarfBuzz;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidHarfBuzzApi
{
	internal override IntPtr hb_blob_create (void* data, uint length, MemoryMode mode, void* user_data, void* destroy) =>
		HandleTable.Own (new HB.Blob ((IntPtr)data, checked ((int)length), (HB.MemoryMode)mode, destroy == null ? null : new HB.ReleaseDelegate (new NativeRelease (destroy, user_data).Invoke)));

	internal override IntPtr hb_blob_create_from_file (string file_name) =>
		HandleTable.Own (HB.Blob.FromFile (file_name));

	internal override IntPtr hb_blob_get_empty () =>
		HandleTable.OwnShared (static () => HB.Blob.Empty);

	internal override void hb_blob_destroy (IntPtr blob) =>
		HandleTable.Release (blob);

	internal override void* hb_blob_get_data (IntPtr blob, uint* length)
	{
		Span<byte> data = Blob (blob).AsSpan ();
		if (length != null) *length = (uint)data.Length;
		return Unsafe.AsPointer (ref MemoryMarshal.GetReference (data));
	}

	internal override uint hb_blob_get_length (IntPtr blob) =>
		(uint)Blob (blob).Length;

	internal override bool hb_blob_is_immutable (IntPtr blob) =>
		Blob (blob).IsImmutable;

	internal override void hb_blob_make_immutable (IntPtr blob) =>
		Blob (blob).MakeImmutable ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_blob_copy_writable_or_fail (IntPtr blob) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_blob_create_from_file_or_fail (void* file_name) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_blob_create_or_fail (void* data, uint length, MemoryMode mode, void* user_data, void* destroy) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_blob_create_sub_blob (IntPtr parent, uint offset, uint length) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override void* hb_blob_get_data_writable (IntPtr blob, uint* length) =>
		throw NotOnAndroid.Operation ();

	[NotOnAndroid (NotOnAndroid.NeverCalled)]
	internal override IntPtr hb_blob_reference (IntPtr blob) =>
		throw NotOnAndroid.Operation ();
}
