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
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Test.TestForms;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
[NonParallelizable]
[Category("DisplayHidden")]
[Category("ControlsMouse")]
[Explicit("Uses global mouse input to exercise a WinForms splitter drag.")]
public class MouseDragTest : NUnitFormTest
{
    public override bool DisplayHidden => true;

    [Test]
    public void A010_DragMovesSplitContainerSplitter()
    {
        using var form = new MouseDragTestForm();
        form.Show();
        var splitContainerTester = new SplitContainerTester("splitContainer", form);
        SplitContainer splitContainer = splitContainerTester.Properties;
        splitContainer.PerformLayout();

        int startDistance = splitContainer.SplitterDistance;
        Rectangle splitter = splitContainer.SplitterRectangle;
        var startPoint = new PointF(splitter.Left + splitter.Width / 2f, splitter.Top + splitter.Height / 2f);
        var endPoint = new PointF(startPoint.X + 50, startPoint.Y);

        Mouse.UseOn(splitContainerTester);
        Mouse.Drag(startPoint, endPoint);

        Assert.That(splitContainer.SplitterDistance, Is.GreaterThan(startDistance + 20));
    }
}
