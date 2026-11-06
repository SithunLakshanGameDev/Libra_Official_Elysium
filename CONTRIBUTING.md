# Contributing to Elysium

Thank you for contributing to Elysium. This document defines the required development workflow for all team members.

## 1. Before starting

1. Accept the GitHub repository invitation.
2. Install Git, the approved .NET SDK, Node.js LTS, Docker Desktop and Postman.
3. Clone the repository.
4. Confirm that the backend and frontend build locally.
5. Read the technical charter, technology standards and Definition of Done.

```powershell
git clone https://github.com/SithunLakshanGameDev/Libra_Official_Elysium.git
cd Libra_Official_Elysium
dotnet restore
dotnet build
```

## 2. Issue-first workflow

Development must begin from an assigned GitHub Issue.

1. Move the issue to `In Progress`.
2. Update local `main`.
3. Create a temporary branch.
4. Implement only the issue scope.
5. Build and test locally.
6. Commit and push.
7. Open a pull request into `main`.
8. Address review comments.
9. Squash and merge after approval.
10. Delete the temporary branch.

```powershell
git checkout main
git pull origin main
git checkout -b feature/18-assistance-request-api
```

## 3. Branch naming

```text
feature/{issue-number}-{description}
fix/{issue-number}-{description}
docs/{issue-number}-{description}
test/{issue-number}-{description}
chore/{issue-number}-{description}
```

Examples:

```text
feature/18-assistance-request-api
fix/42-negative-stock
docs/15-api-documentation
chore/2-project-foundation
```

Direct pushes to `main` are prohibited.

## 4. Commit messages

Use:

```text
type(area): short description
```

Allowed types: `feat`, `fix`, `test`, `docs`, `refactor`, `chore`, `ci`.

Examples:

```text
feat(identity): implement JWT login
fix(resources): prevent negative stock
test(shelter): add capacity conflict test
docs(ai): document recommendation workflow
```

## 5. Pull request requirements

Every pull request must:

- Link its issue using `Closes #123`.
- Contain only related changes.
- Build successfully.
- Include applicable tests.
- Include validation and authorization.
- Include an EF Core migration when the database changes.
- Update Swagger and contracts when required.
- Add report notes and evidence.
- Identify breaking API or event changes.

## 6. Shared files requiring lead approval

- `src/building-blocks/`
- `Directory.Build.props`
- `Directory.Packages.props`
- `global.json`
- `deploy/docker-compose.yml`
- `.github/workflows/`
- `docs/api/`
- `docs/events/`

## 7. Secrets and data

Never commit passwords, tokens, private keys, connection strings, provider credentials or real crisis-affected-person data. Use fictional demonstration data only.
