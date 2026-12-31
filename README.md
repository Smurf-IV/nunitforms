# NUnit.WinForms 🌟

## Who

- V1.x Copyright (c) 2003-2006 by Luke T. Maxon
- V2.x Copyright (c) 2007-2011 by Luke T. Maxon; nathan_marlor and others
- V3.x Copyright (c) 2026-onwards by Smurf-IV

## Why

- I wanted a way to be able to test standalone controls (Actually for wizard pages),
 but could not find a way to do this without having to perform reflection on the `Focus_Lost` events, because of the way Dev-Ops runners work (i.e. headless)
- I found an old version of [this](https://github.com/dbremner/nunitforms) (I had used it in 2006 for a couple of projects) and thought it would be a good idea to modernize it and make it work with the latest NUnit TFM(s) and also fix / add some new features.

## When

### V3

- Start with a V3 and modernise it to the latest NUnit TFM(s) and also fix to run the existing written unit tests.
- Find a way to make it work with nunit >= 4.5 (Rather than a fixed version) to keep it compatible with .net 4.62 onwards.

### V4.x

- Use latest V4.6.x NUnit only
- Add the replacement controls for the obsoleted ones in .netCore 3.1 and later (i.e. `ToolStrip` instead of `ToolBar`, `MenuStrip` instead of `MainMenu`, etc.)

### V5.x

- Use >= V5.0 NUnit
- Drop 4.6.2, and be 4.7.2 minimum supported version
- Drop .Net 6 and be >= .Net 8 (Skip 9)

## What

- It is a fork of the original NUnitForms project, but with a new nuget package name.
- Support for the latest NUnit TFM(s) and also fix / add some new features.

-----

| Badge 🔄 | Area   |
|--------------------------- |-------------|
| [![.NET](https://github.com/Smurf-IV/NUnitForms/actions/workflows/dotnet.yml/badge.svg?branch=master)](https://github.com/Smurf-IV/NUnitForms/actions/workflows/dotnet.yml) | Release build and tests |
| [![.NET Publish Beta](https://github.com/Smurf-IV/nunitforms/actions/workflows/Publish_Beta.yml/badge.svg)](https://github.com/Smurf-IV/nunitforms/actions/workflows/Publish_Beta.yml) | Publish Beta Nuget package |

-----
<!-- TOC-->
- [Targets 🎯](#targets-)
  - [2026-11-16 - V3.Beta](#2026-11-16---v3beta)
    - [⛓️‍💥Breaking Changes](#breaking-changes)
    - [Work done](#work-done)
  - [2026-12-17 V4.Beta](#2026-12-17-v4beta)
    - [⛓️‍💥Breaking Changes](#breaking-changes-1)
  - [Work Done](#work-done-1)
  - [Version x - ideas 💡](#version-x---ideas-)
<!-- TOC -->
-----

# Targets 🎯

## 2026-11-16 - V3.Beta

### ⛓️‍💥Breaking Changes

- Recording application "Does Not Work"
- Remove `VirtualKeyCodes`
- Remove `WindowSpecificSendKeyboardInput`
- Remove `SimpleAPIKeyboardWithEmulation`
- Removed `VirtualKeyCodes`
- Removed `OldSendKeys`
- Removed `SendKeys`
- `Finder<T>().Name("xx")` now returns a `KeyNotFoundException` rather than a generic `Exception` when the element is not found
- Non supported winform controls will be gaurded (For backward compatibility)
    - `ToolBarTester`
    - `MenuItemTester`
    - `ToolBarButtonTester`

### Work done

- ✅ Create Fork and add information to the README.md
- ✅ Restructure the layout of the directories within GitHub
- ✅ Fix `SendKeysParser` (Removed `SendKeys`)
- ✅ Copy SourceForge issues etc into Github [Bug] / [Feature] issues types
- ✅ Add focused (Single file) PInvoke and LoadLibrary for Win32 API(s) and use it in the codebase
- [-] Modernize to the supported NUnit TFM(s)
    - ✅ net 4.6.2
    - ✅ net 4.8 (_Identify obsoleted types and replace_)
    - ✅ net6.0 (Will be dropped in NUnit 5)
    - ✅ net8.0
    - ✅ net10.0
    - ✅ net11.0
- ✅ Fix Unit Test projects and should be able to run on all TFM(s)
    - ✅ Remove `NMock#` and replace with `FakeItEasy`
    - ✅ net 4.6.2
    - ✅ net 4.8
    - ✅ Fix mouse event usage in tests
    - ✅ net6.0 (Will be dropped in NUnit 5)
    - ✅ net8.0
    - ✅ net10.0
    - ✅ net11.0
        - Adding a smart "readiness" check, to ensure that UI controls are fully initialized before the tests try to interact with them, which was the root cause of the flakiness in .net10
- ✅ Add `ThrowHelper` and use it in the codebase
- ✅ Nuget package just for the tester.dll #6
- ✅ GitHub build scripts (For the badges etc) #42

----

## 2026-12-19 V4

### ⛓️‍💥Breaking Changes

- Move to NUnit 4.6.1
- Change namepace from `NUnit.Extensions.Forms` to `NUnit.Winforms`
- `SendKeysParser` now return a `IReadOnlyList<ISendKeysParserGroup>` for the `Groups` property
- Changed the modal listener to report a managed form’s caption (Form.Text) rather than its class name (Form.Name).
- Removal of `NUnitFormsAssertTest` and `NUnitFormsAssertionTest`
- Drop the provision in `NUnitFormTest` for invoking user setup/teardown overrides; NUnit supports multiple `[SetUp]` and `[TearDown]` methods.

### Work Done

- ✅ Fix Unit Test projects and should be able to run on all TFM(s)
    - ✅ Investigate `Explicit` marked tests, and possible fix them (Also check `Ignore`s) #39
    - ✅ Change _test_names_ to run in declarative order (i.e. `A010_Stest_name`, `A020_Atest_name`, etc.)
- ✅ Go through the `obsolete`s and fix (i.e. `OpenFileDialogTester.OpenFileDialogTester(string)`)
    - Legacy modal handlers now match a form’s caption when its name does not match, without changing existing name-based behavior. 
- ✅ Non supported winform controls will be guarded (For backward compatibility)
- ✅ [NUnitForms Recorder Application](./doc/Recorder.Application.md)
    - ✅ The recorder is a Windows Forms utility for turning interactions with a sample form into NUnit test code. #41
- ✅ Add missing tests for
- ✅ Create class and add tests to cover deprecated/removed controls: #1
    - `CommonDialogTest`
    - `ContainerControlTester`
    - `ContextMenuStripTester`
    - `DataGridTester`
    - `DataGridViewTester` #20
    - `DateTimePickerTester`
    - `DomainUpDownTester`
    - `FlowLayoutPanelTester`
    - `GroupBoxTester`
    - `HScrollBarTester`
    - `MaskedTextBoxTester`
    - `MenuStripTester` #10
    - `MonthCalendarTester`
    - `NumericUpDownTester` #15
    - `PictureBoxTester`
    - `PrintPreviewControlTester`
    - `PrgressBarTester`
    - `PropertyGridTester`
    - `PrgressBarTester`
    - `PropertyGridTester`
    - `ScrollableControlTester`
    - `ScrollBarTester`
    - `SplitContainerTester`
    - `StatusBarTester`
    - `StatusStripTester`
    - `TableLayoutPanelTester`
    - `TabPageTester`
    - `ToolStripContainerTester`
    - `ToolStripContentPanelTester`
    - `ToolStripDropDownTester`
    - `ToolStripLabelTester`
    - `ToolStripPanelTester`
    - `ToolStripProgressBarTester`
    - `ToolStripSeparatorTester`
    - `ToolStripStatusLabelTester`
    - `ToolStripTester`
    - `TrackBarTester`
    - `UserControlTester`
    - `VScrollBarTester`
    - `WebBrowserTester`
    - Added `TimerTest` coverage demonstrating WinForms timer testing with NUnitFormTest and a bounded message pump.
- ✅ Investigate the Sourceforge (Now GitHub) issues and see if they can be fixed (Or if they are even worth fixing)
- ✅ Add Windows touch injection support through `TouchController` for taps, holds, swipes, pinches, and rotations
- ✅ Added `FormFinder` methods to find forms by `AccessibleName`, retaining existing name-based behavior. Added regression tests for single and multiple matches, missing results, and ambiguous results.

#### Touch and gesture testing

`TouchController` injects real contacts through `InitializeTouchInjection` and `InjectTouchInput`, allowing Windows to deliver pointer, touch, gesture, and legacy mouse input using its normal routing. Points are relative to the tested control:

```csharp
using var touch = new TouchController(new ControlTester("canvas", CurrentForm));
touch.Swipe(new Point(20, 40), new Point(180, 40));
touch.Pinch(new Point(100, 100), startDistance: 80, endDistance: 20);
```

This requires a visible form on an interactive Windows desktop; injection is not available in headless Session 0. Tests can use the `InteractiveDesktop` category for filtering, and should check `SystemInformation.UserInteractive`, that the process is not running in Session 0, and `TouchController.TryInitialize(out int errorCode)` to skip when the desktop or injection API is unavailable. The included interactive smoke test performs these checks and is discovered and run normally; NUnit reports it as skipped when unsupported. Only one controller can have active contacts at a time because each injected frame represents the desktop's complete contact set. The controller sends genuine touch contacts rather than constructing `WM_TOUCH` or `WM_GESTURE` handles.

----

## V5.x - 2027

### ⛓️‍💥Breaking Changes

- Remove confusing `KeyboardController(ControlTester controlTester, bool useNew)`
- ✅ Use >= V5.0 NUnit
- ✅ Drop 4.6.2, and be 4.7.2 minimum supported version
- ✅ Drop .Net 6 and .Net 8 (Skip 9)

### Work Done

- ✅ Support `Form` [asynchronous scenarios](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net90?googsrc=ai-uk#async-forms)
    - Regression coverage exercises `ShowAsync` and `ShowDialogAsync`; modeless tests require a live WinForms message loop and `WindowsFormsSynchronizationContext`.
- ✅ Add some "Missed Coverage" gaps tests.
- ✅ .NET 9 has added `ToolStripItem.SelectedChanged`, which can be used to detect when a menu item is highlighted.
    - Regression coverage verifies a menu item's selection handler when it is selected programmatically.
- [ ] Investigate handlers for thirdparty controls (If have "free editions" - not just trials):
    - [x] Telerik WinForms Controls - nope trial! (Maybe accessible via NuGet/Visual Studio Toolbox integration)
    - [x] DevExpress WinForms Controls - nope trial!
    - [x] <https://www.infragistics.com/> - nope trial!
    - [ ] The community edition of Syncfusion - complex to gain the "free license" (Maybe accessible via NuGet/Visual Studio Toolbox integration)
    - [x] ComponentOne WinForms Controls - nope trial!
    - [ ] Krypton-Suite Standard-Toolkit
    - [ ] ReaLTaiizor WinForms Controls
    - [ ] AntdUI Winform interface library based on the Ant Design

----

## Version x - ideas 💡

- [ ] Investigate "Recorder Application" and see if it can be fixed (Or if it is even worth fixing)
    - [ ] [Feature] Add VB.net Scripting feature to recorder #4
    - [ ] [Feature] New Recorder design project #9
- [ ] More ideas to be added later, Please suggest... ;-)
