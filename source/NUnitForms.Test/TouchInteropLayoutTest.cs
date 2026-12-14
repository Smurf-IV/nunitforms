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
using System;
using System.Reflection;
using System.Runtime.InteropServices;

using NUnit.Framework;


namespace NUnit.WinForms.Test;

[TestFixture]
public class TouchInteropLayoutTest
{
    [Test]
    public void A010_PointerStructuresMatchTheWindowsAbiForThisProcessArchitecture()
    {
        Assembly assembly = typeof(TouchController).Assembly;
        Type touchInfoType = assembly.GetType("NUnit.WinForms.Win32Interop.PointerTouchInfo", throwOnError: true)!;
        Type pointerInfoType = assembly.GetType("NUnit.WinForms.Win32Interop.PointerInfo", throwOnError: true)!;
        bool is64Bit = IntPtr.Size == 8;

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Marshal.SizeOf(pointerInfoType), Is.EqualTo(is64Bit ? 96 : 88));
            Assert.That(Marshal.SizeOf(touchInfoType), Is.EqualTo(is64Bit ? 144 : 136));
            Assert.That(Marshal.OffsetOf(pointerInfoType, "SourceDevice").ToInt32(), Is.EqualTo(16));
            Assert.That(Marshal.OffsetOf(pointerInfoType, "HwndTarget").ToInt32(), Is.EqualTo(is64Bit ? 24 : 20));
            Assert.That(Marshal.OffsetOf(pointerInfoType, "PixelLocation").ToInt32(), Is.EqualTo(is64Bit ? 32 : 24));
            Assert.That(Marshal.OffsetOf(pointerInfoType, "HimetricLocation").ToInt32(), Is.EqualTo(is64Bit ? 40 : 32));
            Assert.That(Marshal.OffsetOf(pointerInfoType, "PixelLocationRaw").ToInt32(), Is.EqualTo(is64Bit ? 48 : 40));
            Assert.That(Marshal.OffsetOf(pointerInfoType, "HimetricLocationRaw").ToInt32(), Is.EqualTo(is64Bit ? 56 : 48));
            Assert.That(Marshal.OffsetOf(pointerInfoType, "PerformanceCount").ToInt32(), Is.EqualTo(is64Bit ? 80 : 72));
            Assert.That(Marshal.OffsetOf(touchInfoType, "TouchMask").ToInt32(), Is.EqualTo(is64Bit ? 100 : 92));
            Assert.That(Marshal.OffsetOf(touchInfoType, "Contact").ToInt32(), Is.EqualTo(is64Bit ? 104 : 96));
            Assert.That(Marshal.OffsetOf(touchInfoType, "Orientation").ToInt32(), Is.EqualTo(is64Bit ? 136 : 128));
        }
    }
}