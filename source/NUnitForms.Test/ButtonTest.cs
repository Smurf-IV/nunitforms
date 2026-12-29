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

using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Test.TestForms;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

[TestFixture]
public class ButtonTest : NUnitFormTest
{
    private LabelTester label;

    private ButtonTester button;

    [SetUp]
    public void SetUp()
    {
        new ButtonTestForm().Show();
        button = new ButtonTester("myButton");
        label = new LabelTester("myLabel");
    }

    [Test]
    public void A010_ButtonClick()
    {
        Assert.AreEqual("0", label.Text);
        button.Click();
        Assert.AreEqual("1", label.Text);
    }

    [Test]
    public void A020_ButtonText()
    {
        Assert.AreEqual("button1", button.Text);
    }

    [Test]
    public void A030_Click_ThrowsException_IfNotEnabled()
    {
        button.Properties.Enabled = false;
        Assert.Throws<ControlNotEnabledException>(() => button.Click());
    }

    [Test]
    public void A040_Click_ThrowsException_IfNotVisible()
    {
        button.Properties.Visible = false;
        Assert.Throws<ControlNotVisibleException>(() => button.Click());
    }

    [Test]
    public void A050_ClickEventIsRaised()
    {
        Assert.AreEqual("0", label.Text);
        button.FireEvent("Click");
        Assert.AreEqual("1", label.Text);
    }

    [Test]
    public void A060_ClickEventIsRaisedWithArguments()
    {
        Assert.AreEqual("0", label.Text);
        button.FireEvent("Click", EventArgs.Empty);
        Assert.AreEqual("1", label.Text);
    }

    [Test]
    public void A070_DoubleClick_RaisesDoubleClickEvent()
    {
        var doubleClickCount = 0;
        button.Properties.DoubleClick += (_, _) => ++doubleClickCount;

        button.DoubleClick();

        Assert.AreEqual(1, doubleClickCount);
    }

    [Test]
    public void A080_DoubleClick_ThrowsException_IfNotVisible()
    {
        button.Properties.Visible = false;

        Assert.Throws<ControlNotVisibleException>(() => button.DoubleClick());
    }
}