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
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

using NUnit.WinForms.ScreenCapture;


namespace NUnitForms.Recorder;

/// <summary>
/// The main form for the Recorder application.
/// </summary>
public partial class AppForm : Form
{
    private readonly HashSet<Assembly> loadedAssemblies = [];
    private EventHandler? handler;
    private Form? form;
    private TestWriter? writer;

    ///<summary>
    /// Constructs a new <see cref="AppForm"/>.
    ///</summary>
    public AppForm()
    {
        InitializeComponent();
    }

    private void Load_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            InitialDirectory = Environment.CurrentDirectory,
            Filter = "Dll files (*.dll)|*.dll|Exe files (*.exe)|*.exe|All files (*.*)|*.*",
            FilterIndex = 1,
            Multiselect = true,
            ReadOnlyChecked = true,
            RestoreDirectory = true
        };

        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                LoadAssemblies(ofd.FileNames);
            }
            catch (Exception exception) when (exception is IOException or BadImageFormatException)
            {
                MessageBox.Show(this, exception.Message, "Unable to load assembly", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal void LoadAssemblies(IEnumerable<string> fileNames)
    {
        if (fileNames == null)
        {
            throw new ArgumentNullException(nameof(fileNames));
        }

        foreach (string fileName in fileNames)
        {
            loadedAssemblies.Add(Assembly.LoadFrom(fileName));
        }

        Type[] formTypes = loadedAssemblies
            .SelectMany(GetLoadableTypes)
            .Where(type => type.IsClass
                && !type.IsAbstract
                && type != typeof(Form)
                && typeof(Form).IsAssignableFrom(type)
                && type.FullName != null
                && !type.FullName.StartsWith("System.", StringComparison.Ordinal))
            .Distinct()
            .OrderBy(type => type.FullName, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        combo.SelectedIndexChanged -= combo_SelectedIndexChanged;
        combo.BeginUpdate();
        try
        {
            combo.Items.Clear();
            combo.Items.AddRange(formTypes);
        }
        finally
        {
            combo.EndUpdate();
            combo.SelectedIndexChanged += combo_SelectedIndexChanged;
        }

        if (combo.Items.Count == 0)
        {
            CloseSelectedForm();
            textBox.Clear();
            return;
        }

        combo.SelectedIndex = 0;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            return exception.Types.OfType<Type>();
        }
    }

    /// <summary>
    /// Updates the displayed test text when the recorded test changes.
    /// </summary>
    public void UpdateTests(object? sender, EventArgs args)
    {
        if (writer == null)
        {
            return;
        }

        textBox.Text = writer.Test;
        textBox.Select(textBox.TextLength, 0);
        textBox.ScrollToCaret();
    }

    private void combo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (combo.SelectedItem is not Type selectedType)
        {
            CloseSelectedForm();
            textBox.Clear();
            return;
        }

        Form selectedForm = new FormFactory().New(selectedType);
        CloseSelectedForm();
        form = selectedForm;
        textBox.Clear();
        button1.Enabled = true;
        form.Show(this);

        writer = new TestWriter(form);
        handler ??= UpdateTests;
        writer.TestChanged += handler;
    }

    private void CloseSelectedForm()
    {
        if (writer != null && handler != null)
        {
            writer.TestChanged -= handler;
        }

        if (form != null)
        {
            if (!form.IsDisposed)
            {
                form.Close();
            }

            form.Dispose();
            form = null;
        }

        writer = null;
        button1.Enabled = false;
        pictureBox1.Image?.Dispose();
        pictureBox1.Image = null;
    }

    private void New_Click(object sender, EventArgs e)
        => textBox.Text = string.Empty;

    private void button1_Click(object? sender, EventArgs e)
    {
        if (form == null || writer == null)
        {
            return;
        }

        try
        {
            var capture = new ScreenCapture(new ImageFormatHandler());
            string captureDirectory = Path.Combine(Environment.CurrentDirectory, "NUnitFormsCapture") + Path.DirectorySeparatorChar;
            var image = capture.Capture(form, captureDirectory);
            if (image == null)
            {
                throw new InvalidOperationException("The screenshot could not be captured.");
            }

            string capturePath = capture.LastCapture
                ?? throw new InvalidOperationException("The screenshot path was not recorded.");

            pictureBox1.Image?.Dispose();
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = image;
            writer.AddAction(new CompareControlCaptureAction(capturePath, null));
        }
        catch (ObjectDisposedException)
        {
            MessageBox.Show(this, "Please re-open your form.", "Capture unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}