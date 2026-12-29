#region Copyright (c) 2003-2005, Luke T. Maxon : 2026-2027 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2003-2005, Luke T. Maxon
' Modernisation 2026-2027 Smurf.IV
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
using System.Reflection;
using System.Windows.Forms;
using NUnit.Framework;
using NUnit.WinForms.Finders;
using NUnit.WinForms.SendKey;
using NUnit.WinForms.Testers;
using NUnit.WinForms.Util;
using NUnit.WinForms.Win32Interop;

namespace NUnit.WinForms;

/// <summary>
/// One of three base classes for your NUnitForms tests.  This one can be
/// used by people who do not need or want "built-in" Assert functionality.
///
/// This is the recommended base class for all unit tests that use NUnitForms.  
/// </summary>
/// <remarks>
/// You should probably extend this class to create all of your test fixtures.  The benefit is that
/// this class implements setup and teardown methods that clean up after your test.  Any forms that
/// are created and displayed during your test are cleaned up by the tear down method.  This base
/// class also provides easy access to keyboard and mouse controllers.  It has a method that allows
/// you to set up a handler for modal dialog boxes.  It allows your tests to run on a separate 
/// (usually hidden) desktop so that they are faster and do not interfere with your normal desktop
/// activity.  Use NUnit's SetUp and TearDown attributes for custom setup and teardown behavior.
/// Multiple attributed lifecycle methods are supported.
/// </remarks>
public class NUnitFormTest : IDisposable
{
    // In newer WinForms (e.g., .NET 10), the backing field for UserInteractive may be renamed/removed.
    // Probe known internal names and fall back gracefully if none are present.
    private static readonly FieldInfo? isUserInteractive =
        typeof(SystemInformation).GetField("isUserInteractive", BindingFlags.Static | BindingFlags.NonPublic)
        ?? typeof(SystemInformation).GetField("s_isUserInteractive", BindingFlags.Static | BindingFlags.NonPublic);

    private KeyboardController? keyboard;
    private ModalFormTester modal;
    private MouseController? mouse;

    private Desktop? testDesktop;
    private bool disposed;

    /// <summary>
    /// True if the modal handlers for this test have been verified; else false.
    /// </summary>
    /// <remarks>
    /// It would be better form to make this private and provide a protected getter property, though
    /// that could break existing tests.
    /// </remarks>
    protected bool verified;

    /// <summary>
    /// This property controls whether the separate hidden desktop is displayed for the duration of
    /// this test.  You will need to override and return true from this property if your test makes
    /// use of the keyboard or mouse controllers.  (The hidden desktop cannot accept user input.)  For
    /// tests that do not use the keyboard and mouse controller (most should not) you don't need to do
    /// anything with this.  The default behavior is fine.
    /// </summary>
    public virtual bool DisplayHidden => false;

    /// <summary>
    /// This property controls whether a separate desktop is used at all. Tests on the separate desktop
    /// are faster and safer (there is no danger of keyboard or mouse input going to your own separate 
    /// running applications).  However, it fails on some systems; also, it is not possible to unlock 
    /// by hand a blocked test (e.g. due to a modal form). In order to enable it, you can override
    /// this method from your test class to return true. Or you can set an environment variable called
    /// "UseHiddenDesktop" and set that to "true".
    /// </summary>
    public virtual bool UseHidden
    {
        get
        {
            string? useHiddenDesktop = Environment.GetEnvironmentVariable("UseHiddenDesktop");
            return useHiddenDesktop != null
                   && useHiddenDesktop.Equals("TRUE", StringComparison.InvariantCultureIgnoreCase);
        }
    }

