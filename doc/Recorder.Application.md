# NUnitForms Recorder Application

The recorder is a Windows Forms utility for turning interactions with a sample form into NUnit test code. The application UI is implemented by `AppForm` in `NUnitForms.Recorder`; `NUnitForms.Recorder.Application` starts that form.

## Workflow

1. Choose **File > Load** and select one or more managed `.dll` or `.exe` assemblies containing Windows Forms classes. The recorder lists concrete form types from the selected assemblies in a sorted dropdown. Loading another assembly adds its types to the list.
2. Select a form from the dropdown. The recorder constructs it using the constructor with the fewest parameters, creating dependencies recursively, and displays the form. Event listeners are attached after the form is shown, so initialization activity is not recorded as user interaction.
3. Interact with the displayed form. Supported events appear as NUnit test code in the large text area, including tester declarations and recorded actions. If the same form instance is selected again, its prior window is closed and the preview is cleared before a fresh form is opened. Events from controls that have no usable name are omitted because generated tester code cannot address them. **File > New** clears the displayed text.
4. Choose **Capture** to save a PNG of the selected form in the `NUnitFormsCapture` directory under the current working directory. The image is previewed in the recorder and a `CompareCapture` action is appended to the generated test. Capture is disabled until a form is selected.

## Findings and fixes

The original UI exposed the assembly-loading command only through `System.Windows.Forms.MainMenu`, which is available only on .NET Framework targets. On modern .NET targets the app therefore opened with an empty form dropdown and no way to load assemblies. The shared UI now uses `MenuStrip`/`ToolStripMenuItem` for every target framework.

Other issues fixed in the recorder path:

- Assembly discovery is limited to the assemblies selected by the user, handles partially loadable assemblies, filters out abstract/non-form types, and sorts/deduplicates results. Selecting a discovered type now passes its `Type` directly rather than resolving a type name separately.
- `FormFactory` now passes constructed dependencies—not `ParameterInfo` metadata—to the selected form constructor.
- Modern .NET builds no longer attempt to add legacy property-assert context menus, which previously threw `NotSupportedException` when a recorder inspected forms with named controls.
- Listening starts after the sample form has initialized, preventing startup-time control events from being recorded before the recorder is ready.
- An event sender with no usable name cannot be represented by generated tester code. Such an event is skipped instead of raising `KeyNotFoundException` and displaying an unhandled-exception dialog.
- Screenshot capture now uses a directory under the current working directory, previews the returned image at a scaled size, disposes the prior preview when replacing it, and appends the screenshot comparison action to the generated test.
- The selected form and preview image are disposed when replaced or when the recorder closes.

## Supported behavior and limitations

The recorder library supplies event recorders for common Windows Forms controls, including buttons, check boxes, combo boxes, labels, list boxes, radio buttons, rich text boxes, tabs, text boxes, trees, and ToolStrip controls. Legacy menu-item recorders and automatic property-assert context-menu entries are available on .NET Framework targets only. Forms requiring dependencies that `FormFactory` cannot instantiate, or controls/events without a registered recorder, are not fully supported. Unsupported or unnamed events are omitted from generated output.

## Target frameworks

The application and recorder library target `net462`, `net48`, `net6.0-windows`, `net8.0-windows`, `net10.0-windows`, and `net11.0-windows`. The application requires Windows because it uses Windows Forms and screen capture.
