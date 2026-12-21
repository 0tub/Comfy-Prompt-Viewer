using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls;

namespace ComfyPromptViewer;

// Avalonia's X11 windows have an alpha channel and never say they are solid, so the compositor redraws every
// window underneath for each frame. With a few open behind the gallery, scrolling fell from 180 to 90 fps.
internal static class X11OpaqueRegion
{
    private const nint XaCardinal = 6;
    private const int Format32 = 32;
    private const int PropModeReplace = 0;

    public static void Track(Window window)
    {
        if (!OperatingSystem.IsLinux() || window.TryGetPlatformHandle() is not { HandleDescriptor: "XID" } handle)
        {
            return;
        }

        var display = XOpenDisplay(0);
        var property = XInternAtom(display, "_NET_WM_OPAQUE_REGION", false);

        void Update()
        {
            var size = PixelSize.FromSize(window.ClientSize, window.RenderScaling);
            // Xlib takes 32-bit properties as an array of C longs.
            nint[] region = [0, 0, size.Width, size.Height];
            XChangeProperty(display, handle.Handle, property, XaCardinal, Format32, PropModeReplace, region, region.Length);
            XFlush(display);
        }

        window.Resized += (_, _) => Update();
        window.ScalingChanged += (_, _) => Update();
        window.Closed += (_, _) => XCloseDisplay(display);
        Update();
    }

    [DllImport("libX11.so.6")]
    private static extern nint XOpenDisplay(nint name);

    [DllImport("libX11.so.6")]
    private static extern int XCloseDisplay(nint display);

    [DllImport("libX11.so.6")]
    private static extern nint XInternAtom(nint display, string name, bool onlyIfExists);

    [DllImport("libX11.so.6")]
    private static extern int XChangeProperty(
        nint display, nint window, nint property, nint type, int format, int mode, nint[] data, int elementCount);

    [DllImport("libX11.so.6")]
    private static extern int XFlush(nint display);
}
