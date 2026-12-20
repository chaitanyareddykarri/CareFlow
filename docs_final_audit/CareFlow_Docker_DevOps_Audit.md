# CareFlow Independent Docker, DevOps & Infrastructure Audit (`DOC-10`, Diagrams `04`, `05`, `06`, `18`)

**Audit Date:** `2026-12-16`  
**Reviewer Role:** Independent Enterprise Architecture Review Board — Docker & DevOps Architect  
**Sources Inspected:** `D:\careflow\docs\10_Docker_DevOps_and_Deployment.docx`, `02_System_Architecture_and_ADRs.docx`, `04_ASPNET_Core_Backend_Architecture.docx`, `diagrams\04_local_dev_config_a.mmd`, `05_container_dev_config_b.mmd`, `06_aws_production_deployment.mmd`, `18_cicd_migration_pipeline.mmd`, and `open_issues.md`.

---

## 1. Configuration A, Configuration B & AWS Production Verification

| Check Area | Verdict | Evidence & Findings |
| :--- | :--- | :--- |
| Config A (`localhost:5432`, Windows .NET 10 SDK) | **PASS** | `DOC-10` §1.2 & Diagram `04` cleanly document `Host=localhost;Port=5432;Database=careflow;Username=careflow_app` with no native Windows PG install. |
| Config B (`postgres:5432`, Reverse Proxy `80:80`) | **PARTIALLY VERIFIED** | Option B (`nginx` `80:80`) resolves the `localhost:5000/api` mismatch and documents split Keycloak validation (`MetadataAddress=http://keycloak:8080` vs `ValidIssuer=http://localhost:8080`). **Gaps:** Android emulator `10.0.2.2:8080` vs `KC_HOSTNAME=localhost` conflict, and Next.js BFF SignalR proxy gap (`API-F01`). |
| PostgreSQL 18 (`/var/lib/postgresql`) | **PASS** | `postgres:18.7-bookworm` + `careflow_pgdata:/var/lib/postgresql` + explicit PG 17 warning verified across `DOC-02`, `DOC-03`, `DOC-10`, `04`, `05`. *(Minor: MinIO/MLflow local volumes omitted in DOC-10.)* |
| Zero `:latest` Tags & Image Pinning | **PARTIALLY VERIFIED** | Zero active `:latest` tags used (`:latest` appears only in prohibition statements). External images (`postgres:18.7-bookworm`, `redis:7.4.12-alpine`, `quay.io/keycloak/keycloak:26.8.3`, `ghcr.io/mlflow/mlflow:v3.12.1`, `rabbitmq:4.1.4-management-alpine`) are pinned. Base images (`aspnet:10.0`, `python:3.12.x-slim`, `node:24-alpine`, `nginx:1.27-alpine`) and `MinIO` remain `OPEN DECISION` / pending digest lock (**OI-01**, **OI-02**). |
| Health Checks & Dependencies | **PARTIALLY VERIFIED** | `pg_isready` and `GET /health` defined; healthchecks for `redis`, `keycloak`, `minio`, `reverse-proxy`, `careflow-web`, `mlflow`, and `rabbitmq` are omitted in `DOC-10`. |
| AWS Production (ECS Fargate, RDS PG 18, S3, No K8s) | **PARTIALLY VERIFIED** | `SslMode=VerifyFull` + RDS CA bundle, Cloud Map / ECS Service Connect, VPC Endpoints, and zero Kubernetes verified. Minor gaps in Diagram `06` (`mlflow` missing, `ECS_WEB -> VPCE` and `ECS_API -> NAT` omitted, `careflow_ai_readonly` TLS prod string omitted in `DOC-10`). |

---

## 2. Specific `FAIL` & `PARTIALLY VERIFIED` Findings

### DEV-F01: Package Directory Location Mismatch (`D:\careflow\docs\` vs. `D:\careflow\docs_revision_1_0_1\`)
- **Document / Section:** `revision_change_log.md`, `cross_document_consistency_report.md`, `diagram_validation_report.md`.
- **Exact Issue:** The Revision 1.0.1 artifacts on disk reside in `D:\careflow\docs\` (`D:\careflow\docs_revision_1_0_1\` does not exist), while three `.md` reports still state the revised package is at `D:\careflow\docs_revision_1_0_1\` and `D:\careflow\docs\` was left untouched.
- **Technical Consequence:** Engineers auditing or scripting CI paths against the `.md` reports will reference a non-existent folder path.
- **Recommended Correction:** Update all `.md` reports to reflect the canonical folder location (`D:\careflow\docs\`) and fix `DOC-01 Table 3` / `DOC-05 Table 3` caption numbers.

### DEV-PV01: Mobile Emulator OIDC Discovery & `ValidIssuer` Conflict in Config B
- **Document / Section:** `DOC-10` §1.1, `05_container_dev_config_b.mmd` (line 8).
- **Exact Issue:** Config B configures Keycloak with `KC_HOSTNAME=localhost` (`http://localhost:8080`) while routing Android emulators to `http://10.0.2.2:8080`. With `KC_HOSTNAME=localhost`, Keycloak returns `localhost:8080` token/discovery endpoints that are unreachable from inside an Android emulator; switching to dynamic hostname causes `iss = http://10.0.2.2:8080/...` which fails `ValidIssuer=http://localhost:8080/...`.
- **Technical Consequence:** Mobile OIDC PKCE login will fail in local Compose testing on Android emulators.
- **Recommended Correction:** Document `adb reverse tcp:8080 tcp:8080` + `adb reverse tcp:80 tcp:80` for Android emulator testing (allowing the emulator to use `http://localhost:8080` and `http://localhost` cleanly) OR configure `ValidIssuers` in Development mode to accept both `localhost:8080` and `10.0.2.2:8080`.

### DEV-PV02: Unpinned Base Build Images, `careflow-ai-trainer` Contradiction & Diagram `06` Omissions
- **Exact Issue:** `DOC-10` Table 7 lists `mcr.microsoft.com/dotnet/aspnet:10.0`, `python:3.12.x-slim`, `node:24-alpine`, and omits `careflow-ai-trainer` from Diagrams `04` and `05`; Diagram `06` omits `mlflow`, `ECS_WEB -> VPCE`, and `ECS_API -> NAT`, and draws `ECS_WEB --> ECS_API` directly without routing through Cloud Map/ALB.
- **Recommended Correction:** Lock exact patch tags/digests for all base Dockerfiles at Phase 1 initialization, align `careflow-ai-trainer` invocation model, and add missing AWS edges to Diagram `06`.
