using CareFlow.Domain.Common;

namespace CareFlow.Domain.Demand;

public class AilmentCategory : EntityBase
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string CategoryType { get; set; } = "Disease"; // Disease, Symptom
}

public class DemandRecord : SoftDeletableEntity
{
    public Guid HospitalId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? AilmentCategoryId { get; set; }
    public DateOnly BucketDate { get; set; }
    public string EncounterChannel { get; set; } = "OPD"; // OPD, Inpatient, Emergency, Combined
    public int VisitCount { get; set; }
    public int AdmissionCount { get; set; }
    public string SourceType { get; set; } = "Synthetic"; // Manual, CSV, HIS_FHIR, HIS_HL7, Synthetic
    public bool IsVerifiedError { get; set; }
}

public class CapacityGap : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid ForecastRunId { get; set; }
    public DateOnly TargetDate { get; set; }
    public string ResourceType { get; set; } = string.Empty;
    public decimal ProjectedDemand { get; set; }
    public decimal AvailableCapacity { get; set; }
    public decimal GapValue { get; set; }
}
