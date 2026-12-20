# CareFlow Stage 1 — Completion & Verification Report

**Milestone:** Stage 1 — Database Foundation, Repository Structure, PostgreSQL 18, EF Core 10, Tenant Isolation & Automated Database Testing  
**Environment:** Windows 11 + Docker Desktop `29.8.0` (`postgres:18.7-bookworm`) + WSL2 Ubuntu 26.04 `.NET SDK 10.0.405` / `dotnet-ef 10.0.15`  
**Audit Method:** Direct live command & SQL execution (`docker compose`, `dotnet ef`, `psql`, xUnit) plus two independent read-only specialist security audits (`ecaa57df-f3e8-4c43-b28d-36a812c20dcc` and `724a5380-e69d-4e52-8349-7ac83d84c3bd`).

---

## 1. Executive Summary

Stage 1 database foundation, PostgreSQL 18 container orchestration, EF Core 10 migrations (`InitialSchema` + `SecurityRlsAuditAndCompositeFks`), least-privilege database roles (`careflow_migrator`, `careflow_security_definer`, `careflow_app`, `careflow_ai_readonly`), non-recursive IAM/tenant Row-Level Security, authorized `SECURITY DEFINER` referral cancellation with transfer safety checks, serialized SHA-256 audit hash-chaining, fail-fast API runtime credential validation, synthetic development seeding, and automated unit + PostgreSQL 18.7 integration/security test suites have been **implemented, corrected after security review, and verified live**.

Because direct unsigned `.dll` loading on the Windows host triggers Windows Application Control (`0x800711C7`), `.NET 10` CLI tooling (`dotnet ef`, `dotnet test`) executed cleanly inside the **sanctioned WSL2 Ubuntu 26.04 `.NET 10.0.405`** environment against the running **Docker Desktop `postgres:18.7-bookworm`** container on `127.0.0.1:5432`.

---

## 2. Commands Executed & Observed Results (Latest Clean Run)

| Check / Command | Outcome | Observed Evidence |
|---|---|---|
| `docker compose -f D:\careflow\docker-compose.yml down -v; up -d postgres --wait` | **PASS** | `careflow-postgres` (`postgres:18.7-bookworm`, mounted `/var/lib/postgresql`, `01_init_roles_and_extensions.sh`) reached `Healthy` and logged `PostgreSQL 18.7 (Debian 18.7-1.pgdg12+5)`. |
| `dotnet ef database update` (as `careflow_migrator`, 1st & 2nd runs) | **PASS** | 1st run applied `20261218132125_InitialSchema` and `20261218132222_SecurityRlsAuditAndCompositeFks` (`Done.`). 2nd run returned `No migrations were applied. The database is already up to date.` |
| `dotnet ef migrations script --idempotent` | **PASS** | Exported [stage1_idempotent.sql](../../database/migrations/stage1_idempotent.sql) guarding both migrations via `governance.__ef_migrations_history`. |
| `docker compose restart postgres` + `verify_catalog.sql` | **PASS** | Restart succeeded cleanly; verified `12` schemas (`11` app + `hangfire`), exact `41` app tables, `4` `NOSUPERUSER`/`NOBYPASSRLS` roles (`careflow_security_definer` `NOLOGIN`), `6` `SECURITY DEFINER` functions owned by `careflow_security_definer` (no `public` in `search_path`), `35` `ENABLE+FORCE RLS` tables, `2` `NULLS NOT DISTINCT` indexes, `3` `security_invoker=true,security_barrier=true` views, and `governance.__ef_migrations_history`. |
| `dotnet test CareFlow.UnitTests.csproj` (WSL2 `.NET 10`) | **PASS** | `Total tests: 12`, `Passed: 12`, `Failed: 0` (covers UUIDv7, 12 roles, deterministic JCS audit hashing, production seed block, and fail-fast `DatabaseConnectionValidator`). |
| `dotnet test CareFlow.IntegrationTests.csproj` (WSL2 `.NET 10` -> Docker `postgres:18.7-bookworm` `careflow_test`) | **PASS** | `Total tests: 21`, `Passed: 21`, `Failed: 0` (covers catalog, `NULLS NOT DISTINCT`, CHECK constraints, `xmin` concurrency, composite bed FK, cross-hospital isolation, fail-closed unset GUCs, connection pool non-leakage, AI view scoping, dual-tenant referrals, non-recursive IAM/AuthBootstrap/discovery RLS, `SECURITY DEFINER` ownership/`PUBLIC` revoke/AI denial, referral cancellation authorization & `InTransit` protection, concurrent audit serialization, append-only `audit_logs`, and idempotent seeding). |
| `dotnet build D:\careflow\services\backend\CareFlow.sln --no-incremental` (Windows) | **PASS** | Compiled all 6 projects with `0 Warning(s), 0 Error(s)`. |
| Windows native `dotnet test` / `Testcontainers` ephemeral socket | **BLOCKED / PARTIALLY VERIFIED** | Native Windows `dotnet test` blocked by WDAC `0x800711C7`. `/var/run/docker.sock` not mounted in WSL2 `Ubuntu`, so integration suite verified against Docker `postgres:18.7-bookworm` via `CAREFLOW_TEST_POSTGRES_ADMIN` rather than ephemeral `Testcontainers` socket creation (`PostgreSqlStage1Fixture.cs` preserves `Testcontainers` default). |
| Independent Final Security Audit (`724a5380-e69d-4e52-8349-7ac83d84c3bd`) | **COMPLETED (Minor items resolved)** | Confirmed all `SECURITY DEFINER` controls, non-recursive IAM RLS, fail-fast startup validation, and idempotent migrations; 4 defense-in-depth polish items (`$POSTGRES_DB` grant parameterization, active-user check in `iam.has_coordinator_discovery_role`/`current_user_has_permission`/`PlatformAdmin`, `careflow_security_definer` unit case, and `search_path` `NotContain("public")` + `SystemSweep` non-expired check) were applied and re-verified in the final test/build pass above. |

