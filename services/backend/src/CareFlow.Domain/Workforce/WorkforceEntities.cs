using CareFlow.Domain.Common;

namespace CareFlow.Domain.Workforce;

public class StaffMember : SoftDeletableEntity
{
    public Guid HospitalId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid? UserId { get; set; }
    public string StaffCode { get; set; } = string.Empty;
    public string RoleType { get; set; } = string.Empty;
    public string? Specialty { get; set; }
    public bool IsActive { get; set; } = true;
}

public class StaffSchedule : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid StaffMemberId { get; set; }
    public DateTimeOffset ShiftStartUtc { get; set; }
    public DateTimeOffset ShiftEndUtc { get; set; }
    public string? ShiftRole { get; set; }
}

public class StaffAvailabilityLog : EntityBase
{
    public Guid HospitalId { get; set; }
    public Guid StaffMemberId { get; set; }
    public string AvailabilityState { get; set; } = "OnDuty"; // OnDuty, Busy, OnBreak, OffDuty
    public int? ActivePatientLoad { get; set; }
    public DateTimeOffset RecordedAtUtc { get; set; }
}
