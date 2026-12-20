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
