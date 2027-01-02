using System.Windows.Forms;

using Krypton.Toolkit;

namespace NUnit.WinForms.Krypton.Toolkit.Testers;

/// <summary>
/// Provides lookup and interaction support for <see cref="KryptonCheckButton"/>.
/// </summary>
public class KryptonCheckButtonTester : KryptonDropButtonTester<KryptonCheckButton, KryptonCheckButtonTester>
{
    public KryptonCheckButtonTester()
    {
    }

    public KryptonCheckButtonTester(string name, string formName)
        : base(name, formName)
    {
    }

    public KryptonCheckButtonTester(string name, Form? form)
        : base(name, form)
    {
    }

    public KryptonCheckButtonTester(string name)
        : base(name)
    {
    }

    public KryptonCheckButtonTester(KryptonCheckButtonTester tester, int index)
        : base(tester, index)
    {
    }

    public bool Checked => Properties.Checked;

    public void Check(bool shouldCheck)
    {
        Properties.Checked = shouldCheck;
        EndCurrentEdit(nameof(KryptonCheckButton.Checked));
    }

    public void Check() => Check(true);

    public void UnCheck() => Check(false);
}
