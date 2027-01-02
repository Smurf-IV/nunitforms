#region Copyright (c) 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Modernisation 2026-2026 Smurf.IV
' All rights reserved.
'
' Redistribution and use in source and binary forms, with or without modification, are permitted provided
' that the following conditions are met:
'
' * Redistributions of source code must retain the above copyright notice, this list of conditions and the
'   following disclaimer.
'
' * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and
'   the following disclaimer in the documentation and/or other materials provided with the distribution.
'
' * Neither the name of the author nor the names of its contributors may be used to endorse or
'   promote products derived from this software without specific prior written permission.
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
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class ThreadedUiTest : NUnitFormTest
{
    [Test]
    public void A010_WorkerThreadKeepsUiResponsiveAndUpdatesControls()
    {
        using var form = new Form { Name = "ThreadedForm", Text = "ThreadedForm" };
        var firstNumber = new TextBox { Name = "firstNumber" };
        var secondNumber = new TextBox { Name = "secondNumber" };
        var startButton = new Button { Name = "startButton", Text = "Start" };
        var cancelButton = new Button { Name = "cancelButton", Text = "Cancel", Enabled = false };
        var addButton = new Button { Name = "addButton", Text = "Add" };
        var statusLabel = new Label { Name = "statusLabel", Text = "Idle" };
        var resultLabel = new Label { Name = "resultLabel", Text = string.Empty };
        form.Controls.AddRange([firstNumber, secondNumber, startButton, cancelButton, addButton, statusLabel, resultLabel]);

        using var cancelRequested = new ManualResetEvent(false);
        using var workerFailed = new ManualResetEvent(false);
        Exception? workerException = null;
        Thread? worker = null;

        startButton.Click += (_, _) =>
        {
            worker = new Thread(() =>
            {
                try
                {
                    form.BeginInvoke((Action)(() =>
                    {
                        statusLabel.Text = "Working";
                        cancelButton.Enabled = true;
                    }));
                    cancelRequested.WaitOne();
                }
                catch (Exception exception)
                {
                    workerException = exception;
                    workerFailed.Set();
                }
            })
            { IsBackground = true, Name = "NUnitForms test worker" };
            worker.Start();
        };
        cancelButton.Click += (_, _) => cancelRequested.Set();
        addButton.Click += (_, _) => resultLabel.Text =
            (int.Parse(firstNumber.Text) + int.Parse(secondNumber.Text)).ToString();

        form.Show();
        try
        {
            new ButtonTester("startButton", form).Click();

            var timeout = Stopwatch.StartNew();
            while (!cancelButton.Enabled && !workerFailed.WaitOne(0) && timeout.ElapsedMilliseconds < 5000)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }

            using (Assert.EnterMultipleScope())
            {
                Assert.That(workerFailed.WaitOne(0), Is.False, workerException?.ToString());
                Assert.That(worker, Is.Not.Null);
            }
            using (Assert.EnterMultipleScope())
            {
                Assert.That(worker!.IsAlive, Is.True, "The worker should still be running while the UI is responsive.");
                Assert.That(statusLabel.Text, Is.EqualTo("Working"));
                Assert.That(cancelButton.Enabled, Is.True);
            }

            new TextBoxTester("firstNumber", form).Properties.Text = "3";
            new TextBoxTester("secondNumber", form).Properties.Text = "7";
            new ButtonTester("addButton", form).Click();

            Assert.That(resultLabel.Text, Is.EqualTo("10"));
            new ButtonTester("cancelButton", form).Click();
            Assert.That(worker.Join(5000), Is.True, "The worker should stop after cancellation.");
        }
        finally
        {
            cancelRequested.Set();
            if (worker != null && worker.IsAlive)
            {
                Assert.That(worker.Join(5000), Is.True, "The worker did not stop during test cleanup.");
            }
        }
    }
}
