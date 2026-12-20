# CareFlow Python AI/ML Service (Planned — Stage 2)

- **Planned Stack:** Python 3.12 + FastAPI + Pandas + NumPy + Scikit-learn + XGBoost + LightGBM + Statsmodels + MLflow.
- **Stage 1 Status:** Not implemented. Stage 1 creates only the PostgreSQL `careflow_ai_readonly` role, `security_invoker = true` de-identified views (`demand.v_daily_demand`, `org.v_hospital_topology`, `org.v_latest_readiness`), and `ai.*` persistence tables owned by ASP.NET Core migrations.
