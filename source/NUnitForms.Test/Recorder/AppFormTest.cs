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
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

using NUnit.Framework;

using NUnitForms.Recorder;

namespace NUnit.WinForms.Test.Recorder;

[TestFixture]
[Category("Recorder")]
public class AppFormTest
{
    [Test]
    public void A010_LoadAssemblyPopulatesSelectorWithFormsAndOpensSelection()
    {
        using var app = new NonCreatingAppForm();

        app.LoadAssemblies(new[] { typeof(AppForm).Assembly.Location });

        var selector = app.Controls.Find("combo", true).OfType<ComboBox>().Single();
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selector.Items.Cast<Type>(), Does.Contain(typeof(AppForm)));
            Assert.That(selector.Items.Cast<Type>(), Does.Contain(typeof(NUnit.WinForms.ScreenCapture.MainForm)));
            Assert.That(selector.SelectedItem, Is.EqualTo(selector.Items[0]));
        }
    }

    [Test]
    public void A020_FileMenuExposesLoadOnEveryTargetFramework()
    {
        using var app = new AppForm();

        var fileMenu = app.Controls.OfType<MenuStrip>().Single().Items
            .OfType<ToolStripMenuItem>()
            .Single(item => item.Text == "File");

        Assert.That(fileMenu.DropDownItems.OfType<ToolStripMenuItem>().Select(item => item.Text),
            Does.Contain("Load"));
    }

    [Test]
    [Apartment(ApartmentState.STA)]
    public void A030_ShownPromptsToLoadAssembly()
    {
        using var app = new PromptingAppForm();

        app.Show();
        Application.DoEvents();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(app.LoadDialogShown, Is.True);
            Assert.That(app.LoadDialogFilter, Does.Contain("*.dll"));
        }
        Assert.That(app.LoadDialogFilter, Does.Contain("*.exe"));
    }

    [Test]
    public void A040_AppHostResolvesToAdjacentManagedAssembly()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string appHostPath = Path.Combine(directory, "Target.exe");
        string managedAssemblyPath = Path.Combine(directory, "Target.dll");

        try
        {
            File.WriteAllBytes(appHostPath, Array.Empty<byte>());
            File.WriteAllBytes(managedAssemblyPath, Array.Empty<byte>());

            Assert.That(AppForm.ResolveAssemblyPath(appHostPath), Is.EqualTo(managedAssemblyPath));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Test]
    [Apartment(ApartmentState.STA)]
    public void A050_SelectingFormWithMultipleConstructorsOpensIt()
    {
        using var app = new ObservingAppForm();
        var selector = app.Controls.Find("combo", true).OfType<ComboBox>().Single();
        selector.Items.Add(typeof(MultiConstructorForm));

        Assert.DoesNotThrow(() => selector.SelectedIndex = 0);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(app.OpenedForm, Is.TypeOf<MultiConstructorForm>());
            Assert.That(((MultiConstructorForm)app.OpenedForm!).UsedParameterlessConstructor, Is.True);
        }
    }

    private sealed class PromptingAppForm : AppForm
    {
        public bool LoadDialogShown { get; private set; }
        public string? LoadDialogFilter { get; private set; }

        protected override DialogResult ShowLoadDialog(OpenFileDialog dialog)
        {
            LoadDialogShown = true;
            LoadDialogFilter = dialog.Filter;
            return DialogResult.Cancel;
        }
    }

    private sealed class NonCreatingAppForm : AppForm
    {
        protected override Form CreateForm(Type selectedType) => new();
    }

    private sealed class ObservingAppForm : AppForm
    {
        public Form? OpenedForm { get; private set; }

        protected override Form CreateForm(Type selectedType)
        {
            OpenedForm = base.CreateForm(selectedType);
            return OpenedForm;
        }
    }

    private sealed class MultiConstructorForm : Form
    {
        public MultiConstructorForm()
        {
            UsedParameterlessConstructor = true;
        }

        public MultiConstructorForm(string value)
        {
            throw new InvalidOperationException(value);
        }

        public bool UsedParameterlessConstructor { get; }
    }
}
