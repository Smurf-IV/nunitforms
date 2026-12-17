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
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Finders;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

[TestFixture]
public class MdiFormTest : NUnitFormTest
{
    [Test]
    public void A010_MdiChildCanBeAssignedShownAndFoundByName()
    {
        using var parent = new Form { Name = "MdiParent", IsMdiContainer = true };
        using var child = new Form { Name = "MdiChild", Text = "MDI child" };
        parent.Show();
        child.MdiParent = parent;
        child.Show();

        Form found = new FormFinder().Find("MdiChild");

        using (Assert.EnterMultipleScope())
        {
            Assert.That(found, Is.SameAs(child));
            Assert.That(child.MdiParent, Is.SameAs(parent));
            Assert.That(parent.MdiChildren, Does.Contain(child));
        }
    }

    [Test]
    public void A020_ControlsInMdiChildCanBeFoundAndUsed()
    {
        using var parent = new Form { Name = "MdiParent", IsMdiContainer = true };
        using var child = new Form { Name = "MdiChild" };
        var button = new Button { Name = "MdiChildButton", Text = "Click" };
        var label = new Label { Name = "MdiChildLabel", Text = "Ready" };
        button.Click += (_, _) => label.Text = "Clicked";
        child.Controls.Add(button);
        child.Controls.Add(label);
        parent.Show();
        child.MdiParent = parent;
        child.Show();

        new ButtonTester("MdiChildButton", child).Click();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(new LabelTester("MdiChildLabel", child).Text, Is.EqualTo("Clicked"));
            Assert.That(new FormTester("MdiChild").Properties, Is.SameAs(child));
        }
    }

    [Test]
    public void A030_ControlsInMultipleMdiChildrenCanBeSelectedByFormName()
    {
        using var parent = new Form { Name = "MdiParent", IsMdiContainer = true };
        using Form firstChild = CreateChild("FirstChild", "FirstButton");
        using Form secondChild = CreateChild("SecondChild", "SecondButton");
        parent.Show();
        firstChild.MdiParent = parent;
        secondChild.MdiParent = parent;
        firstChild.Show();
        secondChild.Show();

        new ButtonTester("FirstButton", "FirstChild").Click();
        new ButtonTester("SecondButton", secondChild).Click();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(new FormFinder().FindAll().Contains(firstChild), Is.True);
            Assert.That(new FormFinder().FindAll().Contains(secondChild), Is.True);
        }
    }

    [Test]
    public void A040_RepeatedChildControlNamesAreAmbiguousUntilScopedToAChild()
    {
        using var parent = new Form { Name = "MdiParent", IsMdiContainer = true };
        using Form firstChild = CreateChild("FirstChild", "SharedButton");
        using Form secondChild = CreateChild("SecondChild", "SharedButton");
        parent.Show();
        firstChild.MdiParent = parent;
        secondChild.MdiParent = parent;
        firstChild.Show();
        secondChild.Show();

        Assert.Throws<AmbiguousNameException>(() => new ButtonTester("SharedButton").Click());
        Assert.DoesNotThrow(() => new ButtonTester("SharedButton", "FirstChild").Click());
        Assert.DoesNotThrow(() => new ButtonTester("SharedButton", secondChild).Click());
    }

    [Test]
    public void A050_MdiParentAndChildCanBothBeFoundAmongOpenForms()
    {
        using var parent = new Form { Name = "MdiParent", IsMdiContainer = true };
        using Form child = CreateChild("MdiChild", "ChildButton");
        parent.Show();
        child.MdiParent = parent;
        child.Show();

        var finder = new FormFinder();
        List<Form> foundForms = finder.FindAll();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(foundForms.Contains(parent), Is.True);
            Assert.That(foundForms.Contains(child), Is.True);
            Assert.That(finder.Find("MdiParent"), Is.SameAs(parent));
            Assert.That(finder.Find("MdiChild"), Is.SameAs(child));
        }
    }

    private static Form CreateChild(string formName, string buttonName)
    {
        var child = new Form { Name = formName };
        child.Controls.Add(new Button { Name = buttonName, Text = buttonName });
        return child;
    }
}
