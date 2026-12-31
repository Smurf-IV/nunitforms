---
sessionId: session-261231-095256-jpoa
---

# Requirements

### Overview & Goals
Create a developer-facing Markdown roadmap at `source/NUnit.WinForms.Krypton/DeveloperPlan.md` for family-specific Krypton adapter packages and corresponding NUnitForms test projects covering the public interactive UI surface of the Krypton Standard Toolkit suite.

### Scope
- Cover Toolkit, Ribbon, Navigator, Docking, and Workspace controls, forms/dialogs, and testable non-visual components.
- Define `NUnit.WinForms.Krypton` as a container directory with one adapter project and one matching `.Tests` project per Krypton family.
- Document typed tester coverage, finder behavior, shared input/reflection facilities, justified special-operation overrides, package boundaries, fixture-form patterns, and a family-by-family test matrix.
- Keep the work documentation-only: the roadmap describes future project reorganization, adapters, and tests, without changing implementation or project files now.

### Acceptance Criteria
- The document separates public testable types from designer-only, palette/theme, rendering, and other internal infrastructure.
- It maps base `NUnit.WinForms` abstractions to the family adapters and records when Krypton-specific finders, controller adapters, or tester overrides are warranted.
- It names all five adapter/test project pairs, records the package-based test dependency strategy and Krypton family dependency order, and defines implementation and validation milestones.

# Technical Design

### Current Implementation
- `source/NUnitForms/Finders/Finder.cs` provides `Finder<T>` with name/form lookup and runtime assignability filtering; `source/NUnitForms/Testers/Tester.cs` uses it through `Tester<T,TThis>`.
- `ControlTester<T,TThis>` in `source/NUnitForms/Testers/Tester.cs` and `ComponentTester` in `source/NUnitForms/Testers/ComponentTester.cs` provide typed tester bases. `ReflectionTester` supports property/method/event access, while `KeyboardController`, `MouseController`, and `TouchController` provide shared input paths.
- `source/NUnit.WinForms.Krypton/NUnit.WinForms.Krypton.csproj` is currently the sole adapter project and has `PackageId` `NUnit.WinForms.Krypton`; it references `NUnit.WinForms`. The roadmap will reorganize it as the Toolkit adapter project and reserve the current directory as the family-project container.
- `source/NUnitForms.Test/NUnit.WinForms.Test.csproj` is the local convention for Windows Forms NUnit tests, multi-targeting, and test SDK configuration.
- Krypton’s `Source/Unit Tests/Shared/Krypton.Test.WinForms/KryptonControlTester.cs` and `KryptonButtonTester.cs` demonstrate generic tester specialization and the `PerformClick()` override; `ControlHost.cs` provides a `KryptonForm`-based fixture host. The current shared project directly references Toolkit source, so new NUnitForms tests will use these as examples, not as project dependencies.
- Krypton has family test projects under `Source/Unit Tests/Core/Krypton.{Toolkit,Ribbon,Navigator,Docking,Workspace}.Tests`; the family library references establish ordering: Ribbon and Navigator depend on Toolkit; Workspace depends on Navigator and Toolkit; Docking depends on Navigator, Workspace, and Toolkit.

### Key Decisions
- Use `source/NUnit.WinForms.Krypton/` as a container with five family-named adapter project directories: `NUnit.WinForms.Krypton-Toolkit`, `-Ribbon`, `-Navigator`, `-Workspace`, and `-Docking`. Move/reconfigure the existing project as the Toolkit adapter and align its package identifier with the `-Toolkit` name.
- Add a matching non-packable `NUnit.WinForms.Krypton-<Family>.Tests` project for each adapter. Each test project references its sibling adapter project and the corresponding Krypton family NuGet package; it does not depend on Krypton source projects or its shared test assembly.
- Put family-specific fixture forms in the corresponding test project, using existing Krypton test forms and the shared `KryptonControlTester` / `KryptonButtonTester` patterns as examples. Reuse base `Finder<T>`, `ControlTester<T,TThis>`, `ComponentTester`, and input/reflection facilities; add special finder/controller types only when required by a documented API or interaction.
- Each adapter references its matching Krypton family package and the Toolkit adapter foundation where applicable; retain Krypton’s upstream dependency graph and avoid making unrelated family adapters mandatory.

