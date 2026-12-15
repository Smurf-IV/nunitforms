#region Copyright (c) 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Modernisation 2026-2026 Smurf.IV
' All rights reserved.
'
' Redistribution and use in source and binary forms, with or without modification, are permitted provided
' that the following conditions are met:
'
' * Redistributions of source code must retain the above copyright notice, this list of conditions and the
'   following disclaimer.
'
' * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and
'   the following disclaimer in the documentation and/or other materials provided with the distribution.
'
' * Neither the name of the author nor the names of its contributors may be used to endorse or
'   promote products derived from this software without specific prior written permission.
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

using System.Drawing;
using System.Windows.Forms;


namespace NUnit.WinForms.Test.TestForms;

public class MouseDragTestForm : Form
{
    public MouseDragTestForm()
    {
        var splitContainer = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Name = "splitContainer",
            Orientation = Orientation.Vertical,
            SplitterDistance = 180,
            SplitterWidth = 8,
            Panel1MinSize = 50,
            Panel2MinSize = 50
        };
        splitContainer.Panel1.Controls.Add(new Label { Text = "Left panel", AutoSize = true, Location = new Point(10, 10) });
        splitContainer.Panel2.Controls.Add(new Label { Text = "Right panel", AutoSize = true, Location = new Point(10, 10) });

        ClientSize = new Size(420, 240);
        Controls.Add(splitContainer);
        Name = nameof(MouseDragTestForm);
        Text = nameof(MouseDragTestForm);
    }
}
