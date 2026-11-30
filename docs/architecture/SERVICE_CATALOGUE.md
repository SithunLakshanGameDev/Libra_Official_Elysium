# Service Catalogue

## API Gateway

**Owner:** Lead developer  
**Owns:** Routing and platform controls  
**Does not own:** Humanitarian business logic or data

## Identity Service

**Owner:** Member 2  
**Owns:** users, roles, permissions, organisations, memberships, refresh tokens  
**Database:** `Elysium_Identity`  
**Settings:** profile, display preferences, password change and sessions for the signed-in user ([API](../api/identity-settings.md), [ADR-006](../adr/ADR-006-feature-scoped-settings-dbcontext.md))

## Assistance Service

**Owner:** Member 3  
**Owns:** crises, operational areas, assistance requests, assignments, human decisions, status history and feedback  
**Database:** `Elysium_Assistance`

## Resource Service

**Owner:** Member 4  
**Owns:** resources, inventory locations, stock transactions, reservations, allocations and dispatches  
**Database:** `Elysium_Resources`

## Operations Service

**Owner:** Member 5  
**Owns:** shelters, facilities, capacity, occupancy, volunteers, skills, availability, tasks and assignments  
**Database:** `Elysium_Operations`

## Intelligence Service

**Owner:** Member 6  
**Owns:** recommendations, confidence, explanations, audit events, notification attempts and provider adapters  
**Database:** `Elysium_Intelligence`

## Frontend

**Owner:** Lead developer  
**Owns:** React application, design system, routing, frontend authorization, user experience and API integration
