# CareFlow Infrastructure — Docker Assets (Stage 1 Scope)

In **Stage 1 (Database Foundation)**, Docker container orchestration lives at the repository root in [docker-compose.yml](../../docker-compose.yml) and focuses solely on the PostgreSQL 18 runtime:

- **Image:** `postgres:18.7-bookworm` (pinned, no `:latest` tags)
- **Data mount:** `/var/lib/postgresql` (PostgreSQL 18 standard parent mount with `PGDATA=/var/lib/postgresql/18/docker`)
- **Bootstrap scripts:** [../../database/bootstrap/01_init_roles_and_extensions.sh](../../database/bootstrap/01_init_roles_and_extensions.sh) initializes `careflow_migrator`, `careflow_app`, and `careflow_ai_readonly` roles plus `pgcrypto` and `pg_trgm` extensions on initial volume creation.

## Scheduled for Later Stages

- Containerized ASP.NET Core 10 Web API (`Dockerfile` for Configuration B)
- Reverse proxy (`nginx` / reverse-proxy service for Configuration B browser access)
- Redis cache, Hangfire worker configuration, and RabbitMQ (when event workflows require it)
- Local S3-compatible object storage (open decision between `minio` vs `seaweedfs`/`garage`; see [../../docs/implementation/Stage1_Open_Decisions.md](../../docs/implementation/Stage1_Open_Decisions.md))
- Python FastAPI AI/ML service and MLflow tracking containers
