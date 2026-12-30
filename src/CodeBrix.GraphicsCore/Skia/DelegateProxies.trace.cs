#nullable enable
using System;
using System.Runtime.InteropServices;

namespace CodeBrix.GraphicsCore.Skia; //was previously: SkiaSharp;

// ReSharper disable InconsistentNaming
internal static unsafe partial class DelegateProxies
{
	private static partial void GfxManagedTraceMemoryDumpDumpNumericValueProxyImplementation (IntPtr d,
		void* context, /* char */ void* dumpName, /* char */ void* valueName, /* char */ void* units, ulong value) =>
		CallObject (context, nameof (GfxTraceMemoryDump.OnDumpNumericValue), (Dump: (IntPtr)dumpName, Name: (IntPtr)valueName, Units: (IntPtr)units, Value: value),
			static (GfxTraceMemoryDump dump, (IntPtr Dump, IntPtr Name, IntPtr Units, ulong Value) a) => {
				dump.OnDumpNumericValue (
					Marshal.PtrToStringUTF8 (a.Dump),
					Marshal.PtrToStringUTF8 (a.Name),
					Marshal.PtrToStringUTF8 (a.Units),
					a.Value);
				return true;
			}, failure: false);

	private static partial void GfxManagedTraceMemoryDumpDumpStringValueProxyImplementation (IntPtr d,
		void* context, /* char */ void* dumpName, /* char */ void* valueName, /* char */ void* value) =>
		CallObject (context, nameof (GfxTraceMemoryDump.OnDumpStringValue), (Dump: (IntPtr)dumpName, Name: (IntPtr)valueName, Value: (IntPtr)value),
			static (GfxTraceMemoryDump dump, (IntPtr Dump, IntPtr Name, IntPtr Value) a) => {
				dump.OnDumpStringValue (
					Marshal.PtrToStringUTF8 (a.Dump),
					Marshal.PtrToStringUTF8 (a.Name),
					Marshal.PtrToStringUTF8 (a.Value));
				return true;
			}, failure: false);
}
