#region Copyright (c) 2003-2007, Luke T. Maxon : 2026-2027 Smurf.IV

/********************************************************************************************************************
'
' Copyright (c) 2003-2007, Luke T. Maxon
' Modernisation 2026-2027 Smurf.IV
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

using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;

using NUnit.WinForms.Finders;
using NUnit.WinForms.Util;


namespace NUnit.WinForms.Testers;

/// <summary>
/// Provides common behavior for strongly typed testers that locate and enumerate Windows Forms objects.
/// </summary>
public class Tester<T, TThis> : ReflectionTester, IEnumerable<TThis>
    where TThis : Tester<T, TThis>, new()
{
    private Form? _form;
    private string? _formName;
    private int _index = -1;

    /// <summary>
    /// The name of the underlying test object (sometimes a control).
    /// </summary>
    protected string? Name;

    /// <summary>
    /// Initializes a tester for a named object on a form identified by name.
    /// </summary>
    public Tester(string name, string formName)
    {
        _formName = formName;
        Name = name;
    }

    /// <summary>
    /// Initializes a tester for a named object on a specific form.
    /// </summary>
    public Tester(string name, Form? form)
    {
        _form = form;
        Name = name;
    }

    /// <summary>
    /// Initializes a tester for a named object on the current form.
    /// </summary>
    public Tester(string? name)
    {
        Name = name;
    }

    /// <summary>
    /// Initializes a tester for an object at the specified index in another tester's collection.
    /// </summary>
    public Tester(Tester<T, TThis> tester, int index)
    {
        InitFromTester(tester, index);
    }

    ///<summary>
    /// Default constructor for generic support.
    ///</summary>
    protected Tester()
    {
    }

    /// <summary>
    /// Gets the number of matching objects available to this tester.
    /// </summary>
    public int Count => GetFinder().Count;

    /// <summary>
    /// The underlying <see cref="Control"/> for this tester.
    /// </summary>
    public virtual T Properties => GetFinder().Find(_index);

    /// <summary>
    /// The Control being tested.
    /// </summary>
    public override object? TheObject => Properties;

    /// <summary>
    /// Gets a tester for the object at the specified index.
    /// </summary>
    public virtual TThis this[int index]
    {
        get
        {
            var newTester = new TThis();
            newTester.InitFromTester(this, index);
            return newTester;
        }
    }

    #region IEnumerable<TThis> Members

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    ///<summary>
    ///Returns an enumerator that iterates through the collection.
    ///</summary>
    public IEnumerator<TThis> GetEnumerator()
    {
        var items = new List<TThis>();
        for (var i = 0; i < Count; i++)
        {
            items.Add(this[i]);
        }
        return items.GetEnumerator();
    }

    #endregion

    /// <summary>
    /// Initializes this tester from another tester and selects the specified object.
    /// </summary>
    protected void InitFromTester(Tester<T, TThis> tester, int controlIndex)
    {
        ThrowHelper.ThrowIfNull(tester);
        if (controlIndex < 0)
        {
            ThrowHelper.ThrowArgumentOutOfRangeException(nameof(controlIndex), controlIndex, @"Should not have index < 0");
        }

        _index = controlIndex;
        _form = tester._form;
        _formName = tester._formName;
        Name = tester.Name;
    }

    /// <summary>
    /// Creates the finder used to locate and enumerate the underlying objects.
    /// Derived tester families can override this to provide a pre-filtered finder.
    /// </summary>
    protected virtual Finder<T> GetFinder()
    {
        if (_form != null)
        {
            return new Finder<T>(Name, _form);
        }

        if (_formName != null)
        {
            return new Finder<T>(Name, new FormFinder().Find(_formName));
        }

        return new Finder<T>(Name);
    }
}

/// <summary>
/// Provides common test operations for Windows Forms controls of a specific type.
/// </summary>
public class ControlTester<T, TThis> : Tester<T, TThis>
    where T : Control
    where TThis : Tester<T, TThis>, new()
{
    /// <summary>
    /// Initializes an empty control tester.
    /// </summary>
    public ControlTester()
    {
    }

    /// <summary>
    /// Initializes a tester for a named control on a form identified by name.
    /// </summary>
    public ControlTester(string name, string formName)
        : base(name, formName)
    {
    }

    /// <summary>
    /// Initializes a tester for a named control on a specific form.
    /// </summary>
    public ControlTester(string name, Form? form)
        : base(name, form)
    {
    }

    /// <summary>
    /// Initializes a tester for a named control on the current form.
    /// </summary>
    public ControlTester(string name)
        : base(name)
    {
    }

    /// <summary>
    /// Initializes a tester for a control at the specified index in another tester's collection.
    /// </summary>
    public ControlTester(ControlTester<T, TThis> tester, int index)
        : base(tester, index)
    {
    }

    /// <summary>
    /// Convenience method retrieves the Text property of the tested control.
    /// </summary>
    public virtual string Text => Properties.Text;

    /// <summary>
    /// Convenience method "Clicks" on the control being tested if it is visible
    /// and enabled.
    /// </summary>
    public virtual void Click()
    {
        if (!Properties.Visible)
        {
            ThrowHelper.ThrowControlNotVisibleException(Name);
        }

        if (!Properties.Enabled)
        {
            ThrowHelper.ThrowControlNotEnabledException(Name);
        }

        FireEvent("Click");
    }

    /// <summary>
    /// Convenience method "DoubleClicks" on the control being tested if it is visible.
    /// </summary>
    /// <exception>
    /// ControlNotVisibleException is thrown if the Control is not Visible.
    /// </exception>
    public virtual void DoubleClick()
    {
        if (!Properties.Visible)
        {
            ThrowHelper.ThrowControlNotVisibleException(Name);
        }

        FireEvent("DoubleClick");
    }

    /// <summary>
    /// Default handler for entering text into a text control.
    /// Must be exposed publicly by testers that want to use it.
    /// </summary>
    protected virtual void EnterText(string text)
    {
        FireEvent("Enter");
        Properties.Text = text;
        FireEvent("Leave");

        EndCurrentEdit(@"Text");
    }

    /// <summary>
    /// Should call this method after editing something in order to trigger any
    /// databinding done with the Databindings collection.  (ie text box to a data
    /// set)
    /// </summary>
    public void EndCurrentEdit(string propertyName)
    {
        Binding? propertiesDataBinding = Properties.DataBindings[propertyName];
        propertiesDataBinding?.BindingManagerBase.EndCurrentEdit();
    }

    /// <summary>
    /// Calls EndCurrentEdit on this control's data binding for the given property.
    /// </summary>
    /// <param name="propertyName"></param>
    protected override void DoAfterSetProperty(string propertyName)
        => EndCurrentEdit(propertyName);
}
