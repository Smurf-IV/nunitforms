using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NUnit.WinForms.Test;

internal sealed class TouchResponseButton : Button
{
    private const int WmTouch = 0x0240;
    private const int WmGesture = 0x0119;
    private const int WmGestureNotify = 0x011A;
    private const uint GestureIdPressAndTap = 7;
    private const int WmPointerFirst = 0x0245;
    private const int WmPointerLast = 0x024F;
    private const uint GestureConfigAllGestures = 1;
    private const uint TouchWindowFlagFineTouch = 1;

    private readonly List<string> _responses = new();
    private readonly bool _registerTouchMessages;
    private readonly HashSet<IntPtr> _registeredTouchWindows = new();

    internal TouchResponseButton(bool registerTouchMessages = false)
    {
        _registerTouchMessages = registerTouchMessages;
    }

    internal int ClickCount { get; private set; }
    internal int MouseDownCount { get; private set; }
    internal int MouseMoveCount { get; private set; }
    internal int MouseUpCount { get; private set; }
    internal int PointerMessageCount { get; private set; }
    internal int TouchFrameCount { get; private set; }
    internal int TouchContactCount { get; private set; }
    internal int GestureNotifyCount { get; private set; }
    internal int GestureMessageCount { get; private set; }
    internal int PressAndTapCount { get; private set; }
    internal int NativeReadFailureCount { get; private set; }
    internal bool WasFocusedWhenInputArrived { get; private set; }
    internal bool RegistersTouchMessages => _registerTouchMessages;

