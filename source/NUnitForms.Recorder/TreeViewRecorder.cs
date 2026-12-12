#region Copyright (c) 2003-2005, Luke T. Maxon : 2026-2026 Smurf.IV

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

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using NUnit.WinForms.Testers;
using NUnit.WinForms.Util;

namespace NUnitForms.Recorder;

/// <summary>
/// Records node selection changes from Windows Forms tree views.
/// </summary>
public class TreeViewRecorder : ControlRecorder
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TreeViewRecorder"/> class.
    /// </summary>
    public TreeViewRecorder(Listener listener) : base(listener)
    {
    }

    /// <inheritdoc />
    public override Type RecorderType => typeof (TreeView);

    /// <inheritdoc />
    public override Type TesterType => typeof (TreeViewTester);

    /// <summary>
    /// Records the path of the selected tree node.
    /// </summary>
    public void AfterSelect(object sender, TreeViewEventArgs e)
    {
        ThrowHelper.ThrowIfNull(sender);
        ThrowHelper.ThrowIfNull(e);
        TreeNode? node = e.Node;
        var list = new List<object>();
        while (node?.Parent != null)
        {
            list.Add(node.Parent.Nodes.IndexOf(node));
            node = node.Parent;
        }
        list.Add(((TreeView) sender).Nodes.IndexOf(node));
        list.Reverse();

        Listener.FireEvent(TesterType, sender, new EventAction("SelectNode", [.. list]));
    }
}