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

using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
[NonParallelizable]
public class TimerTest : NUnitFormTest
{
    [Test]
    public void A010_TimerTicksWhenApplicationMessagesArePumped()
    {
        using var form = new TimerTestForm();
        form.Show();

        PumpUntil(() => form.TickCount > 0);

        Assert.That(form.TimerHasTicked, Is.True, "The timer should tick while the UI message queue is pumped.");
    }

    [Test]
    public void A020_TimerTickCanUpdateAControl()
    {
        using var form = new TimerTestForm();
        form.Show();

        PumpUntil(() => form.TickCount > 0);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(form.TickCount, Is.GreaterThan(0));
            Assert.That(form.TickLabel.Text, Is.EqualTo($"Tick {form.TickCount}"));
        }
    }

    [Test]
    public void A030_StoppingTimerInTickHandlerPreventsFurtherTicks()
    {
        using var form = new TimerTestForm(stopAfterFirstTick: true);
        form.Show();

        PumpUntil(() => form.TickCount > 0);
        int tickCountWhenStopped = form.TickCount;
        var wait = Stopwatch.StartNew();
        while (wait.ElapsedMilliseconds < 50)
        {
            Application.DoEvents();
            Thread.Sleep(1);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(form.TimerEnabled, Is.False);
            Assert.That(tickCountWhenStopped, Is.EqualTo(1));
            Assert.That(form.TickCount, Is.EqualTo(tickCountWhenStopped));
        }
    }

    private static void PumpUntil(Func<bool> condition)
    {
        var timeout = Stopwatch.StartNew();
        while (!condition() && timeout.ElapsedMilliseconds < 2000)
        {
            Application.DoEvents();
            Thread.Sleep(1);
        }

        Application.DoEvents();
    }

    private sealed class TimerTestForm : Form
    {
        private readonly System.Windows.Forms.Timer timer;
        private readonly bool stopAfterFirstTick;

        public TimerTestForm(bool stopAfterFirstTick = false)
        {
            this.stopAfterFirstTick = stopAfterFirstTick;
            TickLabel = new Label { Name = "tickLabel", Text = "Waiting" };
            Controls.Add(TickLabel);

            timer = new System.Windows.Forms.Timer { Interval = 10 };
            timer.Tick += TimerTick;
            timer.Start();
        }

        public int TickCount { get; private set; }
        public bool TimerHasTicked => TickCount > 0;
        public bool TimerEnabled => timer.Enabled;
        public Label TickLabel { get; }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
            }

            base.Dispose(disposing);
        }

        private void TimerTick(object? sender, EventArgs e)
        {
            TickCount++;
            TickLabel.Text = $"Tick {TickCount}";
            if (stopAfterFirstTick && TickCount == 1)
            {
                timer.Stop();
            }
        }
    }
}