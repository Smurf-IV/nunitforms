using System.Threading;

using Krypton.Toolkit;

using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Krypton.Toolkit.Tests.TestForms;
using NUnit.WinForms.Krypton.Toolkit.Testers;

namespace NUnit.WinForms.Krypton.Toolkit.Tests;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class KryptonDropButtonTest : KryptonFormTestFixture
{
    [Test]
    public void A010_FindsByName()
    {
        using var form = new KryptonDropButtonTestForm();
        form.Show();

        var tester = new KryptonDropButtonTester("kryptonDropButton1", form);

        Assert.That(tester.Properties, Is.SameAs(form.PrimaryButton));
    }

    [Test]
    public void A020_ClickRaisesClickAndUpdatesState()
    {
        using var form = new KryptonDropButtonTestForm();
        form.Show();

        var tester = new KryptonDropButtonTester("kryptonDropButton1", form);

        Assert.That(form.StatusLabel.Text, Is.EqualTo("0"));

        tester.Click();
        Assert.That(form.StatusLabel.Text, Is.EqualTo("1"));
    }

    [Test]
    public void A030_PerformDropDownRaisesDropDownEvent()
    {
        using var form = new KryptonDropButtonTestForm();
        form.Show();

        var dropDownCount = 0;
        form.PrimaryButton.DropDown += (_, _) => ++dropDownCount;
        var tester = new KryptonDropButtonTester("kryptonDropButton1", form);

        tester.PerformDropDown();

        Assert.That(dropDownCount, Is.EqualTo(1));
    }

    [Test]
    public void A040_DuplicateNamesSupportIndexAndAmbiguity()
    {
        using var form = new KryptonDropButtonTestForm();
        form.PrimaryButton.Name = "duplicateButton";
        var second = new KryptonDropButton
        {
            Name = "duplicateButton",
            Text = "Second",
            Location = new System.Drawing.Point(20, 120)
        };
        form.Controls.Add(second);
        form.Show();

        var tester = new KryptonDropButtonTester("duplicateButton", form);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(tester.Count, Is.EqualTo(2));
            Assert.That(tester[0].Properties, Is.SameAs(form.PrimaryButton));
            Assert.That(tester[1].Properties, Is.SameAs(second));
            Assert.Throws<AmbiguousNameException>(() => _ = tester.Properties);
        }
    }

    [Test]
    public void A050_ClickHonorsHiddenAndDisabledState()
    {
        using var form = new KryptonDropButtonTestForm();
        form.Show();

        var tester = new KryptonDropButtonTester("kryptonDropButton1", form);
        form.PrimaryButton.Enabled = false;
        Assert.Throws<ControlNotEnabledException>(() => tester.Click());

        form.PrimaryButton.Enabled = true;
        form.PrimaryButton.Visible = false;
        Assert.Throws<ControlNotVisibleException>(() => tester.Click());
    }
}
