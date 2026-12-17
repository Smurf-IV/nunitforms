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

public class MouseDragBetweenControlsTestForm : Form
{
    private readonly Panel destinationPanel;
    private bool isDragging;

    public MouseDragBetweenControlsTestForm()
    {
        SourcePanel = new Panel
        {
            Name = "sourcePanel",
            Bounds = new Rectangle(0, 0, 180, 300),
            BorderStyle = BorderStyle.FixedSingle
        };
        destinationPanel = new Panel
        {
            Name = "destinationPanel",
            Bounds = new Rectangle(180, 0, 520, 300),
            BorderStyle = BorderStyle.FixedSingle
        };
        DraggedItem = new Label
        {
            Name = "draggedItem",
            Text = "Drag me",
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.LightBlue,
            Bounds = new Rectangle(20, 130, 80, 40)
        };

        SourcePanel.MouseDown += (_, e) =>
        {
            SourceMouseDownCount++;
            isDragging = (e.Button & MouseButtons.Left) != 0;
        };
        SourcePanel.MouseMove += (_, e) =>
        {
            if ((e.Button & MouseButtons.Left) != 0)
            {
                SourceMoveCount++;
            }
        };
        SourcePanel.MouseUp += (_, _) => isDragging = false;
        destinationPanel.MouseMove += OnDragMove;
        destinationPanel.MouseUp += (_, _) => isDragging = false;
        DraggedItem.MouseMove += OnDragMove;
        DraggedItem.MouseUp += (_, _) => isDragging = false;

        ClientSize = new Size(700, 300);
        Controls.AddRange([SourcePanel, destinationPanel, DraggedItem]);
        Name = nameof(MouseDragBetweenControlsTestForm);
        Text = nameof(MouseDragBetweenControlsTestForm);
    }

    public Panel SourcePanel { get; }

    public Label DraggedItem { get; }

    public int SourceMouseDownCount { get; private set; }

    public int SourceMoveCount { get; private set; }

    public int DestinationMoveCount { get; private set; }

    private void OnDragMove(object? sender, MouseEventArgs e)
    {
        if (!isDragging)
        {
            return;
        }

        var control = (Control)sender!;
        Point screenPoint = control.PointToScreen(e.Location);
        DraggedItem.Location = PointToClient(screenPoint);
        if (ReferenceEquals(control, destinationPanel))
        {
            DestinationMoveCount++;
        }
    }
}
