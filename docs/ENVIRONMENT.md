# Windows environment
Prerequisites: Visual Studio 2026 with .NET desktop development, .NET 10 target runtime/SDK, valid DevExpress WinForms/XtraReports installation and package source, Ollama (or optional local `GEMINI_API_KEY`), Inno Setup (for Phase 6).

## Verified local environment (2026-12-21 – 2026-12-22)
- **OS**: Windows 10/11 (`10.0.22631`, `win-x64`)
- **Visual Studio**: Visual Studio Community 2026 (`18.13.12514.329`)
- **.NET SDK & Runtimes**: `.NET SDK 11.0.101` installed with `.NET 10.0.16` runtimes (`Microsoft.NETCore.App 10.0.16`, `Microsoft.WindowsDesktop.App 10.0.16`, `Microsoft.AspNetCore.App 10.0.16`) — builds and runs `TargetFramework=net10.0-windows` natively.
- **DevExpress**: `DevExpress Components v26.1` (`26.1.7`) installed; local NuGet source `DevExpress 26.1 Local` enabled; valid local DevExpress license file detected in `%APPDATA%\DevExpress\DevExpress_License.txt` (not tracked in Git). Package referenced: `DevExpress.Win.Design` `26.1.7` (`SkinStyle.WXI`).
- **EF Core & SQLite**: `Microsoft.EntityFrameworkCore.Sqlite` `10.0.16`. Database created and automatically upgraded on startup at `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db`.
- **AI Providers**:
  - **Local Ollama**: `ollama 0.40.24` installed and reachable at `http://localhost:11434/api/tags` (`project-brain-analyst:latest`, `qwen2.5-coder:3b`, `qwen2.5:1.5b`, `qwen2.5-coder:1.5b`).
  - **Optional Gemini API**: Configured strictly outside Git via `%LOCALAPPDATA%\ProjectBrainLite\.env` (`GEMINI_API_KEY`) or environment variable; verified live with `gemini-3.5-flash-lite` over `https://generativelanguage.googleapis.com/v1beta`.
- **Inno Setup**: Not detected on PATH or standard `Program Files` paths (pending for Phase 6 installer work).

## Solution layout
- Solution: `ProjectBrainLite.sln`
- Application project: `src/ProjectBrainLite/ProjectBrainLite.csproj` (`net10.0-windows`, WinForms + DevExpress) with `Models/`, `Data/`, `Services/`, `Forms/`.
- Test project: `tests/ProjectBrainLite.Tests/ProjectBrainLite.Tests.csproj` (xUnit — `28/28` passing).

## Build and test commands
```powershell
dotnet build ProjectBrainLite.sln --configuration Debug
dotnet test ProjectBrainLite.sln --configuration Debug --no-build --verbosity normal
```
