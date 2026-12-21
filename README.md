# Project Brain Lite

**Yapay Zekâ Destekli Yazılım Projesi Bilgi ve Geliştirici Oryantasyon Sistemi**

YMH219 – Nesne Tabanlı Programlama | ALAA K M MADI

A simple Windows desktop knowledge base for software projects and developer onboarding. Features: project and knowledge CRUD with local SQLite persistence, and planned project-specific AI Q&A and PDF export.

Stack: C#, .NET 10 (`net10.0-windows`), WinForms, DevExpress (`26.1.7`), EF Core (`10.0.16`), SQLite, Ollama, Inno Setup.

## Getting started
Clone the repository and review [environment preparation](docs/ENVIRONMENT.md).

```powershell
dotnet build ProjectBrainLite.sln --configuration Debug
dotnet test ProjectBrainLite.sln --configuration Debug --no-build
dotnet run --project src/ProjectBrainLite/ProjectBrainLite.csproj
```

The SQLite database is initialized automatically on first run at `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db`.

## Documentation
- [Environment verification](docs/ENVIRONMENT.md)
- [Specification](docs/SPEC.md)
- [Implementation plan](docs/PLAN.md)
- [Diagrams](docs/DIAGRAMS.md)
- [Acceptance tests](docs/TESTS.md)
- [Final report outline](docs/REPORT.md)
- [Installer plan](installer/README.md)
- [Implementation rules](AGENTS.md)

## Screenshots (Phase 2)
- [Projeler tab](docs/screenshots/01-main-projeler.png)
- [ProjectForm dialog](docs/screenshots/02-project-form.png)
- [Proje Bilgileri tab](docs/screenshots/03-main-proje-bilgileri.png)
- [KnowledgeForm dialog](docs/screenshots/04-knowledge-form.png)
- [AI Asistan tab (Phase 3 disabled state)](docs/screenshots/05-main-ai-asistan.png)

Status: Phases 0 (Environment), 1 (Models, SQLite EF Core, CRUD), and 2 (DevExpress Turkish UI) completed and verified (`16/16` automated tests passing). Phase 3 (Ollama AI Q&A and XtraReports PDF export), Phase 4 (full verification), Phase 5 (final report), and Phase 6 (Inno Setup installer) are pending. AI assistance must be disclosed in the final report.
