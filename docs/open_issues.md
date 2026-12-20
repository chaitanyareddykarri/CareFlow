# CareFlow Open Technical Issues & Decisions Log

**Revision:** `1.0.2`  
**Status:** `Revision 1.0.2 — Pending Independent Verification`  
**Package Location:** `D:\careflow\docs\`

---

| ID | Affected Area | Description of Open Issue | Recommended Resolution Path |
| :--- | :--- | :--- | :--- |
| **OI-01** | Local S3 Object Storage Replacement (`MinIO`) | Upstream `minio/minio` ceased free CE binaries Oct 2025 and archived its GitHub repo read-only in Feb–Apr 2026. Floating/unpatched MinIO tags are prohibited. | Select **SeaweedFS** (Apache 2.0) or **Garage** (AGPLv3) for local S3 emulation (or build/verify an audited source/Chainguard digest) at Phase 1 setup while keeping Amazon S3 + S3 Object Lock in AWS prod. |
| **OI-02** | OCI SHA-256 Digest Locking | Explicit minor/patch tags are now pinned (`postgres:18.7-bookworm`, `redis:7.4.12-alpine`, `quay.io/keycloak/keycloak:26.8.3`, `ghcr.io/mlflow/mlflow:v3.12.1`, `rabbitmq:4.1.4-management-alpine`, `nginx:1.30.9-alpine`, `aspnet:10.0.16-noble`, `python:3.12.16-slim-bookworm`, `node:24.24.0-alpine`), but multi-arch `@sha256:` digests must be captured against the live container registry. | Run `docker buildx imagetools inspect` during Phase 1 repo creation to append immutable `@sha256:` digests to Compose & Dockerfiles. |
| **OI-03** | Production Maps Licensing & Routing SLA | OpenStreetMap + Leaflet is approved for the initial prototype only (`DOC-08`, `DOC-11`). Public OSM tile servers lack commercial SLAs. | Evaluate and select Mapbox vs. Google Maps (or commercial tile hosting) prior to production launch. |
| **OI-04** | Phase 4–7 `TBD` Endpoint Contracts | Endpoints for `#53`, `#55`, `#56`, `#59`, `#63`, `#65`–`#75`, `#84`, `#86` (network), `#87`–`#90` are explicitly marked `TBD` in `DOC-05` and `DOC-12`. | Finalize OpenAPI schemas iteratively at the start of Phases 4, 5, and 7. |
| **OI-05** | Live Hospital Data & HIS Partnerships | All forecasting and coordination specs rely on synthetic datasets; HL7 FHIR R4 / HL7 v2 / DICOM connectors depend on hospital IT agreements. | Keep real-world clinical accuracy claims disabled until formal hospital data-sharing agreements and shadow-mode validations complete. |
| **OI-06** | Legal & DPDP Compliance Assessment | `DOC-09` & `DOC-03` implement per-patient DEKs (`patient_dek_wrapped`), multi-table/S3 scrubbing, legal holds, and PITR replay ledger, but do not constitute legal certification. | Conduct formal legal and cybersecurity DPIA / compliance assessment before onboarding real patient PII. |
| **OI-07** | Visual Word Pagination Inspection | Programmatic OOXML/Python checks confirm zero table overflows and valid styles; visual desktop MS Word rendering has not been executed. | Open documents in Microsoft Word, update TOC fields (`Ctrl+A`, `F9`), and perform final visual page-break review. |
| **OI-08** | AWS S3 Object Lock Mode & Retention | `DOC-09` & `DOC-03` specify `COMPLIANCE` mode (prod) / `GOVERNANCE` mode (staging) for the WORM audit archive bucket. | Confirm exact retention duration (e.g., 7 years) and Object Lock mode in Phase 1 Terraform prior to bucket creation. |
