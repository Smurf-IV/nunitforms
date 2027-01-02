using System.Threading;

using Krypton.Toolkit;

using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Krypton.Toolkit.Tests.TestForms;
using NUnit.WinForms.Krypton.Toolkit.Testers;

namespace NUnit.WinForms.Krypton.Toolkit.Tests;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class KryptonCheckButtonTest : KryptonFormTestFixture
{
    [Test]
    public void A010_FindsByName()
    {
        using var form = new KryptonCheckButtonTestForm();
        form.Show();

        var tester = new KryptonCheckButtonTester("kryptonCheckButton1", form);

        Assert.That(tester.Properties, Is.SameAs(form.PrimaryButton));
    }

    [Test]
    public void A020_CheckAndUnCheckUpdateState()
    {
        using var form = new KryptonCheckButtonTestForm();
        form.Show();

        var tester = new KryptonCheckButtonTester("kryptonCheckButton1", form);

        tester.Check();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(tester.Checked, Is.True);
            Assert.That(form.StatusLabel.Text, Is.EqualTo("checked"));
        }

        tester.UnCheck();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(tester.Checked, Is.False);
            Assert.That(form.StatusLabel.Text, Is.EqualTo("unchecked"));
        }
    }

    [Test]
    public void A030_ClickTogglesCheckedAndRaisesCheckedChanged()
    {
        using var form = new KryptonCheckButtonTestForm();
        form.Show();

        var tester = new KryptonCheckButtonTester("kryptonCheckButton1", form);

        tester.Click();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(tester.Checked, Is.True);
            Assert.That(form.StatusLabel.Text, Is.EqualTo("checked"));
        }

        tester.Click();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(tester.Checked, Is.False);
            Assert.That(form.StatusLabel.Text, Is.EqualTo("unchecked"));
        }
    }

    [Test]
    public void A040_DuplicateNamesSupportIndexAndAmbiguity()
    {
        using var form = new KryptonCheckButtonTestForm();
        form.PrimaryButton.Name = "duplicateButton";
        var second = new KryptonCheckButton
        {
            Name = "duplicateButton",
            Text = "Second",
            Location = new System.Drawing.Point(20, 120)
        };
        form.Controls.Add(second);
        form.Show();

        var tester = new KryptonCheckButtonTester("duplicateButton", form);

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
        using var form = new KryptonCheckButtonTestForm();
        form.Show();

        var tester = new KryptonCheckButtonTester("kryptonCheckButton1", form);
        form.PrimaryButton.Enabled = false;
        Assert.Throws<ControlNotEnabledException>(() => tester.Click());

        form.PrimaryButton.Enabled = true;
        form.PrimaryButton.Visible = false;
        Assert.Throws<ControlNotVisibleException>(() => tester.Click());
    }
}
