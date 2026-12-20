using System.Security.Cryptography;
using System.Text;
using CareFlow.Application.Audit;
using CareFlow.Application.Security;
using CareFlow.Domain.ClinicalOps;
using CareFlow.Domain.Common;
using CareFlow.Domain.Demand;
using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using CareFlow.Domain.Regional;
using CareFlow.Domain.Resources;
using CareFlow.Domain.Workforce;
using CareFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CareFlow.Infrastructure.Seeding;

/// <summary>
/// Deterministic, idempotent synthetic development data seeder.
/// Strictly blocked in Production environments and contains zero real patient or hospital records.
/// </summary>
public sealed class SyntheticDataSeeder(
    CareFlowDbContext dbContext,
    IRlsExecutionScope rlsScope,
    IAuditService auditService) : ISyntheticDataSeeder
{
    public static readonly Guid RegionSouthId = Guid.Parse("01940000-0000-7000-8000-000000000001");
    public static readonly Guid RegionNorthId = Guid.Parse("01940000-0000-7000-8000-000000000002");

    public static readonly Guid OrgAlphaId = Guid.Parse("01940000-0000-7000-8000-000000000011");
    public static readonly Guid OrgBetaId = Guid.Parse("01940000-0000-7000-8000-000000000012");

    public static readonly Guid HospitalAId = Guid.Parse("01940000-0000-7000-8000-000000000101");
    public static readonly Guid HospitalBId = Guid.Parse("01940000-0000-7000-8000-000000000102");
    public static readonly Guid HospitalCId = Guid.Parse("01940000-0000-7000-8000-000000000103");

    public static readonly Guid SystemAdminUserId = Guid.Parse("01940000-0000-7000-8000-000000000201");

    public async Task SeedAsync(bool isProductionEnvironment, CancellationToken cancellationToken = default)
    {
        if (isProductionEnvironment)
            throw new InvalidOperationException("Synthetic development seeding is strictly prohibited in Production environments.");

        await rlsScope.ExecuteInTenantAsync(TenantSessionContext.ForPlatformAdmin(SystemAdminUserId), async ct =>
        {
            await SeedReferenceDataAsync(ct);
            await SeedSyntheticUsersAndOrgsAsync(ct);
            await SeedSyntheticHospitalsAndResourcesAsync(ct);
            await SeedSyntheticDemand24MonthsAsync(ct);
        }, cancellationToken);
    }

    private async Task SeedReferenceDataAsync(CancellationToken ct)
    {
        var rolesSpec = new (string Code, string Name, string Scope)[]
        {
            ("SUPER_ADMIN", "Super Administrator", "Platform"),
            ("REGIONAL_AUTHORITY", "Regional Authority", "Region"),
            ("HOSPITAL_ADMIN", "Hospital Administrator", "Hospital"),
            ("HOSPITAL_COORDINATOR", "Hospital Coordinator", "Hospital"),
            ("PMO", "Principal Medical Officer", "Hospital"),
            ("DEPARTMENT_HEAD", "Department Head", "Dept"),
            ("DATA_ANALYST", "Data Analyst", "Hospital"),
            ("DOCTOR_NURSE", "Doctor / Nurse", "Dept"),
            ("AMBULANCE_TEAM", "Ambulance Team", "Hospital"),
            ("DISPATCHER", "Emergency Dispatcher", "Hospital"),
            ("COMMAND_CENTRE_OPERATOR", "Command Centre Operator", "Hospital"),
            ("SYSTEM_ADMIN", "System Administrator", "Hospital")
        };

        var existingRoleCodes = await dbContext.Roles.Select(r => r.Code).ToHashSetAsync(ct);
        var roleByCode = await dbContext.Roles.ToDictionaryAsync(r => r.Code, ct);

        foreach (var (idx, (code, name, scope)) in rolesSpec.Index())
        {
            if (!existingRoleCodes.Contains(code))
            {
                var role = new Role
                {
                    Id = Guid.Parse($"01940000-0000-7000-8100-{(idx + 1):D12}"),
                    Code = code,
                    Name = name,
                    ScopeLevel = scope
                };
                dbContext.Roles.Add(role);
                roleByCode[code] = role;
            }
        }

        var permsSpec = new (string Code, string Module, string Desc)[]
        {
            ("iam.users.read", "IdentityAccess", "Read user directory"),
            ("iam.roles.assign", "IdentityAccess", "Assign and revoke scoped roles"),
            ("hospitals.read", "Hospital", "Read hospital profiles"),
            ("hospitals.create", "Hospital", "Register hospital facilities"),
            ("hospitals.update", "Hospital", "Update hospital profile"),
            ("departments.read", "DepartmentService", "Read departments and services"),
            ("departments.manage", "DepartmentService", "Manage departments and services"),
            ("readiness.update", "Hospital", "Publish readiness snapshots"),
            ("staff.read", "Staff", "Read workforce availability"),
            ("staff.availability.write", "Staff", "Update workforce availability"),
            ("beds.read", "BedResource", "Read bed occupancy and categories"),
            ("beds.write", "BedResource", "Update bed statuses"),
            ("equipment.read", "BedResource", "Read equipment inventory"),
            ("equipment.write", "BedResource", "Update equipment readiness"),
            ("demand.ingest", "Demand", "Ingest validated demand batches"),
            ("demand.read", "Demand", "Read aggregated historical demand"),
            ("forecasts.run", "Forecasting", "Trigger AI forecast runs"),
            ("forecasts.read", "Forecasting", "Read forecast outputs and accuracy"),
            ("capacity.read", "CapacityPlanning", "Read capacity gaps"),
            ("alerts.read", "Alerting", "Read shortage and surge alerts"),
            ("recommendations.read", "Recommendation", "Read capacity recommendations"),
            ("recommendations.decide", "Recommendation", "Approve or reject recommendations"),
            ("whatif.run", "Recommendation", "Evaluate operational what-if scenarios"),
            ("coordination.discover", "HospitalCoordination", "Discover nearby hospitals"),
            ("coordination.match", "HospitalCoordination", "Run capability and bed matching"),
            ("referrals.read", "ReferralTransfer", "Read participant referrals"),
            ("referrals.create", "ReferralTransfer", "Create inter-hospital referrals"),
            ("referrals.respond", "ReferralTransfer", "Accept or reject incoming referrals"),
            ("referrals.cancel", "ReferralTransfer", "Cancel source referrals"),
            ("transfers.manage", "ReferralTransfer", "Initiate, depart, or cancel transfers"),
            ("ambulance.dispatch", "Ambulance", "Coordinate ambulance dispatches"),
            ("ambulance.telemetry", "Ambulance", "Submit duty-scoped GPS telemetry"),
            ("ambulance.handover", "Ambulance", "Submit pre-arrival and handover records"),
            ("encounters.emergency", "PatientEncounter", "Register emergency intake cases"),
            ("regional.analytics", "RegionalIntelligence", "Read de-identified regional analytics"),
            ("integrations.manage", "Integration", "Manage HIS integrations and webhooks"),
            ("audit.read", "AuditGovernance", "Query tamper-evident audit logs")
        };

        var existingPermCodes = await dbContext.Permissions.Select(p => p.Code).ToHashSetAsync(ct);
        var permByCode = await dbContext.Permissions.ToDictionaryAsync(p => p.Code, ct);

        foreach (var (idx, (code, mod, desc)) in permsSpec.Index())
        {
            if (!existingPermCodes.Contains(code))
            {
                var perm = new Permission
                {
                    Id = Guid.Parse($"01940000-0000-7000-8200-{(idx + 1):D12}"),
                    Code = code,
                    Module = mod,
                    Description = desc
                };
                dbContext.Permissions.Add(perm);
                permByCode[code] = perm;
            }
        }

        await dbContext.SaveChangesAsync(ct);

        var existingRp = await dbContext.RolePermissions
            .Select(x => new { x.RoleId, x.PermissionId })
            .ToHashSetAsync(ct);

        void Bind(string roleCode, params string[] permCodes)
        {
            var rId = roleByCode[roleCode].Id;
            foreach (var pc in permCodes)
            {
                var pId = permByCode[pc].Id;
                if (!existingRp.Contains(new { RoleId = rId, PermissionId = pId }))
                {
                    dbContext.RolePermissions.Add(new RolePermission { RoleId = rId, PermissionId = pId });
                    existingRp.Add(new { RoleId = rId, PermissionId = pId });
                }
            }
        }

        Bind("SUPER_ADMIN", "iam.users.read", "iam.roles.assign", "hospitals.read", "hospitals.create", "hospitals.update", "departments.read", "departments.manage", "regional.analytics", "integrations.manage", "audit.read");
        Bind("REGIONAL_AUTHORITY", "hospitals.read", "departments.read", "regional.analytics");
        Bind("HOSPITAL_ADMIN", "iam.users.read", "iam.roles.assign", "hospitals.read", "hospitals.update", "departments.read", "departments.manage", "readiness.update", "staff.read", "staff.availability.write", "beds.read", "beds.write", "equipment.read", "equipment.write", "demand.ingest", "demand.read", "forecasts.run", "forecasts.read", "capacity.read", "alerts.read", "recommendations.read", "recommendations.decide", "whatif.run", "referrals.read", "integrations.manage", "audit.read");
        Bind("HOSPITAL_COORDINATOR", "hospitals.read", "departments.read", "readiness.update", "staff.read", "beds.read", "beds.write", "equipment.read", "forecasts.read", "capacity.read", "alerts.read", "recommendations.read", "whatif.run", "coordination.discover", "coordination.match", "referrals.read", "referrals.create", "referrals.respond", "referrals.cancel", "transfers.manage", "ambulance.dispatch", "ambulance.handover", "encounters.emergency");
        Bind("PMO", "hospitals.read", "departments.read", "readiness.update", "staff.read", "staff.availability.write", "beds.read", "equipment.read", "demand.read", "forecasts.run", "forecasts.read", "capacity.read", "alerts.read", "recommendations.read", "recommendations.decide", "whatif.run", "coordination.discover", "coordination.match", "referrals.read", "referrals.create", "referrals.respond", "referrals.cancel", "transfers.manage", "encounters.emergency", "audit.read");
        Bind("DEPARTMENT_HEAD", "hospitals.read", "departments.read", "departments.manage", "readiness.update", "staff.read", "staff.availability.write", "beds.read", "beds.write", "equipment.read", "equipment.write", "demand.read", "forecasts.read", "capacity.read", "alerts.read", "recommendations.read");
        Bind("DATA_ANALYST", "hospitals.read", "departments.read", "staff.read", "beds.read", "demand.ingest", "demand.read", "forecasts.run", "forecasts.read", "capacity.read", "alerts.read", "recommendations.read", "whatif.run", "regional.analytics");
        Bind("DOCTOR_NURSE", "hospitals.read", "departments.read", "staff.read", "staff.availability.write", "beds.read", "beds.write", "equipment.read", "equipment.write", "alerts.read", "referrals.read", "ambulance.handover", "encounters.emergency");
        Bind("AMBULANCE_TEAM", "hospitals.read", "departments.read", "coordination.discover", "transfers.manage", "ambulance.dispatch", "ambulance.telemetry", "ambulance.handover", "encounters.emergency");
        Bind("DISPATCHER", "hospitals.read", "departments.read", "beds.read", "coordination.discover", "coordination.match", "transfers.manage", "ambulance.dispatch", "ambulance.handover");
        Bind("COMMAND_CENTRE_OPERATOR", "hospitals.read", "departments.read", "staff.read", "beds.read", "equipment.read", "forecasts.read", "capacity.read", "alerts.read", "referrals.read");
        Bind("SYSTEM_ADMIN", "iam.users.read", "iam.roles.assign", "hospitals.read", "hospitals.create", "hospitals.update", "departments.read", "departments.manage", "demand.ingest", "integrations.manage", "audit.read");

        // Regions
        if (!await dbContext.Regions.AnyAsync(r => r.Id == RegionSouthId, ct))
            dbContext.Regions.Add(new Region { Id = RegionSouthId, RegionCode = "SYN-SOUTH", Name = "Synthetic South Health District" });
        if (!await dbContext.Regions.AnyAsync(r => r.Id == RegionNorthId, ct))
            dbContext.Regions.Add(new Region { Id = RegionNorthId, RegionCode = "SYN-NORTH", Name = "Synthetic North Health District" });

        // Bed categories
        var bedCats = new (Guid Id, string Code, string Name)[]
        {
            (Guid.Parse("01940000-0000-7000-8300-000000000001"), "ICU", "Intensive Care Unit Bed"),
            (Guid.Parse("01940000-0000-7000-8300-000000000002"), "GENERAL", "General Ward Bed"),
            (Guid.Parse("01940000-0000-7000-8300-000000000003"), "ISOLATION", "Isolation Ward Bed")
        };
        foreach (var (id, code, name) in bedCats)
        {
            if (!await dbContext.BedCategories.AnyAsync(x => x.Code == code, ct))
                dbContext.BedCategories.Add(new BedCategory { Id = id, Code = code, DisplayName = name });
        }

        // Ailment & Symptom categories
        var ailments = new (Guid Id, string Code, string Name, string Type)[]
        {
            (Guid.Parse("01940000-0000-7000-8400-000000000001"), "RESP-URI", "Synthetic Acute Respiratory Infection", "Disease"),
            (Guid.Parse("01940000-0000-7000-8400-000000000002"), "VEC-FEVER", "Synthetic Seasonal Vector Fever", "Disease"),
            (Guid.Parse("01940000-0000-7000-8400-000000000003"), "CARD-ACS", "Synthetic Acute Cardiac Syndrome", "Disease"),
            (Guid.Parse("01940000-0000-7000-8400-000000000004"), "SYM-DYSPNEA", "Acute Shortness of Breath", "Symptom"),
            (Guid.Parse("01940000-0000-7000-8400-000000000005"), "SYM-FEVER", "High-Grade Pyrexia", "Symptom")
        };
        foreach (var (id, code, name, type) in ailments)
        {
            if (!await dbContext.AilmentCategories.AnyAsync(x => x.Code == code, ct))
                dbContext.AilmentCategories.Add(new AilmentCategory { Id = id, Code = code, Name = name, CategoryType = type });
        }

        await dbContext.SaveChangesAsync(ct);
    }

    private async Task SeedSyntheticUsersAndOrgsAsync(CancellationToken ct)
    {
        if (!await dbContext.Users.AnyAsync(u => u.Id == SystemAdminUserId, ct))
        {
            dbContext.Users.Add(new User
            {
                Id = SystemAdminUserId,
                OidcSubject = "synthetic-admin-sub-001",
                Email = "synthetic.admin@careflow.local",
                FullName = "Synthetic Platform Administrator",
                IsActive = true
            });
        }

        if (!await dbContext.Organisations.AnyAsync(o => o.Id == OrgAlphaId, ct))
            dbContext.Organisations.Add(new Organisation { Id = OrgAlphaId, Name = "CareFlow Synthetic Health Network A", RegistrationCode = "SYN-ORG-01", OrgType = "SyntheticTrust" });

        if (!await dbContext.Organisations.AnyAsync(o => o.Id == OrgBetaId, ct))
            dbContext.Organisations.Add(new Organisation { Id = OrgBetaId, Name = "CareFlow Synthetic Health Network B", RegistrationCode = "SYN-ORG-02", OrgType = "SyntheticTrust" });

        await dbContext.SaveChangesAsync(ct);
    }

    private async Task SeedSyntheticHospitalsAndResourcesAsync(CancellationToken ct)
    {
        var hospitals = new (Guid Id, Guid OrgId, Guid RegionId, string Code, string Name, decimal Lat, decimal Lng)[]
        {
            (HospitalAId, OrgAlphaId, RegionSouthId, "SYN-HOSP-A", "Synthetic General Hospital A", 17.385044m, 78.486671m),
            (HospitalBId, OrgAlphaId, RegionSouthId, "SYN-HOSP-B", "Synthetic Trauma Centre B", 17.423880m, 78.448210m),
            (HospitalCId, OrgBetaId, RegionNorthId, "SYN-HOSP-C", "Synthetic District Hospital C", 17.494793m, 78.399644m)
        };

        var icuCatId = Guid.Parse("01940000-0000-7000-8300-000000000001");
        var genCatId = Guid.Parse("01940000-0000-7000-8300-000000000002");
        var now = DateTimeOffset.UtcNow;

        foreach (var (idx, (hId, oId, rId, code, name, lat, lng)) in hospitals.Index())
        {
            if (!await dbContext.Hospitals.AnyAsync(h => h.Id == hId, ct))
            {
                dbContext.Hospitals.Add(new Hospital
                {
                    Id = hId,
                    OrganisationId = oId,
                    RegionId = rId,
                    FacilityCode = code,
                    Name = name,
                    Lat = lat,
                    Lng = lng,
                    AddressJson = "{\"city\":\"Synthetic City\",\"synthetic\":true}",
                    IsVerified = true
                });
            }

            var deptEdId = Guid.Parse($"01940000-0000-7000-85{(idx + 1):D2}-000000000001");
            var deptMedId = Guid.Parse($"01940000-0000-7000-85{(idx + 1):D2}-000000000002");
            if (!await dbContext.Departments.AnyAsync(d => d.Id == deptEdId, ct))
            {
                dbContext.Departments.Add(new Department { Id = deptEdId, HospitalId = hId, DeptCode = "ED", Name = "Emergency Department", Category = "Emergency" });
                dbContext.Departments.Add(new Department { Id = deptMedId, HospitalId = hId, DeptCode = "MED", Name = "General Medicine", Category = "Medicine" });
                dbContext.HospitalServices.Add(new HospitalService
                {
                    Id = UuidV7.New(),
                    HospitalId = hId,
                    DepartmentId = deptEdId,
                    ServiceCode = "TRAUMA-L1",
                    CapabilityLevel = "Level-1",
                    AvailabilityState = "Available",
                    VerifiedAtUtc = now
                });
            }

            if (!await dbContext.ReadinessSnapshots.AnyAsync(rs => rs.HospitalId == hId, ct))
            {
                dbContext.ReadinessSnapshots.Add(new ReadinessSnapshot
                {
                    Id = UuidV7.New(),
                    HospitalId = hId,
                    UpdatedByUserId = SystemAdminUserId,
                    ReadinessState = "Available",
                    AvailableBeds = 18,
                    CapturedAtUtc = now,
                    ExpiresAtUtc = now.AddMinutes(60)
                });
            }

            if (!await dbContext.StaffMembers.AnyAsync(s => s.HospitalId == hId, ct))
            {
                var docId = UuidV7.New();
                dbContext.StaffMembers.Add(new StaffMember
                {
                    Id = docId,
                    HospitalId = hId,
                    DepartmentId = deptEdId,
                    StaffCode = $"SYN-DOC-{idx + 1:D3}",
                    RoleType = "Doctor",
                    Specialty = "Emergency Medicine",
                    IsActive = true
                });
                dbContext.StaffSchedules.Add(new StaffSchedule
                {
                    Id = UuidV7.New(),
                    HospitalId = hId,
                    DepartmentId = deptEdId,
                    StaffMemberId = docId,
                    ShiftStartUtc = now.Date,
                    ShiftEndUtc = now.Date.AddHours(12),
                    ShiftRole = "Attending"
                });
                dbContext.StaffAvailabilityLogs.Add(new StaffAvailabilityLog
                {
                    Id = UuidV7.New(),
                    HospitalId = hId,
                    StaffMemberId = docId,
                    AvailabilityState = "OnDuty",
                    ActivePatientLoad = 3,
                    RecordedAtUtc = now
                });
            }

            if (!await dbContext.Beds.AnyAsync(b => b.HospitalId == hId, ct))
            {
                for (int bIdx = 1; bIdx <= 5; bIdx++)
                {
                    dbContext.Beds.Add(new Bed
                    {
                        Id = UuidV7.New(),
                        HospitalId = hId,
                        DepartmentId = bIdx <= 2 ? deptEdId : deptMedId,
                        BedCategoryId = bIdx <= 2 ? icuCatId : genCatId,
                        BedLabel = $"{code}-B{bIdx:D2}",
                        Status = "Available",
                        UpdatedAtUtc = now
                    });
                }
                dbContext.EquipmentItems.Add(new EquipmentItem
                {
                    Id = UuidV7.New(),
                    HospitalId = hId,
                    DepartmentId = deptEdId,
                    EquipmentType = "Ventilator",
                    AssetTag = $"{code}-VENT-01",
                    ReadinessState = "Operational",
                    LastVerifiedUtc = now
                });
            }

            if (!await dbContext.Patients.AnyAsync(p => p.HospitalId == hId, ct))
            {
                var patientId = UuidV7.New();
                var mrnHash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes($"SYNTHETIC:{code}:P001")));
                dbContext.Patients.Add(new Patient
                {
                    Id = patientId,
                    HospitalId = hId,
                    MrnHash = mrnHash,
                    FullNameEnc = "SYNTHETIC_ENC_PATIENT_001",
                    EncKeyVersion = "DEV-SYNTHETIC-V1",
                    DobYear = 1988,
                    Sex = "F",
                    IsSynthetic = true
                });
                dbContext.Encounters.Add(new Encounter
                {
                    Id = UuidV7.New(),
                    HospitalId = hId,
                    DepartmentId = deptEdId,
                    PatientId = patientId,
                    EncounterType = "OPD",
                    ArrivedAtUtc = now.AddHours(-2)
                });
            }
        }

        await dbContext.SaveChangesAsync(ct);

        if (!await dbContext.AuditLogs.AnyAsync(a => a.Action == "SYNTHETIC_SEED_APPLIED", ct))
        {
            await auditService.AppendAuditLogAsync(new AuditEntryRequest(
                HospitalId: null,
                ActorType: "SystemJob",
                ActorUserId: null,
                ActorLabel: "SyntheticDataSeeder",
                Action: "SYNTHETIC_SEED_APPLIED",
                EntityType: "PlatformSeed",
                EntityId: null,
                Metadata: new { hospitalsSeeded = 3, syntheticOnly = true }), ct);
        }
    }

    private async Task SeedSyntheticDemand24MonthsAsync(CancellationToken ct)
    {
        if (await dbContext.DemandRecords.AnyAsync(d => d.SourceType == "Synthetic", ct))
            return;

        var startDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddMonths(-24));
        var endDate = DateOnly.FromDateTime(DateTime.UtcNow.Date);
        var hospitalIds = new[] { HospitalAId, HospitalBId, HospitalCId };
        var ailmentId = Guid.Parse("01940000-0000-7000-8400-000000000001");

        var batch = new List<DemandRecord>(2300);
        for (var hIdx = 0; hIdx < hospitalIds.Length; hIdx++)
        {
            var hId = hospitalIds[hIdx];
            var baseLoad = 60 + (hIdx * 20);
            for (var day = startDate; day < endDate; day = day.AddDays(1))
            {
                var dayOfYear = day.DayOfYear;
                var seasonal = (int)Math.Round(15 * Math.Sin(2 * Math.PI * dayOfYear / 365.0));
                var weekdayFactor = day.DayOfWeek is DayOfWeek.Sunday ? -15 : 5;
                var visits = Math.Max(10, baseLoad + seasonal + weekdayFactor);
                var admissions = Math.Max(2, visits / 6);

                batch.Add(new DemandRecord
                {
                    Id = UuidV7.New(),
                    HospitalId = hId,
                    DepartmentId = null, // Deliberately exercises NULLS NOT DISTINCT uniqueness
                    AilmentCategoryId = ailmentId,
                    BucketDate = day,
                    EncounterChannel = "OPD",
                    VisitCount = visits,
                    AdmissionCount = admissions,
                    SourceType = "Synthetic",
                    IsVerifiedError = false
                });
            }
        }

        dbContext.DemandRecords.AddRange(batch);
        await dbContext.SaveChangesAsync(ct);
    }
}
