using CareFlow.Domain.Ai;
using CareFlow.Domain.Demand;
using CareFlow.Domain.Org;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class AilmentCategoryConfiguration : IEntityTypeConfiguration<AilmentCategory>
{
    public void Configure(EntityTypeBuilder<AilmentCategory> b)
    {
        b.ToTable("ailment_categories", "demand", t =>
            t.HasCheckConstraint("ck_ailment_categories_type", "category_type IN ('Disease', 'Symptom')"));
        b.HasKey(x => x.Id).HasName("pk_ailment_categories");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Code).HasColumnName("code").HasMaxLength(48).IsRequired();
        b.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
        b.Property(x => x.CategoryType).HasColumnName("category_type").HasMaxLength(24).IsRequired();
        b.HasIndex(x => x.Code).IsUnique().HasDatabaseName("uq_ailment_categories_code");
    }
}

public sealed class DemandRecordConfiguration : IEntityTypeConfiguration<DemandRecord>
{
    public void Configure(EntityTypeBuilder<DemandRecord> b)
    {
        b.ToTable("demand_records", "demand", t =>
        {
            t.HasCheckConstraint("ck_demand_records_non_negative", "visit_count >= 0 AND admission_count >= 0");
            t.HasCheckConstraint("ck_demand_records_channel", "encounter_channel IN ('OPD', 'Inpatient', 'Emergency', 'Combined')");
            t.HasCheckConstraint("ck_demand_records_source_type", "source_type IN ('Manual', 'CSV', 'HIS_FHIR', 'HIS_HL7', 'Synthetic')");
        });
        b.HasKey(x => x.Id).HasName("pk_demand_records");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id");
        b.Property(x => x.AilmentCategoryId).HasColumnName("ailment_category_id");
        b.Property(x => x.BucketDate).HasColumnName("bucket_date").IsRequired();
        b.Property(x => x.EncounterChannel).HasColumnName("encounter_channel").HasMaxLength(24).IsRequired();
        b.Property(x => x.VisitCount).HasColumnName("visit_count").IsRequired();
        b.Property(x => x.AdmissionCount).HasColumnName("admission_count").IsRequired();
        b.Property(x => x.SourceType).HasColumnName("source_type").HasMaxLength(24).IsRequired();
        b.Property(x => x.IsVerifiedError).HasColumnName("is_verified_error").HasDefaultValue(false).IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_demand_records_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_demand_records_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<AilmentCategory>().WithMany().HasForeignKey(x => x.AilmentCategoryId)
            .HasConstraintName("fk_demand_records_ailment").OnDelete(DeleteBehavior.Restrict);

        // PostgreSQL 18 UNIQUE NULLS NOT DISTINCT preventing duplicate hospital-wide aggregate rows
        b.HasIndex(x => new { x.HospitalId, x.DepartmentId, x.AilmentCategoryId, x.BucketDate, x.EncounterChannel })
            .IsUnique().AreNullsDistinct(false).HasFilter("is_deleted = false").HasDatabaseName("uq_demand_records_bucket");
        b.HasIndex(x => new { x.HospitalId, x.BucketDate }).HasDatabaseName("ix_demand_records_hosp_date");
    }
}

public sealed class CapacityGapConfiguration : IEntityTypeConfiguration<CapacityGap>
{
    public void Configure(EntityTypeBuilder<CapacityGap> b)
    {
        b.ToTable("capacity_gaps", "demand");
        b.HasKey(x => x.Id).HasName("pk_capacity_gaps");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id");
        b.Property(x => x.ForecastRunId).HasColumnName("forecast_run_id").IsRequired();
        b.Property(x => x.TargetDate).HasColumnName("target_date").IsRequired();
        b.Property(x => x.ResourceType).HasColumnName("resource_type").HasMaxLength(24).IsRequired();
        b.Property(x => x.ProjectedDemand).HasColumnName("projected_demand").HasPrecision(10, 2).IsRequired();
        b.Property(x => x.AvailableCapacity).HasColumnName("available_capacity").HasPrecision(10, 2).IsRequired();
        b.Property(x => x.GapValue).HasColumnName("gap_value").HasPrecision(10, 2).IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_capacity_gaps_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_capacity_gaps_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ForecastRun>().WithMany().HasForeignKey(x => x.ForecastRunId)
            .HasConstraintName("fk_capacity_gaps_forecast_run").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.TargetDate }).HasDatabaseName("ix_capacity_gaps_hosp_date");
    }
}
