# System diagrams (updated through Phase 2)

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

## Class (Phase 1 & Phase 2 implemented; Phase 3 services planned)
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
 class MainForm
 class ProjectForm
 class KnowledgeForm
 class IAiService {
  <<interface - Phase 3 planned>>
 }
 class OllamaAiService {
  <<Phase 3 planned>>
 }
 class PdfService {
  <<Phase 3 planned>>
 }

 BaseEntity <|-- Project
 BaseEntity <|-- KnowledgeItem
 Project "1" --> "*" KnowledgeItem
 IRepository <|.. Repository
 Repository --> AppDbContext
 DatabaseInitializer --> AppDbContext
 MainForm --> IRepository
 MainForm --> ProjectForm : opens modal
 MainForm --> KnowledgeForm : opens modal
 IAiService <|.. OllamaAiService
 MainForm ..> IAiService : Phase 3
 MainForm ..> PdfService : Phase 3
```

## Activity
```mermaid
flowchart TD
 A[Launch & DatabaseInitializer.Initialize] --> B[Load MainForm with 3 tabs]
 B --> C{Action}
 C --> D[Projeler: Add/Edit/Delete via ProjectForm]
 C --> E[Proje Bilgileri: Select project & manage KnowledgeForm]
 C --> F[AI Asistan: Phase 3 pending - disabled]
 D --> G{Valid input?}
 E --> G
 G -->|Yes| H[Save via Repository & refresh grids/selectors]
 G -->|No| I[Show Turkish validation warning]
```

## Use case (PlantUML)
```plantuml
@startuml
actor Developer
rectangle ProjectBrainLite {
 usecase "Manage projects (Implemented)" as P
 usecase "Manage knowledge (Implemented)" as K
 usecase "Ask AI (Phase 3 planned)" as A
 usecase "Export PDF (Phase 3 planned)" as R
}
Developer --> P
Developer --> K
Developer --> A
Developer --> R
@enduml
```

## Sequence (Phase 2 CRUD implemented; Phase 3 AI planned)
```mermaid
sequenceDiagram
 actor User
 participant UI as MainForm / ModalForm
 participant Repo as Repository~T~
 participant DB as AppDbContext (SQLite)
 User->>UI: Add / Edit / Delete record
 UI->>UI: Validate() with Turkish messages
 UI->>Repo: Add / Update / Delete
 Repo->>DB: Short-lived DbContext SaveChanges()
 DB-->>Repo: Persisted result
 Repo-->>UI: Updated state
 UI-->>User: Refresh GridControl and LookUpEdit
```

## Interaction / communication (planned full flow through Phase 3)
```mermaid
flowchart LR
 U[Developer] -->|1 Select / CRUD| F[MainForm]
 F -->|2 Repository call| R[Repository]
 R -->|2.1 Short-lived context| D[(SQLite in LocalAppData)]
 F -.->|3 Phase 3 AI| A[OllamaAiService]
 A -.->|3.1 HTTP localhost:11434| O[Ollama]
 O -.->|3.2 Result| A
 A -.->|4 Result| F
 F -->|5 Display| U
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
 AI and PDF :d, after c, 90m
 Tests :e, after d, 60m
 section Delivery
 Report :f, after e, 180m
 Installer :g, after f, 60m
```
