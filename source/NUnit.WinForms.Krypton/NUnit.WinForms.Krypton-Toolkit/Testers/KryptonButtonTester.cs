using System.Windows.Forms;

using Krypton.Toolkit;

namespace NUnit.WinForms.Krypton.Toolkit.Testers;

/// <summary>
/// Provides lookup and interaction support for <see cref="KryptonButton"/>.
/// </summary>
public class KryptonButtonTester : KryptonDropButtonTester<KryptonButton, KryptonButtonTester>
{
    public KryptonButtonTester()
    {
    }

    public KryptonButtonTester(string name, string formName)
        : base(name, formName)
    {
    }

    public KryptonButtonTester(string name, Form? form)
        : base(name, form)
    {
    }

    public KryptonButtonTester(string name)
        : base(name)
    {
    }

    public KryptonButtonTester(KryptonButtonTester tester, int index)
        : base(tester, index)
    {
    }
}
