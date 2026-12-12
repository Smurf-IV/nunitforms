using System;
using System.Runtime.InteropServices;

namespace NUnit.WinForms.Util;

[Flags]
internal enum PointerFlags : uint
{
    InRange = 0x00000002,
    InContact = 0x00000004,
    Down = 0x00010000,
    Update = 0x00020000,
    Up = 0x00040000
}

[Flags]
internal enum TouchMask : uint
{
    ContactArea = 0x00000001,
    Orientation = 0x00000002,
    Pressure = 0x00000004
}

[StructLayout(LayoutKind.Sequential)]
internal struct NativePoint
{
    internal int X;
    internal int Y;

    internal NativePoint(int x, int y)
    {
        X = x;
        Y = y;
    }
}

[StructLayout(LayoutKind.Sequential)]
internal struct NativeRect
{
    internal int Left;
    internal int Top;
    internal int Right;
    internal int Bottom;
}

[StructLayout(LayoutKind.Sequential)]
internal struct PointerInfo
{
    internal uint PointerType;
    internal uint PointerId;
    internal uint FrameId;
    internal PointerFlags PointerFlags;
    internal IntPtr SourceDevice;
    internal IntPtr HwndTarget;
    internal NativePoint PixelLocation;
    internal NativePoint HimetricLocation;
    internal NativePoint PixelLocationRaw;
    internal NativePoint HimetricLocationRaw;
    internal uint Time;
    internal uint HistoryCount;
    internal int InputData;
    internal uint KeyStates;
    internal ulong PerformanceCount;
    internal uint ButtonChangeType;
}

[StructLayout(LayoutKind.Sequential)]
internal struct PointerTouchInfo
{
    internal PointerInfo PointerInfo;
    internal uint TouchFlags;
    internal TouchMask TouchMask;
    internal NativeRect Contact;
    internal NativeRect ContactRaw;
    internal uint Orientation;
    internal uint Pressure;
}

internal static class TouchInterop
{
    internal const uint PointerTypeTouch = 2;
    internal const uint TouchFeedbackNone = 3;
    internal const uint TouchFlagsNone = 0;
    internal const uint MaximumTouchCount = 10;
    internal const uint TouchPressure = 512;
    internal const uint TouchOrientation = 0;
    internal const int ErrorNotSupported = 50;
    internal const int ErrorCallNotImplemented = 120;
    internal const int PointerIdMaximum = 0xFFFF;

    [DllImport("user32.dll", SetLastError = true, ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool InitializeTouchInjection(uint maxCount, uint feedbackMode);

    [DllImport("user32.dll", SetLastError = true, ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool InjectTouchInput(uint count, [In] PointerTouchInfo[] contacts);
}
