# API Standards

## Base path

```text
/api/v1/{resource}
```

Use plural nouns, for example:

```text
GET  /api/v1/assistance-requests
POST /api/v1/assistance-requests
GET  /api/v1/assistance-requests/{id}
POST /api/v1/assistance-requests/{id}/reviews
```

## Status codes

- `200 OK`: successful query or update.
- `201 Created`: resource created.
- `202 Accepted`: asynchronous processing started.
- `204 No Content`: successful operation without a body.
- `400 Bad Request`: malformed input.
- `401 Unauthorized`: authentication required.
- `403 Forbidden`: insufficient permission.
- `404 Not Found`: resource not found.
- `409 Conflict`: business or concurrency conflict.
- `422 Unprocessable Entity`: invalid state transition.
- `429 Too Many Requests`: rate limit exceeded.
- `503 Service Unavailable`: required dependency unavailable.

## General rules

- Use UTC ISO 8601 timestamps.
- Use GUID identifiers unless a service explicitly documents another choice.
- Validate server-side.
- Support pagination on unbounded collections.
- Include a correlation ID in requests, logs and errors.
- Do not expose stack traces or internal exception messages.
