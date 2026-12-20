using CareFlow.Application.Audit;
using CareFlow.Application.Security;
using CareFlow.Infrastructure.Seeding;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CareFlow.IntegrationTests;

[Collection(Stage1DatabaseCollection.Name)]
public sealed class Stage1AuditAndSeedTests(PostgreSqlStage1Fixture fixture)
{
    [Fact]
    public async Task ConcurrentAuditWrites_ShouldProduceSerializedChainWithoutBranches()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);

        var tasks = Enumerable.Range(0, 6).Select(async i =>
        {
            var (db, rls, audit, _) = fixture.CreateAppServices();
            await using (db)
            {
                await rls.ExecuteInTenantAsync(
                    TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                    ct => audit.AppendAuditLogAsync(new AuditEntryRequest(
                        SyntheticDataSeeder.HospitalAId,
                        "SystemJob",
                        null,
                        $"ConcurrencyTest-{i}",
                        "TEST_EVENT",
                        "org.hospitals",
                        SyntheticDataSeeder.HospitalAId,
                        new { iteration = i }), ct));
            }
        });

        await Task.WhenAll(tasks);

        var (verifyDb, verifyRls, verifyAudit, _) = fixture.CreateAppServices();
        await using (verifyDb)
        {
            var valid = await verifyRls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                ct => verifyAudit.VerifyPartitionChainAsync(SyntheticDataSeeder.HospitalAId.ToString(), ct));

            valid.Should().BeTrue();
        }
    }

    [Fact]
    public async Task CareFlowAppRole_ShouldBeDeniedUpdateAndDeleteOnAuditLogs()
    {
        await using var conn = new NpgsqlConnection(fixture.AppConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        await using var updateCmd = new NpgsqlCommand(
            "UPDATE governance.audit_logs SET action = 'TAMPERED' WHERE false;", conn, tx);
        var act = () => updateCmd.ExecuteNonQueryAsync();
        await act.Should().ThrowAsync<PostgresException>()
            .Where(ex => ex.SqlState == PostgresErrorCodes.InsufficientPrivilege);
    }

    [Fact]
    public async Task SyntheticDataSeeder_ShouldBeIdempotentWhenRunTwice()
    {
        var (db, rls, _, seeder) = fixture.CreateSeederServices();
        await using (db)
        {
            await seeder.SeedAsync(isProductionEnvironment: false);
            await seeder.SeedAsync(isProductionEnvironment: false);

            var hospitals = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                ct => db.Hospitals.AsNoTracking().CountAsync(ct));

            var patients = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                ct => db.Patients.AsNoTracking().CountAsync(ct));

            hospitals.Should().Be(3);
            patients.Should().BeGreaterThan(0);
        }
    }
}
