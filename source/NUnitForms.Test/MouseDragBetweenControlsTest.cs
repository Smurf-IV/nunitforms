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

using NUnit.Framework;
using NUnit.WinForms.Test.TestForms;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
[NonParallelizable]
[Category("DisplayHidden")]
[Category("ControlsMouse")]
[Explicit("Uses global mouse input to exercise dragging between controls.")]
public class MouseDragBetweenControlsTest : NUnitFormTest
{
    public override bool DisplayHidden => true;

    [Test]
    public void A010_DragContinuesAcrossSiblingControls()
    {
        using var form = new MouseDragBetweenControlsTestForm();
        form.Show();

        Mouse.UseOn(new PanelTester("sourcePanel", form));
        Mouse.Drag(
            new PointF(40, 155),
            new PointF(100, 146),
            new PointF(200, 146),
            new PointF(500, 146),
            new PointF(600, 220));

        Assert.That(form.SourceMouseDownCount, Is.EqualTo(1),
            $"Source move count: {form.SourceMoveCount}; destination move count: {form.DestinationMoveCount}");

        using (Assert.EnterMultipleScope())
        {
            Point expectedLocation = form.PointToClient(form.SourcePanel.PointToScreen(new Point(600, 220)));
            Assert.That(form.DestinationMoveCount, Is.GreaterThanOrEqualTo(3),
                $"Source move count: {form.SourceMoveCount}");
            Assert.That(form.DraggedItem.Location, Is.EqualTo(expectedLocation));
        }
    }
}
