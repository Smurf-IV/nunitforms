#region Copyright (c) 2026-2027 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2026-2027 Smurf.IV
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
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class ControlPointerMessageControllerTest
{
    [Test]
    public void A010_TapSendsTargetedPointerDownAndUpMessagesWithoutDesktopFocus()
    {
        using var target = new PointerMessageProbe();
        var messages = new ControlPointerMessageController(target);

        int pointerId = messages.Tap(new Point(12, 18));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target.ReceivedMessages, Is.EqualTo(new[] { 0x0246, 0x0247 }));
            Assert.That(target.PointerIds, Is.All.EqualTo(pointerId));
            Assert.That(target.Locations, Is.All.EqualTo(new Point(12, 18)));
            Assert.That(target.Focused, Is.False, "Targeted pointer-message simulation must not depend on desktop focus.");
        }
    }

    [Test]
    public void A020_SwipeSendsTargetedPointerUpdateMessages()
    {
        using var target = new PointerMessageProbe();
        var messages = new ControlPointerMessageController(target);

        messages.Swipe(new Point(10, 20), new Point(50, 60), steps: 4);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target.ReceivedMessages, Is.EqualTo(new[] { 0x0246, 0x0245, 0x0245, 0x0245, 0x0245, 0x0247 }));
            Assert.That(target.Locations[0], Is.EqualTo(new Point(10, 20)));
            Assert.That(target.Locations[target.Locations.Count - 2], Is.EqualTo(new Point(50, 60)));
            Assert.That(target.PointerIds, Is.All.EqualTo(target.PointerIds[0]));
        }
    }

    [Test]
    public void A030_PressAndTapSequenceSendsTwoTargetedPointerContacts()
    {
        using var target = new PointerMessageProbe();
        var messages = new ControlPointerMessageController(target);

        int heldPointer = messages.Down(new Point(20, 40));
        messages.Move(heldPointer, new Point(20, 40));
        int tappingPointer = messages.Down(new Point(80, 40));
        messages.Up(tappingPointer);
        messages.Up(heldPointer);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target.ReceivedMessages, Is.EqualTo(new[] { 0x0246, 0x0245, 0x0246, 0x0247, 0x0247 }));
            Assert.That(target.PointerIds[0], Is.EqualTo(target.PointerIds[1]));
            Assert.That(target.PointerIds[2], Is.Not.EqualTo(target.PointerIds[0]));
            Assert.That(target.PointerIds[3], Is.EqualTo(target.PointerIds[2]));
            Assert.That(target.PointerIds[4], Is.EqualTo(target.PointerIds[0]));
        }
    }

    [Test]
    public void A040_PinchSendsTwoIndependentPointerTrajectoriesToTheTarget()
    {
        using var target = new PointerMessageProbe();
        var messages = new ControlPointerMessageController(target);

        messages.Pinch(new Point(100, 100), startDistance: 20, endDistance: 40, steps: 2);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target.ReceivedMessages, Is.EqualTo(new[]
            {
                0x0246, 0x0246, 0x0245, 0x0245, 0x0245, 0x0245, 0x0247, 0x0247
            }));
            Assert.That(target.PointerIds[0], Is.Not.EqualTo(target.PointerIds[1]));
            Assert.That(target.PointerIds[0], Is.EqualTo(target.PointerIds[2]));
            Assert.That(target.PointerIds[1], Is.EqualTo(target.PointerIds[3]));
        }
    }

    [Test]
    public void A050_DoubleTapSendsTwoIndependentContactsAtTheSamePoint()
    {
        using var target = new PointerMessageProbe();
        using var messages = new ControlPointerMessageController(target);
        var point = new Point(32, 48);

        messages.DoubleTap(point, interTapDelayMilliseconds: 1);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target.ReceivedMessages, Is.EqualTo(new[] { 0x0246, 0x0247, 0x0246, 0x0247 }));
            Assert.That(target.PointerIds[0], Is.EqualTo(target.PointerIds[1]));
            Assert.That(target.PointerIds[2], Is.EqualTo(target.PointerIds[3]));
            Assert.That(target.PointerIds[0], Is.Not.EqualTo(target.PointerIds[2]));
            Assert.That(target.Locations, Is.All.EqualTo(point));
        }
    }

    [Test]
    public void A060_HoldSendsUpdatesAndReleasesItsContact()
    {
        using var target = new PointerMessageProbe();
        using var messages = new ControlPointerMessageController(target);
        var point = new Point(24, 36);

        messages.Hold(point, TimeSpan.FromMilliseconds(20));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target.ReceivedMessages[0], Is.EqualTo(0x0246));
            Assert.That(target.ReceivedMessages[target.ReceivedMessages.Count - 1], Is.EqualTo(0x0247));
            Assert.That(target.ReceivedMessages.Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(target.ReceivedMessages.GetRange(1, target.ReceivedMessages.Count - 2), Is.All.EqualTo(0x0245));
            Assert.That(target.PointerIds, Is.All.EqualTo(target.PointerIds[0]));
            Assert.That(target.Locations, Is.All.EqualTo(point));
        }
    }

    [Test]
    public void A070_RotateSendsTwoOpposingPointerTrajectories()
    {
        using var target = new PointerMessageProbe();
        using var messages = new ControlPointerMessageController(target);

        messages.Rotate(new Point(100, 100), radius: 10, startAngleDeg: 0, endAngleDeg: 90, steps: 1);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target.ReceivedMessages, Is.EqualTo(new[]
            {
                0x0246, 0x0246, 0x0245, 0x0245, 0x0247, 0x0247
            }));
            Assert.That(target.Locations, Is.EqualTo(new[]
            {
                new Point(110, 100), new Point(90, 100),
                new Point(100, 110), new Point(100, 90),
                new Point(100, 110), new Point(100, 90)
            }));
            Assert.That(target.PointerIds[0], Is.EqualTo(target.PointerIds[2]));
            Assert.That(target.PointerIds[1], Is.EqualTo(target.PointerIds[3]));
            Assert.That(target.PointerIds[0], Is.Not.EqualTo(target.PointerIds[1]));
        }
    }

    [Test]
    public void A080_DoubleTapAndHoldRejectNegativeDurations()
    {
        using var target = new PointerMessageProbe();
        using var messages = new ControlPointerMessageController(target);

        Assert.Throws<ArgumentOutOfRangeException>(() => messages.DoubleTap(Point.Empty, interTapDelayMilliseconds: -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => messages.Hold(Point.Empty, TimeSpan.FromMilliseconds(-1)));
        Assert.That(target.ReceivedMessages, Is.Empty);
    }

    [Test]
    public void A090_DisposeReleasesActivePointersAndPreventsFurtherUse()
    {
        using var target = new PointerMessageProbe();
        using var messages = new ControlPointerMessageController(target);
        int pointerId = messages.Down(new Point(8, 10));

        messages.Dispose();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(target.ReceivedMessages, Is.EqualTo(new[] { 0x0246, 0x0247 }));
            Assert.That(target.PointerIds, Is.All.EqualTo(pointerId));
            Assert.Throws<ObjectDisposedException>(() => messages.Up(pointerId));
        }
    }

    private sealed class PointerMessageProbe : Control
    {
        internal System.Collections.Generic.List<int> ReceivedMessages { get; } = new();
        internal System.Collections.Generic.List<int> PointerIds { get; } = new();
        internal System.Collections.Generic.List<Point> Locations { get; } = new();

        protected override void WndProc(ref Message message)
        {
            if (message.Msg >= 0x0245 && message.Msg <= 0x0247)
            {
                ReceivedMessages.Add(message.Msg);
                PointerIds.Add(unchecked((int)(message.WParam.ToInt64() & 0xFFFF)));
                var packed = unchecked((int)message.LParam.ToInt64());
                Locations.Add(new Point(unchecked((short)(packed & 0xFFFF)), unchecked((short)(packed >> 16))));
                message.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref message);
        }
    }
}

