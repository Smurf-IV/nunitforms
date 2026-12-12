#if !NETFRAMEWORK
using System.Windows.Forms;

using NUnit.WinForms.Testers;
using NUnit.WinForms.Util;

#pragma warning disable IDE0130
namespace NUnit.WinForms.Testers;

/// <summary>
/// Provides test operations for a legacy toolbar represented by a tool strip.
/// </summary>
public partial class ToolBarTester : ControlTester<ToolStrip, ToolBarTester>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarTester"/> class.
    /// </summary>
    public ToolBarTester()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarTester"/> class.
    /// </summary>
    public ToolBarTester(string name, Form? form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarTester"/> class.
    /// </summary>
    public ToolBarTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarTester"/> class.
    /// </summary>
    public ToolBarTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarTester"/> class.
    /// </summary>
    public ToolBarTester(ToolBarTester tester, int index)
        : base(tester, index)
    {
    }

    /// <summary>
    /// Gets a tester for the toolbar button with the specified name.
    /// </summary>
    public ToolBarButtonTester GetButton(string name)
    {
        return new ToolBarButtonTester(name, Properties.FindForm());
    }

    /// <summary>
    /// Gets a tester for the toolbar button at the specified index.
    /// </summary>
    public ToolBarButtonTester GetButton(int index)
    {
        if (index < 0 || index >= Properties.Items.Count)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(index));
        }
        var item = Properties.Items[index];
        var itemName = string.IsNullOrEmpty(item.Name) ? item.Text : item.Name;
        return new ToolBarButtonTester(itemName, Properties.FindForm());
    }
}
#endif