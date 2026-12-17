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
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

using NUnit.WinForms.Testers;
using NUnit.WinForms.Util;
using NUnit.WinForms.Win32Interop;


namespace NUnit.WinForms;

/// <summary>Injects genuine Windows touch contacts against a WinForms control.</summary>
/// <remarks>
/// Requires an interactive Windows desktop. Coordinates supplied to this controller are
/// relative to the tested control; contacts are translated to virtual-screen coordinates.
/// Only one controller can own active desktop contacts at a time.
/// </remarks>
public sealed class TouchController : IDisposable
{
    private sealed class Contact
    {
        internal readonly int Id;
        internal Point Location;
        internal Point ScreenLocation;

        internal Contact(int id, Point location)
        {
            Id = id;
            Location = location;
        }
    }

    private readonly Control _control;
    private readonly Dictionary<int, Contact> _contacts = new();
    private const string DiagnosticsEnvironmentVariable = "NUNITFORMS_TOUCH_DIAGNOSTICS";
    private static readonly bool s_diagnosticsEnabled = string.Equals(
        Environment.GetEnvironmentVariable(DiagnosticsEnvironmentVariable), "1", StringComparison.Ordinal);
    private static readonly string s_diagnosticsContext = s_diagnosticsEnabled ? CreateDiagnosticsContext() : string.Empty;
    private static readonly object s_initializationLock = new();
    private static readonly object s_contactOwnershipLock = new();
    private static readonly Mutex s_desktopContactMutex = new(false, @"Local\NUnitForms.TouchController");
    private static TouchController? s_contactOwner;
    private static bool s_initializationAttempted;
    private static bool s_initialized;
    private static int s_initializationError;

    // Injected pointer IDs begin at 1, avoiding the reserved/invalid ID.
    private static int s_nextPointerId;
    private bool _ownsDesktopContactMutex;
    private int _contactOwnershipThreadId;
#pragma warning disable CA2213 // The form is borrowed; this controller only removes its event handlers.
    private Form? _diagnosticForm;
#pragma warning restore CA2213
    private bool _disposed;

    /// <summary>Creates a controller for a control obtained through a tester.</summary>
    public TouchController(ReflectionTester controlTester)
        : this(GetControl(controlTester))
    {
    }

