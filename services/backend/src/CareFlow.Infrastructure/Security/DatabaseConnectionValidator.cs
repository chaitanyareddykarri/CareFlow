using Npgsql;

namespace CareFlow.Infrastructure.Security;

/// <summary>
/// Validates runtime API database connection strings fail-fast so predictable default passwords
/// or elevated principals (postgres / careflow_migrator / careflow_security_definer) cannot run in API processes.
/// </summary>
public static class DatabaseConnectionValidator
{
    private static readonly HashSet<string> ForbiddenRuntimePrincipals = new(StringComparer.OrdinalIgnoreCase)
    {
        "postgres",
        "careflow_migrator",
        "careflow_security_definer"
    };

    public static NpgsqlConnectionStringBuilder ValidateRuntimeConnectionString(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database runtime connection string is missing. Configure CAREFLOW_APP_CONNECTION_STRING or ConnectionStrings:CareFlowApp.");
        }

        var csb = new NpgsqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(csb.Host) || string.IsNullOrWhiteSpace(csb.Database))
        {
            throw new InvalidOperationException("Database runtime connection string must specify Host and Database.");
        }

        if (string.IsNullOrWhiteSpace(csb.Password))
        {
            throw new InvalidOperationException("Database runtime connection string must include a non-empty password.");
        }

        if (string.IsNullOrWhiteSpace(csb.Username) || ForbiddenRuntimePrincipals.Contains(csb.Username))
        {
            throw new InvalidOperationException(
                $"Forbidden database principal '{csb.Username}' for API runtime. Use the least-privilege careflow_app principal.");
        }

        return csb;
    }
}
