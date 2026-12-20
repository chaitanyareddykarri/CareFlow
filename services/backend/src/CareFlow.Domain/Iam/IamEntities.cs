using CareFlow.Domain.Common;

namespace CareFlow.Domain.Iam;

public class User : SoftDeletableEntity
{
    public string OidcSubject { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class Role : EntityBase
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ScopeLevel { get; set; } = string.Empty; // Platform, Region, Hospital, Dept
}

public class Permission : EntityBase
{
    public string Code { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class RolePermission
{
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
}

public class UserRoleAssignment : EntityBase
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    public Guid? HospitalId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? RegionId { get; set; }
    public DateTimeOffset AssignedAtUtc { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }
}
