# Error Response Standard

APIs use RFC 7807 Problem Details.

```json
{
  "type": "https://docs.elysium.local/problems/validation",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "Correct the highlighted fields and retry.",
  "instance": "/api/v1/assistance-requests",
  "correlationId": "3ae75f85-270f-4a02-a8b5-6e89658f74ef",
  "errors": {
    "location": ["Location is required."]
  }
}
```

## Rules

- Titles are safe for end users.
- Details do not expose stack traces, SQL or secrets.
- Validation errors identify fields.
- Conflict errors explain the business conflict.
- Every response includes a correlation ID.
