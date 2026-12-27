using System;

namespace CodeBrix.GraphicsCore.HarfBuzz;

// Written by tools/native-layer/native_layer.py from HarfBuzzApi_src_hb-version_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeHarfBuzzApi
{
	internal virtual void hb_version (UInt32* major, UInt32* minor, UInt32* micro) =>
		throw NativeBackend.NotSupported (nameof (hb_version));

	internal virtual bool hb_version_atleast (UInt32 major, UInt32 minor, UInt32 micro) =>
		throw NativeBackend.NotSupported (nameof (hb_version_atleast));

	internal virtual void* hb_version_string () =>
		throw NativeBackend.NotSupported (nameof (hb_version_string));
}
