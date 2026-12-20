# CareFlow Stage 1 Reconciled Table Manifest (11 Schemas / 41 Application Tables)

Machine-readable manifest: [../../docs/implementation/Stage1_Schema_Table_Manifest.json](../../docs/implementation/Stage1_Schema_Table_Manifest.json)

## Reconciliation Summary

- **Application Schemas:** 11 (`iam`, `org`, `workforce`, `clinical_ops`, `resources`, `demand`, `ai`, `coordination`, `emergency`, `regional`, `governance`)
- **Vendor-Managed Schema:** `hangfire` (separate schema boundary; excluded from EF Core domain tables)
- **Application Tables:** **41** (`5 + 5 + 3 + 2 + 4 + 3 + 7 + 2 + 4 + 2 + 4 = 41`), matching `DOC-03` Data Dictionary and Diagram 08 1:1.
  - Note: Prompt Section 6 heading typo `IAM — 4 tables` actually listed 5 tables (`users`, `roles`, `permissions`, `role_permissions`, `user_role_assignments`), matching `DOC-03 §4.1` (10 IAM+Org tables).
  - Note: Prompt Section 6 heading typo `AI — 8 tables` actually listed 7 tables (`model_versions`, `forecast_runs`, `forecast_results`, `shortage_alerts`, `recommendations`, `admin_decisions`, `what_if_scenarios`), matching `DOC-03 §4.3` (10 Demand+AI tables).

| # | Schema | Table | Source Section | Primary Key | Tenant Ownership | RLS Policy Mode |
|---:|---|---|---|---|---|---|
| 1 | `iam` | `users` | `DOC-03 §4.1` | `id` (UUIDv7) | Platform / Self / AuthBootstrap | `ENABLE + FORCE RLS` |
| 2 | `iam` | `roles` | `DOC-03 §4.1` | `id` (UUIDv7) | Shared RBAC Taxonomy | Read-only lookup (`careflow_app`) |
| 3 | `iam` | `permissions` | `DOC-03 §4.1` | `id` (UUIDv7) | Shared RBAC Taxonomy | Read-only lookup (`careflow_app`) |
| 4 | `iam` | `role_permissions` | `DOC-03 §4.1` | `(role_id, permission_id)` | Shared RBAC Taxonomy | Read-only lookup (`careflow_app`) |
| 5 | `iam` | `user_role_assignments` | `DOC-03 §4.1` | `id` (UUIDv7) | `user_id` + `hospital_id?` | `ENABLE + FORCE RLS` |
| 6 | `org` | `organisations` | `DOC-03 §4.1` | `id` (UUIDv7) | Organisation / Platform | `ENABLE + FORCE RLS` |
| 7 | `org` | `hospitals` | `DOC-03 §4.1` | `id` (UUIDv7) | Tenant Root (`id`) | `ENABLE + FORCE RLS` |
| 8 | `org` | `departments` | `DOC-03 §4.1` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 9 | `org` | `hospital_services` | `DOC-03 §4.1` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 10 | `org` | `readiness_snapshots` | `DOC-03 §4.1` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 11 | `workforce` | `staff_members` | `DOC-03 §4.2` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` (Strict Hospital) |
| 12 | `workforce` | `staff_schedules` | `DOC-03 §4.2` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` (Strict Hospital) |
| 13 | `workforce` | `staff_availability_logs` | `DOC-03 §4.2` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` (Strict Hospital) |
| 14 | `clinical_ops` | `patients` | `DOC-03 §4.2` | `id` (UUIDv7) | `hospital_id` (Strict PII) | `ENABLE + FORCE RLS` (Hospital Only; Zero AI/Regional/Sweep) |
| 15 | `clinical_ops` | `encounters` | `DOC-03 §4.2` | `id` (UUIDv7) | `hospital_id` (Strict PII) | `ENABLE + FORCE RLS` (Hospital Only; Zero AI/Regional/Sweep) |
| 16 | `resources` | `bed_categories` | `DOC-03 §4.2` | `id` (UUIDv7) | Shared Resource Taxonomy | Read-only lookup (`careflow_app`) |
| 17 | `resources` | `beds` | `DOC-03 §4.2` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` + `xmin` |
| 18 | `resources` | `bed_occupancy_logs` | `DOC-03 §4.2` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 19 | `resources` | `equipment_items` | `DOC-03 §4.2` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` + `xmin` |
| 20 | `demand` | `ailment_categories` | `DOC-03 §4.3` | `id` (UUIDv7) | Shared Clinical Taxonomy | Read-only lookup (`careflow_app`) |
| 21 | `demand` | `demand_records` | `DOC-03 §4.3` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` (`NULLS NOT DISTINCT`) |
| 22 | `demand` | `capacity_gaps` | `DOC-03 §4.3` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 23 | `ai` | `model_versions` | `DOC-03 §4.3` | `id` (UUIDv7) | Shared Model Registry | `ENABLE + FORCE RLS` (Write strictly `AiModelSync`/`PlatformAdmin`) |
| 24 | `ai` | `forecast_runs` | `DOC-03 §4.3` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 25 | `ai` | `forecast_results` | `DOC-03 §4.3` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 26 | `ai` | `shortage_alerts` | `DOC-03 §4.3` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 27 | `ai` | `recommendations` | `DOC-03 §4.3` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 28 | `ai` | `admin_decisions` | `DOC-03 §4.3` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` (Append-only grant) |
| 29 | `ai` | `what_if_scenarios` | `DOC-03 §4.3` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 30 | `coordination` | `referral_requests` | `DOC-03 §4.4` | `id` (UUIDv7) | Dual-Tenant (`source`, `target`) | `ENABLE + FORCE RLS` + `xmin` |
| 31 | `coordination` | `transfer_records` | `DOC-03 §4.4` | `id` (UUIDv7) | Dual-Tenant (`source`, `receiving`) | `ENABLE + FORCE RLS` + `xmin` |
| 32 | `emergency` | `ambulances` | `DOC-03 §4.4` | `id` (UUIDv7) | `home_hospital_id?` / Dispatch | `ENABLE + FORCE RLS` |
| 33 | `emergency` | `ambulance_gps_logs` | `DOC-03 §4.4` | `id` (UUIDv7) | Derived via active dispatch | `ENABLE + FORCE RLS` (7-day purge) |
| 34 | `emergency` | `dispatch_records` | `DOC-03 §4.4` | `id` (UUIDv7) | Dual-Tenant Participant | `ENABLE + FORCE RLS` + `xmin` |
| 35 | `emergency` | `handover_records` | `DOC-03 §4.4` | `id` (UUIDv7) | `receiving_hospital_id` | `ENABLE + FORCE RLS` |
| 36 | `regional` | `regions` | `DOC-03 §4.4` | `id` (UUIDv7) | Shared Geographic Taxonomy | Read-only lookup (`careflow_app`) |
| 37 | `regional` | `regional_snapshots` | `DOC-03 §4.4` | `id` (UUIDv7) | `region_id` (De-identified) | `ENABLE + FORCE RLS` |
| 38 | `governance` | `integration_configs` | `DOC-03 §4.4` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 39 | `governance` | `sync_jobs` | `DOC-03 §4.4` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` |
| 40 | `governance` | `audit_logs` | `DOC-03 §4.4` | `id` (UUIDv7) | `hospital_id?` / `PLATFORM` | `ENABLE + FORCE RLS` (Append-only grant) |
| 41 | `governance` | `consent_records` | `DOC-03 §4.4` | `id` (UUIDv7) | `hospital_id` | `ENABLE + FORCE RLS` (No delete grant) |
