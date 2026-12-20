DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'governance') THEN
        CREATE SCHEMA governance;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS governance.__ef_migrations_history (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___ef_migrations_history" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'ai') THEN
            CREATE SCHEMA ai;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'demand') THEN
            CREATE SCHEMA demand;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'emergency') THEN
            CREATE SCHEMA emergency;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'governance') THEN
            CREATE SCHEMA governance;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'resources') THEN
            CREATE SCHEMA resources;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'org') THEN
            CREATE SCHEMA org;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'clinical_ops') THEN
            CREATE SCHEMA clinical_ops;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'iam') THEN
            CREATE SCHEMA iam;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'coordination') THEN
            CREATE SCHEMA coordination;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'regional') THEN
            CREATE SCHEMA regional;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'workforce') THEN
            CREATE SCHEMA workforce;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'iam') THEN
            CREATE SCHEMA iam;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE EXTENSION IF NOT EXISTS pg_trgm;
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'iam') THEN
            CREATE SCHEMA iam;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE EXTENSION IF NOT EXISTS pgcrypto;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE demand.ailment_categories (
        id uuid NOT NULL,
        code character varying(48) NOT NULL,
        name character varying(120) NOT NULL,
        category_type character varying(24) NOT NULL,
        CONSTRAINT pk_ailment_categories PRIMARY KEY (id),
        CONSTRAINT ck_ailment_categories_type CHECK (category_type IN ('Disease', 'Symptom'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE resources.bed_categories (
        id uuid NOT NULL,
        code character varying(32) NOT NULL,
        display_name character varying(80) NOT NULL,
        CONSTRAINT pk_bed_categories PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE ai.model_versions (
        id uuid NOT NULL,
        model_name character varying(96) NOT NULL,
        mlflow_run_id character varying(64) NOT NULL,
        algorithm character varying(48) NOT NULL,
        dataset_hash character varying(64) NOT NULL,
        mae numeric(10,4),
        wape numeric(10,4),
        bias numeric(10,4),
        is_active boolean NOT NULL DEFAULT FALSE,
        CONSTRAINT pk_model_versions PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE org.organisations (
        id uuid NOT NULL,
        name character varying(200) NOT NULL,
        registration_code character varying(64) NOT NULL,
        org_type character varying(40),
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_organisations PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE iam.permissions (
        id uuid NOT NULL,
        code character varying(96) NOT NULL,
        module character varying(48) NOT NULL,
        description text,
        CONSTRAINT pk_permissions PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE regional.regions (
        id uuid NOT NULL,
        region_code character varying(32) NOT NULL,
        name character varying(120) NOT NULL,
        boundary_geojson jsonb,
        CONSTRAINT pk_regions PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE iam.roles (
        id uuid NOT NULL,
        code character varying(64) NOT NULL,
        name character varying(100) NOT NULL,
        scope_level character varying(24) NOT NULL,
        CONSTRAINT pk_roles PRIMARY KEY (id),
        CONSTRAINT ck_roles_scope_level CHECK (scope_level IN ('Platform', 'Region', 'Hospital', 'Dept'))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE iam.users (
        id uuid NOT NULL,
        oidc_subject character varying(128) NOT NULL,
        email character varying(255) NOT NULL,
        full_name character varying(150) NOT NULL,
        is_active boolean NOT NULL DEFAULT TRUE,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_users PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE org.hospitals (
        id uuid NOT NULL,
        organisation_id uuid,
        region_id uuid NOT NULL,
        name character varying(200) NOT NULL,
        facility_code character varying(64) NOT NULL,
        lat numeric(9,6),
        lng numeric(9,6),
        address jsonb,
        is_verified boolean NOT NULL DEFAULT FALSE,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_hospitals PRIMARY KEY (id),
        CONSTRAINT ck_hospitals_coords CHECK ((lat IS NULL OR lat BETWEEN -90 AND 90) AND (lng IS NULL OR lng BETWEEN -180 AND 180)),
        CONSTRAINT fk_hospitals_organisation FOREIGN KEY (organisation_id) REFERENCES org.organisations (id) ON DELETE RESTRICT,
        CONSTRAINT fk_hospitals_region FOREIGN KEY (region_id) REFERENCES regional.regions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE regional.regional_snapshots (
        id uuid NOT NULL,
        region_id uuid NOT NULL,
        snapshot_date date NOT NULL,
        total_hospitals integer NOT NULL,
        total_available_beds integer NOT NULL,
        aggregated_demand integer NOT NULL,
        suppressed_small_cells boolean NOT NULL DEFAULT FALSE,
        CONSTRAINT pk_regional_snapshots PRIMARY KEY (id),
        CONSTRAINT ck_regional_snapshots_nonneg CHECK (total_hospitals >= 0 AND total_available_beds >= 0 AND aggregated_demand >= 0),
        CONSTRAINT fk_regional_snapshots_region FOREIGN KEY (region_id) REFERENCES regional.regions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE iam.role_permissions (
        role_id uuid NOT NULL,
        permission_id uuid NOT NULL,
        CONSTRAINT pk_role_permissions PRIMARY KEY (role_id, permission_id),
        CONSTRAINT fk_role_permissions_permission FOREIGN KEY (permission_id) REFERENCES iam.permissions (id) ON DELETE RESTRICT,
        CONSTRAINT fk_role_permissions_role FOREIGN KEY (role_id) REFERENCES iam.roles (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE emergency.ambulances (
        id uuid NOT NULL,
        home_hospital_id uuid,
        vehicle_code character varying(48) NOT NULL,
        capability_tier character varying(24) NOT NULL,
        operational_status character varying(24) NOT NULL,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_ambulances PRIMARY KEY (id),
        CONSTRAINT ck_ambulances_status CHECK (operational_status IN ('Available', 'Dispatched', 'Maintenance', 'Offline')),
        CONSTRAINT ck_ambulances_tier CHECK (capability_tier IN ('BLS', 'ALS', 'MICU', 'Neonatal')),
        CONSTRAINT fk_ambulances_home_hospital FOREIGN KEY (home_hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE governance.audit_logs (
        id uuid NOT NULL,
        hospital_id uuid,
        actor_user_id uuid,
        chain_partition_id character varying(40) GENERATED ALWAYS AS (COALESCE(hospital_id::text, 'PLATFORM')) STORED NOT NULL,
        chain_seq bigint NOT NULL,
        actor_type character varying(24) NOT NULL DEFAULT 'User',
        actor_label character varying(128),
        action character varying(64) NOT NULL,
        entity_type character varying(64) NOT NULL,
        entity_id uuid,
        metadata jsonb,
        metadata_jcs_sha256 char(64) NOT NULL,
        hash_algo character varying(24) NOT NULL,
        hmac_key_version character varying(32),
        prev_entry_hash char(64) NOT NULL,
        entry_hash char(64) NOT NULL,
        occurred_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_audit_logs PRIMARY KEY (id),
        CONSTRAINT ck_audit_logs_actor_required CHECK ((actor_type = 'User' AND actor_user_id IS NOT NULL) OR (actor_type IN ('SystemJob', 'ServiceIntegration', 'AnonymousAuth') AND actor_label IS NOT NULL)),
        CONSTRAINT ck_audit_logs_actor_type CHECK (actor_type IN ('User', 'SystemJob', 'ServiceIntegration', 'AnonymousAuth')),
        CONSTRAINT ck_audit_logs_chain_seq CHECK (chain_seq >= 1),
        CONSTRAINT ck_audit_logs_hash_algo CHECK (hash_algo IN ('SHA256', 'HMAC-SHA256')),
        CONSTRAINT ck_audit_logs_hash_hex CHECK (prev_entry_hash ~ '^[0-9a-f]{64}$' AND entry_hash ~ '^[0-9a-f]{64}$'),
        CONSTRAINT fk_audit_logs_actor_user FOREIGN KEY (actor_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_audit_logs_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE org.departments (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        name character varying(120) NOT NULL,
        dept_code character varying(32) NOT NULL,
        category character varying(48) NOT NULL,
        is_active boolean NOT NULL DEFAULT TRUE,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_departments PRIMARY KEY (id),
        CONSTRAINT fk_departments_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE ai.forecast_runs (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        model_version_id uuid,
        horizon_days integer NOT NULL,
        forecast_scope character varying(32) NOT NULL,
        status character varying(24) NOT NULL,
        correlation_id character varying(64) NOT NULL,
        started_at_utc timestamp with time zone NOT NULL,
        completed_at_utc timestamp with time zone,
        CONSTRAINT pk_forecast_runs PRIMARY KEY (id),
        CONSTRAINT ck_forecast_runs_completed_after_start CHECK (completed_at_utc IS NULL OR completed_at_utc >= started_at_utc),
        CONSTRAINT ck_forecast_runs_horizon CHECK (horizon_days BETWEEN 1 AND 90),
        CONSTRAINT ck_forecast_runs_status CHECK (status IN ('Queued', 'Running', 'Completed', 'Failed')),
        CONSTRAINT fk_forecast_runs_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_forecast_runs_model_version FOREIGN KEY (model_version_id) REFERENCES ai.model_versions (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE governance.integration_configs (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        protocol character varying(24) NOT NULL,
        endpoint_url character varying(500) NOT NULL,
        allowed_cidrs jsonb,
        secret_arn character varying(255),
        is_enabled boolean NOT NULL DEFAULT FALSE,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_integration_configs PRIMARY KEY (id),
        CONSTRAINT ck_integration_protocol CHECK (protocol IN ('FHIR_R4', 'HL7_V2', 'REST', 'Webhook', 'DICOM')),
        CONSTRAINT fk_integration_configs_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE clinical_ops.patients (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        mrn_hash character varying(128) NOT NULL,
        full_name_enc text NOT NULL,
        patient_dek_wrapped bytea,
        enc_key_version character varying(32) NOT NULL,
        dob_year integer,
        sex character varying(16),
        is_synthetic boolean NOT NULL DEFAULT TRUE,
        is_anonymized boolean NOT NULL DEFAULT FALSE,
        anonymized_at_utc timestamp with time zone,
        legal_hold_until_utc timestamp with time zone,
        legal_hold_reason character varying(128),
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_patients PRIMARY KEY (id),
        CONSTRAINT fk_patients_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE org.readiness_snapshots (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        updated_by_user_id uuid NOT NULL,
        readiness_state character varying(24) NOT NULL,
        available_beds integer,
        constrained_reason text,
        captured_at_utc timestamp with time zone NOT NULL,
        expires_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_readiness_snapshots PRIMARY KEY (id),
        CONSTRAINT ck_readiness_available_beds_nonneg CHECK (available_beds IS NULL OR available_beds >= 0),
        CONSTRAINT ck_readiness_expiry_after_capture CHECK (expires_at_utc > captured_at_utc),
        CONSTRAINT ck_readiness_state CHECK (readiness_state IN ('Available', 'Constrained', 'Unavailable', 'Stale', 'Unverified')),
        CONSTRAINT fk_readiness_snapshots_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_readiness_snapshots_updated_by FOREIGN KEY (updated_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE ai.what_if_scenarios (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        created_by_user_id uuid NOT NULL,
        scenario_name character varying(120) NOT NULL,
        tier character varying(24) NOT NULL,
        input_adjustments jsonb NOT NULL,
        projected_outcomes jsonb,
        created_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_what_if_scenarios PRIMARY KEY (id),
        CONSTRAINT ck_what_if_tier CHECK (tier IN ('BasicOperational', 'DigitalTwin')),
        CONSTRAINT fk_what_if_created_by FOREIGN KEY (created_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_what_if_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE resources.beds (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid NOT NULL,
        bed_category_id uuid NOT NULL,
        bed_label character varying(48) NOT NULL,
        status character varying(24) NOT NULL,
        updated_at_utc timestamp with time zone NOT NULL,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_beds PRIMARY KEY (id),
        CONSTRAINT uq_beds_hospital_id UNIQUE (hospital_id, id),
        CONSTRAINT ck_beds_status CHECK (status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')),
        CONSTRAINT fk_beds_category FOREIGN KEY (bed_category_id) REFERENCES resources.bed_categories (id) ON DELETE RESTRICT,
        CONSTRAINT fk_beds_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_beds_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE demand.demand_records (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid,
        ailment_category_id uuid,
        bucket_date date NOT NULL,
        encounter_channel character varying(24) NOT NULL,
        visit_count integer NOT NULL,
        admission_count integer NOT NULL,
        source_type character varying(24) NOT NULL,
        is_verified_error boolean NOT NULL DEFAULT FALSE,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_demand_records PRIMARY KEY (id),
        CONSTRAINT ck_demand_records_channel CHECK (encounter_channel IN ('OPD', 'Inpatient', 'Emergency', 'Combined')),
        CONSTRAINT ck_demand_records_non_negative CHECK (visit_count >= 0 AND admission_count >= 0),
        CONSTRAINT ck_demand_records_source_type CHECK (source_type IN ('Manual', 'CSV', 'HIS_FHIR', 'HIS_HL7', 'Synthetic')),
        CONSTRAINT fk_demand_records_ailment FOREIGN KEY (ailment_category_id) REFERENCES demand.ailment_categories (id) ON DELETE RESTRICT,
        CONSTRAINT fk_demand_records_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_demand_records_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE resources.equipment_items (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid NOT NULL,
        equipment_type character varying(64) NOT NULL,
        asset_tag character varying(64) NOT NULL,
        readiness_state character varying(24) NOT NULL,
        last_verified_utc timestamp with time zone NOT NULL,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_equipment_items PRIMARY KEY (id),
        CONSTRAINT ck_equipment_items_readiness_state CHECK (readiness_state IN ('Operational', 'Degraded', 'OutOfService', 'Maintenance')),
        CONSTRAINT fk_equipment_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_equipment_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE org.hospital_services (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid NOT NULL,
        service_code character varying(48) NOT NULL,
        capability_level character varying(32),
        availability_state character varying(24) NOT NULL,
        verified_at_utc timestamp with time zone,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_hospital_services PRIMARY KEY (id),
        CONSTRAINT ck_hospital_services_availability CHECK (availability_state IN ('Available', 'Limited', 'Unavailable')),
        CONSTRAINT fk_hospital_services_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_hospital_services_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE workforce.staff_members (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid NOT NULL,
        user_id uuid,
        staff_code character varying(48) NOT NULL,
        role_type character varying(32) NOT NULL,
        specialty character varying(80),
        is_active boolean NOT NULL DEFAULT TRUE,
        is_deleted boolean NOT NULL DEFAULT FALSE,
        deleted_at_utc timestamp with time zone,
        deleted_by uuid,
        CONSTRAINT pk_staff_members PRIMARY KEY (id),
        CONSTRAINT fk_staff_members_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_staff_members_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_staff_members_user FOREIGN KEY (user_id) REFERENCES iam.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE iam.user_role_assignments (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        role_id uuid NOT NULL,
        hospital_id uuid,
        department_id uuid,
        region_id uuid,
        assigned_at_utc timestamp with time zone NOT NULL,
        expires_at_utc timestamp with time zone,
        CONSTRAINT pk_user_role_assignments PRIMARY KEY (id),
        CONSTRAINT ck_ura_expiry_after_assign CHECK (expires_at_utc IS NULL OR expires_at_utc > assigned_at_utc),
        CONSTRAINT fk_ura_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_ura_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_ura_region FOREIGN KEY (region_id) REFERENCES regional.regions (id) ON DELETE RESTRICT,
        CONSTRAINT fk_ura_role FOREIGN KEY (role_id) REFERENCES iam.roles (id) ON DELETE RESTRICT,
        CONSTRAINT fk_ura_user FOREIGN KEY (user_id) REFERENCES iam.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE demand.capacity_gaps (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid,
        forecast_run_id uuid NOT NULL,
        target_date date NOT NULL,
        resource_type character varying(24) NOT NULL,
        projected_demand numeric(10,2) NOT NULL,
        available_capacity numeric(10,2) NOT NULL,
        gap_value numeric(10,2) NOT NULL,
        CONSTRAINT pk_capacity_gaps PRIMARY KEY (id),
        CONSTRAINT fk_capacity_gaps_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_capacity_gaps_forecast_run FOREIGN KEY (forecast_run_id) REFERENCES ai.forecast_runs (id) ON DELETE RESTRICT,
        CONSTRAINT fk_capacity_gaps_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE ai.forecast_results (
        id uuid NOT NULL,
        forecast_run_id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid,
        ailment_category_id uuid,
        target_date date NOT NULL,
        predicted_mean numeric(10,2) NOT NULL,
        lower_p10 numeric(10,2),
        upper_p90 numeric(10,2),
        is_peak boolean NOT NULL DEFAULT FALSE,
        anomaly_score numeric(6,4),
        low_confidence boolean NOT NULL DEFAULT FALSE,
        CONSTRAINT pk_forecast_results PRIMARY KEY (id),
        CONSTRAINT ck_forecast_results_bounds CHECK (predicted_mean >= 0 AND (lower_p10 IS NULL OR (lower_p10 >= 0 AND lower_p10 <= predicted_mean)) AND (upper_p90 IS NULL OR upper_p90 >= predicted_mean)),
        CONSTRAINT fk_forecast_results_ailment FOREIGN KEY (ailment_category_id) REFERENCES demand.ailment_categories (id) ON DELETE RESTRICT,
        CONSTRAINT fk_forecast_results_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_forecast_results_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_forecast_results_run FOREIGN KEY (forecast_run_id) REFERENCES ai.forecast_runs (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE ai.shortage_alerts (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid,
        forecast_run_id uuid,
        alert_type character varying(32) NOT NULL,
        severity character varying(16) NOT NULL,
        status character varying(24) NOT NULL,
        message text NOT NULL,
        triggered_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_shortage_alerts PRIMARY KEY (id),
        CONSTRAINT ck_shortage_alerts_severity CHECK (severity IN ('Low', 'Medium', 'High', 'Critical')),
        CONSTRAINT ck_shortage_alerts_status CHECK (status IN ('Active', 'Acknowledged', 'Resolved', 'Suppressed')),
        CONSTRAINT ck_shortage_alerts_type CHECK (alert_type IN ('BedShortage', 'StaffOverload', 'EquipmentShortage', 'OpdOverload', 'DemandSurge')),
        CONSTRAINT fk_shortage_alerts_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_shortage_alerts_forecast_run FOREIGN KEY (forecast_run_id) REFERENCES ai.forecast_runs (id) ON DELETE RESTRICT,
        CONSTRAINT fk_shortage_alerts_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE governance.sync_jobs (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        integration_config_id uuid,
        job_type character varying(32) NOT NULL,
        status character varying(24) NOT NULL,
        records_accepted integer NOT NULL,
        records_rejected integer NOT NULL,
        quality_summary jsonb,
        run_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_sync_jobs PRIMARY KEY (id),
        CONSTRAINT ck_sync_jobs_counts CHECK (records_accepted >= 0 AND records_rejected >= 0),
        CONSTRAINT ck_sync_jobs_status CHECK (status IN ('Queued', 'Running', 'Succeeded', 'PartialSuccess', 'Failed')),
        CONSTRAINT fk_sync_jobs_config FOREIGN KEY (integration_config_id) REFERENCES governance.integration_configs (id) ON DELETE RESTRICT,
        CONSTRAINT fk_sync_jobs_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE governance.consent_records (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        patient_id uuid,
        consent_scope character varying(48) NOT NULL,
        granted_at_utc timestamp with time zone NOT NULL,
        revoked_at_utc timestamp with time zone,
        CONSTRAINT pk_consent_records PRIMARY KEY (id),
        CONSTRAINT ck_consent_revoked_after_granted CHECK (revoked_at_utc IS NULL OR revoked_at_utc >= granted_at_utc),
        CONSTRAINT fk_consent_records_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_consent_records_patient FOREIGN KEY (patient_id) REFERENCES clinical_ops.patients (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE clinical_ops.encounters (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid NOT NULL,
        patient_id uuid NOT NULL,
        ailment_category_id uuid,
        encounter_type character varying(24) NOT NULL,
        triage_level character varying(16),
        arrived_at_utc timestamp with time zone NOT NULL,
        admitted_at_utc timestamp with time zone,
        discharged_at_utc timestamp with time zone,
        CONSTRAINT pk_encounters PRIMARY KEY (id),
        CONSTRAINT ck_encounters_admitted_after_arrived CHECK (admitted_at_utc IS NULL OR admitted_at_utc >= arrived_at_utc),
        CONSTRAINT ck_encounters_discharged_after CHECK (discharged_at_utc IS NULL OR discharged_at_utc >= COALESCE(admitted_at_utc, arrived_at_utc)),
        CONSTRAINT ck_encounters_inpatient_admitted CHECK (encounter_type <> 'Inpatient' OR admitted_at_utc IS NOT NULL),
        CONSTRAINT ck_encounters_triage_level CHECK (triage_level IS NULL OR triage_level IN ('Resuscitation', 'Emergency', 'Urgent', 'SemiUrgent', 'NonUrgent')),
        CONSTRAINT ck_encounters_type CHECK (encounter_type IN ('OPD', 'Inpatient', 'Emergency')),
        CONSTRAINT fk_encounters_ailment FOREIGN KEY (ailment_category_id) REFERENCES demand.ailment_categories (id) ON DELETE RESTRICT,
        CONSTRAINT fk_encounters_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_encounters_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_encounters_patient FOREIGN KEY (patient_id) REFERENCES clinical_ops.patients (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE workforce.staff_availability_logs (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        staff_member_id uuid NOT NULL,
        availability_state character varying(24) NOT NULL,
        active_patient_load integer,
        recorded_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_staff_availability_logs PRIMARY KEY (id),
        CONSTRAINT ck_staff_avail_load_nonneg CHECK (active_patient_load IS NULL OR active_patient_load >= 0),
        CONSTRAINT ck_staff_avail_state CHECK (availability_state IN ('OnDuty', 'Busy', 'OnBreak', 'OffDuty')),
        CONSTRAINT fk_staff_avail_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_staff_avail_staff FOREIGN KEY (staff_member_id) REFERENCES workforce.staff_members (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE workforce.staff_schedules (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        department_id uuid NOT NULL,
        staff_member_id uuid NOT NULL,
        shift_start_utc timestamp with time zone NOT NULL,
        shift_end_utc timestamp with time zone NOT NULL,
        shift_role character varying(32),
        CONSTRAINT pk_staff_schedules PRIMARY KEY (id),
        CONSTRAINT ck_staff_schedules_window CHECK (shift_end_utc > shift_start_utc),
        CONSTRAINT fk_staff_schedules_department FOREIGN KEY (department_id) REFERENCES org.departments (id) ON DELETE RESTRICT,
        CONSTRAINT fk_staff_schedules_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_staff_schedules_staff FOREIGN KEY (staff_member_id) REFERENCES workforce.staff_members (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE ai.recommendations (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        shortage_alert_id uuid,
        recommendation_type character varying(48) NOT NULL,
        summary text NOT NULL,
        rationale jsonb,
        approval_status character varying(24) NOT NULL,
        CONSTRAINT pk_recommendations PRIMARY KEY (id),
        CONSTRAINT ck_recommendations_approval_status CHECK (approval_status IN ('Pending', 'Approved', 'Rejected', 'Superseded')),
        CONSTRAINT fk_recommendations_alert FOREIGN KEY (shortage_alert_id) REFERENCES ai.shortage_alerts (id) ON DELETE RESTRICT,
        CONSTRAINT fk_recommendations_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE resources.bed_occupancy_logs (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        bed_id uuid NOT NULL,
        encounter_id uuid,
        previous_status character varying(24),
        new_status character varying(24) NOT NULL,
        actor_type character varying(16) NOT NULL DEFAULT 'User',
        changed_at_utc timestamp with time zone NOT NULL,
        changed_by uuid,
        CONSTRAINT pk_bed_occupancy_logs PRIMARY KEY (id),
        CONSTRAINT ck_bed_occ_logs_actor_required CHECK (actor_type <> 'User' OR changed_by IS NOT NULL),
        CONSTRAINT ck_bed_occ_logs_actor_type CHECK (actor_type IN ('User', 'System')),
        CONSTRAINT ck_bed_occ_logs_new_status CHECK (new_status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')),
        CONSTRAINT ck_bed_occ_logs_prev_status CHECK (previous_status IS NULL OR previous_status IN ('Available', 'Reserved', 'Occupied', 'Maintenance')),
        CONSTRAINT fk_bed_occ_logs_bed FOREIGN KEY (bed_id) REFERENCES resources.beds (id) ON DELETE RESTRICT,
        CONSTRAINT fk_bed_occ_logs_changed_by FOREIGN KEY (changed_by) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_bed_occ_logs_encounter FOREIGN KEY (encounter_id) REFERENCES clinical_ops.encounters (id) ON DELETE RESTRICT,
        CONSTRAINT fk_bed_occ_logs_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE coordination.referral_requests (
        id uuid NOT NULL,
        source_hospital_id uuid NOT NULL,
        target_hospital_id uuid NOT NULL,
        encounter_id uuid,
        required_dept_code character varying(32) NOT NULL,
        urgency character varying(24) NOT NULL,
        status character varying(32) NOT NULL,
        clinical_summary_enc text,
        enc_key_version character varying(32),
        confirmed_bed_id uuid,
        confirmed_by_user_id uuid,
        confirmed_at_utc timestamp with time zone,
        reservation_expires_at_utc timestamp with time zone,
        reservation_released_at_utc timestamp with time zone,
        under_review_by_user_id uuid,
        under_review_at_utc timestamp with time zone,
        rejected_by_user_id uuid,
        rejection_reason text,
        cancelled_by_user_id uuid,
        cancelled_at_utc timestamp with time zone,
        cancellation_reason text,
        expires_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_referral_requests PRIMARY KEY (id),
        CONSTRAINT uq_referral_requests_id_hospitals UNIQUE (id, source_hospital_id, target_hospital_id),
        CONSTRAINT ck_referral_requests_acceptance_fields CHECK (status <> 'AcceptedConfirmed' OR (confirmed_bed_id IS NOT NULL AND confirmed_by_user_id IS NOT NULL AND confirmed_at_utc IS NOT NULL)),
        CONSTRAINT ck_referral_requests_diff_hospitals CHECK (source_hospital_id <> target_hospital_id),
        CONSTRAINT ck_referral_requests_status CHECK (status IN ('PendingConfirmation', 'UnderReview', 'AcceptedConfirmed', 'Rejected', 'Expired', 'Cancelled')),
        CONSTRAINT ck_referral_requests_urgency CHECK (urgency IN ('Routine', 'Urgent', 'Critical', 'Emergency')),
        CONSTRAINT fk_referral_requests_cancelled_by FOREIGN KEY (cancelled_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_referral_requests_confirmed_by FOREIGN KEY (confirmed_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_referral_requests_encounter FOREIGN KEY (encounter_id) REFERENCES clinical_ops.encounters (id) ON DELETE RESTRICT,
        CONSTRAINT fk_referral_requests_rejected_by FOREIGN KEY (rejected_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_referral_requests_source_hospital FOREIGN KEY (source_hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_referral_requests_target_hospital FOREIGN KEY (target_hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_referral_requests_under_review_by FOREIGN KEY (under_review_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE ai.admin_decisions (
        id uuid NOT NULL,
        hospital_id uuid NOT NULL,
        recommendation_id uuid NOT NULL,
        decided_by_user_id uuid NOT NULL,
        chain_partition_id character varying(40) GENERATED ALWAYS AS (hospital_id::text) STORED NOT NULL,
        chain_seq bigint NOT NULL,
        decision character varying(24) NOT NULL,
        rationale text NOT NULL,
        hash_algo character varying(24) NOT NULL,
        hmac_key_version character varying(32),
        prev_entry_hash char(64) NOT NULL,
        entry_hash char(64) NOT NULL,
        decided_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_admin_decisions PRIMARY KEY (id),
        CONSTRAINT ck_admin_decisions_chain_seq CHECK (chain_seq >= 1),
        CONSTRAINT ck_admin_decisions_hash_algo CHECK (hash_algo IN ('SHA256', 'HMAC-SHA256')),
        CONSTRAINT ck_admin_decisions_hash_hex CHECK (prev_entry_hash ~ '^[0-9a-f]{64}$' AND entry_hash ~ '^[0-9a-f]{64}$'),
        CONSTRAINT ck_admin_decisions_value CHECK (decision IN ('Approved', 'Rejected')),
        CONSTRAINT fk_admin_decisions_decided_by FOREIGN KEY (decided_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_admin_decisions_hospital FOREIGN KEY (hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_admin_decisions_recommendation FOREIGN KEY (recommendation_id) REFERENCES ai.recommendations (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE coordination.transfer_records (
        id uuid NOT NULL,
        referral_request_id uuid NOT NULL,
        source_hospital_id uuid NOT NULL,
        receiving_hospital_id uuid NOT NULL,
        confirmed_by_user_id uuid NOT NULL,
        confirmed_bed_id uuid NOT NULL,
        initiated_by_user_id uuid NOT NULL,
        status character varying(24) NOT NULL,
        confirmed_at_utc timestamp with time zone NOT NULL,
        initiated_at_utc timestamp with time zone NOT NULL,
        in_transit_at_utc timestamp with time zone,
        handover_pending_at_utc timestamp with time zone,
        completed_at_utc timestamp with time zone,
        cancelled_at_utc timestamp with time zone,
        cancellation_reason text,
        CONSTRAINT pk_transfer_records PRIMARY KEY (id),
        CONSTRAINT ck_transfer_records_completed_after_init CHECK (completed_at_utc IS NULL OR completed_at_utc >= initiated_at_utc),
        CONSTRAINT ck_transfer_records_diff_hospitals CHECK (source_hospital_id <> receiving_hospital_id),
        CONSTRAINT ck_transfer_records_status CHECK (status IN ('Initiated', 'InTransit', 'HandoverPending', 'Completed', 'Cancelled')),
        CONSTRAINT fk_transfer_records_confirmed_by FOREIGN KEY (confirmed_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_transfer_records_initiated_by FOREIGN KEY (initiated_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_transfer_records_receiving_bed FOREIGN KEY (receiving_hospital_id, confirmed_bed_id) REFERENCES resources.beds (hospital_id, id) ON DELETE RESTRICT,
        CONSTRAINT fk_transfer_records_referral_hospitals FOREIGN KEY (referral_request_id, source_hospital_id, receiving_hospital_id) REFERENCES coordination.referral_requests (id, source_hospital_id, target_hospital_id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE emergency.dispatch_records (
        id uuid NOT NULL,
        ambulance_id uuid NOT NULL,
        transfer_record_id uuid,
        dispatched_by_user_id uuid NOT NULL,
        source_hospital_id uuid,
        receiving_hospital_id uuid,
        dispatch_status character varying(24) NOT NULL,
        eta_utc timestamp with time zone,
        pre_arrival_sent_at_utc timestamp with time zone,
        CONSTRAINT pk_dispatch_records PRIMARY KEY (id),
        CONSTRAINT ck_dispatch_status CHECK (dispatch_status IN ('Requested', 'Dispatched', 'EnRoute', 'Arrived', 'HandedOver', 'Cancelled')),
        CONSTRAINT fk_dispatch_records_ambulance FOREIGN KEY (ambulance_id) REFERENCES emergency.ambulances (id) ON DELETE RESTRICT,
        CONSTRAINT fk_dispatch_records_dispatched_by FOREIGN KEY (dispatched_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_dispatch_records_receiving_hospital FOREIGN KEY (receiving_hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_dispatch_records_source_hospital FOREIGN KEY (source_hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT,
        CONSTRAINT fk_dispatch_records_transfer FOREIGN KEY (transfer_record_id) REFERENCES coordination.transfer_records (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE emergency.ambulance_gps_logs (
        id uuid NOT NULL,
        ambulance_id uuid NOT NULL,
        active_dispatch_id uuid,
        lat numeric(9,6) NOT NULL,
        lng numeric(9,6) NOT NULL,
        recorded_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_ambulance_gps_logs PRIMARY KEY (id),
        CONSTRAINT ck_gps_coords CHECK (lat BETWEEN -90 AND 90 AND lng BETWEEN -180 AND 180),
        CONSTRAINT fk_gps_logs_ambulance FOREIGN KEY (ambulance_id) REFERENCES emergency.ambulances (id) ON DELETE RESTRICT,
        CONSTRAINT fk_gps_logs_dispatch FOREIGN KEY (active_dispatch_id) REFERENCES emergency.dispatch_records (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE TABLE emergency.handover_records (
        id uuid NOT NULL,
        dispatch_record_id uuid NOT NULL,
        receiving_hospital_id uuid NOT NULL,
        received_by_user_id uuid NOT NULL,
        handover_notes_enc text NOT NULL,
        enc_key_version character varying(32) NOT NULL,
        attachment_s3_key character varying(255),
        handed_over_at_utc timestamp with time zone NOT NULL,
        CONSTRAINT pk_handover_records PRIMARY KEY (id),
        CONSTRAINT fk_handover_records_dispatch FOREIGN KEY (dispatch_record_id) REFERENCES emergency.dispatch_records (id) ON DELETE RESTRICT,
        CONSTRAINT fk_handover_records_received_by FOREIGN KEY (received_by_user_id) REFERENCES iam.users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_handover_records_receiving_hospital FOREIGN KEY (receiving_hospital_id) REFERENCES org.hospitals (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_admin_decisions_decided_by_user_id" ON ai.admin_decisions (decided_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_admin_decisions_hospital_id" ON ai.admin_decisions (hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_admin_decisions_partition_entry ON ai.admin_decisions (chain_partition_id, entry_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_admin_decisions_partition_prev ON ai.admin_decisions (chain_partition_id, prev_entry_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_admin_decisions_partition_seq ON ai.admin_decisions (chain_partition_id, chain_seq);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_admin_decisions_recommendation ON ai.admin_decisions (recommendation_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_ailment_categories_code ON demand.ailment_categories (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_ambulance_gps_logs_active_dispatch_id" ON emergency.ambulance_gps_logs (active_dispatch_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_gps_logs_ambulance_recorded_desc ON emergency.ambulance_gps_logs (ambulance_id, recorded_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_ambulances_home_hospital_id" ON emergency.ambulances (home_hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_ambulances_status ON emergency.ambulances (operational_status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_ambulances_vehicle_code_active ON emergency.ambulances (vehicle_code) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_audit_logs_actor_user_id" ON governance.audit_logs (actor_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_audit_logs_hosp_occurred_desc ON governance.audit_logs (hospital_id, occurred_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_audit_logs_partition_entry ON governance.audit_logs (chain_partition_id, entry_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_audit_logs_partition_prev ON governance.audit_logs (chain_partition_id, prev_entry_hash);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_audit_logs_partition_seq ON governance.audit_logs (chain_partition_id, chain_seq);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_bed_categories_code ON resources.bed_categories (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_bed_occupancy_logs_bed_id" ON resources.bed_occupancy_logs (bed_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_bed_occupancy_logs_changed_by" ON resources.bed_occupancy_logs (changed_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_bed_occupancy_logs_encounter_id" ON resources.bed_occupancy_logs (encounter_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_bed_occ_logs_hosp_changed_desc ON resources.bed_occupancy_logs (hospital_id, changed_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_beds_bed_category_id" ON resources.beds (bed_category_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_beds_department_id" ON resources.beds (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_beds_hospital_label_active ON resources.beds (hospital_id, bed_label) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_capacity_gaps_department_id" ON demand.capacity_gaps (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_capacity_gaps_forecast_run_id" ON demand.capacity_gaps (forecast_run_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_capacity_gaps_hosp_date ON demand.capacity_gaps (hospital_id, target_date);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_consent_records_hospital_id" ON governance.consent_records (hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_consent_records_patient_scope ON governance.consent_records (patient_id, consent_scope);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_demand_records_ailment_category_id" ON demand.demand_records (ailment_category_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_demand_records_department_id" ON demand.demand_records (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_demand_records_hosp_date ON demand.demand_records (hospital_id, bucket_date);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_demand_records_bucket ON demand.demand_records (hospital_id, department_id, ailment_category_id, bucket_date, encounter_channel) NULLS NOT DISTINCT WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_departments_hospital_code_active ON org.departments (hospital_id, dept_code) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_dispatch_records_ambulance_id" ON emergency.dispatch_records (ambulance_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_dispatch_records_dispatched_by_user_id" ON emergency.dispatch_records (dispatched_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_dispatch_records_receiving_hospital_id" ON emergency.dispatch_records (receiving_hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_dispatch_records_source_hospital_id" ON emergency.dispatch_records (source_hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_dispatch_records_status ON emergency.dispatch_records (dispatch_status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_dispatch_records_active_transfer ON emergency.dispatch_records (transfer_record_id) WHERE transfer_record_id IS NOT NULL AND dispatch_status <> 'Cancelled';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_encounters_ailment_category_id" ON clinical_ops.encounters (ailment_category_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_encounters_department_id" ON clinical_ops.encounters (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_encounters_patient_id" ON clinical_ops.encounters (patient_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_encounters_hosp_arrived_desc ON clinical_ops.encounters (hospital_id, arrived_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_equipment_items_department_id" ON resources.equipment_items (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_equipment_hospital_asset_active ON resources.equipment_items (hospital_id, asset_tag) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_forecast_results_ailment_category_id" ON ai.forecast_results (ailment_category_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_forecast_results_department_id" ON ai.forecast_results (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_forecast_results_forecast_run_id" ON ai.forecast_results (forecast_run_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_forecast_results_hosp_date ON ai.forecast_results (hospital_id, target_date);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_forecast_runs_model_version_id" ON ai.forecast_runs (model_version_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_forecast_runs_hosp_started_desc ON ai.forecast_runs (hospital_id, started_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_handover_records_received_by_user_id" ON emergency.handover_records (received_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_handover_records_receiving_hospital_id" ON emergency.handover_records (receiving_hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_handover_records_dispatch ON emergency.handover_records (dispatch_record_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_hospital_services_department_id" ON org.hospital_services (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_hospital_services_hosp_state ON org.hospital_services (hospital_id, availability_state);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_hosp_services_dept_code_active ON org.hospital_services (hospital_id, department_id, service_code) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_hospitals_organisation_id" ON org.hospitals (organisation_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_hospitals_coords ON org.hospitals (lat, lng);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_hospitals_region ON org.hospitals (region_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_hospitals_facility_code_active ON org.hospitals (facility_code) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_integration_hosp_protocol_active ON governance.integration_configs (hospital_id, protocol) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_model_versions_name_run ON ai.model_versions (model_name, mlflow_run_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_organisations_reg_code_active ON org.organisations (registration_code) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_patients_hospital_mrn_active ON clinical_ops.patients (hospital_id, mrn_hash) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_permissions_code ON iam.permissions (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_readiness_snapshots_updated_by_user_id" ON org.readiness_snapshots (updated_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_readiness_snapshots_hosp_captured_desc ON org.readiness_snapshots (hospital_id, captured_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_recommendations_hospital_id" ON ai.recommendations (hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_recommendations_shortage_alert_id" ON ai.recommendations (shortage_alert_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_referral_requests_cancelled_by_user_id" ON coordination.referral_requests (cancelled_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_referral_requests_confirmed_by_user_id" ON coordination.referral_requests (confirmed_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_referral_requests_encounter_id" ON coordination.referral_requests (encounter_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_referral_requests_rejected_by_user_id" ON coordination.referral_requests (rejected_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_referral_requests_source_hospital_id" ON coordination.referral_requests (source_hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_referral_requests_under_review_by_user_id" ON coordination.referral_requests (under_review_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_referral_requests_target_status ON coordination.referral_requests (target_hospital_id, status);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_referral_requests_active_bed_hold ON coordination.referral_requests (confirmed_bed_id) WHERE confirmed_bed_id IS NOT NULL AND status = 'AcceptedConfirmed' AND reservation_released_at_utc IS NULL;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_regional_snapshots_region_date ON regional.regional_snapshots (region_id, snapshot_date);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_regions_code ON regional.regions (region_code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_role_permissions_permission_id" ON iam.role_permissions (permission_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_roles_code ON iam.roles (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_shortage_alerts_department_id" ON ai.shortage_alerts (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_shortage_alerts_forecast_run_id" ON ai.shortage_alerts (forecast_run_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_shortage_alerts_hosp_status_desc ON ai.shortage_alerts (hospital_id, status, triggered_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_staff_availability_logs_hospital_id" ON workforce.staff_availability_logs (hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_staff_avail_staff_recorded_desc ON workforce.staff_availability_logs (staff_member_id, recorded_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_staff_members_department_id" ON workforce.staff_members (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_staff_members_user_id" ON workforce.staff_members (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_staff_members_hospital_code_active ON workforce.staff_members (hospital_id, staff_code) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_staff_members_hospital_user_active ON workforce.staff_members (hospital_id, user_id) WHERE user_id IS NOT NULL AND is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_staff_schedules_department_id" ON workforce.staff_schedules (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_staff_schedules_staff_member_id" ON workforce.staff_schedules (staff_member_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_staff_schedules_hosp_start ON workforce.staff_schedules (hospital_id, shift_start_utc);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_sync_jobs_integration_config_id" ON governance.sync_jobs (integration_config_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_sync_jobs_hosp_run_desc ON governance.sync_jobs (hospital_id, run_at_utc DESC);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_transfer_records_confirmed_by_user_id" ON coordination.transfer_records (confirmed_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_transfer_records_initiated_by_user_id" ON coordination.transfer_records (initiated_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_transfer_records_receiving_hospital_id_confirmed_bed_id" ON coordination.transfer_records (receiving_hospital_id, confirmed_bed_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_transfer_records_referral_request_id_source_hospital_id_rec~" ON coordination.transfer_records (referral_request_id, source_hospital_id, receiving_hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_transfer_records_active_bed ON coordination.transfer_records (confirmed_bed_id) WHERE status IN ('Initiated', 'InTransit', 'HandoverPending');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_transfer_records_referral ON coordination.transfer_records (referral_request_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_user_role_assignments_department_id" ON iam.user_role_assignments (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_user_role_assignments_hospital_id" ON iam.user_role_assignments (hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_user_role_assignments_region_id" ON iam.user_role_assignments (region_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_user_role_assignments_role_id" ON iam.user_role_assignments (role_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX ix_ura_user_hospital ON iam.user_role_assignments (user_id, hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_ura_scoped_assignment ON iam.user_role_assignments (user_id, role_id, hospital_id, department_id, region_id) NULLS NOT DISTINCT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_users_email_active ON iam.users (email) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE UNIQUE INDEX uq_users_oidc_subject_active ON iam.users (oidc_subject) WHERE is_deleted = false;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_what_if_scenarios_created_by_user_id" ON ai.what_if_scenarios (created_by_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    CREATE INDEX "IX_what_if_scenarios_hospital_id" ON ai.what_if_scenarios (hospital_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132125_InitialSchema') THEN
    INSERT INTO governance.__ef_migrations_history ("MigrationId", "ProductVersion")
    VALUES ('20261218132125_InitialSchema', '10.0.15');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132222_SecurityRlsAuditAndCompositeFks') THEN
    -- =============================================================================
    -- CareFlow Stage 1 — PostgreSQL 18 Security, Non-Recursive RLS, Composite FKs,
    -- Authorized SECURITY DEFINER Functions, Audit Chain & AI Read Views
    -- Authoritative Migration 2 Payload (Executed via EF Core Migration 2)
    -- Also safe for idempotent standalone inspection/verification.
    -- Target Engine: PostgreSQL 18.7-bookworm
    -- =============================================================================

    -- -----------------------------------------------------------------------------
    -- 1. Idempotent Least-Privilege Role Guard & Default Privilege Hardening
    -- -----------------------------------------------------------------------------
    DO $$
    DECLARE
        v_is_super boolean;
        v_public_owner name;
    BEGIN
        SELECT rolsuper INTO v_is_super FROM pg_roles WHERE rolname = current_user;

        IF v_is_super THEN
            IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_migrator') THEN
                CREATE ROLE careflow_migrator LOGIN PASSWORD 'CHANGE_ME_DEV_MIGRATOR' NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS;
            END IF;
            IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_security_definer') THEN
                CREATE ROLE careflow_security_definer NOLOGIN NOSUPERUSER NOCREATEDB NOCREATEROLE NOINHERIT NOREPLICATION NOBYPASSRLS;
            END IF;
            IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_app') THEN
                CREATE ROLE careflow_app LOGIN PASSWORD 'CHANGE_ME_DEV_APP' NOSUPERUSER NOCREATEDB NOCREATEROLE INHERIT NOREPLICATION NOBYPASSRLS;
            END IF;
            IF NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'careflow_ai_readonly') THEN
                CREATE ROLE careflow_ai_readonly LOGIN PASSWORD 'CHANGE_ME_DEV_AI' NOSUPERUSER NOCREATEDB NOCREATEROLE INHERIT NOREPLICATION NOBYPASSRLS;
            END IF;

            EXECUTE 'GRANT careflow_security_definer TO careflow_migrator WITH INHERIT FALSE';

            IF NOT EXISTS (SELECT 1 FROM pg_namespace WHERE nspname = 'hangfire') THEN
                CREATE SCHEMA hangfire AUTHORIZATION careflow_app;
            END IF;

            EXECUTE 'ALTER DEFAULT PRIVILEGES FOR ROLE postgres REVOKE EXECUTE ON FUNCTIONS FROM PUBLIC';
        END IF;

        SELECT pg_get_userbyid(nspowner) INTO v_public_owner FROM pg_namespace WHERE nspname = 'public';
        IF v_is_super OR v_public_owner = current_user THEN
            REVOKE CREATE ON SCHEMA public FROM PUBLIC;
        END IF;
    END
    $$;

    -- Ensure future functions created by careflow_migrator never auto-grant PUBLIC EXECUTE
    ALTER DEFAULT PRIVILEGES FOR ROLE careflow_migrator REVOKE EXECUTE ON FUNCTIONS FROM PUBLIC;

    -- -----------------------------------------------------------------------------
    -- 2. Missing Nullable Composite FKs for Coordination Acceptance & Transfers
    --    (Added via SQL because EF Core HasAlternateKey rejects nullable columns)
    -- -----------------------------------------------------------------------------
    DO $$
    BEGIN
        IF NOT EXISTS (
            SELECT 1 FROM pg_constraint
            WHERE conname = 'uq_referral_requests_id_target_bed'
              AND connamespace = 'coordination'::regnamespace
        ) THEN
            ALTER TABLE coordination.referral_requests
                ADD CONSTRAINT uq_referral_requests_id_target_bed
                UNIQUE (id, target_hospital_id, confirmed_bed_id);
        END IF;

        IF NOT EXISTS (
            SELECT 1 FROM pg_constraint
            WHERE conname = 'fk_referral_requests_target_bed'
              AND connamespace = 'coordination'::regnamespace
        ) THEN
            ALTER TABLE coordination.referral_requests
                ADD CONSTRAINT fk_referral_requests_target_bed
                FOREIGN KEY (target_hospital_id, confirmed_bed_id)
                REFERENCES resources.beds (hospital_id, id)
                ON DELETE RESTRICT;
        END IF;

        IF NOT EXISTS (
            SELECT 1 FROM pg_constraint
            WHERE conname = 'fk_transfer_records_referral_bed_match'
              AND connamespace = 'coordination'::regnamespace
        ) THEN
            ALTER TABLE coordination.transfer_records
                ADD CONSTRAINT fk_transfer_records_referral_bed_match
                FOREIGN KEY (referral_request_id, receiving_hospital_id, confirmed_bed_id)
                REFERENCES coordination.referral_requests (id, target_hospital_id, confirmed_bed_id)
                ON DELETE RESTRICT;
        END IF;
    END
    $$;

    -- -----------------------------------------------------------------------------
    -- 3. Fail-Closed Session GUC Reader Functions (SECURITY INVOKER, PUBLIC REVOKED)
    -- -----------------------------------------------------------------------------
    CREATE OR REPLACE FUNCTION iam.current_scope() RETURNS text
    LANGUAGE sql STABLE SECURITY INVOKER
    AS $$
        SELECT COALESCE(NULLIF(pg_catalog.current_setting('app.tenant_scope', true), ''), '');
    $$;

    CREATE OR REPLACE FUNCTION iam.current_hospital_uuid() RETURNS uuid
    LANGUAGE sql STABLE SECURITY INVOKER
    AS $$
        SELECT CASE
            WHEN COALESCE(NULLIF(pg_catalog.current_setting('app.current_hospital_id', true), ''), '') ~ '^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$'
                THEN pg_catalog.current_setting('app.current_hospital_id', true)::uuid
            ELSE NULL::uuid
        END;
    $$;

    CREATE OR REPLACE FUNCTION iam.current_user_uuid() RETURNS uuid
    LANGUAGE sql STABLE SECURITY INVOKER
    AS $$
        SELECT CASE
            WHEN COALESCE(NULLIF(pg_catalog.current_setting('app.current_user_id', true), ''), '') ~ '^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$'
                THEN pg_catalog.current_setting('app.current_user_id', true)::uuid
            ELSE NULL::uuid
        END;
    $$;

    CREATE OR REPLACE FUNCTION iam.current_region_uuid() RETURNS uuid
    LANGUAGE sql STABLE SECURITY INVOKER
    AS $$
        SELECT CASE
            WHEN COALESCE(NULLIF(pg_catalog.current_setting('app.current_region_id', true), ''), '') ~ '^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$'
                THEN pg_catalog.current_setting('app.current_region_id', true)::uuid
            ELSE NULL::uuid
        END;
    $$;

    CREATE OR REPLACE FUNCTION iam.current_oidc_subject() RETURNS text
    LANGUAGE sql STABLE SECURITY INVOKER
    AS $$
        SELECT COALESCE(NULLIF(pg_catalog.current_setting('app.current_oidc_subject', true), ''), '');
    $$;

    -- -----------------------------------------------------------------------------
    -- 4. Non-Recursive IAM Lookup SECURITY DEFINER Functions
    --    Owned by NOLOGIN, NOSUPERUSER, NOBYPASSRLS role: careflow_security_definer
    --    All objects schema-qualified; trusted search_path; PUBLIC EXECUTE revoked.
    -- -----------------------------------------------------------------------------

    -- Breaks circular RLS between iam.users and iam.user_role_assignments:
    -- Checks ONLY iam.user_role_assignments for Hospital-scoped membership.
    CREATE OR REPLACE FUNCTION iam.user_belongs_to_current_hospital(p_user_id uuid) RETURNS boolean
    LANGUAGE sql STABLE
    SECURITY DEFINER
    SET search_path = pg_catalog, iam
    AS $$
        SELECT p_user_id IS NOT NULL
           AND iam.current_scope() = 'Hospital'
           AND iam.current_hospital_uuid() IS NOT NULL
           AND EXISTS (
               SELECT 1
               FROM iam.user_role_assignments ura
               WHERE ura.user_id = p_user_id
                 AND ura.hospital_id = iam.current_hospital_uuid()
                 AND (ura.expires_at_utc IS NULL OR ura.expires_at_utc > pg_catalog.clock_timestamp())
           );
    $$;

    -- Checks ONLY iam.users for AuthBootstrap scope without querying iam.user_role_assignments.
    CREATE OR REPLACE FUNCTION iam.is_active_oidc_user(p_user_id uuid) RETURNS boolean
    LANGUAGE sql STABLE
    SECURITY DEFINER
    SET search_path = pg_catalog, iam
    AS $$
        SELECT p_user_id IS NOT NULL
           AND iam.current_scope() = 'AuthBootstrap'
           AND iam.current_oidc_subject() <> ''
           AND EXISTS (
               SELECT 1
               FROM iam.users u
               WHERE u.id = p_user_id
                 AND u.oidc_subject = iam.current_oidc_subject()
                 AND u.is_active = true
                 AND u.is_deleted = false
           );
    $$;

    -- Checks HospitalDiscovery permission without exposing raw IAM tables.
    CREATE OR REPLACE FUNCTION iam.has_coordinator_discovery_role() RETURNS boolean
    LANGUAGE sql STABLE
    SECURITY DEFINER
    SET search_path = pg_catalog, iam
    AS $$
        SELECT iam.current_scope() = 'HospitalDiscovery'
           AND iam.current_user_uuid() IS NOT NULL
           AND EXISTS (
               SELECT 1
               FROM iam.user_role_assignments ura
               JOIN iam.users u ON u.id = ura.user_id
               JOIN iam.roles r ON r.id = ura.role_id
               WHERE ura.user_id = iam.current_user_uuid()
                 AND u.is_active = true
                 AND u.is_deleted = false
                 AND (
                     (iam.current_hospital_uuid() IS NOT NULL AND ura.hospital_id = iam.current_hospital_uuid())
                     OR r.code IN ('SUPER_ADMIN', 'REGIONAL_AUTHORITY')
                 )
                 AND r.code IN ('HOSPITAL_COORDINATOR', 'DISPATCHER', 'COMMAND_CENTRE_OPERATOR', 'HOSPITAL_ADMIN', 'SUPER_ADMIN', 'REGIONAL_AUTHORITY')
                 AND (ura.expires_at_utc IS NULL OR ura.expires_at_utc > pg_catalog.clock_timestamp())
           );
    $$;

    -- Checks active permission in current hospital/platform context for the authenticated active user.
    CREATE OR REPLACE FUNCTION iam.current_user_has_permission(p_permission_code text, p_hospital_id uuid) RETURNS boolean
    LANGUAGE sql STABLE
    SECURITY DEFINER
    SET search_path = pg_catalog, iam
    AS $$
        SELECT p_permission_code IS NOT NULL
           AND iam.current_user_uuid() IS NOT NULL
           AND EXISTS (
               SELECT 1
               FROM iam.user_role_assignments ura
               JOIN iam.users u ON u.id = ura.user_id
               JOIN iam.roles r ON r.id = ura.role_id
               JOIN iam.role_permissions rp ON rp.role_id = r.id
               JOIN iam.permissions p ON p.id = rp.permission_id
               WHERE ura.user_id = iam.current_user_uuid()
                 AND u.is_active = true
                 AND u.is_deleted = false
                 AND p.code = p_permission_code
                 AND (ura.expires_at_utc IS NULL OR ura.expires_at_utc > pg_catalog.clock_timestamp())
                 AND (
                     (p_hospital_id IS NOT NULL AND ura.hospital_id = p_hospital_id)
                     OR r.code = 'SUPER_ADMIN'
                 )
           );
    $$;

    -- -----------------------------------------------------------------------------
    -- 5. Serialized Audit Hash-Chain Head Acquisition & Authorized Referral Cancel
    -- -----------------------------------------------------------------------------
    CREATE OR REPLACE FUNCTION governance.acquire_chain_head(p_table text, p_part varchar)
    RETURNS TABLE(next_seq bigint, prev_hash text)
    LANGUAGE plpgsql
    SECURITY DEFINER
    SET search_path = pg_catalog, governance
    AS $$
    DECLARE
        v_last_seq bigint;
        v_last_hash text;
    BEGIN
        IF p_table IS NULL OR pg_catalog.btrim(p_table) = '' OR p_part IS NULL OR pg_catalog.btrim(p_part) = '' THEN
            RAISE EXCEPTION 'Audit chain table and partition identifier are required';
        END IF;

        PERFORM pg_catalog.pg_advisory_xact_lock(pg_catalog.hashtextextended(p_table || '|' || p_part, 0));

        IF p_table = 'governance.audit_logs' THEN
            SELECT al.chain_seq, al.entry_hash
              INTO v_last_seq, v_last_hash
            FROM governance.audit_logs al
            WHERE al.chain_partition_id = p_part
            ORDER BY al.chain_seq DESC
            LIMIT 1;
        ELSE
            RAISE EXCEPTION 'Unsupported audit hash chain table: %', p_table;
        END IF;

        IF v_last_seq IS NULL THEN
            next_seq := 1;
            prev_hash := pg_catalog.encode(pg_catalog.sha256(pg_catalog.convert_to('CAREFLOW_GENESIS_V1|' || p_table || '|' || p_part, 'UTF8')), 'hex');
        ELSE
            next_seq := v_last_seq + 1;
            prev_hash := v_last_hash;
        END IF;

        RETURN NEXT;
    END;
    $$;

    -- Drop legacy 2-UUID signature cleanly if present from pre-1.0.2 scripts
    DROP FUNCTION IF EXISTS coordination.release_reserved_bed_on_cancel(uuid, uuid);

    -- Authorized, atomic referral cancellation & reserved bed release.
    -- Never trusts any caller-supplied hospital ID: derives actor hospital, user,
    -- scope, and RBAC permission directly from PostgreSQL session GUCs and IAM tables.
    CREATE OR REPLACE FUNCTION coordination.release_reserved_bed_on_cancel(
        p_referral_id uuid,
        p_cancel_reason text DEFAULT NULL
    )
    RETURNS boolean
    LANGUAGE plpgsql
    SECURITY DEFINER
    SET search_path = pg_catalog, coordination, resources, iam, governance
    AS $$
    DECLARE
        v_scope text;
        v_ctx_hospital_id uuid;
        v_ctx_user_id uuid;
        v_ref RECORD;
        v_transfer RECORD;
        v_bed RECORD;
        v_has_transfer boolean := false;
        v_authorized boolean := false;
        v_now timestamptz;
        v_target_status varchar(32);
        v_reason text;
        v_audit_hospital_id uuid;
        v_audit_partition varchar(40);
        v_audit_id uuid;
        v_next_seq bigint;
        v_prev_hash text;
        v_meta_json text;
        v_meta_sha256 text;
        v_actor_type varchar(24);
        v_actor_label varchar(128);
        v_payload text;
        v_entry_hash text;
    BEGIN
        IF p_referral_id IS NULL THEN
            RAISE EXCEPTION 'p_referral_id cannot be null' USING ERRCODE = '22004';
        END IF;

        v_scope := iam.current_scope();
        v_ctx_hospital_id := iam.current_hospital_uuid();
        v_ctx_user_id := iam.current_user_uuid();
        v_now := pg_catalog.date_trunc('microsecond', pg_catalog.clock_timestamp() AT TIME ZONE 'UTC') AT TIME ZONE 'UTC';

        IF v_scope NOT IN ('Hospital', 'SystemSweep', 'PlatformAdmin') THEN
            RAISE EXCEPTION 'Unauthorized tenant scope for referral cancellation: %', COALESCE(NULLIF(v_scope, ''), '<unset>')
                USING ERRCODE = '42501';
        END IF;

        -- 1. Lock the referral row first
        SELECT r.id, r.source_hospital_id, r.target_hospital_id, r.status,
               r.confirmed_bed_id, r.reservation_expires_at_utc, r.reservation_released_at_utc
          INTO v_ref
        FROM coordination.referral_requests r
        WHERE r.id = p_referral_id
        FOR UPDATE;

        IF NOT FOUND THEN
            RAISE EXCEPTION 'Referral % not found', p_referral_id USING ERRCODE = 'P0002';
        END IF;

        -- 2. Lock associated transfer row (canonical lock order: referral -> transfer -> bed -> audit)
        SELECT t.id, t.status, t.confirmed_bed_id
          INTO v_transfer
        FROM coordination.transfer_records t
        WHERE t.referral_request_id = p_referral_id
        FOR UPDATE;
        v_has_transfer := FOUND;

        -- 3. Lock associated bed row when present
        IF v_ref.confirmed_bed_id IS NOT NULL THEN
            SELECT b.id, b.hospital_id, b.status
              INTO v_bed
            FROM resources.beds b
            WHERE b.id = v_ref.confirmed_bed_id
              AND b.hospital_id = v_ref.target_hospital_id
            FOR UPDATE;

            IF NOT FOUND THEN
                RAISE EXCEPTION 'Confirmed bed % not owned by target hospital %', v_ref.confirmed_bed_id, v_ref.target_hospital_id
                    USING ERRCODE = '23503';
            END IF;
        END IF;

        -- 4. Validate caller identity, participation, and RBAC permission
        IF v_scope = 'Hospital' THEN
            IF v_ctx_hospital_id IS NULL OR v_ctx_user_id IS NULL THEN
                RAISE EXCEPTION 'Hospital cancellation requires authenticated hospital_id and user_id context'
                    USING ERRCODE = '42501';
            END IF;

            IF v_ctx_hospital_id NOT IN (v_ref.source_hospital_id, v_ref.target_hospital_id) THEN
                RAISE EXCEPTION 'Authenticated hospital % is not a participant in referral %', v_ctx_hospital_id, p_referral_id
                    USING ERRCODE = '42501';
            END IF;

            IF v_ctx_hospital_id = v_ref.source_hospital_id THEN
                v_authorized := iam.current_user_has_permission('referrals.cancel', v_ctx_hospital_id)
                             OR iam.current_user_has_permission('transfers.manage', v_ctx_hospital_id);
            ELSE
                v_authorized := iam.current_user_has_permission('referrals.respond', v_ctx_hospital_id)
                             OR iam.current_user_has_permission('transfers.manage', v_ctx_hospital_id);
            END IF;

            IF NOT v_authorized THEN
                RAISE EXCEPTION 'Authenticated user % lacks cancellation/coordination permission at hospital %', v_ctx_user_id, v_ctx_hospital_id
                    USING ERRCODE = '42501';
            END IF;

            v_target_status := 'Cancelled';
            v_actor_type := 'User';
            v_actor_label := NULL;
            v_audit_hospital_id := v_ctx_hospital_id;
        ELSIF v_scope = 'SystemSweep' THEN
            IF v_ref.status <> 'AcceptedConfirmed'
               OR v_ref.reservation_expires_at_utc IS NULL
               OR v_ref.reservation_expires_at_utc > v_now THEN
                RAISE EXCEPTION 'SystemSweep may only release genuinely expired AcceptedConfirmed reservations'
                    USING ERRCODE = '42501';
            END IF;

            v_target_status := 'Expired';
            v_actor_type := 'SystemJob';
            v_actor_label := 'HangfireReservationExpirySweep';
            v_ctx_user_id := NULL;
            v_audit_hospital_id := v_ref.target_hospital_id;
        ELSE
            -- PlatformAdmin
            IF v_ctx_user_id IS NULL OR NOT EXISTS (
                SELECT 1
                FROM iam.user_role_assignments ura
                JOIN iam.users u ON u.id = ura.user_id
                JOIN iam.roles r ON r.id = ura.role_id
                WHERE ura.user_id = v_ctx_user_id
                  AND u.is_active = true
                  AND u.is_deleted = false
                  AND r.code = 'SUPER_ADMIN'
                  AND (ura.expires_at_utc IS NULL OR ura.expires_at_utc > v_now)
            ) THEN
                RAISE EXCEPTION 'PlatformAdmin cancellation requires an active SUPER_ADMIN user'
                    USING ERRCODE = '42501';
            END IF;

            v_target_status := 'Cancelled';
            v_actor_type := 'User';
            v_actor_label := NULL;
            v_audit_hospital_id := v_ref.target_hospital_id;
        END IF;

        -- 5. Validate referral and transfer states
        IF v_ref.status NOT IN ('PendingConfirmation', 'UnderReview', 'AcceptedConfirmed') THEN
            RAISE EXCEPTION 'Referral % is in terminal state % and cannot be cancelled/released', p_referral_id, v_ref.status
                USING ERRCODE = '22023';
        END IF;

        IF v_has_transfer AND v_transfer.status IN ('InTransit', 'HandoverPending', 'Completed') THEN
            RAISE EXCEPTION 'Cannot automatically cancel or release bed while transfer % is %', v_transfer.id, v_transfer.status
                USING ERRCODE = '22023';
        END IF;

        v_reason := COALESCE(NULLIF(pg_catalog.btrim(p_cancel_reason), ''), CASE WHEN v_scope = 'SystemSweep' THEN 'Reservation expired' ELSE 'Cancelled by authorized coordinator' END);

        -- 6. Release only the confirmed reserved bed associated with this referral
        IF v_ref.confirmed_bed_id IS NOT NULL AND v_ref.reservation_released_at_utc IS NULL THEN
            IF v_bed.status <> 'Reserved' THEN
                RAISE EXCEPTION 'Confirmed bed % expected Reserved status but found %', v_bed.id, v_bed.status
                    USING ERRCODE = '22023';
            END IF;

            UPDATE resources.beds
               SET status = 'Available',
                   updated_at_utc = v_now
             WHERE id = v_bed.id
               AND hospital_id = v_ref.target_hospital_id
               AND status = 'Reserved';

            INSERT INTO resources.bed_occupancy_logs (
                id, hospital_id, bed_id, encounter_id, previous_status, new_status, actor_type, changed_at_utc, changed_by
            ) VALUES (
                pg_catalog.gen_random_uuid(),
                v_ref.target_hospital_id,
                v_bed.id,
                NULL,
                'Reserved',
                'Available',
                CASE WHEN v_scope = 'SystemSweep' THEN 'System' ELSE 'User' END,
                v_now,
                v_ctx_user_id
            );
        END IF;

        -- 7. Update Initiated transfer (if any) and referral state atomically
        IF v_has_transfer AND v_transfer.status = 'Initiated' THEN
            UPDATE coordination.transfer_records
               SET status = 'Cancelled',
                   cancelled_at_utc = v_now,
                   cancellation_reason = v_reason
             WHERE id = v_transfer.id;
        END IF;

        UPDATE coordination.referral_requests
           SET status = v_target_status,
               cancelled_by_user_id = CASE WHEN v_target_status = 'Cancelled' THEN v_ctx_user_id ELSE cancelled_by_user_id END,
               cancelled_at_utc = CASE WHEN v_target_status = 'Cancelled' THEN v_now ELSE cancelled_at_utc END,
               cancellation_reason = CASE WHEN v_target_status = 'Cancelled' THEN v_reason ELSE cancellation_reason END,
               reservation_released_at_utc = CASE
                   WHEN v_ref.confirmed_bed_id IS NOT NULL AND v_ref.reservation_released_at_utc IS NULL THEN v_now
                   ELSE reservation_released_at_utc
               END
         WHERE id = p_referral_id;

        -- 8. Record hash-chained audit event matching AuditService.cs canonical payload byte-for-byte
        v_audit_partition := COALESCE(v_audit_hospital_id::text, 'PLATFORM');
        SELECT ch.next_seq, ch.prev_hash
          INTO v_next_seq, v_prev_hash
        FROM governance.acquire_chain_head('governance.audit_logs', v_audit_partition) ch;

        v_audit_id := pg_catalog.gen_random_uuid();
        -- Keys strictly sorted alphabetically ("reason", "referral_id") to match AuditService.CanonicalizeJson
        v_meta_json := '{"reason":' || pg_catalog.to_json(v_reason)::text || ',"referral_id":"' || p_referral_id::text || '"}';
        v_meta_sha256 := pg_catalog.encode(pg_catalog.sha256(pg_catalog.convert_to(v_meta_json, 'UTF8')), 'hex');

        v_payload := pg_catalog.concat_ws('|',
            'v1',
            v_audit_partition,
            v_next_seq::text,
            v_prev_hash,
            v_audit_id::text,
            pg_catalog.to_char(v_now AT TIME ZONE 'UTC', 'YYYY-MM-DD"T"HH24:MI:SS.US"Z"'),
            COALESCE(v_audit_hospital_id::text, ''),
            v_actor_type,
            COALESCE(v_ctx_user_id::text, ''),
            'REFERRAL_BED_RELEASE_CANCEL',
            'coordination.referral_requests',
            p_referral_id::text,
            v_meta_sha256,
            'SHA256',
            ''
        );

        v_entry_hash := pg_catalog.encode(pg_catalog.sha256(pg_catalog.convert_to(v_payload, 'UTF8')), 'hex');

        INSERT INTO governance.audit_logs (
            id, hospital_id, actor_user_id, chain_seq, actor_type, actor_label,
            action, entity_type, entity_id, metadata, metadata_jcs_sha256,
            hash_algo, hmac_key_version, prev_entry_hash, entry_hash, occurred_at_utc
        ) VALUES (
            v_audit_id,
            v_audit_hospital_id,
            v_ctx_user_id,
            v_next_seq,
            v_actor_type,
            v_actor_label,
            'REFERRAL_BED_RELEASE_CANCEL',
            'coordination.referral_requests',
            p_referral_id,
            v_meta_json::jsonb,
            v_meta_sha256,
            'SHA256',
            NULL,
            v_prev_hash,
            v_entry_hash,
            v_now
        );

        RETURN true;
    END;
    $$;

    -- Temporarily grant CREATE so non-superuser careflow_migrator can transfer ownership
    -- to NOLOGIN careflow_security_definer, then immediately revoke CREATE on all schemas.
    GRANT CREATE ON SCHEMA iam, governance, coordination TO careflow_security_definer;

    -- Assign narrow non-login, NOSUPERUSER, NOBYPASSRLS owner to all SECURITY DEFINER functions
    ALTER FUNCTION iam.user_belongs_to_current_hospital(uuid) OWNER TO careflow_security_definer;
    ALTER FUNCTION iam.is_active_oidc_user(uuid) OWNER TO careflow_security_definer;
    ALTER FUNCTION iam.has_coordinator_discovery_role() OWNER TO careflow_security_definer;
    ALTER FUNCTION iam.current_user_has_permission(text, uuid) OWNER TO careflow_security_definer;
    ALTER FUNCTION governance.acquire_chain_head(text, varchar) OWNER TO careflow_security_definer;
    ALTER FUNCTION coordination.release_reserved_bed_on_cancel(uuid, text) OWNER TO careflow_security_definer;

    REVOKE CREATE ON SCHEMA iam, governance, coordination FROM careflow_security_definer;

    -- -----------------------------------------------------------------------------
    -- 6. Enable & Force PostgreSQL Row-Level Security (RLS) on Tenant Tables
    -- -----------------------------------------------------------------------------
    ALTER TABLE iam.users ENABLE ROW LEVEL SECURITY;
    ALTER TABLE iam.users FORCE ROW LEVEL SECURITY;
    ALTER TABLE iam.user_role_assignments ENABLE ROW LEVEL SECURITY;
    ALTER TABLE iam.user_role_assignments FORCE ROW LEVEL SECURITY;

    ALTER TABLE org.organisations ENABLE ROW LEVEL SECURITY;
    ALTER TABLE org.organisations FORCE ROW LEVEL SECURITY;
    ALTER TABLE org.hospitals ENABLE ROW LEVEL SECURITY;
    ALTER TABLE org.hospitals FORCE ROW LEVEL SECURITY;
    ALTER TABLE org.departments ENABLE ROW LEVEL SECURITY;
    ALTER TABLE org.departments FORCE ROW LEVEL SECURITY;
    ALTER TABLE org.hospital_services ENABLE ROW LEVEL SECURITY;
    ALTER TABLE org.hospital_services FORCE ROW LEVEL SECURITY;
    ALTER TABLE org.readiness_snapshots ENABLE ROW LEVEL SECURITY;
    ALTER TABLE org.readiness_snapshots FORCE ROW LEVEL SECURITY;

    ALTER TABLE workforce.staff_members ENABLE ROW LEVEL SECURITY;
    ALTER TABLE workforce.staff_members FORCE ROW LEVEL SECURITY;
    ALTER TABLE workforce.staff_schedules ENABLE ROW LEVEL SECURITY;
    ALTER TABLE workforce.staff_schedules FORCE ROW LEVEL SECURITY;
    ALTER TABLE workforce.staff_availability_logs ENABLE ROW LEVEL SECURITY;
    ALTER TABLE workforce.staff_availability_logs FORCE ROW LEVEL SECURITY;

    ALTER TABLE clinical_ops.patients ENABLE ROW LEVEL SECURITY;
    ALTER TABLE clinical_ops.patients FORCE ROW LEVEL SECURITY;
    ALTER TABLE clinical_ops.encounters ENABLE ROW LEVEL SECURITY;
    ALTER TABLE clinical_ops.encounters FORCE ROW LEVEL SECURITY;

    ALTER TABLE resources.beds ENABLE ROW LEVEL SECURITY;
    ALTER TABLE resources.beds FORCE ROW LEVEL SECURITY;
    ALTER TABLE resources.bed_occupancy_logs ENABLE ROW LEVEL SECURITY;
    ALTER TABLE resources.bed_occupancy_logs FORCE ROW LEVEL SECURITY;
    ALTER TABLE resources.equipment_items ENABLE ROW LEVEL SECURITY;
    ALTER TABLE resources.equipment_items FORCE ROW LEVEL SECURITY;

    ALTER TABLE demand.demand_records ENABLE ROW LEVEL SECURITY;
    ALTER TABLE demand.demand_records FORCE ROW LEVEL SECURITY;
    ALTER TABLE demand.capacity_gaps ENABLE ROW LEVEL SECURITY;
    ALTER TABLE demand.capacity_gaps FORCE ROW LEVEL SECURITY;

    ALTER TABLE ai.model_versions ENABLE ROW LEVEL SECURITY;
    ALTER TABLE ai.model_versions FORCE ROW LEVEL SECURITY;
    ALTER TABLE ai.forecast_runs ENABLE ROW LEVEL SECURITY;
    ALTER TABLE ai.forecast_runs FORCE ROW LEVEL SECURITY;
    ALTER TABLE ai.forecast_results ENABLE ROW LEVEL SECURITY;
    ALTER TABLE ai.forecast_results FORCE ROW LEVEL SECURITY;
    ALTER TABLE ai.shortage_alerts ENABLE ROW LEVEL SECURITY;
    ALTER TABLE ai.shortage_alerts FORCE ROW LEVEL SECURITY;
    ALTER TABLE ai.recommendations ENABLE ROW LEVEL SECURITY;
    ALTER TABLE ai.recommendations FORCE ROW LEVEL SECURITY;
    ALTER TABLE ai.admin_decisions ENABLE ROW LEVEL SECURITY;
    ALTER TABLE ai.admin_decisions FORCE ROW LEVEL SECURITY;
    ALTER TABLE ai.what_if_scenarios ENABLE ROW LEVEL SECURITY;
    ALTER TABLE ai.what_if_scenarios FORCE ROW LEVEL SECURITY;

    ALTER TABLE coordination.referral_requests ENABLE ROW LEVEL SECURITY;
    ALTER TABLE coordination.referral_requests FORCE ROW LEVEL SECURITY;
    ALTER TABLE coordination.transfer_records ENABLE ROW LEVEL SECURITY;
    ALTER TABLE coordination.transfer_records FORCE ROW LEVEL SECURITY;

    ALTER TABLE emergency.ambulances ENABLE ROW LEVEL SECURITY;
    ALTER TABLE emergency.ambulances FORCE ROW LEVEL SECURITY;
    ALTER TABLE emergency.ambulance_gps_logs ENABLE ROW LEVEL SECURITY;
    ALTER TABLE emergency.ambulance_gps_logs FORCE ROW LEVEL SECURITY;
    ALTER TABLE emergency.dispatch_records ENABLE ROW LEVEL SECURITY;
    ALTER TABLE emergency.dispatch_records FORCE ROW LEVEL SECURITY;
    ALTER TABLE emergency.handover_records ENABLE ROW LEVEL SECURITY;
    ALTER TABLE emergency.handover_records FORCE ROW LEVEL SECURITY;

    ALTER TABLE regional.regional_snapshots ENABLE ROW LEVEL SECURITY;
    ALTER TABLE regional.regional_snapshots FORCE ROW LEVEL SECURITY;

    ALTER TABLE governance.integration_configs ENABLE ROW LEVEL SECURITY;
    ALTER TABLE governance.integration_configs FORCE ROW LEVEL SECURITY;
    ALTER TABLE governance.sync_jobs ENABLE ROW LEVEL SECURITY;
    ALTER TABLE governance.sync_jobs FORCE ROW LEVEL SECURITY;
    ALTER TABLE governance.audit_logs ENABLE ROW LEVEL SECURITY;
    ALTER TABLE governance.audit_logs FORCE ROW LEVEL SECURITY;
    ALTER TABLE governance.consent_records ENABLE ROW LEVEL SECURITY;
    ALTER TABLE governance.consent_records FORCE ROW LEVEL SECURITY;

    -- -----------------------------------------------------------------------------
    -- 7. Explicit Non-Recursive Fail-Closed RLS Policies (Idempotent Create/Drop)
    -- -----------------------------------------------------------------------------

    -- IAM: Non-recursive policies! Neither policy directly selects the other table;
    -- cross-table checks invoke vetted SECURITY DEFINER helpers owned by NOLOGIN careflow_security_definer.
    DROP POLICY IF EXISTS p_iam_users_isolation ON iam.users;
    CREATE POLICY p_iam_users_isolation ON iam.users
        USING (
            current_user = 'careflow_security_definer'
            OR (iam.current_scope() = 'AuthBootstrap' AND iam.current_oidc_subject() <> '' AND oidc_subject = iam.current_oidc_subject() AND is_deleted = false)
            OR (iam.current_scope() = 'PlatformAdmin')
            OR (iam.current_scope() = 'Hospital' AND (
                id = iam.current_user_uuid()
                OR iam.user_belongs_to_current_hospital(id)
            ))
        )
        WITH CHECK (
            (iam.current_scope() = 'AuthBootstrap' AND iam.current_oidc_subject() <> '' AND oidc_subject = iam.current_oidc_subject())
            OR (iam.current_scope() = 'PlatformAdmin')
            OR (iam.current_scope() = 'Hospital' AND (
                id = iam.current_user_uuid()
                OR iam.user_belongs_to_current_hospital(id)
            ))
        );

    DROP POLICY IF EXISTS p_iam_ura_isolation ON iam.user_role_assignments;
    CREATE POLICY p_iam_ura_isolation ON iam.user_role_assignments
        USING (
            current_user = 'careflow_security_definer'
            OR (iam.current_scope() = 'AuthBootstrap' AND iam.is_active_oidc_user(user_id))
            OR (iam.current_scope() = 'PlatformAdmin')
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
            OR (iam.current_scope() = 'Regional' AND region_id = iam.current_region_uuid())
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    -- ORG: Organisations, Hospitals, Departments, Services, Readiness
    DROP POLICY IF EXISTS p_org_organisations_isolation ON org.organisations;
    CREATE POLICY p_org_organisations_isolation ON org.organisations
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR EXISTS (SELECT 1 FROM org.hospitals h WHERE h.organisation_id = org.organisations.id AND h.id = iam.current_hospital_uuid())
        )
        WITH CHECK (iam.current_scope() = 'PlatformAdmin');

    DROP POLICY IF EXISTS p_org_hospitals_isolation ON org.hospitals;
    DROP POLICY IF EXISTS p_org_hospitals_ai ON org.hospitals;
    CREATE POLICY p_org_hospitals_isolation ON org.hospitals
        TO careflow_app, careflow_migrator
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND id = iam.current_hospital_uuid())
            OR (iam.current_scope() = 'HospitalDiscovery' AND is_deleted = false AND iam.has_coordinator_discovery_role())
            OR (iam.current_scope() IN ('Regional', 'RegionalAggregation') AND region_id = iam.current_region_uuid())
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND id = iam.current_hospital_uuid())
        );

    CREATE POLICY p_org_hospitals_ai ON org.hospitals
        FOR SELECT TO careflow_ai_readonly
        USING (
            iam.current_scope() = 'AiBatchTraining'
            OR (iam.current_scope() = 'Hospital' AND id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_org_departments_isolation ON org.departments;
    DROP POLICY IF EXISTS p_org_departments_ai ON org.departments;
    CREATE POLICY p_org_departments_isolation ON org.departments
        TO careflow_app, careflow_migrator
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
            OR (iam.current_scope() = 'HospitalDiscovery' AND is_deleted = false AND iam.has_coordinator_discovery_role())
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    CREATE POLICY p_org_departments_ai ON org.departments
        FOR SELECT TO careflow_ai_readonly
        USING (
            iam.current_scope() = 'AiBatchTraining'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_org_services_isolation ON org.hospital_services;
    CREATE POLICY p_org_services_isolation ON org.hospital_services
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
            OR (iam.current_scope() = 'HospitalDiscovery' AND iam.has_coordinator_discovery_role())
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_org_readiness_isolation ON org.readiness_snapshots;
    DROP POLICY IF EXISTS p_org_readiness_ai ON org.readiness_snapshots;
    CREATE POLICY p_org_readiness_isolation ON org.readiness_snapshots
        TO careflow_app, careflow_migrator
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
            OR (iam.current_scope() = 'HospitalDiscovery' AND iam.has_coordinator_discovery_role())
            OR (iam.current_scope() = 'SystemSweep')
            OR (iam.current_scope() IN ('Regional', 'RegionalAggregation') AND EXISTS (
                SELECT 1 FROM org.hospitals h WHERE h.id = hospital_id AND h.region_id = iam.current_region_uuid()
            ))
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
            OR (iam.current_scope() = 'SystemSweep')
        );

    CREATE POLICY p_org_readiness_ai ON org.readiness_snapshots
        FOR SELECT TO careflow_ai_readonly
        USING (
            iam.current_scope() = 'AiBatchTraining'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    -- WORKFORCE: Strictly Hospital-Scoped
    DROP POLICY IF EXISTS p_workforce_staff_isolation ON workforce.staff_members;
    CREATE POLICY p_workforce_staff_isolation ON workforce.staff_members
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_workforce_schedules_isolation ON workforce.staff_schedules;
    CREATE POLICY p_workforce_schedules_isolation ON workforce.staff_schedules
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_workforce_avail_isolation ON workforce.staff_availability_logs;
    CREATE POLICY p_workforce_avail_isolation ON workforce.staff_availability_logs
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    -- CLINICAL_OPS: Strictly Hospital PII — NEVER SystemSweep, NEVER Regional, NEVER AI
    DROP POLICY IF EXISTS p_clinical_patients_strict ON clinical_ops.patients;
    CREATE POLICY p_clinical_patients_strict ON clinical_ops.patients
        USING (
            current_user <> 'careflow_ai_readonly'
            AND iam.current_scope() IN ('PlatformAdmin', 'Hospital')
            AND (iam.current_scope() = 'PlatformAdmin' OR hospital_id = iam.current_hospital_uuid())
        )
        WITH CHECK (
            current_user <> 'careflow_ai_readonly'
            AND iam.current_scope() IN ('PlatformAdmin', 'Hospital')
            AND (iam.current_scope() = 'PlatformAdmin' OR hospital_id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_clinical_encounters_strict ON clinical_ops.encounters;
    CREATE POLICY p_clinical_encounters_strict ON clinical_ops.encounters
        USING (
            current_user <> 'careflow_ai_readonly'
            AND iam.current_scope() IN ('PlatformAdmin', 'Hospital')
            AND (iam.current_scope() = 'PlatformAdmin' OR hospital_id = iam.current_hospital_uuid())
        )
        WITH CHECK (
            current_user <> 'careflow_ai_readonly'
            AND iam.current_scope() IN ('PlatformAdmin', 'Hospital')
            AND (iam.current_scope() = 'PlatformAdmin' OR hospital_id = iam.current_hospital_uuid())
        );

    -- RESOURCES: Hospital + RegionalAggregation read + SystemSweep / careflow_security_definer cancel release
    DROP POLICY IF EXISTS p_resources_beds_isolation ON resources.beds;
    DROP POLICY IF EXISTS p_resources_beds_definer ON resources.beds;
    CREATE POLICY p_resources_beds_isolation ON resources.beds
        TO careflow_app, careflow_migrator
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
            OR (iam.current_scope() IN ('Regional', 'RegionalAggregation') AND EXISTS (
                SELECT 1 FROM org.hospitals h WHERE h.id = hospital_id AND h.region_id = iam.current_region_uuid()
            ))
            OR (iam.current_scope() = 'SystemSweep' AND status = 'Reserved')
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
            OR (iam.current_scope() = 'SystemSweep' AND status IN ('Reserved', 'Available'))
        );

    CREATE POLICY p_resources_beds_definer ON resources.beds
        TO careflow_security_definer
        USING (true)
        WITH CHECK (status IN ('Available', 'Reserved'));

    DROP POLICY IF EXISTS p_resources_bed_logs_isolation ON resources.bed_occupancy_logs;
    CREATE POLICY p_resources_bed_logs_isolation ON resources.bed_occupancy_logs
        USING (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() IN ('PlatformAdmin', 'SystemSweep')
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        )
        WITH CHECK (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() IN ('PlatformAdmin', 'SystemSweep')
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_resources_equipment_isolation ON resources.equipment_items;
    CREATE POLICY p_resources_equipment_isolation ON resources.equipment_items
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    -- DEMAND & AI: Strict Hospital + Controlled Regional / AI
    DROP POLICY IF EXISTS p_demand_records_isolation ON demand.demand_records;
    CREATE POLICY p_demand_records_isolation ON demand.demand_records
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
            OR (iam.current_scope() IN ('Regional', 'RegionalAggregation') AND EXISTS (
                SELECT 1 FROM org.hospitals h WHERE h.id = hospital_id AND h.region_id = iam.current_region_uuid()
            ))
            OR (current_user = 'careflow_ai_readonly' AND iam.current_scope() = 'AiBatchTraining')
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_demand_capacity_gaps_isolation ON demand.capacity_gaps;
    CREATE POLICY p_demand_capacity_gaps_isolation ON demand.capacity_gaps
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_ai_model_versions_read ON ai.model_versions;
    CREATE POLICY p_ai_model_versions_read ON ai.model_versions
        FOR SELECT USING (
            iam.current_scope() IN ('PlatformAdmin', 'AiModelSync', 'AiBatchTraining', 'Hospital', 'Regional', 'RegionalAggregation')
            OR current_user = 'careflow_ai_readonly'
        );

    DROP POLICY IF EXISTS p_ai_model_versions_write ON ai.model_versions;
    CREATE POLICY p_ai_model_versions_write ON ai.model_versions
        FOR ALL USING (iam.current_scope() IN ('PlatformAdmin', 'AiModelSync'))
        WITH CHECK (iam.current_scope() IN ('PlatformAdmin', 'AiModelSync'));

    DROP POLICY IF EXISTS p_ai_forecast_runs_isolation ON ai.forecast_runs;
    CREATE POLICY p_ai_forecast_runs_isolation ON ai.forecast_runs
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_ai_forecast_results_isolation ON ai.forecast_results;
    CREATE POLICY p_ai_forecast_results_isolation ON ai.forecast_results
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_ai_shortage_alerts_isolation ON ai.shortage_alerts;
    CREATE POLICY p_ai_shortage_alerts_isolation ON ai.shortage_alerts
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_ai_recommendations_isolation ON ai.recommendations;
    CREATE POLICY p_ai_recommendations_isolation ON ai.recommendations
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_ai_admin_decisions_isolation ON ai.admin_decisions;
    CREATE POLICY p_ai_admin_decisions_isolation ON ai.admin_decisions
        USING (iam.current_scope() IN ('PlatformAdmin', 'SystemSweep') OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_ai_what_if_isolation ON ai.what_if_scenarios;
    CREATE POLICY p_ai_what_if_isolation ON ai.what_if_scenarios
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    -- COORDINATION: Dual-Tenant Policies (Source & Target/Receiving Participants Only)
    DROP POLICY IF EXISTS p_coord_referrals_dual ON coordination.referral_requests;
    CREATE POLICY p_coord_referrals_dual ON coordination.referral_requests
        FOR SELECT USING (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND (source_hospital_id = iam.current_hospital_uuid() OR target_hospital_id = iam.current_hospital_uuid()))
            OR (iam.current_scope() = 'SystemSweep' AND status IN ('PendingConfirmation', 'UnderReview', 'AcceptedConfirmed'))
        );

    DROP POLICY IF EXISTS p_coord_referrals_insert ON coordination.referral_requests;
    CREATE POLICY p_coord_referrals_insert ON coordination.referral_requests
        FOR INSERT WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND source_hospital_id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_coord_referrals_update ON coordination.referral_requests;
    CREATE POLICY p_coord_referrals_update ON coordination.referral_requests
        FOR UPDATE USING (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND (source_hospital_id = iam.current_hospital_uuid() OR target_hospital_id = iam.current_hospital_uuid()))
            OR (iam.current_scope() = 'SystemSweep')
        )
        WITH CHECK (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() IN ('PlatformAdmin', 'SystemSweep')
            OR (iam.current_scope() = 'Hospital' AND (source_hospital_id = iam.current_hospital_uuid() OR target_hospital_id = iam.current_hospital_uuid()))
        );

    DROP POLICY IF EXISTS p_coord_transfers_dual ON coordination.transfer_records;
    CREATE POLICY p_coord_transfers_dual ON coordination.transfer_records
        USING (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND (source_hospital_id = iam.current_hospital_uuid() OR receiving_hospital_id = iam.current_hospital_uuid()))
        )
        WITH CHECK (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND (source_hospital_id = iam.current_hospital_uuid() OR receiving_hospital_id = iam.current_hospital_uuid()))
        );

    -- EMERGENCY: Dual-Tenant Participant & 7d Retention Scope
    DROP POLICY IF EXISTS p_emerg_ambulances ON emergency.ambulances;
    CREATE POLICY p_emerg_ambulances ON emergency.ambulances
        USING (
            iam.current_scope() IN ('PlatformAdmin', 'HospitalDiscovery')
            OR (iam.current_scope() = 'Hospital' AND (
                home_hospital_id = iam.current_hospital_uuid()
                OR EXISTS (
                    SELECT 1 FROM emergency.dispatch_records dr
                    WHERE dr.ambulance_id = emergency.ambulances.id
                      AND (dr.source_hospital_id = iam.current_hospital_uuid() OR dr.receiving_hospital_id = iam.current_hospital_uuid())
                )
            ))
        )
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND home_hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_emerg_dispatch ON emergency.dispatch_records;
    CREATE POLICY p_emerg_dispatch ON emergency.dispatch_records
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND (source_hospital_id = iam.current_hospital_uuid() OR receiving_hospital_id = iam.current_hospital_uuid()))
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'Hospital' AND (source_hospital_id = iam.current_hospital_uuid() OR receiving_hospital_id = iam.current_hospital_uuid()))
        );

    DROP POLICY IF EXISTS p_emerg_gps_logs ON emergency.ambulance_gps_logs;
    CREATE POLICY p_emerg_gps_logs ON emergency.ambulance_gps_logs
        USING (
            iam.current_scope() IN ('PlatformAdmin', 'SystemSweep')
            OR (iam.current_scope() = 'Hospital' AND EXISTS (
                SELECT 1 FROM emergency.dispatch_records dr
                WHERE dr.id = active_dispatch_id
                  AND (dr.source_hospital_id = iam.current_hospital_uuid() OR dr.receiving_hospital_id = iam.current_hospital_uuid())
            ))
        )
        WITH CHECK (
            iam.current_scope() IN ('PlatformAdmin', 'SystemSweep')
            OR (iam.current_scope() = 'Hospital' AND EXISTS (
                SELECT 1 FROM emergency.dispatch_records dr
                WHERE dr.id = active_dispatch_id
                  AND (dr.source_hospital_id = iam.current_hospital_uuid() OR dr.receiving_hospital_id = iam.current_hospital_uuid())
            ))
        );

    DROP POLICY IF EXISTS p_emerg_handover ON emergency.handover_records;
    CREATE POLICY p_emerg_handover ON emergency.handover_records
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND receiving_hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND receiving_hospital_id = iam.current_hospital_uuid()));

    -- REGIONAL: Regional Authority & Aggregation Scopes
    DROP POLICY IF EXISTS p_regional_snapshots ON regional.regional_snapshots;
    CREATE POLICY p_regional_snapshots ON regional.regional_snapshots
        USING (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() IN ('Regional', 'RegionalAggregation') AND region_id = iam.current_region_uuid())
        )
        WITH CHECK (
            iam.current_scope() = 'PlatformAdmin'
            OR (iam.current_scope() = 'RegionalAggregation' AND region_id = iam.current_region_uuid())
        );

    -- GOVERNANCE: Integrations, Sync, Audit, Consent
    DROP POLICY IF EXISTS p_gov_configs ON governance.integration_configs;
    CREATE POLICY p_gov_configs ON governance.integration_configs
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_gov_sync_jobs ON governance.sync_jobs;
    CREATE POLICY p_gov_sync_jobs ON governance.sync_jobs
        USING (iam.current_scope() IN ('PlatformAdmin', 'SystemSweep') OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() IN ('PlatformAdmin', 'SystemSweep') OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    DROP POLICY IF EXISTS p_gov_audit_logs ON governance.audit_logs;
    CREATE POLICY p_gov_audit_logs ON governance.audit_logs
        FOR SELECT USING (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() IN ('PlatformAdmin', 'SystemSweep')
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_gov_audit_logs_insert ON governance.audit_logs;
    CREATE POLICY p_gov_audit_logs_insert ON governance.audit_logs
        FOR INSERT WITH CHECK (
            current_user = 'careflow_security_definer'
            OR iam.current_scope() IN ('PlatformAdmin', 'SystemSweep', 'AuthBootstrap', 'Regional', 'RegionalAggregation')
            OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid())
        );

    DROP POLICY IF EXISTS p_gov_consent_records ON governance.consent_records;
    CREATE POLICY p_gov_consent_records ON governance.consent_records
        USING (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()))
        WITH CHECK (iam.current_scope() = 'PlatformAdmin' OR (iam.current_scope() = 'Hospital' AND hospital_id = iam.current_hospital_uuid()));

    -- -----------------------------------------------------------------------------
    -- 8. De-Identified AI Read Views (security_invoker = true, security_barrier = true)
    -- -----------------------------------------------------------------------------
    CREATE OR REPLACE VIEW demand.v_daily_demand
    WITH (security_invoker = true, security_barrier = true) AS
    SELECT
        dr.hospital_id,
        dr.department_id,
        dr.ailment_category_id,
        ac.code AS ailment_code,
        ac.category_type,
        dr.bucket_date,
        dr.encounter_channel,
        dr.visit_count,
        dr.admission_count,
        dr.source_type
    FROM demand.demand_records dr
    LEFT JOIN demand.ailment_categories ac ON ac.id = dr.ailment_category_id
    WHERE dr.is_deleted = false AND dr.is_verified_error = false;

    CREATE OR REPLACE VIEW org.v_hospital_topology
    WITH (security_invoker = true, security_barrier = true) AS
    SELECT
        h.id AS hospital_id,
        h.facility_code AS hospital_code,
        h.name AS hospital_name,
        h.region_id,
        h.is_verified,
        d.id AS department_id,
        d.dept_code AS department_code,
        d.name AS department_name,
        d.category AS department_category,
        d.is_active AS department_is_active
    FROM org.hospitals h
    LEFT JOIN org.departments d ON d.hospital_id = h.id AND d.is_deleted = false
    WHERE h.is_deleted = false;

    CREATE OR REPLACE VIEW org.v_latest_readiness
    WITH (security_invoker = true, security_barrier = true) AS
    SELECT DISTINCT ON (rs.hospital_id)
        rs.hospital_id,
        rs.readiness_state,
        rs.available_beds,
        rs.constrained_reason,
        rs.captured_at_utc,
        rs.expires_at_utc
    FROM org.readiness_snapshots rs
    ORDER BY rs.hospital_id, rs.captured_at_utc DESC;

    -- -----------------------------------------------------------------------------
    -- 9. Explicit Function PUBLIC Revocation, Role Grants & Append-Only Enforcement
    -- -----------------------------------------------------------------------------
    GRANT USAGE ON SCHEMA iam, org, workforce, clinical_ops, resources, demand, ai, coordination, emergency, regional, governance
        TO careflow_app, careflow_security_definer;
    -- Vendor-managed hangfire schema usage is already granted to careflow_app at bootstrap (01_init_roles_and_extensions.sh)

    -- Operational DML for careflow_app
    GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA
        org, workforce, clinical_ops, resources, demand, ai, coordination, emergency, regional, governance TO careflow_app;
    GRANT SELECT, INSERT, UPDATE, DELETE ON iam.users, iam.user_role_assignments TO careflow_app;

    -- Narrow grants for NOLOGIN careflow_security_definer
    GRANT SELECT ON iam.users, iam.user_role_assignments, iam.roles, iam.role_permissions, iam.permissions TO careflow_security_definer;
    GRANT SELECT, UPDATE ON coordination.referral_requests, coordination.transfer_records, resources.beds TO careflow_security_definer;
    GRANT SELECT, INSERT ON resources.bed_occupancy_logs, governance.audit_logs TO careflow_security_definer;

    -- Shared lookup taxonomies remain read-only to careflow_app
    REVOKE INSERT, UPDATE, DELETE, TRUNCATE ON iam.roles, iam.permissions, iam.role_permissions,
        resources.bed_categories, demand.ailment_categories, regional.regions FROM careflow_app;
    GRANT SELECT ON iam.roles, iam.permissions, iam.role_permissions,
        resources.bed_categories, demand.ailment_categories, regional.regions TO careflow_app;

    -- Append-only audit & decision ledger protections (plus read-only migration history)
    REVOKE UPDATE, DELETE, TRUNCATE ON governance.audit_logs, ai.admin_decisions FROM careflow_app;
    REVOKE DELETE, TRUNCATE ON governance.consent_records FROM careflow_app;
    REVOKE INSERT, UPDATE, DELETE, TRUNCATE ON governance.__ef_migrations_history FROM careflow_app;
    GRANT SELECT ON governance.__ef_migrations_history TO careflow_app;

    -- Default privileges for future objects created by careflow_migrator
    ALTER DEFAULT PRIVILEGES FOR ROLE careflow_migrator IN SCHEMA org, workforce, clinical_ops, resources, demand, ai, coordination, emergency, regional, governance
        GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO careflow_app;
    ALTER DEFAULT PRIVILEGES FOR ROLE careflow_migrator IN SCHEMA org, workforce, clinical_ops, resources, demand, ai, coordination, emergency, regional, governance
        GRANT USAGE, SELECT ON SEQUENCES TO careflow_app;

    -- Explicitly REVOKE ALL FROM PUBLIC on EVERY CareFlow function before selective grants
    -- Execute ACL updates as careflow_security_definer (for functions it owns) then RESET ROLE.
    REVOKE ALL ON FUNCTION iam.current_scope() FROM PUBLIC;
    REVOKE ALL ON FUNCTION iam.current_hospital_uuid() FROM PUBLIC;
    REVOKE ALL ON FUNCTION iam.current_user_uuid() FROM PUBLIC;
    REVOKE ALL ON FUNCTION iam.current_region_uuid() FROM PUBLIC;
    REVOKE ALL ON FUNCTION iam.current_oidc_subject() FROM PUBLIC;

    GRANT EXECUTE ON FUNCTION iam.current_scope(), iam.current_hospital_uuid(), iam.current_user_uuid(),
        iam.current_region_uuid(), iam.current_oidc_subject() TO careflow_app, careflow_security_definer, careflow_ai_readonly, careflow_migrator;

    SET LOCAL ROLE careflow_security_definer;
    REVOKE ALL ON FUNCTION iam.user_belongs_to_current_hospital(uuid) FROM PUBLIC;
    REVOKE ALL ON FUNCTION iam.is_active_oidc_user(uuid) FROM PUBLIC;
    REVOKE ALL ON FUNCTION iam.has_coordinator_discovery_role() FROM PUBLIC;
    REVOKE ALL ON FUNCTION iam.current_user_has_permission(text, uuid) FROM PUBLIC;
    REVOKE ALL ON FUNCTION governance.acquire_chain_head(text, varchar) FROM PUBLIC;
    REVOKE ALL ON FUNCTION coordination.release_reserved_bed_on_cancel(uuid, text) FROM PUBLIC;

    -- Approved runtime function grants (RLS policy helpers needed by careflow_app & careflow_migrator; never careflow_ai_readonly, never PUBLIC)
    GRANT EXECUTE ON FUNCTION iam.user_belongs_to_current_hospital(uuid), iam.is_active_oidc_user(uuid),
        iam.has_coordinator_discovery_role(), iam.current_user_has_permission(text, uuid) TO careflow_app, careflow_migrator;
    GRANT EXECUTE ON FUNCTION governance.acquire_chain_head(text, varchar) TO careflow_app, careflow_security_definer, careflow_migrator;
    GRANT EXECUTE ON FUNCTION coordination.release_reserved_bed_on_cancel(uuid, text) TO careflow_app;
    GRANT EXECUTE ON FUNCTION iam.current_user_has_permission(text, uuid) TO careflow_security_definer;
    RESET ROLE;

    -- AI Read-Only Role: strictly least privilege (NO SECURITY DEFINER operational grants, NO clinical_ops, NO iam tables)
    GRANT USAGE ON SCHEMA iam, org, demand, ai, regional TO careflow_ai_readonly;
    GRANT SELECT ON demand.v_daily_demand, org.v_hospital_topology, org.v_latest_readiness TO careflow_ai_readonly;
    GRANT SELECT ON demand.demand_records, org.hospitals, org.departments, org.readiness_snapshots,
        demand.ailment_categories, ai.model_versions TO careflow_ai_readonly;

    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM governance.__ef_migrations_history WHERE "MigrationId" = '20261218132222_SecurityRlsAuditAndCompositeFks') THEN
    INSERT INTO governance.__ef_migrations_history ("MigrationId", "ProductVersion")
    VALUES ('20261218132222_SecurityRlsAuditAndCompositeFks', '10.0.15');
    END IF;
END $EF$;
COMMIT;

