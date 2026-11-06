# Security Architecture

## Authentication

ASP.NET Core Identity authenticates accounts. Short-lived JWT access tokens and rotated refresh tokens support sessions.

## Authorization

- API endpoints use role and policy-based authorization.
- Business operations re-check ownership and permissions.
- The frontend hides unavailable actions but never replaces server authorization.

## Suggested roles

- Citizen
- EmergencyCoordinator
- CaseManager
- LogisticsManager
- ShelterAdministrator
- VolunteerCoordinator
- PartnerOfficer
- SystemAdministrator

## Data protection

- Use HTTPS outside local development.
- Use secure password hashing supplied by ASP.NET Core Identity.
- Keep provider credentials in environment or deployment secrets.
- Avoid storing unnecessary sensitive evidence.
- Never log passwords, access tokens or evidence contents.

## AI governance

Store the original recommendation, confidence, explanation, provider/version, human decision, override reason, reviewer and timestamps. AI must not independently reject, close or cancel critical assistance.

## Audit

Audit privileged actions, role changes, AI overrides, allocations and important status transitions. Audit records should be append-only at application level.
