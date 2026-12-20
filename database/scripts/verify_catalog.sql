-- =============================================================================
-- CareFlow Stage 1 — PostgreSQL 18 Catalog Verification Script
-- Execute against `careflow` database to verify schemas, tables, constraints,
-- RLS enablement, views, and role privileges.
-- =============================================================================

\echo '=== 1. Application Schemas (Expect 11) + Vendor Hangfire Schema (1) ==='
SELECT nspname AS schema_name
FROM pg_namespace
WHERE nspname IN (
    'iam','org','workforce','clinical_ops','resources','demand',
    'ai','coordination','emergency','regional','governance','hangfire'
)
ORDER BY nspname;

\echo '=== 2. Application Tables Count per Schema (Expect Total = 41) ==='
SELECT table_schema, COUNT(*) AS table_count
FROM information_schema.tables
WHERE table_schema IN (
    'iam','org','workforce','clinical_ops','resources','demand',
    'ai','coordination','emergency','regional','governance'
)
  AND table_type = 'BASE TABLE'
  AND table_name <> '__ef_migrations_history'
GROUP BY table_schema
ORDER BY table_schema;

\echo '=== 3. Total Application Tables (Expect 41) ==='
SELECT COUNT(*) AS total_app_tables
FROM information_schema.tables
WHERE table_schema IN (
    'iam','org','workforce','clinical_ops','resources','demand',
    'ai','coordination','emergency','regional','governance'
)
  AND table_type = 'BASE TABLE'
  AND table_name <> '__ef_migrations_history';

\echo '=== 4. Roles Privilege Check (Expect NOBYPASSRLS & NOSUPERUSER) ==='
SELECT rolname, rolsuper, rolbypassrls, rolcanlogin
FROM pg_roles
WHERE rolname IN ('careflow_migrator', 'careflow_security_definer', 'careflow_app', 'careflow_ai_readonly')
ORDER BY rolname;

\echo '=== 4b. Security-Definer Function Owners & PUBLIC Execute Revocation ==='
SELECT n.nspname AS schema_name,
       p.proname AS function_name,
       pg_get_userbyid(p.proowner) AS owner_role,
       p.prosecdef AS is_security_definer,
       p.proconfig AS function_config
FROM pg_proc p
JOIN pg_namespace n ON n.oid = p.pronamespace
WHERE n.nspname IN ('iam', 'governance', 'coordination')
ORDER BY n.nspname, p.proname;

\echo '=== 5. Row-Level Security Enabled & Forced ==='
SELECT n.nspname AS schema_name, c.relname AS table_name, c.relrowsecurity AS rls_enabled, c.relforcerowsecurity AS rls_forced
FROM pg_class c
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE n.nspname IN (
    'iam','org','workforce','clinical_ops','resources','demand',
    'ai','coordination','emergency','regional','governance'
)
  AND c.relkind = 'r'
ORDER BY n.nspname, c.relname;

\echo '=== 6. PostgreSQL 18 NULLS NOT DISTINCT Indexes ==='
SELECT schemaname, tablename, indexname, indexdef
FROM pg_indexes
WHERE indexdef ILIKE '%NULLS NOT DISTINCT%'
ORDER BY schemaname, tablename, indexname;

\echo '=== 7. AI Views (Expect security_invoker=true, security_barrier=true) ==='
SELECT n.nspname AS schema_name, c.relname AS view_name, c.reloptions
FROM pg_class c
JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE c.relkind = 'v'
  AND n.nspname IN ('demand', 'org');

\echo '=== 8. EF Core Migrations History Table Location ==='
SELECT schemaname, tablename
FROM pg_tables
WHERE tablename = '__ef_migrations_history';
