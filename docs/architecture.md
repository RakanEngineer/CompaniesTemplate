# Architecture

## Overview

This is a .NET 9 Clean Architecture Web API starter template.

The template keeps the application layers separated so future systems can add domain features without coupling controllers, services, and data access.

## Solution Structure

```text
src/
├── Template.API
├── Template.Presentation
├── Template.Services
├── Template.Infrastructure
├── Domain.Models
├── Domain.Contracts
├── Service.Contracts
└── Template.Shared

tests/
└── Controller.Tests
```

## Layer Responsibilities

### Template.API

Responsible for:

- Application startup
- Dependency Injection
- Middleware configuration
- Authentication and authorization setup
- Swagger/OpenAPI configuration
- Serilog configuration
- Health check endpoints
- CORS configuration

This layer should not contain business logic.

### Template.Presentation

Contains API controllers.

Responsible for:

- Receiving HTTP requests
- Calling services
- Returning HTTP responses

Controllers must stay thin.

### Template.Services

Contains business logic.

Responsible for:

- Business rules
- Validation orchestration
- Repository coordination
- DTO mapping
- Domain exception handling

### Template.Infrastructure

Contains data access implementation.

Responsible for:

- EF Core DbContext
- Repositories
- Migrations
- Database configurations
- UnitOfWork implementation

Only this layer should directly use EF Core.

### Domain.Models

Contains domain entities and domain-related models.

Examples:

- TemplateItem
- ApplicationUser
- Domain exceptions

### Domain.Contracts

Contains repository abstractions.

Examples:

- ITemplateItemRepository
- IUnitOfWork

### Service.Contracts

Contains service abstractions.

Examples:

- IServiceManager
- ITemplateItemService
- IAuthService

### Template.Shared

Contains DTOs and shared request/response models.

API clients should use DTOs instead of EF entities.

## Request Flow

```text
HTTP Request
    ↓
Controller
    ↓
Service
    ↓
Repository
    ↓
DbContext
    ↓
SQL Server
```

## Authentication

The application uses:

- ASP.NET Core Identity
- JWT Bearer Authentication
- Refresh Tokens
- Role-based authorization policies

Rules:

- Protected endpoints must use `[Authorize]`
- Admin operations should use roles or policies
- JWT secrets must come from User Secrets or Environment Variables
- Shared policy names live in `Template.Shared.Authorization`

## Database

The application uses:

- SQL Server
- Entity Framework Core
- EF Core Migrations

Rules:

- Use migrations for schema changes
- Keep EF configurations inside Infrastructure
- Use EnableRetryOnFailure for SQL Server resilience

## API Documentation

Swagger UI should be available at:

```text
https://localhost:7213/swagger
```

OpenAPI JSON should be available at:

```text
https://localhost:7213/openapi/v1.json
```

## Health Checks

The template exposes:

```text
/health/live
/health/ready
```

Liveness checks confirm the API process is running. Readiness checks include infrastructure dependencies such as EF Core.

## Logging

The application uses Serilog for structured request and application logging.

## Docker

The template includes:

- Dockerfile
- docker-compose.yml
- .dockerignore

Docker configuration must use environment variables for secrets and connection strings.

## Testing

Before finishing work run:

```powershell
dotnet restore Companies.sln
dotnet build Companies.sln
dotnet test Companies.sln
```
