using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;
using Xunit;
using Gpu = CodeBrix.GraphicsCore.WebGpu.Native.WebGpu;

namespace CodeBrix.GraphicsCore.Android.Tests.GpuSharing;

/// <summary>A real Xlib window that is never shown, for a surface to present to: Linux with an X display only.</summary>
internal sealed unsafe class XlibWindow : IDisposable
{
    private const string Library = "libX11.so.6";
    private readonly IntPtr display;
    private readonly nuint window;

    private XlibWindow(IntPtr display)
    {
        this.display = display;
        window = XCreateSimpleWindow(display, XDefaultRootWindow(display), 0, 0, 256, 128, 0, 0, 0);
        XSync(display, 0);
    }

    /// <summary>Opens a window of 256 by 128 pixels, or skips the test with the reason.</summary>
    /// <returns>The window.</returns>
    public static XlibWindow OpenOrSkip()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux() && !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DISPLAY")), "Needs Linux with an X display (DISPLAY).");
        IntPtr display = IntPtr.Zero;
        try
        {
            display = XOpenDisplay(IntPtr.Zero);
        }
        catch (DllNotFoundException)
        {
            // No Xlib: the same as no display.
        }

        Assert.SkipWhen(display == IntPtr.Zero, "XOpenDisplay failed (no X server reachable).");
        return new XlibWindow(display);
    }

    /// <summary>Creates a surface over the window.</summary>
    /// <param name="instance">The instance.</param>
    /// <returns>The surface.</returns>
    public Surface CreateSurface(Instance instance)
    {
        SurfaceSourceXlibWindow source = new SurfaceSourceXlibWindow { Display = (void*)display, Window = window };
        source.Chain.SType = SurfaceSourceXlibWindow.StructType;
        SurfaceDescriptor descriptor = new SurfaceDescriptor { NextInChain = &source.Chain };
        return Gpu.InstanceCreateSurface(instance, &descriptor);
    }

    /// <summary>Changes the window's size.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public void Resize(uint width, uint height)
    {
        XResizeWindow(display, window, width, height);
        XSync(display, 0);
    }

    /// <summary>Destroys the window and closes the display.</summary>
    public void Dispose()
    {
        XDestroyWindow(display, window);
        XCloseDisplay(display);
    }

    [DllImport(Library)]
    private static extern IntPtr XOpenDisplay(IntPtr name);

    [DllImport(Library)]
    private static extern nuint XDefaultRootWindow(IntPtr display);

    [DllImport(Library)]
    private static extern nuint XCreateSimpleWindow(IntPtr display, nuint parent, int x, int y, uint width, uint height, uint borderWidth, nuint border, nuint background);

    [DllImport(Library)]
    private static extern int XResizeWindow(IntPtr display, nuint window, uint width, uint height);

    [DllImport(Library)]
    private static extern int XSync(IntPtr display, int discard);

    [DllImport(Library)]
    private static extern int XDestroyWindow(IntPtr display, nuint window);

    [DllImport(Library)]
    private static extern int XCloseDisplay(IntPtr display);
}
