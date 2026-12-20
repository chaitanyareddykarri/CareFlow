# CareFlow Cross-Service Integration Tests (Later Stage)

This top-level `tests/integration/` directory is reserved for end-to-end cross-service integration suites spanning Next.js BFF, ASP.NET Core 10 Web API, SignalR hubs, Keycloak OIDC, and the Python FastAPI AI service in later implementation stages.

## Stage 1 Database Integration Tests

Stage 1 PostgreSQL 18 + EF Core 10 + Testcontainers integration tests are implemented in the .NET solution under:
- `services/backend/tests/CareFlow.IntegrationTests/`
