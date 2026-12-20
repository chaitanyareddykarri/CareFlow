# Cross-Document Consistency Report

**Revision:** `1.0.2`  
**Status:** `Revision 1.0.2 — Pending Independent Verification`  
**Scope:** All 12 `.docx` documents (`DOC-01` through `DOC-12`) and all 19 `.mmd` diagrams in `D:\careflow\docs\`.  

---

## Consistency Matrix Across Documents (Revision 1.0.2)

| Check Area | Target State | Verification Summary |
| :--- | :--- | :--- |
| **Package Location & Versioning** | All 12 `.docx`, 19 `.mmd`, and 7 `.md` reports in `D:\careflow\docs\` at `1.0.2` | Updated in place (`BLK-06`); stale `docs_revision_1_0_1` references removed; status set to `Revision 1.0.2 — Pending Independent Verification`. |
| **Referral & Transfer Lifecycle** | 9 separated operations (`respond` bed hold vs. `POST /transfers` initiation) | Aligned across `DOC-01`, `DOC-03`, `DOC-04`, `DOC-05`, `DOC-09`, `DOC-12`, and Diagrams `08`, `17`. |
| **PostgreSQL RLS & Hangfire** | `AuthBootstrap`, `Hospital`, `HospitalDiscovery`, `RegionalAggregation`, `SystemSweep`, `security_invoker=true` views | Aligned across `DOC-03`, `DOC-04`, `DOC-06`, `DOC-09`, and Diagrams `02`, `04`, `05`, `06`, `11`, `12`. |
| **Audit Hash-Chain & DPDP** | Per-hospital advisory lock (`acquire_chain_head`), RFC 8785 JCS, S3 Object Lock, per-patient `patient_dek_wrapped` | Aligned across `DOC-03`, `DOC-04`, `DOC-09`, and Diagrams `15`, `17`. |
| **Next.js BFF & SignalR** | `/api/auth/signalr-token` BFF proxy, 60s memory-only token, headerless WS + `JoinHospitalGroup` | Aligned across `DOC-02`, `DOC-04`, `DOC-05`, `DOC-08`, `DOC-10`, and Diagrams `02`, `05`, `12`. |
| **Role-Permission Matrix** | 12 canonical roles (`DOC-01 Table 3`) mapped to API permissions (`DOC-04 Table 5`, `DOC-05`, `DOC-09`) | Aligned across `DOC-01`, `DOC-04`, `DOC-05`, `DOC-09`. |
| **Docker Pinning & Mobile OIDC** | `nginx:1.30.9-alpine`, `aspnet:10.0.16-noble`, `python:3.12.16-slim-bookworm`, `node:24.24.0-alpine`, `adb reverse` | Aligned across `DOC-02`, `DOC-07`, `DOC-10`, `DOC-11`, and Diagrams `04`, `05`, `06`, `18`. |
| **90 Feature Concepts** | `#1`–`#90` verbatim names, Groups A–J, `Planned — Not Implemented`, `#76/#77/#79/#81` Phase 1, `#31` vs `#72` | Verified across `DOC-01`, `DOC-11`, `DOC-12`, and Diagram `19`. |