### Proposed Changes
Add the Markdown roadmap only. It will define the `NUnit.WinForms.Krypton` container layout, all adapter/test project pairs, package references and family dependencies, public-type inventory approach, shared tester contracts, family implementation milestones, local fixture-form guidance, and validation matrix. It will distinguish public controls/components from internal view, designer, palette, and rendering types and list control-specific behavior for audit during implementation.

### File Structure
```text
source/NUnit.WinForms.Krypton/
  DeveloperPlan.md
  NUnit.WinForms.Krypton-Toolkit/NUnit.WinForms.Krypton-Toolkit.csproj
  NUnit.WinForms.Krypton-Toolkit.Tests/NUnit.WinForms.Krypton-Toolkit.Tests.csproj
  NUnit.WinForms.Krypton-Ribbon/NUnit.WinForms.Krypton-Ribbon.csproj
  NUnit.WinForms.Krypton-Ribbon.Tests/NUnit.WinForms.Krypton-Ribbon.Tests.csproj
  NUnit.WinForms.Krypton-Navigator/NUnit.WinForms.Krypton-Navigator.csproj
  NUnit.WinForms.Krypton-Navigator.Tests/NUnit.WinForms.Krypton-Navigator.Tests.csproj
  NUnit.WinForms.Krypton-Workspace/NUnit.WinForms.Krypton-Workspace.csproj
  NUnit.WinForms.Krypton-Workspace.Tests/NUnit.WinForms.Krypton-Workspace.Tests.csproj
  NUnit.WinForms.Krypton-Docking/NUnit.WinForms.Krypton-Docking.csproj
  NUnit.WinForms.Krypton-Docking.Tests/NUnit.WinForms.Krypton-Docking.Tests.csproj
```

The current `NUnit.WinForms.Krypton.csproj` is the Toolkit adapter starting point and is to be relocated/reconfigured at the Toolkit project path as part of the future implementation, including its package identifier.

# Architecture

### Family Projects and Package/Test Flow
The `NUnit.WinForms.Krypton` directory contains five adapter projects and five matching test projects. The Toolkit adapter supplies shared Krypton tester foundations; each family adapter adds typed coverage for its matching Krypton package, and its test project uses the adapter project plus the family’s Krypton NuGet package with local fixture forms. Package dependencies follow Krypton’s existing family graph.

```mermaid
graph LR
ToolkitTests[Toolkit Tests] --> ToolkitAdapter[Toolkit Adapter]
ToolkitTests --> KToolkit[Krypton Toolkit Package]
ToolkitAdapter --> Base[NUnit.WinForms]
ToolkitAdapter --> KToolkit
RibbonTests[Ribbon Tests] --> RibbonAdapter[Ribbon Adapter]
RibbonTests --> KRibbon[Krypton Ribbon Package]
RibbonAdapter --> ToolkitAdapter
RibbonAdapter --> KRibbon
NavigatorTests[Navigator Tests] --> NavigatorAdapter[Navigator Adapter]
NavigatorTests --> KNavigator[Krypton Navigator Package]
NavigatorAdapter --> ToolkitAdapter
NavigatorAdapter --> KNavigator
WorkspaceTests[Workspace Tests] --> WorkspaceAdapter[Workspace Adapter]
WorkspaceTests --> KWorkspace[Krypton Workspace Package]
WorkspaceAdapter --> ToolkitAdapter
WorkspaceAdapter --> KWorkspace
DockingTests[Docking Tests] --> DockingAdapter[Docking Adapter]
DockingTests --> KDocking[Krypton Docking Package]
DockingAdapter --> ToolkitAdapter
DockingAdapter --> KDocking
KRibbon --> KToolkit
KNavigator --> KToolkit
KWorkspace --> KNavigator
KWorkspace --> KToolkit
KDocking --> KWorkspace
KDocking --> KNavigator
KDocking --> KToolkit
```

