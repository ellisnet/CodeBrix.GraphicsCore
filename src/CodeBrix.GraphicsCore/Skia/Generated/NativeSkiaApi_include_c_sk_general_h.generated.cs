using System;
using sk_nvrefcnt_t = System.IntPtr;
using sk_refcnt_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia;

// Written by tools/native-layer/native_layer.py from SkiaApi_include_c_sk_general_h.generated.cs; do not edit.
internal abstract unsafe partial class NativeSkiaApi
{
	internal virtual GfxColorTypeNative sk_colortype_get_default_8888 () =>
		throw NativeBackend.NotSupported (nameof (sk_colortype_get_default_8888));

	internal virtual Int32 sk_nvrefcnt_get_ref_count (sk_nvrefcnt_t refcnt) =>
		throw NativeBackend.NotSupported (nameof (sk_nvrefcnt_get_ref_count));

	internal virtual void sk_nvrefcnt_safe_ref (sk_nvrefcnt_t refcnt) =>
		throw NativeBackend.NotSupported (nameof (sk_nvrefcnt_safe_ref));

	internal virtual void sk_nvrefcnt_safe_unref (sk_nvrefcnt_t refcnt) =>
		throw NativeBackend.NotSupported (nameof (sk_nvrefcnt_safe_unref));

	internal virtual bool sk_nvrefcnt_unique (sk_nvrefcnt_t refcnt) =>
		throw NativeBackend.NotSupported (nameof (sk_nvrefcnt_unique));

	internal virtual Int32 sk_refcnt_get_ref_count (sk_refcnt_t refcnt) =>
		throw NativeBackend.NotSupported (nameof (sk_refcnt_get_ref_count));

	internal virtual void sk_refcnt_safe_ref (sk_refcnt_t refcnt) =>
		throw NativeBackend.NotSupported (nameof (sk_refcnt_safe_ref));

	internal virtual void sk_refcnt_safe_unref (sk_refcnt_t refcnt) =>
		throw NativeBackend.NotSupported (nameof (sk_refcnt_safe_unref));

	internal virtual bool sk_refcnt_unique (sk_refcnt_t refcnt) =>
		throw NativeBackend.NotSupported (nameof (sk_refcnt_unique));

	internal virtual Int32 sk_version_get_increment () =>
		throw NativeBackend.NotSupported (nameof (sk_version_get_increment));

	internal virtual Int32 sk_version_get_milestone () =>
		throw NativeBackend.NotSupported (nameof (sk_version_get_milestone));

	internal virtual void* sk_version_get_string () =>
		throw NativeBackend.NotSupported (nameof (sk_version_get_string));
}
