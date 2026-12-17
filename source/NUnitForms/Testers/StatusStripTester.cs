#region Copyright (c) 2006-2007, Luke T. Maxon : 2026-2026 Smurf.IV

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


/// <summary>
/// Provides test operations for a Windows Forms status strip.
/// </summary>
public class StatusStripTester : ControlTester<StatusStrip, StatusStripTester>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StatusStripTester"/> class.
    /// </summary>
    public StatusStripTester()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StatusStripTester"/> class.
    /// </summary>
    public StatusStripTester(string name, Form form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StatusStripTester"/> class.
    /// </summary>
    public StatusStripTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StatusStripTester"/> class.
    /// </summary>
    public StatusStripTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StatusStripTester"/> class.
    /// </summary>
    public StatusStripTester(StatusStripTester tester, int index)
        : base(tester, index)
    {
    }

    /// <summary>
    /// Gets a tester for a status strip item with the specified name.
    /// </summary>
    public ToolStripItemTester GetItem(string itemName)
    {
        return new ToolStripItemTester(itemName, Properties.FindForm());
    }
}

