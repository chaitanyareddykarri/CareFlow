using CareFlow.Domain.Ai;
using CareFlow.Domain.Demand;
using CareFlow.Domain.Iam;
using CareFlow.Domain.Org;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CareFlow.Infrastructure.Persistence.Configurations;

public sealed class ModelVersionConfiguration : IEntityTypeConfiguration<ModelVersion>
{
    public void Configure(EntityTypeBuilder<ModelVersion> b)
    {
        b.ToTable("model_versions", "ai");
        b.HasKey(x => x.Id).HasName("pk_model_versions");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.ModelName).HasColumnName("model_name").HasMaxLength(96).IsRequired();
        b.Property(x => x.MlflowRunId).HasColumnName("mlflow_run_id").HasMaxLength(64).IsRequired();
        b.Property(x => x.Algorithm).HasColumnName("algorithm").HasMaxLength(48).IsRequired();
        b.Property(x => x.DatasetHash).HasColumnName("dataset_hash").HasMaxLength(64).IsRequired();
        b.Property(x => x.Mae).HasColumnName("mae").HasPrecision(10, 4);
        b.Property(x => x.Wape).HasColumnName("wape").HasPrecision(10, 4);
        b.Property(x => x.Bias).HasColumnName("bias").HasPrecision(10, 4);
        b.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(false).IsRequired();

        b.HasIndex(x => new { x.ModelName, x.MlflowRunId }).IsUnique().HasDatabaseName("uq_model_versions_name_run");
    }
}

public sealed class ForecastRunConfiguration : IEntityTypeConfiguration<ForecastRun>
{
    public void Configure(EntityTypeBuilder<ForecastRun> b)
    {
        b.ToTable("forecast_runs", "ai", t =>
        {
            t.HasCheckConstraint("ck_forecast_runs_horizon", "horizon_days BETWEEN 1 AND 90");
            t.HasCheckConstraint("ck_forecast_runs_status", "status IN ('Queued', 'Running', 'Completed', 'Failed')");
            t.HasCheckConstraint("ck_forecast_runs_completed_after_start", "completed_at_utc IS NULL OR completed_at_utc >= started_at_utc");
        });
        b.HasKey(x => x.Id).HasName("pk_forecast_runs");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.ModelVersionId).HasColumnName("model_version_id");
        b.Property(x => x.HorizonDays).HasColumnName("horizon_days").IsRequired();
        b.Property(x => x.ForecastScope).HasColumnName("forecast_scope").HasMaxLength(32).IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasMaxLength(24).IsRequired();
        b.Property(x => x.CorrelationId).HasColumnName("correlation_id").HasMaxLength(64).IsRequired();
        b.Property(x => x.StartedAtUtc).HasColumnName("started_at_utc").IsRequired();
        b.Property(x => x.CompletedAtUtc).HasColumnName("completed_at_utc");

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_forecast_runs_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ModelVersion>().WithMany().HasForeignKey(x => x.ModelVersionId)
            .HasConstraintName("fk_forecast_runs_model_version").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.StartedAtUtc }).IsDescending(false, true).HasDatabaseName("ix_forecast_runs_hosp_started_desc");
    }
}

public sealed class ForecastResultConfiguration : IEntityTypeConfiguration<ForecastResult>
{
    public void Configure(EntityTypeBuilder<ForecastResult> b)
    {
        b.ToTable("forecast_results", "ai", t =>
            t.HasCheckConstraint("ck_forecast_results_bounds",
                "predicted_mean >= 0 AND (lower_p10 IS NULL OR (lower_p10 >= 0 AND lower_p10 <= predicted_mean)) AND (upper_p90 IS NULL OR upper_p90 >= predicted_mean)"));
        b.HasKey(x => x.Id).HasName("pk_forecast_results");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.ForecastRunId).HasColumnName("forecast_run_id").IsRequired();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id");
        b.Property(x => x.AilmentCategoryId).HasColumnName("ailment_category_id");
        b.Property(x => x.TargetDate).HasColumnName("target_date").IsRequired();
        b.Property(x => x.PredictedMean).HasColumnName("predicted_mean").HasPrecision(10, 2).IsRequired();
        b.Property(x => x.LowerP10).HasColumnName("lower_p10").HasPrecision(10, 2);
        b.Property(x => x.UpperP90).HasColumnName("upper_p90").HasPrecision(10, 2);
        b.Property(x => x.IsPeak).HasColumnName("is_peak").HasDefaultValue(false).IsRequired();
        b.Property(x => x.AnomalyScore).HasColumnName("anomaly_score").HasPrecision(6, 4);
        b.Property(x => x.LowConfidence).HasColumnName("low_confidence").HasDefaultValue(false).IsRequired();

