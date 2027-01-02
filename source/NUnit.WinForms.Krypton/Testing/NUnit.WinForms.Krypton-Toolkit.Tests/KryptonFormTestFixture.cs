using System;
using System.Windows.Forms;

using Krypton.Toolkit;

using NUnit.WinForms;

namespace NUnit.WinForms.Krypton.Toolkit.Tests;

/// <summary>
/// Base fixture for Toolkit adapter tests that host controls in a <see cref="KryptonForm"/>.
/// </summary>
public abstract class KryptonFormTestFixture : NUnitFormTest
{
    protected KryptonForm CreateForm(string name)
    {
        var form = new KryptonForm
        {
            Name = name,
            Text = name,
            StartPosition = FormStartPosition.Manual,
            Location = new System.Drawing.Point(80, 80),
            ClientSize = new System.Drawing.Size(640, 480)
        };
        form.Show();
        return form;
    }
}
