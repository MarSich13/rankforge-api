# RankForge

RankForge is an ASP.NET Core project for a videogame coaching platform. It follows
the assignment shape: domain model, formally versioned REST API v1 DTOs, Swagger, JWT/refresh tokens,
MVC client UX, protected admin area, UI and DB translations, and a separate client.

## Development

```powershell
dotnet restore RankForge.sln
dotnet run --project WebApp/WebApp.csproj
```

Open:

- Backend MVC: http://127.0.0.1:5099 or the URL printed by `dotnet run`
- Swagger: `/swagger`
- Separate client: serve `ClientApp` from another origin, for example with Docker Compose

Browser login uses `/Account/Login`. REST/JWT login uses `/api/v1/auth/login`.
API controllers are versioned with ASP.NET API versioning and URL-segment routes in the form
`/api/v{version}/...`.

## Database migrations

The app uses EF Core migrations and applies pending migrations on startup.

Create a new migration after changing domain entities:

```powershell
dotnet ef migrations add YourMigrationName --project App.DAL.EF/App.DAL.EF.csproj --startup-project WebApp/WebApp.csproj --output-dir Migrations
```

Apply migrations manually if needed:

```powershell
dotnet ef database update --project App.DAL.EF/App.DAL.EF.csproj --startup-project WebApp/WebApp.csproj
```

If you created `WebApp/rankforge.db` before migrations were added, stop the app and delete that local dev database once. The app will recreate it through migrations and seed the demo users.

Seed users:

- `admin@rankforge.local` / `Pass.123`
- `coach@rankforge.local` / `Pass.123`
- `coach2@rankforge.local` / `Pass.123`
- `student@rankforge.local` / `Pass.123`
- `student2@rankforge.local` / `Pass.123`

## Separate client

The vanilla JS client in `ClientApp` uses JWT and refresh tokens, then performs full CRUD
operations against the backend API for:

- games
- coaching programs
- lessons

```powershell
docker compose up --build
```

Backend: http://localhost:8080  
Client: http://localhost:5173

## VPS deployment

The course-friendly deployment flow uses a GitLab Runner installed directly on the VPS. The runner
checks out the repository there, then deploys the backend and the separate client locally with:

```bash
docker compose -f docker-compose.vps.yml -p rankforge up --build --remove-orphans --detach
```

Set these protected CI/CD variables in GitLab before deploying from `main`:

- `JWT_SIGNING_KEY`
- `CLIENT_ORIGIN`

Expected production ports:

- client: `80`
- api: `8080`
