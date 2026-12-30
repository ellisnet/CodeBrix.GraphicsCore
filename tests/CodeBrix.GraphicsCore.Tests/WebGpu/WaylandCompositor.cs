using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;

namespace CodeBrix.GraphicsCore.WebGpu.Native.Tests;

/// <summary>
/// The smallest Wayland compositor a software Vulkan driver presents to, inside the test process: it shows nothing, and a
/// test can make it hold back the buffers of the window, as real ones do for a window that nobody sees. It needs
/// libwayland-client and no Wayland session.
/// </summary>
internal sealed unsafe class WaylandCompositor : IDisposable
{
    private const string C = "libc";
    private const string Client = "libwayland-client.so.0";

    // Object 1 is the display. The global objects of this compositor, by the names it gives them.
    private const uint CompositorName = 1;
    private const uint SharedMemoryName = 2;
    private const uint CompositorVersion = 4;

    private readonly object gate = new object();
    private readonly Dictionary<uint, Kind> objects = new Dictionary<uint, Kind> { [1] = Kind.Display };
    private readonly List<uint> held = new List<uint>();
    private readonly List<uint> callbacks = new List<uint>();
    private readonly Thread thread;
    private readonly int socket;
    private readonly IntPtr registry;
    private readonly IntPtr compositor;
    private uint attached;
    private bool holds;

    private WaylandCompositor(int own, int clients)
    {
        socket = own;
        thread = new Thread(Run) { IsBackground = true, Name = "Wayland compositor" };
        thread.Start();
        Display = wl_display_connect_to_fd(clients);
        IntPtr library = NativeLibrary.Load(Client);
        ulong* arguments = stackalloc ulong[4];
        arguments[0] = 0;
        registry = wl_proxy_marshal_array_constructor(Display, 1, arguments, NativeLibrary.GetExport(library, "wl_registry_interface"));
        IntPtr kind = NativeLibrary.GetExport(library, "wl_compositor_interface");
        arguments[0] = CompositorName;
        arguments[1] = *(ulong*)kind; // its name, the first member of wl_interface
        arguments[2] = CompositorVersion;
        arguments[3] = 0;
        compositor = wl_proxy_marshal_array_constructor_versioned(registry, 0, arguments, kind, CompositorVersion);
        arguments[0] = 0;
        Surface = wl_proxy_marshal_array_constructor(compositor, 0, arguments, NativeLibrary.GetExport(library, "wl_surface_interface"));
        wl_display_roundtrip(Display);
    }

    private enum Kind
    {
        Display,
        Registry,
        Compositor,
        SharedMemory,
        Pool,
        Buffer,
        Surface,
        Other,
    }

    /// <summary>The client's <c>wl_display</c>.</summary>
    public IntPtr Display { get; }

    /// <summary>The client's window, a <c>wl_surface</c>.</summary>
    public IntPtr Surface { get; }

    /// <summary>The frames that were presented.</summary>
    public int Frames { get; private set; }

    /// <summary>Starts a compositor with one client.</summary>
    /// <returns>The compositor, or null where there is no libwayland-client.</returns>
    public static WaylandCompositor TryStart()
    {
        if (!OperatingSystem.IsLinux() || !NativeLibrary.TryLoad(Client, out _)) return null;
        int* sockets = stackalloc int[2];
        return socketpair(1 /* AF_UNIX */, 1 /* SOCK_STREAM */, 0, sockets) == 0 ? new WaylandCompositor(sockets[0], sockets[1]) : null;
    }

    /// <summary>From now on no buffer is given back, not for longer than the given time: then a test fails instead of hanging.</summary>
    /// <param name="atMost">The longest time.</param>
    public void HoldBuffers(TimeSpan atMost)
    {
        lock (gate) holds = true;
        new Timer(_ => GiveBuffersBack()).Change(atMost, Timeout.InfiniteTimeSpan);
    }

    /// <summary>Gives back the buffers that were held.</summary>
    public void GiveBuffersBack()
    {
        lock (gate)
        {
            holds = false;
            foreach (uint buffer in held) Send(buffer, 0); // wl_buffer.release
            held.Clear();
        }
    }

    /// <summary>Destroys the window and ends the connection.</summary>
    public void Dispose()
    {
        wl_proxy_destroy(Surface);
        wl_proxy_destroy(compositor);
        wl_proxy_destroy(registry);
        wl_display_disconnect(Display);
        thread.Join();
        lock (gate) close(socket);
    }

