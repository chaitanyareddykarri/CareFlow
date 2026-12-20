using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareFlow.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ai");

            migrationBuilder.EnsureSchema(
                name: "demand");

            migrationBuilder.EnsureSchema(
                name: "emergency");

            migrationBuilder.EnsureSchema(
                name: "governance");

            migrationBuilder.EnsureSchema(
                name: "resources");

            migrationBuilder.EnsureSchema(
                name: "org");

            migrationBuilder.EnsureSchema(
                name: "clinical_ops");

            migrationBuilder.EnsureSchema(
                name: "iam");

            migrationBuilder.EnsureSchema(
                name: "coordination");

            migrationBuilder.EnsureSchema(
                name: "regional");

            migrationBuilder.EnsureSchema(
                name: "workforce");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,")
                .Annotation("Npgsql:PostgresExtension:pgcrypto", ",,");

            migrationBuilder.CreateTable(
                name: "ailment_categories",
                schema: "demand",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    category_type = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ailment_categories", x => x.id);
                    table.CheckConstraint("ck_ailment_categories_type", "category_type IN ('Disease', 'Symptom')");
                });

            migrationBuilder.CreateTable(
                name: "bed_categories",
                schema: "resources",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    display_name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bed_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "model_versions",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    model_name = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: false),
                    mlflow_run_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    algorithm = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    dataset_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    mae = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: true),
                    wape = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: true),
                    bias = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_model_versions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "organisations",
                schema: "org",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    registration_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    org_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organisations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "permissions",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(96)", maxLength: 96, nullable: false),
                    module = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_permissions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "regions",
                schema: "regional",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    region_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    boundary_geojson = table.Column<string>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_regions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    scope_level = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_roles", x => x.id);
                    table.CheckConstraint("ck_roles_scope_level", "scope_level IN ('Platform', 'Region', 'Hospital', 'Dept')");
                });

            migrationBuilder.CreateTable(
                name: "users",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    oidc_subject = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "hospitals",
                schema: "org",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    organisation_id = table.Column<Guid>(type: "uuid", nullable: true),
                    region_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    facility_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    lat = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: true),
                    lng = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: true),
                    address = table.Column<string>(type: "jsonb", nullable: true),
                    is_verified = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_hospitals", x => x.id);
                    table.CheckConstraint("ck_hospitals_coords", "(lat IS NULL OR lat BETWEEN -90 AND 90) AND (lng IS NULL OR lng BETWEEN -180 AND 180)");
                    table.ForeignKey(
                        name: "fk_hospitals_organisation",
                        column: x => x.organisation_id,
                        principalSchema: "org",
                        principalTable: "organisations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hospitals_region",
                        column: x => x.region_id,
                        principalSchema: "regional",
                        principalTable: "regions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "regional_snapshots",
                schema: "regional",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    region_id = table.Column<Guid>(type: "uuid", nullable: false),
                    snapshot_date = table.Column<DateOnly>(type: "date", nullable: false),
                    total_hospitals = table.Column<int>(type: "integer", nullable: false),
                    total_available_beds = table.Column<int>(type: "integer", nullable: false),
                    aggregated_demand = table.Column<int>(type: "integer", nullable: false),
                    suppressed_small_cells = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_regional_snapshots", x => x.id);
                    table.CheckConstraint("ck_regional_snapshots_nonneg", "total_hospitals >= 0 AND total_available_beds >= 0 AND aggregated_demand >= 0");
                    table.ForeignKey(
                        name: "fk_regional_snapshots_region",
                        column: x => x.region_id,
                        principalSchema: "regional",
                        principalTable: "regions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "role_permissions",
                schema: "iam",
                columns: table => new
                {
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    permission_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_permissions", x => new { x.role_id, x.permission_id });
                    table.ForeignKey(
                        name: "fk_role_permissions_permission",
                        column: x => x.permission_id,
                        principalSchema: "iam",
                        principalTable: "permissions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_role_permissions_role",
                        column: x => x.role_id,
                        principalSchema: "iam",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ambulances",
                schema: "emergency",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    home_hospital_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vehicle_code = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    capability_tier = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    operational_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ambulances", x => x.id);
                    table.CheckConstraint("ck_ambulances_status", "operational_status IN ('Available', 'Dispatched', 'Maintenance', 'Offline')");
                    table.CheckConstraint("ck_ambulances_tier", "capability_tier IN ('BLS', 'ALS', 'MICU', 'Neonatal')");
                    table.ForeignKey(
                        name: "fk_ambulances_home_hospital",
                        column: x => x.home_hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "audit_logs",
                schema: "governance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    chain_partition_id = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false, computedColumnSql: "COALESCE(hospital_id::text, 'PLATFORM')", stored: true),
                    chain_seq = table.Column<long>(type: "bigint", nullable: false),
                    actor_type = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false, defaultValue: "User"),
                    actor_label = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    action = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    entity_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    entity_id = table.Column<Guid>(type: "uuid", nullable: true),
                    metadata = table.Column<string>(type: "jsonb", nullable: true),
                    metadata_jcs_sha256 = table.Column<string>(type: "char(64)", nullable: false),
                    hash_algo = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    hmac_key_version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    prev_entry_hash = table.Column<string>(type: "char(64)", nullable: false),
                    entry_hash = table.Column<string>(type: "char(64)", nullable: false),
                    occurred_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_audit_logs", x => x.id);
                    table.CheckConstraint("ck_audit_logs_actor_required", "(actor_type = 'User' AND actor_user_id IS NOT NULL) OR (actor_type IN ('SystemJob', 'ServiceIntegration', 'AnonymousAuth') AND actor_label IS NOT NULL)");
                    table.CheckConstraint("ck_audit_logs_actor_type", "actor_type IN ('User', 'SystemJob', 'ServiceIntegration', 'AnonymousAuth')");
                    table.CheckConstraint("ck_audit_logs_chain_seq", "chain_seq >= 1");
                    table.CheckConstraint("ck_audit_logs_hash_algo", "hash_algo IN ('SHA256', 'HMAC-SHA256')");
                    table.CheckConstraint("ck_audit_logs_hash_hex", "prev_entry_hash ~ '^[0-9a-f]{64}$' AND entry_hash ~ '^[0-9a-f]{64}$'");
                    table.ForeignKey(
                        name: "fk_audit_logs_actor_user",
                        column: x => x.actor_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_audit_logs_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                schema: "org",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    dept_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    category = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departments", x => x.id);
                    table.ForeignKey(
                        name: "fk_departments_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "forecast_runs",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    model_version_id = table.Column<Guid>(type: "uuid", nullable: true),
                    horizon_days = table.Column<int>(type: "integer", nullable: false),
                    forecast_scope = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    correlation_id = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    started_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    completed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_forecast_runs", x => x.id);
                    table.CheckConstraint("ck_forecast_runs_completed_after_start", "completed_at_utc IS NULL OR completed_at_utc >= started_at_utc");
                    table.CheckConstraint("ck_forecast_runs_horizon", "horizon_days BETWEEN 1 AND 90");
                    table.CheckConstraint("ck_forecast_runs_status", "status IN ('Queued', 'Running', 'Completed', 'Failed')");
                    table.ForeignKey(
                        name: "fk_forecast_runs_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_forecast_runs_model_version",
                        column: x => x.model_version_id,
                        principalSchema: "ai",
                        principalTable: "model_versions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "integration_configs",
                schema: "governance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    protocol = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    endpoint_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    allowed_cidrs = table.Column<string>(type: "jsonb", nullable: true),
                    secret_arn = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    is_enabled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_integration_configs", x => x.id);
                    table.CheckConstraint("ck_integration_protocol", "protocol IN ('FHIR_R4', 'HL7_V2', 'REST', 'Webhook', 'DICOM')");
                    table.ForeignKey(
                        name: "fk_integration_configs_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "patients",
                schema: "clinical_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    mrn_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    full_name_enc = table.Column<string>(type: "text", nullable: false),
                    patient_dek_wrapped = table.Column<byte[]>(type: "bytea", nullable: true),
                    enc_key_version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    dob_year = table.Column<int>(type: "integer", nullable: true),
                    sex = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    is_synthetic = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_anonymized = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    anonymized_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    legal_hold_until_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    legal_hold_reason = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_patients", x => x.id);
                    table.ForeignKey(
                        name: "fk_patients_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "readiness_snapshots",
                schema: "org",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    updated_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    readiness_state = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    available_beds = table.Column<int>(type: "integer", nullable: true),
                    constrained_reason = table.Column<string>(type: "text", nullable: true),
                    captured_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expires_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_readiness_snapshots", x => x.id);
                    table.CheckConstraint("ck_readiness_available_beds_nonneg", "available_beds IS NULL OR available_beds >= 0");
                    table.CheckConstraint("ck_readiness_expiry_after_capture", "expires_at_utc > captured_at_utc");
                    table.CheckConstraint("ck_readiness_state", "readiness_state IN ('Available', 'Constrained', 'Unavailable', 'Stale', 'Unverified')");
                    table.ForeignKey(
                        name: "fk_readiness_snapshots_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_readiness_snapshots_updated_by",
                        column: x => x.updated_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "what_if_scenarios",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    scenario_name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    tier = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    input_adjustments = table.Column<string>(type: "jsonb", nullable: false),
                    projected_outcomes = table.Column<string>(type: "jsonb", nullable: true),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_what_if_scenarios", x => x.id);
                    table.CheckConstraint("ck_what_if_tier", "tier IN ('BasicOperational', 'DigitalTwin')");
                    table.ForeignKey(
                        name: "fk_what_if_created_by",
                        column: x => x.created_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_what_if_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "beds",
                schema: "resources",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bed_category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bed_label = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_beds", x => x.id);
                    table.UniqueConstraint("uq_beds_hospital_id", x => new { x.hospital_id, x.id });
                    table.CheckConstraint("ck_beds_status", "status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')");
                    table.ForeignKey(
                        name: "fk_beds_category",
                        column: x => x.bed_category_id,
                        principalSchema: "resources",
                        principalTable: "bed_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_beds_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_beds_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "demand_records",
                schema: "demand",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ailment_category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    bucket_date = table.Column<DateOnly>(type: "date", nullable: false),
                    encounter_channel = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    visit_count = table.Column<int>(type: "integer", nullable: false),
                    admission_count = table.Column<int>(type: "integer", nullable: false),
                    source_type = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    is_verified_error = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_demand_records", x => x.id);
                    table.CheckConstraint("ck_demand_records_channel", "encounter_channel IN ('OPD', 'Inpatient', 'Emergency', 'Combined')");
                    table.CheckConstraint("ck_demand_records_non_negative", "visit_count >= 0 AND admission_count >= 0");
                    table.CheckConstraint("ck_demand_records_source_type", "source_type IN ('Manual', 'CSV', 'HIS_FHIR', 'HIS_HL7', 'Synthetic')");
                    table.ForeignKey(
                        name: "fk_demand_records_ailment",
                        column: x => x.ailment_category_id,
                        principalSchema: "demand",
                        principalTable: "ailment_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_demand_records_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_demand_records_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "equipment_items",
                schema: "resources",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    asset_tag = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    readiness_state = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    last_verified_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_equipment_items", x => x.id);
                    table.CheckConstraint("ck_equipment_items_readiness_state", "readiness_state IN ('Operational', 'Degraded', 'OutOfService', 'Maintenance')");
                    table.ForeignKey(
                        name: "fk_equipment_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_equipment_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "hospital_services",
                schema: "org",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    service_code = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    capability_level = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    availability_state = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    verified_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_hospital_services", x => x.id);
                    table.CheckConstraint("ck_hospital_services_availability", "availability_state IN ('Available', 'Limited', 'Unavailable')");
                    table.ForeignKey(
                        name: "fk_hospital_services_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_hospital_services_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_members",
                schema: "workforce",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    staff_code = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    role_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    specialty = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_staff_members", x => x.id);
                    table.ForeignKey(
                        name: "fk_staff_members_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_staff_members_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_staff_members_user",
                        column: x => x.user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_role_assignments",
                schema: "iam",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: true),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    region_id = table.Column<Guid>(type: "uuid", nullable: true),
                    assigned_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    expires_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_role_assignments", x => x.id);
                    table.CheckConstraint("ck_ura_expiry_after_assign", "expires_at_utc IS NULL OR expires_at_utc > assigned_at_utc");
                    table.ForeignKey(
                        name: "fk_ura_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ura_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ura_region",
                        column: x => x.region_id,
                        principalSchema: "regional",
                        principalTable: "regions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ura_role",
                        column: x => x.role_id,
                        principalSchema: "iam",
                        principalTable: "roles",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_ura_user",
                        column: x => x.user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "capacity_gaps",
                schema: "demand",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    forecast_run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_date = table.Column<DateOnly>(type: "date", nullable: false),
                    resource_type = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    projected_demand = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    available_capacity = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    gap_value = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_capacity_gaps", x => x.id);
                    table.ForeignKey(
                        name: "fk_capacity_gaps_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_capacity_gaps_forecast_run",
                        column: x => x.forecast_run_id,
                        principalSchema: "ai",
                        principalTable: "forecast_runs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_capacity_gaps_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "forecast_results",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    forecast_run_id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ailment_category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_date = table.Column<DateOnly>(type: "date", nullable: false),
                    predicted_mean = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    lower_p10 = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    upper_p90 = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    is_peak = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    anomaly_score = table.Column<decimal>(type: "numeric(6,4)", precision: 6, scale: 4, nullable: true),
                    low_confidence = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_forecast_results", x => x.id);
                    table.CheckConstraint("ck_forecast_results_bounds", "predicted_mean >= 0 AND (lower_p10 IS NULL OR (lower_p10 >= 0 AND lower_p10 <= predicted_mean)) AND (upper_p90 IS NULL OR upper_p90 >= predicted_mean)");
                    table.ForeignKey(
                        name: "fk_forecast_results_ailment",
                        column: x => x.ailment_category_id,
                        principalSchema: "demand",
                        principalTable: "ailment_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_forecast_results_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_forecast_results_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_forecast_results_run",
                        column: x => x.forecast_run_id,
                        principalSchema: "ai",
                        principalTable: "forecast_runs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "shortage_alerts",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: true),
                    forecast_run_id = table.Column<Guid>(type: "uuid", nullable: true),
                    alert_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    severity = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    message = table.Column<string>(type: "text", nullable: false),
                    triggered_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shortage_alerts", x => x.id);
                    table.CheckConstraint("ck_shortage_alerts_severity", "severity IN ('Low', 'Medium', 'High', 'Critical')");
                    table.CheckConstraint("ck_shortage_alerts_status", "status IN ('Active', 'Acknowledged', 'Resolved', 'Suppressed')");
                    table.CheckConstraint("ck_shortage_alerts_type", "alert_type IN ('BedShortage', 'StaffOverload', 'EquipmentShortage', 'OpdOverload', 'DemandSurge')");
                    table.ForeignKey(
                        name: "fk_shortage_alerts_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_shortage_alerts_forecast_run",
                        column: x => x.forecast_run_id,
                        principalSchema: "ai",
                        principalTable: "forecast_runs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_shortage_alerts_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sync_jobs",
                schema: "governance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    integration_config_id = table.Column<Guid>(type: "uuid", nullable: true),
                    job_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    records_accepted = table.Column<int>(type: "integer", nullable: false),
                    records_rejected = table.Column<int>(type: "integer", nullable: false),
                    quality_summary = table.Column<string>(type: "jsonb", nullable: true),
                    run_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sync_jobs", x => x.id);
                    table.CheckConstraint("ck_sync_jobs_counts", "records_accepted >= 0 AND records_rejected >= 0");
                    table.CheckConstraint("ck_sync_jobs_status", "status IN ('Queued', 'Running', 'Succeeded', 'PartialSuccess', 'Failed')");
                    table.ForeignKey(
                        name: "fk_sync_jobs_config",
                        column: x => x.integration_config_id,
                        principalSchema: "governance",
                        principalTable: "integration_configs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_sync_jobs_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "consent_records",
                schema: "governance",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_id = table.Column<Guid>(type: "uuid", nullable: true),
                    consent_scope = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    granted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    revoked_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_consent_records", x => x.id);
                    table.CheckConstraint("ck_consent_revoked_after_granted", "revoked_at_utc IS NULL OR revoked_at_utc >= granted_at_utc");
                    table.ForeignKey(
                        name: "fk_consent_records_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_consent_records_patient",
                        column: x => x.patient_id,
                        principalSchema: "clinical_ops",
                        principalTable: "patients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "encounters",
                schema: "clinical_ops",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    patient_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ailment_category_id = table.Column<Guid>(type: "uuid", nullable: true),
                    encounter_type = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    triage_level = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    arrived_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    admitted_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    discharged_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_encounters", x => x.id);
                    table.CheckConstraint("ck_encounters_admitted_after_arrived", "admitted_at_utc IS NULL OR admitted_at_utc >= arrived_at_utc");
                    table.CheckConstraint("ck_encounters_discharged_after", "discharged_at_utc IS NULL OR discharged_at_utc >= COALESCE(admitted_at_utc, arrived_at_utc)");
                    table.CheckConstraint("ck_encounters_inpatient_admitted", "encounter_type <> 'Inpatient' OR admitted_at_utc IS NOT NULL");
                    table.CheckConstraint("ck_encounters_triage_level", "triage_level IS NULL OR triage_level IN ('Resuscitation', 'Emergency', 'Urgent', 'SemiUrgent', 'NonUrgent')");
                    table.CheckConstraint("ck_encounters_type", "encounter_type IN ('OPD', 'Inpatient', 'Emergency')");
                    table.ForeignKey(
                        name: "fk_encounters_ailment",
                        column: x => x.ailment_category_id,
                        principalSchema: "demand",
                        principalTable: "ailment_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_encounters_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_encounters_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_encounters_patient",
                        column: x => x.patient_id,
                        principalSchema: "clinical_ops",
                        principalTable: "patients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_availability_logs",
                schema: "workforce",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    staff_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                    availability_state = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    active_patient_load = table.Column<int>(type: "integer", nullable: true),
                    recorded_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_staff_availability_logs", x => x.id);
                    table.CheckConstraint("ck_staff_avail_load_nonneg", "active_patient_load IS NULL OR active_patient_load >= 0");
                    table.CheckConstraint("ck_staff_avail_state", "availability_state IN ('OnDuty', 'Busy', 'OnBreak', 'OffDuty')");
                    table.ForeignKey(
                        name: "fk_staff_avail_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_staff_avail_staff",
                        column: x => x.staff_member_id,
                        principalSchema: "workforce",
                        principalTable: "staff_members",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_schedules",
                schema: "workforce",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    department_id = table.Column<Guid>(type: "uuid", nullable: false),
                    staff_member_id = table.Column<Guid>(type: "uuid", nullable: false),
                    shift_start_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    shift_end_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    shift_role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_staff_schedules", x => x.id);
                    table.CheckConstraint("ck_staff_schedules_window", "shift_end_utc > shift_start_utc");
                    table.ForeignKey(
                        name: "fk_staff_schedules_department",
                        column: x => x.department_id,
                        principalSchema: "org",
                        principalTable: "departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_staff_schedules_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_staff_schedules_staff",
                        column: x => x.staff_member_id,
                        principalSchema: "workforce",
                        principalTable: "staff_members",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recommendations",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    shortage_alert_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recommendation_type = table.Column<string>(type: "character varying(48)", maxLength: 48, nullable: false),
                    summary = table.Column<string>(type: "text", nullable: false),
                    rationale = table.Column<string>(type: "jsonb", nullable: true),
                    approval_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_recommendations", x => x.id);
                    table.CheckConstraint("ck_recommendations_approval_status", "approval_status IN ('Pending', 'Approved', 'Rejected', 'Superseded')");
                    table.ForeignKey(
                        name: "fk_recommendations_alert",
                        column: x => x.shortage_alert_id,
                        principalSchema: "ai",
                        principalTable: "shortage_alerts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_recommendations_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bed_occupancy_logs",
                schema: "resources",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bed_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    previous_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: true),
                    new_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    actor_type = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false, defaultValue: "User"),
                    changed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    changed_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bed_occupancy_logs", x => x.id);
                    table.CheckConstraint("ck_bed_occ_logs_actor_required", "actor_type <> 'User' OR changed_by IS NOT NULL");
                    table.CheckConstraint("ck_bed_occ_logs_actor_type", "actor_type IN ('User', 'System')");
                    table.CheckConstraint("ck_bed_occ_logs_new_status", "new_status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')");
                    table.CheckConstraint("ck_bed_occ_logs_prev_status", "previous_status IS NULL OR previous_status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')");
                    table.ForeignKey(
                        name: "fk_bed_occ_logs_bed",
                        column: x => x.bed_id,
                        principalSchema: "resources",
                        principalTable: "beds",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bed_occ_logs_changed_by",
                        column: x => x.changed_by,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bed_occ_logs_encounter",
                        column: x => x.encounter_id,
                        principalSchema: "clinical_ops",
                        principalTable: "encounters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_bed_occ_logs_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "referral_requests",
                schema: "coordination",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    encounter_id = table.Column<Guid>(type: "uuid", nullable: true),
                    required_dept_code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    urgency = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    clinical_summary_enc = table.Column<string>(type: "text", nullable: true),
                    enc_key_version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    confirmed_bed_id = table.Column<Guid>(type: "uuid", nullable: true),
                    confirmed_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    confirmed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    reservation_expires_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    reservation_released_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    under_review_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    under_review_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    rejected_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rejection_reason = table.Column<string>(type: "text", nullable: true),
                    cancelled_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cancelled_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    cancellation_reason = table.Column<string>(type: "text", nullable: true),
                    expires_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_referral_requests", x => x.id);
                    table.UniqueConstraint("uq_referral_requests_id_hospitals", x => new { x.id, x.source_hospital_id, x.target_hospital_id });
                    table.CheckConstraint("ck_referral_requests_acceptance_fields", "status <> 'AcceptedConfirmed' OR (confirmed_bed_id IS NOT NULL AND confirmed_by_user_id IS NOT NULL AND confirmed_at_utc IS NOT NULL)");
                    table.CheckConstraint("ck_referral_requests_diff_hospitals", "source_hospital_id <> target_hospital_id");
                    table.CheckConstraint("ck_referral_requests_status", "status IN ('PendingConfirmation', 'UnderReview', 'AcceptedConfirmed', 'Rejected', 'Expired', 'Cancelled')");
                    table.CheckConstraint("ck_referral_requests_urgency", "urgency IN ('Routine', 'Urgent', 'Critical', 'Emergency')");
                    table.ForeignKey(
                        name: "fk_referral_requests_cancelled_by",
                        column: x => x.cancelled_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_referral_requests_confirmed_by",
                        column: x => x.confirmed_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_referral_requests_encounter",
                        column: x => x.encounter_id,
                        principalSchema: "clinical_ops",
                        principalTable: "encounters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_referral_requests_rejected_by",
                        column: x => x.rejected_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_referral_requests_source_hospital",
                        column: x => x.source_hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_referral_requests_target_hospital",
                        column: x => x.target_hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_referral_requests_under_review_by",
                        column: x => x.under_review_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "admin_decisions",
                schema: "ai",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recommendation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    decided_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    chain_partition_id = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false, computedColumnSql: "hospital_id::text", stored: true),
                    chain_seq = table.Column<long>(type: "bigint", nullable: false),
                    decision = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    rationale = table.Column<string>(type: "text", nullable: false),
                    hash_algo = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    hmac_key_version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: true),
                    prev_entry_hash = table.Column<string>(type: "char(64)", nullable: false),
                    entry_hash = table.Column<string>(type: "char(64)", nullable: false),
                    decided_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_admin_decisions", x => x.id);
                    table.CheckConstraint("ck_admin_decisions_chain_seq", "chain_seq >= 1");
                    table.CheckConstraint("ck_admin_decisions_hash_algo", "hash_algo IN ('SHA256', 'HMAC-SHA256')");
                    table.CheckConstraint("ck_admin_decisions_hash_hex", "prev_entry_hash ~ '^[0-9a-f]{64}$' AND entry_hash ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_admin_decisions_value", "decision IN ('Approved', 'Rejected')");
                    table.ForeignKey(
                        name: "fk_admin_decisions_decided_by",
                        column: x => x.decided_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_admin_decisions_hospital",
                        column: x => x.hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_admin_decisions_recommendation",
                        column: x => x.recommendation_id,
                        principalSchema: "ai",
                        principalTable: "recommendations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "transfer_records",
                schema: "coordination",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    referral_request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    receiving_hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    confirmed_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    confirmed_bed_id = table.Column<Guid>(type: "uuid", nullable: false),
                    initiated_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    confirmed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    initiated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    in_transit_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    handover_pending_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    cancelled_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    cancellation_reason = table.Column<string>(type: "text", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transfer_records", x => x.id);
                    table.CheckConstraint("ck_transfer_records_completed_after_init", "completed_at_utc IS NULL OR completed_at_utc >= initiated_at_utc");
                    table.CheckConstraint("ck_transfer_records_diff_hospitals", "source_hospital_id <> receiving_hospital_id");
                    table.CheckConstraint("ck_transfer_records_status", "status IN ('Initiated', 'InTransit', 'HandoverPending', 'Completed', 'Cancelled')");
                    table.ForeignKey(
                        name: "fk_transfer_records_confirmed_by",
                        column: x => x.confirmed_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_transfer_records_initiated_by",
                        column: x => x.initiated_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_transfer_records_receiving_bed",
                        columns: x => new { x.receiving_hospital_id, x.confirmed_bed_id },
                        principalSchema: "resources",
                        principalTable: "beds",
                        principalColumns: new[] { "hospital_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_transfer_records_referral_hospitals",
                        columns: x => new { x.referral_request_id, x.source_hospital_id, x.receiving_hospital_id },
                        principalSchema: "coordination",
                        principalTable: "referral_requests",
                        principalColumns: new[] { "id", "source_hospital_id", "target_hospital_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dispatch_records",
                schema: "emergency",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ambulance_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transfer_record_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dispatched_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    source_hospital_id = table.Column<Guid>(type: "uuid", nullable: true),
                    receiving_hospital_id = table.Column<Guid>(type: "uuid", nullable: true),
                    dispatch_status = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                    eta_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    pre_arrival_sent_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dispatch_records", x => x.id);
                    table.CheckConstraint("ck_dispatch_status", "dispatch_status IN ('Requested', 'Dispatched', 'EnRoute', 'Arrived', 'HandedOver', 'Cancelled')");
                    table.ForeignKey(
                        name: "fk_dispatch_records_ambulance",
                        column: x => x.ambulance_id,
                        principalSchema: "emergency",
                        principalTable: "ambulances",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_dispatch_records_dispatched_by",
                        column: x => x.dispatched_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_dispatch_records_receiving_hospital",
                        column: x => x.receiving_hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_dispatch_records_source_hospital",
                        column: x => x.source_hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_dispatch_records_transfer",
                        column: x => x.transfer_record_id,
                        principalSchema: "coordination",
                        principalTable: "transfer_records",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ambulance_gps_logs",
                schema: "emergency",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ambulance_id = table.Column<Guid>(type: "uuid", nullable: false),
                    active_dispatch_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lat = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    lng = table.Column<decimal>(type: "numeric(9,6)", precision: 9, scale: 6, nullable: false),
                    recorded_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_ambulance_gps_logs", x => x.id);
                    table.CheckConstraint("ck_gps_coords", "lat BETWEEN -90 AND 90 AND lng BETWEEN -180 AND 180");
                    table.ForeignKey(
                        name: "fk_gps_logs_ambulance",
                        column: x => x.ambulance_id,
                        principalSchema: "emergency",
                        principalTable: "ambulances",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_gps_logs_dispatch",
                        column: x => x.active_dispatch_id,
                        principalSchema: "emergency",
                        principalTable: "dispatch_records",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "handover_records",
                schema: "emergency",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dispatch_record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    receiving_hospital_id = table.Column<Guid>(type: "uuid", nullable: false),
                    received_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    handover_notes_enc = table.Column<string>(type: "text", nullable: false),
                    enc_key_version = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    attachment_s3_key = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    handed_over_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_handover_records", x => x.id);
                    table.ForeignKey(
                        name: "fk_handover_records_dispatch",
                        column: x => x.dispatch_record_id,
                        principalSchema: "emergency",
                        principalTable: "dispatch_records",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_handover_records_received_by",
                        column: x => x.received_by_user_id,
                        principalSchema: "iam",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_handover_records_receiving_hospital",
                        column: x => x.receiving_hospital_id,
                        principalSchema: "org",
                        principalTable: "hospitals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_admin_decisions_decided_by_user_id",
                schema: "ai",
                table: "admin_decisions",
                column: "decided_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_admin_decisions_hospital_id",
                schema: "ai",
                table: "admin_decisions",
                column: "hospital_id");

            migrationBuilder.CreateIndex(
                name: "uq_admin_decisions_partition_entry",
                schema: "ai",
                table: "admin_decisions",
                columns: new[] { "chain_partition_id", "entry_hash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_admin_decisions_partition_prev",
                schema: "ai",
                table: "admin_decisions",
                columns: new[] { "chain_partition_id", "prev_entry_hash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_admin_decisions_partition_seq",
                schema: "ai",
                table: "admin_decisions",
                columns: new[] { "chain_partition_id", "chain_seq" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_admin_decisions_recommendation",
                schema: "ai",
                table: "admin_decisions",
                column: "recommendation_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_ailment_categories_code",
                schema: "demand",
                table: "ailment_categories",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ambulance_gps_logs_active_dispatch_id",
                schema: "emergency",
                table: "ambulance_gps_logs",
                column: "active_dispatch_id");

            migrationBuilder.CreateIndex(
                name: "ix_gps_logs_ambulance_recorded_desc",
                schema: "emergency",
                table: "ambulance_gps_logs",
                columns: new[] { "ambulance_id", "recorded_at_utc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_ambulances_home_hospital_id",
                schema: "emergency",
                table: "ambulances",
                column: "home_hospital_id");

            migrationBuilder.CreateIndex(
                name: "ix_ambulances_status",
                schema: "emergency",
                table: "ambulances",
                column: "operational_status");

            migrationBuilder.CreateIndex(
                name: "uq_ambulances_vehicle_code_active",
                schema: "emergency",
                table: "ambulances",
                column: "vehicle_code",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_audit_logs_actor_user_id",
                schema: "governance",
                table: "audit_logs",
                column: "actor_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_audit_logs_hosp_occurred_desc",
                schema: "governance",
                table: "audit_logs",
                columns: new[] { "hospital_id", "occurred_at_utc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "uq_audit_logs_partition_entry",
                schema: "governance",
                table: "audit_logs",
                columns: new[] { "chain_partition_id", "entry_hash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_audit_logs_partition_prev",
                schema: "governance",
                table: "audit_logs",
                columns: new[] { "chain_partition_id", "prev_entry_hash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_audit_logs_partition_seq",
                schema: "governance",
                table: "audit_logs",
                columns: new[] { "chain_partition_id", "chain_seq" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_bed_categories_code",
                schema: "resources",
                table: "bed_categories",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_bed_occupancy_logs_bed_id",
                schema: "resources",
                table: "bed_occupancy_logs",
                column: "bed_id");

            migrationBuilder.CreateIndex(
                name: "IX_bed_occupancy_logs_changed_by",
                schema: "resources",
                table: "bed_occupancy_logs",
                column: "changed_by");

            migrationBuilder.CreateIndex(
                name: "IX_bed_occupancy_logs_encounter_id",
                schema: "resources",
                table: "bed_occupancy_logs",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "ix_bed_occ_logs_hosp_changed_desc",
                schema: "resources",
                table: "bed_occupancy_logs",
                columns: new[] { "hospital_id", "changed_at_utc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_beds_bed_category_id",
                schema: "resources",
                table: "beds",
                column: "bed_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_beds_department_id",
                schema: "resources",
                table: "beds",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "uq_beds_hospital_label_active",
                schema: "resources",
                table: "beds",
                columns: new[] { "hospital_id", "bed_label" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_capacity_gaps_department_id",
                schema: "demand",
                table: "capacity_gaps",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_capacity_gaps_forecast_run_id",
                schema: "demand",
                table: "capacity_gaps",
                column: "forecast_run_id");

            migrationBuilder.CreateIndex(
                name: "ix_capacity_gaps_hosp_date",
                schema: "demand",
                table: "capacity_gaps",
                columns: new[] { "hospital_id", "target_date" });

            migrationBuilder.CreateIndex(
                name: "IX_consent_records_hospital_id",
                schema: "governance",
                table: "consent_records",
                column: "hospital_id");

            migrationBuilder.CreateIndex(
                name: "ix_consent_records_patient_scope",
                schema: "governance",
                table: "consent_records",
                columns: new[] { "patient_id", "consent_scope" });

            migrationBuilder.CreateIndex(
                name: "IX_demand_records_ailment_category_id",
                schema: "demand",
                table: "demand_records",
                column: "ailment_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_demand_records_department_id",
                schema: "demand",
                table: "demand_records",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_demand_records_hosp_date",
                schema: "demand",
                table: "demand_records",
                columns: new[] { "hospital_id", "bucket_date" });

            migrationBuilder.CreateIndex(
                name: "uq_demand_records_bucket",
                schema: "demand",
                table: "demand_records",
                columns: new[] { "hospital_id", "department_id", "ailment_category_id", "bucket_date", "encounter_channel" },
                unique: true,
                filter: "is_deleted = false")
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "uq_departments_hospital_code_active",
                schema: "org",
                table: "departments",
                columns: new[] { "hospital_id", "dept_code" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_dispatch_records_ambulance_id",
                schema: "emergency",
                table: "dispatch_records",
                column: "ambulance_id");

            migrationBuilder.CreateIndex(
                name: "IX_dispatch_records_dispatched_by_user_id",
                schema: "emergency",
                table: "dispatch_records",
                column: "dispatched_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_dispatch_records_receiving_hospital_id",
                schema: "emergency",
                table: "dispatch_records",
                column: "receiving_hospital_id");

            migrationBuilder.CreateIndex(
                name: "IX_dispatch_records_source_hospital_id",
                schema: "emergency",
                table: "dispatch_records",
                column: "source_hospital_id");

            migrationBuilder.CreateIndex(
                name: "ix_dispatch_records_status",
                schema: "emergency",
                table: "dispatch_records",
                column: "dispatch_status");

            migrationBuilder.CreateIndex(
                name: "uq_dispatch_records_active_transfer",
                schema: "emergency",
                table: "dispatch_records",
                column: "transfer_record_id",
                unique: true,
                filter: "transfer_record_id IS NOT NULL AND dispatch_status <> 'Cancelled'");

            migrationBuilder.CreateIndex(
                name: "IX_encounters_ailment_category_id",
                schema: "clinical_ops",
                table: "encounters",
                column: "ailment_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_encounters_department_id",
                schema: "clinical_ops",
                table: "encounters",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_encounters_patient_id",
                schema: "clinical_ops",
                table: "encounters",
                column: "patient_id");

            migrationBuilder.CreateIndex(
                name: "ix_encounters_hosp_arrived_desc",
                schema: "clinical_ops",
                table: "encounters",
                columns: new[] { "hospital_id", "arrived_at_utc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_equipment_items_department_id",
                schema: "resources",
                table: "equipment_items",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "uq_equipment_hospital_asset_active",
                schema: "resources",
                table: "equipment_items",
                columns: new[] { "hospital_id", "asset_tag" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_forecast_results_ailment_category_id",
                schema: "ai",
                table: "forecast_results",
                column: "ailment_category_id");

            migrationBuilder.CreateIndex(
                name: "IX_forecast_results_department_id",
                schema: "ai",
                table: "forecast_results",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_forecast_results_forecast_run_id",
                schema: "ai",
                table: "forecast_results",
                column: "forecast_run_id");

            migrationBuilder.CreateIndex(
                name: "ix_forecast_results_hosp_date",
                schema: "ai",
                table: "forecast_results",
                columns: new[] { "hospital_id", "target_date" });

            migrationBuilder.CreateIndex(
                name: "IX_forecast_runs_model_version_id",
                schema: "ai",
                table: "forecast_runs",
                column: "model_version_id");

            migrationBuilder.CreateIndex(
                name: "ix_forecast_runs_hosp_started_desc",
                schema: "ai",
                table: "forecast_runs",
                columns: new[] { "hospital_id", "started_at_utc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_handover_records_received_by_user_id",
                schema: "emergency",
                table: "handover_records",
                column: "received_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_handover_records_receiving_hospital_id",
                schema: "emergency",
                table: "handover_records",
                column: "receiving_hospital_id");

            migrationBuilder.CreateIndex(
                name: "uq_handover_records_dispatch",
                schema: "emergency",
                table: "handover_records",
                column: "dispatch_record_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hospital_services_department_id",
                schema: "org",
                table: "hospital_services",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospital_services_hosp_state",
                schema: "org",
                table: "hospital_services",
                columns: new[] { "hospital_id", "availability_state" });

            migrationBuilder.CreateIndex(
                name: "uq_hosp_services_dept_code_active",
                schema: "org",
                table: "hospital_services",
                columns: new[] { "hospital_id", "department_id", "service_code" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_hospitals_organisation_id",
                schema: "org",
                table: "hospitals",
                column: "organisation_id");

            migrationBuilder.CreateIndex(
                name: "ix_hospitals_coords",
                schema: "org",
                table: "hospitals",
                columns: new[] { "lat", "lng" });

            migrationBuilder.CreateIndex(
                name: "ix_hospitals_region",
                schema: "org",
                table: "hospitals",
                column: "region_id");

            migrationBuilder.CreateIndex(
                name: "uq_hospitals_facility_code_active",
                schema: "org",
                table: "hospitals",
                column: "facility_code",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "uq_integration_hosp_protocol_active",
                schema: "governance",
                table: "integration_configs",
                columns: new[] { "hospital_id", "protocol" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "uq_model_versions_name_run",
                schema: "ai",
                table: "model_versions",
                columns: new[] { "model_name", "mlflow_run_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_organisations_reg_code_active",
                schema: "org",
                table: "organisations",
                column: "registration_code",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "uq_patients_hospital_mrn_active",
                schema: "clinical_ops",
                table: "patients",
                columns: new[] { "hospital_id", "mrn_hash" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "uq_permissions_code",
                schema: "iam",
                table: "permissions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_readiness_snapshots_updated_by_user_id",
                schema: "org",
                table: "readiness_snapshots",
                column: "updated_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_readiness_snapshots_hosp_captured_desc",
                schema: "org",
                table: "readiness_snapshots",
                columns: new[] { "hospital_id", "captured_at_utc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_recommendations_hospital_id",
                schema: "ai",
                table: "recommendations",
                column: "hospital_id");

            migrationBuilder.CreateIndex(
                name: "IX_recommendations_shortage_alert_id",
                schema: "ai",
                table: "recommendations",
                column: "shortage_alert_id");

            migrationBuilder.CreateIndex(
                name: "IX_referral_requests_cancelled_by_user_id",
                schema: "coordination",
                table: "referral_requests",
                column: "cancelled_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_referral_requests_confirmed_by_user_id",
                schema: "coordination",
                table: "referral_requests",
                column: "confirmed_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_referral_requests_encounter_id",
                schema: "coordination",
                table: "referral_requests",
                column: "encounter_id");

            migrationBuilder.CreateIndex(
                name: "IX_referral_requests_rejected_by_user_id",
                schema: "coordination",
                table: "referral_requests",
                column: "rejected_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_referral_requests_source_hospital_id",
                schema: "coordination",
                table: "referral_requests",
                column: "source_hospital_id");

            migrationBuilder.CreateIndex(
                name: "IX_referral_requests_under_review_by_user_id",
                schema: "coordination",
                table: "referral_requests",
                column: "under_review_by_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_referral_requests_target_status",
                schema: "coordination",
                table: "referral_requests",
                columns: new[] { "target_hospital_id", "status" });

            migrationBuilder.CreateIndex(
                name: "uq_referral_requests_active_bed_hold",
                schema: "coordination",
                table: "referral_requests",
                column: "confirmed_bed_id",
                unique: true,
                filter: "confirmed_bed_id IS NOT NULL AND status = 'AcceptedConfirmed' AND reservation_released_at_utc IS NULL");

            migrationBuilder.CreateIndex(
                name: "uq_regional_snapshots_region_date",
                schema: "regional",
                table: "regional_snapshots",
                columns: new[] { "region_id", "snapshot_date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_regions_code",
                schema: "regional",
                table: "regions",
                column: "region_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_role_permissions_permission_id",
                schema: "iam",
                table: "role_permissions",
                column: "permission_id");

            migrationBuilder.CreateIndex(
                name: "uq_roles_code",
                schema: "iam",
                table: "roles",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_shortage_alerts_department_id",
                schema: "ai",
                table: "shortage_alerts",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_shortage_alerts_forecast_run_id",
                schema: "ai",
                table: "shortage_alerts",
                column: "forecast_run_id");

            migrationBuilder.CreateIndex(
                name: "ix_shortage_alerts_hosp_status_desc",
                schema: "ai",
                table: "shortage_alerts",
                columns: new[] { "hospital_id", "status", "triggered_at_utc" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "IX_staff_availability_logs_hospital_id",
                schema: "workforce",
                table: "staff_availability_logs",
                column: "hospital_id");

            migrationBuilder.CreateIndex(
                name: "ix_staff_avail_staff_recorded_desc",
                schema: "workforce",
                table: "staff_availability_logs",
                columns: new[] { "staff_member_id", "recorded_at_utc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_staff_members_department_id",
                schema: "workforce",
                table: "staff_members",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_members_user_id",
                schema: "workforce",
                table: "staff_members",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "uq_staff_members_hospital_code_active",
                schema: "workforce",
                table: "staff_members",
                columns: new[] { "hospital_id", "staff_code" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "uq_staff_members_hospital_user_active",
                schema: "workforce",
                table: "staff_members",
                columns: new[] { "hospital_id", "user_id" },
                unique: true,
                filter: "user_id IS NOT NULL AND is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_staff_schedules_department_id",
                schema: "workforce",
                table: "staff_schedules",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_staff_schedules_staff_member_id",
                schema: "workforce",
                table: "staff_schedules",
                column: "staff_member_id");

            migrationBuilder.CreateIndex(
                name: "ix_staff_schedules_hosp_start",
                schema: "workforce",
                table: "staff_schedules",
                columns: new[] { "hospital_id", "shift_start_utc" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_jobs_integration_config_id",
                schema: "governance",
                table: "sync_jobs",
                column: "integration_config_id");

            migrationBuilder.CreateIndex(
                name: "ix_sync_jobs_hosp_run_desc",
                schema: "governance",
                table: "sync_jobs",
                columns: new[] { "hospital_id", "run_at_utc" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "IX_transfer_records_confirmed_by_user_id",
                schema: "coordination",
                table: "transfer_records",
                column: "confirmed_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_transfer_records_initiated_by_user_id",
                schema: "coordination",
                table: "transfer_records",
                column: "initiated_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_transfer_records_receiving_hospital_id_confirmed_bed_id",
                schema: "coordination",
                table: "transfer_records",
                columns: new[] { "receiving_hospital_id", "confirmed_bed_id" });

            migrationBuilder.CreateIndex(
                name: "IX_transfer_records_referral_request_id_source_hospital_id_rec~",
                schema: "coordination",
                table: "transfer_records",
                columns: new[] { "referral_request_id", "source_hospital_id", "receiving_hospital_id" });

            migrationBuilder.CreateIndex(
                name: "uq_transfer_records_active_bed",
                schema: "coordination",
                table: "transfer_records",
                column: "confirmed_bed_id",
                unique: true,
                filter: "status IN ('Initiated', 'InTransit', 'HandoverPending')");

            migrationBuilder.CreateIndex(
                name: "uq_transfer_records_referral",
                schema: "coordination",
                table: "transfer_records",
                column: "referral_request_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_role_assignments_department_id",
                schema: "iam",
                table: "user_role_assignments",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_role_assignments_hospital_id",
                schema: "iam",
                table: "user_role_assignments",
                column: "hospital_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_role_assignments_region_id",
                schema: "iam",
                table: "user_role_assignments",
                column: "region_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_role_assignments_role_id",
                schema: "iam",
                table: "user_role_assignments",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "ix_ura_user_hospital",
                schema: "iam",
                table: "user_role_assignments",
                columns: new[] { "user_id", "hospital_id" });

            migrationBuilder.CreateIndex(
                name: "uq_ura_scoped_assignment",
                schema: "iam",
                table: "user_role_assignments",
                columns: new[] { "user_id", "role_id", "hospital_id", "department_id", "region_id" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "uq_users_email_active",
                schema: "iam",
                table: "users",
                column: "email",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "uq_users_oidc_subject_active",
                schema: "iam",
                table: "users",
                column: "oidc_subject",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_what_if_scenarios_created_by_user_id",
                schema: "ai",
                table: "what_if_scenarios",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_what_if_scenarios_hospital_id",
                schema: "ai",
                table: "what_if_scenarios",
                column: "hospital_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "admin_decisions",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "ambulance_gps_logs",
                schema: "emergency");

            migrationBuilder.DropTable(
                name: "audit_logs",
                schema: "governance");

            migrationBuilder.DropTable(
                name: "bed_occupancy_logs",
                schema: "resources");

            migrationBuilder.DropTable(
                name: "capacity_gaps",
                schema: "demand");

            migrationBuilder.DropTable(
                name: "consent_records",
                schema: "governance");

            migrationBuilder.DropTable(
                name: "demand_records",
                schema: "demand");

            migrationBuilder.DropTable(
                name: "equipment_items",
                schema: "resources");

            migrationBuilder.DropTable(
                name: "forecast_results",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "handover_records",
                schema: "emergency");

            migrationBuilder.DropTable(
                name: "hospital_services",
                schema: "org");

            migrationBuilder.DropTable(
                name: "readiness_snapshots",
                schema: "org");

            migrationBuilder.DropTable(
                name: "regional_snapshots",
                schema: "regional");

            migrationBuilder.DropTable(
                name: "role_permissions",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "staff_availability_logs",
                schema: "workforce");

            migrationBuilder.DropTable(
                name: "staff_schedules",
                schema: "workforce");

            migrationBuilder.DropTable(
                name: "sync_jobs",
                schema: "governance");

            migrationBuilder.DropTable(
                name: "user_role_assignments",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "what_if_scenarios",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "recommendations",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "dispatch_records",
                schema: "emergency");

            migrationBuilder.DropTable(
                name: "permissions",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "staff_members",
                schema: "workforce");

            migrationBuilder.DropTable(
                name: "integration_configs",
                schema: "governance");

            migrationBuilder.DropTable(
                name: "roles",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "shortage_alerts",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "ambulances",
                schema: "emergency");

            migrationBuilder.DropTable(
                name: "transfer_records",
                schema: "coordination");

            migrationBuilder.DropTable(
                name: "forecast_runs",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "beds",
                schema: "resources");

            migrationBuilder.DropTable(
                name: "referral_requests",
                schema: "coordination");

            migrationBuilder.DropTable(
                name: "model_versions",
                schema: "ai");

            migrationBuilder.DropTable(
                name: "bed_categories",
                schema: "resources");

            migrationBuilder.DropTable(
                name: "users",
                schema: "iam");

            migrationBuilder.DropTable(
                name: "encounters",
                schema: "clinical_ops");

            migrationBuilder.DropTable(
                name: "ailment_categories",
                schema: "demand");

            migrationBuilder.DropTable(
                name: "departments",
                schema: "org");

            migrationBuilder.DropTable(
                name: "patients",
                schema: "clinical_ops");

            migrationBuilder.DropTable(
                name: "hospitals",
                schema: "org");

            migrationBuilder.DropTable(
                name: "organisations",
                schema: "org");

            migrationBuilder.DropTable(
                name: "regions",
                schema: "regional");
        }
    }
}
