# API Contract Consistency Report

**Revision:** `1.0.2`  
**Status:** `Revision 1.0.2 — Pending Independent Verification`  
**Authoritative Source:** `D:\careflow\docs\05_Complete_API_Specification.docx` (`DOC-05`)  
**Cross-Checked Artifacts:** `DOC-01`, `DOC-03`, `DOC-04`, `DOC-06`, `DOC-07`, `DOC-08`, `DOC-10`, `DOC-12`, and Diagrams `02`, `03`, `05`, `09`, `10`, `11`, `12`, `14`, `15`, `17`.

---

## 1. Canonical Forecast & What-If Endpoints
- Public Forecast: `POST /api/v1/hospitals/{hospitalId}/forecasts/run` (`202 Accepted` Hangfire enqueue + `Idempotency-Key` + `X-Correlation-Id`; `horizonDays 1..90`)
- Internal AI Forecast: `POST /internal/v1/forecasts/run` (`30s` timeout, Polly retry max 2 with `Idempotency-Key`, `X-Internal-Service-Token`)
- Public What-If (`#31`): `POST /api/v1/hospitals/{hospitalId}/what-if/analyze` (`20s` outer budget, `Idempotency-Key` 15m deduplication)
- Internal AI What-If: `POST /internal/v1/what-if/evaluate` (`15s` timeout, Polly retry max 2 on `502`/`503`/`504` with `Idempotency-Key`, circuit breaker `5 faults/30s -> 503`)

## 2. Revision 1.0.2 Contract Corrections
1. **Separated Referral & Transfer Endpoints (`BLK-01`):**
   - `POST /api/v1/coordination/referrals` (Step 1 creation, `PendingConfirmation`)
   - `POST /api/v1/coordination/referrals/{id}/respond` (Accept reserves `resources.beds` ONLY; Reject ends referral; matching `DOC-05 Table 3 (Section 3.2)` style conventions)
   - `POST /api/v1/coordination/referrals/{id}/cancel` (Source cancel releasing reserved bed if accepted)
   - `POST /api/v1/coordination/transfers` (Transfer initiation creating `transfer_records` in `Initiated`)
   - `POST /api/v1/coordination/transfers/{id}/depart` (`Initiated -> InTransit`) & `POST .../cancel` (`Reserved -> Available`)
   - `POST /api/v1/ambulance/dispatches/{id}/handover` (`Completed`, `Reserved -> Occupied`)
2. **Next.js BFF & SignalR Negotiation (`BLK-05`):** Browser calls `GET /api/auth/signalr-token` on Next.js BFF (`careflow-web`), which calls `INTERNAL_API_URL/api/v1/auth/signalr-token` using the `HttpOnly` session's OIDC JWT; browser connects headerlessly via `?access_token=` on `/hubs/*` and validates hospital access via `JoinHospitalGroup(hospitalId)`.
3. **Catalog Completeness & Batch Trainer:** Added `TBD` rows in `DOC-05 Table 11` for `#53` (`/api/v1/ambulance/vehicles`), `#55` (`/encounters/emergency`), `#84` (`/integrations/{hospitalId}/webhooks`), and `#86` (`/api/v1/regional/recommendations`); clarified `careflow-ai-trainer` executes via batch CLI / ECS `RunTask` (`Port: N/A`).
