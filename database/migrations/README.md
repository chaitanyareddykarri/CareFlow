# CareFlow Database Migrations Boundary (Stage 1)

## Authoritative Owner

`services/backend/src/CareFlow.Infrastructure/` is the **single authoritative owner** of CareFlow's EF Core 10 migrations:

- **Migration 1:** `20261218132125_InitialSchema` (`11` application schemas, `pgcrypto`/`pg_trgm` extensions, `41` application tables, constraints, `NULLS NOT DISTINCT`, `xmin`, FKs, and indexes).
- **Migration 2:** `20261218132222_SecurityRlsAuditAndCompositeFks` (embeds and executes `CareFlow.Infrastructure.Persistence.Sql.Stage1Security.sql` sourced directly from [../scripts/02_rls_audit_views_grants_reference.sql](../scripts/02_rls_audit_views_grants_reference.sql) via MSBuild `EmbeddedResource`, applying nullable composite bed FKs, non-recursive IAM/tenant `ENABLE + FORCE ROW LEVEL SECURITY`, `careflow_security_definer`-owned functions with `PUBLIC` revoked, `security_invoker = true` AI views, and least-privilege grants).
- Migration history is recorded in `governance.__ef_migrations_history`.
- **Do not create a second competing SQL-only migration engine** inside `database/migrations/`, and do not execute `02_rls_audit_views_grants_reference.sql` separately after `MigrateAsync()`.

## Generated Artifact

- [stage1_idempotent.sql](stage1_idempotent.sql): Full idempotent SQL script exported directly via `dotnet ef migrations script --idempotent` for DBA review and offline verification.
