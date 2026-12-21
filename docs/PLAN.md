# One-day implementation plan (estimated 10 hours)
| Phase | Duration | Status | Exit criteria |
|---|---:|---|---|
| 0 Environment | 0.5h | Completed (2026-12-21) | SDK/runtime, valid DevExpress `26.1.7`, EF Core SQLite `10.0.16`, and Ollama checked |
| 1 Data | 1.5h | Completed (2026-12-21) | `BaseEntity`, `Project`, `KnowledgeItem`, `AppDbContext`, `DatabaseInitializer`, `IRepository<T>`, `Repository<T>`, validation, cascade delete, and tests verified |
| 2 UI | 1.5h | Completed (2026-12-21) | `MainForm` (3 Turkish tabs), `ProjectForm`, `KnowledgeForm`, CRUD workflows, UI tests, and screenshots verified |
| 3 AI/PDF | 1.5h | Completed (2026-12-21) | `IAiService`, `OllamaAiService`, `PdfService` (XtraReports), live Ollama Turkish answers, readable Turkish PDF, tests (`25/25`), screenshots, and sample PDF verified |
| 4 Verification | 1h | Pending | Full acceptance test matrix executed, bugs fixed |
| 5 Report | 3h | Pending | Actual screenshots, updated diagrams, completed final report |
| 6 Installer | 1h | Pending | `setup.exe` install/uninstall and demo verified |

Commit each actual milestone; do not manufacture history. Update docs after each phase. Stop scope expansion.
