using CareFlow.Domain.Common;

namespace CareFlow.Domain.ClinicalOps;

public class Patient : SoftDeletableEntity
{
    public Guid HospitalId { get; set; }
    public string MrnHash { get; set; } = string.Empty;
    public string FullNameEnc { get; set; } = string.Empty;
    public byte[]? PatientDekWrapped { get; set; }
    public string EncKeyVersion { get; set; } = string.Empty;
    public int? DobYear { get; set; }
    public string? Sex { get; set; }
    public bool IsSynthetic { get; set; } = true;
    public bool IsAnonymized { get; set; }
    public DateTimeOffset? AnonymizedAtUtc { get; set; }
    public DateTimeOffset? LegalHoldUntilUtc { get; set; }
    public string? LegalHoldReason { get; set; }
}

public class Encounter : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid PatientId { get; set; }
    public Guid? AilmentCategoryId { get; set; }
    public string EncounterType { get; set; } = CareFlowDomainConstants.EncounterTypes.Opd;
    public string? TriageLevel { get; set; }
    public DateTimeOffset ArrivedAtUtc { get; set; }
    public DateTimeOffset? AdmittedAtUtc { get; set; }
    public DateTimeOffset? DischargedAtUtc { get; set; }
}
