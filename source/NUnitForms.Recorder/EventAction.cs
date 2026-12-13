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
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Text;

using Microsoft.CSharp;

using NUnit.WinForms.Util;


namespace NUnitForms.Recorder;

///<summary>
/// Recordable action for an Event.
///</summary>
public class EventAction : Action
{
    private string comment;
    private object[] _args;

    ///<summary>
    /// Constructs a new EventAction.
    ///</summary>
    public EventAction(string methodName, params object[] args)
    {
        ThrowHelper.ThrowIfNull(args);
        MethodName = methodName;

        if (args.Length > 0 && args[0] is Array)
        {
            _args = (object[])args[0];
        }
        else
        {
            _args = args;
        }

        comment = string.Empty;
    }

    /// <summary>
    /// Gets the name of the recorded method.
    /// </summary>
    public string MethodName { get; }

    /// <summary>
    /// Gets the arguments supplied to the recorded method.
    /// </summary>
    public IReadOnlyList<object> Args => _args;

    /// <summary>
    /// Gets or sets the comment appended to the generated action.
    /// </summary>
    public string Comment
    {
        set => comment = $" //{value}";
    }

    private static string NoSpace(string name)
        => name.Replace(" ", string.Empty);

    /// <summary>
    /// Returns the action as generated test code.
    /// </summary>
    public override string ToString()
    {
        return $"{NoSpace(Definition.VarName)}.{MethodName}({GetArgsString()});{comment}";
    }

    private string GetArgsString()
    {
        if(_args.Length <= 0)
        {
            return string.Empty;
        }
        using var provider = new CSharpCodeProvider();
        var sb = new StringBuilder(FormatArgument(_args[0], provider));
        for (var i = 1; i < _args.Length; i++)
        {
            sb.Append(", ").Append(FormatArgument(_args[i], provider));
        }
        return sb.ToString();
    }

    private static string FormatArgument(object arg, CSharpCodeProvider provider)
    {
        using var sw = new StringWriter();
        provider.GenerateCodeFromExpression(new CodePrimitiveExpression(arg), sw, null);
        return sw.ToString();
    }
}