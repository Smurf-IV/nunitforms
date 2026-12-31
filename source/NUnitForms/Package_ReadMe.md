# NUnit.WinForms 🌟

## Who

- **`V1.x`** Copyright (c) 2003-2006 by Luke T. Maxon
- **`V2.x`** Copyright (c) 2006-2011 by Luke T. Maxon and others
- Then from **`V3.x`** Copyright (c) 2026-onwards by Smurf-IV

## When

- As the timeline shows above, V1 -> V2 was a long time ago and had nuget names like `NUnitForms` and `NUnitforms.Framework`.
- V3 starts the `NUnit.WinForms` nuget package based on the above.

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

## Why

- I wanted a way to be able to test standalone controls (Actually for wizard pages),
 but could not find a way to do this without having to perform reflection on the `Focus_Lost` events, because of the way Dev-Ops runners work (i.e. headless)
- I found this (I had used it in 2006 for a couple of projects) and thought it would be a good idea to modernize it and make it work with the latest NUnit TFM(s) and also fix / add some new features.

## What

- It is a fork of the original `NUnitForms` project, but with a new nuget package name.
- Support for the latest NUnit TFM(s) and also fix / add some new features.
- Start to add control handlers for other third party controls (like `Krypton`, etc.).

-----