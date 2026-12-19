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

using NUnit.WinForms.Test.TestForms;
using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Testers;

namespace NUnit.WinForms.Test;

[TestFixture]
public class ComboBoxTest : NUnitFormTest
{
    private ComboBoxTester box;

    [SetUp]
    public void SetUp()
    {
        new ComboBoxTestForm().Show();
        box = new ComboBoxTester("myComboBox");
    }

    [Test]
    public void A010_MethodInvokeOnControlTester()
    {
        object foundIndex = box.Invoke("FindStringExact", "three");
        Assert.AreEqual(2, foundIndex);
    }

    [Test]
    public void A020_Select()
    {
        box.Select(2);
        Assert.AreEqual("three", box.Text);
    }

    [Test]
    public void A030_SelectByBadText()
    {
        var ex = Assert.Throws<FormsTestAssertionException>(() => box.Select("not-in-the-box"));
        Assert.That(ex.Message, Does.Contain("Could not find text 'not-in-the-box' in ComboBox 'myComboBox'"));
    }

    [Test]
    public void A040_SelectByText()
    {
        box.Select("three");
        Assert.AreEqual("three", box.Text);
    }

    [Test]
    public void A050_TextBox()
    {
        Assert.AreEqual("None", box.Text);
        box.Enter("Text");
        Assert.AreEqual("Text", box.Text);
    }
}