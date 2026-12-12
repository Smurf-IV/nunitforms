#region Copyright (c) 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2026-2026 Smurf.IV
' All rights reserved.
'
' Redistribution and use in source and binary forms, with or without modification, are permitted provided
' that the following conditions are met:
'
' * Redistributions of source code must retain the above copyright notice, this list of conditions and the
' 	following disclaimer.
'
' * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and
' 	the following disclaimer in the documentation and/or other materials provided with the distribution.
'
' * Neither the name of the author nor the names of its contributors may be used to endorse or
' 	promote products derived from this software without specific prior written permission.
'
' THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED
' WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A
' PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR
' ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
' LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
' INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
' OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN
' IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
'
' ******************************************************************************************************************/

#endregion

using System;
using System.Runtime.InteropServices;

namespace NUnit.WinForms.Win32Interop;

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

}
