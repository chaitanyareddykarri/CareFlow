# CareFlow Independent API & AI/ML Architecture Audit (`DOC-05`, `DOC-06`, `DOC-12`)

**Audit Date:** `2026-12-16`  
**Reviewer Role:** Independent Enterprise Architecture Review Board — API, Integration & AI/ML Architects  
**Sources Inspected:** `D:\careflow\docs\05_Complete_API_Specification.docx`, `06_AIML_Architecture_and_Forecasting.docx`, `12_Master_Feature_Traceability_Matrix.docx`, `01_Product_Requirements_and_Feature_Specification.docx`, `diagrams\11_ai_forecasting_pipeline.mmd`, `14_demand_forecasting_capacity_workflow.mmd`, `15_shortage_alert_recommendation_workflow.mmd`.

---

## 1. Canonical API Contract Verification

| Canonical Endpoint | DOC-05 | DOC-06 | DOC-12 | Diagrams | Verdict |
| :--- | :---: | :---: | :---: | :---: | :--- |
| `POST /api/v1/hospitals/{hospitalId}/forecasts/run` | PASS | N/A | PASS | N/A | **PASS** |
| `POST /internal/v1/forecasts/run` | PASS | PASS | PASS | PASS (`11`, `14`) | **PASS** |
| `POST /api/v1/hospitals/{hospitalId}/what-if/analyze` | PASS | N/A | PASS | PASS (`15`) | **PASS** |
| `POST /internal/v1/what-if/evaluate` | PASS | PASS | PASS | PASS (`11`, `15`) | **PASS** |

- **Security Boundary (`PASS`):** Public clients cannot bypass ASP.NET Core to access `/internal/v1/*`; internal endpoints require `X-Internal-Service-Token` + VPC Security Group / Compose network isolation.
- **Resilience, Correlation & Pagination (`PARTIALLY VERIFIED`):** `X-Correlation-Id`, RFC 9457 `ProblemDetails`, and `?page=&pageSize=&sortBy=&sortDir=` pagination are properly specified. Minor gaps remain on What-If retry/idempotency metadata and SignalR header/BFF routing (see §3).

---

## 2. AI/ML Architecture Verification (`DOC-06` & Diagram `11`) — **PASS**

