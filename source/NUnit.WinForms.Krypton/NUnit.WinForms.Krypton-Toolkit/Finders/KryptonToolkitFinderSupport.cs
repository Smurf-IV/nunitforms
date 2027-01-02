using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;

using NUnit.WinForms.Finders;

namespace NUnit.WinForms.Krypton.Toolkit.Finders;

/// <summary>
/// Registers the Krypton Toolkit object trees that are not exposed by <see cref="System.Windows.Forms.Control.Controls"/>.
/// </summary>
public static class KryptonToolkitFinderSupport
{
    private static readonly ConditionalWeakTable<object, object> Parents = new();

    public static void Register()
    {
        FinderRegistry.RegisterChildEnumerator(EnumerateChildren);
        FinderRegistry.RegisterNameResolver(ResolveName);
        FinderRegistry.RegisterParentResolver(ResolveParent);
    }

    private static IEnumerable<object>? EnumerateChildren(object o)
    {
        foreach (string propertyName in new[] { "ButtonSpecs", "KryptonContextMenu", "Panel", "Panel1", "Panel2", "Items" })
        {
            PropertyInfo? property = o.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
            if (property == null)
            {
                continue;
            }

            object? value;
            try
            {
                value = property.GetValue(o, null);
            }
            catch (TargetInvocationException)
            {
                continue;
            }

            if (value == null)
            {
                continue;
            }

            if (value is IEnumerable enumerable)
            {
                foreach (object child in enumerable)
                {
                    if (child != null)
                    {
                        SetParent(child, o);
                        yield return child;
                    }
                }
            }
            else
            {
                SetParent(value, o);
                yield return value;

                if (value is Component component)
                {
                    foreach (object nested in EnumerateComponentItems(component))
                    {
                        SetParent(nested, o);
                        yield return nested;
                    }
                }
            }
        }
    }

    private static IEnumerable<object> EnumerateComponentItems(Component component)
    {
        PropertyInfo? items = component.GetType().GetProperty("Items", BindingFlags.Instance | BindingFlags.Public);
        if (items?.GetValue(component, null) is IEnumerable enumerable)
        {
            foreach (object child in enumerable)
            {
                if (child != null)
                {
                    yield return child;
                }
            }
        }
    }

    private static string? ResolveName(object o)
    {
        foreach (string propertyName in new[] { "UniqueName", "Name", "Text" })
        {
            PropertyInfo? property = o.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
            if (property?.GetValue(o, null) is string name && !string.IsNullOrEmpty(name))
            {
                return name;
            }
        }

        return null;
    }

    private static object? ResolveParent(object o)
    {
        return Parents.TryGetValue(o, out object? parent) ? parent : null;
    }

    private static void SetParent(object child, object parent)
    {
        if (Parents.TryGetValue(child, out _))
        {
            return;
        }

        Parents.Add(child, parent);
    }
}
