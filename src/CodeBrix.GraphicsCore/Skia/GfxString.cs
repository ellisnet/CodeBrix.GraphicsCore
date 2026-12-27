using System;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

internal unsafe class GfxString : GfxObject, IGfxSkipObjectRegistration
{
	internal GfxString (IntPtr handle, bool owns)
		: base (handle, owns)
	{
	}

	public GfxString ()
		: base (SkiaApi.sk_string_new_empty (), true)
	{
		if (Handle == IntPtr.Zero) {
			throw new InvalidOperationException ("Unable to create a new GfxString instance.");
		}
	}
	
	public GfxString (byte [] src, long length)
		: base (CreateCopy (src, length), true)
	{
		if (Handle == IntPtr.Zero) {
			throw new InvalidOperationException ("Unable to copy the GfxString instance.");
		}
	}
	
	private static IntPtr CreateCopy (byte [] src, long length)
	{
		fixed (byte* s = src) {
			return SkiaApi.sk_string_new_with_copy (s, (IntPtr)length);
		}
	}

	public GfxString (byte [] src)
		: this (src, src.Length)
	{
	}
	
	public GfxString (string str)
		: this (StringUtilities.GetEncodedText (str, GfxTextEncoding.Utf8))
	{
	}
	
	public override string ToString ()
	{
		var cstr = SkiaApi.sk_string_get_c_str (Handle);
		var clen = SkiaApi.sk_string_get_size (Handle);
		var result = StringUtilities.GetString ((IntPtr)cstr, (int)clen, GfxTextEncoding.Utf8);
		GC.KeepAlive (this);
		return result;
	}

	public static explicit operator string (GfxString skString)
	{
		return skString.ToString ();
	}
	
	internal static GfxString Create (string str)
	{
		if (str == null) {
			return null;
		}
		return new GfxString (str);
	}

	protected override void Dispose (bool disposing) =>
		base.Dispose (disposing);

	protected override void DisposeNative () =>
		SkiaApi.sk_string_destructor (Handle);

	internal static GfxString GetObject (IntPtr handle) =>
		handle == IntPtr.Zero ? null : new GfxString (handle, true);
}
