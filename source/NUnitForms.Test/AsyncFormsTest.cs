#region Copyright (c) 2027-2027 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2027-2027 Smurf.IV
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

#if NET9_0_OR_GREATER
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NUnit.Framework;
using NUnit.WinForms.Testers;

namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class AsyncFormsTest : NUnitFormTest
{
    [Test]
    public void A010_ShowAsyncCompletesAfterModelessFormCloses()
    {
        using var mainForm = new Form();
        using var form = new Form { Name = "AsyncForm" };
        var showButton = new Button { Text = "Show async form" };
        mainForm.Controls.Add(showButton);
        using var timeout = new System.Windows.Forms.Timer { Interval = 5000 };
        Exception? showException = null;
        Exception? testerException = null;
        bool wasVisible = false;
        bool wasDetected = false;
        bool timedOut = false;
        bool formClosed = false;
        bool mainFormClosed = false;
        Task? showTask = null;

        form.Shown += (_, _) =>
        {
            wasVisible = form.Visible;
            try
            {
                var tester = new FormTester("AsyncForm");
                wasDetected = ReferenceEquals(tester.Properties, form);
            }
            catch (Exception exception)
            {
                testerException = exception;
            }
            finally
            {
                mainForm.BeginInvoke((Action)mainForm.Close);
            }
        };
        form.FormClosed += (_, _) => formClosed = true;
        mainForm.FormClosed += (_, _) => mainFormClosed = true;

        async void ShowModelessForm(object? sender, EventArgs e)
        {
            try
            {
                if (SynchronizationContext.Current is not WindowsFormsSynchronizationContext)
                {
                    SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
                }
                showTask = form.ShowAsync(mainForm);
                await showTask;
            }
            catch (Exception exception)
            {
                showException = exception;
            }
            finally
            {
                if (!mainFormClosed)
                {
                    mainForm.Close();
                }
            }
        }

        showButton.Click += ShowModelessForm;
        mainForm.Shown += (_, _) => mainForm.BeginInvoke((Action)showButton.PerformClick);
        timeout.Tick += (_, _) =>
        {
            timedOut = true;
            if (!mainFormClosed)
            {
                mainForm.Close();
            }
        };
        timeout.Start();
        SynchronizationContext? originalSynchronizationContext = SynchronizationContext.Current;
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        try
        {
            Application.Run(mainForm);
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(originalSynchronizationContext);
        }
        timeout.Stop();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(showException, Is.Null);
            Assert.That(testerException, Is.Null);
            Assert.That(showTask, Is.Not.Null, "The button should invoke ShowAsync.");
            Assert.That(timedOut, Is.False, "ShowAsync should complete after the form is closed.");
            Assert.That(wasVisible, Is.True, $"The form was not shown; task status: {showTask?.Status}.");
            Assert.That(wasDetected, Is.True);
            Assert.That(formClosed, Is.True);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(showTask?.IsCompleted, Is.True);
            Assert.That(form.IsDisposed, Is.True);
        }
    }

    [Test]
    public async Task A020_ShowDialogAsyncUsesModalFormHandler()
    {
        using var form = new Form { Text = "Async dialog" };
        using var timeout = new System.Windows.Forms.Timer { Interval = 5000 };
        bool handlerInvoked = false;
        bool timedOut = false;
        ModalFormHandler = (_, _, dialog) =>
        {
            handlerInvoked = true;
            dialog.BeginInvoke((Action)(() => dialog.DialogResult = DialogResult.OK));
        };

        timeout.Tick += (_, _) =>
        {
            timedOut = true;
            form.DialogResult = DialogResult.Cancel;
        };
        timeout.Start();

        DialogResult result;
        try
        {
            result = await form.ShowDialogAsync();
        }
        finally
        {
            timeout.Stop();
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(handlerInvoked, Is.True);
            Assert.That(timedOut, Is.False, "The modal handler should close the async dialog.");
            Assert.That(result, Is.EqualTo(DialogResult.OK));
        }
    }
}
#endif