using System.Text.RegularExpressions;
using CareFlow.Application.Audit;
using CareFlow.Application.Security;
using CareFlow.Infrastructure.Audit;
using CareFlow.Infrastructure.Persistence;
using CareFlow.Infrastructure.Security;
using CareFlow.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Testcontainers.PostgreSql;

namespace CareFlow.IntegrationTests;

public sealed partial class PostgreSqlStage1Fixture : IAsyncLifetime
{
    private const string TestMigratorPassword = "stage1_test_migrator_pw";
    private const string TestAppPassword = "stage1_test_app_pw";
    private const string TestAiPassword = "stage1_test_ai_pw";

    private readonly string? _externalAdminConn = Environment.GetEnvironmentVariable("CAREFLOW_TEST_POSTGRES_ADMIN");
    private PostgreSqlContainer? _container;
    private string _superuserConnectionString = string.Empty;

    [GeneratedRegex("^[a-zA-Z0-9_]+$")]
    private static partial Regex SafeIdentifierRegex();

    public string SuperuserConnectionString => _superuserConnectionString;

    public string MigratorConnectionString => new NpgsqlConnectionStringBuilder(_superuserConnectionString)
    {
        Username = "careflow_migrator",
        Password = TestMigratorPassword
    }.ConnectionString;

    public string AppConnectionString => new NpgsqlConnectionStringBuilder(_superuserConnectionString)
    {
        Username = "careflow_app",
        Password = TestAppPassword
    }.ConnectionString;

    public string AiReadOnlyConnectionString => new NpgsqlConnectionStringBuilder(_superuserConnectionString)
    {
        Username = "careflow_ai_readonly",
        Password = TestAiPassword
    }.ConnectionString;

    public async Task InitializeAsync()
    {
        if (!string.IsNullOrWhiteSpace(_externalAdminConn))
        {
            var csb = new NpgsqlConnectionStringBuilder(_externalAdminConn);
            var targetDb = string.IsNullOrWhiteSpace(csb.Database) ? "careflow_test" : csb.Database;
            if (!SafeIdentifierRegex().IsMatch(targetDb))
                throw new InvalidOperationException($"Unsafe test database identifier: '{targetDb}'.");

            var adminMaintenance = new NpgsqlConnectionStringBuilder(csb.ConnectionString) { Database = "postgres" }.ConnectionString;
            await using (var adminConn = new NpgsqlConnection(adminMaintenance))
            {
                await adminConn.OpenAsync();
                await using (var termCmd = new NpgsqlCommand(
                    "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = @db AND pid <> pg_backend_pid();",
                    adminConn))
                {
                    termCmd.Parameters.AddWithValue("db", targetDb);
                    await termCmd.ExecuteNonQueryAsync();
                }

                await using (var dropCmd = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{targetDb}\";", adminConn))
                    await dropCmd.ExecuteNonQueryAsync();

                await using (var createCmd = new NpgsqlCommand($"CREATE DATABASE \"{targetDb}\";", adminConn))
                    await createCmd.ExecuteNonQueryAsync();
            }

            csb.Database = targetDb;
            _superuserConnectionString = csb.ConnectionString;
        }
        else
        {
            _container = new PostgreSqlBuilder("postgres:18.7-bookworm")
                .WithDatabase("careflow")
                .WithUsername("postgres")
                .WithPassword("stage1_test_postgres_pw")
                .Build();
            await _container.StartAsync();
            _superuserConnectionString = _container.GetConnectionString();
        }

        // 1. Bootstrap roles, extensions, and schemas strictly once as superuser (mirroring 01_init_roles_and_extensions.sh)
        var targetDatabaseName = new NpgsqlConnectionStringBuilder(_superuserConnectionString).Database ?? "careflow";
        if (!SafeIdentifierRegex().IsMatch(targetDatabaseName))
            throw new InvalidOperationException($"Unsafe target database identifier: '{targetDatabaseName}'.");

