using CareFlow.Application.Audit;
using CareFlow.Application.Security;
using CareFlow.Domain.Common;
using CareFlow.Infrastructure.Audit;
using CareFlow.Infrastructure.Persistence;
using CareFlow.Infrastructure.Security;
using CareFlow.Infrastructure.Seeding;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace CareFlow.UnitTests;

public sealed class Stage1DomainAndAuditUnitTests
{
    [Fact]
    public void UuidV7_New_ShouldProduceVersion7SequentialIds()
    {
        var t1 = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
        var t2 = DateTimeOffset.Parse("2026-01-01T00:00:05Z");

        var id1 = UuidV7.New(t1);
        var id2 = UuidV7.New(t2);
        var idNow = UuidV7.New();

        id1.Version.Should().Be(7);
        id2.Version.Should().Be(7);
        idNow.Version.Should().Be(7);
        string.CompareOrdinal(id1.ToString(), id2.ToString()).Should().BeLessThan(0);
    }

    [Fact]
    public void CareFlowDomainConstants_ShouldContainAll12CanonicalRoles()
    {
        CareFlowDomainConstants.CanonicalRoles.Should().HaveCount(12);
        CareFlowDomainConstants.CanonicalRoles.Should().Contain([
            "SUPER_ADMIN", "REGIONAL_AUTHORITY", "HOSPITAL_ADMIN", "HOSPITAL_COORDINATOR",
            "PMO", "DEPARTMENT_HEAD", "DATA_ANALYST", "DOCTOR_NURSE",
            "AMBULANCE_TEAM", "DISPATCHER", "COMMAND_CENTRE_OPERATOR", "SYSTEM_ADMIN"
        ]);
    }

    [Fact]
    public void AuditService_CanonicalizeJson_ShouldBeOrderIndependent()
    {
        var jsonA = AuditService.CanonicalizeJson("""{"b": 2, "a": {"z": true, "m": [3, 1]}}""");
        var jsonB = AuditService.CanonicalizeJson("""{"a": {"m": [3, 1], "z": true}, "b": 2}""");

        jsonA.Should().Be("""{"a":{"m":[3,1],"z":true},"b":2}""");
        jsonB.Should().Be(jsonA);
        AuditService.Sha256Hex(jsonA).Should().Be(AuditService.Sha256Hex(jsonB));
    }

    [Fact]
    public void AuditService_BuildCanonicalPayload_ShouldBeDeterministic()
    {
        var ts = DateTimeOffset.Parse("2026-06-15T10:30:00.123456Z");
        var id = Guid.Parse("01940000-0000-7000-8000-000000000999");
        var hosp = Guid.Parse("01940000-0000-7000-8000-000000000101");
        var genesis = AuditService.ComputeGenesisHash("governance.audit_logs", hosp.ToString());

        var p1 = AuditService.BuildAuditCanonicalPayload(
            hosp.ToString(), 1, genesis, id, ts, hosp, "System", null,
            "SEED", "org.hospitals", hosp, AuditService.Sha256Hex("{}"), "SHA256", null);

        var p2 = AuditService.BuildAuditCanonicalPayload(
            hosp.ToString(), 1, genesis, id, ts, hosp, "System", null,
            "SEED", "org.hospitals", hosp, AuditService.Sha256Hex("{}"), "SHA256", null);

        p1.Should().Be(p2);
        AuditService.Sha256Hex(p1).Should().HaveLength(64);
    }

    [Fact]
    public async Task SyntheticDataSeeder_ShouldThrowInProductionEnvironment()
    {
        var opts = new DbContextOptionsBuilder<CareFlowDbContext>()
            .UseNpgsql("Host=localhost;Database=careflow_unused;Username=u;Password=p")
            .Options;

        await using var db = new CareFlowDbContext(opts);
        var accessor = new TenantContextAccessor();
        var rls = new RlsExecutionScope(db, accessor);
        var audit = new AuditService(db);
        var seeder = new SyntheticDataSeeder(db, rls, audit);

        var act = () => seeder.SeedAsync(isProductionEnvironment: true);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*prohibited in Production*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Host=localhost;Port=5432;Database=careflow;Username=careflow_app")]
    [InlineData("Host=localhost;Port=5432;Database=careflow;Username=postgres;Password=secret")]
    [InlineData("Host=localhost;Port=5432;Database=careflow;Username=careflow_migrator;Password=secret")]
    [InlineData("Host=localhost;Port=5432;Database=careflow;Username=careflow_security_definer;Password=secret")]
    public void DatabaseConnectionValidator_ShouldRejectMissingOrOverprivilegedRuntimeCredentials(string? connStr)
    {
        var act = () => DatabaseConnectionValidator.ValidateRuntimeConnectionString(connStr);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void DatabaseConnectionValidator_ShouldAcceptLeastPrivilegeRuntimePrincipal()
    {
        var csb = DatabaseConnectionValidator.ValidateRuntimeConnectionString(
            "Host=localhost;Port=5432;Database=careflow;Username=careflow_app;Password=dev_test_only");
        csb.Username.Should().Be("careflow_app");
    }
}
