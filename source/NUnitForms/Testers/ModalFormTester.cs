#region Copyright (c) 2003-2005, Luke T. Maxon : 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2003-2005, Luke T. Maxon
' Modernisation 2026-2026 Smurf.IV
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
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using NUnit.WinForms.Util;

namespace NUnit.WinForms.Testers;

/// <summary>
/// Used to specify a handler for a Modal form that is displayed during testing.
/// </summary>
/// <param name="name">Title of the form. Note that the titles of the file dialog boxes are not reliable.</param>
/// <param name="hWnd">Handle of the modal form. Can be passed to the constructors of the dialog box testers.</param>
/// <param name="form">Reference to the modal form. Null if it is a dialog box.</param>
public delegate void ModalFormHandler(string name, IntPtr hWnd, Form form);
/// <summary>
/// Same as ModalFormHandler, without the form argument.
/// </summary>
public delegate void DialogBoxHandler(string name, IntPtr hWnd);

/// <summary>
/// A delegate for modal form activation events. This delegate is obsolete.
/// </summary>
[Obsolete]
public delegate void ModalFormActivated();

///<summary>
/// A class for testing Modal Forms.
///</summary>
public class ModalFormTester : IDisposable
{
    // ReSharper disable InconsistentNaming
    private const int HCBT_DESTROYWND = 4;
    private const int HCBT_ACTIVATE = 5;
    // ReSharper restore InconsistentNaming


    /// <summary>
    /// Gets or sets the handler for modal form events.
    /// </summary>
    public ModalFormHandler? FormHandler { get; set; }

    internal bool HasPendingModernHandler => FormHandler != null && FormHandler != (ModalFormHandler)Adapter;

    private Win32.CBTCallback? callback;
    private IntPtr handleToHook = IntPtr.Zero;

    /// <summary>
    /// This list is used to keep track of which windows that have been created.
    /// </summary>
    private readonly List<IntPtr> hwndList;

    /// <summary>
    /// True if we have begun listening for CBT Activate events.
    /// </summary>
    private bool listening;

    /// <summary>
    /// Initializes a new instance of the <see cref="ModalFormTester"/> class.
    /// </summary>
    public ModalFormTester()
    {
        hwndList = [];
        unexpectedModals = [];
        BeginListening();
    }

    #region IDisposable Members

    ///<summary>
    /// Disposes any resources being managed.
    ///</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Removes the CBT hook used to listen for modal windows.
    /// </summary>
    /// <param name="disposing">
    /// <see langword="true"/> to release both managed and unmanaged resources;
    /// <see langword="false"/> to release only unmanaged resources.
    /// </param>
    protected virtual void Dispose(bool disposing)
    {
        // The windows hook is a native resource, so it is released from both Dispose() and the finalizer.
        if (handleToHook != IntPtr.Zero)
        {
            Win32.UnhookWindowsHookEx(handleToHook);
            handleToHook = IntPtr.Zero;
        }
    }

    #endregion

    /// <summary>
    /// Clears the list of open windows. Should be called from Setup to ensure no windows are in the list when starting a new test case.
    /// </summary>
    public void ClearWindowList()
    {
        // Clear the list of open windows. Should be called from Setup to make sure no windows is in the list 
        // when starting a new testcase.
        hwndList.Clear();
    }

    /// <summary>
    /// Releases the resources used by the modal form tester.
    /// </summary>
    ~ModalFormTester()
    {
        Dispose(false);
    }

    /// <summary>
    /// Result information from a modal form test verification.
    /// </summary>
    public class Result
    {
        private readonly bool allModalsShown;

        /// <summary>
        /// Gets a value indicating whether all expected modal forms were shown.
        /// </summary>
        public bool AllModalsShown => allModalsShown;

        private readonly List<string> unexpectedModals;

        /// <summary>
        /// Gets the list of unexpected modal forms that were shown.
        /// </summary>
        public IEnumerable<string> UnexpectedModals => unexpectedModals;

