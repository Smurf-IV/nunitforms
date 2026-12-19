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

#if NETFRAMEWORK

using System.Data;
using System.Windows.Forms;
using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Test.TestForms;
using NUnit.WinForms.Testers;

namespace NUnit.WinForms.Test;

[TestFixture]
public class DataGridTest : NUnitFormTest
{
    private DataGridTester grid = null!;
    private LabelTester label = null!;

    [SetUp]
    public void SetUp()
    {
        var form = new DataGridTestForm();
        form.Show();
        grid = new DataGridTester("myGrid", form);
        label = new LabelTester("myLabel", form);
    }

    [Test]
    public void A010_GridProperties()
    {
        var dataSource = (DataTable)grid.Properties.DataSource;
        Assert.AreEqual(2, dataSource.Columns.Count);
        Assert.AreEqual(2, dataSource.Rows.Count);
        Assert.AreEqual("First row", grid.Properties[0, 0]);
    }

    [Test]
    public void A020_GridEventResponse()
    {
        label.Properties.Text = "Initial";
        grid.FireEvent("CurrentCellChanged");
        Assert.AreEqual("CurrentCellChanged", label.Properties.Text);
    }

    [Test]
    public void A030_CurrentCellSelection()
    {
        var selectedCell = new DataGridCell(1, 1);
        label.Properties.Text = "Initial";
        grid.Properties.CurrentCell = selectedCell;

        Assert.AreEqual(selectedCell, grid.Properties.CurrentCell);
        Assert.AreEqual("CurrentCellChanged", label.Properties.Text);
    }

    [Test]
    public void A040_ReflectionIndexer()
    {
        Assert.AreEqual(grid.Properties.CaptionText, grid["CaptionText"]);
        Assert.AreEqual(grid.Properties.Text, grid["Text"]);
    }

    [Test]
    public void A050_FindByFormNameAndIndex()
    {
        var byFormName = new DataGridTester("myGrid", "DataGridTestForm");
        var form = grid.Properties.FindForm()!;
        var byForm = new DataGridTester("myGrid", form);

        Assert.AreEqual(1, grid.Count);
        Assert.AreSame(grid.Properties, grid[0].Properties);
        Assert.AreSame(grid.Properties, byFormName.Properties);
        Assert.AreSame(grid.Properties, byForm.Properties);
    }

    [Test]
    public void A060_MissingGridThrows()
    {
        var missingGrid = new DataGridTester("junkData");

        Assert.Throws<NoSuchControlException>(() => _ = missingGrid.Properties);
        Assert.AreEqual(0, missingGrid.Count);
    }
}

#endif