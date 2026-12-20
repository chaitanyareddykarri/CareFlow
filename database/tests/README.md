# CareFlow Database Verification & Test Assets (Stage 1)

- [../scripts/verify_catalog.sql](../scripts/verify_catalog.sql): Read-only `psql` diagnostic script checking all 11 application schemas, 41 application tables, vendor-managed `hangfire` schema boundary, `NOBYPASSRLS` roles, `ENABLE + FORCE ROW LEVEL SECURITY`, `NULLS NOT DISTINCT` indexes, and `security_invoker = true` AI views.
- Automated xUnit + Testcontainers PostgreSQL 18 tests live under [../../services/backend/tests/CareFlow.IntegrationTests/](../../services/backend/tests/CareFlow.IntegrationTests/) and [../../services/backend/tests/CareFlow.UnitTests/](../../services/backend/tests/CareFlow.UnitTests/).
