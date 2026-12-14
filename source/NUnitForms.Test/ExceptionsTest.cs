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
using NUnit.Framework;
using NUnit.WinForms.Exceptions;


namespace NUnit.WinForms.Test;

[TestFixture]
public class ExceptionsTest
{
    [Test]
    public void A010_AmbiguousNameExceptionTest()
    {
        var ex = new AmbiguousNameException("Multiple controls found");
        Assert.AreEqual("Multiple controls found", ex.Message);
    }

    [Test]
    public void A020_ControlNotEnabledExceptionTest()
    {
        var ex = new ControlNotEnabledException("Control disabled");
        Assert.AreEqual("Control disabled", ex.Message);
    }

    [Test]
    public void A030_ControlNotVisibleExceptionTest()
    {
        var ex = new ControlNotVisibleException("Control invisible");
        Assert.AreEqual("Control invisible", ex.Message);
    }

    [Test]
    public void A040_FormsTestAssertionExceptionTest()
    {
        var inner = new InvalidOperationException("Inner error");
        var ex = new FormsTestAssertionException("Assertion failed", inner);
        Assert.AreEqual("Assertion failed", ex.Message);
        Assert.AreSame(inner, ex.InnerException);
    }

    [Test]
    public void A050_KeyboardSequenceExceptionTest()
    {
        var ex = new KeyboardSequenceException();
        Assert.IsNotNull(ex);
    }

    [Test]
    public void A060_NoSuchControlExceptionTest()
    {
        var ex = new NoSuchControlException("Control not found");
        Assert.AreEqual("Control not found", ex.Message);
    }

    [Test]
    public void A070_StandardExceptionConstructorsAreAvailableAndPreserveInnerException()
    {
        AssertStandardConstructors(
            new AmbiguousNameException(),
            message => new AmbiguousNameException(message),
            (message, innerException) => new AmbiguousNameException(message, innerException));
        AssertStandardConstructors(
            new ControlNotEnabledException(),
            message => new ControlNotEnabledException(message),
            (message, innerException) => new ControlNotEnabledException(message, innerException));
        AssertStandardConstructors(
            new ControlNotVisibleException(),
            message => new ControlNotVisibleException(message),
            (message, innerException) => new ControlNotVisibleException(message, innerException));
        AssertStandardConstructors(
            new FormsTestAssertionException(),
            message => new FormsTestAssertionException(message),
            (message, innerException) => new FormsTestAssertionException(message, innerException));
        AssertStandardConstructors(
            new KeyboardSequenceException(),
            message => new KeyboardSequenceException(message),
            (message, innerException) => new KeyboardSequenceException(message, innerException));
        AssertStandardConstructors(
            new NoSuchControlException(),
            message => new NoSuchControlException(message),
            (message, innerException) => new NoSuchControlException(message, innerException));
    }

    private static void AssertStandardConstructors<TException>(
        TException defaultException,
        Func<string, TException> messageConstructor,
        Func<string, Exception, TException> messageAndInnerExceptionConstructor)
        where TException : Exception
    {
        Assert.IsNotNull(defaultException);

        const string message = "Outer error";
        var exceptionWithMessage = messageConstructor(message);
        Assert.AreEqual(message, exceptionWithMessage.Message);

        var innerException = new InvalidOperationException("Inner error");
        var exceptionWithInnerException = messageAndInnerExceptionConstructor(message, innerException);
        Assert.AreEqual(message, exceptionWithInnerException.Message);
        Assert.AreSame(innerException, exceptionWithInnerException.InnerException);
    }
}
