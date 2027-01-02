#region Copyright (c) 2026-2027 Smurf.IV

#endregion

using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Finders;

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
    public void A040_UnregisteredUnsitedComponentDoesNotThrowAndDoesNotMatch()
    {
        using var form = new Form();
        var component = new Component();
        FinderRegistry.RegisterChildEnumerator(o => ReferenceEquals(o, form) ? [component] : null);

        var finder = new Finder<Component>("missingComponent", form);

        Assert.That(new Finder<object>().Name(component), Is.Null);
        Assert.Throws<NoSuchControlException>(() => finder.Find());
    }
}
