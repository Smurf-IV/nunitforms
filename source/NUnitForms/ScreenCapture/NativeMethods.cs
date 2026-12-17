/*----------------------------------------------------------------------------------------

    A-Soft Ingenieurbüro

    Copyright © 1994 - 2007. All Rights reserved.
    Modernisation 2026-2026 Smurf.IV

    Related Copyrights :

            Microsoft .NET Windows Forms V2.0 library.
            Copyright (C) 2004...2006 Microsoft Corporation,
            All rights reserved.


    FILE		:	NativeMethods.cs

    PROJECT		:	A-Soft Library
    SUB			:	Standard Library

    SYSTEM		:	Windows-XP, (Windows 2000), C# (.NET 2.0, Visual Studio.NET 2005)

    AUTHOR		:	Joachim Holzhauer

    DESCRIPTION	:	Map some definitions from WIN32 native interface

    VERSION		:	1.0 - 2006.01.31

----------------------------------------------------------------------------------------*/

using System;
using System.Drawing;
using NUnit.WinForms.Util;

namespace NUnit.WinForms.ScreenCapture;

/// <summary>
/// Helper class which maps some WIN32 values
/// </summary>
internal static class NativeMethods
{
    /// <summary>
    /// Get a windows rectangle in a .NET structure
    /// </summary>
    /// <param name="hwnd">The window handle to look up</param>
    /// <returns>The rectangle</returns>
    internal static Rectangle GetWindowRect(IntPtr hwnd)
    {
        Win32.GetWindowRect(hwnd, out Win32.RECT rect);
        return rect.Rect;
    }
}