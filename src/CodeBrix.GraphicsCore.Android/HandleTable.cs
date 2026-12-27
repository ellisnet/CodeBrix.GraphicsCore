using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace CodeBrix.GraphicsCore.Android;

/// <summary>
/// The handles CodeBrix.GraphicsCore works with. It calls every object by an <see cref="IntPtr" />; here each one stands
/// for an object of SkiaSharp or HarfBuzzSharp.
/// </summary>
/// <remarks>
/// <para>
/// One object has one handle for as long as anything refers to it, because the main library recognizes an object by its
/// handle. A handle is counted: it starts with one reference, and the object is disposed when the last one is released.
/// A number is not given to another object afterwards, so a handle that is used too late gives an exception, not another object.
/// </para>
/// <para>
/// Which method to use depends on what the native function promises its caller:
/// </para>
/// <list type="bullet">
/// <item><description><see cref="Own(object)" />: the caller gets a reference to an object made just now, and releases it.</description></item>
/// <item><description><see cref="Own{TSource}(TSource, Func{TSource, object})" />: the same, for everything SkiaSharp may already have an
/// object for: properties, snapshots, shared defaults.</description></item>
/// <item><description><see cref="Lend" />: the caller gets no reference; the object belongs to another one and ends with it (the canvas of a surface).</description></item>
/// <item><description><see cref="GiveTo" />: the caller gives its reference away (a stream that a typeface takes over).</description></item>
/// <item><description><see cref="Borrow" />: an object that is lent to a callback, until the callback returns.</description></item>
/// <item><description><see cref="Attach" />: something that has to outlive the object and is disposed right after it.</description></item>
/// </list>
/// <para>
/// No lock is held while SkiaSharp or HarfBuzzSharp runs: disposing an object can call back into the application.
/// </para>
/// </remarks>
internal static class HandleTable
{
    private const int PageBits = 10;
    private const int PageSize = 1 << PageBits;
    private const int IndexBits = 28;
    private const int AlignmentBits = 4;

    private static readonly Lock Gate = new Lock();
    private static readonly Dictionary<object, Entry> ByValue = new Dictionary<object, Entry>(ReferenceEqualityComparer.Instance);
    private static readonly HashSet<object> Disposing = new HashSet<object>(ReferenceEqualityComparer.Instance);
    private static readonly Stack<int> FreeIndexes = new Stack<int>();

    // Read without the lock: a page never moves, and the outer array is replaced as a whole.
    private static Entry[][] pages = Array.Empty<Entry[]>();
    private static int nextIndex;
    private static int nextGeneration;

    /// <summary>The objects that have a handle at this moment. For tests and for finding a leak.</summary>
    /// <returns>The objects.</returns>
    public static object[] Objects()
    {
        lock (Gate)
        {
            object[] objects = new object[ByValue.Count];
            ByValue.Keys.CopyTo(objects, 0);
            return objects;
        }
    }

    /// <summary>A handle to an object, with one more reference, which the caller of the operation releases.</summary>
    /// <param name="value">The object, or null.</param>
    /// <returns>The handle, or zero for null.</returns>
    public static IntPtr Own(object value)
    {
        if (value == null) return IntPtr.Zero;
        SpinWait wait = default;
        while (true)
        {
            lock (Gate)
            {
                if (Disposing.Count == 0 || !Disposing.Contains(value)) return AddReference(value, disposeAtZero: true).Handle;
            }

            wait.SpinOnce();
        }
    }

