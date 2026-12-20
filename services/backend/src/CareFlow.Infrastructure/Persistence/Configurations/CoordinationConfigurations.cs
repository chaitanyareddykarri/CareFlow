using CareFlow.Domain.ClinicalOps;
using CareFlow.Domain.Coordination;
using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using CareFlow.Domain.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class ReferralRequestConfiguration : IEntityTypeConfiguration<ReferralRequest>
{
    public void Configure(EntityTypeBuilder<ReferralRequest> b)
    {
        b.ToTable("referral_requests", "coordination", t =>
        {
            t.HasCheckConstraint("ck_referral_requests_status", "status IN ('PendingConfirmation', 'UnderReview', 'AcceptedConfirmed', 'Rejected', 'Expired', 'Cancelled')");
            t.HasCheckConstraint("ck_referral_requests_urgency", "urgency IN ('Routine', 'Urgent', 'Critical', 'Emergency')");
            t.HasCheckConstraint("ck_referral_requests_diff_hospitals", "source_hospital_id <> target_hospital_id");
            t.HasCheckConstraint("ck_referral_requests_acceptance_fields", "status <> 'AcceptedConfirmed' OR (confirmed_bed_id IS NOT NULL AND confirmed_by_user_id IS NOT NULL AND confirmed_at_utc IS NOT NULL)");
        });
        b.HasKey(x => x.Id).HasName("pk_referral_requests");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.SourceHospitalId).HasColumnName("source_hospital_id").IsRequired();
        b.Property(x => x.TargetHospitalId).HasColumnName("target_hospital_id").IsRequired();
        b.Property(x => x.EncounterId).HasColumnName("encounter_id");
        b.Property(x => x.RequiredDeptCode).HasColumnName("required_dept_code").HasMaxLength(32).IsRequired();
        b.Property(x => x.Urgency).HasColumnName("urgency").HasMaxLength(24).IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasMaxLength(32).IsRequired();
        b.Property(x => x.ClinicalSummaryEnc).HasColumnName("clinical_summary_enc");
        b.Property(x => x.EncKeyVersion).HasColumnName("enc_key_version").HasMaxLength(32);
        b.Property(x => x.ConfirmedBedId).HasColumnName("confirmed_bed_id");
        b.Property(x => x.ConfirmedByUserId).HasColumnName("confirmed_by_user_id");
        b.Property(x => x.ConfirmedAtUtc).HasColumnName("confirmed_at_utc");
        b.Property(x => x.ReservationExpiresAtUtc).HasColumnName("reservation_expires_at_utc");
        b.Property(x => x.ReservationReleasedAtUtc).HasColumnName("reservation_released_at_utc");
        b.Property(x => x.UnderReviewByUserId).HasColumnName("under_review_by_user_id");
        b.Property(x => x.UnderReviewAtUtc).HasColumnName("under_review_at_utc");
        b.Property(x => x.RejectedByUserId).HasColumnName("rejected_by_user_id");
        b.Property(x => x.RejectionReason).HasColumnName("rejection_reason");
        b.Property(x => x.CancelledByUserId).HasColumnName("cancelled_by_user_id");
        b.Property(x => x.CancelledAtUtc).HasColumnName("cancelled_at_utc");
        b.Property(x => x.CancellationReason).HasColumnName("cancellation_reason");
        b.Property(x => x.ExpiresAtUtc).HasColumnName("expires_at_utc").IsRequired();
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasAlternateKey(x => new { x.Id, x.SourceHospitalId, x.TargetHospitalId }).HasName("uq_referral_requests_id_hospitals");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.SourceHospitalId)
            .HasConstraintName("fk_referral_requests_source_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.TargetHospitalId)
            .HasConstraintName("fk_referral_requests_target_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Encounter>().WithMany().HasForeignKey(x => x.EncounterId)
            .HasConstraintName("fk_referral_requests_encounter").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.ConfirmedByUserId)
            .HasConstraintName("fk_referral_requests_confirmed_by").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.UnderReviewByUserId)
            .HasConstraintName("fk_referral_requests_under_review_by").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.RejectedByUserId)
            .HasConstraintName("fk_referral_requests_rejected_by").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.CancelledByUserId)
            .HasConstraintName("fk_referral_requests_cancelled_by").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.TargetHospitalId, x.Status }).HasDatabaseName("ix_referral_requests_target_status");
        b.HasIndex(x => x.ConfirmedBedId).IsUnique()
            .HasFilter("confirmed_bed_id IS NOT NULL AND status = 'AcceptedConfirmed' AND reservation_released_at_utc IS NULL")
            .HasDatabaseName("uq_referral_requests_active_bed_hold");
    }
}

