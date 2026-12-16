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
using System.Windows.Forms;
using NUnit.WinForms.Testers;
using NUnit.WinForms.Util;

namespace NUnitForms.Recorder;

/// <summary>
/// Records text entry and selection changes from tool strip combo boxes.
/// </summary>
public class ToolStripComboBoxRecorder : ToolStripRecorder
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripComboBoxRecorder"/> class.
    /// </summary>
    public ToolStripComboBoxRecorder(Listener listener)
        : base(listener)
    {
    }

    /// <inheritdoc />
    public override Type RecorderType => typeof (ToolStripComboBox);

    /// <inheritdoc />
    public override Type TesterType => typeof (ToolStripComboBoxTester);

    /// <summary>
    /// Records a change to the combo box text.
    /// </summary>
    public void TextChanged(object sender, EventArgs e)
    {
        ThrowHelper.ThrowIfNull(sender);
        Listener.FireEvent(TesterType, sender, "Enter", ((ToolStripComboBox) sender).Text);
    }

    /// <summary>
    /// Records the newly selected combo box item.
    /// </summary>
    public void SelectedIndexChanged(object sender, EventArgs e)
    {
        ThrowHelper.ThrowIfNull(sender);
        var action = new EventAction("Select", ((ToolStripComboBox) sender).SelectedIndex);
        action.Comment = ((ToolStripComboBox) sender).Text;
        Listener.FireEvent(TesterType, sender, action);
    }

    /// <summary>
    /// Records when the combo box drop-down is opened.
    /// </summary>
    public void DropDown(object sender, EventArgs e)
    {
        ThrowHelper.ThrowIfNull(sender);
        Listener.FireEvent(TesterType, sender, "ShowDropDown");
    }

    /// <summary>
    /// Records when the combo box drop-down is closed.
    /// </summary>
    public void DropDownClosed(object sender, EventArgs e)
    {
        ThrowHelper.ThrowIfNull(sender);
        Listener.FireEvent(TesterType, sender, "HideDropDown");
    }
}