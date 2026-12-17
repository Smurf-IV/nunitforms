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
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using NUnit.WinForms.Testers;
using NUnit.WinForms.Util;


namespace NUnit.WinForms;

/// <summary>Sends simulated WM_POINTER messages directly to a WinForms control's window handle.</summary>
/// <remarks>
/// This controller is for deterministic, target-directed tests and does not require desktop focus.
/// It sends WM_POINTERDOWN, WM_POINTERUPDATE, and WM_POINTERUP messages; it does not create OS pointer
/// state, produce WM_TOUCH or WM_GESTURE handles, or invoke native gesture recognition. Use
/// <see cref="TouchController"/> to test the genuine Windows touch pipeline.
/// </remarks>
public sealed class ControlPointerMessageController : IDisposable
{
    private const uint WmPointerUpdate = 0x0245;
    private const uint WmPointerDown = 0x0246;
    private const uint WmPointerUp = 0x0247;
    private const int MaximumActivePointers = 10;
    private static int s_nextPointerId;

    private readonly Control _control;
    private readonly Dictionary<int, Point> _activePointers = new();
    private bool _disposed;

    /// <summary>Creates a message controller for a control obtained through a tester.</summary>
    public ControlPointerMessageController(ReflectionTester controlTester)
        : this(GetControl(controlTester))
    {
    }

    /// <summary>Creates a message controller for a WinForms control.</summary>
    public ControlPointerMessageController(Control control)
    {
        _control = control ?? ThrowHelper.ThrowArgumentNullException<Control>(nameof(control));
        EnsureReady();
        _ = _control.Handle;
    }

    /// <summary>Sends a pointer down followed by an up at a control-client point.</summary>
    public int Tap(Point controlPoint, int delayMilliseconds = 0)
    {
        if (delayMilliseconds < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(delayMilliseconds), delayMilliseconds, "Delay cannot be negative.");
        }

