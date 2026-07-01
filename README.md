# RankForge API

[![CI](https://github.com/MarSich13/rankforge-api/actions/workflows/ci.yml/badge.svg)](https://github.com/MarSich13/rankforge-api/actions/workflows/ci.yml)

RankForge API is the ASP.NET Core backend for a videogame coaching platform. It supports coaching programs, lessons, training tasks, gameplay submissions and reviews, rank progress, conversations, and role-based administration.

The primary frontend is available in [MarSich13/rankforge-client](https://github.com/MarSich13/rankforge-client).

## Highlights

- Formally versioned REST API under `/api/v1`
- JWT authentication with refresh-token rotation
- Student, coach, and administrator authorization rules
- Modular monolith organised around users, coaching, training, and communication
- MediatR request/handler flows and integration events
- Entity Framework Core with SQLite and automatic migrations
- Swagger/OpenAPI documentation
- Localised MVC interface and database content
- 30 automated xUnit tests across the BLL and application modules
- Docker and Docker Compose deployment

## Architecture

```text
WebApp
├── API and MVC presentation
├── Users module
├── Coaching module
├── Training module
├── Communication module
├── Application contracts and DTOs
├── Entity Framework data access
└── Domain model
```

The repository also contains the original course companion client in `ClientApp`. The separate React application linked above is the portfolio frontend.

## Development

Requirements: .NET 8 SDK.

```powershell
dotnet restore RankForge.sln
dotnet run --project WebApp/WebApp.csproj
```

Open:

- MVC application: `http://127.0.0.1:5099` or the URL printed by `dotnet run`
- Swagger UI: `/swagger`
- REST login: `/api/v1/auth/login`

The application applies pending EF Core migrations and seeds development data on startup.

## Tests

```powershell
dotnet test RankForge.sln --configuration Release
```

The test suite covers business services and the users, coaching, training, and communication modules.

## Demo users

The development seed includes the following local-only accounts:

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@rankforge.local` | `Pass.123` |
| Coach | `coach@rankforge.local` | `Pass.123` |
| Student | `student@rankforge.local` | `Pass.123` |

These credentials belong to generated development data and are not production secrets.

## Docker

```bash
docker compose up --build
```

Default local endpoints:

- API: `http://localhost:8080`
- Course companion client: `http://localhost:5173`

Production deployments must provide:

- `JWT_SIGNING_KEY`
- `CLIENT_ORIGIN`

## Live deployment

The deployed application runs on a TalTech university virtual machine. Access to the live instance and API requires an active connection to the TalTech VPN.

## Commit attribution

Some commits are attributed to [Artick4](https://github.com/Artick4) because the original university GitLab history uses my TalTech email address, which is linked to that GitHub account. [Artick4](https://github.com/Artick4) and [MarSich13](https://github.com/MarSich13) are both my accounts.

## Validation

Every push and pull request is checked with a Release build and the complete test suite through GitHub Actions.
