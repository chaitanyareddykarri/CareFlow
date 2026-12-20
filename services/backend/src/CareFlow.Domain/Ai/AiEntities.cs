using CareFlow.Domain.Common;

namespace CareFlow.Domain.Ai;

public class ModelVersion : EntityBase
{
    public string ModelName { get; set; } = string.Empty;
    public string MlflowRunId { get; set; } = string.Empty;
    public string Algorithm { get; set; } = string.Empty;
    public string DatasetHash { get; set; } = string.Empty;
    public decimal? Mae { get; set; }
    public decimal? Wape { get; set; }
    public decimal? Bias { get; set; }
    public bool IsActive { get; set; }
}

public class ForecastRun : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid? ModelVersionId { get; set; }
    public int HorizonDays { get; set; }
    public string ForecastScope { get; set; } = "HospitalTotal";
    public string Status { get; set; } = "Queued"; // Queued, Running, Completed, Failed
    public string CorrelationId { get; set; } = string.Empty;
    public DateTimeOffset StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}

public class ForecastResult : EntityBase
{
    public Guid ForecastRunId { get; set; }
    public Guid HospitalId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? AilmentCategoryId { get; set; }
    public DateOnly TargetDate { get; set; }
    public decimal PredictedMean { get; set; }
    public decimal? LowerP10 { get; set; }
    public decimal? UpperP90 { get; set; }
    public bool IsPeak { get; set; }
    public decimal? AnomalyScore { get; set; }
    public bool LowConfidence { get; set; }
}

public class ShortageAlert : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? ForecastRunId { get; set; }
    public string AlertType { get; set; } = "BedShortage"; // BedShortage, StaffOverload, EquipmentShortage, OpdOverload, DemandSurge
    public string Severity { get; set; } = "Medium"; // Low, Medium, High, Critical
    public string Status { get; set; } = "Active"; // Active, Acknowledged, Resolved, Suppressed
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset TriggeredAtUtc { get; set; }
}

public class Recommendation : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid? ShortageAlertId { get; set; }
    public string RecommendationType { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string? RationaleJson { get; set; }
    public string ApprovalStatus { get; set; } = "Pending"; // Pending, Approved, Rejected, Superseded
}

public class AdminDecision : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid RecommendationId { get; set; }
    public Guid DecidedByUserId { get; set; }
    public string ChainPartitionId { get; set; } = string.Empty; // DB generated column from hospital_id
    public long ChainSeq { get; set; }
    public string Decision { get; set; } = "Approved"; // Approved, Rejected
    public string Rationale { get; set; } = string.Empty;
    public string HashAlgo { get; set; } = "SHA256"; // SHA256, HMAC-SHA256
    public string? HmacKeyVersion { get; set; }
    public string PrevEntryHash { get; set; } = string.Empty;
    public string EntryHash { get; set; } = string.Empty;
    public DateTimeOffset DecidedAtUtc { get; set; }
}

public class WhatIfScenario : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string ScenarioName { get; set; } = string.Empty;
    public string Tier { get; set; } = "BasicOperational"; // BasicOperational, DigitalTwin
    public string InputAdjustmentsJson { get; set; } = "{}";
    public string? ProjectedOutcomesJson { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}
