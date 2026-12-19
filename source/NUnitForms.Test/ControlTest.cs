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
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;

using NUnit.WinForms.Test.TestForms;
using NUnit.Framework;
using NUnit.WinForms.Testers;


namespace NUnit.WinForms.Test;

///<summary>
/// Basic tests for the <see cref="ControlTester"/> class.
///</summary>
[TestFixture]
public class ControlTest : NUnitFormTest
{
    private ControlTester label;

    [SetUp]
    public void SetUp()
    {
        new LabelTestForm().Show();
        label = new ControlTester("myLabel");
    }

    /// <summary>
    /// Verify that the given type has an int indexer.
    /// </summary>
    /// <param name="testerType">The <see cref="Type"/> to test.</param>
    private static bool HasIntIndexer(Type testerType)
    {
        PropertyInfo? propIndexer = testerType.GetProperty("Item", testerType);
        if (propIndexer != null)
        {
            ParameterInfo[] indexParams = propIndexer.GetIndexParameters();

            if (indexParams.Length == 1 && indexParams[0].ParameterType == typeof(int))
            {
                propIndexer.GetGetMethod().Invoke(
                    Activator.CreateInstance(testerType, "string"),
                    [0]);
                return true;
            }
        }
        return false;
    }

    private static void VerifyAllConstructors(string typeName, Type type, ConstructorInfo[] constructors)
    {
        var argString = false;
        var argStringString = false;
        var argStringForm = false;
        var argTesterInt = false;

        foreach (ConstructorInfo constructor in constructors)
        {
            ParameterInfo[] parameters = constructor.GetParameters();
            if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
            {
                argString = true;
                constructor.Invoke(["string"]);
            }
            else if (parameters.Length == 2 && parameters[0].ParameterType == typeof(string) && parameters[1].ParameterType == typeof(string))
            {
                argStringString = true;
                constructor.Invoke(["string", "string"]);
            }
            else if (parameters.Length == 2 && parameters[0].ParameterType == typeof(string) && typeof(Form).IsAssignableFrom(parameters[1].ParameterType))
            {
                argStringForm = true;
                constructor.Invoke(["string", new Form()]);
            }
            else if (parameters.Length == 2 && typeof(int) == parameters[1].ParameterType && parameters[0].ParameterType.IsAssignableFrom(type))
            {
                argTesterInt = true;
                var sample = Activator.CreateInstance(type, "string");
                constructor.Invoke([sample, 1]);
            }
        }
        Assert.IsTrue(argString, $"{typeName} missing constructor (string)");
        Assert.IsTrue(argStringString, $"{typeName} missing constructor (string, string)");
        Assert.IsTrue(argStringForm, $"{typeName} missing constructor (string, Form)");
        Assert.IsTrue(argTesterInt, $"{typeName} missing constructor ({typeName}, int)");
    }

    private static bool CheckMatches(ConstructorInfo constructor, params object[] args)
    {
        ParameterInfo[] parameters = constructor.GetParameters();

        if (parameters.Length != args.Length)
        {
            return false;
        }
        for (var i = 0; i < args.Length; i++)
        {
            if (parameters[i].ParameterType != args[i].GetType())
            {
                return false;
            }
        }

        constructor.Invoke(args); //test it

        return true;
    }

    ///<summary>
    /// Test finding a control with an invalid index.
    ///</summary>
    [Test]
    public void A010_BadIndex()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            ControlTester o = new ControlTester("s")[-1];
        });
    }

    [Test]
    public void A020_ControlClick()
    {
        Assert.AreEqual("myValue", label.Text);
    }

    ///<summary>
    /// Verifies that all control testers have the expected constructors.
    ///</summary>
    /// <remarks>
    /// <para>
    /// Control testers should usually be defined with the 4 standard constructors
    /// so that tests can be scripted propertly.
    /// </para>
    /// <para>
    /// Certain dialog tests have fewer constructors, and no check is made for
    /// </para>
    /// </remarks>
    [Test]
    public void A030_ControlTestersHaveFourConstructorsAndIndexer()
    {
        IList<Type> typesToSkip = [typeof(MessageBoxTester), typeof(FormTester), typeof(ModalFormTester), typeof(FileDialogTester), typeof(SaveFileDialogTester)];

        Type[] types = typeof(ControlTester).Assembly.GetTypes();
        foreach (Type type in types)
        {
            if (typeof(ControlTester).IsAssignableFrom(type))
            {
                // Skip tests for generic classes (for now.)
                if (type.IsGenericType || type.IsAbstract)
                {
                    continue;
                }

                // Explicitly skip tests for these types.
                if (typesToSkip.Contains(type))
                {
                    continue;
                }

                ConstructorInfo[] constructors = type.GetConstructors();

                // OpenFileDialogTester only has one construtor.
                if (type == typeof(OpenFileDialogTester))
                {
                    Assert.AreEqual(1, constructors.Length,
                        $"{type.Name}has incorrect constructor count.");
                    continue;
                }

                Assert.IsTrue(4 <= constructors.Length,
                    $"{type.Name}has incorrect constructor count.");

                VerifyAllConstructors(type.Name, type, constructors);
                Assert.IsTrue(HasIntIndexer(type),
                    $"Type {type.Name} does not have an int indexer.");
            }
        }
    }

    /// <summary>
    /// Verifies that all ToolStrip item testers have the expected constructors and indexer.
    /// </summary>
    [Test]
    public void A040_ToolStripItemTestersHaveConstructorsAndIndexer()
    {
        Type[] types = typeof(ControlTester).Assembly.GetTypes();
        foreach (Type type in types)
        {
            if (type.IsAbstract || type.IsGenericType || !type.IsClass)
            {
                continue;
            }

            Type? baseType = type.BaseType;
            var isToolStripItemTester = false;
            while (baseType != null)
            {
                if (baseType.IsGenericType && baseType.GetGenericTypeDefinition() == typeof(ToolStripItemTester<,>))
                {
                    isToolStripItemTester = true;
                    break;
                }
                baseType = baseType.BaseType;
            }

            if (isToolStripItemTester)
            {
                ConstructorInfo[] constructors = type.GetConstructors();
                Assert.IsTrue(4 <= constructors.Length, $"{type.Name} has incorrect constructor count.");
                VerifyAllConstructors(type.Name, type, constructors);
                Assert.IsTrue(HasIntIndexer(type), $"Type {type.Name} does not have an int indexer.");
            }
        }
    }

    [Test]
    public void A050_ControlText()
    {
        Assert.AreEqual("myValue", label.Text);
    }

    [Test]
    public void A060_Property()
    {
        Assert.AreEqual("myValue", label["Text"]);
        label["Text"] = "try to change it";
        Assert.AreEqual("try to change it", label["Text"]);
    }
}