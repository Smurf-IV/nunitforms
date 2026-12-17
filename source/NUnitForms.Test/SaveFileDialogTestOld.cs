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

using System;
using System.IO;
using System.Threading;
using NUnit.Framework;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

// This legacy fixture intentionally covers the obsolete title-based dialog API.
#pragma warning disable CS0618

[TestFixture]
[Apartment(ApartmentState.STA)]
public class SaveFileDialogTestOld : NUnitFormTest
{
    private readonly LabelTester label1 = new("lblFileName");
    private string _fileName = string.Empty;
    private TestForms.SaveFileDialogTestForm form;

    public override void Setup()
    {
        base.Setup();

        form = new TestForms.SaveFileDialogTestForm();
        form.Show();
    }

    [TearDown]
    public override void TearDown()
    {
        form.Close();
        form.Dispose();
        base.TearDown();
    }

    private void ClickSaveButton()
    {
        var save_btn = new ButtonTester("btSave", form);
        save_btn.Click();
    }

    public void SaveFileHandler()
    {
        var dlg_tester = new SaveFileDialogTester("Save As");
        dlg_tester.SaveFile(_fileName);
    }

#pragma warning disable CA1822 // This handler is resolved by the legacy name-based dialog API.
    public void CancelFileHandler()
    {
        var dlg_tester = new SaveFileDialogTester("Save As");
        dlg_tester.ClickCancel();
    }
#pragma warning restore CA1822

    public void SaveDefaultFileHandler()
    {
        var dlg_tester = new SaveFileDialogTester("Save As");
        dlg_tester.SaveFile(_fileName);
    }


    [Test]
    public void A010_CancelTest()
    {
        ExpectFileDialog("CancelFileHandler");
        ClickSaveButton();
        Assert.AreEqual(label1.Text, "cancel pressed");
    }

    [Test]
    public void A020_SaveTest()
    {
        ExpectFileDialog("SaveFileHandler");

        // Generate a temporary file
        _fileName = Path.Combine(Path.GetTempPath(), $"NUnitFormsTestFile_{Guid.NewGuid():N}.tmp");

        ClickSaveButton();
        Assert.AreEqual(label1.Text.ToLowerInvariant(), _fileName.ToLowerInvariant());
    }


    [Test]
    public void A030_SaveWithDefaultFile()
    {
        ExpectFileDialog("SaveDefaultFileHandler");

        _fileName = Path.Combine(Path.GetTempPath(), $"NUnitFormsDefaultTestFile_{Guid.NewGuid():N}.tmp");

        form.SetDefaultTestFileName(_fileName);
        ClickSaveButton();
        Assert.AreEqual(label1.Text.ToLowerInvariant(), _fileName.ToLowerInvariant());
    }
}

#pragma warning restore CS0618