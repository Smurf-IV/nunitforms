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

namespace NUnit.WinForms;
//values from winuser.h

#pragma warning disable CA1707  // Use of underscores in names
#pragma warning disable CA1720  // Unused identifiers
#pragma warning disable CS1591  // Missing XML comment for publicly visible type or member
// ReSharper disable InconsistentNaming

/// <summary>
/// Constant values for use with KeyboardController.
/// </summary>
public static class Key
{
    public const string A = "a";
    public const string ACCEPT = "{ACCEPT}";
    public const string ADD = "{ADD}";
    public const string APPS = "{APPS}";
    public const string B = "b";
    public const string BACK = "{BKSP}";
    public const string BROWSER_BACK = "{BROWSER_BACK}";
    public const string BROWSER_FAVORITES = "{BROWSER_FAVORITES}";
    public const string BROWSER_FORWARD = "{BROWSER_FORWARD}";
    public const string BROWSER_HOME = "{BROWSER_HOME}";
    public const string BROWSER_REFRESH = "{BROWSER_REFRESH}";
    public const string BROWSER_SEARCH = "{BROWSER_SEARCH}";
    public const string BROWSER_STOP = "{BROWSER_STOP}";
    public const string C = "c";
    public const string CAPITAL = "{CAPSLOCK}";

    public const string CLEAR = "{CLEAR}";

    public const string CONTROL = "^";

    public const string CONVERT = "{CONVERT}";
    public const string D = "d";
    public const string DECIMAL = "{DECIMAL}";

    public const string DELETE = "{DEL}";

    public const string DIGIT_0 = "0";

    public const string DIGIT_1 = "1";

    public const string DIGIT_2 = "2";

    public const string DIGIT_3 = "3";

    public const string DIGIT_4 = "4";

    public const string DIGIT_5 = "5";

    public const string DIGIT_6 = "6";

    public const string DIGIT_7 = "7";

    public const string DIGIT_8 = "8";

    public const string DIGIT_9 = "9";
    public const string DIVIDE = "{DIVIDE}";
    public const string DOWN = "{DOWN}";

    public const string E = "e";
    public const string END = "{END}";
    public const string ESCAPE = "{ESC}";
    public const string EXECUTE = "{EXECUTE}";

    public const string F = "f";
    public const string F1 = "{F1}";
    public const string F10 = "{F10}";

    public const string F11 = "{F11}";

    public const string F12 = "{F12}";

    public const string F13 = "{F13}";

    public const string F14 = "{F14}";

    public const string F15 = "{F15}";

    public const string F16 = "{F16}";

    public const string F17 = "{F17}";

    public const string F18 = "{F18}";

    public const string F19 = "{F19}";
    public const string F2 = "{F2}";
    public const string F20 = "{F20}";

    public const string F21 = "{F21}";

    public const string F22 = "{F22}";

    public const string F23 = "{F23}";

    public const string F24 = "{F24}";
    public const string F3 = "{F3}";

    public const string F4 = "{F4}";

    public const string F5 = "{F5}";

    public const string F6 = "{F6}";

    public const string F7 = "{F7}";

    public const string F8 = "{F8}";

    public const string F9 = "{F9}";
    public const string FINAL = "{FINAL}";

    public const string G = "g";

    public const string H = "h";
    public const string HANGEUL = "{HANGEUL}";

    public const string HANGUL = "{HANGUL}";
    public const string HANJA = "{HANJA}";
    public const string HELP = "{HELP}";
    public const string HOME = "{HOME}";

    public const string I = "i";
    public const string INSERT = "{INS}";

    public const string J = "j";
    public const string JUNJA = "{JUNJA}";

    public const string K = "k";
    public const string KANA = "{KANA}";
    public const string KANJI = "{KANJI}";

    public const string L = "l";
    public const string LAUNCH_APP1 = "{LAUNCH_APP1}";

    public const string LAUNCH_APP2 = "{LAUNCH_APP2}";
    public const string LAUNCH_MAIL = "{LAUNCH_MAIL}";

    public const string LAUNCH_MEDIA_SELECT = "{LAUNCH_MEDIA_SELECT}";
    public const string LEFT = "{LEFT}";
    public const string LWIN = "{LWIN}";

    public const string M = "m";
    public const string MEDIA_NEXT_TRACK = "{MEDIA_NEXT_TRACK}";
    public const string MEDIA_PLAY_PAUSE = "{MEDIA_PLAY_PAUSE}";
    public const string MEDIA_PREV_TRACK = "{MEDIA_PREV_TRACK}";

    public const string MEDIA_STOP = "{MEDIA_STOP}";
    public const string MENU = "{MENU}";
    public const string MODECHANGE = "{MODECHANGE}";
    public const string MULTIPLY = "{MULTIPLY}";

    public const string N = "n";
    public const string NEXT = "{NEXT}";
    public const string NONCONVERT = "{NONCONVERT}";
    public const string NUMLOCK = "{NUMLOCK}";

    public const string NUMPAD0 = "NUMPAD0";

    public const string NUMPAD1 = "NUMPAD1";

    public const string NUMPAD2 = "NUMPAD2";

    public const string NUMPAD3 = "NUMPAD3";

    public const string NUMPAD4 = "NUMPAD4";

    public const string NUMPAD5 = "NUMPAD5";

    public const string NUMPAD6 = "NUMPAD6";

    public const string NUMPAD7 = "NUMPAD7";

    public const string NUMPAD8 = "NUMPAD8";

    public const string NUMPAD9 = "NUMPAD9";
    public const string O = "o";
    public const string OEM_BACKSLASH = "\\";
    public const string OEM_CLOSE_BRACKETS = "{]}";
    public const string OEM_COMMA = ",";
    public const string OEM_OPEN_BRACKETS = "{[}";
    public const string OEM_PERIOD = ".";
    public const string OEM_PIPE = "|";
    public const string OEM_QUESTION = "?";
    public const string OEM_QUOTES = "'";
    public const string OEM_SEMICOLON = ";";
    public const string OEM_TILDE = "{~}";
    public const string P = "p";
    public const string PAGE_DOWN = "{PGDN}";
    public const string PAGE_UP = "{PGUP}";
    public const string PAUSE = "{PAUSE}";
    public const string PRIOR = "{PRIOR}";
    public const string Q = "q";

    public const string R = "r";
    public const string RETURN = "{ENTER}";
    public const string RIGHT = "{RIGHT}";
    public const string RWIN = "{RWIN}";
    public const string S = "s";

    public const string SCROLL = "{SCROLL}";

    public const string SCROLL_LOCK = "{SCROLLLOCK}";
    public const string SELECT = "{SELECT}";
    public const string SEPARATOR = "{SEPARATOR}";
    public const string SHIFT = "+(";

    public const string SHIFT_RELEASE = ")";
    public const string SLEEP = "{SLEEP}";
    public const string SNAPSHOT = "{SNAPSHOT}";
    public const string SPACE = " ";
    public const string SUBTRACT = "{SUBTRACT}";
    public const string T = "t";
    public const string TAB = "{TAB}";
    public const string U = "u";
    public const string UP = "{UP}";
    public const string V = "v";

    public const string VOLUME_DOWN = "{VOLUME_DOWN}";
    public const string VOLUME_MUTE = "{VOLUME_MUTE}";

    public const string VOLUME_UP = "{VOLUME_UP}";
    public const string W = "w";

    public const string X = "x";

    public const string Y = "y";

    public const string Z = "z";
}