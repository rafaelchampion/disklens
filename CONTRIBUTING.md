# Contributing to DiskLens

Thank you for considering contributing to **DiskLens**!

## Prerequisites
- Windows 10 (Build 17763+) or Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (matching `global.json`)
- Visual Studio 2022/2026 or VS Code with C# Dev Kit

## Local Development

```powershell
git clone https://github.com/rafaelchampion/disklens.git
cd disklens
dotnet restore DiskLens.slnx
dotnet build DiskLens.slnx -c Release --no-restore
dotnet test DiskLens.slnx -c Release --no-build
dotnet run --project src/DiskLens.App/DiskLens.App.csproj
```

## Workflow & Conventions
1. Create a feature branch from `main` (`feature/issue-<ID>-<short-name>`). Never commit directly to `main`.
2. Keep `DiskLens.Core` free of WinUI/Windows UI dependencies so core logic remains fast and unit-testable.
3. Never weaken `RemovalEngine` safety guardrails; every new heuristic or deletion path must have unit tests in `tests/DiskLens.Core.Tests`.
4. Ensure `dotnet build DiskLens.slnx -c Release` and `dotnet test DiskLens.slnx -c Release` pass with zero warnings before opening a Pull Request.
