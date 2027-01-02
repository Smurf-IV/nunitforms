#region Copyright (c) 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Modernisation 2026-2026 Smurf.IV
' All rights reserved.
'
' Redistribution and use in source and binary forms, with or without modification, are permitted provided
' that the following conditions are met:
'
' * Redistributions of source code must retain the above copyright notice, this list of conditions and
'   the following disclaimer.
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
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
[NonParallelizable]
[Category("ControlsMouse")]
public class DataGridViewRightClickTest : NUnitFormTest
{
    public override bool DisplayHidden => true;

    [Test]
    public void A010_RightClickOnSelectedRowOpensMenuForThatRow()
    {
        using var form = new RightClickForm();
        form.Show();
        Application.DoEvents();

        var grid = new DataGridViewTester("myGrid", form);
        Rectangle cellBounds = grid.Properties.GetCellDisplayRectangle(0, 1, false);
        var cellCenter = new PointF(
            cellBounds.Left + cellBounds.Width / 2f,
            cellBounds.Top + cellBounds.Height / 2f);

        Mouse.UseOn(grid);
        Mouse.Click(cellCenter);
        Assert.That(grid.Properties.SelectedRows[0].Index, Is.EqualTo(1));

        Mouse.Click(cellCenter, MouseButtons.Right);
        Application.DoEvents();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(form.RightClickMenu.Visible, Is.True);
            Assert.That(grid.Properties.SelectedRows[0].Index, Is.EqualTo(1));
        }

        new ToolStripMenuItemTester("UseSelectedRow", form).Click();

        Assert.That(form.ActionedOnRow, Is.EqualTo("Target row"));
    }

    private sealed class RightClickForm : Form
    {
        private readonly DataGridView _grid = new();
        private readonly ContextMenuStrip _contextMenu = new();

        public RightClickForm()
        {
            Name = "DataGridViewRightClickForm";
            Text = Name;
            ClientSize = new Size(380, 190);

            _grid.Name = "myGrid";
            _grid.Location = new Point(10, 10);
            _grid.Size = new Size(350, 150);
            _grid.AllowUserToAddRows = false;
            _grid.MultiSelect = false;
            _grid.RowHeadersVisible = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.Columns.Add("Value", "Value");
            _grid.Rows.Add("First row");
            _grid.Rows.Add("Target row");
            _grid.CellMouseDown += GridCellMouseDown;
            _grid.ContextMenuStrip = _contextMenu;

            var menuItem = new ToolStripMenuItem("Use Selected Row") { Name = "UseSelectedRow" };
            menuItem.Click += (_, _) =>
                ActionedOnRow = _grid.SelectedRows.Count == 0
                    ? null
                    : _grid.SelectedRows[0].Cells[0].Value?.ToString();
            _contextMenu.Items.Add(menuItem);

            Controls.Add(_grid);
        }

        public ContextMenuStrip RightClickMenu => _contextMenu;

        public string? ActionedOnRow { get; private set; }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _contextMenu.Dispose();
            }

            base.Dispose(disposing);
        }

        private void GridCellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            _grid.ClearSelection();
            _grid.Rows[e.RowIndex].Selected = true;
            _grid.CurrentCell = _grid[e.ColumnIndex, e.RowIndex];
        }
    }
}