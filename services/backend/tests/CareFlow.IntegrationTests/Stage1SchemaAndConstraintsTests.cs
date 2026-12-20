using CareFlow.Application.Security;
using CareFlow.Domain.ClinicalOps;
using CareFlow.Domain.Common;
using CareFlow.Domain.Coordination;
using CareFlow.Domain.Demand;
using CareFlow.Infrastructure.Seeding;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CareFlow.IntegrationTests;

[Collection(Stage1DatabaseCollection.Name)]
public sealed class Stage1SchemaAndConstraintsTests(PostgreSqlStage1Fixture fixture)
{
    [Fact]
    public async Task DatabaseCatalog_ShouldContain11AppSchemasAnd41AppTables()
    {
        await using var conn = new NpgsqlConnection(fixture.MigratorConnectionString);
        await conn.OpenAsync();

        await using var schemaCmd = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM pg_namespace
            WHERE nspname IN ('iam','org','workforce','clinical_ops','resources','demand','ai','coordination','emergency','regional','governance');
            """, conn);
        var schemaCount = Convert.ToInt64(await schemaCmd.ExecuteScalarAsync());
        schemaCount.Should().Be(11);

        await using var tableCmd = new NpgsqlCommand(
            """
            SELECT COUNT(*) FROM information_schema.tables
            WHERE table_schema IN ('iam','org','workforce','clinical_ops','resources','demand','ai','coordination','emergency','regional','governance')
              AND table_type = 'BASE TABLE'
              AND table_name <> '__ef_migrations_history';
            """, conn);
        var tableCount = Convert.ToInt64(await tableCmd.ExecuteScalarAsync());
        tableCount.Should().Be(41);
    }

    [Fact]
    public async Task DemandRecords_NullDepartment_ShouldRejectDuplicatesViaNullsNotDistinct()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var existingSample = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                ct => db.DemandRecords.AsNoTracking().FirstAsync(d => d.DepartmentId == null, ct));

            var act = () => rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                async ct =>
                {
                    db.DemandRecords.Add(new DemandRecord
                    {
                        HospitalId = SyntheticDataSeeder.HospitalAId,
                        DepartmentId = null,
                        AilmentCategoryId = existingSample.AilmentCategoryId,
                        BucketDate = existingSample.BucketDate,
                        EncounterChannel = existingSample.EncounterChannel,
                        VisitCount = 10,
                        AdmissionCount = 2,
                        SourceType = "Manual"
                    });
                    await db.SaveChangesAsync(ct);
                });

            await act.Should().ThrowAsync<DbUpdateException>();
        }
    }

    [Fact]
    public async Task DemandRecords_NegativeCount_ShouldBeRejectedByCheckConstraint()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var act = () => rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                async ct =>
                {
                    db.DemandRecords.Add(new DemandRecord
                    {
                        HospitalId = SyntheticDataSeeder.HospitalAId,
                        BucketDate = new DateOnly(2030, 1, 1),
                        EncounterChannel = "OPD",
                        VisitCount = -1,
                        AdmissionCount = 0,
                        SourceType = "Manual"
                    });
                    await db.SaveChangesAsync(ct);
                });

            await act.Should().ThrowAsync<DbUpdateException>();
        }
    }

    [Fact]
    public async Task Encounters_InpatientWithoutAdmittedAtUtc_ShouldBeRejected()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var act = () => rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                async ct =>
                {
                    var deptId = await db.Departments.Select(d => d.Id).FirstAsync(ct);
                    var patId = await db.Patients.Select(p => p.Id).FirstAsync(ct);
                    db.Encounters.Add(new Encounter
                    {
                        HospitalId = SyntheticDataSeeder.HospitalAId,
                        DepartmentId = deptId,
                        PatientId = patId,
                        EncounterType = CareFlowDomainConstants.EncounterTypes.Inpatient,
                        ArrivedAtUtc = DateTimeOffset.UtcNow,
                        AdmittedAtUtc = null
                    });
                    await db.SaveChangesAsync(ct);
                });

            await act.Should().ThrowAsync<DbUpdateException>();
        }
    }

    [Fact]
    public async Task Beds_ConcurrentUpdate_ShouldThrowDbUpdateConcurrencyExceptionViaXmin()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db1, rls1, _, _) = fixture.CreateAppServices();
        var (db2, rls2, _, _) = fixture.CreateAppServices();
        await using (db1)
        await using (db2)
        {

            var bed = await rls1.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                ct => db1.Beds.FirstAsync(b => b.Status == CareFlowDomainConstants.BedStatuses.Available, ct));

            var bedCopy = await rls2.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                ct => db2.Beds.FirstAsync(b => b.Id == bed.Id, ct));

            await rls1.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                async ct =>
                {
                    bed.Status = CareFlowDomainConstants.BedStatuses.Maintenance;
                    bed.UpdatedAtUtc = DateTimeOffset.UtcNow;
                    await db1.SaveChangesAsync(ct);
                });

            var act = () => rls2.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                async ct =>
                {
                    bedCopy.Status = CareFlowDomainConstants.BedStatuses.Reserved;
                    bedCopy.UpdatedAtUtc = DateTimeOffset.UtcNow;
                    await db2.SaveChangesAsync(ct);
                });

            await act.Should().ThrowAsync<DbUpdateConcurrencyException>();
        }
    }

    [Fact]
    public async Task TransferRecords_BedFromWrongHospital_ShouldBeRejectedByCompositeFk()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var wrongHospitalBedId = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                ct => db.Beds.Select(b => b.Id).FirstAsync(ct));

            var targetBedId = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalBId),
                ct => db.Beds.Select(b => b.Id).FirstAsync(ct));

            var referral = new ReferralRequest
            {
                SourceHospitalId = SyntheticDataSeeder.HospitalAId,
                TargetHospitalId = SyntheticDataSeeder.HospitalBId,
                RequiredDeptCode = "ICU",
                Urgency = "Urgent",
                Status = CareFlowDomainConstants.ReferralStatuses.AcceptedConfirmed,
                ConfirmedBedId = targetBedId,
                ConfirmedByUserId = SyntheticDataSeeder.SystemAdminUserId,
                ConfirmedAtUtc = DateTimeOffset.UtcNow,
                ExpiresAtUtc = DateTimeOffset.UtcNow.AddHours(6)
            };

            await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                async ct =>
                {
                    db.ReferralRequests.Add(referral);
                    await db.SaveChangesAsync(ct);
                });

            var act = () => rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                async ct =>
                {
                    db.TransferRecords.Add(new TransferRecord
                    {
                        ReferralRequestId = referral.Id,
                        SourceHospitalId = SyntheticDataSeeder.HospitalAId,
                        ReceivingHospitalId = SyntheticDataSeeder.HospitalBId,
                        ConfirmedByUserId = SyntheticDataSeeder.SystemAdminUserId,
                        ConfirmedBedId = wrongHospitalBedId,
                        InitiatedByUserId = SyntheticDataSeeder.SystemAdminUserId,
                        Status = CareFlowDomainConstants.TransferStatuses.Initiated,
                        ConfirmedAtUtc = DateTimeOffset.UtcNow,
                        InitiatedAtUtc = DateTimeOffset.UtcNow
                    });
                    await db.SaveChangesAsync(ct);
                });

            await act.Should().ThrowAsync<DbUpdateException>();
        }
    }
}
