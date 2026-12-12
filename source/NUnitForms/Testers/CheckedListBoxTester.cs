#region Copyright (c) 2003-2005, Luke T. Maxon : (Contributed by Ian Cooper) :2026-2026 Smurf.IV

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


using System.Collections;
using System.Windows.Forms;
using NUnit.WinForms.Util;

namespace NUnit.WinForms.Testers;

/// <summary>
/// A ControlTester for testing CheckedListBoxes.  
/// </summary>
public class CheckedListBoxTester : ControlTester<CheckedListBox, CheckedListBoxTester>
{
    /// <summary>
    /// Initializes a tester that locates a checked list box on the current form.
    /// </summary>
    public CheckedListBoxTester()
    {
    }

    /// <summary>
    /// Initializes a tester for a named checked list box on the specified form.
    /// </summary>
    /// <param name="name">The name of the checked list box.</param>
    /// <param name="form">The form containing the checked list box.</param>
    public CheckedListBoxTester(string name, Form form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a tester for a named checked list box on a form identified by name.
    /// </summary>
    /// <param name="name">The name of the checked list box.</param>
    /// <param name="formName">The name of the form containing the checked list box.</param>
    public CheckedListBoxTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a tester for a named checked list box on the current form.
    /// </summary>
    /// <param name="name">The name of the checked list box.</param>
    public CheckedListBoxTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a tester for a checked list box at the specified index in another tester's context.
    /// </summary>
    /// <param name="tester">The tester providing the form and checked list box name.</param>
    /// <param name="index">The zero-based index of the checked list box.</param>
    public CheckedListBoxTester(CheckedListBoxTester tester, int index)
        : base((ControlTester<CheckedListBox, CheckedListBoxTester>)tester, index)
    {
    }

    /// <summary>
    /// Provides access to the list of items
    /// </summary>
    /// <returns>A CheckedListBox.ObjectCollection of all the items in the list</returns>
    public CheckedListBox.ObjectCollection Items => Properties.Items;

    /// <summary>
    /// Provides access to the list of checked items
    /// </summary>
    public CheckedListBox.CheckedItemCollection CheckedItems => Properties.CheckedItems;

    /// <summary>
    /// Checks the row that matches item in the list
    /// </summary>
    /// <param name="item">The list item to check</param>
    public void CheckItem(string item)
    {
        SetItemChecked(FindListItem(item), true);
    }

    /// <summary>
    /// Check a range of items
    /// </summary>
    /// <param name="items"></param>
    public void CheckItems(string[] items)
    {
        ThrowHelper.ThrowIfNull(items);
        foreach (string item in items)
        {
            CheckItem(item);
        }
    }

    /// <summary>
    /// Check a specific item in a list.
    /// </summary>
    /// <param name="index">The index of the item to check</param>
    /// <param name="selected">True to select the item, false to unselect it.</param>
    public void SetItemChecked(int index, bool selected)
    {
        Properties.SetItemChecked(index, selected);
    }

    /// <summary>
    /// Clears the row that matches item in the list
    /// </summary>
    /// <param name="item">The list item to check</param>
    public void ClearItem(string item)
    {
        SetItemChecked(FindListItem(item), false);
    }

    ///<summary>
    /// Check items matching those in the given list.
    ///</summary>
    ///<param name="matchList">The list of items to check.</param>
    public void CheckSelectedItems(ArrayList matchList)
    {
        ThrowHelper.ThrowIfNull(matchList);
        foreach (object item in CheckedItems)
        {
            FormsAssert.IsTrue(matchList.Contains(item));
        }
    }

    private int FindListItem(string item)
    {
        int index = Properties.FindStringExact(item);

        if (index == -1)
        {
            ThrowHelper.ThrowArgumentException($"{item} not in list", nameof(item));
        }

        return index;
    }
}