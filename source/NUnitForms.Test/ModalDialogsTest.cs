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
using System.Windows.Forms;
using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Testers;

namespace NUnit.WinForms.Test;

[TestFixture]
public class ModalDialogsTest : NUnitFormTest
{
    public static void MessageBoxOkHandler(string name, IntPtr hWnd)
    {
        var messageBox = new MessageBoxTester(hWnd);
        Assert.AreEqual("test string", messageBox.Text);
        Assert.AreEqual("caption", messageBox.Title);
        messageBox.ClickOk();
    }

    public static void MessageBoxCancelHandler(string name, IntPtr hWnd)
    {
        var messageBox = new MessageBoxTester(hWnd);
        Assert.AreEqual("test string", messageBox.Text);
        Assert.AreEqual("caption", messageBox.Title);
        messageBox.ClickCancel();
    }

    public static void SimpleOKHandler(string name, IntPtr hWnd)
    {
        var messageBox = new MessageBoxTester(hWnd);
        Assert.AreEqual("Just An OK Button", messageBox.Text);
        Assert.AreEqual("JustOK", messageBox.Title);
        messageBox.SendCommand(MessageBoxTester.Command.OK);
    }

    public static void OKAndCancelHandler(string name, IntPtr hWnd)
    {
        var messageBox = new MessageBoxTester(hWnd);
        messageBox.SendCommand(MessageBoxTester.Command.Cancel);
    }

    [Test]
    public void A010_NoModalFound()
    {
        var ex = Assert.Throws<ControlNotVisibleException>(() =>
        {
#pragma warning disable CS0618 // This test covers the legacy title-based lookup's missing-dialog behavior.
            string text = new MessageBoxTester("NotFound").Text;
#pragma warning restore CS0618
        });
        Assert.That(ex.Message, Does.Contain("Message Box not visible"));
    }

    [Test]
    public void A020_TestMessageBoxCancel()
    {
        DialogBoxHandler = MessageBoxCancelHandler;
        MessageBox.Show("test string", "caption", MessageBoxButtons.OKCancel);
    }

    [Test]
    public void A030_TestMessageBoxOK()
    {
        DialogBoxHandler = MessageBoxOkHandler;
        MessageBox.Show("test string", "caption");
    }

    [Test]
    public void A040_TestOKCancelMessageBox()
    {
        DialogBoxHandler = OKAndCancelHandler;
        Assert.AreEqual(DialogResult.Cancel,
            MessageBox.Show("Both OK and Cancel buttons", "OKAndCancel", MessageBoxButtons.OKCancel));
    }

    [Test]
    public void A050_TestSimpleMessageBox()
    {
        DialogBoxHandler = SimpleOKHandler;
        Assert.AreEqual(DialogResult.OK, MessageBox.Show("Just An OK Button", "JustOK", MessageBoxButtons.OK));
    }

    [Test]
    public void A060_UnexpectedModalIsClosedAndFails()
    {
        MessageBox.Show("I didn't expect this!", "blah");
        var ex = Assert.Throws<FormsTestAssertionException>(Verify);
        Assert.That(ex.Message, Does.Contain("blah"));
    }

    [Test]
    public void A070_UnexpectedModalIsClosedAndFailsNoTitle()
    {
        MessageBox.Show("I didn't expect this!"); // no title specified
        var ex = Assert.Throws<FormsTestAssertionException>(Verify);
        Assert.That(ex.Message, Does.Contain("Unnamed"));
    }
}