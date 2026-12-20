namespace CareFlow.Application.Audit;

public sealed record AuditEntryRequest(
    Guid? HospitalId,
    string ActorType,
    Guid? ActorUserId,
    string? ActorLabel,
    string Action,
    string EntityType,
    Guid? EntityId,
    object? Metadata,
    DateTimeOffset? OccurredAtUtc = null);

public interface IAuditService
{
    Task<Guid> AppendAuditLogAsync(AuditEntryRequest request, CancellationToken cancellationToken = default);
    Task<bool> VerifyPartitionChainAsync(string chainPartitionId, CancellationToken cancellationToken = default);
}

public interface ISyntheticDataSeeder
{
    Task SeedAsync(bool isProductionEnvironment, CancellationToken cancellationToken = default);
}
