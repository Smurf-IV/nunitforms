using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using NUnit.Framework;
using NUnit.WinForms;

namespace NUnit.WinForms.Test;

[TestFixture]
public class TouchInteropLayoutTest
{
    [Test]
    public void PointerStructuresMatchTheWindowsAbiForThisProcessArchitecture()
    {
        var assembly = typeof(TouchController).Assembly;
        Type touchInfoType = assembly.GetType("NUnit.WinForms.Util.PointerTouchInfo", throwOnError: true)!;
        Type pointerInfoType = assembly.GetType("NUnit.WinForms.Util.PointerInfo", throwOnError: true)!;
        bool is64Bit = IntPtr.Size == 8;

        Assert.That(Marshal.SizeOf(pointerInfoType), Is.EqualTo(is64Bit ? 96 : 88));
        Assert.That(Marshal.SizeOf(touchInfoType), Is.EqualTo(is64Bit ? 144 : 136));
        Assert.That(Marshal.OffsetOf(pointerInfoType, "SourceDevice").ToInt32(), Is.EqualTo(16));
        Assert.That(Marshal.OffsetOf(pointerInfoType, "HwndTarget").ToInt32(), Is.EqualTo(is64Bit ? 24 : 20));
        Assert.That(Marshal.OffsetOf(pointerInfoType, "PixelLocation").ToInt32(), Is.EqualTo(is64Bit ? 32 : 24));
        Assert.That(Marshal.OffsetOf(pointerInfoType, "HimetricLocation").ToInt32(), Is.EqualTo(is64Bit ? 40 : 32));
        Assert.That(Marshal.OffsetOf(pointerInfoType, "PixelLocationRaw").ToInt32(), Is.EqualTo(is64Bit ? 48 : 40));
        Assert.That(Marshal.OffsetOf(pointerInfoType, "HimetricLocationRaw").ToInt32(), Is.EqualTo(is64Bit ? 56 : 48));
        Assert.That(Marshal.OffsetOf(pointerInfoType, "PerformanceCount").ToInt32(), Is.EqualTo(is64Bit ? 80 : 72));
        Assert.That(Marshal.OffsetOf(touchInfoType, "TouchMask").ToInt32(), Is.EqualTo(is64Bit ? 100 : 92));
        Assert.That(Marshal.OffsetOf(touchInfoType, "Contact").ToInt32(), Is.EqualTo(is64Bit ? 104 : 96));
        Assert.That(Marshal.OffsetOf(touchInfoType, "Orientation").ToInt32(), Is.EqualTo(is64Bit ? 136 : 128));
    }
}

[TestFixture]
[Apartment(ApartmentState.STA)]
[NonParallelizable]
[Category("InteractiveDesktop")]
public class TouchControllerTest
{
    private const int WmActivate = 0x0006;
    private const int WmSetFocus = 0x0007;
    private const int WmKillFocus = 0x0008;
    private const int WmActivateApp = 0x001C;
    private const int WmCancelMode = 0x001F;
    private const int WmMouseActivate = 0x0021;
    private const int WmNcHitTest = 0x0084;
    private const int WmCaptureChanged = 0x0215;
    private const int WmTouch = 0x0240;
    private const int WmPointerUpdate = 0x0245;
    private const int WmPointerDown = 0x0246;
    private const int WmPointerUp = 0x0247;

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern IntPtr GetFocus();

