using CareFlow.Domain.Coordination;
using CareFlow.Domain.Emergency;
using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class AmbulanceConfiguration : IEntityTypeConfiguration<Ambulance>
{
    public void Configure(EntityTypeBuilder<Ambulance> b)
    {
        b.ToTable("ambulances", "emergency", t =>
        {
            t.HasCheckConstraint("ck_ambulances_tier", "capability_tier IN ('BLS', 'ALS', 'MICU', 'Neonatal')");
            t.HasCheckConstraint("ck_ambulances_status", "operational_status IN ('Available', 'Dispatched', 'Maintenance', 'Offline')");
        });
        b.HasKey(x => x.Id).HasName("pk_ambulances");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HomeHospitalId).HasColumnName("home_hospital_id");
        b.Property(x => x.VehicleCode).HasColumnName("vehicle_code").HasMaxLength(48).IsRequired();
        b.Property(x => x.CapabilityTier).HasColumnName("capability_tier").HasMaxLength(24).IsRequired();
        b.Property(x => x.OperationalStatus).HasColumnName("operational_status").HasMaxLength(24).IsRequired();
        b.Property(x => x.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(false).IsRequired();
        b.Property(x => x.DeletedAtUtc).HasColumnName("deleted_at_utc");
        b.Property(x => x.DeletedBy).HasColumnName("deleted_by");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HomeHospitalId)
            .HasConstraintName("fk_ambulances_home_hospital").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.VehicleCode).IsUnique().HasFilter("is_deleted = false").HasDatabaseName("uq_ambulances_vehicle_code_active");
        b.HasIndex(x => x.OperationalStatus).HasDatabaseName("ix_ambulances_status");
    }
}

public sealed class AmbulanceGpsLogConfiguration : IEntityTypeConfiguration<AmbulanceGpsLog>
{
    public void Configure(EntityTypeBuilder<AmbulanceGpsLog> b)
    {
        b.ToTable("ambulance_gps_logs", "emergency", t =>
            t.HasCheckConstraint("ck_gps_coords", "lat BETWEEN -90 AND 90 AND lng BETWEEN -180 AND 180"));
        b.HasKey(x => x.Id).HasName("pk_ambulance_gps_logs");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.AmbulanceId).HasColumnName("ambulance_id").IsRequired();
        b.Property(x => x.ActiveDispatchId).HasColumnName("active_dispatch_id");
        b.Property(x => x.Lat).HasColumnName("lat").HasPrecision(9, 6).IsRequired();
        b.Property(x => x.Lng).HasColumnName("lng").HasPrecision(9, 6).IsRequired();
        b.Property(x => x.RecordedAtUtc).HasColumnName("recorded_at_utc").IsRequired();

        b.HasOne<Ambulance>().WithMany().HasForeignKey(x => x.AmbulanceId)
            .HasConstraintName("fk_gps_logs_ambulance").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<DispatchRecord>().WithMany().HasForeignKey(x => x.ActiveDispatchId)
            .HasConstraintName("fk_gps_logs_dispatch").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.AmbulanceId, x.RecordedAtUtc }).IsDescending(false, true).HasDatabaseName("ix_gps_logs_ambulance_recorded_desc");
    }
}

public sealed class DispatchRecordConfiguration : IEntityTypeConfiguration<DispatchRecord>
{
    public void Configure(EntityTypeBuilder<DispatchRecord> b)
    {
        b.ToTable("dispatch_records", "emergency", t =>
            t.HasCheckConstraint("ck_dispatch_status", "dispatch_status IN ('Requested', 'Dispatched', 'EnRoute', 'Arrived', 'HandedOver', 'Cancelled')"));
        b.HasKey(x => x.Id).HasName("pk_dispatch_records");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.AmbulanceId).HasColumnName("ambulance_id").IsRequired();
        b.Property(x => x.TransferRecordId).HasColumnName("transfer_record_id");
        b.Property(x => x.DispatchedByUserId).HasColumnName("dispatched_by_user_id").IsRequired();
        b.Property(x => x.SourceHospitalId).HasColumnName("source_hospital_id");
        b.Property(x => x.ReceivingHospitalId).HasColumnName("receiving_hospital_id");
        b.Property(x => x.DispatchStatus).HasColumnName("dispatch_status").HasMaxLength(24).IsRequired();
        b.Property(x => x.EtaUtc).HasColumnName("eta_utc");
        b.Property(x => x.PreArrivalSentAtUtc).HasColumnName("pre_arrival_sent_at_utc");
        b.Property(x => x.RowVersion).IsRowVersion();

        b.HasOne<Ambulance>().WithMany().HasForeignKey(x => x.AmbulanceId)
            .HasConstraintName("fk_dispatch_records_ambulance").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<TransferRecord>().WithMany().HasForeignKey(x => x.TransferRecordId)
            .HasConstraintName("fk_dispatch_records_transfer").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.DispatchedByUserId)
            .HasConstraintName("fk_dispatch_records_dispatched_by").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.SourceHospitalId)
            .HasConstraintName("fk_dispatch_records_source_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.ReceivingHospitalId)
            .HasConstraintName("fk_dispatch_records_receiving_hospital").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.DispatchStatus).HasDatabaseName("ix_dispatch_records_status");
        b.HasIndex(x => x.TransferRecordId).IsUnique()
            .HasFilter("transfer_record_id IS NOT NULL AND dispatch_status <> 'Cancelled'")
            .HasDatabaseName("uq_dispatch_records_active_transfer");
    }
}

public sealed class HandoverRecordConfiguration : IEntityTypeConfiguration<HandoverRecord>
{
    public void Configure(EntityTypeBuilder<HandoverRecord> b)
    {
        b.ToTable("handover_records", "emergency");
        b.HasKey(x => x.Id).HasName("pk_handover_records");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.DispatchRecordId).HasColumnName("dispatch_record_id").IsRequired();
        b.Property(x => x.ReceivingHospitalId).HasColumnName("receiving_hospital_id").IsRequired();
        b.Property(x => x.ReceivedByUserId).HasColumnName("received_by_user_id").IsRequired();
        b.Property(x => x.HandoverNotesEnc).HasColumnName("handover_notes_enc").IsRequired();
        b.Property(x => x.EncKeyVersion).HasColumnName("enc_key_version").HasMaxLength(32).IsRequired();
        b.Property(x => x.AttachmentS3Key).HasColumnName("attachment_s3_key").HasMaxLength(255);
        b.Property(x => x.HandedOverAtUtc).HasColumnName("handed_over_at_utc").IsRequired();

        b.HasOne<DispatchRecord>().WithMany().HasForeignKey(x => x.DispatchRecordId)
            .HasConstraintName("fk_handover_records_dispatch").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.ReceivingHospitalId)
            .HasConstraintName("fk_handover_records_receiving_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.ReceivedByUserId)
            .HasConstraintName("fk_handover_records_received_by").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.DispatchRecordId).IsUnique().HasDatabaseName("uq_handover_records_dispatch");
    }
}