# Testing

### Validation Approach
Validate the roadmap against the current NUnitForms adapter/test conventions and Krypton family project graph. The roadmap’s future implementation matrix requires builds and package checks for every adapter and runnable Windows Forms tests for each matching test project.

### Key Scenarios to Specify
- Each family test project builds against its sibling adapter and corresponding Krypton NuGet package, with fixture forms owned locally and modeled on Krypton’s existing test forms.
- Tester lookup by form/name/index, shared control/component operations, and keyboard/mouse/touch interactions work through base APIs unless a family-specific behavior requires an explicit wrapper.
- Special operations such as button activation exercise the control’s normal semantics through `PerformClick()` rather than merely invoking an event delegate.
- Packing/installing a family adapter provides its own Krypton family, the Toolkit adapter foundation where required, and only upstream Krypton package dependencies; test projects remain non-packable.

### Validation Constraints
This task produces documentation only, so no project build or runtime tests are required. Cross-check claims against the existing adapter project, `source/NUnitForms.Test/NUnit.WinForms.Test.csproj`, base finder/tester/controller implementations, Krypton’s shared tester examples, and the five Krypton family project references.

# Delivery Steps

###   Step 1: Define the family project layout and supported-type inventory
The roadmap names all adapter/test project pairs in the `NUnit.WinForms.Krypton` container and classifies the public Krypton surface for typed tester coverage.

- Specify `NUnit.WinForms.Krypton-Toolkit`, `-Ribbon`, `-Navigator`, `-Workspace`, and `-Docking` adapter project directories, with matching `NUnit.WinForms.Krypton-<Family>.Tests` directories.
- Record that the existing `NUnit.WinForms.Krypton.csproj` becomes the Toolkit adapter project and that `NUnit.WinForms.Krypton` remains the parent container/documentation directory.
- Describe an inventory table that classifies public controls, forms/dialogs, and non-visual components by family and `Control` versus `Component` tester base.
- Map `Finder<T>`, `Tester<T,TThis>`, `ControlTester<T,TThis>`, `ComponentTester`, `ReflectionTester`, and shared input controllers to their intended reuse; use the existing Krypton tester classes as behavioral examples.

###   Step 2: Specify adapter package boundaries and family dependencies
The roadmap defines optional family packages whose project and package identifiers follow the requested `-<Family>` naming and existing Krypton dependency graph.

- Define the Toolkit adapter as the shared Krypton tester foundation and Ribbon, Navigator, Workspace, and Docking as optional add-on adapters.
- Map each adapter to its matching Krypton NuGet package and the Toolkit adapter foundation where needed.
- Document the confirmed upstream graph: Ribbon and Navigator depend on Toolkit; Workspace depends on Navigator and Toolkit; Docking depends on Navigator, Workspace, and Toolkit.
- State that additional finders or controller wrappers are added only when generic lookup or base interaction facilities cannot express tested behavior.

###   Step 3: Plan per-family package-based tests and verification
The roadmap gives every family adapter a matching non-packable test project with package-based Krypton dependencies and focused local fixture forms.

- Specify test-project references to the sibling adapter project and the corresponding Krypton family NuGet package; do not link tests to Krypton source projects or its shared test project.
- Model local fixture forms/hosts on Krypton’s existing test forms and `Krypton.Test.WinForms/ControlHost.cs`; use `KryptonControlTester` and `KryptonButtonTester` for finder and special activation patterns such as `PerformClick()`.
- Define per-family build/package checks and Windows Forms behavior tests for lookup by form/name/index, inherited shared interactions, and family-specific tester behavior.
- Add package-consumer checks for optional dependencies and cross-check the roadmap against the existing adapter/test project conventions, base tester/controller classes, Krypton examples, and family project references; do not modify implementation or run code tests for this documentation-only task.