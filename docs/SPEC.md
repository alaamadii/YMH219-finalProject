# MVP specification
Academic title: Yapay Zekâ Destekli Yazılım Projesi Bilgi ve Geliştirici Oryantasyon Sistemi.
Goal: a developer selects a software project, reads its stored onboarding knowledge (and optional linked local project folder/docs), and asks questions about it.
Single local user; no authentication, tasks, GitHub API integration, RAG, or dashboards.
## Functional requirements
- FR1 Projects: add/list/edit/delete; name required, description, technologies, optional valid HTTP(S) GitHub URL, and optional local project folder/file path (`LocalPath`). Confirm deletion including related knowledge.
- FR2 Knowledge: add/list/edit/delete entries for selected project; title, category and content required. Categories: Kurulum, Mimari, Veritabanı, Diğer. Supports automatic/on-demand import of documentation files from the project's local folder (`Klasörden Tara`) without duplicates.
- FR3 AI: selected project + question + only its knowledge + optional filtered local project files sent via `HttpClient` to `IAiService` (`GeminiAiService` when a local gitignored `GEMINI_API_KEY` is configured, or local `OllamaAiService` at `http://localhost:11434` by default). Answer in Turkish plain text; state missing information, never invent. Async request, loading indicator, timeout, cancellation on project switch, clear error, no fake responses. Treat stored content and source files as data, not instructions.
- FR4 PDF: export selected project and its knowledge to a readable PDF using DevExpress XtraReports; save dialog, Turkish characters, handle errors.
- FR5 persistence: data survives restart; refresh views after changes; changing project clears stale knowledge and AI answer.
## UI
MainForm (XtraForm, DevExpress WXI skin), sidebar navigation over XtraTabControl with Projeler, Proje Bilgileri, AI Asistan. GridControl lists, SimpleButton actions, TextEdit/MemoEdit input, LookUpEdit project selector, detail/preview cards. ProjectForm and KnowledgeForm modal editors. AI tab: project & model selectors, question input, Ask button, loading indicator, read-only answer. Disable actions without selection; Turkish validation messages.
## Data
SQLite + EF Core 10 compatible packages. Database in LocalApplicationData/ProjectBrainLite, not repository or Program Files. Projects(Id PK, Name, Description, Technologies, GitHubUrl, LocalPath, CreatedAt); KnowledgeItems(Id PK, ProjectId FK, Title, Category, Content, CreatedAt). Required FK, cascade delete after confirmation, index ProjectId. UTC timestamps. Use fresh short-lived DbContext per operation. Initialize and safely upgrade schema on first run.
## OOP
BaseEntity (Id, CreatedAt); Project and KnowledgeItem inherit it. Encapsulation through validation methods/properties; IRepository<T> and Repository<T> for generic CRUD; IAiService implemented by OllamaAiService and GeminiAiService; ProjectFileReader; PdfService. List<T> for results. UI calls services/repositories; no SQL in forms. Handle exceptions at UI boundary. No artificial inheritance.
## Nonfunctional
Simple responsive layout, no network dependency for CRUD or PDF export, no secret logging or committed API keys, predictable errors, readable code, reproducible build/tests. AI uses configured local Gemini API key (stored outside Git) or running local Ollama (`localhost:11434`) with detected installed models.
