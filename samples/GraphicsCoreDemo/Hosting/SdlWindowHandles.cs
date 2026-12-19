using System;
using CodeBrix.GraphicsCore.Graphics3D;
using CodeBrix.Sdl3;
using static CodeBrix.Sdl3.SDL3;

namespace GraphicsCoreDemo.Hosting;

/// <summary>
/// Turns an SDL window into the native handles <see cref="GraphicsContext.CreateWindowSurface" /> needs, read from the
/// window's SDL properties (<c>SDL_GetWindowProperties</c>): an X11 display and window id, or a Wayland display and
/// surface. SDL only opens the window; Dawn creates the WebGPU surface on those handles (SDL never links Dawn).
/// </summary>
internal static unsafe class SdlWindowHandles
{
    /// <summary>Reads the window's native handles.</summary>
    /// <param name="window">The window.</param>
    /// <returns>The source.</returns>
    /// <exception cref="InvalidOperationException">The video driver is not x11 or wayland, or a handle is missing.</exception>
    public static NativeWindowSource From(SDL_Window* window)
    {
        string driver = SDL_GetCurrentVideoDriver() ?? string.Empty;
        SDL_PropertiesID properties = SDL_GetWindowProperties(window);
        switch (driver)
        {
            case "x11":
            {
                IntPtr display = SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_X11_DISPLAY_POINTER, IntPtr.Zero);
                long id = SDL_GetNumberProperty(properties, SDL_PROP_WINDOW_X11_WINDOW_NUMBER, 0);
                if (display == IntPtr.Zero || id == 0) throw new InvalidOperationException("SDL reported no X11 display or window.");
                return NativeWindowSource.FromXlib(display, (ulong)id);
            }

            case "wayland":
            {
                IntPtr display = SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_WAYLAND_DISPLAY_POINTER, IntPtr.Zero);
                IntPtr surface = SDL_GetPointerProperty(properties, SDL_PROP_WINDOW_WAYLAND_SURFACE_POINTER, IntPtr.Zero);
                if (display == IntPtr.Zero || surface == IntPtr.Zero) throw new InvalidOperationException("SDL reported no Wayland display or surface.");
                return NativeWindowSource.FromWayland(display, surface);
            }

            default:
                throw new InvalidOperationException("The SDL video driver '" + driver + "' is not supported by this sample (x11 and wayland are).");
        }
    }
}
