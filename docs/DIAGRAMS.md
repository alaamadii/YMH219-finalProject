# Proposed diagrams (update after implementation)
## ER
```mermaid
erDiagram
 PROJECTS ||--o{ KNOWLEDGE_ITEMS : contains
 PROJECTS { 
 int Id PK
 string Name
 string Description
 string Technologies
 string GitHubUrl
 datetime CreatedAt
 }
 KNOWLEDGE_ITEMS {
 int Id PK
 int ProjectId FK
 string Title
 string Category
 string Content
 datetime CreatedAt
 }
```
## Class
```mermaid
classDiagram
 BaseEntity <|-- Project
 BaseEntity <|-- KnowledgeItem
 Project "1" --> "*" KnowledgeItem
 IRepository <|.. Repository
 IAiService <|.. OllamaAiService
 Repository --> AppDbContext
 MainForm --> IRepository
 MainForm --> IAiService
 MainForm --> PdfService
```
## Activity
```mermaid
flowchart TD
 A[Launch] --> B[Select project]
 B --> C{Action}
 C --> D[Manage project or knowledge]
 C --> E[Ask AI]
 C --> F[Export PDF]
 D --> G{Valid input?}
 G -->|Yes| H[Save and refresh]
 G -->|No| I[Show validation]
 E --> J[Load project knowledge]
 J --> K[Call Ollama]
 K --> L[Display answer or error]
 F --> M[Save PDF]
```
## Use case (PlantUML)
```plantuml
@startuml
actor Developer
rectangle ProjectBrainLite {
 usecase "Manage projects" as P
 usecase "Manage knowledge" as K
 usecase "Ask AI" as A
 usecase "Export PDF" as R
}
Developer --> P
Developer --> K
Developer --> A
Developer --> R
@enduml
```
## Sequence
```mermaid
sequenceDiagram
 actor User
 participant UI as MainForm
 participant DB as Repository
 participant AI as OllamaAiService
 participant LLM as Ollama
 User->>UI: Select project and ask
 UI->>DB: Load selected project knowledge
 DB-->>UI: Knowledge
 UI->>AI: Ask with context
 AI->>LLM: HTTP request
 LLM-->>AI: Answer or error
 AI-->>UI: Result
 UI-->>User: Display result
```
## Interaction / communication
```mermaid
flowchart LR
 U[Developer] -->|1 Ask| F[MainForm]
 F -->|2 Load context| R[Repository]
 R -->|2.1 Read| D[(SQLite)]
 F -->|3 Send context and question| A[OllamaAiService]
 A -->|3.1 HTTP| O[Ollama]
 O -->|3.2 Result| A
 A -->|4 Result| F
 F -->|5 Display| U
```
## Gantt (relative hours)
```mermaid
gantt
 title Planned one-day schedule
 dateFormat HH:mm
 axisFormat %H:%M
 section Build
 Environment :a, 09:00, 30m
 Data :b, after a, 90m
 UI :c, after b, 90m
 AI and PDF :d, after c, 90m
 Tests :e, after d, 60m
 section Delivery
 Report :f, after e, 180m
 Installer :g, after f, 60m
```