[TestFixture]
[Apartment(ApartmentState.STA)]
[NonParallelizable]
[Category("InteractiveDesktop")]
[Explicit("Requires genuine desktop touch injection with the test form in the foreground. Use ControlPointerMessageController tests for headless message handling.")]
public class TouchControllerTest
{
    [Test]
    public void A010_TapReachesTheControlThroughTheWindowsInputPipeline()
    {
        RequireInteractiveTouch();
        using var button = new TouchResponseButton();
        using var form = CreateTargetForm(button);
        RequireTargetFormForeground(form);
        using var touch = new TouchController(button);
        Assert.That(button.Focused, Is.True, "The target button must be focused before Tap is sent.");
        Point target = new(button.Width / 2, button.Height / 2);

        for (var expectedClicks = 1; expectedClicks <= 5; expectedClicks++)
        {
            Assert.That(button.Focused, Is.True, "The target button must be focused before Tap is sent.");
            touch.Tap(target);
            PumpUntil(() => button.ClickCount >= expectedClicks, 1000);
            Assert.That(button.ClickCount, Is.EqualTo(expectedClicks),
                $"Click {expectedClicks} was not delivered. Button responses: {button.ResponseSummary}");
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(button.MouseDownCount, Is.GreaterThan(0), button.ResponseSummary);
            Assert.That(button.MouseUpCount, Is.GreaterThan(0), button.ResponseSummary);
            Assert.That(button.WasFocusedWhenInputArrived, Is.True,
                "The touch target must be focused before the injected input reaches it. " + button.ResponseSummary);
        }
    }

