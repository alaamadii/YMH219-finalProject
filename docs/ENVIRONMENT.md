# Windows environment
Prerequisites: Visual Studio 2026 with .NET desktop development, .NET 10 SDK, valid DevExpress WinForms/XtraReports installation and package source, Ollama, Inno Setup.
Run PowerShell: `dotnet --info`, `dotnet --list-sdks`, `Get-Command ollama -ErrorAction SilentlyContinue`, `ollama list`, `Invoke-RestMethod http://localhost:11434/api/tags`.
Create a minimal DevExpress WinForms .NET 10 application in Visual Studio and build/run it before adding dependencies. Use installed compatible DevExpress versions; do not guess package versions or commit private feed credentials. Add matching EF Core SQLite 10.x packages after SDK verification. Select an installed Ollama model; if none, choose a small model appropriate for available hardware. Configure endpoint/model locally.
Expected solution: ProjectBrainLite.sln or .slnx; src/ProjectBrainLite/ with Models, Data, Services, Forms. One app project; optional test project. Use Visual Studio designer or simple programmatic DevExpress layouts, not both for the same controls.
Local verification pending; no Windows build has been performed remotely.