public sealed class TransferRecordConfiguration : IEntityTypeConfiguration<TransferRecord>
{
    public void Configure(EntityTypeBuilder<TransferRecord> b)
    {
        b.ToTable("transfer_records", "coordination", t =>
        {
            t.HasCheckConstraint("ck_transfer_records_status", "status IN ('Initiated', 'InTransit', 'HandoverPending', 'Completed', 'Cancelled')");
            t.HasCheckConstraint("ck_transfer_records_diff_hospitals", "source_hospital_id <> receiving_hospital_id");
            t.HasCheckConstraint("ck_transfer_records_completed_after_init", "completed_at_utc IS NULL OR completed_at_utc >= initiated_at_utc");
        });
        b.HasKey(x => x.Id).HasName("pk_transfer_records");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.ReferralRequestId).HasColumnName("referral_request_id").IsRequired();
        b.Property(x => x.SourceHospitalId).HasColumnName("source_hospital_id").IsRequired();
        b.Property(x => x.ReceivingHospitalId).HasColumnName("receiving_hospital_id").IsRequired();
        b.Property(x => x.ConfirmedByUserId).HasColumnName("confirmed_by_user_id").IsRequired();
        b.Property(x => x.ConfirmedBedId).HasColumnName("confirmed_bed_id").IsRequired();
        b.Property(x => x.InitiatedByUserId).HasColumnName("initiated_by_user_id").IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasMaxLength(24).IsRequired();
        b.Property(x => x.ConfirmedAtUtc).HasColumnName("confirmed_at_utc").IsRequired();
        b.Property(x => x.InitiatedAtUtc).HasColumnName("initiated_at_utc").IsRequired();
        b.Property(x => x.InTransitAtUtc).HasColumnName("in_transit_at_utc");
        b.Property(x => x.HandoverPendingAtUtc).HasColumnName("handover_pending_at_utc");
        b.Property(x => x.CompletedAtUtc).HasColumnName("completed_at_utc");
        b.Property(x => x.CancelledAtUtc).HasColumnName("cancelled_at_utc");
        b.Property(x => x.CancellationReason).HasColumnName("cancellation_reason");
        b.Property(x => x.RowVersion).IsRowVersion();

        // Composite FK ensuring source & receiving hospitals match parent referral
        b.HasOne<ReferralRequest>().WithMany()
            .HasForeignKey(x => new { x.ReferralRequestId, x.SourceHospitalId, x.ReceivingHospitalId })
            .HasPrincipalKey(r => new { r.Id, r.SourceHospitalId, r.TargetHospitalId })
            .HasConstraintName("fk_transfer_records_referral_hospitals").OnDelete(DeleteBehavior.Restrict);

        // Composite FK ensuring confirmed_bed_id belongs strictly to receiving_hospital_id
        b.HasOne<Bed>().WithMany()
            .HasForeignKey(x => new { x.ReceivingHospitalId, x.ConfirmedBedId })
            .HasPrincipalKey(bed => new { bed.HospitalId, bed.Id })
            .HasConstraintName("fk_transfer_records_receiving_bed").OnDelete(DeleteBehavior.Restrict);

        b.HasOne<User>().WithMany().HasForeignKey(x => x.ConfirmedByUserId)
            .HasConstraintName("fk_transfer_records_confirmed_by").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.InitiatedByUserId)
            .HasConstraintName("fk_transfer_records_initiated_by").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.ReferralRequestId).IsUnique().HasDatabaseName("uq_transfer_records_referral");
        b.HasIndex(x => x.ConfirmedBedId).IsUnique()
            .HasFilter("status IN ('Initiated', 'InTransit', 'HandoverPending')")
            .HasDatabaseName("uq_transfer_records_active_bed");
    }
}
