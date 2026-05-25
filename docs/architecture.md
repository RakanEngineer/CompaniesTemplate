# Architecture

## Overview

This is a .NET 9 Clean Architecture Web API project.

The system follows a layered architecture to keep the code maintainable, scalable, and testable.

---

## Solution Structure

```text
src/
├── Companies.API
├── Companies.Presentation
├── Companies.Services
├── Companies.Infrastructure
├── Domain.Models
├── Domain.Contracts
├── Service.Contracts
└── Companies.Shared

tests/
└── Controller.Tests
```

---

## Layer Responsibilities

### Companies.API

Responsible for:

- Application startup
- Dependency Injection
- Middleware configuration
- Authentication and authorization setup
- Swagger/OpenAPI configuration
- CORS configuration

This layer should not contain business logic.

---

### Companies.Presentation

Contains API controllers.

Responsible for:

- Receiving HTTP requests
- Calling services
- Returning HTTP responses

Controllers must stay thin.

Controllers should not:

- Access DbContext directly
- Contain business logic
- Execute database queries

---

### Companies.Services

Contains business logic.

Responsible for:

- Business rules
- Validation orchestration
- Repository coordination
- DTO mapping
- Domain exception handling

---

### Companies.Infrastructure

Contains data access implementation.

Responsible for:

- EF Core DbContext
- Repositories
- Migrations
- Database configurations
- UnitOfWork implementation

Only this layer should directly use EF Core.

---

### Domain.Models

Contains domain entities and domain-related models.

Examples:

- Company
- ApplicationUser
- Domain exceptions

This layer should not depend on Infrastructure.

---

### Domain.Contracts

Contains repository abstractions.

Examples:

- ICompanyRepository
- IEmployeeRepository
- IUnitOfWork

---

### Service.Contracts

Contains service abstractions.

Examples:

- IServiceManager
- ICompanyService
- IEmployeeService
- IAuthService

---

### Companies.Shared

Contains DTOs and shared request/response models.

Examples:

- CompanyDto
- Authentication DTOs
- Pagination models

API clients should use DTOs instead of EF entities.

---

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

---

## Authentication

The application uses:

- ASP.NET Core Identity
- JWT Bearer Authentication
- Refresh Tokens

Rules:

- Protected endpoints must use [Authorize]
- Admin operations should use roles or policies
- JWT secrets must come from User Secrets or Environment Variables

---

## Database

The application uses:

- SQL Server
- Entity Framework Core
- EF Core Migrations

Rules:

- Use migrations for schema changes
- Keep EF configurations inside Infrastructure
- Use EnableRetryOnFailure for SQL Server resilience

---

## API Documentation

Swagger UI should be available at:

```text
https://localhost:7213/swagger
```

OpenAPI JSON should be available at:

```text
https://localhost:7213/openapi/v1.json
```

---

## Testing

Before finishing work run:

```powershell
dotnet restore Companies.sln
dotnet build Companies.sln
dotnet test Companies.sln
```
