# CareFlow Independent Database Architecture Audit (`DOC-03`, `DOC-04`, Diagrams `07` & `08`)

**Audit Date:** `2026-12-16`  
**Reviewer Role:** Independent Enterprise Architecture Review Board — PostgreSQL Database Architect  
**Sources Inspected:** `D:\careflow\docs\03_Complete_Database_Design_and_ERD.docx`, `04_ASPNET_Core_Backend_Architecture.docx`, `09_Security_Privacy_and_Interoperability.docx`, `05_Complete_API_Specification.docx`, `diagrams\07_postgresql_storage_architecture.mmd`, `diagrams\08_complete_er_diagram.mmd`, `diagrams\12_auth_tenant_isolation_flow.mmd`, `diagrams\17_referral_transfer_handover_workflow.mmd`.

---

## 1. Summary Checklist

| Audit Area | Verdict | Summary |
| :--- | :--- | :--- |
| Schema & Table Inventory (41 App Tables + `hangfire`) | **PASS** | `DOC-03`, Diagram 07, and Diagram 08 match 1:1 across 41 app tables in 11 schemas + 1 vendor `hangfire` schema (12 total). |
| Nullable Composite Uniqueness (`demand.demand_records`) | **PASS** | Uses PG 18 `UNIQUE NULLS NOT DISTINCT` (`.AreNullsDistinct(false)` in EF Core 10). |
| Encounter vs. Admission Modelling (`clinical_ops.encounters`) | **PASS** | Separates `arrived_at_utc` (NN) from `admitted_at_utc` (nullable, checked for `Inpatient`). |
| Diagram 08 ER Parity & DOC-03 Constraint Completeness | **FAIL** | Missing 2 hospital FKs in Diagram 08; cardinality ambiguities; missing `CHECK` constraints & soft-delete partial unique indexes. |
| Transfer Bed FK & Referral/Transfer Workflow Consistency | **FAIL** | Composite bed FK + partial unique index are sound, but `respond` vs. `POST /transfers` creates a `UQ(referral_request_id)` collision. |
| PostgreSQL RLS, Connection Pooling & Transaction Boundaries | **FAIL** | Pooling (`set_config(..., true)`) + `IExecutionStrategy` pattern is sound, but auth-bootstrap RLS, Hangfire sweep RLS, `careflow_ai_readonly` view `security_invoker`, and audit hash-chain concurrency lock have blocking gaps. |

---

## 2. Detailed `FAIL` Findings (Blocking Phase 1 Database Implementation)

### DB-F01: Referral Acceptance (`respond`) vs. `POST /api/v1/coordination/transfers` Creation Collision
- **Document / Section:** `DOC-03` §5 (Table 8), `DOC-05` §3.5, `17_referral_transfer_handover_workflow.mmd` (lines 18–19).
- **Exact Issue:** `DOC-03` Table 8 and Diagram 17 step 4b state that receiving hospital acceptance (`POST .../referrals/{id}/respond`) atomically inserts `coordination.transfer_records` (`UQ(referral_request_id)`) and reserves the bed. Immediately afterward, Diagram 17 step 6b and `DOC-05` invoke `POST /api/v1/coordination/transfers` ("Initiate inter-hospital transfer for AcceptedConfirmed referral"). Also, `transfer_records.confirmed_bed_id` is nullable (`uuid?`) despite acceptance requiring a bed ID, `transfer_records` lacks a composite FK enforcing `(referral_request_id, source_hospital_id, receiving_hospital_id)` consistency with `referral_requests`, and local bed admission vs. transfer reservation relies on `xmin` without an explicit `WHERE status = 'Available'` guard.
- **Technical Consequence:** Developers implementing Phase 5 will hit an immediate `UNIQUE` constraint violation on `transfer_records.referral_request_id` or leave a race window between acceptance and bed reservation.
- **Recommended Correction:** Decide cleanly that `POST .../referrals/{id}/respond` creates `transfer_records` in `Confirmed` state (with `confirmed_bed_id NOT NULL` on acceptance) and change `POST /api/v1/coordination/transfers/{id}/dispatch` (or `PATCH .../start`) to transition `Confirmed -> InTransit`; add composite FK from `transfer_records` to `referral_requests(id, source_hospital_id, target_hospital_id)` and require `WHERE status = 'Available'` on bed reservation updates.

### DB-F02: Auth-Bootstrap RLS Chicken-and-Egg, Hangfire Sweep RLS & AI View `security_invoker` Gaps
- **Document / Section:** `DOC-03` §2, `DOC-04` §2 & §4, `12_auth_tenant_isolation_flow.mmd` (steps 6–8).
- **Exact Issue:**
  1. Diagram 12 resolves `iam.user_role_assignments` in Step 6 *before* `set_config` executes in Step 8; under `careflow_app` (`NOBYPASSRLS`) and `DOC-03` Table 4 ("RLS by hospital_id/user_id"), querying `user_role_assignments` before setting `app.current_user_id` fails closed to 0 rows.
  2. Hangfire runs platform-wide jobs (5-min readiness staleness, referral expiry, GPS purge, audit shipping) under `careflow_app` (`NOBYPASSRLS`) without defining how cross-hospital sweeps bypass single-hospital `app.current_hospital_id` filtering.
  3. `careflow_ai_readonly` reads `demand.v_*` and `org.v_*` views, but `DOC-03` omits defining whether views use `security_invoker = false` (default view-owner privileges) vs `security_invoker = true` (which fails closed under `FORCE ROW LEVEL SECURITY` on `demand_records`).
  4. `DOC-03` omits the cross-hospital discovery RLS predicate allowing `HOSPITAL_COORDINATOR` reads on `org.hospital_services` and `org.readiness_snapshots` during `#42–#48` matching.
