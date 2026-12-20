using CareFlow.Application.Security;
using CareFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace CareFlow.Infrastructure.Security;

public sealed class TenantContextAccessor : ITenantContextAccessor
{
    public TenantSessionContext? Current { get; set; }
}

/// <summary>
/// Wraps every tenant-scoped operation inside Npgsql's IExecutionStrategy and an explicit
/// database transaction, applying transaction-local PostgreSQL GUCs via set_config(..., true)
/// so pooled physical connections never retain prior-request tenant state.
/// </summary>
public sealed class RlsExecutionScope(
    CareFlowDbContext dbContext,
    ITenantContextAccessor tenantAccessor) : IRlsExecutionScope
{
    public Task ExecuteInTenantAsync(
        TenantSessionContext context,
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default)
    {
        return ExecuteInTenantAsync(context, async ct =>
        {
            await action(ct);
            return true;
        }, cancellationToken);
    }

    public async Task<TResult> ExecuteInTenantAsync<TResult>(
        TenantSessionContext context,
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(action);

        var previous = tenantAccessor.Current;
        tenantAccessor.Current = context;

        try
        {
            var strategy = dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await dbContext.Database.BeginTransactionAsync(cancellationToken);

                await ApplyLocalGucsAsync(dbContext, context, cancellationToken);

                var result = await action(cancellationToken);
                await tx.CommitAsync(cancellationToken);
                return result;
            });
        }
        finally
        {
            tenantAccessor.Current = previous;
        }
    }

    public static async Task ApplyLocalGucsAsync(
        CareFlowDbContext dbContext,
        TenantSessionContext context,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Database.ExecuteSqlRawAsync(
            """
            SELECT
                set_config('app.tenant_scope', @p0, true),
                set_config('app.current_hospital_id', @p1, true),
                set_config('app.current_user_id', @p2, true),
                set_config('app.current_oidc_subject', @p3, true),
                set_config('app.current_region_id', @p4, true);
            """,
            [
                new NpgsqlParameter("p0", context.TenantScope),
                new NpgsqlParameter("p1", context.HospitalId?.ToString() ?? string.Empty),
                new NpgsqlParameter("p2", context.UserId?.ToString() ?? string.Empty),
                new NpgsqlParameter("p3", context.OidcSubject ?? string.Empty),
                new NpgsqlParameter("p4", context.RegionId?.ToString() ?? string.Empty),
            ],
            cancellationToken);
    }
}
