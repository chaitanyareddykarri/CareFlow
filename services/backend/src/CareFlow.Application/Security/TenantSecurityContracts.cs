namespace CareFlow.Application.Security;

/// <summary>
/// Represents the active PostgreSQL transaction-scoped RLS context.
/// Never stored in connection-level session state; always applied via set_config(..., true).
/// </summary>
public sealed record TenantSessionContext(
    string TenantScope,
    Guid? HospitalId = null,
    Guid? UserId = null,
    string? OidcSubject = null,
    Guid? RegionId = null)
{
    public static TenantSessionContext AuthBootstrap(string oidcSubject) =>
        new("AuthBootstrap", OidcSubject: oidcSubject);

    public static TenantSessionContext ForHospital(Guid hospitalId, Guid? userId = null) =>
        new("Hospital", HospitalId: hospitalId, UserId: userId);

    public static TenantSessionContext ForDiscovery(Guid coordinatorHospitalId, Guid coordinatorUserId) =>
        new("HospitalDiscovery", HospitalId: coordinatorHospitalId, UserId: coordinatorUserId);

    public static TenantSessionContext ForRegional(Guid regionId, Guid? userId = null) =>
        new("Regional", UserId: userId, RegionId: regionId);

    public static TenantSessionContext ForRegionalAggregation(Guid regionId) =>
        new("RegionalAggregation", RegionId: regionId);

    public static TenantSessionContext ForSystemSweep() =>
        new("SystemSweep");

    public static TenantSessionContext ForAiModelSync() =>
        new("AiModelSync");

    public static TenantSessionContext ForPlatformAdmin(Guid adminUserId) =>
        new("PlatformAdmin", UserId: adminUserId);
}

public interface ITenantContextAccessor
{
    TenantSessionContext? Current { get; set; }
}

public interface IRlsExecutionScope
{
    Task ExecuteInTenantAsync(
        TenantSessionContext context,
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default);

    Task<TResult> ExecuteInTenantAsync<TResult>(
        TenantSessionContext context,
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken cancellationToken = default);
}
