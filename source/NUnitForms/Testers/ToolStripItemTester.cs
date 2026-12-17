#region Copyright (c) 2006-2007, Luke T. Maxon : (Authored by Anders Lillrank) : 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2006-2007, Luke T. Maxon
' Modernisation 2026-2026 Smurf.IV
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

using System.Windows.Forms;

#pragma warning disable IDE0130

namespace NUnit.WinForms.Testers;


///<summary>
/// Base class for Tool Strip Item testers.
///</summary>
public class ToolStripItemTester : ToolStripItemTester<ToolStripItem, ToolStripItemTester>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripItemTester"/> class.
    /// </summary>
    public ToolStripItemTester()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripItemTester"/> class.
    /// </summary>
    public ToolStripItemTester(string name, Form? form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripItemTester"/> class.
    /// </summary>
    public ToolStripItemTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripItemTester"/> class.
    /// </summary>
    public ToolStripItemTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolStripItemTester"/> class.
    /// </summary>
    public ToolStripItemTester(ToolStripItemTester tester, int index)
        : base(tester, index)
    {
    }
}

/// <summary>
/// Provides common test operations for strongly typed Windows Forms tool strip items.
/// </summary>
public class ToolStripItemTester<T, TThis> : Tester<T, TThis>
    where T : ToolStripItem
    where TThis : Tester<T, TThis>, new()
{
    /// <summary>
    /// Initializes an empty tool strip item tester.
    /// </summary>
    public ToolStripItemTester()
    {
    }

    /// <summary>
    /// Initializes a tester for a named tool strip item on a form identified by name.
    /// </summary>
    public ToolStripItemTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a tester for a named tool strip item on a specific form.
    /// </summary>
    public ToolStripItemTester(string name, Form? form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a tester for a named tool strip item on the current form.
    /// </summary>
    public ToolStripItemTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a tester for an item at the specified index in another tester's collection.
    /// </summary>
    public ToolStripItemTester(ToolStripItemTester<T, TThis> tester, int index)
        : base(tester, index)
    {
    }

    /// <summary>
    /// Convenience method retrieves the Text property of the tested control.
    /// </summary>
    public virtual string Text => Properties.Text;

    /// <summary>
    /// Convenience method "Clicks" on the control being tested if it is visible.
    /// </summary>
    public virtual void Click()
    {
        FireEvent(@"Click");
    }

    /// <summary>
    /// Convenience method "DoubleClicks" on the control being tested if it is visible.
    /// </summary>
    /// <exception>
    /// ControlNotVisibleException is thrown if the Control is not Visible.
    /// </exception>
    public virtual void DoubleClick()
    {
        FireEvent(@"DoubleClick");
    }
}