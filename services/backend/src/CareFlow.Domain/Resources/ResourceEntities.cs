using CareFlow.Domain.Common;

namespace CareFlow.Domain.Resources;

public class BedCategory : EntityBase
{
    public string Code { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class Bed : SoftDeletableEntity
{
    public Guid HospitalId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid BedCategoryId { get; set; }
    public string BedLabel { get; set; } = string.Empty;
    public string Status { get; set; } = CareFlowDomainConstants.BedStatuses.Available;
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public uint RowVersion { get; set; } // Mapped to PostgreSQL xmin
}

public class BedOccupancyLog : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid BedId { get; set; }
    public Guid? EncounterId { get; set; }
    public string? PreviousStatus { get; set; }
    public string NewStatus { get; set; } = string.Empty;
    public string ActorType { get; set; } = "User"; // User, System
    public DateTimeOffset ChangedAtUtc { get; set; }
    public Guid? ChangedBy { get; set; }
}

public class EquipmentItem : SoftDeletableEntity
{
    public Guid HospitalId { get; set; }
    public Guid DepartmentId { get; set; }
    public string EquipmentType { get; set; } = string.Empty;
    public string AssetTag { get; set; } = string.Empty;
    public string ReadinessState { get; set; } = "Operational"; // Operational, Degraded, OutOfService, Maintenance
    public DateTimeOffset LastVerifiedUtc { get; set; }
    public uint RowVersion { get; set; } // Mapped to PostgreSQL xmin
}
