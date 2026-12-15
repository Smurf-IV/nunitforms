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

using System.Drawing;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Test.CustomTesters;
using NUnit.WinForms.Test.TestForms;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
[NonParallelizable]
[Category("ControlsMouse")]
public class GridTesterTest : NUnitFormTest
{
    private GridTestForm _form = null!;
    private GridTester _grid = null!;

    [OneTimeSetUp]
    public void FixtureSetUp()
    {
        _form = new GridTestForm();
        _form.Show();
        Application.DoEvents();
        _grid = new GridTester("myGrid", _form);
    }

    [OneTimeTearDown]
    public void FixtureTearDown()
    {
        if (_form is not null)
        {
            _form.KeepAlive = false;
            _form.Dispose();
        }
    }

    [Test]
    [Order(1)]
    public void A010_ClickCellDoesNotThrow()
    {
        int clickCount = _form.Grid.ClickCount;
        Assert.DoesNotThrow(() => _grid.ClickCell(new Point(20, 30)));
        Assert.That(_form.Grid.ClickCount, Is.GreaterThan(clickCount));
    }

    [Test]
    [Order(2)]
    public void A020_ClickCellSurvivesVerifyBetweenTests()
    {
        int clickCount = _form.Grid.ClickCount;
        Assert.DoesNotThrow(() => _grid.ClickCell(new Point(20, 30)));
        Assert.That(_form.Grid.ClickCount, Is.GreaterThan(clickCount));
    }
}