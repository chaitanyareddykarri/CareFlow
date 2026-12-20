#!/usr/bin/env bash
set -euo pipefail

# CareFlow Stage 1 Database Bootstrap Script
# Executed automatically by postgres:18.7-bookworm on first initialization.
# Creates least-privilege database roles (including non-login function owner
# careflow_security_definer), extensions, and 11 application schemas + hangfire boundary.

psql -v ON_ERROR_STOP=1 --username "$POSTGRES_USER" --dbname "$POSTGRES_DB" \
  -v db_name="$POSTGRES_DB" \
  -v migrator_pw="$CAREFLOW_MIGRATOR_PASSWORD" \
  -v app_pw="$CAREFLOW_APP_PASSWORD" \
  -v ai_pw="$CAREFLOW_AI_READONLY_PASSWORD" <<'EOSQL'

-- 1. Create non-superuser, NOBYPASSRLS database roles (zero password on NOLOGIN owner)
DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_migrator') THEN
        CREATE ROLE careflow_migrator WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS PASSWORD 'placeholder';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_security_definer') THEN
        CREATE ROLE careflow_security_definer WITH NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_app') THEN
        CREATE ROLE careflow_app WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE INHERIT NOREPLICATION NOBYPASSRLS PASSWORD 'placeholder';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_ai_readonly') THEN
        CREATE ROLE careflow_ai_readonly WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE INHERIT NOREPLICATION NOBYPASSRLS PASSWORD 'placeholder';
    END IF;
END
$$;

ALTER ROLE careflow_migrator WITH PASSWORD :'migrator_pw';
ALTER ROLE careflow_app WITH PASSWORD :'app_pw';
ALTER ROLE careflow_ai_readonly WITH PASSWORD :'ai_pw';

-- Allow non-superuser careflow_migrator to assign function ownership to careflow_security_definer
-- without inheriting its privileges during normal SQL statements.
GRANT careflow_security_definer TO careflow_migrator WITH INHERIT FALSE;

-- 2. Database-level privileges & hardening
REVOKE CREATE ON SCHEMA public FROM PUBLIC;
GRANT CONNECT ON DATABASE :"db_name" TO careflow_migrator, careflow_app, careflow_ai_readonly;

-- Prevent future functions created by migrator/bootstrap from receiving PUBLIC EXECUTE
ALTER DEFAULT PRIVILEGES FOR ROLE careflow_migrator REVOKE EXECUTE ON FUNCTIONS FROM PUBLIC;
ALTER DEFAULT PRIVILEGES REVOKE EXECUTE ON FUNCTIONS FROM PUBLIC;

-- 3. PostgreSQL extensions required by CareFlow Stage 1
CREATE EXTENSION IF NOT EXISTS pgcrypto;
CREATE EXTENSION IF NOT EXISTS pg_trgm;

-- 4. Create 11 application schemas owned by careflow_migrator
CREATE SCHEMA IF NOT EXISTS iam AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS org AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS workforce AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS clinical_ops AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS resources AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS demand AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS ai AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS coordination AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS emergency AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS regional AUTHORIZATION careflow_migrator;
CREATE SCHEMA IF NOT EXISTS governance AUTHORIZATION careflow_migrator;

-- 5. Separate vendor-managed Hangfire schema (NOT owned by EF Core migrations)
CREATE SCHEMA IF NOT EXISTS hangfire AUTHORIZATION careflow_app;

-- 6. Grant schema usage to runtime app & function-owner principals
GRANT USAGE ON SCHEMA iam, org, workforce, clinical_ops, resources, demand, ai, coordination, emergency, regional, governance TO careflow_app, careflow_security_definer;
GRANT USAGE ON SCHEMA hangfire TO careflow_app;

-- AI read-only role receives USAGE on iam (GUC readers only, zero table grants), org, demand, ai, regional
GRANT USAGE ON SCHEMA iam, org, demand, ai, regional TO careflow_ai_readonly;

EOSQL
