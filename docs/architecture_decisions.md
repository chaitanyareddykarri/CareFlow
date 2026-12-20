# CareFlow Authoritative Architecture Decisions

**Revision:** `1.0.2`  
**Status:** `Revision 1.0.2 — Pending Independent Verification`  
**Package Location:** `D:\careflow\docs\`  

---

## 1. Confirmed Technology & Infrastructure Baseline
- **Clients:** React Native (Expo Prebuild / Development Build + TypeScript + React Native Paper) for Android/iOS; Next.js App Router + TypeScript + Tailwind CSS + `shadcn/ui` (hosting Command Centre Kiosk Mode initially); optional Phase 6 `.NET Worker Service` HIS agent and optional Tauri dispatch shell.
- **Backend:** ASP.NET Core Web API (.NET 10 LTS, `mcr.microsoft.com/dotnet/aspnet:10.0.16-noble`, C#) organized as an 18-module **Modular Monolith**, using EF Core 10 (`Npgsql.EntityFrameworkCore.PostgreSQL 10.0`) for ACID mutations/migrations and Dapper for analytical read queries.
- **AI/ML:** Separate stateless Python + FastAPI inference service (`careflow-ai`, `python:3.12.16-slim-bookworm`) and isolated batch training worker (`careflow-ai-trainer`, `Port: N/A` via Compose training profile / ECS `RunTask`) using Pandas, NumPy, Scikit-learn, Statsmodels, XGBoost, LightGBM, and MLflow (`v3.12.1`), with PyTorch deferred until real-data evidence justifies it.
- **Database & State:** PostgreSQL 18 (`postgres:18.7-bookworm`, volume `/var/lib/postgresql`), Redis (`7.4.12-alpine`) for non-authoritative cache & SignalR backplane, Hangfire (`hangfire` schema), and RabbitMQ (`4.1.4-management-alpine`) only when async event decoupling justifies it.
- **Identity & Maps:** OAuth 2.0 / OIDC via Keycloak (`26.8.3`) in local dev (with `adb reverse` ensuring single issuer `http://localhost:8080/realms/careflow` for Android emulators) and provider-agnostic OIDC (Keycloak / Entra ID / Auth0) in production. OpenStreetMap + Leaflet behind `MapAdapter` / `IMapService` for initial prototype.
- **Cloud Reference (No Kubernetes Initially):** AWS ECS Fargate, Amazon RDS for PostgreSQL 18 (`SslMode=VerifyFull`), ElastiCache for Redis, Amazon S3 (with S3 Object Lock WORM audit archive), AWS Secrets Manager/KMS, AWS Cloud Map / ECS Service Connect, VPC Endpoints, OpenTelemetry + Grafana-compatible monitoring, Sentry, GitHub Actions, and Terraform.

## 2. Revision 1.0.2 Architectural Resolutions
1. **Configuration B Networking & Next.js BFF SignalR (`BLK-05`):** `reverse-proxy` (`nginx:1.30.9-alpine`, `80:80`) routes `/` and `/api/auth/*` (including BFF `GET /api/auth/signalr-token`) to `careflow-web:3000` (`node:24.24.0-alpine`), and `/api/v1/*` + `/hubs/*` to `careflow-api:8080`. SignalR connects headerlessly (`?access_token=` on `/hubs/*`) using 60s memory-only tokens and verifies hospital access via `JoinHospitalGroup(hospitalId)`.
2. **Separated Referral & Transfer Lifecycle (`BLK-01`):** `respond(Accept)` reserves the receiving bed (`Available -> Reserved`) without creating `transfer_records`; `POST /api/v1/coordination/transfers` creates `transfer_records` (`Initiated`), followed by `/depart` (`InTransit`) and `/handover` (`Completed`, `Reserved -> Occupied`).
3. **Database Schema & Scoped RLS (`BLK-02`, `BLK-04`):** 11 application schemas (41 tables) + 1 `hangfire` schema = 12 schemas. Enforces `AuthBootstrap`, `Hospital`, `HospitalDiscovery`, `RegionalAggregation`, `SystemSweep`, and `AiModelSync` transaction-scoped RLS contexts (`set_config(..., true)` inside `IExecutionStrategy`) plus `WITH (security_invoker = true, security_barrier = true)` AI views.
4. **Serialized Audit Hash-Chaining & Per-Patient DEKs (`BLK-03`, `Sec 10B`):** Per-hospital (`+ 'PLATFORM'`) `pg_advisory_xact_lock` + `chain_seq` + RFC 8785 JCS canonical input + async S3 Object Lock WORM export; per-patient KMS-wrapped DEKs (`patient_dek_wrapped`) + multi-table/S3 DPDP scrubbing with `legal_hold_until_utc`.
5. **AI Surge & Zero-Denominator Safety:** Automatic statistical winsorization of high counts is prohibited; WAPE and Forecast Bias implement `sum(|y|) < eps` zero-denominator guards.
