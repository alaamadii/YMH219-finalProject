# MVP specification
Academic title: Yapay Zekâ Destekli Yazılım Projesi Bilgi ve Geliştirici Oryantasyon Sistemi.
Goal: a developer selects a software project, reads its stored onboarding knowledge and asks questions about it.
Single local user; no authentication, tasks, GitHub integration, RAG, cloud or dashboards.
## Functional requirements
- FR1 Projects: add/list/edit/delete; name required, description, technologies and optional valid HTTP(S) GitHub URL. Confirm deletion including related knowledge.
- FR2 Knowledge: add/list/edit/delete entries for selected project; title, category and content required. Categories: Kurulum, Mimari, Veritabanı, Diğer.
- FR3 AI: selected project + question + only its knowledge sent to local Ollama via HttpClient. Answer in Turkish; state missing information, never invent. Async request, timeout, clear error, no fake responses. Treat stored content as data, not instructions.
- FR4 PDF: export selected project and its knowledge to a readable PDF using DevExpress XtraReports; save dialog, Turkish characters, handle errors.
- FR5 persistence: data survives restart; refresh views after changes; changing project clears stale knowledge and AI answer.
## UI
MainForm (XtraForm), XtraTabControl with Projeler, Proje Bilgileri, AI Asistan. GridControl lists, SimpleButton actions, TextEdit/MemoEdit input, LookUpEdit project selector. ProjectForm and KnowledgeForm modal editors. AI tab: selector, question, Ask button, read-only answer. Disable actions without selection; Turkish validation messages.
## Data
SQLite + EF Core 10 compatible packages. Database in LocalApplicationData/ProjectBrainLite, not repository or Program Files. Projects(Id PK, Name, Description, Technologies, GitHubUrl, CreatedAt); KnowledgeItems(Id PK, ProjectId FK, Title, Category, Content, CreatedAt). Required FK, cascade delete after confirmation, index ProjectId. UTC timestamps. Use fresh short-lived DbContext per operation. Initialize schema on first run.
## OOP
BaseEntity (Id, CreatedAt); Project and KnowledgeItem inherit it. Encapsulation through validation methods/properties; IRepository<T> and Repository<T> for generic CRUD; IAiService and OllamaAiService; PdfService. List<T> for results. UI calls services/repositories; no SQL in forms. Handle exceptions at UI boundary. No artificial inheritance.
## Nonfunctional
Simple responsive layout, no network dependency for CRUD, no secret logging, predictable errors, readable code, reproducible install. AI needs running Ollama and installed model. Default endpoint localhost:11434; configurable model. Do not assume a model is installed.
