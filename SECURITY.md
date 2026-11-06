# Security Policy

## Reporting a security issue

Do not create a public issue containing secrets or exploitable details. Contact the lead developer privately and create a restricted remediation task.

## Required controls

- JWT authentication and policy-based authorization.
- Password hashing through ASP.NET Core Identity.
- Server-side validation for every command.
- Least-privilege access to databases and providers.
- Secrets supplied through local environment files or deployment secrets.
- Sensitive data excluded from application logs.
- Human review for AI-supported priority or allocation decisions.
- Audit history for privileged actions and AI overrides.

## Prohibited repository content

- Real passwords, tokens or private keys.
- Production connection strings.
- Personal data belonging to real crisis victims.
- Real email or SMS credentials.
- Unredacted screenshots exposing credentials.

## Supported version

During coursework delivery, only the latest commit on `main` is supported.
