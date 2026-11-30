# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-11-30

### Added
- Full project standardization and rename from `DiskTree` to `DiskLens` across solution, namespaces, manifests, and UI.
- Upgraded runtime target to `.NET 10` (`net10.0` / `net10.0-windows10.0.26100.0`) with `Microsoft.WindowsAppSDK 2.6.5`.
- New Windows-focused categories (`Gaming`, `Browser`, `System`) with distinct `DiskLensPalette` hues and updated legend swatches.
- `SafetyTier` classification (`Safe`, `ProbablySafe`, `NeedsJudgment`, `Protected`) and 25+ Windows reclaimable heuristics (browser caches, GPU/game shader caches, thumbnails, font cache, CrashDumps, IDE/Copilot caches, NuGet/pip/Cargo, Docker/WSL, Windows Update, `Windows.old`, Search index).
- Stronger `RemovalEngine` protection guards blocking `WinSxS`, `System32`, `SysWOW64`, `$Recycle.Bin`, and system roots.
- GitHub Actions CI (`ci.yml`) and self-contained portable `win-x64` release pipeline (`release.yml`) with `SHA256SUMS.txt`.
- Bilingual documentation (`README.md`, `README.pt-BR.md`), `ARCHITECTURE.md`, `CONTRIBUTING.md`, `SECURITY.md`, and `NOTICE`.

### Removed
- Removed legacy `reference/` Rust/GPUI copy from the repository while preserving explicit MIT attribution in `LICENSE` and `NOTICE`.
