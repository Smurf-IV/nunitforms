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
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class OuterTestTest
{
    [Test]
    public void A010_RunTwiceWithoutFailure()
    {
        using (var nuf = new OuterTest())
        {
            using (var dlg = new OpenFileDialog { AutoUpgradeEnabled = false })
            {
                dlg.CheckFileExists = false;

                nuf.ModalFormHandler = delegate (string name, IntPtr hWnd, Form form)
                {
                    new OpenFileDialogTester(hWnd).ClickCancel();
                };

                dlg.ShowDialog();
            }
        }
        using (var nuf = new OuterTest())
        {
            using (var dlg = new OpenFileDialog { AutoUpgradeEnabled = false })
            {
                dlg.CheckFileExists = false;

                nuf.ModalFormHandler = delegate (string name, IntPtr hWnd, Form form)
                {
                    new OpenFileDialogTester(hWnd).ClickCancel();
                };

                dlg.ShowDialog();
            }
        }
        Assert.Pass();
    }

    // Put this here, because ExpectedException does not work when the exn is thrown in teardown
    [Test]
    public void A020_DanglingWindowMessage()
    {
        var ex = Assert.Throws<FormsTestAssertionException>(() =>
        {
            using var nuf = new OuterTest();
            var f = new Form();
            f.Show();
            var w =
                new EventWaitHandle(false, EventResetMode.AutoReset);
            ThreadPool.QueueUserWorkItem(delegate
            {
                f.BeginInvoke(new MethodInvoker(delegate { MessageBox.Show(string.Empty, "Blah"); }));
                w.Set();
            });
            w.WaitOne();
        });
        Assert.That(ex.Message, Does.Contain("Blah"));
    }

}