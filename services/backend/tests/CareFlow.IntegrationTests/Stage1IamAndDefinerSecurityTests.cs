using CareFlow.Application.Audit;
using CareFlow.Application.Security;
using CareFlow.Domain.Common;
using CareFlow.Domain.Coordination;
using CareFlow.Domain.Iam;
using CareFlow.Infrastructure.Audit;
using CareFlow.Infrastructure.Seeding;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CareFlow.IntegrationTests;

[Collection(Stage1DatabaseCollection.Name)]
public sealed class Stage1IamAndDefinerSecurityTests(PostgreSqlStage1Fixture fixture)
{
    [Fact]
    public async Task AuthBootstrap_ShouldResolveUserAndMemberships_WithoutRecursionAndWithoutEnumeration()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var testOidc = "oidc-bootstrap-test-user-a";
            var userId = UuidV7.New();

            await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                async ct =>
                {
                    var roleId = await db.Roles.Where(r => r.Code == "HOSPITAL_COORDINATOR").Select(r => r.Id).FirstAsync(ct);
                    db.Users.Add(new User
                    {
                        Id = userId,
                        OidcSubject = testOidc,
                        Email = "coord-bootstrap-a@synthetic.careflow.local",
                        FullName = "Coordinator Bootstrap A",
                        IsActive = true
                    });
                    db.UserRoleAssignments.Add(new UserRoleAssignment
                    {
                        UserId = userId,
                        RoleId = roleId,
                        HospitalId = SyntheticDataSeeder.HospitalAId,
                        AssignedAtUtc = DateTimeOffset.UtcNow
                    });
                    await db.SaveChangesAsync(ct);
                });

            // 1. AuthBootstrap without HospitalId must succeed with zero 42P17 infinite recursion
            var (resolvedUser, memberships) = await rls.ExecuteInTenantAsync(
                TenantSessionContext.AuthBootstrap(testOidc),
                async ct =>
                {
                    var users = await db.Users.AsNoTracking().ToListAsync(ct);
                    var uras = await db.UserRoleAssignments.AsNoTracking().ToListAsync(ct);
                    return (users, uras);
                });

            resolvedUser.Should().ContainSingle(u => u.Id == userId);
            memberships.Should().ContainSingle(m => m.UserId == userId && m.HospitalId == SyntheticDataSeeder.HospitalAId);

            // 2. Non-matching / empty OIDC subject must fail closed (no enumeration)
            var (unknownUsers, unknownUras) = await rls.ExecuteInTenantAsync(
                TenantSessionContext.AuthBootstrap("oidc-nonexistent-subject"),
                async ct => (
                    await db.Users.AsNoTracking().ToListAsync(ct),
                    await db.UserRoleAssignments.AsNoTracking().ToListAsync(ct)));

            unknownUsers.Should().BeEmpty();
            unknownUras.Should().BeEmpty();
        }
    }

    [Fact]
    public async Task IamIsolation_HospitalA_ShouldNotReadHospitalBRoleAssignmentsOrUsers()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var hospBUserId = UuidV7.New();
            await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                async ct =>
                {
                    var roleId = await db.Roles.Where(r => r.Code == "DOCTOR_NURSE").Select(r => r.Id).FirstAsync(ct);
                    db.Users.Add(new User
                    {
                        Id = hospBUserId,
                        OidcSubject = "oidc-hosp-b-only-user",
                        Email = "doc-b-only@synthetic.careflow.local",
                        FullName = "Doctor Hospital B Only",
                        IsActive = true
                    });
                    db.UserRoleAssignments.Add(new UserRoleAssignment
                    {
                        UserId = hospBUserId,
                        RoleId = roleId,
                        HospitalId = SyntheticDataSeeder.HospitalBId,
                        AssignedAtUtc = DateTimeOffset.UtcNow
                    });
                    await db.SaveChangesAsync(ct);
                });

            var (usersSeenByA, urasSeenByA) = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId),
                async ct => (
                    await db.Users.AsNoTracking().ToListAsync(ct),
                    await db.UserRoleAssignments.AsNoTracking().ToListAsync(ct)));

            usersSeenByA.Should().NotContain(u => u.Id == hospBUserId);
            urasSeenByA.Should().OnlyContain(a => a.HospitalId == SyntheticDataSeeder.HospitalAId);
        }
    }

    [Fact]
    public async Task CoordinatorDiscovery_ShouldRequireCoordinatorRole_AndFailClosedForClinicalStaff()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, _, _) = fixture.CreateAppServices();
        await using (db)
        {

            var coordUserId = UuidV7.New();
            var nurseUserId = UuidV7.New();

            await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                async ct =>
                {
                    var coordRoleId = await db.Roles.Where(r => r.Code == "HOSPITAL_COORDINATOR").Select(r => r.Id).FirstAsync(ct);
                    var nurseRoleId = await db.Roles.Where(r => r.Code == "DOCTOR_NURSE").Select(r => r.Id).FirstAsync(ct);

                    db.Users.AddRange(
                        new User { Id = coordUserId, OidcSubject = "oidc-coord-disc", Email = "coord-disc@synthetic.careflow.local", FullName = "Coord Disc", IsActive = true },
                        new User { Id = nurseUserId, OidcSubject = "oidc-nurse-disc", Email = "nurse-disc@synthetic.careflow.local", FullName = "Nurse Disc", IsActive = true });

                    db.UserRoleAssignments.AddRange(
                        new UserRoleAssignment { UserId = coordUserId, RoleId = coordRoleId, HospitalId = SyntheticDataSeeder.HospitalAId, AssignedAtUtc = DateTimeOffset.UtcNow },
                        new UserRoleAssignment { UserId = nurseUserId, RoleId = nurseRoleId, HospitalId = SyntheticDataSeeder.HospitalAId, AssignedAtUtc = DateTimeOffset.UtcNow });

                    await db.SaveChangesAsync(ct);
                });

            var coordHospitals = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForDiscovery(SyntheticDataSeeder.HospitalAId, coordUserId),
                ct => db.Hospitals.AsNoTracking().ToListAsync(ct));
            coordHospitals.Should().HaveCount(3);

            var nurseHospitals = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForDiscovery(SyntheticDataSeeder.HospitalAId, nurseUserId),
                ct => db.Hospitals.AsNoTracking().ToListAsync(ct));
            nurseHospitals.Should().BeEmpty();
        }
    }

    [Fact]
    public async Task SecurityDefinerFunctions_ShouldBeOwnedByNoLoginDefiner_HavePublicRevoked_AndDenyAiRole()
    {
        await using var migConn = new NpgsqlConnection(fixture.MigratorConnectionString);
        await migConn.OpenAsync();

        // Verify all 4 CareFlow roles exist with NOSUPERUSER and NOBYPASSRLS
        await using (var roleCmd = new NpgsqlCommand(
            """
            SELECT rolname, rolsuper, rolbypassrls, rolcanlogin
            FROM pg_roles
            WHERE rolname IN ('careflow_migrator', 'careflow_security_definer', 'careflow_app', 'careflow_ai_readonly');
            """, migConn))
        await using (var r = await roleCmd.ExecuteReaderAsync())
        {
            var seen = 0;
            while (await r.ReadAsync())
            {
                seen++;
                var name = r.GetString(0);
                r.GetBoolean(1).Should().BeFalse($"{name} must be NOSUPERUSER");
                r.GetBoolean(2).Should().BeFalse($"{name} must be NOBYPASSRLS");
                if (name == "careflow_security_definer")
                    r.GetBoolean(3).Should().BeFalse("careflow_security_definer must be NOLOGIN");
            }
            seen.Should().Be(4);
        }

        // Verify every SECURITY DEFINER function owner, search_path, and PUBLIC EXECUTE revocation
        await using (var fnCmd = new NpgsqlCommand(
            """
            SELECT n.nspname || '.' || p.proname,
                   pg_get_userbyid(p.proowner),
                   COALESCE(array_to_string(p.proconfig, ','), ''),
                   has_function_privilege('public', p.oid, 'EXECUTE')
            FROM pg_proc p
            JOIN pg_namespace n ON n.oid = p.pronamespace
            WHERE n.nspname IN ('iam', 'governance', 'coordination')
              AND p.prosecdef = true;
            """, migConn))
        await using (var r = await fnCmd.ExecuteReaderAsync())
        {
            var definerCount = 0;
            while (await r.ReadAsync())
            {
                definerCount++;
                var fnName = r.GetString(0);
                r.GetString(1).Should().Be("careflow_security_definer", $"{fnName} owner");
                r.GetString(2).Should().Contain("search_path", $"{fnName} fixed search_path");
                r.GetString(2).Should().NotContain("public", $"{fnName} must exclude public schema from search_path");
                r.GetBoolean(3).Should().BeFalse($"{fnName} must revoke PUBLIC EXECUTE");
            }
            definerCount.Should().BeGreaterThanOrEqualTo(6);
        }

        // Verify careflow_ai_readonly cannot execute operational SECURITY DEFINER functions
        await using var aiConn = new NpgsqlConnection(fixture.AiReadOnlyConnectionString);
        await aiConn.OpenAsync();
        await using var execCmd = new NpgsqlCommand(
            "SELECT coordination.release_reserved_bed_on_cancel(@id, 'unauthorized');", aiConn);
        execCmd.Parameters.AddWithValue("id", UuidV7.New());
        var act = () => execCmd.ExecuteScalarAsync();
        await act.Should().ThrowAsync<PostgresException>()
            .Where(ex => ex.SqlState == PostgresErrorCodes.InsufficientPrivilege);
    }

    [Fact]
    public async Task ReferralCancelSecurityDefiner_ShouldEnforceParticipationRoleAndTransferSafety_AndRecordValidAudit()
    {
        var (seedDb, _, _, seeder) = fixture.CreateSeederServices();
        await using (seedDb) await seeder.SeedAsync(isProductionEnvironment: false);
        var (db, rls, audit, _) = fixture.CreateAppServices();
        await using (db)
        {

            var coordUserId = UuidV7.New();
            var docUserId = UuidV7.New();
            var referralCancellableId = UuidV7.New();
            var referralInTransitId = UuidV7.New();

            Guid targetBed1Id = Guid.Empty;
            Guid targetBed2Id = Guid.Empty;

            await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                async ct =>
                {
                    var coordRoleId = await db.Roles.Where(r => r.Code == "HOSPITAL_COORDINATOR").Select(r => r.Id).FirstAsync(ct);
                    var docRoleId = await db.Roles.Where(r => r.Code == "DOCTOR_NURSE").Select(r => r.Id).FirstAsync(ct);

                    db.Users.AddRange(
                        new User { Id = coordUserId, OidcSubject = "oidc-coord-cancel-test", Email = "coord-cancel@synthetic.careflow.local", FullName = "Coord Cancel", IsActive = true },
                        new User { Id = docUserId, OidcSubject = "oidc-doc-cancel-test", Email = "doc-cancel@synthetic.careflow.local", FullName = "Doc Cancel", IsActive = true });

                    db.UserRoleAssignments.AddRange(
                        new UserRoleAssignment { UserId = coordUserId, RoleId = coordRoleId, HospitalId = SyntheticDataSeeder.HospitalAId, AssignedAtUtc = DateTimeOffset.UtcNow },
                        new UserRoleAssignment { UserId = docUserId, RoleId = docRoleId, HospitalId = SyntheticDataSeeder.HospitalAId, AssignedAtUtc = DateTimeOffset.UtcNow });

                    var templateBedB = await db.Beds.AsNoTracking().FirstAsync(b => b.HospitalId == SyntheticDataSeeder.HospitalBId, ct);
                    var testBed1 = new CareFlow.Domain.Resources.Bed
                    {
                        Id = UuidV7.New(),
                        HospitalId = SyntheticDataSeeder.HospitalBId,
                        DepartmentId = templateBedB.DepartmentId,
                        BedCategoryId = templateBedB.BedCategoryId,
                        BedLabel = $"CANCEL-TEST-1-{UuidV7.New().ToString("N")[..6]}",
                        Status = CareFlowDomainConstants.BedStatuses.Reserved,
                        UpdatedAtUtc = DateTimeOffset.UtcNow
                    };
                    var testBed2 = new CareFlow.Domain.Resources.Bed
                    {
                        Id = UuidV7.New(),
                        HospitalId = SyntheticDataSeeder.HospitalBId,
                        DepartmentId = templateBedB.DepartmentId,
                        BedCategoryId = templateBedB.BedCategoryId,
                        BedLabel = $"CANCEL-TEST-2-{UuidV7.New().ToString("N")[..6]}",
                        Status = CareFlowDomainConstants.BedStatuses.Reserved,
                        UpdatedAtUtc = DateTimeOffset.UtcNow
                    };
                    db.Beds.AddRange(testBed1, testBed2);
                    targetBed1Id = testBed1.Id;
                    targetBed2Id = testBed2.Id;

                    db.ReferralRequests.AddRange(
                        new ReferralRequest
                        {
                            Id = referralCancellableId,
                            SourceHospitalId = SyntheticDataSeeder.HospitalAId,
                            TargetHospitalId = SyntheticDataSeeder.HospitalBId,
                            RequiredDeptCode = "ICU",
                            Urgency = "Urgent",
                            Status = CareFlowDomainConstants.ReferralStatuses.AcceptedConfirmed,
                            ConfirmedBedId = targetBed1Id,
                            ConfirmedByUserId = SyntheticDataSeeder.SystemAdminUserId,
                            ConfirmedAtUtc = DateTimeOffset.UtcNow,
                            ReservationExpiresAtUtc = DateTimeOffset.UtcNow.AddHours(2),
                            ExpiresAtUtc = DateTimeOffset.UtcNow.AddHours(4)
                        },
                        new ReferralRequest
                        {
                            Id = referralInTransitId,
                            SourceHospitalId = SyntheticDataSeeder.HospitalAId,
                            TargetHospitalId = SyntheticDataSeeder.HospitalBId,
                            RequiredDeptCode = "ICU",
                            Urgency = "Critical",
                            Status = CareFlowDomainConstants.ReferralStatuses.AcceptedConfirmed,
                            ConfirmedBedId = targetBed2Id,
                            ConfirmedByUserId = SyntheticDataSeeder.SystemAdminUserId,
                            ConfirmedAtUtc = DateTimeOffset.UtcNow,
                            ReservationExpiresAtUtc = DateTimeOffset.UtcNow.AddHours(-1),
                            ExpiresAtUtc = DateTimeOffset.UtcNow.AddHours(4)
                        });

                    db.TransferRecords.Add(new TransferRecord
                    {
                        ReferralRequestId = referralInTransitId,
                        SourceHospitalId = SyntheticDataSeeder.HospitalAId,
                        ReceivingHospitalId = SyntheticDataSeeder.HospitalBId,
                        ConfirmedByUserId = SyntheticDataSeeder.SystemAdminUserId,
                        ConfirmedBedId = targetBed2Id,
                        InitiatedByUserId = coordUserId,
                        Status = CareFlowDomainConstants.TransferStatuses.InTransit,
                        ConfirmedAtUtc = DateTimeOffset.UtcNow,
                        InitiatedAtUtc = DateTimeOffset.UtcNow,
                        InTransitAtUtc = DateTimeOffset.UtcNow
                    });

                    await db.SaveChangesAsync(ct);
                });

            // 1. Non-participant Hospital C must be rejected
            var nonParticipantAct = () => rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalCId, coordUserId),
                ct => db.Database.ExecuteSqlRawAsync(
                    "SELECT coordination.release_reserved_bed_on_cancel({0}, {1});", [referralCancellableId, "spoofed hospital C"], ct));
            await nonParticipantAct.Should().ThrowAsync<PostgresException>().Where(e => e.SqlState == PostgresErrorCodes.InsufficientPrivilege);

            // 2. Hospital A user lacking cancel permission (DOCTOR_NURSE) must be rejected
            var lowPrivAct = () => rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId, docUserId),
                ct => db.Database.ExecuteSqlRawAsync(
                    "SELECT coordination.release_reserved_bed_on_cancel({0}, {1});", [referralCancellableId, "nurse unauthorized"], ct));
            await lowPrivAct.Should().ThrowAsync<PostgresException>().Where(e => e.SqlState == PostgresErrorCodes.InsufficientPrivilege);

            // 3. Transfer already InTransit must block both coordinator cancel and SystemSweep expiry cleanup
            var inTransitAct = () => rls.ExecuteInTenantAsync(
                TenantSessionContext.ForSystemSweep(),
                ct => db.Database.ExecuteSqlRawAsync(
                    "SELECT coordination.release_reserved_bed_on_cancel({0}, {1});", [referralInTransitId, "expired"], ct));
            await inTransitAct.Should().ThrowAsync<PostgresException>();

            // 3b. Non-expired AcceptedConfirmed referral must reject SystemSweep expiry release
            var nonExpiredSweepAct = () => rls.ExecuteInTenantAsync(
                TenantSessionContext.ForSystemSweep(),
                ct => db.Database.ExecuteSqlRawAsync(
                    "SELECT coordination.release_reserved_bed_on_cancel({0}, {1});", [referralCancellableId, "premature sweep"], ct));
            await nonExpiredSweepAct.Should().ThrowAsync<PostgresException>().Where(e => e.SqlState == PostgresErrorCodes.InsufficientPrivilege);

            // 4. Authorized coordinator cancellation atomically cancels referral, releases bed in target Hospital B, and writes valid audit hash chain
            await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForHospital(SyntheticDataSeeder.HospitalAId, coordUserId),
                ct => db.Database.ExecuteSqlRawAsync(
                    "SELECT coordination.release_reserved_bed_on_cancel({0}, {1});", [referralCancellableId, "Patient stabilized locally"], ct));

            var (bed1After, auditValid) = await rls.ExecuteInTenantAsync(
                TenantSessionContext.ForPlatformAdmin(SyntheticDataSeeder.SystemAdminUserId),
                async ct => (
                    await db.Beds.AsNoTracking().SingleAsync(b => b.Id == targetBed1Id, ct),
                    await audit.VerifyPartitionChainAsync(SyntheticDataSeeder.HospitalAId.ToString(), ct)));

            bed1After.Status.Should().Be(CareFlowDomainConstants.BedStatuses.Available);
            auditValid.Should().BeTrue();
        }
    }

    [Fact]
    public async Task Migrations_ReApplyingMigrateAsync_ShouldBeNoOpWithZeroPendingChanges()
    {
        await using var migratorDb = fixture.CreateMigratorDbContext();
        var pending = (await migratorDb.Database.GetPendingMigrationsAsync()).ToList();
        pending.Should().BeEmpty();

        await migratorDb.Database.MigrateAsync();
        (await migratorDb.Database.GetPendingMigrationsAsync()).Should().BeEmpty();
    }
}
