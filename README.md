# DiskLens

> **A fast, native Windows disk space visualizer and safe cleanup tool.**  
> Built with C#, .NET 10, WinUI 3, and hardware-accelerated Win2D.

🇺🇸 English | [🇧🇷 Leia em Português](README.pt-BR.md)

[![CI](https://github.com/rafaelchampion/disklens/actions/workflows/ci.yml/badge.svg)](https://github.com/rafaelchampion/disklens/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/rafaelchampion/disklens?label=Release)](https://github.com/rafaelchampion/disklens/releases/latest)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![WinUI 3](https://img.shields.io/badge/UI-WinUI%203%20%2F%20Windows%20App%20SDK-0078D7)](https://learn.microsoft.com/windows/apps/winui/winui3/)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white)](#quick-start)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

---

![DiskLens Screenshot](docs/screenshots/hero.png)

---

## Why DiskLens?

**DiskLens** helps you uncover what is consuming your drives, understand cleanup safety at a glance, and reclaim gigabytes without risking critical OS or user files.

- **Squarified Treemap Mosaic**: Hardware-accelerated Win2D rendering displaying folders and files sized by real disk allocation.
- **High-Throughput Scanning**: NTFS Master File Table (MFT) fast path with multi-threaded `FindFirstFileEx` fallback and top-edge live progress.
- **Windows-Aware Categories**: Instant visual classification for `Code`, `Agent Scratch`, `Toolchains`, `Git`, `Media`, `Gaming` (Steam/Epic/GOG/Xbox), `Browser`, `System`, `Documents`, and `Cache`.
- **Safety Tiers (`Safe` / `Probably Safe` / `Needs Judgment` / `Protected`)**: Recognizes 25+ Windows cleanup patterns (browser caches, GPU/game shader caches, thumbnails, crash dumps, IDE/Copilot caches, NuGet/pip/Cargo, Docker/WSL, Windows Update, `Windows.old`) with clear risk guidance.
- **Two-Phase Safe Cleanup**: Marking never deletes immediately. `RemovalEngine` enforces OS root/system guardrails (`WinSxS`, `System32`, `Program Files`, drive roots) and moves items to the **Recycle Bin** by default.
- **100% Local & Private**: Zero telemetry, zero background services, zero outbound requests.

---

## Quick Start

1. Download the latest portable build (`DiskLens-v1.0.0-win-x64.zip`) from [**GitHub Releases**](https://github.com/rafaelchampion/disklens/releases/latest).
2. *(Optional)* Verify integrity against `SHA256SUMS.txt`.
3. Extract the ZIP folder and run **`DiskLens.exe`** — no installation or admin setup required for user folders.

---

## Architecture Overview

```mermaid
flowchart LR
    UI["DiskLens.App (WinUI 3 + Win2D)"] --> VM["MainViewModel (MVVM)"]
    VM --> Scan["DirectoryScanner (MFT / FindFirstFileEx)"]
    Scan --> Tree["TreeAggregation & Node Tree"]
    Tree --> Classify["Classifier & Safety Tiers"]
    Tree --> Insights["InsightFinder (Worth a Look)"]
    VM --> Treemap["TreemapLayout (Squarified)"]
    Treemap --> Canvas["TreemapCanvasView (Win2D GPU)"]
    VM --> Removal["RemovalEngine (Guards + Recycle Bin)"]
```

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for detailed module responsibilities.

---

## Building from Source & Testing

### Prerequisites
- Windows 10 (Build 17763+) or Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`global.json` pinned to `10.0.401`)

### Commands

```powershell
git clone https://github.com/rafaelchampion/disklens.git
cd disklens

dotnet restore DiskLens.slnx
dotnet build DiskLens.slnx -c Release --no-restore
dotnet test DiskLens.slnx -c Release --no-build
dotnet run --project src/DiskLens.App/DiskLens.App.csproj
```

---

## Roadmap (`v1.1+`)

- **Cleanup Advisor Panel** — Dedicated one-click recommendations grouped by Safety Tier (`#6`, `#7`).
- **Visual Analytics** — Category donut chart, Top 10 largest files, and file extension breakdown (`#8`, `#9`, `#10`).
- **Drive Summary & Age View** — Enhanced per-drive selector and *"Color by Age"* visualization mode (`#11`, `#12`).

---

## License & Credits

- Developed and maintained by [Rafael Comunhão Ferreira](https://github.com/rafaelchampion).
- Treemap concepts and original signature color inspiration derived from [disktree](https://github.com/tobi/disktree) by Tobi Lütke and contributors (MIT License — see [NOTICE](NOTICE)).
- Licensed under the [MIT License](LICENSE).
