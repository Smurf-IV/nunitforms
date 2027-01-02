using System.ComponentModel;
using System.Windows.Forms;

using NUnit.WinForms.Testers;

namespace NUnit.WinForms.Krypton.Toolkit.Testers;

/// <summary>
/// Provides common lookup behavior for Krypton components outside <see cref="Control.Controls"/>.
/// </summary>
public class KryptonComponentTester<TComponent, TThis> : Tester<TComponent, TThis>
    where TComponent : Component
    where TThis : Tester<TComponent, TThis>, new()
{
    public KryptonComponentTester()
    {
    }

    public KryptonComponentTester(string name, string formName)
        : base(name, formName)
    {
    }

    public KryptonComponentTester(string name, Form? form)
        : base(name, form)
    {
    }

    public KryptonComponentTester(string name)
        : base(name)
    {
    }

    public KryptonComponentTester(KryptonComponentTester<TComponent, TThis> tester, int index)
        : base(tester, index)
    {
    }
}
