using CareFlow.Domain.ClinicalOps;
using CareFlow.Domain.Governance;
using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class IntegrationConfigConfiguration : IEntityTypeConfiguration<IntegrationConfig>
{
    public void Configure(EntityTypeBuilder<IntegrationConfig> b)
    {
        b.ToTable("integration_configs", "governance", t =>
            t.HasCheckConstraint("ck_integration_protocol", "protocol IN ('FHIR_R4', 'HL7_V2', 'REST', 'Webhook', 'DICOM')"));
        b.HasKey(x => x.Id).HasName("pk_integration_configs");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.Protocol).HasColumnName("protocol").HasMaxLength(24).IsRequired();
        b.Property(x => x.EndpointUrl).HasColumnName("endpoint_url").HasMaxLength(500).IsRequired();
        b.Property(x => x.AllowedCidrsJson).HasColumnName("allowed_cidrs").HasColumnType("jsonb");
        b.Property(x => x.SecretArn).HasColumnName("secret_arn").HasMaxLength(255);
        b.Property(x => x.IsEnabled).HasColumnName("is_enabled").HasDefaultValue(false).IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_integration_configs_hospital").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.Protocol }).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_integration_hosp_protocol_active");
    }
}

public sealed class SyncJobConfiguration : IEntityTypeConfiguration<SyncJob>
{
    public void Configure(EntityTypeBuilder<SyncJob> b)
    {
        b.ToTable("sync_jobs", "governance", t =>
        {
            t.HasCheckConstraint("ck_sync_jobs_status", "status IN ('Queued', 'Running', 'Succeeded', 'PartialSuccess', 'Failed')");
            t.HasCheckConstraint("ck_sync_jobs_counts", "records_accepted >= 0 AND records_rejected >= 0");
        });
        b.HasKey(x => x.Id).HasName("pk_sync_jobs");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.IntegrationConfigId).HasColumnName("integration_config_id");
        b.Property(x => x.JobType).HasColumnName("job_type").HasMaxLength(32).IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasMaxLength(24).IsRequired();
        b.Property(x => x.RecordsAccepted).HasColumnName("records_accepted").IsRequired();
        b.Property(x => x.RecordsRejected).HasColumnName("records_rejected").IsRequired();
        b.Property(x => x.QualitySummaryJson).HasColumnName("quality_summary").HasColumnType("jsonb");
        b.Property(x => x.RunAtUtc).HasColumnName("run_at_utc").IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_sync_jobs_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<IntegrationConfig>().WithMany().HasForeignKey(x => x.IntegrationConfigId)
            .HasConstraintName("fk_sync_jobs_config").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.RunAtUtc }).IsDescending(false, true).HasDatabaseName("ix_sync_jobs_hosp_run_desc");
    }
}

public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> b)
    {
        b.ToTable("audit_logs", "governance", t =>
        {
            t.HasCheckConstraint("ck_audit_logs_chain_seq", "chain_seq >= 1");
            t.HasCheckConstraint("ck_audit_logs_hash_algo", "hash_algo IN ('SHA256', 'HMAC-SHA256')");
            t.HasCheckConstraint("ck_audit_logs_hash_hex", "prev_entry_hash ~ '^[0-9a-f]{64}$' AND entry_hash ~ '^[0-9a-f]{64}$'");
            t.HasCheckConstraint("ck_audit_logs_actor_type", "actor_type IN ('User', 'SystemJob', 'ServiceIntegration', 'AnonymousAuth')");
            t.HasCheckConstraint("ck_audit_logs_actor_required", "(actor_type = 'User' AND actor_user_id IS NOT NULL) OR (actor_type IN ('SystemJob', 'ServiceIntegration', 'AnonymousAuth') AND actor_label IS NOT NULL)");
        });
        b.HasKey(x => x.Id).HasName("pk_audit_logs");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id");
        b.Property(x => x.ActorUserId).HasColumnName("actor_user_id");
        b.Property(x => x.ChainPartitionId).HasColumnName("chain_partition_id").HasMaxLength(40)
            .HasComputedColumnSql("COALESCE(hospital_id::text, 'PLATFORM')", stored: true).IsRequired();
        b.Property(x => x.ChainSeq).HasColumnName("chain_seq").IsRequired();
        b.Property(x => x.ActorType).HasColumnName("actor_type").HasMaxLength(24).HasDefaultValue("User").IsRequired();
        b.Property(x => x.ActorLabel).HasColumnName("actor_label").HasMaxLength(128);
        b.Property(x => x.Action).HasColumnName("action").HasMaxLength(64).IsRequired();
        b.Property(x => x.EntityType).HasColumnName("entity_type").HasMaxLength(64).IsRequired();
        b.Property(x => x.EntityId).HasColumnName("entity_id");
        b.Property(x => x.MetadataJson).HasColumnName("metadata").HasColumnType("jsonb");
        b.Property(x => x.MetadataJcsSha256).HasColumnName("metadata_jcs_sha256").HasColumnType("char(64)").IsRequired();
        b.Property(x => x.HashAlgo).HasColumnName("hash_algo").HasMaxLength(24).IsRequired();
        b.Property(x => x.HmacKeyVersion).HasColumnName("hmac_key_version").HasMaxLength(32);
        b.Property(x => x.PrevEntryHash).HasColumnName("prev_entry_hash").HasColumnType("char(64)").IsRequired();
        b.Property(x => x.EntryHash).HasColumnName("entry_hash").HasColumnType("char(64)").IsRequired();
        b.Property(x => x.OccurredAtUtc).HasColumnName("occurred_at_utc").IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_audit_logs_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.ActorUserId)
            .HasConstraintName("fk_audit_logs_actor_user").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.OccurredAtUtc }).IsDescending(false, true).HasDatabaseName("ix_audit_logs_hosp_occurred_desc");
        b.HasIndex(x => new { x.ChainPartitionId, x.ChainSeq }).IsUnique().HasDatabaseName("uq_audit_logs_partition_seq");
        b.HasIndex(x => new { x.ChainPartitionId, x.PrevEntryHash }).IsUnique().HasDatabaseName("uq_audit_logs_partition_prev");
        b.HasIndex(x => new { x.ChainPartitionId, x.EntryHash }).IsUnique().HasDatabaseName("uq_audit_logs_partition_entry");
    }
}

public sealed class ConsentRecordConfiguration : IEntityTypeConfiguration<ConsentRecord>
{
    public void Configure(EntityTypeBuilder<ConsentRecord> b)
    {
        b.ToTable("consent_records", "governance", t =>
            t.HasCheckConstraint("ck_consent_revoked_after_granted", "revoked_at_utc IS NULL OR revoked_at_utc >= granted_at_utc"));
        b.HasKey(x => x.Id).HasName("pk_consent_records");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.PatientId).HasColumnName("patient_id");
        b.Property(x => x.ConsentScope).HasColumnName("consent_scope").HasMaxLength(48).IsRequired();
        b.Property(x => x.GrantedAtUtc).HasColumnName("granted_at_utc").IsRequired();
        b.Property(x => x.RevokedAtUtc).HasColumnName("revoked_at_utc");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_consent_records_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId)
            .HasConstraintName("fk_consent_records_patient").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.PatientId, x.ConsentScope }).HasDatabaseName("ix_consent_records_patient_scope");
    }
}
