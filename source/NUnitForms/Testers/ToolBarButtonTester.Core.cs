#region Copyright (c) 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2026-2026 Smurf.IV
' All rights reserved.
'
' Redistribution and use in source and binary forms, with or without modification, are permitted provided
' that the following conditions are met:
'
' * Redistributions of source code must retain the above copyright notice, this list of conditions and the
' 	following disclaimer.
'
' * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and
' 	the following disclaimer in the documentation and/or other materials provided with the distribution.
'
' * Neither the name of the author nor the names of its contributors may be used to endorse or
' 	promote products derived from this software without specific prior written permission.
'
' THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND ANY EXPRESS OR IMPLIED
' WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A
' PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE LIABLE FOR
' ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
' LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
' INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
' OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN
' IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
'
' ******************************************************************************************************************/

#endregion

#if !NETFRAMEWORK
using System.Windows.Forms;
using NUnit.WinForms.Testers;
using NUnit.WinForms.Util;

#pragma warning disable IDE0130
namespace NUnit.WinForms.Testers;

/// <summary>
/// Compatibility shim for the old ToolBarButtonTester API on non-NETFRAMEWORK targets.
/// Internally uses ToolStripItemTester / ToolStrip items.
/// </summary>
public class ToolBarButtonTester
{
    private readonly ToolStripItemTester _inner;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarButtonTester"/> class.
    /// </summary>
    public ToolBarButtonTester()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarButtonTester"/> class.
    /// </summary>
    public ToolBarButtonTester(string name, Form form)
    {
        _inner = new ToolStripItemTester(name, form);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarButtonTester"/> class.
    /// </summary>
    public ToolBarButtonTester(string name, string formName)
    {
        _inner = new ToolStripItemTester(name, formName);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarButtonTester"/> class.
    /// </summary>
    public ToolBarButtonTester(string name)
    {
        _inner = new ToolStripItemTester(name);
    }


    /// <summary>
    /// Gets the tool strip item represented by this tester.
    /// </summary>
    public ToolStripItem Button => _inner.Properties;

    /// <summary>
    /// Gets the tool strip that contains the tested button.
    /// </summary>
    public ToolStrip Bar
    {
        get
        {
            ToolStrip? owner = Button.Owner;
            if (owner is null)
            {
                ThrowHelper.ThrowFormsTestAssertionException("The toolbar button is not attached to a ToolStrip.");
            }

            return owner;
        }
    }

    /// <summary>
    /// Gets or sets whether the button is pushed.
    /// </summary>
    public bool Pushed
    {
        get => (Button as ToolStripButton)?.Checked ?? false;
        set
        {
            if (Button is ToolStripButton b)
            {
                b.Checked = value;
            }
        }
    }

    // ToolStrip has no "partial push" semantics; store a boolean in Tag to emulate it for tests.
    /// <summary>
    /// Gets or sets whether the button is partially pushed.
    /// </summary>
    public bool PartialPushed
    {
        get => Button.Tag is bool b && b;
        set => Button.Tag = value;
    }

    /// <summary>
    /// Clicks the button.
    /// </summary>
    public void Click()
    {
        Button.PerformClick();
    }

    /// <summary>
    /// Clicks a drop-down menu item with the specified text, when available.
    /// </summary>
    public void ClickDropDownMenuItem(string menuText)
    {
        if (Button is ToolStripDropDownItem dd)
        {
            foreach (ToolStripItem it in dd.DropDownItems)
            {
                if (it.Text == menuText)
                {
                    it.PerformClick();
                    return;
                }
            }
        }

        // If not a dropdown, do nothing (keeps behavior safe for tests).
    }

    /// <summary>
    /// Toggles the pushed state of the button.
    /// </summary>
    public void Push()
    {
        Pushed = !Pushed;
    }

    /// <summary>
    /// Toggles the partially pushed state of the button.
    /// </summary>
    public void PartialPush()
    {
        PartialPushed = !PartialPushed;
    }
}
#endif