        await using (var adminConn = new NpgsqlConnection(SuperuserConnectionString))
        {
            await adminConn.OpenAsync();
            var bootstrapSql = $"""
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_migrator') THEN
                        CREATE ROLE careflow_migrator WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS PASSWORD '{TestMigratorPassword}';
                    ELSE
                        ALTER ROLE careflow_migrator WITH PASSWORD '{TestMigratorPassword}';
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_security_definer') THEN
                        CREATE ROLE careflow_security_definer WITH NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS;
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_app') THEN
                        CREATE ROLE careflow_app WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE INHERIT NOREPLICATION NOBYPASSRLS PASSWORD '{TestAppPassword}';
                    ELSE
                        ALTER ROLE careflow_app WITH PASSWORD '{TestAppPassword}';
                    END IF;
                    IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_ai_readonly') THEN
                        CREATE ROLE careflow_ai_readonly WITH LOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE INHERIT NOREPLICATION NOBYPASSRLS PASSWORD '{TestAiPassword}';
                    ELSE
                        ALTER ROLE careflow_ai_readonly WITH PASSWORD '{TestAiPassword}';
                    END IF;
                END
                $$;

                GRANT careflow_security_definer TO careflow_migrator WITH INHERIT FALSE;
                REVOKE CREATE ON SCHEMA public FROM PUBLIC;
                GRANT CONNECT ON DATABASE "{targetDatabaseName}" TO careflow_migrator, careflow_app, careflow_ai_readonly;
                ALTER DEFAULT PRIVILEGES FOR ROLE careflow_migrator REVOKE EXECUTE ON FUNCTIONS FROM PUBLIC;
                ALTER DEFAULT PRIVILEGES REVOKE EXECUTE ON FUNCTIONS FROM PUBLIC;

                CREATE EXTENSION IF NOT EXISTS pgcrypto;
                CREATE EXTENSION IF NOT EXISTS pg_trgm;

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
                CREATE SCHEMA IF NOT EXISTS hangfire AUTHORIZATION careflow_app;
                """;
            await using var cmd = new NpgsqlCommand(bootstrapSql, adminConn);
            await cmd.ExecuteNonQueryAsync();
        }

        // 2. Apply authoritative EF Core migrations strictly using careflow_migrator (NOSUPERUSER)
        // Migration 2 executes Stage1Security.sql atomically; never run a duplicate script afterward.
        await using var migratorDb = BuildDbContext(MigratorConnectionString);
        if (!migratorDb.Database.GetMigrations().Any())
        {
            throw new InvalidOperationException(
                "No EF Core migrations were found in CareFlow.Infrastructure. " +
                "Generate InitialSchema and SecurityRlsAuditAndCompositeFks migrations via dotnet ef first.");
        }

        await migratorDb.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
        }
        else if (!string.IsNullOrWhiteSpace(_externalAdminConn))
        {
            var csb = new NpgsqlConnectionStringBuilder(_superuserConnectionString);
            var targetDb = csb.Database;
            if (!string.IsNullOrWhiteSpace(targetDb) &&
                SafeIdentifierRegex().IsMatch(targetDb) &&
                !string.Equals(targetDb, "careflow", StringComparison.OrdinalIgnoreCase))
            {
                var adminMaintenance = new NpgsqlConnectionStringBuilder(csb.ConnectionString) { Database = "postgres" }.ConnectionString;
                await using var adminConn = new NpgsqlConnection(adminMaintenance);
                await adminConn.OpenAsync();
                await using (var termCmd = new NpgsqlCommand(
                    "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = @db AND pid <> pg_backend_pid();",
                    adminConn))
                {
                    termCmd.Parameters.AddWithValue("db", targetDb);
                    await termCmd.ExecuteNonQueryAsync();
                }
                await using (var dropCmd = new NpgsqlCommand($"DROP DATABASE IF EXISTS \"{targetDb}\";", adminConn))
                    await dropCmd.ExecuteNonQueryAsync();
            }
        }
    }

    public CareFlowDbContext CreateMigratorDbContext() => BuildDbContext(MigratorConnectionString);
    public CareFlowDbContext CreateAppDbContext() => BuildDbContext(AppConnectionString);
    public CareFlowDbContext CreateAiReadOnlyDbContext() => BuildDbContext(AiReadOnlyConnectionString);

    public (CareFlowDbContext Db, IRlsExecutionScope Rls, IAuditService Audit, ISyntheticDataSeeder Seeder) CreateAppServices() =>
        CreateServicesFor(AppConnectionString);

    public (CareFlowDbContext Db, IRlsExecutionScope Rls, IAuditService Audit, ISyntheticDataSeeder Seeder) CreateSeederServices() =>
        CreateServicesFor(MigratorConnectionString);

    private static (CareFlowDbContext Db, IRlsExecutionScope Rls, IAuditService Audit, ISyntheticDataSeeder Seeder) CreateServicesFor(string connectionString)
    {
        var db = BuildDbContext(connectionString);
        var accessor = new TenantContextAccessor();
        var rls = new RlsExecutionScope(db, accessor);
        var audit = new AuditService(db);
        var seeder = new SyntheticDataSeeder(db, rls, audit);
        return (db, rls, audit, seeder);
    }

    private static CareFlowDbContext BuildDbContext(string connectionString)
    {
        var options = new DbContextOptionsBuilder<CareFlowDbContext>()
            .UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsHistoryTable("__ef_migrations_history", "governance");
                npgsql.EnableRetryOnFailure(3);
            })
            .Options;
        return new CareFlowDbContext(options);
    }
}

[CollectionDefinition(Name)]
public sealed class Stage1DatabaseCollection : ICollectionFixture<PostgreSqlStage1Fixture>
{
    public const string Name = "Stage1PostgreSqlCollection";
}
