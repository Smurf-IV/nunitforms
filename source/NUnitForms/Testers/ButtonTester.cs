#region Copyright (c) 2003-2007, Luke T. Maxon : 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2003-2007, Luke T. Maxon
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


/// <summary>
/// Provides test operations for a Windows Forms button.
/// </summary>
public class ButtonTester : ControlTester<Button, ButtonTester>
{
    /// <summary>
    /// Initializes a tester that locates a button on the current form.
    /// </summary>
    public ButtonTester()
    {
    }

    /// <summary>
    /// Initializes a tester for a named button on the specified form.
    /// </summary>
    /// <param name="name">The name of the button.</param>
    /// <param name="form">The form containing the button.</param>
    public ButtonTester(string name, Form form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a tester for a named button on a form identified by name.
    /// </summary>
    /// <param name="name">The name of the button.</param>
    /// <param name="formName">The name of the form containing the button.</param>
    public ButtonTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a tester for a named button on the current form.
    /// </summary>
    /// <param name="name">The name of the button.</param>
    public ButtonTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a tester for a button at the specified index in another tester's context.
    /// </summary>
    /// <param name="tester">The tester providing the form and button name.</param>
    /// <param name="index">The zero-based index of the button.</param>
    public ButtonTester(ButtonTester tester, int index)
        : base(tester, index)
    {
    }
}