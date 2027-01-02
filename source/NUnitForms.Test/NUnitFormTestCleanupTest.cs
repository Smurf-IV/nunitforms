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

using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;


namespace NUnit.WinForms.Test;

[TestFixture]
public class NUnitFormTestCleanupTest
{
    [TestCase(false, true)]
    [TestCase(true, false)]
    public void A010_CleanupDisposesFormsUnlessTheyRequestKeepAlive(bool keepAlive, bool shouldDispose)
    {
        using var form = new KeepAliveForm(keepAlive);
        var closeCount = 0;
        form.FormClosed += (_, _) => closeCount++;
        form.Show();

        NUnitFormTest.CleanupForms(new List<Form> { form });

        using (Assert.EnterMultipleScope())
        {
            Assert.That(closeCount, Is.Zero);
            Assert.That(form.IsDisposed, Is.EqualTo(shouldDispose));
            Assert.That(form.Visible, Is.EqualTo(!shouldDispose));
        }
    }

    private sealed class KeepAliveForm(bool keepAlive) : Form, IKeepAlive
    {
        public bool KeepAlive => keepAlive;
    }
}

[TestFixture]
[Apartment(ApartmentState.STA)]
public class NUnitFormTestLifecycleTest : NUnitFormTest
{
    private bool firstSetupRan;
    private bool secondSetupRan;
    private bool firstTearDownRan;
    private bool secondTearDownRan;

    [SetUp]
    public void FirstUserSetup() => firstSetupRan = true;

    [SetUp]
    public void SecondUserSetup() => secondSetupRan = true;

    [Test]
    public void MultipleAttributedSetupMethodsRunAlongsideNUnitFormTestSetup()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(firstSetupRan, Is.True);
            Assert.That(secondSetupRan, Is.True);
            Assert.That(Keyboard, Is.Not.Null);
        }
    }

    [TearDown]
    public void FirstUserTearDown() => firstTearDownRan = true;

    [TearDown]
    public void SecondUserTearDown() => secondTearDownRan = true;

    [OneTimeTearDown]
    public void MultipleAttributedTeardownMethodsRan()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(firstTearDownRan, Is.True);
            Assert.That(secondTearDownRan, Is.True);
        }
    }
}
