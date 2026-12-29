#region Copyright (c) 2027-2027 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2027-2027 Smurf.IV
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
using NUnit.WinForms.Exceptions;


namespace NUnit.WinForms.Test;

[TestFixture]
public class FormsAssertTest
{
    [Test]
    public void A010_AreEqualAcceptsEqualAndNullValues()
    {
        Assert.DoesNotThrow(() => FormsAssert.AreEqual(null, null, "null values"));
        Assert.DoesNotThrow(() => FormsAssert.AreEqual("same", new string("same".ToCharArray()), "matching values"));
    }

    [Test]
    public void A020_AreEqualThrowsWithTheProvidedErrorForUnequalValues()
    {
        var exception = Assert.Throws<FormsTestAssertionException>(() => FormsAssert.AreEqual(1, 2, "values differ"));

        Assert.That(exception!.Message, Is.EqualTo("should be equal 1 : 2 , values differ"));
    }

    [Test]
    public void A030_AreEqualThrowsWhenOnlyOneValueIsNull()
    {
        Assert.Throws<FormsTestAssertionException>(() => FormsAssert.AreEqual(null, "value", "null mismatch"));
        Assert.Throws<FormsTestAssertionException>(() => FormsAssert.AreEqual("value", null, "null mismatch"));
    }

    [Test]
    public void A040_IsTrueAcceptsTrueWithEitherOverload()
    {
        Assert.DoesNotThrow(() => FormsAssert.IsTrue(true));
        Assert.DoesNotThrow(() => FormsAssert.IsTrue(true, "custom error"));
    }

    [Test]
    public void A050_IsTrueThrowsWithTheDefaultOrProvidedError()
    {
        var defaultException = Assert.Throws<FormsTestAssertionException>(() => FormsAssert.IsTrue(false));
        var customException = Assert.Throws<FormsTestAssertionException>(() => FormsAssert.IsTrue(false, "custom error"));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(defaultException!.Message, Is.EqualTo("was not true."));
            Assert.That(customException!.Message, Is.EqualTo("custom error"));
        }
    }
}