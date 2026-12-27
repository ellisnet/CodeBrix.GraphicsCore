using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using HB = HarfBuzzSharp;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// The handles of languages. HarfBuzz has one object for a language and never frees it, and the main library compares
/// languages by it. HarfBuzzSharp makes a new object each time, so the first one for each native object is kept here.
/// </summary>
internal static unsafe class Languages
{
    private static readonly Lock Gate = new Lock();
    private static readonly Dictionary<IntPtr, Entry> ByNativeObject = new Dictionary<IntPtr, Entry>();

    /// <summary>The absence of a language, which HarfBuzzSharp takes as an object without a native one.</summary>
    public static HB.Language None { get; } = new HB.Language("");

    /// <summary>The handle of a language, always the same one for the same language. It never ends.</summary>
    /// <param name="language">The language.</param>
    /// <returns>The handle, or zero for the absence of a language.</returns>
    public static IntPtr HandleOf(HB.Language language)
    {
        if (language.Handle == IntPtr.Zero) return IntPtr.Zero;
        lock (Gate)
        {
            if (!ByNativeObject.TryGetValue(language.Handle, out Entry entry))
            {
                entry = new Entry(HandleTable.OwnShared(() => language));
                ByNativeObject.Add(language.Handle, entry);
            }

            // An object that was read from a buffer has no name; one that was made from a name has.
            if (language.Name != null) entry.Name ??= new NativeText(language.Name);
            return entry.Handle;
        }
    }

    /// <summary>The name of a language as UTF-8, closed with a zero. It is never freed.</summary>
    /// <param name="language">The language.</param>
    /// <returns>The name, or null when no object with a name was made for the language.</returns>
    public static void* NameOf(HB.Language language)
    {
        lock (Gate)
        {
            Entry entry = ByNativeObject[language.Handle];
            if (entry.Name == null)
            {
                // The default language, which HarfBuzz makes from the locale of the C library ("C" or the one of
                // the system) without telling its name. A name is right when it leads to the same native object.
                foreach (string name in new[] { "c", CultureInfo.CurrentCulture.Name, CultureInfo.InstalledUICulture.Name })
                {
                    HB.Language candidate = new HB.Language(name);
                    if (candidate.Handle != language.Handle) continue;
                    entry.Name = new NativeText(candidate.Name);
                    break;
                }
            }

            return entry.Name != null ? entry.Name.Pointer : null;
        }
    }

    private sealed class Entry(IntPtr handle)
    {
        public IntPtr Handle { get; } = handle;

        public NativeText Name { get; set; }
    }
}
