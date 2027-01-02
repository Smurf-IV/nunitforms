# NUnit.WinForms.Krypton – Developer Plan

Living plan for the `NUnit.WinForms.Krypton-<Family>` adapter packages and their `.Tests` projects.
It records what has been done, the base-library prerequisite that unblocks component lookup, and one individually
executable step per public Krypton control / form / dialog / component.

Krypton source referenced throughout: `Z:\GitHub\Krypton-Suite\Standard-Toolkit\Source` (abbreviated `KS\`).
Krypton NuGet ids: `Krypton.Toolkit`, `Krypton.Ribbon`, `Krypton.Navigator`, `Krypton.Workspace`, `Krypton.Docking`
(latest stable at time of writing: `110.26.11.334`).

---

## 1. Status (verified 2027-01-02)

### Done
| Item | State |
|---|---|
| `source/NUnit.WinForms.Krypton/` container directory | Exists |
| `NUnit.WinForms.Krypton-Toolkit.csproj` | Created. SDK `Microsoft.NET.Sdk.WindowsDesktop`, TFMs `net472;net48;net8.0-windows;net10.0-windows;net11.0-windows`, `PackageId` = project name |
| `NUnit.WinForms.Krypton-Ribbon.csproj` | Created, same shape |
| `NUnit.WinForms.Krypton-Navigator.csproj` | Created, same shape |
| `NUnit.WinForms.Krypton-Workspace.csproj` | Created, same shape |
| `NUnit.WinForms.Krypton-Docking.csproj` | Created, same shape |
| Shared `Package_ReadMe.md` / `Release_Notes.md` | Exist in the container; packed by every adapter via `../Package_ReadMe.md` and `../Release_Notes.md` |
| `NUnitForms.slnx` | Has a `/NUnit.WinForms.Krypton/` solution folder holding the five adapter projects and the three `.md` files |
| Old single `NUnit.WinForms.Krypton.csproj` | Removed |
| Separate `DeveloperPlan.md` | Dropped – this file is the plan |
| P.1 `FinderRegistry` extension point | Created in `source/NUnitForms/Finders/FinderRegistry.cs` with thread-safe copy-on-write registration, idempotence, and unregistration helpers |
| P.2 `Finder.cs` registry integration | Added registered child traversal, name/parent resolver precedence, and null-safe matching for unnamed objects |
| P.3 `Tester<T,TThis>.GetFinder()` override point | Changed `GetFinder()` to `protected virtual`, enabling family testers to supply pre-filtered finders |
| P.4 Base tests + release | Added FinderRegistry/override coverage; packed `NUnit.WinForms.5.2701.2.nupkg` and bumped all five adapters to that minimum base version |

Each adapter references `NUnit` 5.0.0 and `NUnit.WinForms` 5.2701.2.

### Not yet done
- No `.cs` source files in any adapter.
- No Krypton family `PackageReference`s.
- No inter-adapter `ProjectReference`s (Ribbon/Navigator/Workspace/Docking → Toolkit, Workspace → Navigator, Docking → Workspace + Navigator).
- No `NUnit.WinForms.Krypton-<Family>.Tests` projects.
- P.4 base package release is prepared locally; external NuGet/GitHub package publication requires repository release credentials.

---

## 2. Architecture

### Target layout
```text
source/NUnitForms/Finders/FinderRegistry.cs                 (base prerequisite, §3)
source/NUnit.WinForms.Krypton/
  krypton-family-tester-plan-document.md                    (this file)
  Package_ReadMe.md, Release_Notes.md                        (shared)
  NUnit.WinForms.Krypton-Toolkit/
    Finders/KryptonToolkitFinderSupport.cs
    Testers/KryptonControlTester.cs
    Testers/KryptonComponentTester.cs
    Testers/Krypton<Control>Tester.cs ...
  NUnit.WinForms.Krypton-Toolkit.Tests/
    KryptonFormTestFixture.cs
    TestForms/<Control>TestForm.cs (+ .Designer.cs)
    <Control>Test.cs
  NUnit.WinForms.Krypton-Ribbon/      (+ Testing/NUnit.WinForms.Krypton-Ribbon.Tests)
  NUnit.WinForms.Krypton-Navigator/   (+ Testing/NUnit.WinForms.Krypton-Navigator.Tests)
  NUnit.WinForms.Krypton-Workspace/   (+ Testing/NUnit.WinForms.Krypton-Workspace.Tests)
  NUnit.WinForms.Krypton-Docking/     (+ Testing/NUnit.WinForms.Krypton-Docking.Tests)
```

### Dependency graph
```mermaid
graph LR
Tests[Family .Tests project] --> Adapter[Family adapter]
Tests --> KPkg[Krypton family NuGet]
Adapter --> ToolkitAdapter[NUnit.WinForms.Krypton-Toolkit]
Adapter --> KPkg
ToolkitAdapter --> Base[NUnit.WinForms new release]
ToolkitAdapter --> KToolkit[Krypton.Toolkit]
Adapter -- ModuleInitializer --> Reg[FinderRegistry]
ToolkitAdapter -- ModuleInitializer --> Reg
Reg --> Finder[Finder.Find walk]
Tester[Tester.GetFinder virtual] --> Finder
WorkspaceAdapter[Krypton-Workspace adapter] --> NavigatorAdapter[Krypton-Navigator adapter]
DockingAdapter[Krypton-Docking adapter] --> WorkspaceAdapter
DockingAdapter --> NavigatorAdapter
```

### Rules
- Adapters reference only their own Krypton family package; Krypton's own package graph supplies upstream assemblies
  (Ribbon/Navigator → Toolkit; Workspace → Navigator + Toolkit; Docking → Workspace + Navigator + Toolkit).
- Test projects are **package based**: they reference the sibling adapter project(s) and the Krypton family NuGet.
  They never reference Krypton source projects or `Krypton.Test.WinForms`.
- Reuse `Finder<T>`, `ControlTester<T,TThis>`, `ComponentTester`, `ToolStripItemTester<,>`, `FormTester`,
  `ModalFormTester`, `ReflectionTester`, `KeyboardController`, `MouseController`, `TouchController`.
  Add Krypton-specific code only where a documented Krypton API or interaction cannot use them.

### Base tester conventions (from `source/NUnitForms.Test`)
- Fixtures derive from `NUnitFormTest`; one `TestForms/<Xxx>TestForm` per control; tests named `A010_...`.
- Test project: `Microsoft.NET.Test.Sdk` 18.13.0, `NUnit3TestAdapter` 6.4.0, `NUnit` 5.0.0, `coverlet.collector` 10.1.1,
  `NUnit.Analyzers` 4.16.0, `System.Resources.Extensions` 11.0.1, `IsPackable=false`, `TestTfmsInParallel=false`.

---

## 3. Prerequisite – `NUnit.WinForms` Finder extension point

### Why
`Finder<T>.Find(name, obj, src)` (`source/NUnitForms/Finders/Finder.cs`, line 174) walks only
`Form.MainMenuStrip`, `ToolStrip.Items`, `ToolStripDropDownItem.DropDownItems`, `Control.Controls`, `ContextMenuStrip`
(plus `Menu`/`ContextMenu` on `NETFRAMEWORK`). `Name()` (line 303) falls back to `Component.Site.Name` and throws for
unsited components; `Parent()` (line 285) falls back to `Component.Container`. `Tester<T,TThis>.GetFinder()`
(`source/NUnitForms/Testers/Tester.cs`, line 167) is `private`.

Therefore Krypton trees that are **not** in `Control.Controls` are invisible to every tester: ribbon tabs/groups/items,
`KryptonContextMenu.Items`, `ButtonSpecs`, hidden `KryptonPage`s, workspace sequences and docking elements.

### Step P.1 – `FinderRegistry` (base)
New file `source/NUnitForms/Finders/FinderRegistry.cs`:
```csharp
public static class FinderRegistry
{
    /// Called for every visited object; return extra children (or null) to be walked.
    public static void RegisterChildEnumerator(Func<object, IEnumerable<object>?> enumerator);
    /// Consulted before Component.Site.Name; return null when not applicable.
    public static void RegisterNameResolver(Func<object, string?> resolver);
    /// Consulted before Component.Container; return null when not applicable.
    public static void RegisterParentResolver(Func<object, object?> resolver);

    internal static IEnumerable<object> Children(object o);
    internal static string? Name(object o);
    internal static object? Parent(object o);
}
```
Registration is thread-safe (copy-on-write arrays) and idempotent per delegate instance.

### Step P.2 – `Finder.cs` changes (base)
- End of `Find(name, obj, src)`: `foreach (object child in FinderRegistry.Children(obj)) results.AddRange(Find(name, child, obj));`
- `Name(o)`: try `FinderRegistry.Name(o)` first; for an unsited `Component` return `null`-safe (`component.Site?.Name`)
  instead of throwing so unknown components simply do not match.
- `Parent(o)`: try `FinderRegistry.Parent(o)` first, then the existing switch.
- `Matches()` must tolerate a `null` name from `Name()` (no match, no exception).

### Step P.3 – `Tester<T,TThis>.GetFinder()` → `protected virtual` (base)
Allows a family tester to substitute a pre-filtered finder when needed (e.g. floating docking windows).

### Step P.4 – Base tests + release
- Tests in `source/NUnitForms.Test`: registered enumerator children are found; name resolver precedence over `Site.Name`;
  parent resolver precedence; unsited component does not throw and yields `NoSuchControlException`.
- Publish a new `NUnit.WinForms` package; bump all five adapters from `4.2612.29`.

### What is blocked on P.*
| Blocked | Not blocked |
|---|---|
| All category **C** steps (components), Navigator hidden-page lookup (N.0), Workspace tree (W.0), Docking tree (D.0), Toolkit `ButtonSpec` / `KryptonContextMenu` walkers (T.0b) | All Toolkit category **A**, **B**, **D** steps – they use `Control.Controls` / modal-form lookup already supported by the base |

---

## 4. Project wiring steps

| Step | Action |
|---|---|
| X.1 | Add `PackageReference Krypton.Toolkit` to `-Toolkit`; `Krypton.Ribbon` to `-Ribbon`; `Krypton.Navigator` to `-Navigator`; `Krypton.Workspace` to `-Workspace`; `Krypton.Docking` to `-Docking` (version `110.26.11.334` or newer). |
| X.2 | Add `ProjectReference`s: `-Ribbon`, `-Navigator`, `-Workspace`, `-Docking` → `-Toolkit`; `-Workspace` → `-Navigator`; `-Docking` → `-Workspace` + `-Navigator`. |
| X.3 | Create `NUnit.WinForms.Krypton-<Family>.Tests` for each family by copying `source/NUnitForms.Test/NUnit.WinForms.Test.csproj` (same TFMs, `IsPackable=false`, `TestTfmsInParallel=false`, same test SDK/adapter/coverlet versions); reference the sibling adapter project(s) and the family Krypton package. |
| X.4 | Add the five test projects to the `/NUnit.WinForms.Krypton/` folder in `NUnitForms.slnx`. |
| X.5 | Update `Package_ReadMe.md` / `Release_Notes.md` with the family list and the base-package minimum version once P.4 ships. |

---

## 5. Categories and per-step template

### Categories
- **A** – Krypton-derived `Control` (base is `VisualSimpleBase`, `VisualControlBase`, `VisualPanel`, `VisualControlContainment`, `VisualForm`, …).
  Work: `Krypton<X>Tester : KryptonControlTester<X, Krypton<X>Tester>` + fixture form + test.
- **B** – BCL-derived (`Label`, `DataGridView`, `ToolStrip`, `UserControl`, …).
  Work: fixture form + test that proves the **existing base tester** finds and drives it (assignability in `Finder<T>`).
  Add a thin typed tester only if a Krypton-specific operation is needed.
- **C** – `Component` item (not in `Control.Controls`).
  Work: `Krypton<X>Tester : KryptonComponentTester<X, Krypton<X>Tester>` + walker registration + test. **Requires P.***.
- **D** – Modal dialog / static API.
  Work: handler-based test using `ModalFormTester` / `ExpectModal` against the Krypton `Visual*Form` control names;
  a tester class only where a reusable accessor (e.g. `KryptonMessageBoxTester.ClickOk()`) is useful.

### Template (applies to every step in §6–§10)
1. **Adapter file** `Testers/<KryptonType>Tester.cs` (A/C) deriving from the stated base; overrides listed in the step.
2. **Fixture** `TestForms/<KryptonType>TestForm.cs` + `.Designer.cs` in the family `.Tests` project; control named `<camelCaseType>1`.
3. **Test** `<KryptonType>Test.cs` (`NUnitFormTest` fixture) with at least:
   - find by name; find by name + form; duplicate names → `tester[1]` index and `AmbiguousNameException` for unindexed;
   - `Text` (where the type has text);
   - primary operation reaches the control's public event/state (not merely the event delegate);
   - hidden → `ControlNotVisibleException`; disabled → `ControlNotEnabledException` (A only);
   - one `KeyboardController` / `MouseController` interaction where the base example has one.
4. Pointer-drag tests are `[Category("InteractiveDesktop")]`.

### Excluded (no steps)
Designer classes (`*Designer`, `*ActionList`), palette/theme/renderer classes (`Palette*`, `Renderer*`, `KryptonCustomPaletteBase`),
`View*`/`Visual*` internals, `*Collection` / `*Values` / `*Storage` types, `KryptonDataGridView*Cell/Column/EditingControl`
(folded into T.42), `KryptonIntegratedToolbar*Command` variants (folded into T.50).

---

## 6. Toolkit steps (`KS\Krypton Components\Core\Krypton.Toolkit\`)

### Foundation
| Step | Deliverable |
|---|---|
| T.0a | `Testers/KryptonControlTester.cs` – `KryptonControlTester<TControl,TThis> : ControlTester<TControl,TThis>` (port of `KS\Unit Tests\Shared\Krypton.Test.WinForms\KryptonControlTester.cs`); `Testers/KryptonComponentTester.cs` – `KryptonComponentTester<TComponent,TThis> : Tester<TComponent,TThis>` with `virtual string Text`, `virtual void Click()` (`FireEvent("Click")`), `Enabled`, `Visible` guards. |
| T.0b | `Finders/KryptonToolkitFinderSupport.cs` – `[ModuleInitializer] Register()` (static ctor fallback on `net472/net48`) registering walkers: `ButtonSpecs` on any Krypton control/form; `KryptonContextMenu.Items` recursing `KryptonContextMenuItems`/`KryptonContextMenuItemBase`; `KryptonGroup/KryptonGroupBox/KryptonHeaderGroup.Panel`; `KryptonSplitContainer.Panel1/Panel2`; `Control.KryptonContextMenu` property. Names: `ButtonSpec.UniqueName`; context-menu items `Site?.Name ?? Tag as string ?? Text`. Parents: owning control captured during the walk. **Blocked on P.***. |
| T.0c | `NUnit.WinForms.Krypton-Toolkit.Tests` project + `KryptonFormTestFixture` (a `NUnitFormTest` subclass that hosts a `KryptonForm`, modelled on `KS\Unit Tests\Shared\Krypton.Test.WinForms\ControlHost.cs` / `UiThread.cs`). |

### Per-control steps (`Controls Toolkit\`)
| Step | Type | Krypton base | Cat | Tester base / overrides / key test |
|---|---|---|---|---|
| T.1 | `KryptonButton` | `KryptonDropButton` | A | `Click()` → `PerformClick()` (port `KryptonButtonTester`); test `Click` event fires, `DialogResult` honoured |
| T.2 | `KryptonCheckButton` | `KryptonButton` | A | `Check()/UnCheck()` via `Checked`; `CheckedChanged` fires |
| T.3 | `KryptonDropButton` | `VisualSimpleBase` | A | `Click()` → `PerformClick()`; `DropDown` event / `KryptonContextMenu` shown |
| T.4 | `KryptonSplitButton` | `KryptonDropButton` | A | `ClickButtonArea()` vs `ClickDropArea()` (mouse at `SplitRectangle`) |
| T.5 | `KryptonColorButton` | `VisualSimpleBase` | A | `SelectedColor` get/set; `SelectedColorChanged` |
| T.6 | `KryptonAlternateCommandLinkButton`, `KryptonPoweredByButton` | `KryptonButton` | A | reuse `KryptonButtonTester`; assignability test only |
| T.7 | `KryptonCheckBox` | `VisualSimpleBase` | A | `Check()/UnCheck()/CheckState`; `ThreeState` |
| T.8 | `KryptonRadioButton` | `VisualSimpleBase` | A | `Check()`; group exclusivity across two buttons |
| T.9 | `KryptonToggleSwitch` | `Control` | A | `Toggle()`; `Checked`; `CheckedChanged` |
| T.10 | `KryptonCheckSet` | `Component` | C | `CheckedButton`/`CheckedIndex`; selecting one un-checks others |
| T.11 | `KryptonLabel` / `KryptonWrapLabel` | `VisualSimpleBase` / `Label` | A / B | `Text`; wrap label uses base `LabelTester` |
| T.12 | `KryptonLinkLabel` / `KryptonLinkWrapLabel` | `KryptonLabel` / `LinkLabel` | A / B | `Click()` → `LinkClicked`; wrap via base `LinkLabelTester` |
| T.13 | `KryptonHeader` | `VisualSimpleBase` | A | `Values.Heading/Description`; header `ButtonSpecs` (with T.49) |
| T.14 | `KryptonTextBox` | `VisualControlBase` | A | `Enter(string)` types into inner `TextBox`; `TextChanged`; `ReadOnly` |
| T.15 | `KryptonMaskedTextBox` | `VisualControlBase` | A | `Enter`; `Mask`; `MaskCompleted` |
| T.16 | `KryptonRichTextBox` | `VisualControlBase` | A | `Enter`; `Rtf`; `SelectionStart/Length` |
| T.17 | `KryptonComboBox` / `KryptonThemeComboBox` | `VisualControlBase` | A | `Select(int)`, `Select(string)`, `Enter`; `SelectedIndexChanged` |
| T.18 | `KryptonListBox` / `KryptonThemeListBox` | `VisualControlBase` | A | `Select(int|string)`, `ClearSelected`; multi-select |
| T.19 | `KryptonCheckedListBox` | `VisualControlBase` | A | `CheckItem(int)`, `UnCheckItem(int)`; `ItemCheck` |
| T.20 | `KryptonListView` / `KryptonThemeListView` | `VisualControlBase` | A | `Select(int)`; `SelectedIndexChanged`; `View` modes |
| T.21 | `KryptonTreeView` | `VisualControlBase` | A | `SelectNode("a/b/c")`, `Expand/Collapse`; `AfterSelect` |
| T.22 | `KryptonNumericUpDown` | `VisualControlBase` | A | `EnterValue(decimal)`, `Up()/Down()`; `ValueChanged` |
| T.23 | `KryptonDomainUpDown` | `VisualControlBase` | A | `Select(string)`, `Up()/Down()` |
| T.24 | `KryptonDateTimePicker` | `VisualControlBase` | A | `SetValue(DateTime)`, `Checked`; `ValueChanged` |
| T.25 | `KryptonDateRangePicker` | `VisualControlBase` | A | start/end set; range-changed event |
| T.26 | `KryptonMonthCalendar` | `VisualSimpleBase` | A | `SelectDate(DateTime)`; `DateChanged` |
| T.27 | `KryptonTrackBar` | `VisualSimpleBase` | A | `SetValue(int)`; `ValueChanged`; keyboard arrows |
| T.28 | `KryptonProgressBar` | `Control` | A | `Value`, `Style`; `PerformStep` |
| T.29 | `KryptonScrollBar` / `KryptonHScrollBar` / `KryptonVScrollBar` | `Control` | A | `Scroll(int)`; `Scroll` event |
| T.30 | `KryptonRating` | `VisualSimpleBase` | A | `Rate(int)`; `ValueChanged` |
| T.31 | `KryptonCalcInput` | `VisualControlBase` | A | `Enter(string)`; evaluated `Value` |
| T.32 | `KryptonTagInput` | `VisualPanel` | A | `AddTag(string)`, `RemoveTag(string)`; tag collection |
| T.33 | `KryptonBreadCrumb` | `VisualSimpleBase` | A | `SelectItem(string)`; `SelectedItemChanged` |
| T.34 | `KryptonPropertyGrid` | `VisualControlBase` | A | `SelectedObject`; `PropertyValueChanged` via inner grid |
| T.35 | `KryptonPrintPreviewControl` | `VisualControlBase` | A | `StartPage`, `Zoom`; `Document` set |
| T.36 | `KryptonMenuBar` | `VisualSimpleBase` | A + C | items through T.48 walker; `Click()` on an item |
| T.37 | `KryptonSeparator` / `KryptonBorderEdge` | `VisualControl(Base)` | A | `SplitterMoved` via `MouseController` drag (`InteractiveDesktop`) |
| T.38 | `KryptonPanel` / `KryptonAcrylicPanel` / `KryptonGroupPanel` / `KryptonSplitterPanel` | `VisualPanel` | A | container; child `KryptonButton` found through panel |
| T.39 | `KryptonGroup` / `KryptonGroupBox` / `KryptonHeaderGroup` | `VisualControlContainment` | A | child found through `.Panel` (T.0b); header `ButtonSpecs`; `Collapsed` (HeaderGroup) |
| T.40 | `KryptonSplitContainer` | `VisualControlContainment` | A | children via `Panel1/Panel2` (T.0b); `SplitterDistance`; `Panel1Collapsed` |
| T.41 | `KryptonForm` / `KryptonCaptionForm` | `VisualForm` | A | `KryptonFormTester : FormTester`-style: `Close()`, `ButtonSpecs`, `CloseBox`; found via `FormFinder` |
| T.42 | `KryptonDataGridView` (+ Krypton cells / columns / editing controls) | `DataGridView` | B | base `DataGridViewTester`; fixture copied from `WinFormsIntegrationTests`; edit a `KryptonDataGridViewTextBoxColumn` cell; hosted Krypton editing control found as A |
| T.43 | `KryptonFlowLayoutPanel` / `KryptonTableLayoutPanel` | `FlowLayoutPanel` / `TableLayoutPanel` | B | base tester; children found |
| T.44 | `KryptonPictureBox` / `KryptonWebBrowser` | `PictureBox` / `WebBrowser` | B | base testers; `Image` / `DocumentText` |
| T.45 | `KryptonMenuStrip` / `KryptonStatusStrip` / `KryptonToolStrip` / `KryptonToolStripContainer` / `KryptonToolStripMenuItem` | `ToolStrip` family | B | base `ToolStripMenuItemTester` etc.; menu walk already supported |
| T.46 | `KryptonToolStripComboBox` / `KryptonToolStripThemeComboBox` / `KryptonProgressBarToolStripItem` | `ToolStripControlHost` | B | `ToolStripItemTester`; hosted control via A tester |
| T.47 | `KryptonBindingNavigator` / `KryptonButtonPanel` / `KryptonToolkitPoweredByControl` | `UserControl` | B | `UserControlTester`; inner buttons found |
| T.48 | `KryptonContextMenu` + `KryptonContextMenuItem(s)`, `…CheckBox`, `…RadioButton`, `…CheckButton`, `…ColorColumns`, `…ImageSelect`, `…LinkLabel`, `…MonthCalendar`, `…Heading`, `…Separator` | `Component` | C | walker (T.0b); `KryptonContextMenuItemTester.Click()` → `PerformClick()`; checkbox/radio `Checked`; `Show()` then find |
| T.49 | `ButtonSpecAny` / `ButtonSpecHeaderGroup` / `ButtonSpecNavigator` | `Component` | C | `ButtonSpecTester.Click()` → `PerformClick()`; name = `UniqueName`; `Checked`, `Enabled` |
| T.50 | `KryptonCommand` (+ `KryptonButtonSpecTypedCommand`, `KryptonHelpCommand`, `KryptonIntegratedToolbar*Command`) | `Component` | C | `PerformExecute()`; `Execute` event; bound button reflects `Enabled` |
| T.51 | `KryptonManager`, `KryptonToolTip`, `KryptonErrorProvider`, `KryptonHelpProvider`, `KryptonTimer`, `KryptonNotifyIcon`, `KryptonFormTitleBar`, `KryptonIntegratedToolBarManager`, `KryptonToastNotificationManager`, `KryptonInputBoxManager` | `Component` | C | base `ComponentTester` via `Site.Name` (sited by designer); one smoke test each (e.g. `GlobalPaletteMode` change repaints, `SetError` shows) |
| T.52 | `KryptonMessageBox` | static → `VisualMessageBoxForm` | D | `KryptonMessageBoxTester` (buttons by name, `Text`); `ExpectModal` handler clicks OK/Cancel; result returned |
| T.53 | `KryptonInputBox` | static → `VisualInputBoxForm` | D | handler enters text + OK; returned string |
| T.54 | `KryptonExceptionDialog` / `KryptonInformationBox` / `KryptonThemeBrowser` / `KryptonSplashScreen` / `KryptonMultilineStringEditor` / `KryptonStringCollectionEditor` | static → `Visual*Form` | D | modal handler tests; one per dialog |
| T.55 | `KryptonOpenFileDialog` / `KryptonSaveFileDialog` / `KryptonFolderBrowserDialog` | `ShellDialogWrapper` | D | native shell; reuse `FileDialogTester` pattern (cancel / enter filename) |
| T.56 | `KryptonColorDialog` / `KryptonFontDialog` / `KryptonPrintDialog` / `KryptonPrintPreviewDialog` | BCL `CommonDialog` / `Component` | D | modal handler tests (cancel path at minimum) |

---

## 7. Ribbon steps (`KS\Krypton Components\Core\Krypton.Ribbon\`)

Source folders: `Controls Ribbon\`, `Group Contents\`, `Controls Backstage\`.
Fixture guidance: `KS\Unit Tests\Integration\Krypton.WinForms.Integration.Tests\WinFormsIntegrationTests.cs`
(`Ribbon_TabSelectionAndGroupVisibility`).

| Step | Type | Krypton base | Cat | Tester base / overrides / key test |
|---|---|---|---|---|
| R.0 | `KryptonRibbonFinderSupport` + `NUnit.WinForms.Krypton-Ribbon.Tests` | – | – | walker: `RibbonTabs` → `Groups` → `Items` (containers recurse), `QATButtons`, `RibbonContexts`, `BackstageView` pages; names `Site?.Name ?? TextLine1 ?? Text ?? KeyTip`. **Blocked on P.*** |
| R.1 | `KryptonRibbon` | `VisualSimple` | A | `SelectTab(string|int)`, `SelectedTab`, `Minimized`; `SelectedTabChanged` |
| R.2 | `KryptonRibbonToolbar` | `VisualSimpleBase` | A | items via walker; click a button |
| R.3 | `KryptonGallery` | `VisualSimpleBase` | A | `SelectedIndex`; `SelectedIndexChanged` |
| R.4 | `KryptonRibbonTab` | `Component` | C | `Select()`; `Visible`; `ContextName` |
| R.5 | `KryptonRibbonGroup` | `Component` | C | `Visible`, `Collapsed`, `DialogBoxLauncher` click |
| R.6 | `KryptonRibbonGroupTriple` / `Lines` / `Cluster` / `Stack` / `Separator` / `Gallery` | `KryptonRibbonGroupContainer` | C | children found through container; `Visible` |
| R.7 | `KryptonRibbonGroupButton` / `KryptonRibbonGroupClusterButton` | `KryptonRibbonGroupItem` | C | `Click()` → `PerformClick()`; `ButtonType` Check toggles `Checked`; `DropDown` |
| R.8 | `KryptonRibbonGroupCheckBox` / `KryptonRibbonGroupRadioButton` | `KryptonRibbonGroupItem` | C | `Check()/UnCheck()`; `CheckedChanged` |
| R.9 | `KryptonRibbonGroupColorButton` / `KryptonRibbonGroupClusterColorButton` | `KryptonRibbonGroupItem` | C | `SelectedColor`; `SelectedColorChanged` |
| R.10 | `KryptonRibbonGroupComboBox` + `KryptonFontRibbonComboBox` / `KryptonFontStyleRibbonComboBox` / `KryptonRibbonGroupThemeComboBox` | `KryptonRibbonGroupItem` | C | hosted `KryptonComboBox` via T.17; `Select`, `Text` |
| R.11 | `KryptonRibbonGroupTextBox` / `MaskedTextBox` / `RichTextBox` | `KryptonRibbonGroupItem` | C | hosted controls via T.14–T.16; `Enter` |
| R.12 | `KryptonRibbonGroupNumericUpDown` / `DomainUpDown` / `DateTimePicker` / `TrackBar` | `KryptonRibbonGroupItem` | C | hosted controls via T.22–T.24, T.27 |
| R.13 | `KryptonRibbonGroupLabel` / `KryptonRibbonGroupCustomControl` | `KryptonRibbonGroupItem` | C | `TextLine1/2`; custom control found as child |
| R.14 | `KryptonRibbonQATButton` | `Component` | C | `Click()` → `PerformClick()`; `Visible` |
| R.15 | `KryptonRibbonContext` / `KryptonRibbonRecentDoc` | `Component` | C | `SelectedContext` activates tab; recent doc `Click` |
| R.16 | `KryptonBackstageView` / `KryptonBackstagePage` (A) + `KryptonBackstageCommand` (C) | `KryptonPanel` / `Component` | A + C | `ShowBackstage()`, select page by name; command `PerformExecute` |

---

## 8. Navigator steps (`KS\Krypton Components\Core\Krypton.Navigator\`)

Source folders: `Controls Navigator\`, `Page\`. Fixture guidance: `WinFormsIntegrationTests.Navigator_SwitchInsertAndRemovePages`.

| Step | Type | Krypton base | Cat | Tester base / overrides / key test |
|---|---|---|---|---|
| N.0 | `KryptonNavigatorFinderSupport` + `NUnit.WinForms.Krypton-Navigator.Tests` | – | – | walker: `Pages` (hidden pages are **not** in `Controls`), page `ButtonSpecs`; names `Name ?? UniqueName`. **Blocked on P.*** |
| N.1 | `KryptonNavigator` | `VisualSimple` | A | `SelectPage(string|int)`, `SelectedPage`, `Pages.Count`, `Insert/Remove`; `SelectedPageChanged`, `CloseAction` |
| N.2 | `KryptonPage` | `VisualPanel` | A | find by `Name`/`UniqueName` even when hidden; child controls found; page `ButtonSpecs` (T.49); `Flags` |
| N.3 | Navigator mode matrix | – | test only | one parameterised fixture over `NavigatorMode` (`BarTabGroup`, `BarRibbonTabGroup`, `OutlookFull`, `StackCheckButtonGroup`, `HeaderGroupTab`, `Panel`); `SelectPage` works in every mode |

Adapter rule: `-Navigator` references `-Toolkit`; `-Workspace` references `-Navigator` (`KryptonWorkspaceCell : KryptonNavigator`).

---

## 9. Workspace steps (`KS\Krypton Components\Core\Krypton.Workspace\Controls Workspace\`)

Fixture guidance: `WinFormsIntegrationTests.Workspace_Restore_KeepsTheCells`.

| Step | Type | Krypton base | Cat | Tester base / overrides / key test |
|---|---|---|---|---|
| W.0 | `KryptonWorkspaceFinderSupport` + `NUnit.WinForms.Krypton-Workspace.Tests` | – | – | walker: `Root` sequence → `Children` (cells / sequences); names `UniqueName`. **Blocked on P.*** |
| W.1 | `KryptonWorkspace` | `VisualContainerControl` | A | `ActiveCell`, `ActivePage`, `FirstCell()/NextCell()`, `SaveLayoutToArray/LoadLayoutFromArray` round-trip; `ActiveCellChanged` |
| W.2 | `KryptonWorkspaceCell` | `KryptonNavigator` | A | reuse `KryptonNavigatorTester` (N.1) + `Maximize()/Restore()`; found by `UniqueName` |
| W.3 | `KryptonWorkspaceSequence` | `Component` | C | `Orientation`, `Children.Count`, add/remove cell |

---

## 10. Docking steps (`KS\Krypton Components\Core\Krypton.Docking\`)

Source folders: `Control Docking\`, `Elements Impl\`. Fixture guidance: `WinFormsIntegrationTests.Docking_SaveAndLoad_KeepsTheWorkspaceName`.

| Step | Type | Krypton base | Cat | Tester base / overrides / key test |
|---|---|---|---|---|
| D.0 | `KryptonDockingFinderSupport` + `NUnit.WinForms.Krypton-Docking.Tests` | – | – | walker: `KryptonDockingManager` element tree (`IDockingElement.Name`, children), floating windows surfaced as forms; `GetFinder()` override for floating-window scope. **Blocked on P.*** |
| D.1 | `KryptonDockingManager` | `Component` | C | `ManageControl/ManageWorkspace/ManageFloating`, `AddDockspace`, `FindPageElement`, `ShowPage/HidePage/ClosePage`; `PageCloseRequest` |
| D.2 | `KryptonDockableWorkspace` | `KryptonWorkspace` | A | reuse W.1 tester; assignability |
| D.3 | `KryptonDockableNavigator` | `KryptonNavigator` | A | reuse N.1 tester; assignability |
| D.4 | `KryptonDockspace` / `KryptonFloatspace` / `KryptonSpace` | `KryptonWorkspace` | A | cells found; `CellCount` |
| D.5 | `KryptonFloatingWindow` | `KryptonForm` | A | found via `FormFinder`; `Close()`; page returns to manager |
| D.6 | `KryptonAutoHiddenGroup` / `KryptonAutoHiddenPanel` / `KryptonAutoHiddenSlidePanel` | `VisualSimpleBase` / `KryptonPanel` | A | `SlideIn(page)/SlideOut()`; `AutoHiddenShowing` |
| D.7 | `KryptonDockspaceSeparator` | `KryptonSeparator` | A | drag via `MouseController` (`InteractiveDesktop`); `SplitterMoved` |
| D.8 | `KryptonStorePage` / `KryptonAutoHiddenProxyPage` | `KryptonPage` | A | store/restore round-trip; proxy resolves to real page |
| D.9 | Persistence round-trip | – | test only | `SaveConfigToArray` / `LoadConfigFromArray`; workspace name and page set preserved |

---

## 11. Validation matrix

| Check | Toolkit | Ribbon | Navigator | Workspace | Docking |
|---|---|---|---|---|---|
| Adapter builds on all 5 TFMs | ☐ | ☐ | ☐ | ☐ | ☐ |
| `dotnet pack` output depends only on own family + `-Toolkit` (+ `-Navigator`/`-Workspace` where chained) + upstream Krypton packages | ☐ | ☐ | ☐ | ☐ | ☐ |
| `.Tests` green on a hidden desktop, `TestTfmsInParallel=false` | ☐ | ☐ | ☐ | ☐ | ☐ |
| Every step in §6–§10 has its minimum test cases | ☐ | ☐ | ☐ | ☐ | ☐ |
| `InteractiveDesktop` tests excluded from default CI run | ☐ | ☐ | ☐ | ☐ | ☐ |

### Edge-case checklist (applies to every family)
- Duplicate names across forms → `tester[1]` index works; unindexed → `AmbiguousNameException`.
- Unsited Krypton component → name resolver returns `null`; no exception; `NoSuchControlException` on lookup.
- Hidden `KryptonPage` (not in `Controls`) → still found via N.0 walker.
- Disabled / invisible Krypton control → `ControlNotEnabledException` / `ControlNotVisibleException` from the base `Click()` path.
- No dependency on an interactive desktop in default runs; pointer-drag tests tagged `[Category("InteractiveDesktop")]`.

---

## 12. Recommended execution order

1. **P.1–P.4** (base extension point + release) – in parallel with 2.
2. **X.1–X.4**, **T.0a**, **T.0c**, then Toolkit **A/B/D** steps (T.1–T.9, T.11–T.47, T.52–T.56).
3. After the new `NUnit.WinForms` ships: **T.0b**, Toolkit **C** steps (T.10, T.48–T.51), then **R.0–R.16**, **N.0–N.3**.
4. **W.0–W.3**, then **D.0–D.9**.
5. **X.5** and the §11 matrix sign-off per family.
