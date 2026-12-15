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
using System.Windows.Forms;

using NUnit.Framework;
using NUnit.WinForms.Test.TestForms;
using NUnit.WinForms.Testers;
using TextBoxTester = NUnit.WinForms.Testers.TextBoxTester;


namespace NUnit.WinForms.Test;

/// <summary>
/// Regression tests for an old bug report:
/// "In a class derived from NUnitFormTest, attempting to use both the keyboard and the mouse
/// from within a test will cause a Win32 exception to be thrown."
/// </summary>
/// <remarks>
/// Historically <see cref="KeyboardController.UseOn(ReflectionTester)"/> blocked user input via
/// <c>BlockInput(true)</c>, and the <see cref="MouseController"/> then tried to block input / send
/// input as well, which failed and surfaced as a <see cref="System.ComponentModel.Win32Exception"/>.
/// These tests exercise both controllers (in both orders) inside one test, and assert that no
/// exception is thrown and that both controllers actually deliver their input.
/// </remarks>
[TestFixture]
[Category("DisplayHidden")]
[Category("ControlsKeyboard")]
[Category("ControlsMouse")]
public class KeyboardAndMouseCombinedTest : NUnitFormTest
{
    public override bool DisplayHidden => true;

    private int click;

    private void OnClick(object? sender, EventArgs e)
    {
        ++click;
    }

    [Test]
    public void A010_KeyboardThenMouse_DoesNotThrowWin32Exception()
    {
        using var form = new TextBoxTestForm();
        form.Show();

        var box = new TextBoxTester("myTextBox", form);
        var another = new TextBoxTester("anotherTextBox", form);
        another.Properties.Click += OnClick;
        click = 0;

        Assert.AreEqual("default", box.Text);

        Assert.DoesNotThrow(() =>
        {
            Keyboard.UseOn(box);
            Keyboard.Type("abc");

            Mouse.UseOn(another);
            Mouse.Click(10, 10);
        });

        Assert.AreEqual("abc", box.Text);
        Assert.AreEqual(1, click);
    }

    [Test]
    public void A020_MouseThenKeyboard_DoesNotThrowWin32Exception()
    {
        using var form = new TextBoxTestForm();
        form.Show();

        var box = new TextBoxTester("myTextBox", form);
        var another = new TextBoxTester("anotherTextBox", form);
        another.Properties.Click += OnClick;
        click = 0;

        Assert.AreEqual("default", box.Text);

        Assert.DoesNotThrow(() =>
        {
            Mouse.UseOn(another);
            Mouse.Click(10, 10);

            Keyboard.UseOn(box);
            Keyboard.Type("xyz");
        });

        Assert.AreEqual(1, click);
        Assert.AreEqual("xyz", box.Text);
    }

    [Test]
    public void A030_InterleavedKeyboardAndMouse_DoesNotThrowWin32Exception()
    {
        using var form = new TextBoxTestForm();
        form.Show();

        var box = new TextBoxTester("myTextBox", form);
        var another = new TextBoxTester("anotherTextBox", form);
        Assert.AreEqual("default", box.Text);

        Assert.DoesNotThrow(() =>
        {
            // Click into the first box with the mouse, then type into it with the keyboard.
            Mouse.UseOn(box);
            Mouse.Click(10, 10);
            Keyboard.UseOn(box);
            Keyboard.Type("one");

            // Switch to the second box with the mouse, then type into it with the keyboard.
            Mouse.UseOn(another);
            Mouse.Click(10, 10);
            Keyboard.UseOn(another);
            Keyboard.Type("two");

            // Back to the mouse on the first box while the keyboard controller is still active.
            Mouse.UseOn(box);
            Mouse.Click(10, 10);
        });

        Assert.AreEqual("one", box.Text);
        Assert.AreEqual("two", another.Text);
    }

    [Test]
    public void A040_KeyboardClickAndMousePressReleaseWithModifiers_DoesNotThrowWin32Exception()
    {
        using var form = new ButtonTestForm();
        form.Show();

        var button = new ButtonTester("myButton", form);
        var label = new LabelTester("myLabel", form);
        Assert.AreEqual("0", label.Text);

        Assert.DoesNotThrow(() =>
        {
            Keyboard.UseOn(button);
            Keyboard.Click(Key.RETURN);

            Mouse.UseOn(button);
            Mouse.Press(Keys.Shift);
            Mouse.Press(MouseButtons.Left, 10, 10);
            Mouse.Release(MouseButtons.Left, 10, 10);
            Mouse.Release(Keys.Shift);
        });

        Assert.AreEqual("2", label.Text);
    }
}
