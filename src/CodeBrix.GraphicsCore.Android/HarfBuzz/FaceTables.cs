using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>A face whose tables come from a function of the main library.</summary>
/// <param name="function">The function. It returns a blob with a reference that the face releases.</param>
/// <param name="context">What it gets as its last argument.</param>
internal sealed unsafe class FaceTables(void* function, void* context)
{
    // The table that a function returned last on this thread: the native blob HarfBuzz got, and the handle it stands for.
    [ThreadStatic]
    private static IntPtr lastNativeBlob;

    [ThreadStatic]
    private static IntPtr lastBlob;

    private readonly void* function = function;
    private readonly void* context = context;

    /// <summary>The handle of the face.</summary>
    public IntPtr Face { get; set; }

    /// <summary>Asks the function for a table. HarfBuzz calls this on any thread.</summary>
    /// <param name="face">HarfBuzzSharp's object for the face.</param>
    /// <param name="tag">The table.</param>
    /// <returns>The table, or null when there is none.</returns>
    public HB.Blob GetTable(HB.Face face, HB.Tag tag)
    {
        IntPtr handle = ((delegate* unmanaged[Cdecl]<IntPtr, uint, void*, IntPtr>)function)(Face, tag, context);
        HB.Blob blob = HandleTable.Get<HB.Blob>(handle);
        if (blob == null) return null;
        if (blob.Length == 0)
        {
            HandleTable.Release(handle);
            return null;
        }

        // HarfBuzz releases the native object of the blob it gets. The reference this function received is one to the
        // handle, so HarfBuzz gets a blob of its own on the same memory, whose end releases the handle.
        void* data = Unsafe.AsPointer(ref MemoryMarshal.GetReference(blob.AsSpan()));
        HB.Blob table = new HB.Blob((IntPtr)data, blob.Length, HB.MemoryMode.ReadOnly, () => HandleTable.Release(handle));
        (lastNativeBlob, lastBlob) = (table.Handle, handle);
        return table;
    }

    /// <summary>A table of any face. The caller gets a reference.</summary>
    /// <param name="face">The face.</param>
    /// <param name="tag">The table.</param>
    /// <returns>The handle of the table: the one the function returned, when the tables come from a function.</returns>
    public static IntPtr Reference(HB.Face face, HB.Tag tag)
    {
        lastNativeBlob = IntPtr.Zero;
        HB.Blob table = face.ReferenceTable(tag);
        IntPtr handle;
        if (lastNativeBlob != IntPtr.Zero && table.Handle == lastNativeBlob)
        {
            handle = lastBlob;
            HandleTable.AddReference(handle);
        }
        else if (table.Handle == HB.Blob.Empty.Handle)
        {
            handle = HandleTable.OwnShared(static () => HB.Blob.Empty);
        }
        else
        {
            return HandleTable.Own(table);
        }

        table.Dispose();
        return handle;
    }
}