        int pointerId = Down(controlPoint);
        try
        {
            if (delayMilliseconds > 0)
            {
                Thread.Sleep(delayMilliseconds);
            }
        }
        finally
        {
            Up(pointerId);
        }
        return pointerId;
    }

    /// <summary>Sends two pointer down/up sequences at the same control-client point.</summary>
    public void DoubleTap(Point controlPoint, int interTapDelayMilliseconds = 10)
    {
        if (interTapDelayMilliseconds < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(interTapDelayMilliseconds), interTapDelayMilliseconds, "Delay cannot be negative.");
        }

        Tap(controlPoint);
        if (interTapDelayMilliseconds > 0)
        {
            Thread.Sleep(interTapDelayMilliseconds);
        }
        Tap(controlPoint);
    }

    /// <summary>Sends a pointer down and periodic updates at one point until the duration elapses.</summary>
    public void Hold(Point controlPoint, TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(duration), duration, "Duration cannot be negative.");
        }

        int pointerId = Down(controlPoint);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            while (watch.Elapsed < duration)
            {
                var remaining = (int)Math.Min(50, Math.Max(1, (duration - watch.Elapsed).TotalMilliseconds));
                Thread.Sleep(remaining);
                Move(pointerId, controlPoint);
            }
        }
        finally
        {
            Up(pointerId);
        }
    }

    /// <summary>Sends pointer updates from the start point to the end point.</summary>
    public void Swipe(Point start, Point end, int steps = 10)
    {
        if (steps < 1)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(steps), steps, "At least one movement frame is required.");
        }

        int pointerId = Down(start);
        try
        {
            for (var step = 1; step <= steps; step++)
            {
                Move(pointerId, Interpolate(start, end, step, steps));
            }
        }
        finally
        {
            Up(pointerId);
        }
    }

    /// <summary>Sends two pointer trajectories whose separation changes around a control-client center.</summary>
    public void Pinch(Point center, int startDistance, int endDistance, int steps = 15)
    {
        ValidateSteps(steps);
        if (startDistance < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(startDistance), startDistance, "Start distance cannot be negative.");
        }
        if (endDistance < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(endDistance), endDistance, "End distance cannot be negative.");
        }

        int[] pointerIds = DownPair(Offset(center, -startDistance / 2.0, 0), Offset(center, startDistance / 2.0, 0));
        try
        {
            for (var step = 1; step <= steps; step++)
            {
                double distance = startDistance + ((endDistance - startDistance) * (double)step / steps);
                Move(pointerIds[0], Offset(center, -distance / 2.0, 0));
                Move(pointerIds[1], Offset(center, distance / 2.0, 0));
            }
        }
        finally
        {
            UpPair(pointerIds);
        }
    }

    /// <summary>Sends two pointer trajectories rotating around a control-client center.</summary>
    public void Rotate(Point center, int radius, double startAngleDeg, double endAngleDeg, int steps = 15)
    {
        ValidateSteps(steps);
        if (radius < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(radius), radius, "Radius cannot be negative.");
        }
        if (double.IsNaN(startAngleDeg) || double.IsInfinity(startAngleDeg))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(startAngleDeg), startAngleDeg, "Start angle is not a valid number.");
        }
        if (double.IsNaN(endAngleDeg) || double.IsInfinity(endAngleDeg))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(endAngleDeg), endAngleDeg, "End angle is not a valid number.");
        }

        int[] pointerIds = DownPair(RotatePoint(center, radius, startAngleDeg), RotatePoint(center, radius, startAngleDeg + 180));
        try
        {
            for (var step = 1; step <= steps; step++)
            {
                double angle = startAngleDeg + ((endAngleDeg - startAngleDeg) * step / steps);
                Move(pointerIds[0], RotatePoint(center, radius, angle));
                Move(pointerIds[1], RotatePoint(center, radius, angle + 180));
            }
        }
        finally
        {
            UpPair(pointerIds);
        }
    }

    /// <summary>Sends WM_POINTERDOWN for a contact and returns its pointer ID.</summary>
    public int Down(Point controlPoint)
    {
        EnsureReady();
        if (_activePointers.Count >= MaximumActivePointers)
        {
            ThrowHelper.ThrowInvalidOperationException("At most ten simulated pointer contacts can be active at once.");
        }

        int pointerId = AllocatePointerId();
        SendPointerMessage(WmPointerDown, pointerId, controlPoint);
        _activePointers.Add(pointerId, controlPoint);
        return pointerId;
    }

    /// <summary>Sends WM_POINTERUPDATE for an active contact.</summary>
    public void Move(int pointerId, Point controlPoint)
    {
        EnsureReady();
        if (!_activePointers.ContainsKey(pointerId))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(pointerId), pointerId, "The pointer ID is not active in this controller.");
        }

        SendPointerMessage(WmPointerUpdate, pointerId, controlPoint);
        _activePointers[pointerId] = controlPoint;
    }

    /// <summary>Sends WM_POINTERUP for an active contact.</summary>
    public void Up(int pointerId)
    {
        EnsureReady();
        if (!_activePointers.TryGetValue(pointerId, out Point lastPoint))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(pointerId), pointerId, "The pointer ID is not active in this controller.");
        }

        SendPointerMessage(WmPointerUp, pointerId, lastPoint);
        _activePointers.Remove(pointerId);
    }

    /// <summary>Releases active simulated contacts and prevents further use of this controller.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        foreach (KeyValuePair<int, Point> pointer in _activePointers)
        {
            SendPointerMessage(WmPointerUp, pointer.Key, pointer.Value);
        }
        _activePointers.Clear();
        _disposed = true;
    }

    private static Control GetControl(ReflectionTester? controlTester)
    {
        if (controlTester == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(controlTester));
        }
        return controlTester?.TheObject as Control
            ?? ThrowHelper.ThrowArgumentException<Control>("Pointer-message simulation requires a control-based tester.", nameof(controlTester));
    }

    private static int AllocatePointerId()
    {
        int id = Interlocked.Increment(ref s_nextPointerId);
        if (id > ushort.MaxValue)
        {
            Interlocked.CompareExchange(ref s_nextPointerId, 1, id);
            id = 1;
        }
        return id;
    }

    private static int MakeLParam(Point point)
    {
        if (point.X < short.MinValue || point.X > short.MaxValue || point.Y < short.MinValue || point.Y > short.MaxValue)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(point), point, "Pointer-message client coordinates must fit in signed 16-bit values.");
        }

        return unchecked((ushort)(short)point.X | ((int)(ushort)(short)point.Y << 16));
    }

    private int[] DownPair(Point first, Point second)
    {
        int firstPointer = Down(first);
        var secondPointer = 0;
        try
        {
            secondPointer = Down(second);
            return new[] { firstPointer, secondPointer };
        }
        finally
        {
            if (secondPointer == 0)
            {
                Up(firstPointer);
            }
        }
    }

    private void UpPair(int[] pointerIds)
    {
        try
        {
            Up(pointerIds[0]);
        }
        finally
        {
            Up(pointerIds[1]);
        }
    }

    private static Point Offset(Point center, double x, double y)
    {
        return new Point((int)Math.Round(center.X + x), (int)Math.Round(center.Y + y));
    }

    private static Point RotatePoint(Point center, int radius, double angleDegrees)
    {
        double radians = angleDegrees * Math.PI / 180.0;
        return Offset(center, radius * Math.Cos(radians), radius * Math.Sin(radians));
    }

    private static void ValidateSteps(int steps)
    {
        if (steps < 1)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(steps), steps, "At least one movement frame is required.");
        }
    }

    private static Point Interpolate(Point start, Point end, int step, int steps)
    {
        return new Point(
            (int)Math.Round(start.X + ((end.X - start.X) * (double)step / steps)),
            (int)Math.Round(start.Y + ((end.Y - start.Y) * (double)step / steps)));
    }

    private void SendPointerMessage(uint message, int pointerId, Point controlPoint)
    {
        EnsureReady();
        Win32.SendMessage(_control.Handle, message, new UIntPtr((uint)pointerId), (IntPtr)MakeLParam(controlPoint));
    }

    private void EnsureReady()
    {
        if (_disposed)
        {
            ThrowHelper.ThrowObjectDisposedException(nameof(ControlPointerMessageController));
        }
        if (_control.IsDisposed)
        {
            ThrowHelper.ThrowObjectDisposedException(nameof(_control));
        }
        if (_control.InvokeRequired)
        {
            ThrowHelper.ThrowInvalidOperationException("Pointer-message simulation must run on the control's owning thread.");
        }
    }
}
