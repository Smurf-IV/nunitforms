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

using System;
using System.Collections.Generic;
using System.Threading;

using NUnit.WinForms.Util;


namespace NUnit.WinForms.Finders;

/// <summary>
/// Extension point that lets external adapter packages teach <see cref="Finder{T}"/> about object trees
/// which are not reachable through <see cref="System.Windows.Forms.Control.Controls"/> (for example component
/// collections owned by a third-party control), and how to name / parent the objects found there.
/// </summary>
/// <remarks>
/// <para>
/// Adapters typically register their delegates once from a module initializer or a static constructor.
/// All registration methods are thread-safe (copy-on-write) and idempotent per delegate instance:
/// registering the same delegate twice has no additional effect.
/// </para>
/// <para>
/// Registered delegates must be "side-effect free" and must never throw; return <see langword="null"/>
/// (or an empty sequence) when a delegate is not applicable to the object it is given.
/// </para>
/// </remarks>
public static class FinderRegistry
{
    // Fixed the FinderRegistry compile error by using a framework-compatible object as its synchronization gate instead of the inaccessible Lock type
    // ReSharper disable once ChangeFieldTypeToSystemThreadingLock
    private static readonly object s_syncRoot = new();

    private static Func<object, IEnumerable<object>?>[] s_childEnumerators = [];
    private static Func<object, string?>[] s_nameResolvers = [];
    private static Func<object, object?>[] s_parentResolvers = [];

    /// <summary>
    /// Registers a delegate that is called for every object visited by <see cref="Finder{T}"/> and may
    /// return additional children to be walked. Return <see langword="null"/> when not applicable.
    /// </summary>
    /// <param name="enumerator">The child enumerator to register.</param>
    public static void RegisterChildEnumerator(Func<object, IEnumerable<object>?> enumerator)
    {
        ThrowHelper.ThrowIfNull(enumerator);
        Add(ref s_childEnumerators, enumerator);
    }

    /// <summary>
    /// Removes a previously registered child enumerator. Unknown delegates are ignored.
    /// </summary>
    /// <param name="enumerator">The child enumerator to remove.</param>
    public static void UnregisterChildEnumerator(Func<object, IEnumerable<object>?> enumerator)
    {
        ThrowHelper.ThrowIfNull(enumerator);
        Remove(ref s_childEnumerators, enumerator);
    }

    /// <summary>
    /// Registers a delegate consulted by <see cref="Finder{T}.Name"/> before the built-in rules
    /// (and therefore before <see cref="System.ComponentModel.ISite.Name"/>).
    /// Return <see langword="null"/> when not applicable.
    /// </summary>
    /// <param name="resolver">The name resolver to register.</param>
    public static void RegisterNameResolver(Func<object, string?> resolver)
    {
        ThrowHelper.ThrowIfNull(resolver);
        Add(ref s_nameResolvers, resolver);
    }

    /// <summary>
    /// Removes a previously registered name resolver. Unknown delegates are ignored.
    /// </summary>
    /// <param name="resolver">The name resolver to remove.</param>
    public static void UnregisterNameResolver(Func<object, string?> resolver)
    {
        ThrowHelper.ThrowIfNull(resolver);
        Remove(ref s_nameResolvers, resolver);
    }

    /// <summary>
    /// Registers a delegate consulted by <see cref="Finder{T}.Parent"/> before the built-in rules
    /// (and therefore before <see cref="System.ComponentModel.IComponent.Site"/> / container lookup).
    /// Return <see langword="null"/> when not applicable.
    /// </summary>
    /// <param name="resolver">The parent resolver to register.</param>
    public static void RegisterParentResolver(Func<object, object?> resolver)
    {
        ThrowHelper.ThrowIfNull(resolver);
        Add(ref s_parentResolvers, resolver);
    }

    /// <summary>
    /// Removes a previously registered parent resolver. Unknown delegates are ignored.
    /// </summary>
    /// <param name="resolver">The parent resolver to remove.</param>
    public static void UnregisterParentResolver(Func<object, object?> resolver)
    {
        ThrowHelper.ThrowIfNull(resolver);
        Remove(ref s_parentResolvers, resolver);
    }

    /// <summary>
    /// Removes every registered delegate. Intended for test isolation.
    /// </summary>
    public static void Clear()
    {
        lock (s_syncRoot)
        {
            Volatile.Write(ref s_childEnumerators, []);
            Volatile.Write(ref s_nameResolvers, []);
            Volatile.Write(ref s_parentResolvers, []);
        }
    }

    /// <summary>
    /// Returns the extra children contributed by all registered enumerators for <paramref name="o"/>,
    /// in registration order. Never returns <see langword="null"/>.
    /// </summary>
    internal static IEnumerable<object> Children(object o)
    {
        Func<object, IEnumerable<object>?>[] enumerators = Volatile.Read(ref s_childEnumerators);
        if (enumerators.Length == 0)
        {
            return [];
        }

        return Enumerate(enumerators, o);

        static IEnumerable<object> Enumerate(Func<object, IEnumerable<object>?>[] enumerators, object o)
        {
            foreach (Func<object, IEnumerable<object>?> enumerator in enumerators)
            {
                IEnumerable<object>? children = enumerator(o);
                if (children == null)
                {
                    continue;
                }

                foreach (object child in children)
                {
                    if (child != null)
                    {
                        yield return child;
                    }
                }
            }
        }
    }

    /// <summary>
    /// Returns the first non-<see langword="null"/> name supplied by a registered resolver,
    /// or <see langword="null"/> when none applies.
    /// </summary>
    internal static string? Name(object o)
    {
        foreach (Func<object, string?> resolver in Volatile.Read(ref s_nameResolvers))
        {
            string? name = resolver(o);
            if (name != null)
            {
                return name;
            }
        }
        return null;
    }

    /// <summary>
    /// Returns the first non-<see langword="null"/> parent supplied by a registered resolver,
    /// or <see langword="null"/> when none applies.
    /// </summary>
    internal static object? Parent(object o)
    {
        foreach (Func<object, object?> resolver in Volatile.Read(ref s_parentResolvers))
        {
            object? parent = resolver(o);
            if (parent != null)
            {
                return parent;
            }
        }
        return null;
    }

    private static void Add<TDelegate>(ref TDelegate[] field, TDelegate item)
        where TDelegate : Delegate
    {
        lock (s_syncRoot)
        {
            TDelegate[] current = field;
            if (Array.IndexOf(current, item) >= 0)
            {
                return;
            }

            var next = new TDelegate[current.Length + 1];
            Array.Copy(current, next, current.Length);
            next[current.Length] = item;
            Volatile.Write(ref field, next);
        }
    }

    private static void Remove<TDelegate>(ref TDelegate[] field, TDelegate item)
        where TDelegate : Delegate
    {
        lock (s_syncRoot)
        {
            TDelegate[] current = field;
            int index = Array.IndexOf(current, item);
            if (index < 0)
            {
                return;
            }

            var next = new TDelegate[current.Length - 1];
            Array.Copy(current, 0, next, 0, index);
            Array.Copy(current, index + 1, next, index, current.Length - index - 1);
            Volatile.Write(ref field, next);
        }
    }
}
