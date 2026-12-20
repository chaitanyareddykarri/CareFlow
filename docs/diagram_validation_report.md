# Diagram Validation Report

**Revision:** `1.0.2`  
**Status:** `Revision 1.0.2 — Pending Independent Verification`  
**Directory:** `D:\careflow\docs\diagrams\`  
**Renderer:** Headless Chromium + Mermaid (`mermaid.min.js`), strict Navy (`#1B365D`) / Black / Neutral Grey / White palette.

---

## Validation Status Across All 19 Mermaid Diagrams

| # | Filename | Target Word Doc(s) | Revision 1.0.2 Updates Applied |
| :--- | :--- | :--- | :--- |
| 01 | `01_system_context.mmd` | `DOC-01` | Preserved intact; valid. |
| 02 | `02_container_architecture.mmd` | `DOC-02` | Updated Nginx BFF/API routing, `Keycloak 26.8.3`, `PG 18.7`, `Redis 7.4.12`, `RabbitMQ 4.1.4`, `OI-01` local S3, `security_invoker=true` AI views. |
| 03 | `03_application_component_architecture.mmd` | `DOC-02` | Aligned `careflow_ai_readonly` views & `hangfire` schema. |
| 04 | `04_local_dev_config_a.mmd` | `DOC-10` | Added `adb reverse` mobile flow, `careflow-s3` (`OI-01`), `careflow-ai-trainer` batch node, and `security_invoker` views. |
| 05 | `05_container_dev_config_b.mmd` | `DOC-10` | Added `adb reverse` single-issuer mobile flow, `/api/auth/*` BFF & `/hubs/*` proxy paths, full pinned tags (`nginx:1.30.9-alpine`, `aspnet:10.0.16-noble`, `python:3.12.16-slim-bookworm`, `node:24.24.0-alpine`), and `careflow-ai-trainer`. |
| 06 | `06_aws_production_deployment.mmd` | `DOC-10` | Added `mlflow`, `ECS_TRAIN` (`RunTask`), `ECS_WEB -> Cloud Map -> ECS_API`, `ECS_WEB -> VPCE`, `ECS_API -> NAT`, and `security_invoker` RDS read arrows. |
| 07 | `07_postgresql_storage_architecture.mmd` | `DOC-03` | 100% parity with 41 tables across 11 app schemas + `hangfire` schema. |
| 08 | `08_complete_er_diagram.mmd` | `DOC-03` | Added `HOSPITAL -> ADMIN_DECISION`, `HOSPITAL -> DISPATCH_RECORD`, `USER -> BED_OCCUPANCY_LOG`, `BED/USER -> REFERRAL_REQUEST`; fixed `1:N` cardinalities on `STAFF_MEMBER` & `DISPATCH_RECORD`. |
| 09 | `09_backend_modular_monolith.mmd` | `DOC-04` | Aligned 18 modules, RLS interceptor, hash-chained audit interceptor. |
| 10 | `10_api_realtime_background_flow.mmd` | `DOC-02` | Post-commit cache/SignalR/events, UUID-only Hangfire, SSRF-validated webhooks. |
| 11 | `11_ai_forecasting_pipeline.mmd` | `DOC-06` | Updated to `security_invoker=true` views, isolated training worker (`Port N/A`), `/internal/v1/*` routes. |
| 12 | `12_auth_tenant_isolation_flow.mmd` | `DOC-04` | Updated to Next.js BFF `HttpOnly` session, `/api/auth/signalr-token`, and two-step `AuthBootstrap` (`app.current_oidc_subject`) -> Tenant `set_config` RLS flow. |
| 13 | `13_hospital_onboarding_readiness_workflow.mmd` | `DOC-09` | Verified 5 readiness states & transitions. |
| 14 | `14_demand_forecasting_capacity_workflow.mmd` | `DOC-06` | Verified canonical `/api/v1/.../demand/ingest` & `/internal/v1/forecasts/run`. |
| 15 | `15_shortage_alert_recommendation_workflow.mmd` | `DOC-06` | Added `(X-Correlation-Id + X-Internal-Service-Token)` on step 5, full `/decide` URL on steps 7a/7b, and `pg_advisory_xact_lock` hash-chain note. |
| 16 | `16_hospital_matching_workflow.mmd` | `DOC-09` | Verified `Haversine / Bounding-Box` distance filter. |
| 17 | `17_referral_transfer_handover_workflow.mmd` | `DOC-09` | Separated `respond` (bed reservation WITHOUT `transfer_records`) from `POST /coordination/transfers` initiation + `depart` + `TBD (#56)` + fixed `(#54, #57)` telemetry/pre-arrival labels. |
| 18 | `18_cicd_migration_pipeline.mmd` | `DOC-10` | Added React Native EAS Build / Fastlane + Detox CI/staging track alongside backend/web/AI. |
| 19 | `19_development_roadmap.mmd` | `DOC-11` | Added `(UI Prep, Fleet-Gated)` qualifier on Phase 4 mobile ambulance ops. |
