# CareFlow Synthetic Seed Data (Stage 1)

## Authoritative Implementation

Synthetic development seeding is implemented idempotently in .NET inside:
- [../../services/backend/src/CareFlow.Infrastructure/Seeding/SyntheticDataSeeder.cs](../../services/backend/src/CareFlow.Infrastructure/Seeding/SyntheticDataSeeder.cs)

## Guardrails & Contents

1. **Production Environment Block:** `SyntheticDataSeeder.SeedAsync(isProductionEnvironment: true)` immediately throws `InvalidOperationException` and refuses to seed synthetic records.
2. **Zero Real Patient/Hospital Records:** All seeded data represents 2 synthetic regions (`SOUTH-01`, `NORTH-02`), 2 synthetic organisations, 3 synthetic hospitals (`HospitalAId`, `HospitalBId`, `HospitalCId`), synthetic staff, synthetic beds, synthetic patients (`IsSynthetic = true`), 1 genesis audit entry, and 24 months of daily synthetic demand (`DepartmentId = null` exercising `UNIQUE NULLS NOT DISTINCT`).
3. **12 Canonical Roles & 37 Permissions:** Populates all 12 roles from `CareFlowDomainConstants.CanonicalRoles` and maps permissions according to the Stage 1 RBAC design.
