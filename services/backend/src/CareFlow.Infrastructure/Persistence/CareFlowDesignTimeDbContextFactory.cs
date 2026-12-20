using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CareFlow.Infrastructure.Persistence;

public sealed class CareFlowDesignTimeDbContextFactory : IDesignTimeDbContextFactory<CareFlowDbContext>
{
    public CareFlowDbContext CreateDbContext(string[] args)
    {
        // Design-time offline commands (migrations add / migrations script) never open a network connection.
        // Database update commands require CAREFLOW_MIGRATION_CONNECTION_STRING pointing to careflow_migrator.
        var connStr = Environment.GetEnvironmentVariable("CAREFLOW_MIGRATION_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=careflow;Username=careflow_migrator";

        var optionsBuilder = new DbContextOptionsBuilder<CareFlowDbContext>();
        optionsBuilder.UseNpgsql(connStr, npgsql =>
        {
            npgsql.MigrationsHistoryTable("__ef_migrations_history", "governance");
            npgsql.EnableRetryOnFailure(maxRetryCount: 3);
        });

        return new CareFlowDbContext(optionsBuilder.Options);
    }
}
