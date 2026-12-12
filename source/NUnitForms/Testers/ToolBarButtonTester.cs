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

namespace NUnit.WinForms.Testers;

/// <summary>
/// A tester for toolbar buttons.
/// </summary>
public class ToolBarButtonTester
{
    private readonly ToolBarTester bar;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolBarButtonTester"/> class with the specified toolbar button and toolbar tester.
    /// </summary>
    /// <param name="button">The toolbar button to test.</param>
    /// <param name="bar">The toolbar tester that contains this button.</param>
    public ToolBarButtonTester(ToolBarButton button, ToolBarTester bar)
    {
        this.bar = bar;
        Button = button;
    }

    #region Properties

    /// <summary>
    /// The toolbar that this button refers too
    /// </summary>
    public ToolBar Bar => bar.Properties;

    /// <summary>
    /// The button that this tester encapsulates
    /// </summary>
    public ToolBarButton Button { get; }

    /// <summary>
    /// Helper method to get the dropdown menu from a button
    /// </summary>
    public Menu DropDownMenu
    {
        get
        {
            FormsAssert.IsTrue(Button.Style == ToolBarButtonStyle.DropDownButton);
            return Button.DropDownMenu;
        }
    }

    /// <summary>
    /// Gets or sets whether the toolbar button is pushed.
    /// </summary>
    public bool Pushed
    {
        set => Button.Pushed = value;
        get => Button.Pushed;
    }

    /// <summary>
    /// Gets or sets whether the toolbar button is partially pushed.
    /// </summary>
    public bool PartialPushed
    {
        set => Button.PartialPush = value;
        get => Button.PartialPush;
    }

    #endregion

    #region Methods

    /// <summary>
    /// Click a pushbutton
    /// </summary>
    public void Click()
    {
        FormsAssert.IsTrue((Button.Style == ToolBarButtonStyle.PushButton) ||
                           (Button.Style == ToolBarButtonStyle.ToggleButton ||
                            Button.Style == ToolBarButtonStyle.DropDownButton));
        var buttonArg = new ToolBarButtonClickEventArgs(Button);
        bar.FireEvent("ButtonClick", buttonArg);
    }

    /// <summary>
    /// Click an item in a dropdown menu
    /// </summary>
    /// <param name="menuText">The name of the menu item to click</param>
    public void ClickDropDownMenuItem(string menuText)
    {
        FormsAssert.IsTrue(Button.Style == ToolBarButtonStyle.DropDownButton);
        foreach (MenuItem item in Button.DropDownMenu.MenuItems)
        {
            if (item.Text == menuText)
            {
                item.PerformClick();
                return;
            }
        }
    }

    /// <summary>
    /// Toggles the pushed state of the toolbar button.
    /// </summary>
    public void Push()
    {
        FormsAssert.IsTrue(Button.Style == ToolBarButtonStyle.ToggleButton);
        Pushed = !Pushed;
    }

    /// <summary>
    /// Toggles the partially pushed state of the toolbar button.
    /// </summary>
    public void PartialPush()
    {
        FormsAssert.IsTrue(Button.Style == ToolBarButtonStyle.ToggleButton);
        PartialPushed = !PartialPushed;
    }

    #endregion
}
#endif