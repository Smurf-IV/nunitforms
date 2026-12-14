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

using System;
using System.Windows.Forms;
using NUnit.Framework;
using NUnitForms.Recorder;

namespace NUnit.WinForms.Test.Factory;

[TestFixture]
public class FactoryTest
{
    [Test]
    public void A010_New()
    {
        Form form = new FormFactory().New(typeof(Form));
        Assert.IsNotNull(form);
        Assert.AreEqual(typeof(Form), form.GetType());
    }

    [Test]
    public void A020_NewException()
    {
        var ex = Assert.Throws<ArgumentException>(() => { new FormFactory().New(typeof(string)); });
        Assert.That(ex.Message, Does.Contain("Your type is not a form!  -->System.String"));
    }

    [Test]
    public void A030_NewWithUnresolvedInterfaceThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => new FormFactory().New(typeof(FormWithUnresolvedDependency)));
    }

    [Test]
    public void A040_MultiConstructor()
    {
        Form form = new FormFactory().New(typeof(MultiConstructorForm));
        Assert.IsNotNull(form);
        Assert.AreEqual(typeof(MultiConstructorForm), form.GetType());
    }

    private class MultiConstructorForm : Form
    {
        private MultiConstructorForm()
        {
            // nothing to do.
        }

        public MultiConstructorForm(string message)
        {
            throw new InvalidOperationException(message);
        }
    }

    private interface IUnresolvedDependency
    {
    }

    private class FormWithUnresolvedDependency : Form
    {
        private FormWithUnresolvedDependency(IUnresolvedDependency dependency)
        {
        }
    }
}