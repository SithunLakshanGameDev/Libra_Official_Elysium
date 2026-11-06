# Definition of Done

A task is complete only when all applicable checks pass.

## Functionality

- Acceptance criteria are satisfied.
- Expected and failure paths are demonstrated.
- No unrelated work is included.

## Code quality

- The repository builds.
- Relevant automated tests pass.
- Naming and project conventions are followed.
- Business logic is not placed in controllers.

## Security and reliability

- Input validation is implemented.
- Authentication and authorization are applied.
- Sensitive information is not logged.
- Retry, idempotency or concurrency controls are included where required.

## API and database

- Swagger is updated.
- Problem Details are returned for API errors.
- EF Core migration is committed when the schema changes.
- API or event contract changes are documented.

## Evidence and documentation

- Evidence is stored or linked.
- Report notes are updated.
- The pull request links and closes its issue.
- A reviewer approves the pull request.
- The lead accepts integration.
