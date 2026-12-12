#region Copyright (c) 2003-2005, Luke T. Maxon : (Contributed by Ian Cooper) : 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2003-2005, Luke T. Maxon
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

#if NETFRAMEWORK  // https://github.com/dotnet/designs/blob/main/accepted/2020/net5/net5.md#preprocessor-symbols
using System.Windows.Forms;
using NUnit.WinForms.Testers;

namespace NUnit.WinForms.Testers;

/// <summary>
/// A ControlTester for testing Toolbars.  
/// </summary>
public partial class ToolBarTester : ControlTester<ToolBar, ToolBarTester>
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
    public ToolBarTester(string name, Form form)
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
        : base((ControlTester<ToolBar, ToolBarTester>)tester, index)
    {
    }
    
    /// <summary>
         /// Get the toolbar with the specified text
         /// </summary>
         /// <param name="buttonText">The text of the ToolBarButton</param>
         /// <returns>A ToolBarButtonTester containing the matching ToolBarButton</returns>
    public ToolBarButtonTester? GetButton(string buttonText)
    {
        for (var i = 0; i < Properties.Buttons.Count; ++i)
        {
            ToolBarButton button = Properties.Buttons[i];
            if (button.Text == buttonText)
            {
                return GetButton(i);
            }
        }

        return null;
    }

    /// <summary>
    /// Get the toolbar at the index
    /// </summary>
    /// <param name="index">The index of the button within the toolbar</param>
    /// <returns>A ToolBarButtonTester containing the matching ToolBarButton</returns>
    /// <remarks>We cannot use this[int index] here as used for ControlTester</remarks>
    public ToolBarButtonTester GetButton(int index)
    {
        return new ToolBarButtonTester(Properties.Buttons[index], this);
    }
}
#endif