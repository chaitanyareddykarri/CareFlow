using CareFlow.Domain.Common;

namespace CareFlow.Domain.Org;

public class Organisation : SoftDeletableEntity
{
    public string Name { get; set; } = string.Empty;
    public string RegistrationCode { get; set; } = string.Empty;
    public string? OrgType { get; set; }
}

public class Hospital : SoftDeletableEntity
{
    public Guid? OrganisationId { get; set; }
    public Guid RegionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FacilityCode { get; set; } = string.Empty;
    public decimal? Lat { get; set; }
    public decimal? Lng { get; set; }
    public string? AddressJson { get; set; }
    public bool IsVerified { get; set; }
}

public class Department : SoftDeletableEntity
{
    public Guid HospitalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DeptCode { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class HospitalService : SoftDeletableEntity
{
    public Guid HospitalId { get; set; }
    public Guid DepartmentId { get; set; }
    public string ServiceCode { get; set; } = string.Empty;
    public string? CapabilityLevel { get; set; }
    public string AvailabilityState { get; set; } = "Available"; // Available, Limited, Unavailable
    public DateTimeOffset? VerifiedAtUtc { get; set; }
}

public class ReadinessSnapshot : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid UpdatedByUserId { get; set; }
    public string ReadinessState { get; set; } = CareFlowDomainConstants.ReadinessStates.Unverified;
    public int? AvailableBeds { get; set; }
    public string? ConstrainedReason { get; set; }
    public DateTimeOffset CapturedAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
}