    /// <summary>
    /// Releases the resources used by the <see cref="NUnitFormTest"/>.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Releases the resources used by the <see cref="NUnitFormTest"/>.
    /// </summary>
    /// <param name="disposing">true to release managed resources; false to release only unmanaged resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            DisposeResources();
        }
    }

    private void DisposeResources()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;

        try
        {
            modal?.Dispose();
        }
        finally
        {
            try
            {
                mouse?.Dispose();
            }
            finally
            {
                try
                {
                    keyboard?.Dispose();
                }
                finally
                {
                    try
                    {
                        testDesktop?.Dispose();
                    }
                    finally
                    {
                        testDesktop = null;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Returns a reference to the current MouseController for doing Mouse tests.  I recommend
    /// this only when you are writing your own custom controls and need to respond to actual
    /// mouse input to test them properly.  In most other cases there is a better way to test
    /// the form's logic.
    /// </summary>
    public MouseController Mouse => mouse!;

    /// <summary>
    /// Returns a reference to the current KeyboardController for doing Keyboard tests.  I recommend
    /// this only when you are writing your own custom controls and need to respond to actual
    /// keyboard input to test them properly.  In most other cases there is a better way to test
    /// for the form's logic.
    /// </summary>
    public KeyboardController Keyboard => keyboard!;

    /// <summary>
    /// Records a single shot modal form handler. The handler receives as arguments the title of the window,
    /// its handle, and the corresponding form (null if it is not a form, i.e. a dialog box). The handler is
    /// single shot: it is removed after being run; therefore, if it is expected to trigger a new modal form,
    /// it should install a new handler before returning. The handler can work on dialog boxes by creating
    /// a message box tester or file dialog tester, passing the handle of the box (its second argument) to the
    /// tester's constructor. The tester constructors taking as argument the box title are unreliable and deprecated.
    /// </summary>
    /// <remarks>
    /// https://github.com/Smurf-IV/nunitforms/issues/13
    /// https://github.com/Smurf-IV/nunitforms/issues/14
    /// </remarks>
    public ModalFormHandler? ModalFormHandler
    {
        get => modal.FormHandler;
        set => modal.FormHandler = value;
    }

    /// <summary>
    /// Shorter version of ModalFormHandler or the class ModalFormTester without the form argument; meant for dialogs.
    /// </summary>
    public DialogBoxHandler? DialogBoxHandler
    {
        set
        {
            if (value == null)
            {
                ModalFormHandler = null;
                return;
            }
            ModalFormHandler = delegate (string name, IntPtr hWnd, Form form)
            {
                value(name, hWnd);
            };
        }
    }


    /// <summary>
    /// This is the base classes setup method.  It will be called by NUnit before each test.
    /// You should not have anything to do with it.
    /// </summary>
    [SetUp]
    public void Init()
    {
        disposed = false;
        verified = false;


        if (!SystemInformation.UserInteractive && isUserInteractive != null)
        {
            isUserInteractive.SetValue(null, true);
        }

        if (UseHidden)
        {
            testDesktop = new Desktop("NUnitForms Test Desktop", DisplayHidden);
        }

        modal = new ModalFormTester();
        mouse = new MouseController();
        // Use the hwnd-targeted implementation across all target frameworks
        // System.Windows.Forms.SendKeys can be unreliable (especially on hidden desktops)
        keyboard = new KeyboardController(new SendKeysFactory(new SendKeysParserFactory(), new SendKeyboardInput()));
        GetMessageHook.InstallHook();
    }


    /// <summary>
    /// This method is called by NUnit after each test to verify modal handlers and clean up
    /// forms and other NUnitForms resources. Do not call it directly.
    /// </summary>
    [TearDown]
    public void Verify()
    {
        try
        {
            GetMessageHook.RemoveHook();

            if (!modal.HasPendingModernHandler)
            {
                // Make an effort to ensure that no window message is left dangling
                // Such a message might cause an unexpected dialog box
                for (var i = 0; i < 10; ++i)
                {
                    Application.DoEvents();
                }
            }

            if (!verified)
            {
                verified = true;
                List<Form> allForms = new FormFinder().FindAll();

                mouse?.Dispose();
                keyboard?.Dispose();

                CleanupForms(allForms);

                ModalFormTester.Result modalResult = modal.Verify();
                if (!modalResult.AllModalsShown)
                {
                    ThrowHelper.ThrowFormsTestAssertionException("Expected Modal Form did not show");
                }
                if (modalResult.UnexpectedModalWasShown)
                {
                    ThrowHelper.ThrowFormsTestAssertionException(string.Join(", ", modalResult.UnexpectedModals));
                }

            }
        }
        finally
        {
            DisposeResources();
        }
    }

    internal static void CleanupForms(IEnumerable<Form> forms)
    {
        foreach (Form form in forms)
        {
            if (!KeepAlive.ShouldKeepAlive(form))
            {
                form.Dispose();
                form.Hide();
            }
        }
    }


    // Deprecated modal handling interface

    /// <summary>
    /// Unreliable. Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester or the class ModalFormTester
    /// </summary>
    [Obsolete("Unreliable. Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.")]
    protected void ExpectFileDialog(string modalHandler)
        => ExpectModal(FileDialogTester.InitialFileDialogName, modalHandler);

    /// <summary>
    /// Unreliable. Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.
    /// </summary>
    [Obsolete("Unreliable. Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.")]
    protected void ExpectFileDialog(string modalHandler, bool expected)
        => ExpectModal(FileDialogTester.InitialFileDialogName, modalHandler, expected);

    /// <summary>
    /// Unreliable. Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.
    /// </summary>
    [Obsolete("Unreliable. Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.")]
    protected void ExpectFileDialog(ModalFormActivated handler)
        => modal.ExpectModal(FileDialogTester.InitialFileDialogName, handler, true);

    /// <summary>
    /// Unreliable. Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.
    /// </summary>
    [Obsolete("Unreliable. Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.")]
    protected void ExpectFileDialog(ModalFormActivated handler, bool expected)
        => modal.ExpectModal(FileDialogTester.InitialFileDialogName, handler, expected);

    /// <summary>
    /// Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.
    /// </summary>
    [Obsolete("Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.")]
    protected void ExpectModal(string name, ModalFormActivated handler)
        => modal.ExpectModal(name, handler, true);

    /// <summary>
    /// Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.
    /// </summary>
    [Obsolete("Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.")]
    protected void ExpectModal(string name, ModalFormActivated handler, bool expected)
        => modal.ExpectModal(name, handler, expected);

    /// <summary>
    /// Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.
    /// </summary>
    [Obsolete("Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.")]
    protected void ExpectModal(string name, string handlerName, bool expected)
        => ExpectModal(name,
            (ModalFormActivated)Delegate.CreateDelegate(typeof(ModalFormActivated), this, handlerName),
            expected);

    /// <summary>
    /// Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.
    /// </summary>
    [Obsolete("Deprecated in favor of the delegate NunitFormTest.ModalFormHandler or the class ModalFormTester.")]
    protected void ExpectModal(string name, string handlerName)
        => ExpectModal(name, handlerName, true);
}