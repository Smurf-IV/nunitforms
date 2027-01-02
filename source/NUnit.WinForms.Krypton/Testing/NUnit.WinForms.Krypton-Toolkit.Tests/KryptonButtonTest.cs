using System.Threading;
using System.Windows.Forms;

using Krypton.Toolkit;

using NUnit.Framework;
using NUnit.WinForms.Exceptions;
using NUnit.WinForms.Krypton.Toolkit.Tests.TestForms;
using NUnit.WinForms.Krypton.Toolkit.Testers;

namespace NUnit.WinForms.Krypton.Toolkit.Tests;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class KryptonButtonTest : KryptonFormTestFixture
{
    [Test]
    public void A010_FindsByName()
    {
        using var form = new KryptonButtonTestForm();
        form.Show();

        var tester = new KryptonButtonTester("kryptonButton1", form);

        Assert.That(tester.Properties, Is.SameAs(form.PrimaryButton));
    }

    [Test]
    public void A020_ClickRaisesClickAndUpdatesState()
    {
        using var form = new KryptonButtonTestForm();
        form.Show();

        var tester = new KryptonButtonTester("kryptonButton1", form);

        Assert.That(form.StatusLabel.Text, Is.EqualTo("0"));

        tester.Click();
        Assert.That(form.StatusLabel.Text, Is.EqualTo("1"));
    }

    [Test]
    public void A030_DialogResultIsHonored()
    {
        using var form = new KryptonButtonTestForm();
        form.Show();

        var tester = new KryptonButtonTester("kryptonButton1", form);

        tester.Click();

        Assert.That(form.PrimaryButton.DialogResult, Is.EqualTo(DialogResult.OK));
    }

    [Test]
    public void A040_DuplicateNamesSupportIndexAndAmbiguity()
    {
        using var form = new KryptonButtonTestForm();
        form.PrimaryButton.Name = "duplicateButton";
        var second = new KryptonButton
        {
            Name = "duplicateButton",
            Text = "Second",
            Location = new System.Drawing.Point(20, 120)
        };
        form.Controls.Add(second);
        form.Show();

        var tester = new KryptonButtonTester("duplicateButton", form);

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
        using var form = new KryptonButtonTestForm();
        form.Show();

        var tester = new KryptonButtonTester("kryptonButton1", form);
        form.PrimaryButton.Enabled = false;
        Assert.Throws<ControlNotEnabledException>(() => tester.Click());

        form.PrimaryButton.Enabled = true;
        form.PrimaryButton.Visible = false;
        Assert.Throws<ControlNotVisibleException>(() => tester.Click());
    }
}
