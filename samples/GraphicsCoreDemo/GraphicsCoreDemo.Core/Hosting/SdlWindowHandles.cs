using System;
using CodeBrix.GraphicsCore.Graphics3D;
using CodeBrix.Sdl3;
using static CodeBrix.Sdl3.SDL3;

namespace GraphicsCoreDemo.Hosting;

/// <summary>
/// Turns an SDL window into the native handles <see cref="GraphicsContext.CreateWindowSurface" /> needs, read from the
/// window's SDL properties by CodeBrix.Sdl3's <see cref="SDLNativeWindowHandles" />: an X11 display and window id, a
/// Wayland display and surface, or a Win32 window's HINSTANCE and HWND. On macOS the surface is made on the
/// <c>CAMetalLayer</c> of the window's Metal view (<c>SDL_Metal_CreateView</c> and <c>SDL_Metal_GetLayer</c>, called by
/// <see cref="LiveRunner" />) instead of on the <c>NSWindow</c>. SDL only opens the window; Dawn creates the WebGPU
/// surface on those handles (SDL never links Dawn).
/// </summary>
internal static unsafe class SdlWindowHandles
{
    /// <summary>Reads the window's native handles.</summary>
    /// <param name="window">The window.</param>
    /// <param name="metalLayer">macOS: the <c>CAMetalLayer</c> of the window's Metal view; elsewhere <see cref="IntPtr.Zero" />.</param>
    /// <returns>The source.</returns>
    /// <exception cref="InvalidOperationException">The video driver is not x11, wayland, windows or cocoa, or a handle is missing.</exception>
    public static NativeWindowSource From(SDL_Window* window, IntPtr metalLayer)
    {
        SDLNativeWindowHandles handles = SDLNativeWindowHandles.FromWindow(window);
        switch (handles.System)
        {
            case SDLNativeWindowSystem.X11:
                if (!handles.IsAvailable) throw new InvalidOperationException("SDL reported no X11 display or window.");
                return NativeWindowSource.FromXlib(handles.X11Display, handles.X11Window);

            case SDLNativeWindowSystem.Wayland:
                if (!handles.IsAvailable) throw new InvalidOperationException("SDL reported no Wayland display or surface.");
                return NativeWindowSource.FromWayland(handles.WaylandDisplay, handles.WaylandSurface);

            case SDLNativeWindowSystem.Windows:
                if (!handles.IsAvailable) throw new InvalidOperationException("SDL reported no Win32 window.");
                return NativeWindowSource.FromWin32(handles.Win32Instance, handles.Win32Hwnd);

            case SDLNativeWindowSystem.Cocoa:
                if (metalLayer == IntPtr.Zero) throw new InvalidOperationException("The window has no Metal layer (the macOS head makes one).");
                return NativeWindowSource.FromMetalLayer(metalLayer);

            default:
                throw new InvalidOperationException("The SDL video driver '" + SDL_GetCurrentVideoDriver() + "' is not supported by this sample (x11, wayland, windows and cocoa are).");
        }
    }
}
