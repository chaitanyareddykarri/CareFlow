# CareFlow — Stage 1 Foundation Repository

**Status:** Stage 1 Database Foundation (`PostgreSQL 18 + .NET 10 LTS + EF Core 10`)  
**Platform Scope:** Healthcare Intelligence & Hospital Coordination Platform (*MediQuest AI 2027* blueprint)

---

## Stage 1 Scope Notice
This repository currently implements **Stage 1 (Database Foundation)** only:
- PostgreSQL 18 (`postgres:18.7-bookworm`) Docker environment (`/var/lib/postgresql` persistent volume)
- 11 application schemas + 41 reconciled application tables + separate `hangfire` schema boundary
- EF Core 10 (`Npgsql.EntityFrameworkCore.PostgreSQL`) entity model, constraints, indexes, `NULLS NOT DISTINCT`, `xmin` concurrency, and migrations
- Least-privilege database roles (`careflow_migrator`, `careflow_app`, `careflow_ai_readonly`) + PostgreSQL Row-Level Security (RLS)
- Serialized per-hospital SHA-256/HMAC audit hash-chain foundation
- Deterministic idempotent synthetic development seeder (3 synthetic hospitals, 24 months synthetic demand)
- xUnit + PostgreSQL 18 Testcontainers integration & RLS security test suite

Mobile (`apps/mobile`), Web (`apps/web`), Command Centre (`apps/command-centre`), and Python AI (`services/ai-service`) are **not implemented in Stage 1**.

## Windows 11 Quick Start (Configuration A — Local .NET 10 + Docker PostgreSQL 18)

1. Copy `.env.example` to `.env` and set local development passwords (never commit `.env`):
   ```powershell
   Copy-Item .env.example .env
   ```
2. Start PostgreSQL 18 in Docker Desktop:
   ```powershell
   docker compose up -d postgres
   docker compose ps
   docker compose logs postgres
   ```
3. Restore, build, apply EF Core 10 migrations (using `careflow_migrator`), and run synthetic seed + tests:
   ```powershell
   dotnet restore services/backend/CareFlow.sln
   dotnet build services/backend/CareFlow.sln
   dotnet test services/backend/CareFlow.sln
   ```

See `docs/implementation/Stage1_Database_Implementation.md` for full migration, seeding, inspection, and troubleshooting commands.