| AI/ML Control | Verdict | Evidence |
| :--- | :--- | :--- |
| Stateless Inference vs. Isolated Training Worker | **PASS** | `careflow-ai` serves `/internal/v1/*`; `careflow-ai-trainer` runs isolated batch training (`DOC-06` §1 & §3). |
| Read-Only De-Identified DB Access | **PASS** | `careflow_ai_readonly` reads `demand.v_*`, `org.v_*`, `ai.model_versions` only (`DOC-06` §1, Diagram `11`). |
| Chronological Splits & Baselines | **PASS** | Expanding/rolling-origin chronological splits; random K-Fold banned; must beat Seasonal Naive & 28d MA (`DOC-06` Stages 7–8). |
| Zero-Denominator Safe WAPE & Forecast Bias | **PASS** | Explicit `sum(|y|) < eps` guard returns `null` (`insufficient_actuals=true`) and falls back to MAE + cumulative error (`DOC-06` Stage 9). |
| Surge Preservation (No Auto-Winsorization) | **PASS** | Automatic clipping prohibited; genuine surges (#4, #10, #28) preserved; anomaly detection (#68) never mutates history (`DOC-06` Stages 3 & 13). |
| Sparse Categories & Hierarchical Reconciliation | **PASS** | Croston/SBA/TSB or Poisson/Tweedie routing (`low_confidence=true`) + bottom-up/proportional reconciliation (`DOC-06` Stages 5 & 11). |
| MLflow Versioning, Drift & Human Gate | **PASS** | Dataset SHA-256 + MLflow alias rollback + strict human-in-the-loop safety boundary (`DOC-06` §1, Stages 10 & 16). |

---

## 3. API `FAIL` & `PARTIALLY VERIFIED` Findings

### API-F01: Next.js BFF SignalR Token Route Bypassed by Config B Reverse Proxy
- **Document / Section:** `DOC-08` §2 (`GET /api/v1/auth/signalr-token`), `DOC-05` §3.1, `DOC-10` §1.1, `05_container_dev_config_b.mmd`.
- **Exact Issue:** `DOC-08` stores OIDC JWTs inside `HttpOnly` cookies on Next.js (`careflow-web`), yet instructs the browser to fetch a short-lived SignalR token from `GET /api/v1/auth/signalr-token`. Under `DOC-10` §1.1 and Diagram `05`, `reverse-proxy` routes `/api/v1/*` directly to `careflow-api:8080`, bypassing `careflow-web`—so the browser lacks any `Bearer` header to authenticate the request. Additionally, `DOC-04` §4 / `DOC-05` §3.6 specify verifying an `X-Hospital-Id` custom HTTP header on SignalR connect, which browser WebSocket APIs cannot send on WS upgrade.
- **Technical Consequence:** Browser SignalR negotiation will fail with `401 Unauthorized` in Configuration B and production ALB path routing, and WS hospital scoping will fail in browsers.
- **Recommended Correction:** Expose `GET /api/auth/signalr-token` on the Next.js BFF (`careflow-web`) which reads the `HttpOnly` cookie and proxies with `Authorization: Bearer` to `INTERNAL_API_URL/api/v1/auth/signalr-token`; pass `hospitalId` via query string/SignalR hub invocation validated against the short-lived scoped token claims.

### API-F02: Referral Acceptance vs. `POST /api/v1/coordination/transfers` Overlap
- **Document / Section:** `DOC-05` §3.5, `DOC-03` Table 8, `17_referral_transfer_handover_workflow.mmd`.
- **Exact Issue:** As cross-verified in `CareFlow_Database_Audit.md` (`DB-F01`), both `POST .../referrals/{id}/respond` and `POST /api/v1/coordination/transfers` act as transfer-record initiation steps.
- **Recommended Correction:** Make `respond` (Accept) create the `Confirmed` transfer + reserve the bed, and scope `POST /api/v1/coordination/transfers/{transferId}/initiate` (or `/start`) strictly to `Confirmed -> InTransit` transition.

### API-PV01: Partial Verification & Minor Gaps Across `DOC-05` & `DOC-12`
1. **Missing Phase 4–6 TBD Rows in `DOC-05` Table 6:** `DOC-12` cites `TBD` routes for `#53` (`GET/PATCH /api/v1/ambulance/...`), `#55` (`POST /api/v1/hospitals/{hospitalId}/encounters/emergency`), and `#84` (`POST /api/v1/integrations/{hospitalId}/webhooks`) that are missing from `DOC-05` §3.5.
2. **Training Worker Endpoint Ambiguity (`POST /internal/v1/models/train`):** `DOC-05` Table 1 defines HTTP `POST /internal/v1/models/train` (without naming `X-Internal-Service-Token`), whereas `DOC-10` lists `careflow-ai-trainer` with `Container Port: N/A` and `DOC-06` omits `/models/train` from Stage 15. Clarify whether training is triggered via ECS `RunTask`/CLI or an internal job endpoint.
3. **What-If Resilience Metadata:** `DOC-05` Table 1 row `what-if/analyze` omits `Idempotency-Key` (required by §1), and `what-if/evaluate` omits max retry count and circuit breaker behavior.
4. **Role-Code-to-Permission Mapping:** `DOC-01` defines 12 canonical role codes (`HOSPITAL_ADMIN`, `DATA_ANALYST`, etc.) and `DOC-05` defines permission strings (`forecasts.run`, `whatif.run`, etc.), but neither document provides the explicit role-to-permission assignment table.
5. **Async `202` vs `30s` Sync Clarification:** Clarify in `DOC-05` Table 1 how `POST /api/v1/hospitals/{hospitalId}/forecasts/run` returns `202 Accepted` (Hangfire queued) vs `503` (circuit breaker open) around FastAPI's `30s` `200 OK` call, and clarify `horizonDays (1..90)` vs `DOC-06` `7/14/30-day` presets.
6. **Feature `#86` Scope:** `DOC-12` maps `#86` (cross-department/network suggestions, Phase 7 Future) to single-hospital `GET .../hospitals/{hospitalId}/recommendations` rather than a Phase 7 TBD network route.
