#region Copyright (c) 2026-2026 Smurf.IV

/********************************************************************************************************************
'
' Modernisation 2026-2026 Smurf.IV
' All rights reserved.
'
' Redistribution and use in source and binary forms, with or without modification, are permitted provided
' that the following conditions are met:
'
' * Redistributions of source code must retain the above copyright notice, this list of conditions and the
'   following disclaimer.
'
' * Redistributions in binary form must reproduce the above copyright notice, this list of conditions and
'   the following disclaimer in the documentation and/or other materials provided with the distribution.
'
' * Neither the name of the author nor the names of its contributors may be used to endorse or
'   promote products derived from this software without specific prior written permission.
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
using System.ComponentModel;

using NUnit.Framework;


namespace NUnit.WinForms.Test;

[TestFixture]
public class DesktopTest
{
    [Test]
    public void A005_CreateDesktopFailureThrowsWin32ExceptionWithNativeError()
    {
        var createCalls = 0;
        var getLastErrorCalls = 0;

        Win32Exception exception = Assert.Throws<Win32Exception>(() => Desktop.CreateDesktopHandle(
            () =>
            {
                createCalls++;
                return IntPtr.Zero;
            },
            () =>
            {
                getLastErrorCalls++;
                return 8;
            }))!;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(exception.NativeErrorCode, Is.EqualTo(8));
            Assert.That(createCalls, Is.EqualTo(1));
            Assert.That(getLastErrorCalls, Is.EqualTo(1));
        }
    }

    [TestCase(true)]
    [TestCase(false)]
    public void A010_RestoringDesktopSwitchesToRealDesktopBeforeClosingTestDesktop(bool shouldDisplayDesktop)
    {
        var realDesktopHandle = new IntPtr(1);
        var testDesktopHandle = new IntPtr(2);
        var calls = new List<string>();

        Desktop.RestoreDesktop(
            realDesktopHandle,
            testDesktopHandle,
            shouldDisplayDesktop,
            handle => calls.Add($"SetThreadDesktop:{handle}"),
            handle => calls.Add($"SwitchDesktop:{handle}"),
            handle => calls.Add($"CloseDesktop:{handle}"));

        var expectedCalls = shouldDisplayDesktop
            ? new[] { "SetThreadDesktop:1", "SwitchDesktop:1", "CloseDesktop:2" }
            : new[] { "SetThreadDesktop:1", "CloseDesktop:2" };
        Assert.That(calls, Is.EqualTo(expectedCalls));
    }
}