        /// <summary>
        /// Gets a value indicating whether any unexpected modal form was shown.
        /// </summary>
        public bool UnexpectedModalWasShown => unexpectedModals.Count > 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="Result"/> class.
        /// </summary>
        /// <param name="allShown">Whether all expected modals were shown.</param>
        /// <param name="unexpected">The list of unexpected modal form names.</param>
        public Result(bool allShown, List<string> unexpected)
        {
            allModalsShown = allShown;
            unexpectedModals = unexpected;
        }
    }

    /// <summary>
    /// Verifies that all expected handlers were invoked,
    /// and that no unexpected ones were.
    /// </summary>
    public Result Verify()
    {
        bool allModalsShown = !HasPendingModernHandler;
        foreach (string name in handlers.Keys)
        {
            Handler? h = handlers[name] as Handler;
            if (h is null)
            {
                ThrowHelper.ThrowFormsTestAssertionException($"No modal handler is registered for '{name}'.");
            }
            if (!h.Verify())
            {
                allModalsShown = false;
            }
        }

        var result = new Result(allModalsShown, unexpectedModals);
        unexpectedModals = [];
        return result;
    }

    private void BeginListening()
    {
        if (!listening)
        {
            listening = true;
            // Note: the callback is saved as a member to keep the CLR from shuffling off the pointer
            // before the callback is used.
            // If we try to assign the call back "inline" we get memory violation errors.
            callback = Callback_ModalListener;
            handleToHook = Win32.SetWindowsHookEx(HCBT_ACTIVATE, callback, IntPtr.Zero, Win32.GetCurrentThreadId());
        }
    }

    private void Invoke(string? name, IntPtr hWnd, Form form)
    {
        if (name == null)
        {
            return;
        }

        if (name.Length == 0)
        {
            name = "Unnamed";
        }

        ModalFormHandler? h = FormHandler;
        if (FormHandler == null)
        {
            h = UnexpectedModal;
        }

        bool isLegacyHandler = h == (ModalFormHandler)Adapter;
        h(name, hWnd, form);
        if (!isLegacyHandler && FormHandler == h)
        {
            FormHandler = null; // It has been invoked so set to null for the verify to pass
        }
    }

    private List<string> unexpectedModals;

    private void UnexpectedModal(string name, IntPtr hWnd, Form form)
    {

        Win32.DestroyWindow(hWnd);
        unexpectedModals.Add(name);
    }



    /// <summary>
    /// CBT callback called when a form is activated.
    /// If the newly activated form is modal, invoke the registered handler.
    /// </summary>
    private IntPtr Callback_ModalListener(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code == HCBT_ACTIVATE)
        {
            // Some controls sends an HCBT_ACTIVATE when changed for example tabPages. We do not 
            // want our handler to be called when a tabPage is changed. This is a problem in Modal
            // modal windows.
            if (!hwndList.Contains(wParam))
            {
                hwndList.Add(wParam);
                FindWindowNameAndInvokeHandler(wParam);
            }
        }
        else if (code == HCBT_DESTROYWND)
        {
            // Need to remove the handle when the window is destroyed.

            if (hwndList.Contains(wParam))
            {
                hwndList.Remove(wParam);
            }
        }

