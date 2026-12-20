# CareFlow Cross-Service Security Tests (Later Stage)

This top-level `tests/security/` directory is reserved for API-level RBAC, SSRF, Next.js BFF session/SignalR auth, and DAST security suites in later stages.

## Stage 1 Database Security & RLS Tests

Stage 1 PostgreSQL 18 Row-Level Security (RLS), role privilege separation (`careflow_migrator`, `careflow_app`, `careflow_ai_readonly`), fail-closed tenant isolation, `NpgsqlDataSource` connection-pool reset, Hangfire `SystemSweep` scoping, and serialized SHA-256 audit hash-chain tests are implemented in:
- `services/backend/tests/CareFlow.IntegrationTests/`