    /// <summary>
    /// A handle to an object that SkiaSharp may have given out before, with one more reference. When another thread
    /// releases the last reference at this moment, SkiaSharp is asked again.
    /// </summary>
    /// <typeparam name="TSource">What the object is asked of.</typeparam>
    /// <param name="source">What the object is asked of.</param>
    /// <param name="get">Asks SkiaSharp for the object. Pass a static lambda.</param>
    /// <returns>The handle, or zero for null.</returns>
    public static IntPtr Own<TSource>(TSource source, Func<TSource, object> get)
    {
        SpinWait wait = default;
        while (true)
        {
            object value = get(source);
            if (value == null) return IntPtr.Zero;
            lock (Gate)
            {
                // An object that has a handle is alive. One that has none may have been disposed since get returned it.
                if (ByValue.ContainsKey(value) || (!Disposing.Contains(value) && !IsDisposed(value))) return AddReference(value, disposeAtZero: true).Handle;
            }

            wait.SpinOnce();
        }
    }

    /// <summary>
    /// A handle to an object that exists once in the process, such as the sRGB color space, with one more reference. Skia
    /// holds such an object itself and never frees it, so the handle never ends, however often it is released.
    /// </summary>
    /// <param name="get">Asks SkiaSharp for the object. Pass a static lambda.</param>
    /// <returns>The handle.</returns>
    public static IntPtr OwnShared(Func<object> get)
    {
        object value = get();
        lock (Gate)
        {
            Entry entry = AddReference(value, disposeAtZero: false);
            if (!entry.IsShared)
            {
                entry.IsShared = true;
                entry.References++;
            }

            return entry.Handle;
        }
    }

    /// <summary>A handle to an object that belongs to another one. The caller has no reference; the handle ends with the owner's.</summary>
    /// <param name="value">The object, or null.</param>
    /// <param name="owner">The handle of the object it belongs to.</param>
    /// <returns>The handle, or zero for null.</returns>
    public static IntPtr Lend(object value, IntPtr owner)
    {
        if (value == null) return IntPtr.Zero;
        lock (Gate)
        {
            Entry ownerEntry = Find(owner);
            if (ByValue.TryGetValue(value, out Entry entry) && entry.Owner == ownerEntry) return entry.Handle;
            entry = AddReference(value, disposeAtZero: false);
            ownerEntry.Take(entry);
            return entry.Handle;
        }
    }

    /// <summary>
    /// Passes the caller's reference on to another object, which SkiaSharp has made the owner. The handle stays valid until
    /// the owner's ends.
    /// </summary>
    /// <param name="handle">The handle that is given away.</param>
    /// <param name="owner">The new owner's handle, or zero when SkiaSharp made no new owner and disposed the object.</param>
    public static void GiveTo(IntPtr handle, IntPtr owner)
    {
        if (handle == IntPtr.Zero) return;
        lock (Gate)
        {
            Entry entry = Find(handle);
            entry.DisposeAtZero = false;
            if (owner != IntPtr.Zero)
            {
                Find(owner).Take(entry);
                return;
            }
        }

        Release(handle);
    }

    /// <summary>Gives an object a handle for the length of a callback: <c>using</c> releases it.</summary>
    /// <param name="value">The object, or null.</param>
    /// <returns>The handle and its end.</returns>
    public static BorrowedHandle Borrow(object value)
    {
        if (value == null) return default;
        lock (Gate) return new BorrowedHandle(AddReference(value, disposeAtZero: false).Handle);
    }

    /// <summary>The object behind a handle.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <param name="handle">The handle, or zero.</param>
    /// <returns>The object, or null for zero.</returns>
    /// <exception cref="ObjectDisposedException">The handle was released.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Get<T>(IntPtr handle)
        where T : class
        => handle == IntPtr.Zero ? null : (T)Find(handle).Value;

    /// <summary>The handle an object has already. The caller gets no reference.</summary>
    /// <param name="value">The object, or null.</param>
    /// <returns>The handle, or zero when the object has none.</returns>
    public static IntPtr Find(object value)
    {
        if (value == null) return IntPtr.Zero;
        lock (Gate) return ByValue.TryGetValue(value, out Entry entry) ? entry.Handle : IntPtr.Zero;
    }

    /// <summary>The handle of the object that one belongs to.</summary>
    /// <param name="handle">The handle.</param>
    /// <returns>The owner's handle, or zero.</returns>
    public static IntPtr Owner(IntPtr handle)
    {
        lock (Gate) return Find(handle).Owner?.Handle ?? IntPtr.Zero;
    }

