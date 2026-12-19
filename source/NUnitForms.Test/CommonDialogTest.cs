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
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using NUnit.Framework;
using NUnit.WinForms.Util;

namespace NUnit.WinForms.Test;

[TestFixture]
[Apartment(ApartmentState.STA)]
public class CommonDialogTest : NUnitFormTest
{
    private static readonly Type[] DialogTypes =
    [
        typeof(ColorDialog),
        typeof(FontDialog),
        typeof(FolderBrowserDialog),
        typeof(OpenFileDialog),
        typeof(PageSetupDialog),
        typeof(PrintDialog),
        typeof(SaveFileDialog)
    ];

    private static readonly Type[] DialogsHandledHere =
    [
        typeof(ColorDialog),
        typeof(FontDialog),
        typeof(FolderBrowserDialog),
        typeof(PageSetupDialog),
        typeof(PrintDialog)
    ];

    public static IEnumerable<TestCaseData> CommonDialogPropertyCases()
    {
        foreach (Type dialogType in DialogTypes)
        {
            yield return new TestCaseData(dialogType).SetName($"{dialogType.Name}_WritablePropertiesCanBeSet");
        }
    }

    public static IEnumerable<TestCaseData> CommonDialogHandlerCases()
    {
        foreach (Type dialogType in DialogsHandledHere)
        {
            yield return new TestCaseData(dialogType).SetName($"{dialogType.Name}_CanBeClosedByDialogBoxHandler");
        }
    }

    [Test]
    public void A010_EveryConcreteCommonDialogTypeIsCovered()
    {
        Type[] actualTypes = typeof(CommonDialog).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && typeof(CommonDialog).IsAssignableFrom(type))
            .ToArray();

        Assert.That(actualTypes, Is.EquivalentTo(DialogTypes));
    }

    [Test]
    [TestCaseSource(nameof(CommonDialogPropertyCases))]
    public void A020_AllPublicDialogPropertiesCanBeSet(Type dialogType)
    {
        var dialog = (CommonDialog)(Activator.CreateInstance(dialogType)
                                    ?? throw new InvalidOperationException($"Could not create {dialogType.Name}."));
        var valuesToDispose = new List<IDisposable>();

        try
        {
            PropertyInfo[] properties = dialogType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(property => property.SetMethod is { IsPublic: true }
                                   && property.GetIndexParameters().Length == 0
                                   && property.Name != nameof(Component.Site))
                .ToArray();

            Assert.That(properties, Is.Not.Empty, $"No writable properties were found for {dialogType.Name}.");

            foreach (PropertyInfo property in properties)
            {
                object value = CreatePropertyValue(property);
                if (value is IDisposable disposable)
                {
                    valuesToDispose.Add(disposable);
                }

                property.SetValue(dialog, value);
                Assert.That(property.GetValue(dialog), Is.EqualTo(value), $"{dialogType.Name}.{property.Name}");
            }
        }
        finally
        {
            dialog.Dispose();
            foreach (IDisposable value in valuesToDispose)
            {
                value.Dispose();
            }
        }
    }

    [Test]
    [TestCaseSource(nameof(CommonDialogHandlerCases))]
    public void A030_DialogBoxHandlerCanCloseCommonDialogs(Type dialogType)
    {
        var dialog = (CommonDialog)(Activator.CreateInstance(dialogType)
                                    ?? throw new InvalidOperationException($"Could not create {dialogType.Name}."));
        var handlerWasCalled = false;
        var closeMessageWasPosted = false;

        DialogBoxHandler = (_, hWnd) =>
        {
            handlerWasCalled = true;
            closeMessageWasPosted = Win32.PostMessage(hWnd, (uint)Win32.WindowMessages.WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
        };

        if (dialog is PageSetupDialog pageSetupDialog)
        {
            pageSetupDialog.PageSettings = new PageSettings();
            pageSetupDialog.PrinterSettings = new PrinterSettings();
        }

        using (dialog)
        {
            DialogResult result = dialog.ShowDialog();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(handlerWasCalled, Is.True);
                Assert.That(closeMessageWasPosted, Is.True);
                Assert.That(result, Is.EqualTo(DialogResult.Cancel));
            }
        }
    }

    private static object CreatePropertyValue(PropertyInfo property)
    {
        Type propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

        if (propertyType == typeof(string))
        {
            return property.Name switch
            {
                "Filter" => "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                "InitialDirectory" => Environment.CurrentDirectory,
                "DefaultExt" => "txt",
                "FileName" => "NUnitFormsTest.txt",
                _ => $"NUnitForms {property.Name}"
            };
        }

        if (propertyType == typeof(bool))
        {
            return true;
        }

        if (propertyType == typeof(int))
        {
            return property.Name switch
            {
                "FilterIndex" => 2,
                "MinSize" => 8,
                "MaxSize" => 36,
                _ => 17
            };
        }

        if (propertyType.IsEnum)
        {
            Array values = Enum.GetValues(propertyType);
            return values.GetValue(values.Length - 1)!;
        }

        if (propertyType == typeof(Color))
        {
            return Color.FromArgb(255, 17, 34, 51);
        }

        if (propertyType == typeof(Font))
        {
            return new Font("Arial", 11.0f);
        }

        if (propertyType == typeof(int[]))
        {
            return Enumerable.Range(0, 16).Select(index => Color.FromArgb(255, index, index + 1, index + 2).ToArgb()).ToArray();
        }

        if (propertyType == typeof(Guid))
        {
            return Guid.NewGuid();
        }

        if (propertyType == typeof(PrintDocument))
        {
            return new PrintDocument();
        }

        if (propertyType == typeof(PrinterSettings))
        {
            return new PrinterSettings();
        }

        if (propertyType == typeof(PageSettings))
        {
            return new PageSettings();
        }

        if (propertyType == typeof(Margins))
        {
            return new Margins(10, 20, 30, 40);
        }

        if (propertyType == typeof(object))
        {
            return new object();
        }

        if (propertyType.IsValueType)
        {
            return Activator.CreateInstance(propertyType)!;
        }

        throw new AssertionException(
            $"Add a sample value for the writable property {property.DeclaringType?.Name}.{property.Name} ({propertyType.FullName}).");
    }
}