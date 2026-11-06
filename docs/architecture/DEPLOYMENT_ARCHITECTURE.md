# Deployment Architecture

## Local development

```text
Browser
  -> React Vite development server :5173
  -> YARP API Gateway :5000
  -> Backend services
  -> SQL Server and RabbitMQ through Docker Compose
```

The frontend calls only the API Gateway.

## Demonstration deployment

Preferred minimum:

- Frontend built as static files.
- API Gateway and services run as containers.
- SQL Server and RabbitMQ run through Docker Compose or managed equivalents.
- Deployment values are provided through environment variables.

## Environments

| Environment | Purpose |
|---|---|
| Development | Local coding and service testing |
| Staging | Integrated team demonstration |
| Demo | Final evaluated release |

## Generated output

The Vite `dist/` directory and .NET `bin/` and `obj/` directories are generated and must not be committed.
