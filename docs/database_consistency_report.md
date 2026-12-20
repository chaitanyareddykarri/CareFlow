# Database Consistency Report

**Revision:** `1.0.2`  
**Status:** `Revision 1.0.2 — Pending Independent Verification`  
**Authoritative Source:** `D:\careflow\docs\03_Complete_Database_Design_and_ERD.docx` (`DOC-03`)  
**Reconciled Diagrams:** `D:\careflow\docs\diagrams\07_postgresql_storage_architecture.mmd`, `08_complete_er_diagram.mmd`

---

## 1. Schema & Entity Reconciliation (41 Application Tables + `hangfire`)

| Schema | Canonical Tables in DOC-03 | Diagram 07 Parity | Diagram 08 (41-Entity ERD) Parity |
| :--- | :--- | :--- | :--- |
| `iam` (5) | `users`, `roles`, `permissions`, `role_permissions`, `user_role_assignments` | Matched | Matched (`USER`, `ROLE`, `PERMISSION`, `ROLE_PERMISSION`, `USER_ROLE_ASSIGNMENT`) |
| `org` (5) | `organisations`, `hospitals`, `departments`, `hospital_services`, `readiness_snapshots` | Matched | Matched (`ORGANISATION`, `HOSPITAL`, `DEPARTMENT`, `HOSPITAL_SERVICE`, `READINESS_SNAPSHOT`) |
| `workforce` (3) | `staff_members`, `staff_schedules`, `staff_availability_logs` | Matched | Matched (`STAFF_MEMBER` 1:N per `USER`, `STAFF_SCHEDULE`, `STAFF_AVAILABILITY_LOG`) |
| `clinical_ops` (2) | `patients`, `encounters` | Matched | Matched (`PATIENT`, `ENCOUNTER`) |
| `resources` (4) | `bed_categories`, `beds`, `bed_occupancy_logs`, `equipment_items` | Matched | Matched (`BED_CATEGORY`, `BED`, `BED_OCCUPANCY_LOG` -> `USER`, `EQUIPMENT_ITEM`) |
| `demand` (3) | `ailment_categories`, `demand_records`, `capacity_gaps` | Matched | Matched (`AILMENT_CATEGORY`, `DEMAND_RECORD`, `CAPACITY_GAP`) |
| `ai` (7) | `model_versions`, `forecast_runs`, `forecast_results`, `shortage_alerts`, `recommendations`, `admin_decisions`, `what_if_scenarios` | Matched | Matched (`ADMIN_DECISION` -> `HOSPITAL` link added) |
| `coordination` (2) | `referral_requests`, `transfer_records` | Matched | Matched (`REFERRAL_REQUEST` -> `BED`/`USER`, `TRANSFER_RECORD` composite FKs) |
| `emergency` (4) | `ambulances`, `ambulance_gps_logs`, `dispatch_records`, `handover_records` | Matched | Matched (`DISPATCH_RECORD` -> `HOSPITAL` link & 1:N from `TRANSFER_RECORD` added) |
| `regional` (2) | `regions`, `regional_snapshots` | Matched | Matched (`REGION`, `REGIONAL_SNAPSHOT`) |
| `governance` (4) | `integration_configs`, `sync_jobs`, `audit_logs`, `consent_records` | Matched | Matched (`INTEGRATION_CONFIG`, `SYNC_JOB`, `AUDIT_LOG`, `CONSENT_RECORD`) |
| `hangfire` (Vendor) | Vendor-managed Hangfire tables | Added explicitly | Excluded intentionally (Application Domain ERD scope) |

## 2. Revision 1.0.2 Constraint, RLS & Audit Fixes
- **Referral & Transfer Separation (`BLK-01`):** `referral_requests` stores `confirmed_bed_id`, `confirmed_by_user_id`, `confirmed_at_utc`, `reservation_expires_at_utc`, `reservation_released_at_utc` + partial unique active hold index; `transfer_records` is created exclusively on transfer initiation with composite FKs to `referral_requests` (`(id, source_hospital_id, target_hospital_id)` and `(id, target_hospital_id, confirmed_bed_id)`) and `resources.beds(hospital_id, id)`.
- **RLS & Views (`BLK-02`):** Added `AuthBootstrap` (`app.current_oidc_subject`), scoped Hangfire contexts (`Hospital`, `RegionalAggregation`, `SystemSweep`, `AiModelSync`), `WITH (security_invoker = true, security_barrier = true)` AI views + column grants, and `HospitalDiscovery` coordinator policies.
- **Serialized Hash-Chain (`BLK-03`):** Added `chain_partition_id`, `chain_seq`, `acquire_chain_head()` with `pg_advisory_xact_lock`, `UNIQUE(chain_partition_id, chain_seq)`, `UNIQUE(chain_partition_id, prev_entry_hash)`, RFC 8785 JCS `metadata_jcs_sha256`, and `actor_type` system-event rules.
- **Missing Constraints & Indexes (`BLK-04`):** Added `CHECK` constraints across `beds.status`, `shortage_alerts`, `equipment_items`, `demand_records`, `encounters`, `forecast_runs/results`, `readiness_snapshots`, `transfer_records`, plus `WHERE is_deleted = false` partial unique indexes and `bed_occupancy_logs.changed_by` FK.