        b.HasOne<ForecastRun>().WithMany().HasForeignKey(x => x.ForecastRunId)
            .HasConstraintName("fk_forecast_results_run").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_forecast_results_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_forecast_results_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<AilmentCategory>().WithMany().HasForeignKey(x => x.AilmentCategoryId)
            .HasConstraintName("fk_forecast_results_ailment").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.TargetDate }).HasDatabaseName("ix_forecast_results_hosp_date");
    }
}

public sealed class ShortageAlertConfiguration : IEntityTypeConfiguration<ShortageAlert>
{
    public void Configure(EntityTypeBuilder<ShortageAlert> b)
    {
        b.ToTable("shortage_alerts", "ai", t =>
        {
            t.HasCheckConstraint("ck_shortage_alerts_type", "alert_type IN ('BedShortage', 'StaffOverload', 'EquipmentShortage', 'OpdOverload', 'DemandSurge')");
            t.HasCheckConstraint("ck_shortage_alerts_severity", "severity IN ('Low', 'Medium', 'High', 'Critical')");
            t.HasCheckConstraint("ck_shortage_alerts_status", "status IN ('Active', 'Acknowledged', 'Resolved', 'Suppressed')");
        });
        b.HasKey(x => x.Id).HasName("pk_shortage_alerts");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.DepartmentId).HasColumnName("department_id");
        b.Property(x => x.ForecastRunId).HasColumnName("forecast_run_id");
        b.Property(x => x.AlertType).HasColumnName("alert_type").HasMaxLength(32).IsRequired();
        b.Property(x => x.Severity).HasColumnName("severity").HasMaxLength(16).IsRequired();
        b.Property(x => x.Status).HasColumnName("status").HasMaxLength(24).IsRequired();
        b.Property(x => x.Message).HasColumnName("message").IsRequired();
        b.Property(x => x.TriggeredAtUtc).HasColumnName("triggered_at_utc").IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_shortage_alerts_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId)
            .HasConstraintName("fk_shortage_alerts_department").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ForecastRun>().WithMany().HasForeignKey(x => x.ForecastRunId)
            .HasConstraintName("fk_shortage_alerts_forecast_run").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => new { x.HospitalId, x.Status, x.TriggeredAtUtc }).IsDescending(false, false, true).HasDatabaseName("ix_shortage_alerts_hosp_status_desc");
    }
}