    private void Run()
    {
        byte[] pending = new byte[1 << 16];
        int length = 0;
        while (true)
        {
            nint count;
            fixed (byte* start = &pending[length]) count = read(socket, start, (nuint)(pending.Length - length)); // file descriptors that come along are closed
            if (count <= 0) return;
            length += (int)count;
            int at = 0;
            while (length - at >= 8)
            {
                uint size = BitConverter.ToUInt32(pending, at + 4) >> 16;
                if (length - at < size) break;
                uint[] arguments = new uint[(size - 8) / 4];
                System.Buffer.BlockCopy(pending, at + 8, arguments, 0, arguments.Length * 4);
                lock (gate) Handle(BitConverter.ToUInt32(pending, at), BitConverter.ToUInt32(pending, at + 4) & 0xFFFF, arguments);
                at += (int)size;
            }

            System.Buffer.BlockCopy(pending, at, pending, 0, length - at);
            length -= at;
        }
    }

    // The requests by their numbers in wayland.xml. What is not here needs no answer.
    private void Handle(uint id, uint request, uint[] arguments)
    {
        switch (objects.GetValueOrDefault(id, Kind.Other), request)
        {
            case (Kind.Display, 0): // sync
                Send(arguments[0], 0, 0u);
                Send(1, 1, arguments[0]);
                break;
            case (Kind.Display, 1): // get_registry
                objects[arguments[0]] = Kind.Registry;
                Send(arguments[0], 0, CompositorName, "wl_compositor", CompositorVersion);
                Send(arguments[0], 0, SharedMemoryName, "wl_shm", 1u);
                break;
            case (Kind.Registry, 0): // bind: name, interface, version, new object
                uint made = arguments[^1];
                objects[made] = arguments[0] == CompositorName ? Kind.Compositor : Kind.SharedMemory;
                if (arguments[0] != SharedMemoryName) break;
                Send(made, 0, 0u); // argb8888
                Send(made, 0, 1u); // xrgb8888
                break;
            case (Kind.Compositor, 0):
                objects[arguments[0]] = Kind.Surface;
                break;
            case (Kind.SharedMemory, 0):
                objects[arguments[0]] = Kind.Pool;
                break;
            case (Kind.Pool, 0):
                objects[arguments[0]] = Kind.Buffer;
                break;
            case (Kind.Pool, 1):
            case (Kind.Buffer, 0):
            case (Kind.Surface, 0): // destroy
                objects.Remove(id);
                held.Remove(id);
                if (attached == id) attached = 0;
                Send(1, 1, id);
                break;
            case (Kind.Surface, 1): // attach
                attached = arguments[0];
                break;
            case (Kind.Surface, 3): // frame
                callbacks.Add(arguments[0]);
                break;
            case (Kind.Surface, 6): // commit
                Commit();
                break;
        }
    }

    // The next frame may always be drawn; only the buffers are held back.
    private void Commit()
    {
        if (attached != 0)
        {
            Frames++;
            if (holds) held.Add(attached);
            else Send(attached, 0); // wl_buffer.release
            attached = 0;
        }

        foreach (uint callback in callbacks)
        {
            Send(callback, 0, (uint)Environment.TickCount);
            Send(1, 1, callback);
        }

        callbacks.Clear();
    }

    private void Send(uint id, uint number, params object[] arguments)
    {
        List<byte> message = new List<byte>();
        foreach (object argument in arguments)
        {
            if (argument is string text)
            {
                message.AddRange(BitConverter.GetBytes((uint)text.Length + 1));
                message.AddRange(System.Text.Encoding.ASCII.GetBytes(text));
                do message.Add(0);
                while (message.Count % 4 != 0);
            }
            else
            {
                message.AddRange(BitConverter.GetBytes((uint)argument));
            }
        }

        message.InsertRange(0, BitConverter.GetBytes(((uint)(message.Count + 8) << 16) | number));
        message.InsertRange(0, BitConverter.GetBytes(id));
        fixed (byte* start = message.ToArray()) send(socket, start, (nuint)message.Count, 0x4000 /* MSG_NOSIGNAL */);
    }

    [DllImport(C)]
    private static extern int socketpair(int domain, int type, int protocol, int* sockets);

    [DllImport(C)]
    private static extern nint read(int file, byte* buffer, nuint count);

    [DllImport(C)]
    private static extern nint send(int socket, byte* buffer, nuint count, int flags);

    [DllImport(C)]
    private static extern int close(int file);

    [DllImport(Client)]
    private static extern IntPtr wl_display_connect_to_fd(int file);

    [DllImport(Client)]
    private static extern int wl_display_roundtrip(IntPtr display);

    [DllImport(Client)]
    private static extern void wl_display_disconnect(IntPtr display);

    [DllImport(Client)]
    private static extern IntPtr wl_proxy_marshal_array_constructor(IntPtr proxy, uint request, ulong* arguments, IntPtr kind);

    [DllImport(Client)]
    private static extern IntPtr wl_proxy_marshal_array_constructor_versioned(IntPtr proxy, uint request, ulong* arguments, IntPtr kind, uint version);

    [DllImport(Client)]
    private static extern void wl_proxy_destroy(IntPtr proxy);
}
