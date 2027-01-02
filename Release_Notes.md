# 2027-##-## V5

## ⛓️‍💥Breaking Changes

- Remove confusing `KeyboardController(ControlTester controlTester, bool useNew)`

### Work done

- ✅ Use >= V5.0 NUnit
- ✅ Drop 4.6.2, and be 4.7.2 minimum supported version
- ✅ Drop .Net 6 and .Net 8 (Skip 9)
- ✅ Support `Form` [asynchronous scenarios](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net90?googsrc=ai-uk#async-forms)
    - Regression coverage exercises `ShowAsync` and `ShowDialogAsync`; modeless tests require a live WinForms message loop and `WindowsFormsSynchronizationContext`.
- ✅ Add some "Missed Coverage" gaps tests.
- ✅ .NET 9 has added `ToolStripItem.SelectedChanged`, which can be used to detect when a menu item is highlighted.
- ✅ Added `FinderRegistry` extension points for registered child enumeration and name/parent resolution, plus a protected virtual `Tester<T,TThis>.GetFinder()` override point for family adapters.


----

# 2026-12-29 V4

## ⛓️‍💥Breaking Changes

- Move to NUnit 4.6.1
- Change namepace from `NUnit.Extensions.Forms` to `NUnit.Winforms`
- `SendKeysParser` now return a `IReadOnlyList<ISendKeysParserGroup>` for the `Groups` property
- Changed the modal listener to report a managed form’s caption (Form.Text) rather than its class name (Form.Name).
- Removal of `NUnitFormsAssertTest` and `NUnitFormsAssertionTest`
- Drop the provision in `NUnitFormTest` for invoking user setup/teardown overrides; NUnit supports multiple `[SetUp]` and `[TearDown]` methods.

----

# 2026-11-16 - V3.Beta

## ⛓️‍💥 Breaking Changes

- Recording application "Does Not Work"
- Removed `WindowSpecificSendKeyboardInput`
- Removed `SimpleAPIKeyboardWithEmulation`
- Removed `VirtualKeyCodes`
- Removed `OldSendKeys`
- Removed `SendKeys`
- `Finder<T>().Name("xx")` now returns a `KeyNotFoundException` rather than a generic `Exception` when the element is not found
