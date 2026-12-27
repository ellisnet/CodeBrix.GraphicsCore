#nullable enable
using System;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	private static partial void GfxManagedTraceMemoryDumpDumpNumericValueProxyImplementation (IntPtr d,
		void* context, /* char */ void* dumpName, /* char */ void* valueName, /* char */ void* units, ulong value)
	{
		var dump = GetUserData<GfxTraceMemoryDump> ((IntPtr)context, out _);
		dump.OnDumpNumericValue (
			Marshal.PtrToStringAnsi ((IntPtr)dumpName),
			Marshal.PtrToStringAnsi ((IntPtr)valueName),
			Marshal.PtrToStringAnsi ((IntPtr)units),
			value);
	}

	private static partial void GfxManagedTraceMemoryDumpDumpStringValueProxyImplementation (IntPtr d,
		void* context, /* char */ void* dumpName, /* char */ void* valueName, /* char */ void* value)
	{
		var dump = GetUserData<GfxTraceMemoryDump> ((IntPtr)context, out _);
		dump.OnDumpStringValue (
			Marshal.PtrToStringAnsi ((IntPtr)dumpName),
			Marshal.PtrToStringAnsi ((IntPtr)valueName),
			Marshal.PtrToStringAnsi ((IntPtr)value));
	}
}
