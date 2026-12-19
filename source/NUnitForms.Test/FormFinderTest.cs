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

using System.Collections.Generic;
using System.Windows.Forms;
using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Finders;


namespace NUnit.WinForms.Test;

[TestFixture]
public class FormFinderTest : NUnitFormTest
{
    private FormFinder finder;

    [SetUp]
    public void SetUp()
    {
        finder = new FormFinder();
    }

    private static Form ShowNewForm(string name, string? accessibleName = null)
    {
        var form = new Form();
        form.Name = name;
        if (accessibleName != null)
        {
            form.AccessibleName = accessibleName;
        }
        form.Show();
        return form;
    }

    [Test]
    public void A010_FindAll()
    {
        Form one = ShowNewForm("form");
        Form two = ShowNewForm("form2");
        Form three = ShowNewForm("form3");
        List<Form> found = finder.FindAll();
        Assert.AreEqual(3, found.Count);
        Assert.IsTrue(found.Contains(one));
        Assert.IsTrue(found.Contains(two));
        Assert.IsTrue(found.Contains(three));
    }

    [Test]
    public void A020_FinderWithBadObjectHasNoName()
    {
        var ex = Assert.Throws<KeyNotFoundException>(() => { new Finder<Control>().Name("a"); });
        Assert.That(ex.Message, Does.Contain("Object name not defined"));
    }

    [Test]
    public void A030_FindOneForm()
    {
        Form form = ShowNewForm("form");
        Form found = finder.Find("form");
        Assert.AreSame(form, found);
    }

    [Test]
    public void A040_FindOneFormOutOfTwo()
    {
        Form one = ShowNewForm("form");
        Form two = ShowNewForm("form2");
        Assert.AreEqual(2, finder.FindAll().Count);

        Form found = finder.Find("form");
        Assert.AreSame(one, found);
        found = finder.Find("form2");
        Assert.AreSame(two, found);
    }

    [Test]
    public void A050_FindOneFormWhenThereAreNone()
    {
        var ex = Assert.Throws<NoSuchControlException>(() => finder.Find("form"));
        Assert.That(ex.Message, Does.Contain("Could not find form with name 'form'"));
    }

    [Test]
    public void A060_FindOneFormWhenThereAreTwo()
    {
        ShowNewForm("form");
        ShowNewForm("form");
        var ex = Assert.Throws<AmbiguousNameException>(() => finder.Find("form"));
        Assert.That(ex.Message, Does.Contain("Found too many forms with the name 'form'"));
    }

    [Test]
    public void A070_FindTwoFormsWhenThereAreTwo()
    {
        Form one = ShowNewForm("form");
        Form two = ShowNewForm("form");
        List<Form> found = finder.FindAll("form");
        Assert.AreEqual(2, found.Count);
        Assert.IsTrue(found.Contains(one));
        Assert.IsTrue(found.Contains(two));
    }

    [Test]
    public void A080_FindOneFormByAccessibleName()
    {
        Form form = ShowNewForm("form", "accessible-form");

        Form found = finder.FindByAccessibleName("accessible-form");

        Assert.AreSame(form, found);
    }

    [Test]
    public void A090_FindAllFormsByAccessibleName()
    {
        Form one = ShowNewForm("form", "accessible-form");
        Form two = ShowNewForm("form2", "accessible-form");
        ShowNewForm("form3", "another-accessible-form");

        List<Form> found = finder.FindAllByAccessibleName("accessible-form");

        Assert.That(found, Has.Count.EqualTo(2));
        Assert.That(found, Does.Contain(one));
        Assert.That(found, Does.Contain(two));
    }

    [Test]
    public void A100_FindOneFormByAccessibleNameWhenThereAreNone()
    {
        var ex = Assert.Throws<NoSuchControlException>(() => finder.FindByAccessibleName("missing"));

        Assert.That(ex.Message, Does.Contain("Could not find form with accessible name 'missing'"));
    }

    [Test]
    public void A110_FindOneFormByAccessibleNameWhenThereAreTwo()
    {
        ShowNewForm("form", "accessible-form");
        ShowNewForm("form2", "accessible-form");

        var ex = Assert.Throws<AmbiguousNameException>(() => finder.FindByAccessibleName("accessible-form"));

        Assert.That(ex.Message, Does.Contain("Found too many forms with the accessible name 'accessible-form'"));
    }
}