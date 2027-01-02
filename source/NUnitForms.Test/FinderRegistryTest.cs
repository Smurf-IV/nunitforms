#region Copyright (c) 2027-2027 Smurf.IV

/********************************************************************************************************************
'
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

using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Finders;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class FinderRegistryTest
{
    [SetUp]
    public void SetUp()
    {
        FinderRegistry.Clear();
    }

    [TearDown]
    public void TearDown()
    {
        FinderRegistry.Clear();
    }

    [Test]
    public void A010_RegisteredChildEnumeratorMakesComponentFindable()
    {
        using var form = new Form();
        var component = new Component();

        FinderRegistry.RegisterChildEnumerator(o => ReferenceEquals(o, form) ? [component] : null);
        FinderRegistry.RegisterNameResolver(o => ReferenceEquals(o, component) ? "registeredComponent" : null);
        FinderRegistry.RegisterParentResolver(o => ReferenceEquals(o, component) ? form : null);

        Component found = new Finder<Component>("registeredComponent", form).Find();

        Assert.That(found, Is.SameAs(component));
    }

    [Test]
    public void A020_NameResolverPrecedesBuiltInNameResolution()
    {
        using var form = new Form { Name = "builtInName" };
        FinderRegistry.RegisterNameResolver(o => ReferenceEquals(o, form) ? "registeredName" : null);

        var finder = new Finder<object>();

        Assert.That(finder.Name(form), Is.EqualTo("registeredName"));
    }

    [Test]
    public void A030_ParentResolverPrecedesBuiltInParentResolution()
    {
        using var form = new Form();
        var component = new Component();
        FinderRegistry.RegisterParentResolver(o => ReferenceEquals(o, component) ? form : null);

        var finder = new Finder<object>();

        Assert.That(finder.Parent(component), Is.SameAs(form));
    }

    [Test]
    public void A040_GetFinderCanBeOverriddenByDerivedTester()
    {
        using var form = new Form();
        var component = new Component();
        FinderRegistry.RegisterChildEnumerator(o => ReferenceEquals(o, form) ? [component] : null);
        FinderRegistry.RegisterNameResolver(o => ReferenceEquals(o, component) ? "component" : null);

        var tester = new OverriddenFinderTester("component", form);

        Assert.That(tester.Count, Is.EqualTo(1));
        Assert.That(tester.Properties, Is.SameAs(component));
    }

    [Test]
    public void A050_UnregisteredUnsitedComponentDoesNotThrowAndDoesNotMatch()
    {
        using var form = new Form();
        var component = new Component();
        FinderRegistry.RegisterChildEnumerator(o => ReferenceEquals(o, form) ? [component] : null);

        var finder = new Finder<Component>("missingComponent", form);

        Assert.That(new Finder<object>().Name(component), Is.Null);
        Assert.Throws<NoSuchControlException>(() => finder.Find());
    }

    private sealed class OverriddenFinderTester : Tester<Component, OverriddenFinderTester>
    {
        private readonly Finder<Component>? _finder;

        public OverriddenFinderTester()
        {
        }

        public OverriddenFinderTester(string name, Form form)
            : base(name, form)
        {
            _finder = new Finder<Component>(name, form);
        }

        protected override Finder<Component> GetFinder()
        {
            return _finder ?? base.GetFinder();
        }
    }
}
