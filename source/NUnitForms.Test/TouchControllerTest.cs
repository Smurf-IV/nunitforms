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
    private sealed class DiagnosticForm : Form
    {
        private readonly List<string> _messages;

        internal DiagnosticForm(List<string> messages)
        {
            _messages = messages;
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg is 0x021 or 0x200 or 0x201 or 0x202 or 0x240 or 0x245 or 0x246 or 0x247)
            {
                _messages.Add($"form:0x{message.Msg:X4}");
            }
            base.WndProc(ref message);
        }
    }

    private sealed class DiagnosticButton : Button
    {
        internal readonly List<string> Messages;

        internal DiagnosticButton(List<string> messages)
        {
            Messages = messages;
        }

        protected override void WndProc(ref Message message)
        {
            if (message.Msg is 0x021 or 0x200 or 0x201 or 0x202 or 0x240 or 0x245 or 0x246 or 0x247)
            {
                Messages.Add($"button:0x{message.Msg:X4}");
            }
            base.WndProc(ref message);
        }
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
        using var form = new DiagnosticForm(messages)
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(workingArea.Left + (workingArea.Width - 240) / 2, workingArea.Top + (workingArea.Height - 160) / 2),
            Size = new Size(240, 160),
            ShowInTaskbar = true,
            TopMost = true
        };
        using var button = new DiagnosticButton(messages) { Name = "touchTarget", Text = "Tap (*5)", Location = new Point(20, 20), Size = new Size(120, 60) };
        int clicks = 0;
        button.Click += (_, _) => clicks++;
        form.Controls.Add(button);
        form.Show();
        form.Activate();
        Application.DoEvents();

        using var touch = new TouchController(button);
        Point target = new(button.Width / 2, button.Height / 2);
        for (int expectedClicks = 1; expectedClicks <= 5; expectedClicks++)
        {
            messages.Clear();
            touch.Tap(target);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            while (clicks < expectedClicks && watch.ElapsedMilliseconds < 1000)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
            Assert.That(clicks, Is.EqualTo(expectedClicks),
                $"Click {expectedClicks} was not delivered. Messages: {string.Join(", ", messages)}; " +
                $"screen point: {button.PointToScreen(target)}; button screen bounds: {button.RectangleToScreen(button.ClientRectangle)}; " +
                $"form bounds: {form.Bounds}; form active: {form.ContainsFocus}; button visible/enabled: {button.Visible}/{button.Enabled}.");
        }
    }
}