- **Technical Consequence:** OIDC login lookup, Hangfire background sweeps, AI view reads, and multi-hospital discovery will return 0 rows or fail authorization under fail-closed RLS.
- **Recommended Correction:** Define explicit pre-tenant auth GUC (`app.current_oidc_subject`) for `iam` login lookup; define a constrained `app.tenant_scope = 'SystemSweep'` RLS policy (only for `Hangfire` jobs touching non-PII tables); explicitly document `security_invoker = false` de-identified views owned by `careflow_migrator` for `careflow_ai_readonly`; and add discovery read RLS policies on `org.*` for authorized coordinators.

### DB-F03: Hash-Chained Audit Log Concurrency / Forking Hazard
- **Document / Section:** `DOC-03` §1.1, §4.3 (`ai.admin_decisions`), §4.4 (`governance.audit_logs`), `DOC-04` §3.
- **Exact Issue:** Both `governance.audit_logs` and `ai.admin_decisions` mandate `prev_entry_hash` + `entry_hash` SHA-256 chaining written across concurrent requests via EF Core `SaveChanges` interceptor, without specifying chain scope (global vs. per-hospital) or a serialization mechanism (`pg_advisory_xact_lock` + `UNIQUE(hospital_id, prev_entry_hash)`).
- **Technical Consequence:** Two concurrent HTTP requests reading the same latest `entry_hash` will fork the cryptographic chain, invalidating tamper-evidence verification; conversely, an unpartitioned global lock serializes all database writes platform-wide.
- **Recommended Correction:** Scope the hash chain **per `hospital_id`** (plus a dedicated `'PLATFORM'` partition for `hospital_id IS NULL`), acquire `pg_advisory_xact_lock(hashtext(tenant_key))` before computing `entry_hash`, and enforce `UNIQUE (COALESCE(hospital_id, '00000000-0000-0000-0000-000000000000'::uuid), prev_entry_hash)`.

### DB-F04: Diagram 08 Relationship Omissions & Missing `CHECK` / Soft-Delete Unique Constraints in `DOC-03`
- **Document / Section:** `DOC-03` §1.1 & §4; `08_complete_er_diagram.mmd`.
- **Exact Issue:**
  1. Diagram 08 omits `HOSPITAL ||--o{ ADMIN_DECISION` and `HOSPITAL ||--o{ DISPATCH_RECORD` despite FKs existing in `DOC-03`.
  2. Diagram 08 models `USER ||--o| STAFF_MEMBER` and `TRANSFER_RECORD ||--o| DISPATCH_RECORD` as 1:0..1, whereas `DOC-03` lacks `UQ(user_id)` and `UQ(transfer_record_id)`.
  3. `resources.bed_occupancy_logs.changed_by` lacks a declared FK to `iam.users(id)`.
  4. `DOC-03` omits `CHECK` constraints on `ai.shortage_alerts` (`severity`, `status`, `alert_type`), `resources.beds.status`, `resources.equipment_items.readiness_state`, `demand.demand_records` (`visit_count >= 0`, `admission_count >= 0`), `encounters.admitted_at_utc >= arrived_at_utc`, and omits `WHERE is_deleted = false` partial unique index filters on soft-deletable unique keys.
- **Technical Consequence:** Invalid state strings, negative demand counts, orphaned actor IDs, and inability to reuse soft-deleted labels/codes in Phase 1 migrations.
- **Recommended Correction:** Add the missing FKs and cardinality alignments in Diagram 08 and `DOC-03`, add all listed `CHECK` constraints, and specify `WHERE is_deleted = false` on unique indexes for soft-deletable tables.

---

## 3. Additional `PARTIALLY VERIFIED` / `OPEN DECISION` Notes
- **DPDP Crypto-Shredding Scope (`DOC-03` §5):** `clinical_ops.patients.full_name_enc` is `NOT NULL` and shares rotation `enc_key_version` rather than per-patient DEKs; erasure must specify an explicit sentinel value (`'[ANONYMIZED]'`) and also scrub/unlink downstream `referral_requests.clinical_summary_enc`, `handover_records.handover_notes_enc`, and S3 handover attachments.
- **`org.readiness_snapshots` Sweep Semantics:** Clarify whether Hangfire's 5-min TTL job updates the latest snapshot row or inserts a new `Stale` snapshot row, and consider caching `latest_readiness_snapshot_id` on `org.hospitals` for fast matching queries.
