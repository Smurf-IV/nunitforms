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
        Assert.AreEqual(DialogResult.None, messageBox.DialogResult);
        messageBox.ClickOk();
        Assert.AreEqual(DialogResult.OK, messageBox.DialogResult);
    }

    public void EmptyCaptionMessageBoxHandler()
    {
#pragma warning disable CS0618 // This test covers the legacy title-based lookup for an empty caption.
        var messageBox = new MessageBoxTester("");
#pragma warning restore CS0618
        Assert.AreEqual("", messageBox.Title);
        Assert.AreEqual("test", messageBox.Text);
        messageBox.ClickOk();
    }

    public static void MessageBoxCancelHandler(string name, IntPtr hWnd)
    {
        var messageBox = new MessageBoxTester(hWnd);
        Assert.AreEqual("test string", messageBox.Text);
        Assert.AreEqual("caption", messageBox.Title);
        Assert.AreEqual(DialogResult.None, messageBox.DialogResult);
        messageBox.ClickCancel();
        Assert.AreEqual(DialogResult.Cancel, messageBox.DialogResult);
    }

    public static void MessageBoxPropertiesHandler(string name, IntPtr hWnd)
    {
        var messageBox = new MessageBoxTester(hWnd);
        Assert.AreEqual(MessageBoxIcon.Warning, messageBox.Icon);
        Assert.AreEqual(MessageBoxButtons.YesNoCancel, messageBox.Buttons);
        Assert.AreEqual(MessageBoxDefaultButton.Button2, messageBox.DefaultButton);

        messageBox.ClickNo();
        Assert.AreEqual(DialogResult.No, messageBox.DialogResult);
    }

    public static void SimpleOKHandler(string name, IntPtr hWnd)
    {
        var messageBox = new MessageBoxTester(hWnd);
        Assert.AreEqual("Just An OK Button", messageBox.Text);
        Assert.AreEqual("JustOK", messageBox.Title);
        Assert.AreEqual(MessageBoxIcon.None, messageBox.Icon);
        Assert.AreEqual(MessageBoxButtons.OK, messageBox.Buttons);
        Assert.AreEqual(MessageBoxDefaultButton.Button1, messageBox.DefaultButton);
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
        Assert.AreEqual(DialogResult.Cancel, MessageBox.Show("test string", "caption", MessageBoxButtons.OKCancel));
    }

    [Test]
    public void A030_TestMessageBoxOK()
    {
        DialogBoxHandler = MessageBoxOkHandler;
        Assert.AreEqual(DialogResult.OK, MessageBox.Show("test string", "caption"));
    }

    [Test]
    public void A035_TestMessageBoxWithEmptyCaption()
    {
#pragma warning disable CS0618 // This test covers the legacy title-based modal expectation.
        ExpectModal("", "EmptyCaptionMessageBoxHandler");
#pragma warning restore CS0618

        Assert.AreEqual(DialogResult.OK,
            MessageBox.Show("test", "", MessageBoxButtons.OK, MessageBoxIcon.Warning));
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
    public void A060_MessageBoxTesterExposesOptionsAndDialogResult()
    {
        DialogBoxHandler = MessageBoxPropertiesHandler;
        Assert.AreEqual(DialogResult.No,
            MessageBox.Show("Choose an option", "Options", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2));
    }

    [TestCase(MessageBoxIcon.Error)]
    [TestCase(MessageBoxIcon.Information)]
    [TestCase(MessageBoxIcon.Question)]
    public void A065_MessageBoxTesterRecognizesIcons(MessageBoxIcon icon)
    {
        DialogBoxHandler = (_, hWnd) =>
        {
            var messageBox = new MessageBoxTester(hWnd);
            Assert.AreEqual(icon, messageBox.Icon);
            messageBox.ClickOk();
        };

        Assert.AreEqual(DialogResult.OK, MessageBox.Show("Icon test", "Icon", MessageBoxButtons.OK, icon));
    }

    [Test]
    public void A066_MessageBoxTesterRecognizesThirdDefaultButton()
    {
        DialogBoxHandler = (_, hWnd) =>
        {
            var messageBox = new MessageBoxTester(hWnd);
            Assert.AreEqual(MessageBoxDefaultButton.Button3, messageBox.DefaultButton);
            messageBox.ClickCancel();
        };

        Assert.AreEqual(DialogResult.Cancel,
            MessageBox.Show("Default button test", "Default", MessageBoxButtons.YesNoCancel, MessageBoxIcon.None,
                MessageBoxDefaultButton.Button3));
    }

    [TestCase(MessageBoxButtons.AbortRetryIgnore, MessageBoxTester.Command.Abort, DialogResult.Abort)]
    [TestCase(MessageBoxButtons.RetryCancel, MessageBoxTester.Command.Retry, DialogResult.Retry)]
    [TestCase(MessageBoxButtons.YesNo, MessageBoxTester.Command.Yes, DialogResult.Yes)]
    [TestCase(MessageBoxButtons.YesNo, MessageBoxTester.Command.No, DialogResult.No)]
    [TestCase(MessageBoxButtons.OKCancel, MessageBoxTester.Command.Cancel, DialogResult.Cancel)]
    public void A070_ClicksMessageBoxButtons(MessageBoxButtons buttons, MessageBoxTester.Command command,
        DialogResult expectedResult)
    {
        DialogBoxHandler = (_, hWnd) =>
        {
            var messageBox = new MessageBoxTester(hWnd);
            Assert.AreEqual(buttons, messageBox.Buttons);
            Assert.AreEqual(DialogResult.None, messageBox.DialogResult);
            ClickButton(messageBox, command);
            Assert.AreEqual(expectedResult, messageBox.DialogResult);
        };

        Assert.AreEqual(expectedResult, MessageBox.Show("Choose an option", "Options", buttons));
    }

#if NET6_0_OR_GREATER
    [Test]
    public void A075_MessageBoxTesterRecognizesHelpAsDefaultButton()
    {
        DialogBoxHandler = (_, hWnd) =>
        {
            var messageBox = new MessageBoxTester(hWnd);
            Assert.AreEqual(MessageBoxDefaultButton.Button4, messageBox.DefaultButton);
            messageBox.ClickYes();
        };

        Assert.AreEqual(DialogResult.Yes,
            MessageBox.Show("Help button test", "Help", MessageBoxButtons.YesNoCancel, MessageBoxIcon.None,
                MessageBoxDefaultButton.Button4, (MessageBoxOptions)0, "help.chm"));
    }
#endif

    [Test]
    public void A080_ClickOkWithoutOkOrCancelDoesNotHang()
    {
        DialogResult resultAfterClickOk = DialogResult.None;
        bool clickOkReturned = false;
        DialogBoxHandler = (_, hWnd) =>
        {
            var messageBox = new MessageBoxTester(hWnd);
            messageBox.ClickOk();
            resultAfterClickOk = messageBox.DialogResult;
            clickOkReturned = true;
            Assert.AreEqual(DialogResult.None, messageBox.DialogResult);
            messageBox.SendCommand(MessageBoxTester.Command.Close);
            Assert.AreEqual(DialogResult.None, messageBox.DialogResult);
        };

        MessageBox.Show("Choose an option", "Options", MessageBoxButtons.YesNo);
        Assert.IsTrue(clickOkReturned);
        Assert.AreEqual(DialogResult.None, resultAfterClickOk);
    }

    private static void ClickButton(MessageBoxTester messageBox, MessageBoxTester.Command command)
    {
        switch (command)
        {
            case MessageBoxTester.Command.Abort:
                messageBox.ClickAbort();
                break;
            case MessageBoxTester.Command.Retry:
                messageBox.ClickRetry();
                break;
            case MessageBoxTester.Command.Yes:
                messageBox.ClickYes();
                break;
            case MessageBoxTester.Command.No:
                messageBox.ClickNo();
                break;
            case MessageBoxTester.Command.Cancel:
                messageBox.ClickCancel();
                break;
            default:
                Assert.Fail($"No click method for {command}.");
                break;
        }
    }

    [Test]
    public void A080_UnexpectedModalIsClosedAndFails()
    {
        MessageBox.Show("I didn't expect this!", "blah");
        var ex = Assert.Throws<FormsTestAssertionException>(Verify);
        Assert.That(ex.Message, Does.Contain("blah"));
    }

    [Test]
    public void A090_UnexpectedModalIsClosedAndFailsNoTitle()
    {
        MessageBox.Show("I didn't expect this!"); // no title specified
        var ex = Assert.Throws<FormsTestAssertionException>(Verify);
        Assert.That(ex.Message, Does.Contain("Unnamed"));
    }
}