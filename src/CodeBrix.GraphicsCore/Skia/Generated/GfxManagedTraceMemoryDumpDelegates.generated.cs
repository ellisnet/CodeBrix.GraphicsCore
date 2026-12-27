using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using sk_managedtracememorydump_t = System.IntPtr;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// sk_managedtracememorydump_procs_t
[StructLayout (LayoutKind.Sequential)]
internal unsafe partial struct GfxManagedTraceMemoryDumpDelegates : IEquatable<GfxManagedTraceMemoryDumpDelegates> {
	// public sk_managedtraceMemoryDump_dumpNumericValue_proc fDumpNumericValue
	public delegate* unmanaged[Cdecl] <sk_managedtracememorydump_t, void*, /* char */ void*, /* char */ void*, /* char */ void*, UInt64, void> fDumpNumericValue;

	// public sk_managedtraceMemoryDump_dumpStringValue_proc fDumpStringValue
	public delegate* unmanaged[Cdecl] <sk_managedtracememorydump_t, void*, /* char */ void*, /* char */ void*, /* char */ void*, void> fDumpStringValue;

	public readonly bool Equals (GfxManagedTraceMemoryDumpDelegates obj) =>
#pragma warning disable CS8909
		fDumpNumericValue == obj.fDumpNumericValue && fDumpStringValue == obj.fDumpStringValue;
#pragma warning restore CS8909

	public readonly override bool Equals (object obj) =>
		obj is GfxManagedTraceMemoryDumpDelegates f && Equals (f);

	public static bool operator == (GfxManagedTraceMemoryDumpDelegates left, GfxManagedTraceMemoryDumpDelegates right) =>
		left.Equals (right);

	public static bool operator != (GfxManagedTraceMemoryDumpDelegates left, GfxManagedTraceMemoryDumpDelegates right) =>
		!left.Equals (right);

	public readonly override int GetHashCode ()
	{
		var hash = new HashCode ();
		hash.Add (fDumpNumericValue);
		hash.Add (fDumpStringValue);
		return hash.ToHashCode ();
	}

}