        return Win32.CallNextHookEx(handleToHook, code, wParam, lParam);
    }

    private static void RemoveModal(IntPtr hwnd)
    {
        string? name = null;

        if (Form.FromHandle(hwnd) is Form { Modal: true } form)
        {
            name = form.Name;
        }
        else if (WindowHandle.IsDialog(hwnd))
        {
            name = WindowHandle.GetCaption(hwnd) ?? string.Empty;
        }

    }
    private void FindWindowNameAndInvokeHandler(IntPtr hwnd)
    {
        string? name = null;

        var form = Form.FromHandle(hwnd) as Form;
        if (form is { Modal: true })
        {
            name = form.Text;
        }
        else if (WindowHandle.IsDialog(hwnd))
        {
            name = WindowHandle.GetCaption(hwnd) ?? string.Empty;
        }

        Invoke(name, hwnd, form);
    }

    // Old interface compatibility


    ///<summary>
    /// Registers an expected handler for the given form caption.
    ///</summary>
    ///<param name="name">The caption of the form to handle.</param>
    ///<param name="handler">The handler.</param>
    [Obsolete]
    public void ExpectModal(string name, ModalFormActivated handler)
    {
        ExpectModal(name, handler, true);
    }

    ///<summary>
    /// Registers an expected or unexpected handler for the given form caption.
    ///</summary>
    ///<param name="name">The caption of the form to handle.</param>
    ///<param name="handler">The handler.</param>
    ///<param name="expected">True if this handler is expected; false if this handler is not expected.</param>
    [Obsolete]
    public void ExpectModal(string name, ModalFormActivated handler, bool expected)
    {
        if (name.Length == 0)
        {
            name = "Unnamed";
        }

        FormHandler = Adapter;
        handlers[name] = new Handler(_ => ((Delegate)handler).DynamicInvoke(), (expected ? 1 : 0), name);
    }

    private void Adapter(string? name, IntPtr hWnd, Form? f)
    {
        if (name == null)
        {
            return;
        }

        if (name.Length == 0)
        {
            name = "Unnamed";
        }

        // Vista 64 hack
        if (name.Equals("Save as", StringComparison.OrdinalIgnoreCase)
            || name.Equals("Enregistrer sous", StringComparison.OrdinalIgnoreCase))
        {
            name = FileDialogTester.InitialFileDialogName;
        }

        if (handlers[name] == null && f != null && handlers[f.Text] != null)
        {
            name = f.Text;
        }

        if (handlers[name] is not Handler namedHandler)
        {
            namedHandler = Add(name, UnexpectedModal, 0);
        }
        namedHandler.Invoke(hWnd);
    }

    ///<summary>
    /// Registers an expected or unexpected handler for the given form caption.
    ///</summary>
    ///<param name="name">The caption of the form to handle.</param>
    ///<param name="handler">The handler.</param>
    ///<param name="expectedCount">number of times this handler is expected</param>
    internal Handler Add(string name, Action<IntPtr> handler, int expectedCount)
    {
        var handlerObject = new Handler(handler, expectedCount, name);
        handlers[name] = handlerObject;
        return handlerObject;
    }


    /// <summary>
    /// Tries to click the OK button of the modal form.
    ///</summary>
#pragma warning disable CA1822 // This callback is registered as an instance-bound modal handler.
    public void UnexpectedModal(IntPtr hWnd)
    {
        var messageBox = new MessageBoxTester(hWnd);
        messageBox.ClickOk();
    }
#pragma warning restore CA1822

    private readonly Hashtable handlers = new();

    /// <summary>
    /// This class encapsulates a event handler
    /// along with information on whether it was
    /// expected to be called, and if it was actually called.
    /// </summary>
    internal class Handler
    {
        private readonly int expectedCount;
        private readonly Action<IntPtr> handler;
        private readonly string name;
        private int invokedCount;

        /// <summary>
        /// Constructs a new <see cref="Handler"/>.
        /// </summary>
        public Handler(Action<IntPtr> handler, int expectedTimes, string name)
        {
            this.handler = handler;
            expectedCount = expectedTimes;
            this.name = name;
        }

        public string Name => name;

        /// <summary>
        /// Verify that this handler was either expected and invoked,
        /// or not expected and not invoked.
        /// </summary>
        public bool Verify()
        {
            return expectedCount == invokedCount;
        }

        /// <summary>
        /// Invokes the wrapped event handler with the given window handle.
        /// </summary>
        /// <param name="hWnd"></param>
        public void Invoke(IntPtr hWnd)
        {
            invokedCount++;
            try
            {
                handler(hWnd);
            }
            catch (TargetInvocationException ex)
            {
                // Unwrap any exceptions that happen in the Reflection layer.
                if (ex.InnerException != null)
                {
                    throw ex.InnerException;
                }
            }
        }

        public string GetError()
        {
            if (Verify())
            {
                ThrowHelper.ThrowInvalidOperationException("Don't call GetError when there are no errors");
            }
            return $"expected {expectedCount} invocations of modal, but was invoked {invokedCount} times";
        }
    }
}