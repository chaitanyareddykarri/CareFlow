# CareFlow Independent Mermaid Diagram Audit (`Diagrams 01–19`)

**Audit Date:** `2026-12-16`  
**Reviewer Role:** Independent Enterprise Architecture Review Board — Diagram & Visual QA  
**Sources Inspected:** All 19 `.mmd` files in `D:\careflow\docs\diagrams\` (re-rendered via headless Chromium `mermaid.min.js`) and all 12 `.docx` embedded `word/media/*` binaries.

---

## 1. Diagram Syntax, Render & SHA-256 Parity Results

- **Syntax & Headless Render:** **PASS** — 19/19 `.mmd` files currently on disk in `D:\careflow\docs\diagrams\` parsed and rendered cleanly with zero Mermaid errors.
- **Word Embedding Parity:** **PASS** — Every one of the 19 embedded PNGs inside the 12 `.docx` files matched SHA-256 hashes of the freshly rendered `.mmd` files (`0` stale embeddings, `0` missing placeholders).

## 2. Per-Diagram Architecture Consistency Verdicts

| # | Diagram File | Embedded In | Verdict | Findings / Required Fixes |
| :--- | :--- | :--- | :--- | :--- |
| 01 | `01_system_context.mmd` | `DOC-01` | **PASS** | Accurate users, external boundaries, and protocols. |
| 02 | `02_container_architecture.mmd` | `DOC-02` | **PASS** | Accurate clients, proxy, `.NET 10`, FastAPI + training worker, `careflow_ai_readonly`, PG 18, S3 Object Lock. |
| 03 | `03_application_component_architecture.mmd` | `DOC-02` | **PASS** | Consistent layers, `/internal/v1/*`, `hangfire` schema, `careflow_ai_readonly`. |
| 04 | `04_local_dev_config_a.mmd` | `DOC-10` | **PARTIALLY VERIFIED** | Config A ports (`5432`, `6379`, `8080`, `9000/9001`, `5000/5001`) accurate; `MINIO` omits pinning note and `PY_LOC` container vs venv note; omits `careflow-ai-trainer`. |
| 05 | `05_container_dev_config_b.mmd` | `DOC-10` | **PARTIALLY VERIFIED** | Nginx `80:80` proxy resolves `localhost:5000` mismatch; minor issues: mobile emulator `10.0.2.2:8080` conflicts with `KC_HOSTNAME=localhost`, omits `/hubs/*` labels, abbreviates image tags, omits `careflow-ai-trainer`. |
| 06 | `06_aws_production_deployment.mmd` | `DOC-10` | **PARTIALLY VERIFIED** | Cloud Map, VPC Endpoints, RDS `SslMode=VerifyFull`, S3 Object Lock present; omits `mlflow`, `ECS_WEB -> VPCE`, `ECS_API -> NAT`, and routes `ECS_WEB --> ECS_API` directly. |
| 07 | `07_postgresql_storage_architecture.mmd` | `DOC-03` | **PASS** | 100% 1:1 parity with `DOC-03` 41 application tables across 11 schemas + `hangfire` (12 total). |
| 08 | `08_complete_er_diagram.mmd` | `DOC-03` | **FAIL** | All 41 entities present, **but** omits `HOSPITAL ||--o{ ADMIN_DECISION` and `HOSPITAL ||--o{ DISPATCH_RECORD`, and uses `1:0..1` on `STAFF_MEMBER` (`user_id`) and `DISPATCH_RECORD` (`transfer_record_id`) where `DOC-03` lacks `UQ` constraints. |
| 09 | `09_backend_modular_monolith.mmd` | `DOC-04` | **PASS** | All 18 modules, RLS interceptor, hash-chained audit, and `/internal/v1/*` aligned. |
| 10 | `10_api_realtime_background_flow.mmd` | `DOC-02` | **PASS** | Post-commit SignalR/events, UUID-only Hangfire, SSRF-validated webhooks accurate. |
| 11 | `11_ai_forecasting_pipeline.mmd` | `DOC-06` | **PASS** | `careflow_ai_readonly`, surge preservation, sparse routing, guarded metrics, `/internal/v1/*` aligned. |
| 12 | `12_auth_tenant_isolation_flow.mmd` | `DOC-04` | **FAIL** | Step 6 (`IAM` DB lookup) executes *before* Step 8 (`set_config`), which would fail closed under `user_role_assignments` RLS without a pre-tenant `oidc_subject`/`user_id` GUC. |
| 13 | `13_hospital_onboarding_readiness_workflow.mmd` | `DOC-09` | **PASS** | All 5 readiness states (`Unverified`, `Available`, `Constrained`, `Unavailable`, `Stale`) & transitions consistent. |
| 14 | `14_demand_forecasting_capacity_workflow.mmd` | `DOC-06` | **PASS** | Uses `POST /api/v1/hospitals/{hospitalId}/demand/ingest`, `NULLS NOT DISTINCT`, and `POST /internal/v1/forecasts/run`. |
| 15 | `15_shortage_alert_recommendation_workflow.mmd` | `DOC-06` | **PARTIALLY VERIFIED** | Canonical `#31` routes present; step 5 omits `(X-Correlation-Id + Service Token)` label and steps 7a/7b abbreviate `/decide` path. |
| 16 | `16_hospital_matching_workflow.mmd` | `DOC-09` | **PASS** | Correctly uses `Haversine / Bounding-Box Distance Filter (OSM Adapter)` and freshness gating. |
| 17 | `17_referral_transfer_handover_workflow.mmd` | `DOC-09` | **FAIL** | Replicates `respond` -> `transfer_records` creation vs `POST /api/v1/coordination/transfers` collision (`DB-F01`), omits `TBD` on `dispatches (#56)`, and mislabels `telemetry & pre-arrival` as `(#57, #59)` instead of `(#54, #57)`. |
| 18 | `18_cicd_migration_pipeline.mmd` | `DOC-10` | **PARTIALLY VERIFIED** | Fixed `STG_MIG -> STG_DEPLOY` order & `:latest` gate; omits mobile EAS/Fastlane build pipeline documented in `DOC-07`. |
| 19 | `19_development_roadmap.mmd` | `DOC-11` | **PARTIALLY VERIFIED** | Dependencies P1–P7 clean; node `P4` omits `(UI Prep / fleet-gated)` caveat for ambulance ops. |
