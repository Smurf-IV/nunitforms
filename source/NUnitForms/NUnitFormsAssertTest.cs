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

using NUnit.Framework;

namespace NUnit.WinForms;

#pragma warning disable CA1822 // These instance assertion helpers are part of the test-base API.

/// <summary>
/// One of three base classes for your NUnitForms tests.  This one can be
/// used by people who want "built-in" Assert functionality and prefer
/// the newer style "Assert" syntax.
/// </summary>
[TestFixture]
public class NUnitFormsAssertTest : NUnitFormTest
{
    /// <summary>
    /// Asserts that two floating-point values are equal within a specified tolerance.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="delta">The allowed difference between the values.</param>
    public void AreEqual(double expected, double actual, double delta)
    {
        Assert.AreEqual(expected, actual, delta);
    }

    /// <summary>
    /// Asserts that two floating-point values are equal within a specified tolerance.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="delta">The allowed difference between the values.</param>
    public void AreEqual(float expected, float actual, float delta)
    {
        Assert.AreEqual(expected, actual, delta);
    }

    /// <summary>
    /// Asserts that two values are equal.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    public void AreEqual(object expected, object actual)
    {
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Asserts that two integers are equal.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    public void AreEqual(int expected, int actual)
    {
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Asserts that two decimal values are equal.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    public void AreEqual(decimal expected, decimal actual)
    {
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Asserts that two floating-point values are equal within a specified tolerance.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="delta">The allowed difference between the values.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void AreEqual(double expected, double actual, double delta, string message)
    {
        Assert.AreEqual(expected, actual, delta, message);
    }

    /// <summary>
    /// Asserts that two floating-point values are equal within a specified tolerance.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="delta">The allowed difference between the values.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void AreEqual(float expected, float actual, float delta, string message)
    {
        Assert.AreEqual(expected, actual, delta, message);
    }

    /// <summary>
    /// Asserts that two values are equal.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void AreEqual(object expected, object actual, string message)
    {
        Assert.AreEqual(expected, actual, message);
    }

    /// <summary>
    /// Asserts that two integers are equal.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void AreEqual(int expected, int actual, string message)
    {
        Assert.AreEqual(expected, actual, message);
    }

    /// <summary>
    /// Asserts that two decimal values are equal.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void AreEqual(decimal expected, decimal actual, string message)
    {
        Assert.AreEqual(expected, actual, message);
    }

    /// <summary>
    /// Asserts that two references point to the same object.
    /// </summary>
    /// <param name="expected">The expected reference.</param>
    /// <param name="actual">The actual reference.</param>
    public void AreSame(object expected, object actual)
    {
        Assert.AreSame(expected, actual);
    }

    /// <summary>
    /// Asserts that two references point to the same object.
    /// </summary>
    /// <param name="expected">The expected reference.</param>
    /// <param name="actual">The actual reference.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void AreSame(object expected, object actual, string message)
    {
        Assert.AreSame(expected, actual, message);
    }

    /// <summary>
    /// Fails the current assertion.
    /// </summary>
    public void Fail()
    {
        Assert.Fail();
    }

    /// <summary>
    /// Fails the current assertion with the specified message.
    /// </summary>
    /// <param name="message">The message to include with the failure.</param>
    public void Fail(string message)
    {
        Assert.Fail(message);
    }

    /// <summary>
    /// Asserts that a condition is true.
    /// </summary>
    /// <param name="condition">The condition to test.</param>
    public void IsTrue(bool condition)
    {
        Assert.IsTrue(condition);
    }

    /// <summary>
    /// Asserts that a condition is true.
    /// </summary>
    /// <param name="condition">The condition to test.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void IsTrue(bool condition, string message)
    {
        Assert.IsTrue(condition, message);
    }

    /// <summary>
    /// Asserts that a condition is false.
    /// </summary>
    /// <param name="condition">The condition to test.</param>
    public void IsFalse(bool condition)
    {
        Assert.IsFalse(condition);
    }

    /// <summary>
    /// Asserts that a condition is false.
    /// </summary>
    /// <param name="condition">The condition to test.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void IsFalse(bool condition, string message)
    {
        Assert.IsFalse(condition, message);
    }

    /// <summary>
    /// Asserts that the specified value is null.
    /// </summary>
    /// <param name="anObject">The value to test.</param>
    public void IsNull(object anObject)
    {
        Assert.IsNull(anObject);
    }

    /// <summary>
    /// Asserts that the specified value is null.
    /// </summary>
    /// <param name="anObject">The value to test.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void IsNull(object anObject, string message)
    {
        Assert.IsNull(anObject, message);
    }

    /// <summary>
    /// Asserts that the specified value is not null.
    /// </summary>
    /// <param name="anObject">The value to test.</param>
    public void IsNotNull(object anObject)
    {
        Assert.IsNotNull(anObject);
    }

    /// <summary>
    /// Asserts that the specified value is not null.
    /// </summary>
    /// <param name="anObject">The value to test.</param>
    /// <param name="message">The message to include if the assertion fails.</param>
    public void IsNotNull(object anObject, string message)
    {
        Assert.IsNotNull(anObject, message);
    }
}

#pragma warning restore CA1822