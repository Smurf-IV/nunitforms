using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;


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
    [Test]
    public void TapReachesTheControlThroughTheWindowsInputPipeline()
    {
        RequireInteractiveTouch();
        using var button = new TouchResponseButton();
        using var form = CreateTargetForm(button);
        using var touch = new TouchController(button);
        Point target = new(button.Width / 2, button.Height / 2);

        for (int expectedClicks = 1; expectedClicks <= 5; expectedClicks++)
        {
            touch.Tap(target);
            PumpUntil(() => button.ClickCount >= expectedClicks, 1000);
            Assert.That(button.ClickCount, Is.EqualTo(expectedClicks),
                $"Click {expectedClicks} was not delivered. Button responses: {button.ResponseSummary}");
        }

        Assert.That(button.MouseDownCount, Is.GreaterThan(0), button.ResponseSummary);
        Assert.That(button.MouseUpCount, Is.GreaterThan(0), button.ResponseSummary);
    }

    [Test]
    public void TapFramesReachAControlWithTouchRegistration()
    {
        RequireInteractiveTouch();
        using var button = new TouchResponseButton(registerTouchMessages: true);
        using var form = CreateTargetForm(button);
        using var touch = new TouchController(button);

        touch.Tap(new Point(button.Width / 2, button.Height / 2));
        PumpUntil(() => button.TouchFrameCount > 0 || button.PointerMessageCount > 0 || button.MouseDownCount > 0, 1000);

        Assert.That(button.TouchFrameCount + button.PointerMessageCount + button.MouseDownCount, Is.GreaterThan(0),
            $"No WM_TOUCH, WM_POINTER, or promoted mouse response reached the registered target. Button responses: {button.ResponseSummary}");
        Assert.That(button.TouchFrameCount == 0 || button.TouchContactCount > 0, Is.True, button.ResponseSummary);
        Assert.That(button.NativeReadFailureCount, Is.Zero, button.ResponseSummary);
    }

    [Test]
    public void PressAndTapInputResponsesAreObservedAtTheTarget()
    {
        RequireInteractiveTouch();
        using var button = new TouchResponseButton();
        using var form = CreateTargetForm(button);
        using var touch = new TouchController(button);
        Point pressPoint = new(70, button.Height / 2);
        Point tapPoint = new(button.Width - 70, button.Height / 2);

        int heldPointer = touch.Down(pressPoint);
        var holdWatch = System.Diagnostics.Stopwatch.StartNew();
        while (holdWatch.ElapsedMilliseconds < 700)
        {
            Thread.Sleep(50);
            touch.Move(heldPointer, pressPoint);
        }
        int tapPointer = touch.Down(tapPoint);
        var tapWatch = System.Diagnostics.Stopwatch.StartNew();
        while (tapWatch.ElapsedMilliseconds < 100)
        {
            Thread.Sleep(10);
            touch.Move(tapPointer, tapPoint);
        }
        touch.Up(tapPointer);
        touch.Up(heldPointer);
        PumpUntil(() => button.PressAndTapCount > 0 || button.GestureMessageCount > 0 || button.GestureNotifyCount > 0, 1000);

        Assert.That(button.PointerMessageCount, Is.GreaterThan(0), button.ResponseSummary);
        Assert.That(button.GestureNotifyCount, Is.GreaterThan(0), button.ResponseSummary);
        Assert.That(button.NativeReadFailureCount, Is.Zero, button.ResponseSummary);
    }

    private static void RequireInteractiveTouch()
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
    }

    private static TouchResponseForm CreateTargetForm(TouchResponseButton button)
    {
        Rectangle workingArea = Screen.PrimaryScreen!.WorkingArea;
        var form = new TouchResponseForm(button)
        {
            StartPosition = FormStartPosition.Manual,
            Location = new Point(workingArea.Left + (workingArea.Width - 360) / 2, workingArea.Top + (workingArea.Height - 220) / 2),
            Size = new Size(360, 220),
            ShowInTaskbar = true,
            TopMost = true
        };
        button.Name = "touchTarget";
        button.Text = "Touch target";
        button.Location = new Point(20, 20);
        button.Size = new Size(320, 140);
        form.Controls.Add(button);
        form.Show();
        form.Activate();
        Application.DoEvents();
        return form;
    }

    private static void PumpUntil(Func<bool> condition, int timeoutMilliseconds)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        while (!condition() && watch.ElapsedMilliseconds < timeoutMilliseconds)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
    }
}
