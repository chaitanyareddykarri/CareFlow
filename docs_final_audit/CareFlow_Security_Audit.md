# CareFlow Independent Security & Healthcare Governance Audit (`DOC-03`, `DOC-04`, `DOC-09`, `DOC-10`)

**Audit Date:** `2026-12-16`  
**Reviewer Role:** Independent Enterprise Architecture Review Board — Healthcare Security Architect  
**Sources Inspected:** `D:\careflow\docs\09_Security_Privacy_and_Interoperability.docx`, `03_Complete_Database_Design_and_ERD.docx`, `04_ASPNET_Core_Backend_Architecture.docx`, `10_Docker_DevOps_and_Deployment.docx`, `diagrams\12_auth_tenant_isolation_flow.mmd`, `15_shortage_alert_recommendation_workflow.mmd`, `17_referral_transfer_handover_workflow.mmd`.

---

## 1. Security & Governance Control Matrix

| Control Area | Verdict | Evidence & Independent Assessment |
| :--- | :--- | :--- |
| OAuth 2.0 / OIDC & Provider Portability | **PASS** | Keycloak `26.8.3` locally; standard OIDC JWT validation supports Entra ID / Auth0 / Keycloak in prod (`DOC-09` §1). |
| RBAC & Hospital-Level Tenant Isolation (RLS) | **FAIL** | Architecture is sound in principle (`careflow_app` `NOBYPASSRLS`, transaction `set_config(..., true)`), **but** blocking policy details are missing for auth-bootstrap lookup (`Diagram 12`), Hangfire cross-hospital sweeps, `careflow_ai_readonly` view `security_invoker`, and coordinator discovery reads (`DB-F02`). |
| Encryption in Transit, At Rest & Application Envelope | **PASS** | TLS 1.3 + RDS `SslMode=VerifyFull` + KMS + AES-256-GCM envelope encryption (`enc_key_version`) + keyed HMAC-SHA256 `mrn_hash` + rotation schedules (`DOC-09` §2). |
| Tamper-Evident Audit Integrity (`#81`, `#82`) | **FAIL** | Overstatement removed (`REVOKE` + SHA-256 hash-chaining + async S3 Object Lock WORM archive), **but** missing concurrency lock/partition scope (`hospital_id` advisory lock) causes hash-chain forking under concurrent writes (`DB-F03`). Also S3 Object Lock mode (`Compliance` vs `Governance`) is still open. |
| SSRF Controls on HIS/Webhook Endpoints (`#83`, `#84`) | **PASS** *(Hardening Note)* | Covers all 5 `integration_configs` protocols (`FHIR_R4`, `HL7_V2`, `REST`, `Webhook`, `DICOM`), enforces HTTPS, CIDR allowlists, IMDS/ECS/RFC1918 blocks, DNS-rebinding checks, `AllowAutoRedirect=false`. Recommend adding IPv6 (`::1`, `fe80::/10`, `fc00::/7`, `::ffff:0:0/96`) and CGNAT (`100.64.0.0/10`) blocks. |
| GPS Privacy & Retention (`#54`) | **PASS** | Duty-scoped (`Dispatched`/`EnRoute` + assigned crew enforced server-side with `403`/`409`), restricted reads, `<= 7d` hot purge post-handover, RDS PITR overlap documented (`DOC-05`, `DOC-07`, `DOC-09`). |
| Patient Data Minimization & DPDP Erasure | **PARTIALLY VERIFIED** | Strict `clinical_ops` separation & non-compliance-claiming DPDP discussion **PASS**. However, DPDP "crypto-shredding" (`DOC-03` §5) uses shared rotation `enc_key_version` rather than per-patient DEKs and omits scrubbing linkage to `referral_requests.clinical_summary_enc`, `handover_records.handover_notes_enc`, and S3 handover attachments. |
| Healthcare Interoperability Boundaries (FHIR R4 / HL7 v2 / DICOM) | **PASS** / **OPEN DECISION** | Firely SDK v6.x for FHIR R4, Phase 6 `.NET Worker Service` for HL7 v2, metadata-only DICOM, explicit hospital verification gates (`DOC-09` §3, **OI-05**). |
| DPDP Legal Compliance Disclaimer | **PASS** | Explicitly states CareFlow does not claim regulatory compliance without formal legal & technical DPIA assessment (**OI-06**). |

---

## 2. Priority Security Remediations
1. **Resolve RLS Bootstrap, SystemSweep & AI View Policies (`DB-F02`)** before Phase 1 database implementation.
2. **Add Per-Hospital Hash-Chain Serialization (`DB-F03`)** so `governance.audit_logs` and `ai.admin_decisions` cannot fork under concurrency.
3. **Define Explicit DPDP Scrubbing Scope (`DOC-03` §5 / `DOC-09` §2):** Specify sentinel replacement (`'[ANONYMIZED]'`), per-patient DEK vs. shared DEK clarification, and erasure/retention rules for `clinical_summary_enc`, `handover_notes_enc`, and S3 objects, plus IPv6 SSRF ranges and S3 Object Lock mode selection.
