# One-day implementation plan (estimated 10 hours)
| Phase | Duration | Status | Exit criteria |
|---|---:|---|---|
| 0 Environment | 0.5h | Completed (2026-12-21) | SDK/runtime, valid DevExpress `26.1.7`, EF Core SQLite `10.0.16`, and Ollama checked |
| 1 Data | 1.5h | Completed (2026-12-21) | `BaseEntity`, `Project`, `KnowledgeItem`, `AppDbContext`, `DatabaseInitializer`, `IRepository<T>`, `Repository<T>`, validation, cascade delete, and tests verified |
| 2 UI | 1.5h | Completed (2026-12-21) | `MainForm` (WXI skin, sidebar over 3 Turkish tabs, detail/preview cards), `ProjectForm`, `KnowledgeForm`, CRUD workflows, UI tests, and screenshots verified |
| 3 AI/PDF | 1.5h | Completed (2026-12-22) | `IAiService`, `OllamaAiService`, `GeminiAiService`, `ProjectFileReader` (BFS folder/doc import), `PdfService` (XtraReports), live answers, readable Turkish PDF, and sample PDF verified |
| 4 Verification | 1h | Completed (2026-12-22) | `28/28` automated tests passing (`0` warnings, `0` errors), live Windows desktop verification and visual inspection of all screenshots and PDF completed |
| 5 Report | 3h | Completed (2026-12-22) | Actual screenshots, updated ER/UML diagrams, complete final report (`docs/REPORT.md`), and complete `README.md` finalized |
| 6 Installer | 1h | Pending | `setup.exe` install/uninstall and demo verified (requires Inno Setup installation) |

Commit each actual milestone; do not manufacture history. Update docs after each phase.
