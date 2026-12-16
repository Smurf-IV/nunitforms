#region Copyright (c) 2006-2007, Luke T. Maxon : (Authored by Anders Lillrank) : 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2006-2007, Luke T. Maxon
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

using NUnit.Framework;
using NUnit.WinForms.Testers;
using ToolStripComboBoxTester = NUnit.WinForms.Testers.ToolStripComboBoxTester;


namespace NUnit.WinForms.Test;

[TestFixture]
public class ToolStripComboBoxTest : NUnitFormTest
{
    [Test]
    public void A010_MainToolbar()
    {
        using var form = new TestForms.ToolStripComboBoxTestForm();
        form.Show();
        var tester = new ToolStripComboBoxTester("toolStripComboBox1", form);
        tester.Select(1);
        Assert.IsTrue(new LabelTester("label1", form).Text == "two clicked");
    }

    [Test]
    public void A020_MenuComboBoxCanShowAndHideDropDown()
    {
        using var form = new TestForms.ToolStripComboBoxTestForm();
        form.Show();
        var tester = new ToolStripComboBoxTester("toolStripComboBox2", form);

        tester.ShowDropDown();
        Assert.That(tester.Properties.ComboBox.DroppedDown, Is.True);

        tester.HideDropDown();
        Assert.That(tester.Properties.ComboBox.DroppedDown, Is.False);
    }

    [Test]
    public void A030_MenuComboBoxCanEnterText()
    {
        using var form = new TestForms.ToolStripComboBoxTestForm();
        form.Show();
        var tester = new ToolStripComboBoxTester("toolStripComboBox2", form);

        tester.Enter("Two");

        Assert.That(tester.Text, Is.EqualTo("Two"));
    }
}