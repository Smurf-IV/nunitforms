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

using System.Windows.Forms;
using NUnit.WinForms.Util;

namespace NUnit.WinForms.Testers;

/// <summary>
/// A Component tester for testing ToolStripComboBoxes.
/// </summary>
public partial class ToolStripComboBoxTester : ToolStripItemTester<ToolStripComboBox, ToolStripComboBoxTester>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripComboBoxTester"/> class.
    /// </summary>
    public ToolStripComboBoxTester()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripComboBoxTester"/> class.
    /// </summary>
    public ToolStripComboBoxTester(string name, Form form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripComboBoxTester"/> class.
    /// </summary>
    public ToolStripComboBoxTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripComboBoxTester"/> class.
    /// </summary>
    public ToolStripComboBoxTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripComboBoxTester"/> class.
    /// </summary>
    public ToolStripComboBoxTester(ToolStripComboBoxTester tester, int index)
        : base((ToolStripItemTester<ToolStripComboBox, ToolStripComboBoxTester>)tester, index)
    {
    }
    
    /// <summary>
         /// Selects the item at the specified index.
         /// </summary>
         /// <param name="index">The zero-based index of the item to select.</param>
    public void Select(int index)
    {
        Properties.SelectedIndex = index;
    }

    /// <summary>
    /// Sets the text property of the ToolStripComboBox to the specified value.
    /// </summary>
    /// <remarks>
    /// TODO: Also calls EndCurrentEdit() so that databinding will happen.
    /// </remarks>
    /// <param name="text">The specified value for the text property.</param>
    public void Enter(string text)
    {
        Properties.Text = text;
        // EndCurrentEdit("Text");
    }

    /// <summary>
    /// Opens the drop-down list of the ToolStripComboBox.
    /// </summary>
    public void ShowDropDown()
    {
        Properties.ComboBox.DroppedDown = true;
    }

    /// <summary>
    /// Closes the drop-down list of the ToolStripComboBox.
    /// </summary>
    public void HideDropDown()
    {
        Properties.ComboBox.DroppedDown = false;
    }

    /// <summary>
    /// Selects an entry in the ToolStripComboBox according to its string value.
    /// </summary>
    /// <remarks>
    /// Sets the Selected Index property on the underlying control after calling
    /// FindStringExact
    /// </remarks>
    /// <param name="text">The string value of the entry to select.</param>
    public void Select(string text)
    {
        int index;
        if ((index = Properties.FindStringExact(text)) == -1)
        {
            ThrowHelper.ThrowFormsTestAssertionException($"Could not find text '{text}' in ToolStripComboBox '{Name}'");
        }
        Select(index);
    }
}