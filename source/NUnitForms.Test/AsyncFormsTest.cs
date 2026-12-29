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

        Assert.That(showException, Is.Null);
        Assert.That(testerException, Is.Null);
        Assert.That(showTask, Is.Not.Null, "The button should invoke ShowAsync.");
        Assert.That(timedOut, Is.False, "ShowAsync should complete after the form is closed.");
        Assert.That(wasVisible, Is.True, $"The form was not shown; task status: {showTask?.Status}.");
        Assert.That(wasDetected, Is.True);
        Assert.That(formClosed, Is.True);
        Assert.That(showTask?.IsCompleted, Is.True);
        Assert.That(form.IsDisposed, Is.True);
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

        Assert.That(handlerInvoked, Is.True);
        Assert.That(timedOut, Is.False, "The modal handler should close the async dialog.");
        Assert.That(result, Is.EqualTo(DialogResult.OK));
    }
}
#endif