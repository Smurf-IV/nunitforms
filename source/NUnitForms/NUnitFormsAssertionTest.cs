using NUnit.Framework;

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

namespace NUnit.WinForms;

#pragma warning disable CA1822 // These instance assertion helpers are part of the test-base API.

/// <summary>
/// One of three base classes for your NUnitForms tests.  This one can be
/// used by people who want "built-in" Assertion functionality and prefer
/// the older style "Assertion" syntax.
/// </summary>
[TestFixture]
public class NUnitFormsAssertionTest : NUnitFormTest
{
    /// <summary>
    /// Asserts that a condition is true. Returns without throwing an exception when inside a multiple assert block.
    /// </summary>
    /// <param name="condition">The evaluated condition</param>
    /// <param name="message">The message to display in case of failure</param>
    public void Assert(bool condition, string message)
    {
        Framework.Assert.IsTrue(condition, message);
    }

    /// <summary>
    /// Asserts that a condition is true. Returns without throwing an exception when inside a multiple assert block.
    /// </summary>
    /// <param name="condition">The evaluated condition</param>
    public void Assert(bool condition)
    {
        Framework.Assert.IsTrue(condition);
    }

    /// <summary>
    /// Asserts that two floating-point values are equal within a specified tolerance.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="delta">The allowed difference between the values.</param>
    public void AssertEquals(double expected, double actual, double delta)
    {
        Framework.Assert.AreEqual(expected, actual, delta);
    }

    /// <summary>
    /// Asserts that two floating-point values are equal within a specified tolerance.
    /// </summary>
    /// <param name="expected">The expected value</param>
    /// <param name="actual">The actual value</param>
    /// <param name="delta">The tolerance for the comparison</param>
    public void AssertEquals(float expected, float actual, float delta)
    {
        Framework.Assert.AreEqual(expected, actual, delta);
    }

    /// <summary>
    /// Asserts that two objects are equal.
    /// </summary>
    /// <param name="expected">The expected value</param>
    /// <param name="actual">The actual value</param>
    public void AssertEquals(object expected, object actual)
    {
        Framework.Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Asserts that two integers are equal.
    /// </summary>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    public void AssertEquals(int expected, int actual)
    {
        Framework.Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Asserts that two floating-point values are equal within a specified tolerance.
    /// </summary>
    /// <param name="message">The message to include if the assertion fails.</param>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    /// <param name="delta">The allowed difference between the values.</param>
    public void AssertEquals(string message, double expected, double actual, double delta)
    {
        Framework.Assert.AreEqual(expected, actual, delta, message);
    }

    /// <summary>
    /// Asserts that two floating-point values are equal within a specified tolerance.
    /// </summary>
    /// <param name="message">The message to include if the assertion fails.</param>
    /// <param name="expected">The expected value</param>
    /// <param name="actual">The actual value</param>
    /// <param name="delta">The tolerance for the comparison</param>
    public void AssertEquals(string message, float expected, float actual, float delta)
    {
        Framework.Assert.AreEqual(expected, actual, delta, message);
    }

    /// <summary>
    /// Asserts that two objects are equal.
    /// </summary>
    /// <param name="message">The message to include if the assertion fails.</param>
    /// <param name="expected">The expected value</param>
    /// <param name="actual">The actual value</param>
    public void AssertEquals(string message, object expected, object actual)
    {
        Framework.Assert.AreEqual(expected, actual, message);
    }

    /// <summary>
    /// Asserts that two integers are equal.
    /// </summary>
    /// <param name="message">The message to include if the assertion fails.</param>
    /// <param name="expected">The expected value.</param>
    /// <param name="actual">The actual value.</param>
    public void AssertEquals(string message, int expected, int actual)
    {
        Framework.Assert.AreEqual(expected, actual, message);
    }

    /// <summary>
    /// Asserts that the specified object is not null.
    /// </summary>
    /// <param name="anObject">The object to test.</param>
    public void AssertNotNull(object anObject)
    {
        Framework.Assert.IsNotNull(anObject);
    }

    /// <summary>
    /// Asserts that the specified object is not null.
    /// </summary>
    /// <param name="message">The message to include if the assertion fails.</param>
    /// <param name="anObject">The object to test.</param>
    public void AssertNotNull(string message, object anObject)
    {
        Framework.Assert.IsNotNull(anObject, message);
    }

    /// <summary>
    /// Asserts that two references point to the same object.
    /// </summary>
    /// <param name="expected">The expected reference.</param>
    /// <param name="actual">The actual reference.</param>
    public void AssertSame(object expected, object actual)
    {
        Framework.Assert.AreSame(expected, actual);
    }

    /// <summary>
    /// Asserts that two references point to the same object.
    /// </summary>
    /// <param name="message">The message to include if the assertion fails.</param>
    /// <param name="expected">The expected reference.</param>
    /// <param name="actual">The actual reference.</param>
    public void AssertSame(string message, object expected, object actual)
    {
        Framework.Assert.AreSame(expected, actual, message);
    }

    /// <summary>
    /// Raises an assertion failure.
    /// </summary>
    public void Fail()
    {
        Framework.Assert.Fail();
    }

    /// <summary>
    /// Fails an assertion with the specified message.
    /// </summary>
    public void Fail(string message)
    {
        Framework.Assert.Fail(message);
    }
}

#pragma warning restore CA1822