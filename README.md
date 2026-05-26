# Backend Template

Reusable .NET 9 Clean Architecture Web API starter.

## Included

- Clean Architecture project split
- ASP.NET Core Identity
- JWT authentication and refresh tokens
- Role-based authorization
- EF Core SQL Server setup
- Repository and Unit of Work patterns
- DTO-based API contracts
- Swagger/OpenAPI
- Global exception handling
- Serilog structured logging
- FluentValidation validation
- Health checks
- Docker and Docker Compose support
- Example `TemplateItem` CRUD flow

## First-Time Setup

Set the JWT secret outside source control:

```powershell
dotnet user-secrets set "JwtSettings:SecretKey" "replace-with-a-very-long-development-secret" --project Template.API
```

Update the database connection string in `Template.API/appsettings.json` or provide it through environment variables.

Create and apply an initial migration when starting a real system:

```powershell
dotnet ef migrations add InitialCreate --project Template.Infrastructure --startup-project Template.API
dotnet ef database update --project Template.Infrastructure --startup-project Template.API
```

## Development Checks

```powershell
dotnet restore Companies.sln
dotnet build Companies.sln
dotnet test Companies.sln
```

## Health Checks

```text
GET /health/live
GET /health/ready
```

`/health/live` confirms the API process is running. `/health/ready` includes dependency checks, including the EF Core database context.

## Docker

Set local secrets before starting the Docker stack:

```powershell
$env:MSSQL_SA_PASSWORD="replace-with-a-strong-local-password"
$env:JWT_SECRET_KEY="replace-with-a-very-long-development-secret"
docker compose up --build
```

The API listens on:

```text
http://localhost:8080
```

## Adding Features

Use the existing `TemplateItem` flow as the pattern:

- Entity in `Domain.Models`
- Repository contract in `Domain.Contracts`
- Repository implementation in `Template.Infrastructure`
- DTOs in `Template.Shared`
- Service contract in `Service.Contracts`
- Service implementation in `Template.Services`
- Thin controller in `Template.Presentation`

Do not expose EF entities directly from controllers.
