# DiskLens

> **Visualizador nativo de espaço em disco e limpeza segura para Windows.**  
> Desenvolvido com C#, .NET 10, WinUI 3 e aceleração por GPU via Win2D.

[🇺🇸 Read in English](README.md) | 🇧🇷 Português (Brasil)

[![CI](https://github.com/rafaelchampion/disklens/actions/workflows/ci.yml/badge.svg)](https://github.com/rafaelchampion/disklens/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/rafaelchampion/disklens?label=Release)](https://github.com/rafaelchampion/disklens/releases/latest)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![WinUI 3](https://img.shields.io/badge/UI-WinUI%203%20%2F%20Windows%20App%20SDK-0078D7)](https://learn.microsoft.com/windows/apps/winui/winui3/)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-0078D6?logo=windows&logoColor=white)](#início-rápido)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

---

![Captura de tela do DiskLens](docs/screenshots/hero.png)

---

## Por que o DiskLens?

O **DiskLens** mostra exatamente o que está ocupando seu armazenamento, indica o nível de segurança de cada candidato à limpeza e ajuda a recuperar gigabytes sem colocar arquivos críticos em risco.

- **Treemap Squarified**: Renderização nativa via Win2D exibindo pastas e arquivos proporcionais ao espaço real ocupado em disco.
- **Varredura de Alta Performance**: Leitura rápida via NTFS MFT com fallback multi-thread (`FindFirstFileEx`) e barra de progresso em tempo real.
- **Categorias para Windows**: Classificação visual imediata para `Code`, `Agent Scratch`, `Toolchains`, `Git`, `Media`, `Gaming` (Steam/Epic/GOG/Xbox), `Browser`, `System`, `Documents` e `Cache`.
- **Níveis de Segurança (`Safe` / `Probably Safe` / `Needs Judgment` / `Protected`)**: Reconhece mais de 25 padrões comuns no Windows (caches de navegadores, shader caches de GPU/jogos, miniaturas, crash dumps, caches de IDE/Copilot, NuGet/pip/Cargo, Docker/WSL, Windows Update, `Windows.old`) com orientação clara de risco.
- **Limpeza Segura em Duas Fases**: Marcar itens nunca apaga imediatamente. O `RemovalEngine` bloqueia pastas críticas do sistema (`WinSxS`, `System32`, `Program Files`, raízes de disco) e envia os itens para a **Lixeira** por padrão.
- **100% Local e Privado**: Zero telemetria, zero serviços em segundo plano e zero conexões externas.

---

## Início Rápido

1. Baixe a versão portátil mais recente (`DiskLens-v1.0.0-win-x64.zip`) em [**GitHub Releases**](https://github.com/rafaelchampion/disklens/releases/latest).
2. *(Opcional)* Valide o checksum no arquivo `SHA256SUMS.txt`.
3. Extraia o ZIP e execute **`DiskLens.exe`** — sem instalador ou dependências extras.

---

## Visão Geral da Arquitetura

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

Consulte [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) para detalhes técnicos dos módulos.

---

## Compilação Local e Testes

### Pré-requisitos
- Windows 10 (Build 17763+) ou Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`global.json` fixado em `10.0.401`)

### Comandos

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

- **Cleanup Advisor Panel** — Painel dedicado com recomendações em 1 clique agrupadas por Safety Tier (`#6`, `#7`).
- **Analytics Visual** — Gráfico de rosca por categoria, Top 10 maiores arquivos e breakdown por extensão (`#8`, `#9`, `#10`).
- **Resumo por Unidade e Idade** — Seletor de discos aprimorado e modo *"Color by Age"* (`#11`, `#12`).

---

## Licença e Créditos

- Desenvolvido e mantido por [Rafael Comunhão Ferreira](https://github.com/rafaelchampion).
- Conceitos de treemap e paleta inspirados em [disktree](https://github.com/tobi/disktree) de Tobi Lütke e contribuidores (Licença MIT — veja [NOTICE](NOTICE)).
- Licenciado sob a [Licença MIT](LICENSE).
