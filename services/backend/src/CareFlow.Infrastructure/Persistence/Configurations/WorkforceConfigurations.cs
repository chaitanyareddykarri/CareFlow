using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using CareFlow.Domain.Workforce;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class StaffMemberConfiguration : IEntityTypeConfiguration<StaffMember>
{
    public void Configure(EntityTypeBuilder<StaffMember> b)
    {
        b.ToTable("staff_members", "workforce");
        b.HasKey(x => x.Id).HasName("pk_staff_members");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id").IsRequired();
        b.Property(x => x.UserId).HasColumnName("user_id");
        b.Property(x => x.StaffCode).HasColumnName("staff_code").HasMaxLength(48).IsRequired();
        b.Property(x => x.RoleType).HasColumnName("role_type").HasMaxLength(32).IsRequired();
        b.Property(x => x.Specialty).HasColumnName("specialty").HasMaxLength(80);
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true).IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_staff_members_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_staff_members_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.UserId)
            .HasConstraintName("fk_staff_members_user").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.StaffCode }).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_staff_members_hospital_code_active");
        b.HasIndex(x => new { x.HospitalId, x.UserId }).IsUnique().HasFilter("user_id IS NOT NULL AND is_deleted = false").HasDatabaseName("uq_staff_members_hospital_user_active");
    }
}

public sealed class StaffScheduleConfiguration : IEntityTypeConfiguration<StaffSchedule>
{
    public void Configure(EntityTypeBuilder<StaffSchedule> b)
    {
        b.ToTable("staff_schedules", "workforce", t =>
            t.HasCheckConstraint("ck_staff_schedules_window", "shift_end_utc > shift_start_utc"));
        b.HasKey(x => x.Id).HasName("pk_staff_schedules");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id").IsRequired();
        b.Property(x => x.StaffMemberId).HasColumnName("staff_member_id").IsRequired();
        b.Property(x => x.ShiftStartUtc).HasColumnName("shift_start_utc").IsRequired();
        b.Property(x => x.ShiftEndUtc).HasColumnName("shift_end_utc").IsRequired();
        b.Property(x => x.ShiftRole).HasColumnName("shift_role").HasMaxLength(32);

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_staff_schedules_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_staff_schedules_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<StaffMember>().WithMany().HasForeignKey(x => x.StaffMemberId)
            .HasConstraintName("fk_staff_schedules_staff").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.ShiftStartUtc }).HasDatabaseName("ix_staff_schedules_hosp_start");
    }
}

public sealed class StaffAvailabilityLogConfiguration : IEntityTypeConfiguration<StaffAvailabilityLog>
{
    public void Configure(EntityTypeBuilder<StaffAvailabilityLog> b)
    {
        b.ToTable("staff_availability_logs", "workforce", t =>
        {
            t.HasCheckConstraint("ck_staff_avail_state", "availability_state IN ('OnDuty', 'Busy', 'OnBreak', 'OffDuty')");
            t.HasCheckConstraint("ck_staff_avail_load_nonneg", "active_patient_load IS NULL OR active_patient_load >= 0");
        });
        b.HasKey(x => x.Id).HasName("pk_staff_availability_logs");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.StaffMemberId).HasColumnName("staff_member_id").IsRequired();
        b.Property(x => x.AvailabilityState).HasColumnName("availability_state").HasMaxLength(24).IsRequired();
        b.Property(x => x.ActivePatientLoad).HasColumnName("active_patient_load");
        b.Property(x => x.RecordedAtUtc).HasColumnName("recorded_at_utc").IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_staff_avail_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<StaffMember>().WithMany().HasForeignKey(x => x.StaffMemberId)
            .HasConstraintName("fk_staff_avail_staff").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.StaffMemberId, x.RecordedAtUtc }).IsDescending(false, true).HasDatabaseName("ix_staff_avail_staff_recorded_desc");
    }
}
