# CareFlow Stage 1 — Database Foundation Implementation Guide

**Version:** 1.1.0 (Post-Security-Correction & Runtime Verification)  
**Target Stack:** PostgreSQL 18 (`postgres:18.7-bookworm`) · `.NET 10.0.405` LTS · `EF Core 10.0.15` · `Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4`  
**Authoritative Backend Project:** `services/backend/src/CareFlow.Infrastructure/`  

---

## 1. Architecture & Boundary Overview

- **Single Shared PostgreSQL 18 Database:** `careflow` is the single source of truth shared across React Native Mobile (`apps/mobile`), Next.js Web (`apps/web`), and Command Centre (`apps/command-centre`) exclusively via the ASP.NET Core 10 Web API (`services/backend/src/CareFlow.Api`).
- **11 Application Schemas + 41 Tables:**
  `iam` (5), `org` (5), `workforce` (3), `clinical_ops` (2), `resources` (4), `demand` (3), `ai` (7), `coordination` (2), `emergency` (4), `regional` (2), `governance` (4).
- **Vendor-Managed Hangfire Schema:** `hangfire` is created separately in bootstrap (`AUTHORIZATION careflow_app`) and never mapped into EF Core entity sets or counted toward the 41 application tables.
- **Authoritative Migration Chain:**
  1. `20261218132125_InitialSchema` — creates the 11 application schemas, `pgcrypto` + `pg_trgm` extensions, 41 application tables, foreign keys, `CHECK` constraints, `xmin` concurrency tokens, and `UNIQUE NULLS NOT DISTINCT` indexes.
  2. `20261218132222_SecurityRlsAuditAndCompositeFks` — embeds and executes `CareFlow.Infrastructure.Persistence.Sql.Stage1Security.sql` (linked directly from `database/scripts/02_rls_audit_views_grants_reference.sql`) once atomically, adding nullable composite bed FKs, non-recursive RLS, `careflow_security_definer`-owned functions with `PUBLIC` revoked, `security_invoker = true` AI views, and least-privilege grants.
  - Migration history lives in `governance.__ef_migrations_history`.
  - [stage1_idempotent.sql](../../database/migrations/stage1_idempotent.sql) provides the exported idempotent inspection script (`dotnet ef migrations script --idempotent`).

---

## 2. Reconciled Entity-Relationship Diagram (41 Application Tables across 11 Schemas)

