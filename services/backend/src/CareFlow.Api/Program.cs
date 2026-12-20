using CareFlow.Application.Audit;
using CareFlow.Application.Security;
using CareFlow.Infrastructure.Audit;
using CareFlow.Infrastructure.Persistence;
using CareFlow.Infrastructure.Security;
using CareFlow.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration["CAREFLOW_APP_CONNECTION_STRING"]
    ?? builder.Configuration.GetConnectionString("CareFlowApp");

DatabaseConnectionValidator.ValidateRuntimeConnectionString(connectionString);

builder.Services.AddScoped<ITenantContextAccessor, TenantContextAccessor>();
builder.Services.AddDbContext<CareFlowDbContext>(options =>
{
    options.UseNpgsql(connectionString!, npgsql =>
    {
        npgsql.MigrationsHistoryTable("__ef_migrations_history", "governance");
        npgsql.EnableRetryOnFailure(maxRetryCount: 3);
    });
});
builder.Services.AddScoped<IRlsExecutionScope, RlsExecutionScope>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<ISyntheticDataSeeder, SyntheticDataSeeder>();

var app = builder.Build();

app.MapGet("/health", async (CareFlowDbContext db, CancellationToken ct) =>
{
    var canConnect = await db.Database.CanConnectAsync(ct);
    return canConnect
        ? Results.Ok(new { status = "Healthy", database = "PostgreSQL 18" })
        : Results.Problem("Database unavailable", statusCode: StatusCodes.Status503ServiceUnavailable);
});

app.Run();

public partial class Program;
