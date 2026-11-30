# DiskLens Architecture

DiskLens separates platform-independent disk intelligence (`DiskLens.Core`) from native Windows presentation (`DiskLens.App`).

## High-Level Component Diagram

```mermaid
flowchart LR
    UI["DiskLens.App (WinUI 3 + Win2D)"] --> VM["MainViewModel (MVVM)"]
    VM --> Scan["DirectoryScanner (MFT / Work-Queue)"]
    Scan --> Tree["TreeAggregation & Node Tree"]
    Tree --> Classify["Classifier & Safety Tiers"]
    Tree --> Insights["InsightFinder (Worth a Look)"]
    VM --> Treemap["TreemapLayout (Squarified)"]
    Treemap --> Canvas["TreemapCanvasView (Win2D GPU)"]
    VM --> Removal["RemovalEngine (Guards + Shell Recycle Bin)"]
    Scan --> Space["VolumeSpace (Cluster / Volume Stats)"]
```

## Module Responsibilities

| Module | Layer | Responsibility |
| --- | --- | --- |
| `DiskLens.Core/Scan` | Core Engine | High-throughput NTFS MFT + multi-threaded `FindFirstFileEx` directory scanner with live progress snapshots. |
| `DiskLens.Core/Tree` | Core Engine | In-memory hierarchy, byte/file metric aggregation, size-sorted children, and crumb navigation. |
| `DiskLens.Core/Treemap` | Core Engine | Squarified treemap layout engine producing bounded `Tile` geometry and merged `Others` buckets. |
| `DiskLens.Core/Classify` | Core Engine | Category heuristics (`Code`, `Gaming`, `Browser`, `System`, etc.) and Windows reclaimable rules with `SafetyTier` (`Safe`, `ProbablySafe`, `NeedsJudgment`, `Protected`). |
| `DiskLens.Core/Insights` | Core Engine | Topmost reclaimable candidate discovery (`WorthALook`) surfacing large caches and stale developer worktrees. |
| `DiskLens.Core/Removal` | Core Engine | Path normalization, non-destructive `RemovalPlan` builder, critical OS/root guardrails, and Win32 Recycle Bin execution. |
| `DiskLens.App` | Presentation | WinUI 3 Mica shell, `MainViewModel`, `DiskLensPalette` HSL system, and hardware-accelerated Win2D treemap canvas. |
