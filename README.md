# Elysium

Elysium is a humanitarian crisis coordination platform for submitting,
reviewing and fulfilling assistance requests.

The platform connects affected citizens, emergency coordinators,
logistics officers, shelter administrators, volunteers and partner
organisations. AI-supported recommendations remain subject to
authorised human review.

## Project status

> Foundation and architecture phase

Current delivery target:

- Target release: two weeks
- Maximum delivery window: three weeks
- Team size: six members

## Core capabilities

- User authentication and role-based access
- Crisis and assistance request management
- AI-supported priority recommendations
- Human review and override
- Resource inventory and allocation
- Shelter capacity and allocation
- Volunteer task assignment
- Email notifications
- Mapping support
- Audit history and operational dashboards

## Technology stack

### Frontend

- React
- TypeScript
- Vite
- Material UI
- TanStack Query
- React Hook Form
- Zod

### Backend

- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- YARP API Gateway
- RabbitMQ with MassTransit
- JWT authentication
- FluentValidation
- Serilog
- Polly

### Development and delivery

- GitHub Issues and Projects
- GitHub Actions
- Docker and Docker Compose
- Swagger/OpenAPI
- Postman
- xUnit

## Architecture

Elysium uses a coarse-grained microservice architecture.

Planned application areas:

| Area | Responsibility |
|---|---|
| API Gateway | Routing and platform-level controls |
| Identity | Users, roles, tokens and organisations |
| Assistance | Crisis events and assistance requests |
| Resources | Inventory, reservations and allocations |
| Operations | Shelters, volunteers and assignments |
| Intelligence | AI recommendations, notifications and audit |
| Web | Role-aware React user interface |

Each backend service owns its business logic and database schema.
Services must not directly modify another service's database.

## Repository structure

```text
src/
├── gateway/
├── building-blocks/
├── services/
└── web/

tests/
deploy/
docs/
postman/
evidence/
.github/
