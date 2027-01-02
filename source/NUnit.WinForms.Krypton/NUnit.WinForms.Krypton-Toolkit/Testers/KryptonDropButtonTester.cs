using System.Windows.Forms;

using Krypton.Toolkit;

using NUnit.WinForms.Exceptions;


namespace NUnit.WinForms.Krypton.Toolkit.Testers;

/// <summary>
/// Provides lookup and interaction support for Krypton controls derived from <see cref="KryptonDropButton"/>.
/// </summary>
public class KryptonDropButtonTester<TControl, TThis> : KryptonControlTester<TControl, TThis>
    where TControl : KryptonDropButton
    where TThis : NUnit.WinForms.Testers.Tester<TControl, TThis>, new()
{
    public KryptonDropButtonTester()
    {
    }

    public KryptonDropButtonTester(string name, string formName)
        : base(name, formName)
    {
    }

    public KryptonDropButtonTester(string name, Form? form)
        : base(name, form)
    {
    }

    public KryptonDropButtonTester(string name)
        : base(name)
    {
    }

    public KryptonDropButtonTester(KryptonDropButtonTester<TControl, TThis> tester, int index)
        : base(tester, index)
    {
    }

    public override void Click()
    {
        if (!Properties.Visible)
        {
            throw new ControlNotVisibleException(Name);
        }

        if (!Properties.Enabled)
        {
            throw new ControlNotEnabledException(Name);
        }

        Properties.PerformClick();
    }

    public void PerformDropDown()
    {
        if (!Properties.Visible)
        {
            throw new ControlNotVisibleException(Name);
        }

        if (!Properties.Enabled)
        {
            throw new ControlNotEnabledException(Name);
        }

        Properties.PerformDropDown();
    }
}

/// <summary>
/// Provides lookup and interaction support for <see cref="KryptonDropButton"/>.
/// </summary>
public class KryptonDropButtonTester : KryptonDropButtonTester<KryptonDropButton, KryptonDropButtonTester>
{
    public KryptonDropButtonTester()
    {
    }

    public KryptonDropButtonTester(string name, string formName)
        : base(name, formName)
    {
    }

    public KryptonDropButtonTester(string name, Form? form)
        : base(name, form)
    {
    }

    public KryptonDropButtonTester(string name)
        : base(name)
    {
    }

    public KryptonDropButtonTester(KryptonDropButtonTester tester, int index)
        : base(tester, index)
    {
    }
}
