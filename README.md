# Project Brain Lite

**Yapay Zekâ Destekli Yazılım Projesi Bilgi ve Geliştirici Oryantasyon Sistemi**

YMH219 – Nesne Tabanlı Programlama | ALAA K M MADI

A simple Windows desktop knowledge base for software projects and developer onboarding. Features: project and knowledge CRUD with local SQLite persistence, project-scoped local AI Q&A via Ollama, and Turkish PDF project report export via DevExpress XtraReports.

Stack: C#, .NET 10 (`net10.0-windows`), WinForms, DevExpress (`26.1.7`), EF Core (`10.0.16`), SQLite, Ollama (`0.40.24`), Inno Setup (planned for Phase 6).

## Getting started
Clone the repository and review [environment preparation](docs/ENVIRONMENT.md).

```powershell
dotnet build ProjectBrainLite.sln --configuration Debug
dotnet test ProjectBrainLite.sln --configuration Debug --no-build
dotnet run --project src/ProjectBrainLite/ProjectBrainLite.csproj
```

- **Local SQLite database**: initialized automatically on first run at `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db`.
- **Local Ollama configuration**: defaults to `http://localhost:11434` and auto-detects installed models from `/api/tags`. Optional environment overrides: `PROJECTBRAIN_OLLAMA_URL`, `PROJECTBRAIN_OLLAMA_MODEL`.

## Documentation
- [Environment verification](docs/ENVIRONMENT.md)
- [Specification](docs/SPEC.md)
- [Implementation plan](docs/PLAN.md)
- [Diagrams](docs/DIAGRAMS.md)
- [Acceptance tests](docs/TESTS.md)
- [Final report outline](docs/REPORT.md)
- [Installer plan](installer/README.md)
- [Implementation rules](AGENTS.md)

## Screenshots & Sample PDF (Phases 2–3)
- [Projeler tab (with PDF export)](docs/screenshots/01-main-projeler.png)
- [ProjectForm dialog](docs/screenshots/02-project-form.png)
- [Proje Bilgileri tab](docs/screenshots/03-main-proje-bilgileri.png)
- [KnowledgeForm dialog](docs/screenshots/04-knowledge-form.png)
- [AI Asistan tab — grounded live Ollama answer](docs/screenshots/05-main-ai-asistan.png)
- [AI Asistan tab — missing information acknowledgement](docs/screenshots/06-main-ai-unknown.png)
- [Sample PDF report (DevExpress XtraReports)](docs/samples/sample-project-report.pdf)

Status: Phases 0 (Environment), 1 (Models, SQLite EF Core, CRUD), 2 (DevExpress Turkish UI), and 3 (Ollama AI integration and DevExpress XtraReports PDF export) completed and verified (`25/25` automated tests passing). Phase 4 (full verification), Phase 5 (final academic report), and Phase 6 (Inno Setup installer) are pending. AI assistance must be disclosed in the final report.
