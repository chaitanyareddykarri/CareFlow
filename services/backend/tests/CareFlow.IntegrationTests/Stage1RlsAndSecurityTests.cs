using CareFlow.Application.Security;
using CareFlow.Domain.Common;
using CareFlow.Domain.Coordination;
using CareFlow.Infrastructure.Seeding;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CareFlow.IntegrationTests;

[Collection(Stage1DatabaseCollection.Name)]
public sealed class Stage1RlsAndSecurityTests(PostgreSqlStage1Fixture fixture)
{
    [Fact]
    public async Task HospitalA_ShouldNeverReadHospitalBPatients()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var patientsInA = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                ct => db.Patients.AsNoTracking().ToListAsync(ct));

            patientsInA.Should().NotBeEmpty();
            patientsInA.Should().OnlyContain(p => p.HospitalId == SyntheticDataSeeder.HospitalAId);
        }
    }

    [Fact]
    public async Task MissingTenantContext_ShouldFailClosedWithZeroRows()
    {
        await using var db = fixture.CreateAppDbContext();
        var patients = await db.Patients.AsNoTracking().ToListAsync();
        patients.Should().BeEmpty();
    }

    [Fact]
    public async Task PooledConnection_ShouldNotLeakTenantContextAcrossTransactions()
    {
        var dsBuilder = new NpgsqlDataSourceBuilder(fixture.AppConnectionString);
        await using var dataSource = dsBuilder.Build();

        await using (var conn1 = await dataSource.OpenConnectionAsync())
        await using (var tx1 = await conn1.BeginTransactionAsync())
        {
            await using var setCmd = new NpgsqlCommand(
                "SELECT set_config('app.tenant_scope', 'Hospital', true), set_config('app.current_hospital_id', @h, true);",
                conn1, tx1);
            setCmd.Parameters.AddWithValue("h", SyntheticDataSeeder.HospitalAId.ToString());
            await setCmd.ExecuteNonQueryAsync();
            await tx1.CommitAsync();
        }

        await using (var conn2 = await dataSource.OpenConnectionAsync())
        await using (var checkCmd = new NpgsqlCommand("SELECT iam.current_scope(), iam.current_hospital_uuid();", conn2))
        await using (var reader = await checkCmd.ExecuteReaderAsync())
        {
            await reader.ReadAsync();
            reader.GetString(0).Should().BeEmpty();
            reader.IsDBNull(1).Should().BeTrue();
        }
    }

    [Fact]
    public async Task SystemSweepAndAiAndRegional_ShouldNeverAccessClinicalOpsPatients()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var sweepPatients = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForSystemSweep(),
                ct => db.Patients.AsNoTracking().ToListAsync(ct));
            sweepPatients.Should().BeEmpty();

            var regionalPatients = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForRegional(SyntheticDataSeeder.RegionSouthId),
                ct => db.Patients.AsNoTracking().ToListAsync(ct));
            regionalPatients.Should().BeEmpty();
        }

        await using var aiDb = fixture.CreateAiReadOnlyDbContext();
        var aiAct = () => aiDb.Patients.AsNoTracking().ToListAsync();
        await aiAct.Should().ThrowAsync<PostgresException>();
    }

    [Fact]
    public async Task AiReadOnlyRole_ShouldQueryDeIdentifiedViews_ButNeverCrossHospitalWhenHospitalScoped()
    {
        await using var conn = new NpgsqlConnection(fixture.AiReadOnlyConnectionString);
        await conn.OpenAsync();
        await using var tx = await conn.BeginTransactionAsync();

        await using (var setCmd = new NpgsqlCommand(
            "SELECT set_config('app.tenant_scope', 'Hospital', true), set_config('app.current_hospital_id', @h, true);",
            conn, tx))
        {
            setCmd.Parameters.AddWithValue("h", SyntheticDataSeeder.HospitalAId.ToString());
            await setCmd.ExecuteNonQueryAsync();
        }

        await using var cmd = new NpgsqlCommand("SELECT DISTINCT hospital_id FROM org.v_hospital_topology;", conn, tx);
        var hospitalIds = new List<Guid>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            hospitalIds.Add(reader.GetGuid(0));

        hospitalIds.Should().OnlyContain(id => id == SyntheticDataSeeder.HospitalAId);
    }

    [Fact]
    public async Task DualTenantReferral_ShouldBeVisibleToSourceAndTarget_HiddenFromHospitalC()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var referralId = UuidV7.New();
            await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                async ct =>
                {
                    db.ReferralRequests.Add(new ReferralRequest
                    {
                        Id = referralId,
                        SourceHospitalId = SyntheticDataSeeder.HospitalAId,
                        TargetHospitalId = SyntheticDataSeeder.HospitalBId,
                        RequiredDeptCode = "CARD",
                        Urgency = "Urgent",
                        Status = CareFlowDomainConstants.ReferralStatuses.PendingConfirmation,
                        ExpiresAtUtc = DateTimeOffset.UtcNow.AddHours(4)
                    });
                    await db.SaveChangesAsync(ct);
                });

            var seenByTargetB = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalBId),
                ct => db.ReferralRequests.AsNoTracking().AnyAsync(r => r.Id == referralId, ct));
            seenByTargetB.Should().BeTrue();

            var seenByThirdPartyC = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalCId),
                ct => db.ReferralRequests.AsNoTracking().AnyAsync(r => r.Id == referralId, ct));
            seenByThirdPartyC.Should().BeFalse();
        }
    }
}
