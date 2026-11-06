# Project Technical Charter

## Product

Elysium is a humanitarian crisis coordination platform for submitting, reviewing and fulfilling assistance requests.

## Delivery objective

Deliver a professional minimum viable platform within two weeks, with a maximum three-week window.

## Architecture

Elysium uses coarse-grained microservices with synchronous REST APIs and asynchronous RabbitMQ integration events.

## Core services

| Service | Responsibility |
|---|---|
| API Gateway | Routing, token checks, CORS, rate limiting and correlation IDs |
| Identity | Users, roles, organisations, JWT and refresh tokens |
| Assistance | Crisis events, requests, review, assignment and status history |
| Resources | Inventory, reservations, allocation, dispatch and shortages |
| Operations | Shelters, occupancy, volunteers and task assignment |
| Intelligence | AI recommendations, notifications, audit and mapping adapters |
| Web | Role-aware React application |

## Mandatory principles

1. Each business capability has one authoritative owner.
2. Each service owns its database schema.
3. No service directly updates another service's database.
4. The frontend calls the API Gateway, not individual services.
5. AI recommendations are advisory and require authorised human review where they affect priority or allocation.
6. External providers use adapters, timeout, retry and fallback policies.
7. Every business operation is validated and authorised.
8. All cross-service messages are versioned and idempotently processed.

## Minimum release

- Authentication and role-based access.
- Assistance request lifecycle.
- AI-supported priority recommendation and human override.
- Resource allocation and shortage handling.
- Shelter allocation and concurrency protection.
- Volunteer assignment.
- Email notification and duplicate prevention.
- Mapping support.
- Audit history, Swagger, Postman and automated tests.

## Deferred scope

Payments, native mobile applications, Kubernetes, multi-region hosting, advanced forecasting and full offline synchronisation are deferred.
