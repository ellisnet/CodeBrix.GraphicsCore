using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using S = SkiaSharp;

namespace CodeBrix.GraphicsCore.Android;

internal sealed unsafe partial class AndroidSkiaApi
{
	private static GfxManagedTraceMemoryDumpDelegates traceProcs;

	internal override IntPtr sk_managedtracememorydump_new (bool detailed, bool dumpWrapped, void* context) =>
		HandleTable.Own (new ManagedTraceMemoryDump (detailed, dumpWrapped, context));

	internal override void sk_managedtracememorydump_delete (IntPtr param0) =>
		HandleTable.Release (param0);

	internal override void sk_managedtracememorydump_set_procs (GfxManagedTraceMemoryDumpDelegates procs) =>
		traceProcs = procs;

	/// <summary>Passes the numbers on to a GfxTraceMemoryDump. The functions know it by the context; none uses the dump's own handle.</summary>
	private sealed class ManagedTraceMemoryDump (bool detailed, bool dumpWrapped, void* context) : S.SKTraceMemoryDump (detailed, dumpWrapped)
	{
		private readonly void* context = context;

		protected override void OnDumpNumericValue (string dumpName, string valueName, string units, ulong value)
		{
			using CString name = new CString (dumpName);
			using CString valueText = new CString (valueName);
			using CString unitsText = new CString (units);
			traceProcs.fDumpNumericValue (IntPtr.Zero, context, name.Pointer, valueText.Pointer, unitsText.Pointer, value);
		}

		protected override void OnDumpStringValue (string dumpName, string valueName, string value)
		{
			using CString name = new CString (dumpName);
			using CString valueText = new CString (valueName);
			using CString text = new CString (value);
			traceProcs.fDumpStringValue (IntPtr.Zero, context, name.Pointer, valueText.Pointer, text.Pointer);
		}
	}

	/// <summary>A text as a native string, until the end of a <c>using</c> block. Null stays null.</summary>
	private readonly ref struct CString (string text)
	{
		public void* Pointer { get; } = (void*)Marshal.StringToCoTaskMemUTF8 (text);

		public void Dispose () => Marshal.FreeCoTaskMem ((IntPtr)Pointer);
	}
}