---

## 3. Acceptance Criteria Verification Matrix (`S1-01` through `S1-22`)

| ID | Criterion | Status | Evidence / File Reference |
|---|---|---|---|
| **S1-01** | Agreed repository folder structure preserved without duplicates | **IMPLEMENTED AND VERIFIED** | Exact layout under `D:\careflow\`; existing 12 `.docx`, 19 `.mmd`, and 7 `.md` docs untouched; recovery backup stored outside project at `D:\careflow_stage1_backup.zip`. |
| **S1-02** | Three original source PDFs handled per reconciliation rules | **IMPLEMENTED BUT NOT VERIFIED** | 2 PDFs archived in `docs/source/`; standalone binary of `Recommended Technology Stack & Technical Architecture.pdf` logged as `OD-S1-02`. |
| **S1-03** | Single `careflow` PostgreSQL 18 DB (`postgres:18.7-bookworm`) + `/var/lib/postgresql` mount | **IMPLEMENTED AND VERIFIED** | Verified live via `docker compose up -d postgres --wait`, `SELECT version()`, and post-restart `verify_catalog.sql`. |
| **S1-04** | Exact 11 app schemas + 41 reconciled tables + separate `hangfire` boundary | **IMPLEMENTED AND VERIFIED** | Verified via live `verify_catalog.sql` (`12` schemas, `41` app tables) and `DatabaseCatalog_ShouldContain11AppSchemasAnd41AppTables`. |
| **S1-05** | `.NET 10` LTS + `EF Core 10` + pinned Npgsql (`10.0.4`) + zero compiler warnings | **IMPLEMENTED AND VERIFIED** | Clean Windows build (`0 Warning(s), 0 Error(s)`) and WSL2 `.NET 10.0.405` test/migration runs. |
| **S1-06** | UUIDv7 PKs generated via `Guid.CreateVersion7()` + `ValueGeneratedNever` | **IMPLEMENTED AND VERIFIED** | `EntityBase.cs`, entity configurations, and passed `UuidV7_New_ShouldProduceVersion7SequentialIds`. |
| **S1-07** | Authoritative EF Core migrations (`InitialSchema`, `SecurityRlsAuditAndCompositeFks`) & `governance.__ef_migrations_history` | **IMPLEMENTED AND VERIFIED** | Both migrations physically generated in `CareFlow.Infrastructure/Persistence/Migrations/`, applied twice as `careflow_migrator`, and verified in `Migrations_ReApplyingMigrateAsync_ShouldBeNoOpWithZeroPendingChanges`. |
| **S1-08** | PostgreSQL 18 `UNIQUE NULLS NOT DISTINCT` on `demand_records` & `user_role_assignments` | **IMPLEMENTED AND VERIFIED** | Confirmed in `stage1_idempotent.sql`, `verify_catalog.sql`, and passed `DemandRecords_NullDepartment_ShouldRejectDuplicatesViaNullsNotDistinct`. |
| **S1-09** | `xmin` optimistic concurrency on mutable entities | **IMPLEMENTED AND VERIFIED** | `IsRowVersion()` across 5 entities and passed `Beds_ConcurrentUpdate_ShouldThrowDbUpdateConcurrencyExceptionViaXmin`. |
| **S1-10** | Separated referral acceptance vs transfer initiation & composite bed/hospital FKs + safe cancellation | **IMPLEMENTED AND VERIFIED** | Passed `TransferRecords_BedFromWrongHospital_ShouldBeRejectedByCompositeFk` and `ReferralCancelSecurityDefiner_ShouldEnforceParticipationRoleAndTransferSafety_AndRecordValidAudit`. |
| **S1-11** | All documented CHECK constraints enforced by PostgreSQL | **IMPLEMENTED AND VERIFIED** | Passed `DemandRecords_NegativeCount_ShouldBeRejectedByCheckConstraint` and `Encounters_InpatientWithoutAdmittedAtUtc_ShouldBeRejected`. |
| **S1-12** | Least-privilege roles (`careflow_migrator`, `careflow_security_definer`, `careflow_app`, `careflow_ai_readonly`) & `PUBLIC` revoke + `ALTER DEFAULT PRIVILEGES` | **IMPLEMENTED AND VERIFIED** | Verified via `verify_catalog.sql`, `SecurityDefinerFunctions_ShouldBeOwnedByNoLoginDefiner_HavePublicRevoked_AndDenyAiRole`, and fail-fast `DatabaseConnectionValidator` unit tests. |
| **S1-13** | `ENABLE + FORCE ROW LEVEL SECURITY` and non-recursive fail-closed policies | **IMPLEMENTED AND VERIFIED** | `verify_catalog.sql` (`35` forced-RLS tables) and passed RLS + IAM isolation tests (`HospitalA_ShouldNeverReadHospitalBPatients`, `MissingTenantContext_ShouldFailClosedWithZeroRows`, `IamIsolation_HospitalA_ShouldNotReadHospitalBRoleAssignmentsOrUsers`). |
| **S1-14** | Transaction-local `set_config(..., true)` inside Npgsql `IExecutionStrategy` | **IMPLEMENTED AND VERIFIED** | Passed `PooledConnection_ShouldNotLeakTenantContextAcrossTransactions`. |
| **S1-15** | Non-recursive `AuthBootstrap` policy without initial hospital ID or enumeration | **IMPLEMENTED AND VERIFIED** | Passed `AuthBootstrap_ShouldResolveUserAndMemberships_WithoutRecursionAndWithoutEnumeration` and `CoordinatorDiscovery_ShouldRequireCoordinatorRole_AndFailClosedForClinicalStaff`. |
| **S1-16** | Scoped Hangfire / `SystemSweep` isolation preventing `clinical_ops.*` access & premature release | **IMPLEMENTED AND VERIFIED** | Passed `SystemSweepAndAiAndRegional_ShouldNeverAccessClinicalOpsPatients` and `SystemSweep` expiry/in-transit denial checks. |
| **S1-17** | De-identified AI views `WITH (security_invoker = true, security_barrier = true)` | **IMPLEMENTED AND VERIFIED** | Confirmed in `verify_catalog.sql` and passed `AiReadOnlyRole_ShouldQueryDeIdentifiedViews_ButNeverCrossHospitalWhenHospitalScoped`. |
| **S1-18** | Serialized per-hospital & `PLATFORM` SHA-256 audit hash-chain + append-only grants | **IMPLEMENTED AND VERIFIED** | Passed `ConcurrentAuditWrites_ShouldProduceSerializedChainWithoutBranches` and `CareFlowAppRole_ShouldBeDeniedUpdateAndDeleteOnAuditLogs`. |
| **S1-19** | Deterministic, idempotent synthetic development seeder blocked in Production | **IMPLEMENTED AND VERIFIED** | Passed `SyntheticDataSeeder_ShouldThrowInProductionEnvironment` and `SyntheticDataSeeder_ShouldBeIdempotentWhenRunTwice`. |
| **S1-20** | Automated unit + integration/security tests (Testcontainers default / live PG18 override) | **IMPLEMENTED AND VERIFIED (WSL2 -> Docker PG18.7)** | `12/12` UnitTests + `21/21` IntegrationTests passed against live Docker `postgres:18.7-bookworm`; native Windows runner remains blocked by WDAC `0x800711C7`. |
| **S1-21** | Local Windows + WSL2 runbook & open decisions documented | **IMPLEMENTED AND VERIFIED** | Updated [Stage1_Database_Implementation.md](Stage1_Database_Implementation.md) and [Stage1_Open_Decisions.md](Stage1_Open_Decisions.md). |
| **S1-22** | Independent security reviews & strictly truthful status reporting | **IMPLEMENTED AND VERIFIED** | Two independent audits (`ecaa57df...`, `724a5380...`) completed and all findings fixed and re-verified. |
