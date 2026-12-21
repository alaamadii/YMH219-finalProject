# System diagrams (updated through Phase 3)

## ER (implemented in Phase 1)
```mermaid
erDiagram
 Projects ||--o{ KnowledgeItems : "contains (CASCADE DELETE)"
 Projects {
  int Id PK
  string Name
  string Description
  string Technologies
  string GitHubUrl
  datetime CreatedAt "UTC"
 }
 KnowledgeItems {
  int Id PK
  int ProjectId FK "Indexed"
  string Title
  string Category "Kurulum|Mimari|Veritabani|Diger"
  string Content
  datetime CreatedAt "UTC"
 }
```

## Class (implemented through Phase 3)
```mermaid
classDiagram
 class BaseEntity {
  <<abstract>>
  +int Id
  +DateTime CreatedAt
  +Validate()*
 }
 class Project {
  +string Name
  +string Description
  +string Technologies
  +string GitHubUrl
  +List~KnowledgeItem~ KnowledgeItems
  +Validate()
  +IsValidHttpUrl(string) bool
 }
 class KnowledgeItem {
  +int ProjectId
  +string Title
  +string Category
  +string Content
  +Project Project
  +Validate()
  +IsValidCategory(string) bool
 }
 class IRepository~T~ {
  <<interface>>
  +GetAll() List~T~
  +Find(predicate) List~T~
  +GetById(int) T
  +Add(T) T
  +Update(T)
  +Delete(int) bool
 }
 class Repository~T~
 class AppDbContext
 class DatabaseInitializer
 class IAiService {
  <<interface>>
  +string Endpoint
  +string SelectedModel
  +GetAvailableModelsAsync() Task~List~string~~
  +AskAsync(Project, List~KnowledgeItem~, string) Task~string~
 }
 class OllamaAiService {
  +BuildSystemPrompt() string
  +BuildUserPrompt(Project, List~KnowledgeItem~, string) string
 }
 class PdfService {
  +ExportProjectToPdf(Project, List~KnowledgeItem~, string)
  +BuildProjectReport(Project, List~KnowledgeItem~) XtraReport
 }
 class MainForm
 class ProjectForm
 class KnowledgeForm

 BaseEntity <|-- Project
 BaseEntity <|-- KnowledgeItem
 Project "1" --> "*" KnowledgeItem
 IRepository <|.. Repository
 Repository --> AppDbContext
 DatabaseInitializer --> AppDbContext
 IAiService <|.. OllamaAiService
 MainForm --> IRepository
 MainForm --> IAiService
 MainForm --> PdfService
 MainForm --> ProjectForm : opens modal
 MainForm --> KnowledgeForm : opens modal
```

## Activity
```mermaid
flowchart TD
 A[Launch & DatabaseInitializer.Initialize] --> B[Load MainForm & detect Ollama models]
 B --> C{Action}
 C --> D[Projeler: Add/Edit/Delete via ProjectForm]
 C --> E[Proje Bilgileri: Select project & manage KnowledgeForm]
 C --> F[AI Asistan: Select project/model & ask question]
 C --> P[Projeler: Export PDF via SaveFileDialog]
 D --> G{Valid input?}
 E --> G
 G -->|Yes| H[Save via Repository & refresh grids/selectors]
 G -->|No| I[Show Turkish validation warning]
 F --> J[Load selected project knowledge only]
 J --> K[Async HTTP POST to Ollama /api/chat]
 K --> L[Display Turkish answer or clear error]
 P --> M[Build XtraReport & save Turkish PDF]
```

## Use case (PlantUML)
```plantuml
@startuml
actor Developer
rectangle ProjectBrainLite {
 usecase "Manage projects" as P
 usecase "Manage knowledge" as K
 usecase "Ask AI (Ollama)" as A
 usecase "Export PDF (XtraReports)" as R
}
Developer --> P
Developer --> K
Developer --> A
Developer --> R
@enduml
```

## Sequence (AI Q&A flow — implemented in Phase 3)
```mermaid
sequenceDiagram
 actor User
 participant UI as MainForm
 participant Repo as Repository~KnowledgeItem~
 participant AI as OllamaAiService
 participant LLM as Local Ollama (11434)
 User->>UI: Select project, choose model, click Soru Sor
 UI->>Repo: Find(k => k.ProjectId == selectedProject.Id)
 Repo-->>UI: Selected project knowledge only
 UI->>AI: AskAsync(project, knowledge, question, ct)
 AI->>LLM: POST /api/chat (Turkish prompt + data block)
 LLM-->>AI: Grounded Turkish answer or HTTP/timeout error
 AI-->>UI: Result (discarded if project changed)
 UI-->>User: Display read-only answer or clear Turkish error
```

## Interaction / communication
```mermaid
flowchart LR
 U[Developer] -->|1 Select / Ask / Export| F[MainForm]
 F -->|2 Repository CRUD| R[Repository]
 R -->|2.1 Short-lived context| D[(SQLite in LocalAppData)]
 F -->|3 AskAsync| A[OllamaAiService]
 A -->|3.1 HTTP localhost:11434| O[Ollama]
 O -->|3.2 JSON response| A
 A -->|4 Turkish answer| F
 F -->|5 ExportProjectToPdf| P[PdfService / XtraReports]
 P -->|5.1 Write .pdf| PDF[(PDF File)]
 F -->|6 Display result| U
```

## Gantt (relative hours)
```mermaid
gantt
 title Planned one-day schedule
 dateFormat HH:mm
 axisFormat %H:%M
 section Build
 Environment (Done) :done, a, 09:00, 30m
 Data (Done) :done, b, after a, 90m
 UI (Done) :done, c, after b, 90m
 AI and PDF (Done) :done, d, after c, 90m
 Tests :e, after d, 60m
 section Delivery
 Report :f, after e, 180m
 Installer :g, after f, 60m
```
