using CareFlow.Domain.Ai;
using CareFlow.Domain.ClinicalOps;
using CareFlow.Domain.Coordination;
using CareFlow.Domain.Demand;
using CareFlow.Domain.Emergency;
using CareFlow.Domain.Governance;
using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using CareFlow.Domain.Regional;
using CareFlow.Domain.Resources;
using CareFlow.Domain.Workforce;
using Microsoft.EntityFrameworkCore;

namespace CareFlow.Infrastructure.Persistence;

public sealed class CareFlowDbContext(DbContextOptions<CareFlowDbContext> options) : DbContext(options)
{
    // iam (5)
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRoleAssignment> UserRoleAssignments => Set<UserRoleAssignment>();

    // org (5)
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<Hospital> Hospitals => Set<Hospital>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<HospitalService> HospitalServices => Set<HospitalService>();
    public DbSet<ReadinessSnapshot> ReadinessSnapshots => Set<ReadinessSnapshot>();

    // workforce (3)
    public DbSet<StaffMember> StaffMembers => Set<StaffMember>();
    public DbSet<StaffSchedule> StaffSchedules => Set<StaffSchedule>();
    public DbSet<StaffAvailabilityLog> StaffAvailabilityLogs => Set<StaffAvailabilityLog>();

    // clinical_ops (2)
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Encounter> Encounters => Set<Encounter>();

    // resources (4)
    public DbSet<BedCategory> BedCategories => Set<BedCategory>();
    public DbSet<Bed> Beds => Set<Bed>();
    public DbSet<BedOccupancyLog> BedOccupancyLogs => Set<BedOccupancyLog>();
    public DbSet<EquipmentItem> EquipmentItems => Set<EquipmentItem>();

    // demand (3)
    public DbSet<AilmentCategory> AilmentCategories => Set<AilmentCategory>();
    public DbSet<DemandRecord> DemandRecords => Set<DemandRecord>();
    public DbSet<CapacityGap> CapacityGaps => Set<CapacityGap>();

    // ai (7)
    public DbSet<ModelVersion> ModelVersions => Set<ModelVersion>();
    public DbSet<ForecastRun> ForecastRuns => Set<ForecastRun>();
    public DbSet<ForecastResult> ForecastResults => Set<ForecastResult>();
    public DbSet<ShortageAlert> ShortageAlerts => Set<ShortageAlert>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
    public DbSet<AdminDecision> AdminDecisions => Set<AdminDecision>();
    public DbSet<WhatIfScenario> WhatIfScenarios => Set<WhatIfScenario>();

    // coordination (2)
    public DbSet<ReferralRequest> ReferralRequests => Set<ReferralRequest>();
    public DbSet<TransferRecord> TransferRecords => Set<TransferRecord>();

    // emergency (4)
    public DbSet<Ambulance> Ambulances => Set<Ambulance>();
    public DbSet<AmbulanceGpsLog> AmbulanceGpsLogs => Set<AmbulanceGpsLog>();
    public DbSet<DispatchRecord> DispatchRecords => Set<DispatchRecord>();
    public DbSet<HandoverRecord> HandoverRecords => Set<HandoverRecord>();

    // regional (2)
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<RegionalSnapshot> RegionalSnapshots => Set<RegionalSnapshot>();

    // governance (4)
    public DbSet<IntegrationConfig> IntegrationConfigs => Set<IntegrationConfig>();
    public DbSet<SyncJob> SyncJobs => Set<SyncJob>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ConsentRecord> ConsentRecords => Set<ConsentRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("iam");
        modelBuilder.HasPostgresExtension("pgcrypto");
        modelBuilder.HasPostgresExtension("pg_trgm");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CareFlowDbContext).Assembly);
    }
}
