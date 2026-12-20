# CareFlow Stage 1 — Open Decisions & Host Environment Notes

**Document Version:** 1.0.1 (Post-Runtime Verification)  
**Scope:** Stage 1 Database Foundation (`PostgreSQL 18 + .NET 10 LTS + EF Core 10`)  
**Policy:** Unresolved environment, packaging, and product decisions are recorded transparently without inventing implementations.

---

## 1. Host Environment Note (Resolved via Sanctioned Alternative Path)

| ID | Category | Issue Observed | Verified Sanctioned Resolution | Residual Host Consideration |
|---|---|---|---|---|
| **ENV-WDAC-01** | Windows Host Policy | Direct execution of locally compiled unsigned binaries (`CareFlow.Infrastructure.dll`, `CareFlow.UnitTests.dll`) on the Windows host is blocked by Windows Application Control (`0x800711C7`: *An Application Control policy has blocked this file*). | Executed `.NET 10.0.405` (`dotnet-ef 10.0.15`, `dotnet test`) in the **sanctioned WSL2 Ubuntu 26.04 Linux** environment (`DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1`) against live Docker Desktop `postgres:18.7-bookworm` on `127.0.0.1:5432`. Both EF Core migrations and all `11` unit + `21` integration/security tests executed and passed. | Native Windows-side `dotnet test` / `dotnet ef` execution without WSL2 requires running in an IT-approved WDAC policy workflow (e.g., Dev Drive or code-signed build pipeline). |
| **ENV-WSL-TC-01** | Testcontainers Socket Bridging | `/var/run/docker.sock` was not exposed inside WSL2 `Ubuntu`, so `CareFlow.IntegrationTests` executed against an isolated ephemeral `careflow_test` database inside the running Docker `postgres:18.7-bookworm` container via `CAREFLOW_TEST_POSTGRES_ADMIN` (`PostgreSqlStage1Fixture.cs` retains `Testcontainers.PostgreSql("postgres:18.7-bookworm")` as its default when `CAREFLOW_TEST_POSTGRES_ADMIN` is unset). | Real `postgres:18.7-bookworm` engine, roles, migrations (`careflow_migrator`), and security tests all verified live. | CI Linux runners / Docker-enabled WSL integration automatically exercise the default `Testcontainers.PostgreSql` ephemeral container path. |

---

## 2. Unresolved Architecture & Artifact Decisions

| ID | Topic | Context & Current Status | Options Under Evaluation | Target Phase / Owner |
|---|---|---|---|---|
| **OD-S1-01** | Local S3-Compatible Object Storage | Revision 1.0.2 selected AWS S3 for production and local S3 emulation for development, noting MinIO upstream licensing/maintenance changes require verification before Stage 2+ container deployment. Stage 1 `docker-compose.yml` intentionally runs only `postgres:18.7-bookworm`. | Option A: Pinned tested MinIO release image digest.<br>Option B: SeaweedFS S3 API.<br>Option C: Garage lightweight S3-compatible store. | Stage 2 / Infrastructure Architect before adding S3 Compose service |
| **OD-S1-02** | Source Architecture PDF Archival | `CareFlow_Application_Platform_Allocation.pdf` and `CareFlow_Complete_Feature_List.pdf` are archived in `docs/source/`. `Recommended Technology Stack & Technical Architecture.pdf` was read inline during planning, but no standalone `.pdf` binary exists on local disk. | Place original `.pdf` binary into `docs/source/Recommended Technology Stack & Technical Architecture.pdf` when available. | Documentation Custodian |
| **OD-S1-03** | Per-Patient DEK KMS Provider | `clinical_ops.patients.patient_dek_wrapped` and `enc_key_version` schema columns are provisioned in Stage 1 to support DPDP cryptographic erasure; envelope encryption runtime implementation is deferred to Stage 2+ API/Auth/Security implementation. | AWS KMS Envelope Encryption in production + local sealed dev key provider. | Stage 2 / Healthcare Security Architect |
