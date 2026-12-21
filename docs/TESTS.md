# Acceptance tests
All cases initially NOT RUN. Record actual result, date and evidence.
| ID | Scenario | Expected |
|---|---|---|
| T01 | Add/edit/delete project | Grid and DB reflect changes |
| T02 | Blank project name | Validation, no insert |
| T03 | Add/edit/delete knowledge | Correct project only |
| T04 | Switch project | No stale entries or answer |
| T05 | Restart app | Saved records persist |
| T06 | Delete project, cancel then confirm | Cancel preserves; confirm cascades |
| T07 | Ask known question | Real answer grounded in selected project |
| T08 | Ask unknown question | Model acknowledges missing info |
| T09 | Ollama offline | Clear error, UI remains usable |
| T10 | Export PDF with Turkish text | File opens and content matches selection |
| T11 | No selection / empty database | No crash, actions disabled |
| T12 | Install and launch on Windows | Setup works, writable data location |
| T13 | Invalid URL / empty knowledge | Meaningful validation |