    [Test]
    public void A020_TapFramesReachAControlWithTouchRegistration()
    {
        RequireInteractiveTouch();
        using var button = new TouchResponseButton(registerTouchMessages: true);
        using var form = CreateTargetForm(button);
        RequireTargetFormForeground(form);
        using var touch = new TouchController(button);
        Assert.That(button.Focused, Is.True, "The registered touch target must be focused before Tap is sent.");

        touch.Tap(new Point(button.Width / 2, button.Height / 2));
        PumpUntil(() => button.TouchFrameCount > 0 || button.PointerMessageCount > 0 || button.MouseDownCount > 0, 1000);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(button.TouchFrameCount + button.PointerMessageCount + button.MouseDownCount, Is.GreaterThan(0),
                $"No WM_TOUCH, WM_POINTER, or promoted mouse response reached the registered target. Button responses: {button.ResponseSummary}");
            Assert.That(button.TouchFrameCount == 0 || button.TouchContactCount > 0, Is.True, button.ResponseSummary);
            Assert.That(button.NativeReadFailureCount, Is.Zero, button.ResponseSummary);
            Assert.That(button.WasFocusedWhenInputArrived, Is.True,
                "The touch target must be focused before the injected input reaches it. " + button.ResponseSummary);
        }
    }

    [Test]
    public void A030_PressAndTapInputResponsesAreObservedAtTheTarget()
    {
        RequireInteractiveTouch();
        using var button = new TouchResponseButton();
        using var form = CreateTargetForm(button);
        RequireTargetFormForeground(form);
        using var touch = new TouchController(button);

        Assert.That(button.Focused, Is.True, "The gesture target must be focused before contacts are sent.");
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

        using (Assert.EnterMultipleScope())
        {
            Assert.That(button.PointerMessageCount, Is.GreaterThan(0), button.ResponseSummary);
            Assert.That(button.GestureNotifyCount, Is.GreaterThan(0), button.ResponseSummary);
            Assert.That(button.NativeReadFailureCount, Is.Zero, button.ResponseSummary);
            Assert.That(button.WasFocusedWhenInputArrived, Is.True,
                "The touch target must be focused before paired contacts are injected. " + button.ResponseSummary);
        }
    }

    private static void RequireTargetFormForeground(Form form)
    {
        Application.DoEvents();
        if (!ReferenceEquals(Form.ActiveForm, form))
        {
            Assert.Ignore("The test form could not take foreground. Genuine InjectTouchInput contacts are routed by Windows desktop focus; run the explicit test with the test form active.");
        }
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
