using CareFlow.Domain.ClinicalOps;
using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using CareFlow.Domain.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class BedCategoryConfiguration : IEntityTypeConfiguration<BedCategory>
{
    public void Configure(EntityTypeBuilder<BedCategory> b)
    {
        b.ToTable("bed_categories", "resources");
        b.HasKey(x => x.Id).HasName("pk_bed_categories");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.Code).HasColumnName("code").HasMaxLength(32).IsRequired();
        b.Property(x => x.DisplayName).HasColumnName("display_name").HasMaxLength(80).IsRequired();
        b.HasIndex(x => x.Code).IsUnique().HasDatabaseName("uq_bed_categories_code");
    }
}

public sealed class BedConfiguration : IEntityTypeConfiguration<Bed>
{
    public void Configure(EntityTypeBuilder<Bed> b)
    {
        b.ToTable("beds", "resources", t =>
            t.HasCheckConstraint("ck_beds_status", "status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')"));
        b.HasKey(x => x.Id).HasName("pk_beds");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id").IsRequired();
        b.Property(x => x.BedCategoryId).HasColumnName("bed_category_id").IsRequired();
        b.Property(x => x.BedLabel).HasColumnName("bed_label").HasMaxLength(48).IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasMaxLength(24).IsRequired();
        b.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc").IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasAlternateKey(x => new { x.HospitalId, x.Id }).HasName("uq_beds_hospital_id");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_beds_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_beds_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<BedCategory>().WithMany().HasForeignKey(x => x.BedCategoryId)
            .HasConstraintName("fk_beds_category").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.BedLabel }).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_beds_hospital_label_active");
    }
}

public sealed class BedOccupancyLogConfiguration : IEntityTypeConfiguration<BedOccupancyLog>
{
    public void Configure(EntityTypeBuilder<BedOccupancyLog> b)
    {
        b.ToTable("bed_occupancy_logs", "resources", t =>
        {
            t.HasCheckConstraint("ck_bed_occ_logs_prev_status", "previous_status IS NULL OR previous_status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')");
            t.HasCheckConstraint("ck_bed_occ_logs_new_status", "new_status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')");
            t.HasCheckConstraint("ck_bed_occ_logs_actor_type", "actor_type IN ('User', 'System')");
            t.HasCheckConstraint("ck_bed_occ_logs_actor_required", "actor_type <> 'User' OR changed_by IS NOT NULL");
        });
        b.HasKey(x => x.Id).HasName("pk_bed_occupancy_logs");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.BedId).HasColumnName("bed_id").IsRequired();
        b.Property(x => x.EncounterId).HasColumnName("encounter_id");
        b.Property(x => x.PreviousStatus).HasColumnName("previous_status").HasMaxLength(24);
        b.Property(x => x.NewStatus).HasColumnName("new_status").HasMaxLength(24).IsRequired();
        b.Property(x => x.ActorType).HasColumnName("actor_type").HasMaxLength(16).HasDefaultValue("User").IsRequired();
        b.Property(x => x.ChangedAtUtc).HasColumnName("changed_at_utc").IsRequired();
        b.Property(x => x.ChangedBy).HasColumnName("changed_by");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_bed_occ_logs_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Bed>().WithMany().HasForeignKey(x => x.BedId)
            .HasConstraintName("fk_bed_occ_logs_bed").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Encounter>().WithMany().HasForeignKey(x => x.EncounterId)
            .HasConstraintName("fk_bed_occ_logs_encounter").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.ChangedBy)
            .HasConstraintName("fk_bed_occ_logs_changed_by").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.ChangedAtUtc }).IsDescending(false, true).HasDatabaseName("ix_bed_occ_logs_hosp_changed_desc");
    }
}

public sealed class EquipmentItemConfiguration : IEntityTypeConfiguration<EquipmentItem>
{
    public void Configure(EntityTypeBuilder<EquipmentItem> b)
    {
        b.ToTable("equipment_items", "resources", t =>
            t.HasCheckConstraint("ck_equipment_items_readiness_state", "readiness_state IN ('Operational', 'Degraded', 'OutOfService', 'Maintenance')"));
        b.HasKey(x => x.Id).HasName("pk_equipment_items");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id").IsRequired();
        b.Property(x => x.EquipmentType).HasColumnName("equipment_type").HasMaxLength(64).IsRequired();
        b.Property(x => x.AssetTag).HasColumnName("asset_tag").HasMaxLength(64).IsRequired();
        b.Property(x => x.ReadinessState).HasColumnName("readiness_state").HasMaxLength(24).IsRequired();
        b.Property(x => x.LastVerifiedUtc).HasColumnName("last_verified_utc").IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_equipment_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_equipment_department").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.AssetTag }).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_equipment_hospital_asset_active");
    }
}
