# CareFlow Unresolved Issues & Open Decisions Register

**Audit Date:** `2026-12-16`  
**Sources:** `D:\careflow\docs\open_issues.md` + Independent Enterprise Architecture Review Board findings.

---

## 1. Blocking Defects Requiring Resolution Before Implementation (`FAIL`)

| ID | Category | Summary of Blocking Issue | Primary Target Files |
| :--- | :--- | :--- | :--- |
| **BLK-01** | Workflow / DB (`DB-F01`, `API-F02`) | Referral acceptance (`respond`) creates `transfer_records` (`UQ(referral_request_id)`), colliding with `POST /api/v1/coordination/transfers`; missing `WHERE status='Available'` check & referral-hospital composite FK. | `DOC-03`, `DOC-05`, `Diagram 17` |
| **BLK-02** | RLS / Auth (`DB-F02`, `Diagram 12`) | Missing pre-tenant auth lookup GUC (`app.current_oidc_subject`) for Diagram 12 Step 6, Hangfire cross-hospital `SystemSweep` RLS policy, `careflow_ai_readonly` view `security_invoker` semantics, and coordinator discovery RLS on `org.*`. | `DOC-03`, `DOC-04`, `DOC-09`, `Diagram 12` |
| **BLK-03** | Audit Integrity (`DB-F03`) | `governance.audit_logs` & `ai.admin_decisions` SHA-256 hash-chaining lacks concurrency lock / partition scope (`pg_advisory_xact_lock` per `hospital_id` + `UNIQUE(hospital_id, prev_entry_hash)`), risking chain forks. | `DOC-03`, `DOC-04`, `DOC-09` |
| **BLK-04** | ERD & Constraints (`DB-F04`) | Diagram 08 omits `HOSPITAL -> ADMIN_DECISION` & `HOSPITAL -> DISPATCH_RECORD` and mismatches `1:0..1` cardinality; `DOC-03` omits `CHECK` constraints (`shortage_alerts`, `beds.status`, `demand_records >= 0`, `admitted_at_utc >= arrived_at_utc`), `bed_occupancy_logs.changed_by` FK, and `WHERE is_deleted = false` unique filters. | `DOC-03`, `Diagram 08` |
| **BLK-05** | Web BFF / SignalR (`API-F01`) | `DOC-08` browser calls `GET /api/v1/auth/signalr-token`, which `DOC-10` Nginx routes past Next.js BFF (`HttpOnly` cookie) directly to `careflow-api`; also SignalR `X-Hospital-Id` header is unsupported on browser WebSocket upgrades. | `DOC-04`, `DOC-05`, `DOC-08`, `DOC-10` |
| **BLK-06** | Package Path Drift (`DEV-F01`) | `revision_change_log.md`, `cross_document_consistency_report.md`, and `diagram_validation_report.md` reference `D:\careflow\docs_revision_1_0_1\` (non-existent on disk because artifacts reside at `D:\careflow\docs\`). | `.md` audit reports in `D:\careflow\docs\` |

---

## 2. Non-Blocking Issues & Open Decisions (`PARTIALLY VERIFIED` / `OPEN DECISION` / `NOT VERIFIED`)

| ID | Status | Summary |
| :--- | :--- | :--- |
| **OI-01** | `OPEN DECISION` | MinIO community container images ceased free updates late 2025; choose audited digest/source build vs. SeaweedFS/Garage before Phase 1. |
| **OI-02** | `OPEN DECISION` | Lock exact `nginx:1.27.x-alpine`, `aspnet:10.0.x`, `python:3.12.x-slim`, and `node:24.x-alpine` patch tags & SHA-256 digests at Phase 1 repo setup. |
| **OI-03** | `OPEN DECISION` | Select commercial production mapping/routing provider (Mapbox vs. Google Maps) prior to production launch (replacing prototype OSM+Leaflet). |
| **OI-04** | `OPEN DECISION` | Finalize `TBD` API schemas for Phase 4–7 capabilities (`#53`, `#55`, `#56`, `#59`, `#63`, `#65`–`#75`, `#84`, `#87`–`#90`) and align `#53`/`#55`/`#84` rows in `DOC-05`. |
| **OI-05** | `OPEN DECISION` | Secure authorized hospital IT partnerships & HIS sandboxes before enabling FHIR R4 / HL7 v2 / DICOM live sync (`#83`). |
| **OI-06** | `OPEN DECISION` | Complete formal DPDP DPIA/legal compliance assessment and refine DPDP crypto-shredding/scrubbing scope across `patients`, `referral_requests`, `handover_records`, and S3 attachments. |
| **OI-07** | `NOT VERIFIED` | Perform visual Microsoft Word rendering inspection (updating TOC fields via `Ctrl+A`, `F9` and checking page breaks). |
| **OI-08** | `OPEN DECISION` | Select AWS S3 Object Lock mode (`Compliance` vs. `Governance`) and exact retention period in Phase 1 Terraform. |
| **OI-09** | `PARTIALLY VERIFIED` | Resolve Android emulator `10.0.2.2:8080` vs. Keycloak `KC_HOSTNAME=localhost` (`adb reverse` or multi-issuer dev config), add `mlflow`/`ECS_WEB->VPCE`/`ECS_API->NAT` to Diagram 06, add `careflow-ai-trainer` invocation clarity, and add role-to-permission matrix in `DOC-01`/`DOC-05`. |