    /// <summary>Adds something to a handle that is disposed right after its object. A handle has one of these at most.</summary>
    /// <param name="handle">The handle.</param>
    /// <param name="companion">What is disposed after the object.</param>
    public static void Attach(IntPtr handle, IDisposable companion)
    {
        Entry entry = Find(handle);
        if (Interlocked.CompareExchange(ref entry.Companion, companion, null) != null) throw new InvalidOperationException("The object already has a companion.");
    }

    /// <summary>What <see cref="Attach" /> added to a handle.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <param name="handle">The handle, or zero.</param>
    /// <returns>The companion, or null when there is none of this type.</returns>
    public static T Companion<T>(IntPtr handle)
        where T : class
        => handle == IntPtr.Zero ? null : Find(handle).Companion as T;

    /// <summary>Exchanges the objects behind two handles.</summary>
    /// <param name="first">A handle.</param>
    /// <param name="second">Another handle.</param>
    public static void Swap(IntPtr first, IntPtr second)
    {
        lock (Gate)
        {
            Entry one = Find(first);
            Entry other = Find(second);
            (one.Value, other.Value) = (other.Value, one.Value);
            ByValue[one.Value] = one;
            ByValue[other.Value] = other;
        }
    }

    /// <summary>
    /// Puts another object behind a handle and disposes the old one. For native functions that fill an object the caller
    /// made, where the SkiaSharp object cannot be changed.
    /// </summary>
    /// <param name="handle">The handle.</param>
    /// <param name="value">The new object, made just now.</param>
    public static void Replace(IntPtr handle, object value)
    {
        object old;
        lock (Gate)
        {
            Entry entry = Find(handle);
            old = entry.Value;
            ByValue.Remove(old);
            entry.Value = value;
            ByValue.Add(value, entry);
        }

        (old as IDisposable)?.Dispose();
    }

    /// <summary>Adds a reference to a handle.</summary>
    /// <param name="handle">The handle, or zero.</param>
    public static void AddReference(IntPtr handle)
    {
        if (handle == IntPtr.Zero) return;
        lock (Gate) Find(handle).References++;
    }

    /// <summary>Releases a reference. With the last one, the object is disposed and the handle ends.</summary>
    /// <param name="handle">The handle, or zero.</param>
    public static void Release(IntPtr handle) => Release(handle, dispose: true);

    /// <summary>
    /// Releases a reference, and leaves the object alone when it was the last one: it now belongs to somebody else.
    /// </summary>
    /// <param name="handle">The handle.</param>
    /// <returns>True when it was the last reference and the handle has ended.</returns>
    public static bool ReleaseUndisposed(IntPtr handle) => Release(handle, dispose: false);

    private static bool Release(IntPtr handle, bool dispose)
    {
        if (handle == IntPtr.Zero) return false;
        object value;
        IDisposable disposable;
        IDisposable companion;
        Entry[] belongings;
        lock (Gate)
        {
            Entry entry = Find(handle);
            if (entry.IsShared && entry.References == 1) return false;
            if (--entry.References > 0) return false;
            value = entry.Value;
            disposable = dispose && entry.DisposeAtZero ? value as IDisposable : null;
            companion = entry.Companion;
            belongings = entry.LeaveOwnerAndBelongings();
            Remove(entry);
            if (disposable != null) Disposing.Add(value);
        }

        try
        {
            disposable?.Dispose();
        }
        finally
        {
            if (disposable != null)
            {
                lock (Gate) Disposing.Remove(value);
            }

            // What belonged to the object ended with it. A belonging the main library also has a reference to lives on.
            foreach (Entry belonging in belongings) Release(belonging.Handle);
            companion?.Dispose();
        }

        return true;
    }