public sealed class RecommendationConfiguration : IEntityTypeConfiguration<Recommendation>
{
    public void Configure(EntityTypeBuilder<Recommendation> b)
    {
        b.ToTable("recommendations", "ai", t =>
            t.HasCheckConstraint("ck_recommendations_approval_status", "approval_status IN ('Pending', 'Approved', 'Rejected', 'Superseded')"));
        b.HasKey(x => x.Id).HasName("pk_recommendations");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.ShortageAlertId).HasColumnName("shortage_alert_id");
        b.Property(x => x.RecommendationType).HasColumnName("recommendation_type").HasMaxLength(48).IsRequired();
        b.Property(x => x.Summary).HasColumnName("summary").IsRequired();
        b.Property(x => x.RationaleJson).HasColumnName("rationale").HasColumnType("jsonb");
        b.Property(x => x.ApprovalStatus).HasColumnName("approval_status").HasMaxLength(24).IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_recommendations_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<ShortageAlert>().WithMany().HasForeignKey(x => x.ShortageAlertId)
            .HasConstraintName("fk_recommendations_alert").OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class AdminDecisionConfiguration : IEntityTypeConfiguration<AdminDecision>
{
    public void Configure(EntityTypeBuilder<AdminDecision> b)
    {
        b.ToTable("admin_decisions", "ai", t =>
        {
            t.HasCheckConstraint("ck_admin_decisions_value", "decision IN ('Approved', 'Rejected')");
            t.HasCheckConstraint("ck_admin_decisions_chain_seq", "chain_seq >= 1");
            t.HasCheckConstraint("ck_admin_decisions_hash_algo", "hash_algo IN ('SHA256', 'HMAC-SHA256')");
            t.HasCheckConstraint("ck_admin_decisions_hash_hex", "prev_entry_hash ~ '^[0-9a-f]{64}$' AND entry_hash ~ '^[0-9a-f]{64}$'");
        });
        b.HasKey(x => x.Id).HasName("pk_admin_decisions");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.RecommendationId).HasColumnName("recommendation_id").IsRequired();
        b.Property(x => x.DecidedByUserId).HasColumnName("decided_by_user_id").IsRequired();
        b.Property(x => x.ChainPartitionId).HasColumnName("chain_partition_id").HasMaxLength(40)
            .HasComputedColumnSql("hospital_id::text", stored: true).IsRequired();
        b.Property(x => x.ChainSeq).HasColumnName("chain_seq").IsRequired();
        b.Property(x => x.Decision).HasColumnName("decision").HasMaxLength(24).IsRequired();
        b.Property(x => x.Rationale).HasColumnName("rationale").IsRequired();
        b.Property(x => x.HashAlgo).HasColumnName("hash_algo").HasMaxLength(24).IsRequired();
        b.Property(x => x.HmacKeyVersion).HasColumnName("hmac_key_version").HasMaxLength(32);
        b.Property(x => x.PrevEntryHash).HasColumnName("prev_entry_hash").HasColumnType("char(64)").IsRequired();
        b.Property(x => x.EntryHash).HasColumnName("entry_hash").HasColumnType("char(64)").IsRequired();
        b.Property(x => x.DecidedAtUtc).HasColumnName("decided_at_utc").IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_admin_decisions_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Recommendation>().WithMany().HasForeignKey(x => x.RecommendationId)
            .HasConstraintName("fk_admin_decisions_recommendation").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.DecidedByUserId)
            .HasConstraintName("fk_admin_decisions_decided_by").OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.RecommendationId).IsUnique().HasDatabaseName("uq_admin_decisions_recommendation");
        b.HasIndex(x => new { x.ChainPartitionId, x.ChainSeq }).IsUnique().HasDatabaseName("uq_admin_decisions_partition_seq");
        b.HasIndex(x => new { x.ChainPartitionId, x.PrevEntryHash }).IsUnique().HasDatabaseName("uq_admin_decisions_partition_prev");
        b.HasIndex(x => new { x.ChainPartitionId, x.EntryHash }).IsUnique().HasDatabaseName("uq_admin_decisions_partition_entry");
    }
}

public sealed class WhatIfScenarioConfiguration : IEntityTypeConfiguration<WhatIfScenario>
{
    public void Configure(EntityTypeBuilder<WhatIfScenario> b)
    {
        b.ToTable("what_if_scenarios", "ai", t =>
            t.HasCheckConstraint("ck_what_if_tier", "tier IN ('BasicOperational', 'DigitalTwin')"));
        b.HasKey(x => x.Id).HasName("pk_what_if_scenarios");
        b.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        b.Property(x => x.HospitalId).HasColumnName("hospital_id").IsRequired();
        b.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id").IsRequired();
        b.Property(x => x.ScenarioName).HasColumnName("scenario_name").HasMaxLength(120).IsRequired();
        b.Property(x => x.Tier).HasColumnName("tier").HasMaxLength(24).IsRequired();
        b.Property(x => x.InputAdjustmentsJson).HasColumnName("input_adjustments").HasColumnType("jsonb").IsRequired();
        b.Property(x => x.ProjectedOutcomesJson).HasColumnName("projected_outcomes").HasColumnType("jsonb");
        b.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        b.HasOne<Hospital>().WithMany().HasForeignKey(x => x.HospitalId)
            .HasConstraintName("fk_what_if_hospital").OnDelete(DeleteBehavior.Restrict);
        b.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedByUserId)
            .HasConstraintName("fk_what_if_created_by").OnDelete(DeleteBehavior.Restrict);
    }
}