```mermaid
erDiagram
    REGIONS ||--o{ HOSPITALS : "hosts"
    REGIONS ||--o{ REGIONAL_SNAPSHOTS : "aggregates"
    ORGANISATIONS ||--o{ HOSPITALS : "owns"
    HOSPITALS ||--o{ DEPARTMENTS : "contains"
    HOSPITALS ||--o{ HOSPITAL_SERVICES : "offers"
    DEPARTMENTS ||--o{ HOSPITAL_SERVICES : "delivers"
    HOSPITALS ||--o{ READINESS_SNAPSHOTS : "publishes"
    USERS ||--o{ READINESS_SNAPSHOTS : "updates"

    USERS ||--o{ USER_ROLE_ASSIGNMENTS : "granted"
    ROLES ||--o{ USER_ROLE_ASSIGNMENTS : "assigned"
    ROLES ||--o{ ROLE_PERMISSIONS : "includes"
    PERMISSIONS ||--o{ ROLE_PERMISSIONS : "maps"
    HOSPITALS ||--o{ USER_ROLE_ASSIGNMENTS : "scopes"
    DEPARTMENTS ||--o{ USER_ROLE_ASSIGNMENTS : "scopes"
    REGIONS ||--o{ USER_ROLE_ASSIGNMENTS : "scopes"

    HOSPITALS ||--o{ STAFF_MEMBERS : "employs"
    DEPARTMENTS ||--o{ STAFF_MEMBERS : "assigns"
    USERS ||--o{ STAFF_MEMBERS : "links"
    STAFF_MEMBERS ||--o{ STAFF_SCHEDULES : "scheduled"
    STAFF_MEMBERS ||--o{ STAFF_AVAILABILITY_LOGS : "logs"

    HOSPITALS ||--o{ PATIENTS : "registers"
    HOSPITALS ||--o{ ENCOUNTERS : "records"
    DEPARTMENTS ||--o{ ENCOUNTERS : "treats"
    PATIENTS ||--o{ ENCOUNTERS : "attends"
    AILMENT_CATEGORIES ||--o{ ENCOUNTERS : "classifies"

    BED_CATEGORIES ||--o{ BEDS : "categorizes"
    HOSPITALS ||--o{ BEDS : "owns"
    DEPARTMENTS ||--o{ BEDS : "hosts"
    BEDS ||--o{ BED_OCCUPANCY_LOGS : "tracks"
    ENCOUNTERS ||--o{ BED_OCCUPANCY_LOGS : "associates"
    HOSPITALS ||--o{ EQUIPMENT_ITEMS : "owns"
    DEPARTMENTS ||--o{ EQUIPMENT_ITEMS : "assigns"

    HOSPITALS ||--o{ DEMAND_RECORDS : "records"
    DEPARTMENTS ||--o{ DEMAND_RECORDS : "slices"
    AILMENT_CATEGORIES ||--o{ DEMAND_RECORDS : "tags"
    MODEL_VERSIONS ||--o{ FORECAST_RUNS : "executes"
    HOSPITALS ||--o{ FORECAST_RUNS : "requests"
    FORECAST_RUNS ||--o{ FORECAST_RESULTS : "outputs"
    FORECAST_RUNS ||--o{ CAPACITY_GAPS : "identifies"
    FORECAST_RUNS ||--o{ SHORTAGE_ALERTS : "triggers"
    SHORTAGE_ALERTS ||--o{ RECOMMENDATIONS : "proposes"
    RECOMMENDATIONS ||--o{ ADMIN_DECISIONS : "reviewed_by"
    HOSPITALS ||--o{ WHAT_IF_SCENARIOS : "evaluates"

    HOSPITALS ||--o{ REFERRAL_REQUESTS : "sends_or_receives"
    ENCOUNTERS ||--o{ REFERRAL_REQUESTS : "originates"
    BEDS ||--o{ REFERRAL_REQUESTS : "holds_confirmed_bed"
    REFERRAL_REQUESTS ||--o| TRANSFER_RECORDS : "initiates"
    BEDS ||--o{ TRANSFER_RECORDS : "receives_into"

    HOSPITALS ||--o{ AMBULANCES : "home_base"
    AMBULANCES ||--o{ DISPATCH_RECORDS : "dispatched"
    TRANSFER_RECORDS ||--o{ DISPATCH_RECORDS : "transports"
    DISPATCH_RECORDS ||--o{ AMBULANCE_GPS_LOGS : "tracks"
    DISPATCH_RECORDS ||--o{ HANDOVER_RECORDS : "completes"

    HOSPITALS ||--o{ INTEGRATION_CONFIGS : "configures"
    INTEGRATION_CONFIGS ||--o{ SYNC_JOBS : "runs"
    HOSPITALS ||--o{ AUDIT_LOGS : "partitions"
    HOSPITALS ||--o{ CONSENT_RECORDS : "governs"
    PATIENTS ||--o{ CONSENT_RECORDS : "grants"
```

---

## 3. Security Architecture: Roles, Non-Recursive IAM RLS, and Function Matrix

### 3.1 Database Principals

| Role | Attributes | Purpose |
|---|---|---|
| `careflow_migrator` | `LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS` | Owns the 11 application schemas (`iam`..`governance`); runs migrations and synthetic seeding. Receives `careflow_security_definer WITH INHERIT FALSE` solely to assign function ownership during migrations. Never used at API runtime. |
| `careflow_security_definer` | `NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS` | Dedicated non-login owner of all 6 `SECURITY DEFINER` functions. Cannot connect directly; no runtime login role inherits it. |
| `careflow_app` | `LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE INHERIT NOREPLICATION NOBYPASSRLS` | Runtime API principal (`CAREFLOW_APP_CONNECTION_STRING`). Owns `hangfire` schema; read-only on lookup taxonomies & `governance.__ef_migrations_history`; append-only (`UPDATE`/`DELETE`/`TRUNCATE` revoked) on `governance.audit_logs` & `ai.admin_decisions`; `DELETE`/`TRUNCATE` revoked on `governance.consent_records`. |
| `careflow_ai_readonly` | `LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE INHERIT NOREPLICATION NOBYPASSRLS` | Read-only access restricted strictly to de-identified `security_invoker = true, security_barrier = true` views (`demand.v_daily_demand`, `org.v_hospital_topology`, `org.v_latest_readiness`) and approved non-PII AI metadata. Zero access to `clinical_ops.*`, `iam` tables, or operational `SECURITY DEFINER` functions. |

`CareFlow.Api` (`Program.cs` + `DatabaseConnectionValidator.cs`) fails fast on startup if runtime credentials are missing, have an empty password, or specify `postgres`, `careflow_migrator`, or `careflow_security_definer`.

### 3.2 Non-Recursive IAM RLS Architecture

