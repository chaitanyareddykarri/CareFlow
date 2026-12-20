using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using CareFlow.Domain.Regional;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class OrganisationConfiguration : IEntityTypeConfiguration<Organisation>
{
    public void Configure(EntityTypeBuilder<Organisation> b)
    {
        b.ToTable("organisations", "org");
        b.HasKey(x => x.Id).HasName("pk_organisations");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        b.Property(x => x.RegistrationCode).HasColumnName("registration_code").HasMaxLength(64).IsRequired();
        b.Property(x => x.OrgType).HasColumnName("org_type").HasMaxLength(40);
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasIndex(x => x.RegistrationCode).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_organisations_reg_code_active");
    }
}

public sealed class HospitalConfiguration : IEntityTypeConfiguration<Hospital>
{
    public void Configure(EntityTypeBuilder<Hospital> b)
    {
        b.ToTable("hospitals", "org", t =>
            t.HasCheckConstraint("ck_hospitals_coords", "(lat IS NULL OR lat BETWEEN -90 AND 90) AND (lng IS NULL OR lng BETWEEN -180 AND 180)"));
        b.HasKey(x => x.Id).HasName("pk_hospitals");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.OrganisationId).HasColumnName("organisation_id");
        b.Property(x => x.RegionId).HasColumnName("region_id").IsRequired();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        b.Property(x => x.FacilityCode).HasColumnName("facility_code").HasMaxLength(64).IsRequired();
        b.Property(x => x.Lat).HasColumnName("lat").HasPrecision(9, 6);
        b.Property(x => x.Lng).HasColumnName("lng").HasPrecision(9, 6);
        b.Property(x => x.AddressJson).HasColumnName("address").HasColumnType("jsonb");
        b.Property(x => x.IsVerified).HasColumnName("is_verified").HasDefaultValue(false).IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasOne<Organisation>().WithMany().HasForeignKey(x => x.OrganisationId)
            .HasConstraintName("fk_hospitals_organisation").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Region>().WithMany().HasForeignKey(x => x.RegionId)
            .HasConstraintName("fk_hospitals_region").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.FacilityCode).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_hospitals_facility_code_active");
        b.HasIndex(x => x.RegionId).HasDatabaseName("ix_hospitals_region");
        b.HasIndex(x => new { x.Lat, x.Lng }).HasDatabaseName("ix_hospitals_coords");
    }
}

public sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> b)
    {
        b.ToTable("departments", "org");
        b.HasKey(x => x.Id).HasName("pk_departments");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
        b.Property(x => x.DeptCode).HasColumnName("dept_code").HasMaxLength(32).IsRequired();
        b.Property(x => x.Category).HasColumnName("category").HasMaxLength(48).IsRequired();
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_departments_hospital").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.DeptCode }).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_departments_hospital_code_active");
    }
}

public sealed class HospitalServiceConfiguration : IEntityTypeConfiguration<HospitalService>
{
    public void Configure(EntityTypeBuilder<HospitalService> b)
    {
        b.ToTable("hospital_services", "org", t =>
            t.HasCheckConstraint("ck_hospital_services_availability", "availability_state IN ('Available', 'Limited', 'Unavailable')"));
        b.HasKey(x => x.Id).HasName("pk_hospital_services");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id").IsRequired();
        b.Property(x => x.ServiceCode).HasColumnName("service_code").HasMaxLength(48).IsRequired();
        b.Property(x => x.CapabilityLevel).HasColumnName("capability_level").HasMaxLength(32);
        b.Property(x => x.AvailabilityState).HasColumnName("availability_state").HasMaxLength(24).IsRequired();
        b.Property(x => x.VerifiedAtUtc).HasColumnName("verified_at_utc");
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_hospital_services_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_hospital_services_department").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.AvailabilityState }).HasDatabaseName("ix_hospital_services_hosp_state");
        b.HasIndex(x => new { x.HospitalId, x.DepartmentId, x.ServiceCode }).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_hosp_services_dept_code_active");
    }
}

public sealed class ReadinessSnapshotConfiguration : IEntityTypeConfiguration<ReadinessSnapshot>
{
    public void Configure(EntityTypeBuilder<ReadinessSnapshot> b)
    {
        b.ToTable("readiness_snapshots", "org", t =>
        {
            t.HasCheckConstraint("ck_readiness_state", "readiness_state IN ('Available', 'Constrained', 'Unavailable', 'Stale', 'Unverified')");
            t.HasCheckConstraint("ck_readiness_available_beds_nonneg", "available_beds IS NULL OR available_beds >= 0");
            t.HasCheckConstraint("ck_readiness_expiry_after_capture", "expires_at_utc > captured_at_utc");
        });
        b.HasKey(x => x.Id).HasName("pk_readiness_snapshots");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.UpdatedByUserId).HasColumnName("updated_by_user_id").IsRequired();
        b.Property(x => x.ReadinessState).HasColumnName("readiness_state").HasMaxLength(24).IsRequired();
        b.Property(x => x.AvailableBeds).HasColumnName("available_beds");
        b.Property(x => x.ConstrainedReason).HasColumnName("constrained_reason");
        b.Property(x => x.CapturedAtUtc).HasColumnName("captured_at_utc").IsRequired();
        b.Property(x => x.ExpiresAtUtc).HasColumnName("expires_at_utc").IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_readiness_snapshots_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.UpdatedByUserId)
            .HasConstraintName("fk_readiness_snapshots_updated_by").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.CapturedAtUtc }).IsDescending(false, true).HasDatabaseName("ix_readiness_snapshots_hosp_captured_desc");
    }
}