    /// <summary>Creates a controller for a WinForms control.</summary>
    public TouchController(Control control)
    {
        _control = control ?? ThrowHelper.ThrowArgumentNullException<Control>(nameof(control));
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"Controller created for control={_control.GetType().FullName} name='{_control.Name}'.");
        }
        Initialize();
        if (s_diagnosticsEnabled)
        {
            _diagnosticForm = _control.FindForm();
            if (_diagnosticForm != null)
            {
                _diagnosticForm.Activated += TargetFormActivated;
                _diagnosticForm.Deactivate += TargetFormDeactivated;
            }
        }
        EnsureTargetReady(activateForm: true);
        FocusTarget();
    }

    /// <summary>Attempts to initialize Windows touch injection, returning the Win32 error on failure.</summary>
    public static bool TryInitialize(out int errorCode)
    {
        lock (s_initializationLock)
        {
            if (!s_initializationAttempted)
            {
                s_initializationAttempted = true;
                if (s_diagnosticsEnabled)
                {
                    LogDiagnostic($"InitializeTouchInjection begin maxContacts={TouchInterop.MaximumTouchCount} feedback={TouchInterop.TouchFeedbackNone}.");
                }
                try
                {
                    s_initialized = Win32.InitializeTouchInjection(TouchInterop.MaximumTouchCount, TouchInterop.TouchFeedbackNone);
                }
                catch (EntryPointNotFoundException)
                {
                    s_initializationError = TouchInterop.ErrorCallNotImplemented;
                }

                if (!s_initialized && s_initializationError == 0)
                {
                    s_initializationError = Marshal.GetLastWin32Error();
                    if (s_initializationError == 0)
                    {
                        s_initializationError = TouchInterop.ErrorNotSupported;
                    }
                }
            }

            errorCode = s_initializationError;
            if (s_diagnosticsEnabled)
            {
                LogDiagnostic($"InitializeTouchInjection result initialized={s_initialized} error={errorCode}.");
            }
            return s_initialized;
        }
    }

    /// <summary>Injects a single touch down followed by an up.</summary>
    public void Tap(Point controlPoint, int delayMilliseconds = 0)
    {
        if (delayMilliseconds < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(delayMilliseconds), delayMilliseconds, "Delay cannot be negative.");
        }

        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"Tap start localPoint=({controlPoint.X},{controlPoint.Y}) delayMs={delayMilliseconds}; {DescribeTargetState()}");
        }
        int id = DownCore(controlPoint, pumpMessages: true);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        if (delayMilliseconds > 0)
        {
            Thread.Sleep(delayMilliseconds);
        }
        UpCore(id, pumpMessages: true);
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"Tap complete pointerId={id} elapsedMs={watch.ElapsedMilliseconds}; {DescribeTargetState()}");
        }
    }

    /// <summary>Injects two taps with a short interval between them.</summary>
    public void DoubleTap(Point controlPoint, int delayMilliseconds = 10)
    {
        Tap(controlPoint, delayMilliseconds);
        Pump(100);
        Tap(controlPoint, delayMilliseconds);
    }

    /// <summary>Holds a contact in place, periodically updating it, every 50ms,  until the duration elapses.</summary>
    public void Hold(Point controlPoint, TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(duration), duration, "Duration cannot be negative.");
        }

        int id = Down(controlPoint);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        while (watch.Elapsed < duration)
        {
            var remaining = (int)Math.Min(50, Math.Max(1, (duration - watch.Elapsed).TotalMilliseconds));
            Thread.Sleep(remaining);
            Move(id, controlPoint);
        }

        Up(id);
    }

    /// <summary>Moves one contact from start to end over the requested number of frames.</summary>
    public void Swipe(Point start, Point end, int steps = 10)
    {
        ValidateSteps(steps, nameof(steps));
        int id = Down(start);
        for (var step = 1; step <= steps; step++)
        {
            Move(id, Interpolate(start, end, step, steps));
        }
        Up(id);
    }

    /// <summary>Moves two contacts symmetrically between the specified separations.</summary>
    public void Pinch(Point center, int startDistance, int endDistance, int steps = 15)
    {
        ValidateSteps(steps, nameof(steps));
        if (startDistance < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(startDistance), startDistance, "Start distance cannot be negative.");
        }
        if (endDistance < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(endDistance), endDistance, "End distance cannot be negative.");
        }

        EnsureNoActiveContacts();
        Point first = Offset(center, -startDistance / 2.0, 0);
        Point second = Offset(center, startDistance / 2.0, 0);
        int[] ids = DownPair(first, second);
        for (var step = 1; step <= steps; step++)
        {
            double distance = startDistance + ((endDistance - startDistance) * (double)step / steps);
            MovePair(ids, Offset(center, -distance / 2.0, 0), Offset(center, distance / 2.0, 0));
        }
        UpPair(ids);
    }

    /// <summary>Moves two contacts around a center from one angle to another.</summary>
    public void Rotate(Point center, int radius, double startAngleDeg, double endAngleDeg, int steps = 15)
    {
        ValidateSteps(steps, nameof(steps));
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

        EnsureNoActiveContacts();
        int[] ids = DownPair(RotatePoint(center, radius, startAngleDeg), RotatePoint(center, radius, startAngleDeg + 180));
        for (var step = 1; step <= steps; step++)
        {
            double angle = startAngleDeg + ((endAngleDeg - startAngleDeg) * step / steps);
            MovePair(ids, RotatePoint(center, radius, angle), RotatePoint(center, radius, angle + 180));
        }
        UpPair(ids);
    }

    /// <summary>Begins a contact and returns its pointer ID.</summary>
    public int Down(Point controlPoint)
    {
        return DownCore(controlPoint, pumpMessages: true);
    }

    private int DownCore(Point controlPoint, bool pumpMessages)
    {
        ThrowIfDisposed();
        if (_contacts.Count >= TouchInterop.MaximumTouchCount)
        {
            ThrowHelper.ThrowInvalidOperationException("Windows touch injection supports at most ten active contacts.");
        }

        AcquireContactOwnership();
        int id = AllocatePointerId();
        var newContact = new Contact(id, controlPoint);
        var contactAdded = false;
        try
        {
            EnsureTargetReady(activateForm: true, pumpMessages: pumpMessages);
            EnsureTargetWindowUnderPoint(controlPoint);
            var frame = new List<PointerTouchInfo>(_contacts.Count + 1);
            foreach (Contact contact in _contacts.Values)
            {
                frame.Add(CreateInfo(contact, contact.Location, PointerFlags.Update | PointerFlags.InRange | PointerFlags.InContact));
            }
            frame.Add(CreateInfo(newContact, controlPoint, PointerFlags.Down | PointerFlags.InRange | PointerFlags.InContact));
            Inject(frame);
            _contacts.Add(id, newContact);
            CommitScreenLocations(frame);
            contactAdded = true;
        }
        finally
        {
            if (!contactAdded && _contacts.Count == 0)
            {
                ReleaseContactOwnership();
            }
        }
        if (pumpMessages)
        {
            Pump(10);
        }
        return id;
    }

    /// <summary>Moves an active contact to a control-relative point.</summary>
    public void Move(int pointerId, Point controlPoint)
    {
        MoveCore(pointerId, controlPoint, pumpMessages: true);
    }

    private void MoveCore(int pointerId, Point controlPoint, bool pumpMessages)
    {
        ThrowIfDisposed();
        EnsureTargetReady(activateForm: false, pumpMessages: pumpMessages);
        Contact moving = GetContact(pointerId);
        var frame = new List<PointerTouchInfo>(_contacts.Count);
        foreach (Contact contact in _contacts.Values)
        {
            Point location = contact.Id == pointerId ? controlPoint : contact.Location;
            frame.Add(CreateInfo(contact, location, PointerFlags.Update | PointerFlags.InRange | PointerFlags.InContact));
        }
        Inject(frame);
        CommitScreenLocations(frame);
        moving.Location = controlPoint;
        if (pumpMessages)
        {
            Pump(10);
        }
    }

    /// <summary>Ends an active contact.</summary>
    public void Up(int pointerId)
    {
        UpCore(pointerId, pumpMessages: true);
    }

    private void UpCore(int pointerId, bool pumpMessages)
    {
        ThrowIfDisposed();
        GetContact(pointerId);
        EnsureTargetReady(activateForm: false, pumpMessages: pumpMessages);
        var frame = new List<PointerTouchInfo>(_contacts.Count);
        foreach (Contact contact in _contacts.Values)
        {
            PointerFlags flags = contact.Id == pointerId
                ? PointerFlags.Up
                : PointerFlags.Update | PointerFlags.InRange | PointerFlags.InContact;
            frame.Add(CreateInfoAtScreen(contact, contact.ScreenLocation, flags));
        }
        Inject(frame);
        CommitScreenLocations(frame);
        _contacts.Remove(pointerId);
        if (_contacts.Count == 0)
        {
            ReleaseContactOwnership();
        }
        if (pumpMessages)
        {
            Pump(10);
        }
    }

    /// <summary>Releases all active contacts and prevents further use of the controller.</summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        if (_contacts.Count > 0)
        {
            var frame = new List<PointerTouchInfo>(_contacts.Count);
            foreach (Contact contact in _contacts.Values)
            {
                frame.Add(CreateInfoAtScreen(contact, contact.ScreenLocation, PointerFlags.Up));
            }
            Inject(frame);
            _contacts.Clear();
            ReleaseContactOwnership();
            Pump(10);
        }

        if (_diagnosticForm != null)
        {
            _diagnosticForm.Activated -= TargetFormActivated;
            _diagnosticForm.Deactivate -= TargetFormDeactivated;
            _diagnosticForm = null;
        }

        _disposed = true;
    }

    private static Control GetControl(ReflectionTester? controlTester)
    {
        if (controlTester == null)
        {
            ThrowHelper.ThrowArgumentNullException(nameof(controlTester));
        }
        return controlTester?.TheObject as Control
            ?? ThrowHelper.ThrowArgumentException<Control>("Touch injection requires a control-based tester.", nameof(controlTester));
    }

    private static void Initialize()
    {
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic("Initialize requested.");
        }
        if (!TryInitialize(out int errorCode))
        {
            ThrowHelper.ThrowWin32Exception(errorCode, "Windows touch injection could not be initialized. An interactive desktop may be required.");
        }
    }

    private static string CreateDiagnosticsContext()
    {
        using var process = System.Diagnostics.Process.GetCurrentProcess();
        object[] attributes = typeof(TouchController).Assembly.GetCustomAttributes(typeof(System.Runtime.Versioning.TargetFrameworkAttribute), false);
        string targetFramework = attributes.Length == 0
            ? "unknown"
            : ((System.Runtime.Versioning.TargetFrameworkAttribute)attributes[0]).FrameworkName;
        return $"tfm={targetFramework} runtime={Environment.Version} os={Environment.OSVersion.Version} pid={process.Id} session={process.SessionId} arch={(Environment.Is64BitProcess ? "x64" : "x86")} userInteractive={SystemInformation.UserInteractive}";
    }

    private static void LogDiagnostic(string message)
    {
        if (s_diagnosticsEnabled)
        {
            Console.WriteLine($"[TouchController {DateTime.UtcNow:O}] {s_diagnosticsContext} {message}");
        }
    }

    private static string DescribeWindow(IntPtr handle)
    {
        if (handle == IntPtr.Zero)
        {
            return "hwnd=0";
        }

        var title = new System.Text.StringBuilder(256);
        var className = new System.Text.StringBuilder(256);
        int titleLength = Win32.GetWindowText(handle, title, title.Capacity);
        int classLength = Win32.GetClassName(handle, className, className.Capacity);
        uint threadId = Win32.GetWindowThreadProcessId(handle, out uint processId);
        return $"hwnd=0x{handle.ToInt64():X} pid={processId} tid={threadId} class='{(classLength > 0 ? className.ToString() : string.Empty)}' title='{(titleLength > 0 ? title.ToString() : string.Empty)}'";
    }

    private void TargetFormActivated(object? sender, EventArgs e)
    {
        LogDiagnostic($"Target form Activated; {DescribeTargetState()}");
    }

    private void TargetFormDeactivated(object? sender, EventArgs e)
    {
        LogDiagnostic($"Target form Deactivate; {DescribeTargetState()}");
    }

    private string DescribeTargetState()
    {
        Form? form = _control.FindForm();
        string controlHandle = _control.IsHandleCreated ? $"0x{_control.Handle.ToInt64():X}" : "none";
        string formHandle = form != null && form.IsHandleCreated ? $"0x{form.Handle.ToInt64():X}" : "none";
        string formState = form == null
            ? "none"
            : $"visible={form.Visible} active={ReferenceEquals(Form.ActiveForm, form)} minimized={form.WindowState == FormWindowState.Minimized} bounds={form.Bounds}";
        IntPtr foreground = Win32.GetForegroundWindow();
        return $"foreground[{DescribeWindow(foreground)}] formHandle={formHandle} form[{formState}] controlHandle={controlHandle} controlVisible={_control.Visible} controlEnabled={_control.Enabled} controlFocused={_control.Focused} controlCapture={_control.Capture} controlBounds={_control.Bounds} cursor={Cursor.Position} virtualScreen={SystemInformation.VirtualScreen}";
    }

    private static string DescribeContact(PointerTouchInfo contact)
    {
        PointerInfo pointer = contact.PointerInfo;
        return $"id={pointer.PointerId} type={pointer.PointerType} flags={pointer.PointerFlags} frame={pointer.FrameId} target=0x{pointer.HwndTarget.ToInt64():X} pixel=({pointer.PixelLocation.X},{pointer.PixelLocation.Y}) rawPixel=({pointer.PixelLocationRaw.X},{pointer.PixelLocationRaw.Y}) himetric=({pointer.HimetricLocation.X},{pointer.HimetricLocation.Y}) contact=({contact.Contact.Left},{contact.Contact.Top},{contact.Contact.Right},{contact.Contact.Bottom}) mask={contact.TouchMask} pressure={contact.Pressure} time={pointer.Time} performanceCount={pointer.PerformanceCount}";
    }

    private void EnsureTargetReady(bool activateForm = true, bool pumpMessages = true)
    {
        ThrowIfDisposed();
        if (_control.IsDisposed || !_control.Visible)
        {
            ThrowHelper.ThrowInvalidOperationException("The control must be visible and not disposed before injecting touch input.");
        }

        if (!_control.IsHandleCreated)
        {
            _ = _control.Handle;
        }

        Form? form = _control.FindForm();
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"EnsureTargetReady activateForm={activateForm}; {DescribeTargetState()}");
        }
        if (form != null)
        {
            if (!form.Visible)
            {
                ThrowHelper.ThrowInvalidOperationException("Show the form on the interactive desktop before injecting touch input.");
            }
            if (activateForm)
            {
                if (form.WindowState == FormWindowState.Minimized)
                {
                    form.WindowState = FormWindowState.Normal;
                }
                ActivateForm(form);
            }
        }
        if (pumpMessages)
        {
            Application.DoEvents();
        }
    }

    private void EnsureTargetWindowUnderPoint(Point controlPoint)
    {
        Form? form = _control.FindForm();
        if (form == null)
        {
            return;
        }

        EnsureTargetWindowUnderScreenPoint(_control.PointToScreen(controlPoint));
    }

    private void EnsureTargetWindowUnderScreenPoint(Point screenPoint)
    {
        Form? form = _control.FindForm();
        if (form == null)
        {
            return;
        }

        IntPtr hitWindow = Win32.WindowFromPoint(new NativePoint(screenPoint.X, screenPoint.Y));
        IntPtr hitRoot = hitWindow == IntPtr.Zero ? IntPtr.Zero : Win32.GetAncestor(hitWindow, 2);
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"HitTest point=({screenPoint.X},{screenPoint.Y}) hitWindow[{DescribeWindow(hitWindow)}] hitRoot[{DescribeWindow(hitRoot)}] target=0x{form.Handle.ToInt64():X}; {DescribeTargetState()}");
        }
        if (hitRoot != form.Handle)
        {
            if (form.WindowState == FormWindowState.Minimized)
            {
                form.WindowState = FormWindowState.Normal;
            }
            ActivateForm(form);
            Application.DoEvents();

            hitWindow = Win32.WindowFromPoint(new NativePoint(screenPoint.X, screenPoint.Y));
            hitRoot = hitWindow == IntPtr.Zero ? IntPtr.Zero : Win32.GetAncestor(hitWindow, 2);
            if (s_diagnosticsEnabled)
            {
                LogDiagnostic($"HitTest after activation point=({screenPoint.X},{screenPoint.Y}) hitWindow[{DescribeWindow(hitWindow)}] hitRoot[{DescribeWindow(hitRoot)}] target=0x{form.Handle.ToInt64():X}; {DescribeTargetState()}");
            }
            if (hitRoot != form.Handle)
            {
                ThrowHelper.ThrowInvalidOperationException(
                    $"The touch target is covered at screen point ({screenPoint.X},{screenPoint.Y}); " +
                    $"Windows would route the contact to window 0x{hitRoot.ToInt64():X} instead of 0x{form.Handle.ToInt64():X}.");
            }
        }
    }

    private static void ActivateForm(Form form)
    {
        IntPtr formHandle = form.Handle;
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"ActivateForm begin target=0x{formHandle.ToInt64():X} minimized={form.WindowState == FormWindowState.Minimized} visible={form.Visible} foreground[{DescribeWindow(Win32.GetForegroundWindow())}].");
        }
        IntPtr foreground = Win32.GetForegroundWindow();
        uint foregroundThread = foreground == IntPtr.Zero
            ? 0
            : Win32.GetWindowThreadProcessId(foreground, out _);
        uint formThread = Win32.GetWindowThreadProcessId(formHandle, out _);
        var attached = false;
        var foregroundRequestAccepted = false;
        var bringToTopAccepted = false;
        try
        {
            if (foregroundThread != 0 && foregroundThread != formThread)
            {
                attached = Win32.AttachThreadInput(formThread, foregroundThread, true);
            }
            foregroundRequestAccepted = Win32.SetForegroundWindow(formHandle);
            bringToTopAccepted = Win32.BringWindowToTop(formHandle);
            form.Activate();
        }
        finally
        {
            if (attached)
            {
                Win32.AttachThreadInput(formThread, foregroundThread, false);
            }
        }

        var watch = System.Diagnostics.Stopwatch.StartNew();
        while (!form.IsDisposed && Win32.GetForegroundWindow() != formHandle && watch.ElapsedMilliseconds < 1000)
        {
            Application.DoEvents();
            Thread.Sleep(10);
            if (Win32.GetForegroundWindow() != formHandle)
            {
                IntPtr retryForeground = Win32.GetForegroundWindow();
                uint retryForegroundThread = retryForeground == IntPtr.Zero
                    ? 0
                    : Win32.GetWindowThreadProcessId(retryForeground, out _);
                bool retryAttached = retryForegroundThread != 0 && retryForegroundThread != formThread &&
                    Win32.AttachThreadInput(formThread, retryForegroundThread, true);
                try
                {
                    foregroundRequestAccepted = Win32.SetForegroundWindow(formHandle);
                    bringToTopAccepted = Win32.BringWindowToTop(formHandle);
                    form.Activate();
                }
                finally
                {
                    if (retryAttached)
                    {
                        Win32.AttachThreadInput(formThread, retryForegroundThread, false);
                    }
                }
            }
        }

        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"ActivateForm complete target=0x{formHandle.ToInt64():X} foreground[{DescribeWindow(Win32.GetForegroundWindow())}] setForegroundAccepted={foregroundRequestAccepted} bringToTopAccepted={bringToTopAccepted} inputThreadsAttached={attached} elapsedMs={watch.ElapsedMilliseconds} disposed={form.IsDisposed}.");
        }
    }

    private void FocusTarget()
    {
        Form? form = _control.FindForm();
        IntPtr foreground = Win32.GetForegroundWindow();
        IntPtr foregroundRoot = foreground == IntPtr.Zero ? IntPtr.Zero : Win32.GetAncestor(foreground, 2);
        bool formIsForeground = form == null || foregroundRoot == form.Handle;
        if (!formIsForeground)
        {
            ThrowHelper.ThrowInvalidOperationException(
                $"Cannot inject touch because Windows has not activated the target form '{form!.Name}'. " +
                $"Foreground window is {DescribeWindow(foreground)}; bring the target form to the foreground and retry.");
        }

        bool focusAccepted = !_control.CanSelect || _control.Focused || _control.Focus();
        bool focused = _control.Focused;
        foreground = Win32.GetForegroundWindow();
        foregroundRoot = foreground == IntPtr.Zero ? IntPtr.Zero : Win32.GetAncestor(foreground, 2);
        formIsForeground = form == null || foregroundRoot == form.Handle;
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"FocusTarget control={_control.Name} canSelect={_control.CanSelect} focusAccepted={focusAccepted} focused={focused} formIsForeground={formIsForeground}; {DescribeTargetState()}");
        }
        if (_control.CanSelect && (!focusAccepted || !focused))
        {
            ThrowHelper.ThrowInvalidOperationException($"Could not focus the touch target control '{_control.Name}' before injecting touch input.");
        }
        if (!formIsForeground)
        {
            ThrowHelper.ThrowInvalidOperationException(
                $"Windows deactivated the target form '{form!.Name}' before touch injection. " +
                $"Foreground window is {DescribeWindow(foreground)}; bring the target form to the foreground and retry.");
        }
    }

    private void Inject(List<PointerTouchInfo> frame)
    {
        if (frame.Count == 0)
        {
            ThrowHelper.ThrowInvalidOperationException("A touch frame must contain at least one contact.");
        }

        lock (s_contactOwnershipLock)
        {
            if (!ReferenceEquals(s_contactOwner, this))
            {
                ThrowHelper.ThrowInvalidOperationException("This controller does not own the active desktop touch contacts.");
            }
        }

        PointerTouchInfo[] contacts = frame.ToArray();
        var beginsContact = false;
        foreach (PointerTouchInfo contact in contacts)
        {
            var screenPoint = new Point(contact.PointerInfo.PixelLocation.X, contact.PointerInfo.PixelLocation.Y);
            EnsureTargetWindowUnderScreenPoint(screenPoint);
            beginsContact |= (contact.PointerInfo.PointerFlags & PointerFlags.Down) != 0;
        }
        if (beginsContact)
        {
            FocusTarget();
        }

        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"Inject begin count={contacts.Length} pointerSize={IntPtr.Size} pointerInfoSize={Marshal.SizeOf<PointerInfo>()} touchInfoSize={Marshal.SizeOf<PointerTouchInfo>()} contacts=[{string.Join("; ", Array.ConvertAll(contacts, DescribeContact))}]; {DescribeTargetState()}");
        }
        if (!Win32.InjectTouchInput((uint)contacts.Length, contacts))
        {
            int errorCode = Marshal.GetLastWin32Error();
            if (s_diagnosticsEnabled)
            {
                LogDiagnostic($"Inject FAILED error={errorCode} ({new System.ComponentModel.Win32Exception(errorCode).Message}); {DescribeTargetState()}");
            }
            string details = string.Join("; ", Array.ConvertAll(contacts, contact =>
                $"id={contact.PointerInfo.PointerId}, type={contact.PointerInfo.PointerType}, flags={contact.PointerInfo.PointerFlags}, " +
                $"pixel=({contact.PointerInfo.PixelLocation.X},{contact.PointerInfo.PixelLocation.Y}), " +
                $"himetric=({contact.PointerInfo.HimetricLocation.X},{contact.PointerInfo.HimetricLocation.Y}), " +
                $"rawPixel=({contact.PointerInfo.PixelLocationRaw.X},{contact.PointerInfo.PixelLocationRaw.Y}), " +
                $"rawHimetric=({contact.PointerInfo.HimetricLocationRaw.X},{contact.PointerInfo.HimetricLocationRaw.Y}), " +
                $"contact=({contact.Contact.Left},{contact.Contact.Top},{contact.Contact.Right},{contact.Contact.Bottom}), " +
                $"contactRaw=({contact.ContactRaw.Left},{contact.ContactRaw.Top},{contact.ContactRaw.Right},{contact.ContactRaw.Bottom}), " +
                $"touchMask={contact.TouchMask}, touchFlags={contact.TouchFlags}, pressure={contact.Pressure}, " +
                $"time={contact.PointerInfo.Time}, performanceCount={contact.PointerInfo.PerformanceCount}"));
            Rectangle bounds = SystemInformation.VirtualScreen;
            ThrowHelper.ThrowWin32Exception(errorCode,
                $"Windows rejected touch frame (count={contacts.Length}, PointerInfoSize={Marshal.SizeOf<PointerInfo>()}, " +
                $"PointerTouchInfoSize={Marshal.SizeOf<PointerTouchInfo>()}, pointerSize={IntPtr.Size}, " +
                $"virtualScreen=({bounds.Left},{bounds.Top},{bounds.Right},{bounds.Bottom})): {details}");
        }
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"Inject accepted count={contacts.Length}; {DescribeTargetState()}");
        }
    }

    private PointerTouchInfo CreateInfo(Contact contact, Point controlPoint, PointerFlags flags)
    {
        Point screenPoint = _control.PointToScreen(controlPoint);
        Rectangle bounds = SystemInformation.VirtualScreen;
        if (!bounds.Contains(screenPoint))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(controlPoint), controlPoint, "The touch point must be within the virtual screen bounds.");
        }

        return CreateInfoAtScreen(contact, screenPoint, flags);
    }

    private static PointerTouchInfo CreateInfoAtScreen(Contact contact, Point screenPoint, PointerFlags flags)
    {
        Rectangle bounds = SystemInformation.VirtualScreen;
        if (!bounds.Contains(screenPoint))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(screenPoint), screenPoint, "The touch point must be within the virtual screen bounds.");
        }

        var contactRect = new NativeRect
        {
            Left = Math.Max(bounds.Left, screenPoint.X - 2),
            Top = Math.Max(bounds.Top, screenPoint.Y - 2),
            Right = Math.Min(bounds.Right, screenPoint.X + 2),
            Bottom = Math.Min(bounds.Bottom, screenPoint.Y + 2)
        };
        var pixelPoint = new NativePoint(screenPoint.X, screenPoint.Y);
        // InjectTouchInput rejects the raw and HIMETRIC coordinate fields when explicitly populated.
        var pointerInfo = new PointerInfo
        {
            PointerType = TouchInterop.PointerTypeTouch,
            PointerId = (uint)contact.Id,
            PointerFlags = flags,
            PixelLocation = pixelPoint
        };

        return new PointerTouchInfo
        {
            PointerInfo = pointerInfo,
            TouchFlags = TouchInterop.TouchFlagsNone,
            TouchMask = TouchMask.ContactArea | TouchMask.Orientation | TouchMask.Pressure,
            Contact = contactRect,
            Orientation = TouchInterop.TouchOrientation,
            Pressure = TouchInterop.TouchPressure
        };
    }

    private void SendUpdateFrame()
    {
        var frame = new List<PointerTouchInfo>(_contacts.Count);
        foreach (Contact contact in _contacts.Values)
        {
            frame.Add(CreateInfoAtScreen(contact, contact.ScreenLocation, PointerFlags.Update | PointerFlags.InRange | PointerFlags.InContact));
        }
        Inject(frame);
        CommitScreenLocations(frame);
        Pump(10);
    }

    private void CommitScreenLocations(List<PointerTouchInfo> frame)
    {
        foreach (PointerTouchInfo touchInfo in frame)
        {
            if ((touchInfo.PointerInfo.PointerFlags & PointerFlags.Up) == 0 &&
                _contacts.TryGetValue((int)touchInfo.PointerInfo.PointerId, out Contact? contact))
            {
                contact.ScreenLocation = new Point(touchInfo.PointerInfo.PixelLocation.X, touchInfo.PointerInfo.PixelLocation.Y);
            }
        }
    }

    private int[] DownPair(Point first, Point second)
    {
        AcquireContactOwnership();
        var firstContact = new Contact(AllocatePointerId(), first);
        var secondContact = new Contact(AllocatePointerId(), second);
        var contactsAdded = false;
        try
        {
            EnsureTargetReady();
            EnsureTargetWindowUnderPoint(first);
            EnsureTargetWindowUnderPoint(second);
            var frame = new List<PointerTouchInfo>
            {
                CreateInfo(firstContact, first, PointerFlags.Down | PointerFlags.InRange | PointerFlags.InContact),
                CreateInfo(secondContact, second, PointerFlags.Down | PointerFlags.InRange | PointerFlags.InContact)
            };
            Inject(frame);
            _contacts.Add(firstContact.Id, firstContact);
            _contacts.Add(secondContact.Id, secondContact);
            CommitScreenLocations(frame);
            contactsAdded = true;
        }
        finally
        {
            if (!contactsAdded)
            {
                ReleaseContactOwnership();
            }
        }
        Pump(10);
        return new[] { firstContact.Id, secondContact.Id };
    }

    private void MovePair(int[] ids, Point first, Point second)
    {
        Contact firstContact = GetContact(ids[0]);
        Contact secondContact = GetContact(ids[1]);
        var frame = new List<PointerTouchInfo>
        {
            CreateInfo(firstContact, first, PointerFlags.Update | PointerFlags.InRange | PointerFlags.InContact),
            CreateInfo(secondContact, second, PointerFlags.Update | PointerFlags.InRange | PointerFlags.InContact)
        };
        Inject(frame);
        CommitScreenLocations(frame);
        firstContact.Location = first;
        secondContact.Location = second;
        Pump(10);
    }

    private void UpPair(int[] ids)
    {
        Contact firstContact = GetContact(ids[0]);
        Contact secondContact = GetContact(ids[1]);
        EnsureTargetReady(activateForm: false);
        Inject(new List<PointerTouchInfo>
        {
            CreateInfoAtScreen(firstContact, firstContact.ScreenLocation, PointerFlags.Up),
            CreateInfoAtScreen(secondContact, secondContact.ScreenLocation, PointerFlags.Up)
        });
        _contacts.Remove(ids[0]);
        _contacts.Remove(ids[1]);
        if (_contacts.Count == 0)
        {
            ReleaseContactOwnership();
        }
        Pump(10);
    }

    private void AcquireContactOwnership()
    {
        lock (s_contactOwnershipLock)
        {
            if (s_contactOwner != null && !ReferenceEquals(s_contactOwner, this))
            {
                ThrowHelper.ThrowInvalidOperationException("Another TouchController already has active desktop contacts.");
            }
            if (ReferenceEquals(s_contactOwner, this))
            {
                return;
            }
        }

        var wait = System.Diagnostics.Stopwatch.StartNew();
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic("Waiting for desktop contact mutex.");
        }

        bool acquired;
        try
        {
            acquired = s_desktopContactMutex.WaitOne(TimeSpan.FromSeconds(30));
        }
        catch (AbandonedMutexException)
        {
            acquired = true;
        }
        if (!acquired)
        {
            ThrowHelper.ThrowInvalidOperationException("Timed out waiting for another process to finish injecting desktop touch contacts.");
        }

        lock (s_contactOwnershipLock)
        {
            s_contactOwner = this;
            _ownsDesktopContactMutex = true;
            _contactOwnershipThreadId = Environment.CurrentManagedThreadId;
        }
        if (s_diagnosticsEnabled)
        {
            LogDiagnostic($"Acquired desktop contact mutex waitMs={wait.ElapsedMilliseconds}.");
        }
    }

    private void ReleaseContactOwnership()
    {
        lock (s_contactOwnershipLock)
        {
            if (ReferenceEquals(s_contactOwner, this))
            {
                if (_contactOwnershipThreadId != Environment.CurrentManagedThreadId)
                {
                    ThrowHelper.ThrowInvalidOperationException("Touch contacts must be released on the thread that started the contact sequence.");
                }

                s_contactOwner = null;
                _contactOwnershipThreadId = 0;
                if (_ownsDesktopContactMutex)
                {
                    _ownsDesktopContactMutex = false;
                    s_desktopContactMutex.ReleaseMutex();
                    if (s_diagnosticsEnabled)
                    {
                        LogDiagnostic("Released desktop contact mutex.");
                    }
                }
            }
        }
    }

    private Contact GetContact(int pointerId)
    {
        if (!_contacts.TryGetValue(pointerId, out Contact? contact))
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(pointerId), pointerId, "The pointer ID is not active in this controller.");
        }
        return contact!;
    }

    private static int AllocatePointerId()
    {
        int id = Interlocked.Increment(ref s_nextPointerId);
        if (id > TouchInterop.PointerIdMaximum)
        {
            Interlocked.CompareExchange(ref s_nextPointerId, 1, id);
            id = 1;
        }
        return id;
    }

    private static Point Interpolate(Point start, Point end, int step, int steps)
    {
        return new Point(
            (int)Math.Round(start.X + ((end.X - start.X) * (double)step / steps)),
            (int)Math.Round(start.Y + ((end.Y - start.Y) * (double)step / steps)));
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

    private static void ValidateSteps(int steps, string parameterName)
    {
        if (steps < 1)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(parameterName, steps, "At least one movement frame is required.");
        }
    }

    private void EnsureNoActiveContacts()
    {
        ThrowIfDisposed();
        if (_contacts.Count != 0)
        {
            ThrowHelper.ThrowInvalidOperationException("Complete or release active contacts before starting a gesture helper.");
        }
    }

    private static void Pump(int delayMilliseconds)
    {
        Application.DoEvents();
        if (delayMilliseconds > 0)
        {
            Thread.Sleep(delayMilliseconds);
        }
        Application.DoEvents();
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            ThrowHelper.ThrowObjectDisposedException(nameof(TouchController));
        }
    }
}
