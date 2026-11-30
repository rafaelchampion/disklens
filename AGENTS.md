# DiskLens — Agent Guide

A native Windows WinUI 3 + Win2D treemap explorer and disk cleanup tool. Read `README.md` for the product overview; this file is the working contract for agents.

## What this is

Find what is eating disk space on Windows, inspect safety tiers, mark paths for removal, review the audit list, and remove safely — with the volume's free space live on screen the whole time.

## Commands

```powershell
dotnet build DiskLens.slnx -c Release            # build entire solution
dotnet test DiskLens.slnx -c Release             # run core tests
dotnet run --project src/DiskLens.App/DiskLens.App.csproj  # launch desktop app
```

## House rules

* **Clean .NET 10 C# code.** Follow modern C# idioms (`nullable` reference types, pattern matching, file-scoped namespaces, records where appropriate).
* **Non-destructive by default.** Never delete or modify files on disk during exploration. Deletion happens strictly through `RemovalEngine` after explicit user review and confirmation.
* **Never delete outside marked root.** Mount points, volume roots, user profile root, and Windows critical system paths (`Windows`, `WinSxS`, `System32`, `SysWOW64`, `ProgramFiles`) are guarded and refused.
* **Separation of Concerns:**
  - `src/DiskLens.Core`: Pure .NET 10 logic (scanning, aggregation, treemap layout, classification, safety tiers, removal guards). No UI dependencies.
  - `src/DiskLens.App`: WinUI 3 presentation, MVVM viewmodels, Win2D Canvas rendering, theme adaptation.
  - `tests/DiskLens.Core.Tests`: MSTest unit test suite.
