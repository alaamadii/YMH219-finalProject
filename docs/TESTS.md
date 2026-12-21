# Acceptance tests
Record actual result, date, and evidence for each scenario. Automated test suite (`tests/ProjectBrainLite.Tests`): **16/16 passed** on **2026-12-21** (`dotnet test ProjectBrainLite.sln --configuration Debug --no-build`).

| ID | Scenario | Expected | Status | Date | Evidence |
|---|---|---|---|---|---|
| T01 | Add/edit/delete project | Grid and DB reflect changes | PASS | 2026-12-21 | `DataLayerTests.ProjectCrud_AddReadUpdateDelete_WorksAndPersistsAcrossShortLivedContexts`, `UiWorkflowTests.MainForm_ProjectAndKnowledgeWorkflow_RefreshesGridsAndIsolatesByProject`, `docs/screenshots/01-main-projeler.png`, `docs/screenshots/02-project-form.png` |
| T02 | Blank project name | Validation, no insert | PASS | 2026-12-21 | `DataLayerTests.ProjectValidation_BlankName_ThrowsAndDoesNotInsert`, `UiWorkflowTests.ProjectForm_ValidatesTurkishRulesAndPopulatesProjectData` |
| T03 | Add/edit/delete knowledge | Correct project only | PASS | 2026-12-21 | `DataLayerTests.KnowledgeItemCrud_IsScopedToProjectAndSupportsAllAllowedCategories`, `UiWorkflowTests.MainForm_ProjectAndKnowledgeWorkflow_RefreshesGridsAndIsolatesByProject`, `docs/screenshots/03-main-proje-bilgileri.png`, `docs/screenshots/04-knowledge-form.png` |
| T04 | Switch project | No stale entries or answer | PASS | 2026-12-21 | `UiWorkflowTests.MainForm_ProjectAndKnowledgeWorkflow_RefreshesGridsAndIsolatesByProject` (verified knowledge grid filters strictly by `ProjectId` and AI answer area clears on project change) |
| T05 | Restart app | Saved records persist | PASS | 2026-12-21 | `DataLayerTests.ProjectCrud_AddReadUpdateDelete_WorksAndPersistsAcrossShortLivedContexts` (new repository/context reads persisted data) + live `ProjectBrainLite.exe` launch creating `%LOCALAPPDATA%\ProjectBrainLite\projectbrainlite.db` |
| T06 | Delete project, cancel then confirm | Cancel preserves; confirm cascades | PARTIAL (Data + UI refresh PASS; manual cancel click pending Phase 4) | 2026-12-21 | `DataLayerTests.DeleteProject_CascadesToItsKnowledgeItemsOnly`, `UiWorkflowTests.MainForm_ProjectAndKnowledgeWorkflow_RefreshesGridsAndIsolatesByProject`; confirmation dialog wired in `MainForm.OnDeleteProjectClick` |
| T07 | Ask known question | Real answer grounded in selected project | NOT RUN | — | Pending Phase 3 (Ollama AI integration); UI placeholder captured in `docs/screenshots/05-main-ai-asistan.png` |
| T08 | Ask unknown question | Model acknowledges missing info | NOT RUN | — | Pending Phase 3 (Ollama AI integration) |
| T09 | Ollama offline | Clear error, UI remains usable | NOT RUN | — | Pending Phase 3 (Ollama AI integration) |
| T10 | Export PDF with Turkish text | File opens and content matches selection | NOT RUN | — | Pending Phase 3 (DevExpress XtraReports PDF export) |
| T11 | No selection / empty database | No crash, actions disabled | PASS | 2026-12-21 | `DataLayerTests.EmptyDatabaseAndMissingRecords_HandledWithoutCrash`, `UiWorkflowTests.MainForm_EmptyDatabase_ShowsThreeTurkishTabsAndDisablesSelectionActions` |
| T12 | Install and launch on Windows | Setup works, writable data location | NOT RUN | — | Pending Phase 6 (Inno Setup installer) |
| T13 | Invalid URL / empty knowledge | Meaningful validation | PASS | 2026-12-21 | `DataLayerTests.ProjectValidation_InvalidGitHubUrl_ThrowsAndDoesNotInsert`, `DataLayerTests.KnowledgeItemValidation_RejectsInvalidFieldsAndForeignKey`, `UiWorkflowTests.ProjectForm_ValidatesTurkishRulesAndPopulatesProjectData`, `UiWorkflowTests.KnowledgeForm_ValidatesTurkishRulesAndListsAllowedCategories` |
