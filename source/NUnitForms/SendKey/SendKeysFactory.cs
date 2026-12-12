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
using NUnit.WinForms.Win32Interop;

namespace NUnit.WinForms.SendKey;

/// <summary>
/// Creates keyboard input senders using the configured parser and input implementation.
/// </summary>
public class SendKeysFactory : ISendKeysFactory
{
    private readonly ISendKeysParserFactory _parserFactory;
    private readonly ISendKeyboardInput _keyboardInput;

    /// <summary>
    /// Initializes a factory with the parser and keyboard input dependencies.
    /// </summary>
    /// <param name="parserFactory">Creates parsers for SendKeys-formatted sequences.</param>
    /// <param name="keyboardInput">Sends key events to a window.</param>
    public SendKeysFactory(ISendKeysParserFactory parserFactory, ISendKeyboardInput keyboardInput)
    {
        _parserFactory = parserFactory;
        _keyboardInput = keyboardInput;
    }

    /// <summary>
    /// Creates a keyboard input sender for the specified window.
    /// </summary>
    /// <param name="window">The handle of the window that will receive input.</param>
    /// <returns>A sender bound to <paramref name="window"/>.</returns>
    public ISendKeys Create(IntPtr window)
    {
        return new AlternateSendKeys(_keyboardInput, _parserFactory, window);
    }
}