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

using NUnit.Framework;
using NUnit.WinForms.Testers;
using NUnitForms.Recorder;

namespace NUnit.WinForms.Test.Recorder;

[TestFixture]
[Category("Recorder")]
public class ToolStripComboBoxRecorderTest : NUnitFormTest
{
    [Test]
    public void A010_ToolStripComboBoxEnter()
    {
        using var form = new TestForms.ToolStripComboBoxTestForm();
        form.Show();
        var writer = new TestWriter(form);
        Assert.AreEqual(string.Empty, writer.Test);

        var comboBox = new ToolStripComboBoxTester("toolStripComboBox1", form);
        //doing 2 of these tests the collapsing processor.
        comboBox.Enter("abc");
        comboBox.Enter("abcd");

        Assert.AreEqual(
            @"[Test]
public void Test()
{

	ToolStripComboBoxTester toolStripComboBox1 = new ToolStripComboBoxTester(""toolStripComboBox1"");

	toolStripComboBox1.Enter(""abcd"");

}",
            writer.Test);
    }

    [Test]
    public void A020_ToolStripComboBoxEnterAndSelect()
    {
        using var form = new TestForms.ToolStripComboBoxTestForm();
        form.Show();
        var writer = new TestWriter(form);

        Assert.AreEqual(string.Empty, writer.Test);

        var comboBox = new ToolStripComboBoxTester("toolStripComboBox1", form);
        //doing 2 of these tests the collapsing processor.
        comboBox.Select(1);
        comboBox.Enter("abcd");
        comboBox.Enter("abcde");
        comboBox.Select(2);

        Assert.AreEqual(
            @"[Test]
public void Test()
{

	ToolStripComboBoxTester toolStripComboBox1 = new ToolStripComboBoxTester(""toolStripComboBox1"");

	toolStripComboBox1.Select(1); //two
	toolStripComboBox1.Enter(""abcde"");
	toolStripComboBox1.Select(2); //three

}",
            writer.Test);
    }

    [Test]
    public void A030_ToolStripComboBoxSelect()
    {
        using var form = new TestForms.ToolStripComboBoxTestForm();
        form.Show();
        var writer = new TestWriter(form);
        Assert.AreEqual(string.Empty, writer.Test);

        var comboBox = new ToolStripComboBoxTester("toolStripComboBox1", form);
        //doing 2 of these tests the collapsing processor.
        comboBox.Select(1);
        comboBox.Select(2);

        Assert.AreEqual(
            @"[Test]
public void Test()
{

	ToolStripComboBoxTester toolStripComboBox1 = new ToolStripComboBoxTester(""toolStripComboBox1"");

	toolStripComboBox1.Select(1); //two
	toolStripComboBox1.Select(2); //three

}",
            writer.Test);
    }

    [Test]
    public void A040_MenuToolStripComboBoxDropDown()
    {
        using var form = new TestForms.ToolStripComboBoxTestForm();
        form.Show();
        var writer = new TestWriter(form);

        var comboBox = new ToolStripComboBoxTester("toolStripComboBox2", form);
        comboBox.ShowDropDown();
        comboBox.Select(1);
        comboBox.HideDropDown();

        Assert.AreEqual(
            @"[Test]
public void Test()
{

	ToolStripComboBoxTester toolStripComboBox2 = new ToolStripComboBoxTester(""toolStripComboBox2"");

	toolStripComboBox2.ShowDropDown();
	toolStripComboBox2.Select(1); //Two
	toolStripComboBox2.HideDropDown();

}",
            writer.Test);
    }
}