    /// <summary>
    /// How many references the main library holds to a handle. SkiaSharp's own references to the native object (a paint
    /// that holds a shader) are not known here and not counted.
    /// </summary>
    /// <param name="handle">The handle.</param>
    /// <returns>The number.</returns>
    public static int ReferenceCount(IntPtr handle)
    {
        lock (Gate) return Find(handle).References;
    }

    private static Entry AddReference(object value, bool disposeAtZero)
    {
        if (!ByValue.TryGetValue(value, out Entry entry))
        {
            int index = FreeIndexes.Count > 0 ? FreeIndexes.Pop() : nextIndex++;
            if ((index >> PageBits) == pages.Length)
            {
                Entry[][] more = new Entry[pages.Length + 1][];
                pages.CopyTo(more, 0);
                more[^1] = new Entry[PageSize];
                Volatile.Write(ref pages, more);
            }

            nextGeneration = (nextGeneration + 1) & int.MaxValue;
            entry = new Entry(value, (nint)((((long)nextGeneration << IndexBits) | (uint)(index + 1)) << AlignmentBits), index);
            Volatile.Write(ref pages[index >> PageBits][index & (PageSize - 1)], entry);
            ByValue.Add(value, entry);
        }

        entry.References++;
        entry.DisposeAtZero |= disposeAtZero;
        return entry;
    }

    private static void Remove(Entry entry)
    {
        Volatile.Write(ref pages[entry.Index >> PageBits][entry.Index & (PageSize - 1)], null);
        ByValue.Remove(entry.Value);
        FreeIndexes.Push(entry.Index);
    }

    private static Entry Find(IntPtr handle)
    {
        long index = (((long)handle >> AlignmentBits) & ((1L << IndexBits) - 1)) - 1;
        Entry[][] current = Volatile.Read(ref pages);
        if ((ulong)(index >> PageBits) < (ulong)current.Length)
        {
            Entry entry = Volatile.Read(ref current[index >> PageBits][index & (PageSize - 1)]);
            if (entry != null && entry.Handle == handle) return entry;
        }

        throw new ObjectDisposedException(null, "CodeBrix.GraphicsCore.Android: no object has the handle 0x" + handle.ToString("x") + ". It was disposed.");
    }

    // A SkiaSharp or HarfBuzzSharp object that was disposed has no native object any more.
    private static bool IsDisposed(object value) => value switch
    {
        SkiaSharp.SKNativeObject skia => skia.Handle == IntPtr.Zero,
        HarfBuzzSharp.NativeObject harfBuzz => harfBuzz.Handle == IntPtr.Zero,
        _ => false,
    };

    /// <summary>A handle that ends with a <c>using</c> block.</summary>
    /// <param name="handle">The handle.</param>
    internal readonly ref struct BorrowedHandle(IntPtr handle)
    {
        /// <summary>The handle.</summary>
        public IntPtr Handle { get; } = handle;

        /// <summary>Releases the handle.</summary>
        public void Dispose() => Release(Handle);
    }

    private sealed class Entry(object value, IntPtr handle, int index)
    {
        private List<Entry> belongings;

        /// <summary>See <see cref="Attach" />.</summary>
        public IDisposable Companion;

        public object Value { get; set; } = value;

        public IntPtr Handle { get; } = handle;

        public int Index { get; } = index;

        public int References { get; set; }

        public bool DisposeAtZero { get; set; }

        public bool IsShared { get; set; }

        public Entry Owner { get; private set; }

        public void Take(Entry belonging)
        {
            belonging.Owner?.belongings.Remove(belonging);
            belonging.Owner = this;
            (belongings ??= new List<Entry>()).Add(belonging);
        }

        public Entry[] LeaveOwnerAndBelongings()
        {
            Owner?.belongings.Remove(this);
            Owner = null;
            if (belongings == null) return Array.Empty<Entry>();
            Entry[] left = belongings.ToArray();
            foreach (Entry belonging in left) belonging.Owner = null;
            belongings = null;
            return left;
        }
    }
}