    [DllImport("user32.dll")]
    private static extern IntPtr GetCapture();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out Point point);

    private sealed class DiagnosticForm : Form
    {
        private readonly List<string> _messages;
        private readonly System.Diagnostics.Stopwatch _clock;

        internal DiagnosticForm(List<string> messages, System.Diagnostics.Stopwatch clock)
        {
            _messages = messages;
            _clock = clock;
        }

        protected override void WndProc(ref Message message)
        {
            RecordMessage(_messages, _clock, "form", message);
            base.WndProc(ref message);
        }
    }

    private sealed class DiagnosticButton : Button
    {
        private readonly List<string> _messages;
        private readonly System.Diagnostics.Stopwatch _clock;

        internal DiagnosticButton(List<string> messages, System.Diagnostics.Stopwatch clock)
        {
            _messages = messages;
            _clock = clock;
        }

        protected override void WndProc(ref Message message)
        {
            RecordMessage(_messages, _clock, "button", message);
            base.WndProc(ref message);
        }
    }

    private static void RecordMessage(List<string> messages, System.Diagnostics.Stopwatch clock, string source, Message message)
    {
        bool isMouseMessage = message.Msg >= 0x0200 && message.Msg <= 0x020E;
        bool isFocusMessage = message.Msg is WmActivate or WmSetFocus or WmKillFocus or WmActivateApp
            or WmCancelMode or WmMouseActivate or WmNcHitTest or WmCaptureChanged;
        bool isTouchMessage = message.Msg is WmTouch or (>= WmPointerUpdate and <= 0x024D);
        if (isMouseMessage || isFocusMessage || isTouchMessage)
        {
            string details = isMouseMessage
                ? $" clientPoint=({(short)(message.LParam.ToInt64() & 0xFFFF)},{(short)((message.LParam.ToInt64() >> 16) & 0xFFFF)})"
                : isTouchMessage && message.Msg >= WmPointerUpdate
                    ? $" pointerId={message.WParam.ToInt64() & 0xFFFF} pointerFlags=0x{((message.WParam.ToInt64() >> 16) & 0xFFFF):X4}"
                    : message.Msg == WmActivateApp
                        ? $" activating={message.WParam != IntPtr.Zero} otherThread={message.LParam.ToInt64()}"
                        : message.Msg == WmMouseActivate
                            ? $" hitTest={(message.LParam.ToInt64() >> 16) & 0xFFFF} activatingMessage=0x{message.LParam.ToInt64() & 0xFFFF:X4}"
                            : string.Empty;
            messages.Add($"{clock.ElapsedMilliseconds,5}ms {source} hwnd=0x{message.HWnd.ToInt64():X} " +
                $"{GetMessageName(message.Msg)} wParam=0x{message.WParam.ToInt64():X} lParam=0x{message.LParam.ToInt64():X}{details}");
        }
    }

    private static string GetMessageName(int message)
    {
        return message switch
        {
            0x0200 => "WM_MOUSEMOVE",
            0x0201 => "WM_LBUTTONDOWN",
            0x0202 => "WM_LBUTTONUP",
            0x0203 => "WM_LBUTTONDBLCLK",
            0x0204 => "WM_RBUTTONDOWN",
            0x0205 => "WM_RBUTTONUP",
            0x0207 => "WM_MBUTTONDOWN",
            0x0208 => "WM_MBUTTONUP",
            0x020A => "WM_MOUSEWHEEL",
            WmActivate => "WM_ACTIVATE",
            WmSetFocus => "WM_SETFOCUS",
            WmKillFocus => "WM_KILLFOCUS",
            WmActivateApp => "WM_ACTIVATEAPP",
            WmCancelMode => "WM_CANCELMODE",
            WmMouseActivate => "WM_MOUSEACTIVATE",
            WmNcHitTest => "WM_NCHITTEST",
            WmCaptureChanged => "WM_CAPTURECHANGED",
            WmTouch => "WM_TOUCH",
            WmPointerUpdate => "WM_POINTERUPDATE",
            WmPointerDown => "WM_POINTERDOWN",
            WmPointerUp => "WM_POINTERUP",
            0x024B => "WM_POINTERACTIVATE",
            _ => $"WM_0x{message:X4}"
        };
    }

    private static string GetDesktopState()
    {
        GetCursorPos(out Point cursor);
        IntPtr foreground = GetForegroundWindow();
        uint foregroundProcessId = 0;
        uint foregroundThread = foreground == IntPtr.Zero ? 0 : GetWindowThreadProcessId(foreground, out foregroundProcessId);
        IntPtr focus = GetFocus();
        IntPtr capture = GetCapture();
        using var process = System.Diagnostics.Process.GetCurrentProcess();
        return $"foreground=0x{foreground.ToInt64():X}(pid={foregroundProcessId},tid={foregroundThread}), " +
            $"focus=0x{focus.ToInt64():X}, capture=0x{capture.ToInt64():X}, cursor={cursor}, " +
            $"process={process.Id}, session={process.SessionId}, interactive={SystemInformation.UserInteractive}, " +
            $"processArchitecture={RuntimeInformation.ProcessArchitecture}, osArchitecture={RuntimeInformation.OSArchitecture}, " +
            $"framework={RuntimeInformation.FrameworkDescription}, screen={SystemInformation.VirtualScreen}";
    }

    [Test]
    public void TapReachesTheControlThroughTheWindowsInputPipeline()
    {
        if (!SystemInformation.UserInteractive)
        {
            Assert.Ignore("Touch injection requires an interactive Windows desktop.");
        }

        using (var process = System.Diagnostics.Process.GetCurrentProcess())
        {
            if (process.SessionId == 0)
            {
                Assert.Ignore("Touch injection requires a logged-on desktop session; Windows Session 0 is non-interactive.");
            }
        }

        if (!TouchController.TryInitialize(out int errorCode))
        {
            Assert.Ignore($"Windows touch injection is unavailable (Win32 error {errorCode}).");
        }

        Rectangle workingArea = Screen.PrimaryScreen!.WorkingArea;
        var messages = new List<string>();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        using var form = new DiagnosticForm(messages, clock)
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(workingArea.Left + (workingArea.Width - 240) / 2, workingArea.Top + (workingArea.Height - 160) / 2),
            Size = new Size(240, 160),
            ShowInTaskbar = true,
            TopMost = true
        };
        using var button = new DiagnosticButton(messages, clock) { Name = "touchTarget", Text = "Tap (*5)", Location = new Point(20, 20), Size = new Size(120, 60) };
        int clicks = 0;
        button.Click += (_, _) =>
        {
            clicks++;
            messages.Add($"{clock.ElapsedMilliseconds,5}ms EVENT Button.Click; clicks={clicks}; {GetDesktopState()}");
        };
        form.Controls.Add(button);
        form.Show();
        form.Activate();
        Application.DoEvents();

        using var touch = new TouchController(button);
        Point target = new(button.Width / 2, button.Height / 2);
        for (int expectedClicks = 1; expectedClicks <= 5; expectedClicks++)
        {
            messages.Clear();
            messages.Add($"{clock.ElapsedMilliseconds,5}ms TEST tap#{expectedClicks} begin; clicks={clicks}; {GetDesktopState()}");
            touch.Tap(target);
            messages.Add($"{clock.ElapsedMilliseconds,5}ms TEST tap returned normally; clicks={clicks}; {GetDesktopState()}");
            var watch = System.Diagnostics.Stopwatch.StartNew();
            while (clicks < expectedClicks && watch.ElapsedMilliseconds < 1000)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            if (clicks < expectedClicks)
            {
                messages.Add($"{clock.ElapsedMilliseconds,5}ms TEST click wait timed out after {watch.ElapsedMilliseconds}ms; clicks={clicks}; {GetDesktopState()}");
            }
            Assert.That(clicks, Is.EqualTo(expectedClicks),
                $"Click {expectedClicks} was not delivered. Desktop state: {GetDesktopState()}; " +
                $"screen point: {button.PointToScreen(target)}; button screen bounds: {button.RectangleToScreen(button.ClientRectangle)}; " +
                $"form bounds: {form.Bounds}; form active: {form.ContainsFocus}; form state: {form.WindowState}; " +
                $"button visible/enabled: {button.Visible}/{button.Enabled}; form hwnd=0x{form.Handle.ToInt64():X}; " +
                $"button hwnd=0x{button.Handle.ToInt64():X}; click count={clicks}; trace:\n{string.Join(Environment.NewLine, messages)}");
        }
    }
}
