using System;
using sk_blender_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_blender_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual sk_blender_t sk_blender_new_arithmetic (Single k1, Single k2, Single k3, Single k4, bool enforcePremul) =>
		throw NativeBackend.NotSupported (nameof (sk_blender_new_arithmetic));

	internal virtual sk_blender_t sk_blender_new_mode (GfxBlendMode mode) =>
		throw NativeBackend.NotSupported (nameof (sk_blender_new_mode));

	internal virtual void sk_blender_ref (sk_blender_t blender) =>
		throw NativeBackend.NotSupported (nameof (sk_blender_ref));

	internal virtual void sk_blender_unref (sk_blender_t blender) =>
		throw NativeBackend.NotSupported (nameof (sk_blender_unref));
}
