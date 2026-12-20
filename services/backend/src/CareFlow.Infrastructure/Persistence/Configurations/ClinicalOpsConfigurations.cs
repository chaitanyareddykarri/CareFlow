using CareFlow.Domain.ClinicalOps;
using CareFlow.Domain.Demand;
using CareFlow.Domain.Org;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> b)
    {
        b.ToTable("patients", "clinical_ops");
        b.HasKey(x => x.Id).HasName("pk_patients");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.MrnHash).HasColumnName("mrn_hash").HasMaxLength(128).IsRequired();
        b.Property(x => x.FullNameEnc).HasColumnName("full_name_enc").IsRequired();
        b.Property(x => x.PatientDekWrapped).HasColumnName("patient_dek_wrapped");
        b.Property(x => x.EncKeyVersion).HasColumnName("enc_key_version").HasMaxLength(32).IsRequired();
        b.Property(x => x.DobYear).HasColumnName("dob_year");
        b.Property(x => x.Sex).HasColumnName("sex").HasMaxLength(16);
        b.Property(x => x.IsSynthetic).HasColumnName("is_synthetic").HasDefaultValue(true).IsRequired();
        b.Property(x => x.IsAnonymized).HasColumnName("is_anonymized").HasDefaultValue(false).IsRequired();
        b.Property(x => x.AnonymizedAtUtc).HasColumnName("anonymized_at_utc");
        b.Property(x => x.LegalHoldUntilUtc).HasColumnName("legal_hold_until_utc");
        b.Property(x => x.LegalHoldReason).HasColumnName("legal_hold_reason").HasMaxLength(128);
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_patients_hospital").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.MrnHash }).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_patients_hospital_mrn_active");
    }
}

public sealed class EncounterConfiguration : IEntityTypeConfiguration<Encounter>
{
    public void Configure(EntityTypeBuilder<Encounter> b)
    {
        b.ToTable("encounters", "clinical_ops", t =>
        {
            t.HasCheckConstraint("ck_encounters_type", "encounter_type IN ('OPD', 'Inpatient', 'Emergency')");
            t.HasCheckConstraint("ck_encounters_inpatient_admitted", "encounter_type <> 'Inpatient' OR admitted_at_utc IS NOT NULL");
            t.HasCheckConstraint("ck_encounters_admitted_after_arrived", "admitted_at_utc IS NULL OR admitted_at_utc >= arrived_at_utc");
            t.HasCheckConstraint("ck_encounters_discharged_after", "discharged_at_utc IS NULL OR discharged_at_utc >= COALESCE(admitted_at_utc, arrived_at_utc)");
            t.HasCheckConstraint("ck_encounters_triage_level", "triage_level IS NULL OR triage_level IN ('Resuscitation', 'Emergency', 'Urgent', 'SemiUrgent', 'NonUrgent')");
        });
        b.HasKey(x => x.Id).HasName("pk_encounters");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id").IsRequired();
        b.Property(x => x.PatientId).HasColumnName("patient_id").IsRequired();
        b.Property(x => x.AilmentCategoryId).HasColumnName("ailment_category_id");
        b.Property(x => x.EncounterType).HasColumnName("encounter_type").HasMaxLength(24).IsRequired();
        b.Property(x => x.TriageLevel).HasColumnName("triage_level").HasMaxLength(16);
        b.Property(x => x.ArrivedAtUtc).HasColumnName("arrived_at_utc").IsRequired();
        b.Property(x => x.AdmittedAtUtc).HasColumnName("admitted_at_utc");
        b.Property(x => x.DischargedAtUtc).HasColumnName("discharged_at_utc");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_encounters_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_encounters_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId)
            .HasConstraintName("fk_encounters_patient").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<AilmentCategory>().WithMany().HasForeignKey(x => x.AilmentCategoryId)
            .HasConstraintName("fk_encounters_ailment").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.ArrivedAtUtc }).IsDescending(false, true).HasDatabaseName("ix_encounters_hosp_arrived_desc");
    }
}