- `p_iam_users_isolation` (`iam.users`) never queries `iam.user_role_assignments` directly; hospital co-membership delegates to `iam.user_belongs_to_current_hospital(id)`.
- `p_iam_ura_isolation` (`iam.user_role_assignments`) never queries `iam.users` directly; `AuthBootstrap` subject verification delegates to `iam.is_active_oidc_user(user_id)`.
- Both helper functions are `SECURITY DEFINER` owned by `NOLOGIN careflow_security_definer`, with `SET search_path = pg_catalog, iam`, active-user checks, and `PUBLIC` revoked — eliminating mutual RLS recursion (`42P17`) without disabling RLS or granting `BYPASSRLS`.

### 3.3 Function Authorization Matrix

| Function | `SECURITY` | `search_path` (No `public`) | Owner | `PUBLIC` `EXECUTE` | Granted Callers |
|---|---|---|---|---|---|
| `iam.current_scope()` / `current_hospital_uuid()` / `current_user_uuid()` / `current_region_uuid()` / `current_oidc_subject()` | `INVOKER` | Default | `careflow_migrator` | **Revoked** | `careflow_app`, `careflow_security_definer`, `careflow_ai_readonly`, `careflow_migrator` |
| `iam.user_belongs_to_current_hospital(uuid)` | `DEFINER` | `pg_catalog, iam` | `careflow_security_definer` | **Revoked** | `careflow_app`, `careflow_migrator` |
| `iam.is_active_oidc_user(uuid)` | `DEFINER` | `pg_catalog, iam` | `careflow_security_definer` | **Revoked** | `careflow_app`, `careflow_migrator` |
| `iam.has_coordinator_discovery_role()` | `DEFINER` | `pg_catalog, iam` | `careflow_security_definer` | **Revoked** | `careflow_app`, `careflow_migrator` |
| `iam.current_user_has_permission(text, uuid)` | `DEFINER` | `pg_catalog, iam` | `careflow_security_definer` | **Revoked** | `careflow_app`, `careflow_migrator`, `careflow_security_definer` |
| `governance.acquire_chain_head(text, varchar)` | `DEFINER` | `pg_catalog, governance` | `careflow_security_definer` | **Revoked** | `careflow_app`, `careflow_security_definer`, `careflow_migrator` |
| `coordination.release_reserved_bed_on_cancel(uuid, text)` | `DEFINER` | `pg_catalog, coordination, resources, iam, governance` | `careflow_security_definer` | **Revoked** | `careflow_app` ONLY |

`coordination.release_reserved_bed_on_cancel(p_referral_id, p_cancel_reason)` derives hospital, user, and scope strictly from transaction-local PostgreSQL GUCs, verifies RBAC permission (`referrals.cancel`/`transfers.manage` or `referrals.respond`), locks referral -> transfer -> bed in canonical order, blocks cancellation/auto-release when transfer is `InTransit`, `HandoverPending`, or `Completed`, releases only the matching `Reserved` bed, logs `bed_occupancy_logs`, and appends a SHA-256 hash-chained `governance.audit_logs` record (`pg_catalog.sha256`).

---

## 4. Windows 11 + Docker Desktop & WSL2 Sanctioned Runbook

```powershell
# 1. Configure local environment secrets (never commit .env)
Copy-Item D:\careflow\.env.example D:\careflow\.env

# 2. Boot PostgreSQL 18 (postgres:18.7-bookworm, volume mounted at /var/lib/postgresql)
docker compose -f D:\careflow\docker-compose.yml up -d postgres --wait
docker compose -f D:\careflow\docker-compose.yml ps

# 3. Verify database catalog via psql
Get-Content D:\careflow\database\scripts\verify_catalog.sql | docker exec -i careflow-postgres psql -v ON_ERROR_STOP=1 -U postgres -d careflow
```

When running `.NET 10` on a Windows host with Smart App Control (`0x800711C7`), execute EF Core migrations and xUnit suites in the sanctioned WSL2 Ubuntu `.NET 10` environment against the Docker `postgres:18.7-bookworm` endpoint on `127.0.0.1:5432`:

```bash
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"
export CAREFLOW_MIGRATION_CONNECTION_STRING="Host=127.0.0.1;Port=5432;Database=careflow;Username=careflow_migrator;Password=<MIGRATOR_PW>"

cd /mnt/d/careflow/services/backend
dotnet restore CareFlow.sln
dotnet ef database update --project src/CareFlow.Infrastructure/CareFlow.Infrastructure.csproj --startup-project src/CareFlow.Api/CareFlow.Api.csproj
dotnet test tests/CareFlow.UnitTests/CareFlow.UnitTests.csproj --verbosity normal
```