    internal string ResponseSummary =>
        $"Click={ClickCount}, MouseDown={MouseDownCount}, MouseMove={MouseMoveCount}, MouseUp={MouseUpCount}, " +
        $"PointerMessages={PointerMessageCount}, TouchFrames={TouchFrameCount}, TouchContacts={TouchContactCount}, " +
        $"GestureNotify={GestureNotifyCount}, GestureMessages={GestureMessageCount}, PressAndTap={PressAndTapCount}, " +
        $"FocusedWhenInput={WasFocusedWhenInputArrived}, NativeReadFailures={NativeReadFailureCount}; " +
        string.Join(" | ", _responses);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        RegisterNativeWindow(Handle);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnregisterNativeWindow(Handle);
        base.OnHandleDestroyed(e);
    }

    internal void RegisterNativeWindow(IntPtr window)
    {
        if (_registerTouchMessages)
        {
            if (!RegisterTouchWindow(window, TouchWindowFlagFineTouch))
            {
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Could not register the test window for WM_TOUCH.");
            }
            _registeredTouchWindows.Add(window);
            return;
        }

        ConfigureGestures(window);
    }

    private static void ConfigureGestures(IntPtr window)
    {
        var config = new[] { new GestureConfig(0, GestureConfigAllGestures, 0) };
        if (!SetGestureConfig(window, 0, (uint)config.Length, config, (uint)Marshal.SizeOf(typeof(GestureConfig))))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "Could not enable gestures for the test window.");
        }
    }

    internal void UnregisterNativeWindow(IntPtr window)
    {
        if (_registeredTouchWindows.Remove(window))
        {
            UnregisterTouchWindow(window);
        }
    }

    protected override void OnClick(EventArgs e)
    {
        ClickCount++;
        _responses.Add("Click");
        base.OnClick(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        MouseDownCount++;
        WasFocusedWhenInputArrived |= Focused;
        _responses.Add("MouseDown");
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        MouseMoveCount++;
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        MouseUpCount++;
        _responses.Add("MouseUp");
        base.OnMouseUp(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (HandleNativeMessage(ref m, "button"))
        {
            return;
        }
        base.WndProc(ref m);
    }

    internal bool HandleNativeMessage(ref Message message, string source)
    {
        if (message.Msg >= WmPointerFirst && message.Msg <= WmPointerLast)
        {
            PointerMessageCount++;
            WasFocusedWhenInputArrived |= Focused;
            int pointerId = unchecked((int)(message.WParam.ToInt64() & 0xFFFF));
            _responses.Add($"{source}:WM_POINTER 0x{message.Msg:X4} pointerId={pointerId}");
        }

        if (message.Msg == WmTouch)
        {
            HandleTouchMessage(ref message, source);
            return true;
        }

        if (message.Msg == WmGestureNotify)
        {
            GestureNotifyCount++;
            ConfigureGestures(message.HWnd);
            _responses.Add($"{source}:WM_GESTURENOTIFY configured");
        }

        return message.Msg == WmGesture && HandleGestureMessage(ref message, source);
    }

    private void HandleTouchMessage(ref Message message, string source)
    {
        WasFocusedWhenInputArrived |= Focused;
        int count = unchecked((int)(message.WParam.ToInt64() & 0xFFFF));
        var inputs = new TouchInput[count];
        try
        {
            if (GetTouchInputInfo(message.LParam, (uint)count, inputs, Marshal.SizeOf(typeof(TouchInput))))
            {
                TouchFrameCount++;
                TouchContactCount += count;
                _responses.Add($"{source}:WM_TOUCH count={count}");
            }
            else
            {
                NativeReadFailureCount++;
                _responses.Add($"{source}:WM_TOUCH read failed error={Marshal.GetLastWin32Error()}");
            }
        }
        finally
        {
            if (!CloseTouchInputHandle(message.LParam))
            {
                NativeReadFailureCount++;
                _responses.Add($"{source}:CloseTouchInputHandle failed error={Marshal.GetLastWin32Error()}");
            }
        }
        message.Result = IntPtr.Zero;
    }

    private bool HandleGestureMessage(ref Message message, string source)
    {
        var info = new GestureInfo { Size = (uint)Marshal.SizeOf(typeof(GestureInfo)) };
        if (!GetGestureInfo(message.LParam, ref info))
        {
            NativeReadFailureCount++;
            _responses.Add($"{source}:GetGestureInfo failed error={Marshal.GetLastWin32Error()}");
            return false;
        }

        GestureMessageCount++;
        if (info.Id == GestureIdPressAndTap)
        {
            PressAndTapCount++;
        }
        _responses.Add($"{source}:WM_GESTURE id={info.Id} flags=0x{info.Flags:X}");
        if (!CloseGestureInfoHandle(message.LParam))
        {
            NativeReadFailureCount++;
            _responses.Add($"{source}:CloseGestureInfoHandle failed error={Marshal.GetLastWin32Error()}");
        }
        message.Result = IntPtr.Zero;
        return true;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct GestureConfig
    {
        internal uint Id;
        internal uint Want;
        internal uint Block;

        internal GestureConfig(uint id, uint want, uint block)
        {
            Id = id;
            Want = want;
            Block = block;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct GestureInfo
    {
        internal uint Size;
        internal uint Flags;
        internal uint Id;
        internal IntPtr Target;
        internal short X;
        internal short Y;
        internal uint InstanceId;
        internal uint SequenceId;
        internal ulong Arguments;
        internal uint ExtraArguments;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct TouchInput
    {
        internal int X;
        internal int Y;
        internal IntPtr Source;
        internal uint Id;
        internal uint Flags;
        internal uint Mask;
        internal uint Time;
        internal UIntPtr ExtraInfo;
        internal uint ContactWidth;
        internal uint ContactHeight;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetGestureConfig(IntPtr window, uint reserved, uint count, [In] GestureConfig[] configs, uint size);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetGestureInfo(IntPtr gestureInfoHandle, ref GestureInfo gestureInfo);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseGestureInfoHandle(IntPtr gestureInfoHandle);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterTouchWindow(IntPtr window, uint flags);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterTouchWindow(IntPtr window);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetTouchInputInfo(IntPtr touchInputHandle, uint count, [Out] TouchInput[] inputs, int size);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CloseTouchInputHandle(IntPtr touchInputHandle);
}

internal sealed class TouchResponseForm : Form
{
    private readonly TouchResponseButton _button;

    internal TouchResponseForm(TouchResponseButton button)
    {
        _button = button;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        _button.RegisterNativeWindow(Handle);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        _button.UnregisterNativeWindow(Handle);
        base.OnHandleDestroyed(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (_button.HandleNativeMessage(ref m, "form"))
        {
            return;
        }
        base.WndProc(ref m);
    }
}
