using System.Reflection;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SecurityRlsAuditAndCompositeFks : Migration
    {
        private const string SecuritySqlResourceName = "CareFlow.Infrastructure.Persistence.Sql.Stage1Security.sql";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            var assembly = typeof(SecurityRlsAuditAndCompositeFks).Assembly;
            using var stream = assembly.GetManifestResourceStream(SecuritySqlResourceName)
                ?? throw new InvalidOperationException($"Missing embedded migration resource '{SecuritySqlResourceName}'.");
            using var reader = new StreamReader(stream);
            var sql = reader.ReadToEnd();
            migrationBuilder.Sql(sql);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP VIEW IF EXISTS org.v_latest_readiness;
                DROP VIEW IF EXISTS org.v_hospital_topology;
                DROP VIEW IF EXISTS demand.v_daily_demand;

                DROP FUNCTION IF EXISTS coordination.release_reserved_bed_on_cancel(uuid, text);
                DROP FUNCTION IF EXISTS governance.acquire_chain_head(text, varchar);
                DROP FUNCTION IF EXISTS iam.current_user_has_permission(text, uuid);
                DROP FUNCTION IF EXISTS iam.has_coordinator_discovery_role();
                DROP FUNCTION IF EXISTS iam.is_active_oidc_user(uuid);
                DROP FUNCTION IF EXISTS iam.user_belongs_to_current_hospital(uuid);
                DROP FUNCTION IF EXISTS iam.current_oidc_subject();
                DROP FUNCTION IF EXISTS iam.current_region_uuid();
                DROP FUNCTION IF EXISTS iam.current_user_uuid();
                DROP FUNCTION IF EXISTS iam.current_hospital_uuid();
                DROP FUNCTION IF EXISTS iam.current_scope();

                ALTER TABLE governance.consent_records DISABLE ROW LEVEL SECURITY;
                ALTER TABLE governance.audit_logs DISABLE ROW LEVEL SECURITY;
                ALTER TABLE governance.sync_jobs DISABLE ROW LEVEL SECURITY;
                ALTER TABLE governance.integration_configs DISABLE ROW LEVEL SECURITY;
                ALTER TABLE regional.regional_snapshots DISABLE ROW LEVEL SECURITY;
                ALTER TABLE emergency.handover_records DISABLE ROW LEVEL SECURITY;
                ALTER TABLE emergency.dispatch_records DISABLE ROW LEVEL SECURITY;
                ALTER TABLE emergency.ambulance_gps_logs DISABLE ROW LEVEL SECURITY;
                ALTER TABLE emergency.ambulances DISABLE ROW LEVEL SECURITY;
                ALTER TABLE coordination.transfer_records DISABLE ROW LEVEL SECURITY;
                ALTER TABLE coordination.referral_requests DISABLE ROW LEVEL SECURITY;
                ALTER TABLE ai.what_if_scenarios DISABLE ROW LEVEL SECURITY;
                ALTER TABLE ai.admin_decisions DISABLE ROW LEVEL SECURITY;
                ALTER TABLE ai.recommendations DISABLE ROW LEVEL SECURITY;
                ALTER TABLE ai.shortage_alerts DISABLE ROW LEVEL SECURITY;
                ALTER TABLE ai.forecast_results DISABLE ROW LEVEL SECURITY;
                ALTER TABLE ai.forecast_runs DISABLE ROW LEVEL SECURITY;
                ALTER TABLE ai.model_versions DISABLE ROW LEVEL SECURITY;
                ALTER TABLE demand.capacity_gaps DISABLE ROW LEVEL SECURITY;
                ALTER TABLE demand.demand_records DISABLE ROW LEVEL SECURITY;
                ALTER TABLE resources.equipment_items DISABLE ROW LEVEL SECURITY;
                ALTER TABLE resources.bed_occupancy_logs DISABLE ROW LEVEL SECURITY;
                ALTER TABLE resources.beds DISABLE ROW LEVEL SECURITY;
                ALTER TABLE clinical_ops.encounters DISABLE ROW LEVEL SECURITY;
                ALTER TABLE clinical_ops.patients DISABLE ROW LEVEL SECURITY;
                ALTER TABLE workforce.staff_availability_logs DISABLE ROW LEVEL SECURITY;
                ALTER TABLE workforce.staff_schedules DISABLE ROW LEVEL SECURITY;
                ALTER TABLE workforce.staff_members DISABLE ROW LEVEL SECURITY;
                ALTER TABLE org.readiness_snapshots DISABLE ROW LEVEL SECURITY;
                ALTER TABLE org.hospital_services DISABLE ROW LEVEL SECURITY;
                ALTER TABLE org.departments DISABLE ROW LEVEL SECURITY;
                ALTER TABLE org.hospitals DISABLE ROW LEVEL SECURITY;
                ALTER TABLE org.organisations DISABLE ROW LEVEL SECURITY;
                ALTER TABLE iam.user_role_assignments DISABLE ROW LEVEL SECURITY;
                ALTER TABLE iam.users DISABLE ROW LEVEL SECURITY;

                ALTER TABLE coordination.transfer_records DROP CONSTRAINT IF EXISTS fk_transfer_records_referral_bed_match;
                ALTER TABLE coordination.referral_requests DROP CONSTRAINT IF EXISTS fk_referral_requests_target_bed;
                ALTER TABLE coordination.referral_requests DROP CONSTRAINT IF EXISTS uq_referral_requests_id_target_bed;
                """);
        }
    }
}
