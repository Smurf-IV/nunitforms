using System;
using System.Windows.Forms;

using NUnit.WinForms.Krypton.Toolkit.Finders;
using NUnit.WinForms.Testers;

namespace NUnit.WinForms.Krypton.Toolkit.Testers;

/// <summary>
/// Provides common lookup behavior for Krypton controls derived from <see cref="Control"/>.
/// </summary>
public class KryptonControlTester<TControl, TThis> : ControlTester<TControl, TThis>
    where TControl : Control
    where TThis : Tester<TControl, TThis>, new()
{
    static KryptonControlTester()
    {
        KryptonToolkitFinderSupport.Register();
    }

    public KryptonControlTester()
    {
    }

    public KryptonControlTester(string name, string formName)
        : base(name, formName)
    {
    }

    public KryptonControlTester(string name, Form? form)
        : base(name, form)
    {
    }

    public KryptonControlTester(string name)
        : base(name)
    {
    }

    public KryptonControlTester(KryptonControlTester<TControl, TThis> tester, int index)
        : base(tester, index)
    {
    }
}
