# CareFlow Infrastructure — Keycloak OIDC Configuration (Later Stage)

This directory is reserved for the **Keycloak** local development OAuth 2.0 / OpenID Connect identity provider realm exports, theme configuration, and Docker integration templates scheduled after Stage 1.

## Architectural Alignment

- **Local Identity Provider:** Keycloak (containerized via Docker Compose in later stages)
- **Production Identity:** Provider-agnostic OAuth 2.0 / OIDC (Keycloak, Microsoft Entra ID, Auth0, or compatible IdP)
- **Stage 1 Foundation:** The database already provisions `iam.users.oidc_subject` (nullable until first sign-in / pre-provisioned identity linking), `iam.roles`, `iam.permissions`, `iam.role_permissions`, `iam.user_role_assignments`, and the `AuthBootstrap` RLS scope (`app.current_oidc_subject`) required to bind OIDC claims to internal hospital memberships without trusting client-supplied hospital IDs.
